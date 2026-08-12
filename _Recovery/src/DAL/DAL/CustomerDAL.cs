using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace DAL;
public class CustomerDAL
{
	private bool DatalogEntery;

	public CustomerDAL()
	{
		DatalogEntery = false;
		try
		{
			DatalogEntery = Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("DataLogEntery"));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	public bool IsValidateForSave(Customer ObjCustomer)
	{
		try
		{
			string commandText = "select member_no from  tblMemberInfo where shop_id = " + Conversions.ToString(ObjCustomer.Shop.ShopID) + " And member_no ='" + Conversions.ToString(ObjCustomer.MemberNo) + "'";
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader.HasRows)
				{
					throw new Exception("Customer Code [ " + Conversions.ToString(ObjCustomer.MemberNo) + " ]  Already Exist at Selected Shop");
				}
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ObjCustomer.AlternateCardNo, "", TextCompare: true) != 0)
			{
				commandText = "select member_no from  tblMemberInfo where alternate_card_no ='" + ObjCustomer.AlternateCardNo + "'";
				using SqlDataReader sqlDataReader2 = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
				if (sqlDataReader2.HasRows)
				{
					throw new Exception("Alternate Card# [ " + ObjCustomer.AlternateCardNo + " ] is already defined against another customer");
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

	public bool IsValidateForUpdate(Customer ObjCustomer)
	{
		try
		{
			string commandText = "select member_no from  tblMemberInfo where alternate_card_no ='" + ObjCustomer.AlternateCardNo + "' AND  not (shop_id = " + Conversions.ToString(ObjCustomer.Shop.ShopID) + " and  Member_id = " + Conversions.ToString(ObjCustomer.MemberID) + " )";
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader.HasRows)
				{
					throw new Exception("Alternate Card# [ " + ObjCustomer.AlternateCardNo + " ] is already defined against another customer");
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

	public bool IsValidateForDelete(EmployeeType objEmployeeType)
	{
		try
		{
			string commandText = "SELECT     *   FROM      tblDefShopEmployees  WHERE employee_type_id = '" + Conversions.ToString(objEmployeeType.EmployeeTypeID) + "'";
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader.HasRows)
				{
					throw new Exception(global::Utility.Utility.gstrMsgDependentRecordExist + " (tblDefShopEmployees)");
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

	public bool Add(Customer objCustomer, SecurityUser user)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string commandText;
			if (!DatalogEntery)
			{
				if (global::Utility.Utility.blnIsLoyaltyClubOn)
				{
					commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("insert into tblMemberInfo(shop_id, member_no, member_ref_no, fee_exemption,  member_type_id, start_date, expiry_date, member_name, member_occupation, spouse_name, spouse_occupation,  house_address, block_address, street_address, City_Area_ID, City_ID, country, email, phone_Res, phone_Off,   phone_Mobile, status, mailing_status, group_id, card_duplicate_no, comments, member_dob, member_anni, nic_no, gender, end_date,Member_Security_Code,allow_credit,credit_limit,gl_acc_member,cust_Address,family_code,alternate_card_no , Card_approval,Card_Pin_Code,GST_Reg_No, CustomerTitle, defaultbranch  ,Mobile_Network,Marital_Status,InvoiceNo,EnteredBy,EnteredDate)  values(" + Conversions.ToString(objCustomer.Shop.ShopID), ","), Conversions.ToString(objCustomer.MemberNo)), ","), Conversions.ToString(objCustomer.MemberRefNo)), ","), Conversions.ToString(objCustomer.FeeExemption)), ","), Conversions.ToString(objCustomer.MemberTypeID)), ",'"), Strings.Format(objCustomer.StartDate, "yyyy-MM-dd hh:mm:ss tt")), "','"), Strings.Format(objCustomer.ExpiryDate, "yyyy-MM-dd hh:mm:ss tt")), "',N'"), objCustomer.MemberName), "',N'"), objCustomer.MemberOccupation), "',N'"), objCustomer.SpouseName), "',N'"), objCustomer.SpouseOccupation), "','',N'"), objCustomer.BlockAddress), "','',"), Interaction.IIf(objCustomer.CityArea.CityAreaID <= 0, "NULL", objCustomer.CityArea.CityAreaID)), ", "), Interaction.IIf(objCustomer.CityArea.CityID <= 0, "NULL", objCustomer.CityArea.CityID)), ",N'"), objCustomer.country), "', '"), objCustomer.Email), "', '"), objCustomer.PhoneRes), "','"), objCustomer.PhoneOff), "','"), objCustomer.PhoneMobile), "','"), objCustomer.status), "','"), objCustomer.MailingStatus), "', "), objCustomer.GroupID), ", "), objCustomer.CardDuplicateNO), ",N'"), objCustomer.Comments.Trim().Replace("'", "''")), "',"), Interaction.IIf(DateTime.Compare(objCustomer.MemberDOB, DateTime.MinValue) == 0, "NULL", "'" + Strings.Format(objCustomer.MemberDOB, "yyyy-MM-dd hh:mm:ss tt") + "'")), ","), Interaction.IIf(DateTime.Compare(objCustomer.MemberAnni, DateTime.MinValue) == 0, "Null", "'" + Strings.Format(objCustomer.MemberAnni, "yyyy-MM-dd hh:mm:ss tt") + "'")), ",'"), objCustomer.NICNo), "','"), objCustomer.Gender), "',"), Interaction.IIf(DateTime.Compare(objCustomer.EndDate, DateTime.MinValue) == 0, "Null", "'" + Strings.Format(objCustomer.EndDate, "yyyy-MM-dd hh:mm:ss tt") + "'")), ",'"), objCustomer.MemberSecurityCode), "',"), Interaction.IIf(!objCustomer.AllowCredit, 0, 1)), ","), objCustomer.CreditLimit), ","), objCustomer.GlAccNumber), ",N'"), objCustomer.CustAddress.Trim().Replace("'", "''")), "', '"), objCustomer.FamilyCode), "', '"), objCustomer.AlternateCardNo), "' , '"), objCustomer.CardApproval), "','"), objCustomer.CardPinCode), "','"), objCustomer.GSTRegNo), "', N'"), objCustomer.CustomerTitle), "'  , "), Interaction.IIf(objCustomer.Defaultbranch == -1, "NULL", objCustomer.Defaultbranch)), ","), objCustomer.MobileNetwork), ","), objCustomer.MaritalStatus), ",'"), objCustomer.InvoiceNo), "',"), objCustomer.EnteredBy), ",'"), Strings.Format(objCustomer.EnteredDate, "yyyy-MM-dd hh:mm:ss tt")), "') "), "  SELECT Ident_Current('tblMemberInfo') "));
					objCustomer.MemberID = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null));
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objCustomer.status, "Activate", TextCompare: true) == 0)
					{
						string nicNo = Conversions.ToString(Conversions.ToInteger(Conversions.ToString(objCustomer.MemberID) + Conversions.ToString(objCustomer.Shop.ShopID)));
						objCustomer.CardPinCode = global::Utility.Utility.SymmetricEncryption.Encrypt(new CardActivationDAL().GetRandomString(nicNo), "f");
						commandText = "Update tblMemberInfo set Card_Pin_Code = '" + objCustomer.CardPinCode + "' where Member_id = " + Conversions.ToString(objCustomer.MemberID) + " AND Shop_id = " + Conversions.ToString(objCustomer.Shop.ShopID) + " ";
						string commandText2 = commandText;
						long RecrodAffected = 0L;
						SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected);
					}
					commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("insert into tblMemberInfo(member_id,shop_id, member_no, member_ref_no, fee_exemption,  member_type_id, start_date, expiry_date, member_name, member_occupation, spouse_name, spouse_occupation,  house_address, block_address, street_address, City_Area_ID, City_ID, country, email, phone_Res, phone_Off,   phone_Mobile, status, mailing_status, group_id, card_duplicate_no, comments, member_dob, member_anni, nic_no, gender, end_date,Member_Security_Code,allow_credit,credit_limit,gl_acc_member,cust_Address,family_code,alternate_card_no , Card_approval,Card_Pin_Code,GST_Reg_No, CustomerTitle, defaultbranch,Mobile_Network,Marital_Status,InvoiceNo,EnteredBy,EnteredDate)  values(" + Conversions.ToString(objCustomer.MemberID), ","), Conversions.ToString(objCustomer.Shop.ShopID)), ","), Conversions.ToString(objCustomer.MemberNo)), ","), Conversions.ToString(objCustomer.MemberRefNo)), ","), Conversions.ToString(objCustomer.FeeExemption)), ","), Conversions.ToString(objCustomer.MemberTypeID)), ",'"), Strings.Format(objCustomer.StartDate, "yyyy-MM-dd hh:mm:ss tt")), "','"), Strings.Format(objCustomer.ExpiryDate, "yyyy-MM-dd hh:mm:ss tt")), "',N'"), objCustomer.MemberName), "',N'"), objCustomer.MemberOccupation), "',N'"), objCustomer.SpouseName), "',N'"), objCustomer.SpouseOccupation), "','',N'"), objCustomer.BlockAddress), "','',"), Interaction.IIf(objCustomer.CityArea.CityAreaID <= 0, "NULL", objCustomer.CityArea.CityAreaID)), ", "), Interaction.IIf(objCustomer.CityArea.CityID <= 0, "NULL", objCustomer.CityArea.CityID)), ",N'"), objCustomer.country), "', '"), objCustomer.Email), "', '"), objCustomer.PhoneRes), "','"), objCustomer.PhoneOff), "','"), objCustomer.PhoneMobile), "','"), objCustomer.status), "','"), objCustomer.MailingStatus), "', "), objCustomer.GroupID), ", "), objCustomer.CardDuplicateNO), ",N'"), objCustomer.Comments.Trim().Replace("'", "''")), "',"), Interaction.IIf(DateTime.Compare(objCustomer.MemberDOB, DateTime.MinValue) == 0, "NULL", "'" + Strings.Format(objCustomer.MemberDOB, "yyyy-MM-dd hh:mm:ss tt") + "'")), ","), Interaction.IIf(DateTime.Compare(objCustomer.MemberAnni, DateTime.MinValue) == 0, "Null", "'" + Strings.Format(objCustomer.MemberAnni, "yyyy-MM-dd hh:mm:ss tt") + "'")), ",'"), objCustomer.NICNo), "','"), objCustomer.Gender), "',"), Interaction.IIf(DateTime.Compare(objCustomer.EndDate, DateTime.MinValue) == 0, "Null", "'" + Strings.Format(objCustomer.EndDate, "yyyy-MM-dd hh:mm:ss tt") + "'")), ",'"), objCustomer.MemberSecurityCode), "',"), Interaction.IIf(!objCustomer.AllowCredit, 0, 1)), ","), objCustomer.CreditLimit), ","), objCustomer.GlAccNumber), ",N'"), objCustomer.CustAddress.Trim().Replace("'", "''")), "', "), objCustomer.FamilyCode), ", '"), objCustomer.AlternateCardNo), "', '"), objCustomer.CardApproval), "','"), objCustomer.CardPinCode), "','"), objCustomer.GSTRegNo), "', N'"), objCustomer.CustomerTitle), "'  ,"), Interaction.IIf(objCustomer.Defaultbranch == -1, "NULL", objCustomer.Defaultbranch)), ","), objCustomer.MobileNetwork), ","), objCustomer.MaritalStatus), ",'"), objCustomer.InvoiceNo), "',"), objCustomer.EnteredBy), ",'"), Strings.Format(objCustomer.EnteredDate, "yyyy-MM-dd hh:mm:ss tt")), "') "));
					objCustomer.ActivityLog.SQLType = "INSERT";
					objCustomer.ActivityLog.TableName = "tblMemberInfo";
					objCustomer.ActivityLog.SQL = commandText;
					UtilityDAL.BuildSQLLog(objCustomer.ActivityLog, sqlTransaction);
					commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("insert into tblmemberinfo(member_id,shop_id, member_no, member_ref_no, fee_exemption,  member_type_id, start_date, expiry_date, member_name, member_occupation, spouse_name, spouse_occupation,  house_address, block_address, street_address, city_area_id, city_id, country, email, phone_res, phone_off,   phone_mobile, status, mailing_status, group_id, card_duplicate_no, comments, member_dob, member_anni, nic_no, gender, end_date,member_security_code,allow_credit,credit_limit,gl_acc_member,cust_address,family_code,alternate_card_no,candela_client_id , card_approval ,Card_Pin_Code,GST_Reg_No,EnteredBy,EnteredDate)  values(" + Conversions.ToString(objCustomer.MemberID), ","), Conversions.ToString(objCustomer.Shop.ShopID)), ","), Conversions.ToString(objCustomer.MemberNo)), ","), Conversions.ToString(objCustomer.MemberRefNo)), ","), Conversions.ToString(objCustomer.FeeExemption)), ","), Conversions.ToString(objCustomer.MemberTypeID)), ",'"), Strings.Format(objCustomer.StartDate, "yyyy-MM-dd HH:mm:ss")), "','"), Strings.Format(objCustomer.ExpiryDate, "yyyy-MM-dd HH:mm:ss")), "','"), objCustomer.MemberName), "','"), objCustomer.MemberOccupation), "','"), objCustomer.SpouseName), "','"), objCustomer.SpouseOccupation), "','','"), objCustomer.BlockAddress), "','',"), Interaction.IIf(objCustomer.CityArea.CityAreaID <= 0, "NULL", objCustomer.CityArea.CityAreaID)), ", "), Interaction.IIf(objCustomer.CityArea.CityID <= 0, "NULL", objCustomer.CityArea.CityID)), ",'"), objCustomer.country), "', '"), objCustomer.Email), "', '"), objCustomer.PhoneRes), "','"), objCustomer.PhoneOff), "','"), objCustomer.PhoneMobile), "','"), objCustomer.status), "','"), objCustomer.MailingStatus), "', "), objCustomer.GroupID), ", "), objCustomer.CardDuplicateNO), ",'"), objCustomer.Comments.Trim().Replace("'", "\\'")), "',"), Interaction.IIf(DateTime.Compare(objCustomer.MemberDOB, DateTime.MinValue) == 0, "NULL", "'" + Strings.Format(objCustomer.MemberDOB, "yyyy-MM-dd HH:mm:ss") + "'")), ","), Interaction.IIf(DateTime.Compare(objCustomer.MemberAnni, DateTime.MinValue) == 0, "Null", "'" + Strings.Format(objCustomer.MemberAnni, "yyyy-MM-dd HH:mm:ss") + "'")), ",'"), objCustomer.NICNo), "','"), objCustomer.Gender), "',"), Interaction.IIf(DateTime.Compare(objCustomer.EndDate, DateTime.MinValue) == 0, "Null", "'" + Strings.Format(objCustomer.EndDate, "yyyy-MM-dd HH:mm:ss") + "'")), ",'"), objCustomer.MemberSecurityCode), "',"), Interaction.IIf(!objCustomer.AllowCredit, 0, 1)), ","), objCustomer.CreditLimit), ","), objCustomer.GlAccNumber), ",'"), objCustomer.CustAddress.Trim().Replace("'", "\\'")), "', "), objCustomer.FamilyCode), ", '"), objCustomer.AlternateCardNo), "',"), global::Utility.Utility.gintWebStoreID), "  , '"), objCustomer.CardApproval), "' ,'"), objCustomer.CardPinCode), "','"), objCustomer.GSTRegNo), "',"), objCustomer.EnteredBy), ",'"), Strings.Format(objCustomer.EnteredDate, "yyyy-MM-dd hh:mm:ss tt")), "') "));
					objCustomer.ActivityLog.SQLType = "INSERT";
					objCustomer.ActivityLog.TableName = "tblMemberInfo";
					objCustomer.ActivityLog.SQL = commandText;
					UtilityDAL.BuildSQLLogForWebstore(objCustomer.ActivityLog, sqlTransaction);
					if (objCustomer.ReNewCard)
					{
						commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("INSERT INTO tblDefMemberCardRenewal (Member_id,shop_id,Prev_card_status_id,PrevCard_id,Renewal_Date,Remarks,Creation_date,Modification_date)VALUES ('" + Conversions.ToString(objCustomer.MemberID), "','"), Conversions.ToString(objCustomer.Shop.ShopID)), "','"), Conversions.ToString(objCustomer.CardRenewReason)), "', Null, "), Interaction.IIf(DateTime.Compare(objCustomer.RenewDate, DateTime.MinValue) == 0, "'" + DateTime.Now.ToString("yyyy-MM-dd") + "'", " convert(datetime,'" + Strings.Format(objCustomer.RenewDate, "dd-MMM-yyyy hh:m tt") + "',108)  ")), ",'"), objCustomer.RenewRemarks), "', '"), DateTime.Now.ToString("yyyy-MM-dd")), "',' "), DateTime.Now.ToString("yyyy-MM-dd")), "' )"), " SELECT Ident_Current('tblDefMemberCardRenewal')"));
						long num = Conversions.ToLong(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null));
						commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("INSERT INTO tblDefMemberCardRenewal (membercard_renewal_id,Member_id,shop_id,Prev_card_status_id,PrevCard_id,Renewal_Date,Remarks,Creation_date,Modification_date)VALUES ('" + Conversions.ToString(num), "','"), Conversions.ToString(objCustomer.MemberID)), "','"), Conversions.ToString(objCustomer.Shop.ShopID)), "','"), Conversions.ToString(objCustomer.CardRenewReason)), "', Null, "), Interaction.IIf(DateTime.Compare(objCustomer.RenewDate, DateTime.MinValue) == 0, "'" + DateTime.Now.ToString("yyyy-MM-dd") + "'", " convert(datetime,'" + Strings.Format(objCustomer.RenewDate, "dd-MMM-yyyy hh:m tt") + "',108)  ")), ",'"), objCustomer.RenewRemarks), "', '"), DateTime.Now.ToString("yyyy-MM-dd")), "',' "), DateTime.Now.ToString("yyyy-MM-dd")), "' )"));
						objCustomer.ActivityLog.SQLType = "INSERT";
						objCustomer.ActivityLog.TableName = "tblDefMemberCardRenewal";
						objCustomer.ActivityLog.SQL = commandText;
						UtilityDAL.BuildSQLLog(objCustomer.ActivityLog, sqlTransaction);
						commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("insert into tbldefmembercardrenewal (membercard_renewal_id,member_id,shop_id,prev_card_status_id,prevcard_id,renewal_date,remarks,creation_date,modification_date,candela_client_id)values ('" + Conversions.ToString(num), "','"), Conversions.ToString(objCustomer.MemberID)), "','"), Conversions.ToString(objCustomer.Shop.ShopID)), "','"), Conversions.ToString(objCustomer.CardRenewReason)), "', Null, "), Interaction.IIf(DateTime.Compare(objCustomer.RenewDate, DateTime.MinValue) == 0, "'" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "'", " '" + Strings.Format(objCustomer.RenewDate, "yyyy-MM-dd HH:mm:ss") + "'")), ",'"), objCustomer.RenewRemarks), "', '"), DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")), "',' "), DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")), "',"), global::Utility.Utility.gintWebStoreID), " )"));
						objCustomer.ActivityLog.SQLType = "INSERT";
						objCustomer.ActivityLog.TableName = "tblDefMemberCardRenewal";
						objCustomer.ActivityLog.SQL = commandText;
						UtilityDAL.BuildSQLLogForWebstore(objCustomer.ActivityLog, sqlTransaction);
					}
				}
				else
				{
					commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("insert into tblMemberInfo(shop_id, member_no, member_ref_no, fee_exemption,  member_type_id, start_date, expiry_date, member_name, member_occupation, spouse_name, spouse_occupation,  house_address, block_address, street_address, City_Area_ID, City_ID, country, email, phone_Res, phone_Off,   phone_Mobile, status, mailing_status, group_id, card_duplicate_no, comments, member_dob, member_anni, nic_no, gender, end_date,Member_Security_Code,allow_credit,credit_limit,gl_acc_member,cust_Address,alternate_card_no , Card_approval,Card_Pin_Code,GST_Reg_No, CustomerTitle, defaultbranch,Mobile_Network,Marital_Status,InvoiceNo,EnteredBy,EnteredDate)  values(" + Conversions.ToString(objCustomer.Shop.ShopID), ","), Conversions.ToString(objCustomer.MemberNo)), ","), Conversions.ToString(objCustomer.MemberRefNo)), ","), Conversions.ToString(objCustomer.FeeExemption)), ","), Conversions.ToString(objCustomer.MemberTypeID)), ",'"), Strings.Format(objCustomer.StartDate, "yyyy-MM-dd hh:mm:ss tt")), "','"), Strings.Format(objCustomer.ExpiryDate, "yyyy-MM-dd hh:mm:ss tt")), "',N'"), objCustomer.MemberName), "',N'"), objCustomer.MemberOccupation), "',N'"), objCustomer.SpouseName), "',N'"), objCustomer.SpouseOccupation), "','',N'"), objCustomer.BlockAddress), "','',"), Interaction.IIf(objCustomer.CityArea.CityAreaID <= 0, "NULL", objCustomer.CityArea.CityAreaID)), ", "), Interaction.IIf(objCustomer.CityArea.CityID <= 0, "NULL", objCustomer.CityArea.CityID)), ",N'"), objCustomer.country), "', '"), objCustomer.Email), "', '"), objCustomer.PhoneRes), "','"), objCustomer.PhoneOff), "','"), objCustomer.PhoneMobile), "','"), objCustomer.status), "','"), objCustomer.MailingStatus), "', "), objCustomer.GroupID), ", "), objCustomer.CardDuplicateNO), ",N'"), objCustomer.Comments.Trim().Replace("'", "''")), "',"), Interaction.IIf(DateTime.Compare(objCustomer.MemberDOB, DateTime.MinValue) == 0, "NULL", "'" + Strings.Format(objCustomer.MemberDOB, "yyyy-MM-dd hh:mm:ss tt") + "'")), ","), Interaction.IIf(DateTime.Compare(objCustomer.MemberAnni, DateTime.MinValue) == 0, "Null", "'" + Strings.Format(objCustomer.MemberAnni, "yyyy-MM-dd hh:mm:ss tt") + "'")), ",'"), objCustomer.NICNo), "','"), objCustomer.Gender), "',"), Interaction.IIf(DateTime.Compare(objCustomer.EndDate, DateTime.MinValue) == 0, "Null", "'" + Strings.Format(objCustomer.EndDate, "yyyy-MM-dd hh:mm:ss tt") + "'")), ",'"), objCustomer.MemberSecurityCode), "',"), Interaction.IIf(!objCustomer.AllowCredit, 0, 1)), ","), objCustomer.CreditLimit), ","), objCustomer.GlAccNumber), ",N'"), objCustomer.CustAddress.Trim().Replace("'", "''")), "','"), objCustomer.AlternateCardNo), "' , '"), objCustomer.CardApproval), "','"), objCustomer.CardPinCode), "','"), objCustomer.GSTRegNo), "', N'"), objCustomer.CustomerTitle), "' , "), Interaction.IIf(objCustomer.Defaultbranch == -1, "NULL", objCustomer.Defaultbranch)), ","), objCustomer.MobileNetwork), ","), objCustomer.MaritalStatus), ",'"), objCustomer.InvoiceNo), "',"), objCustomer.EnteredBy), ",'"), Strings.Format(objCustomer.EnteredDate, "yyyy-MM-dd hh:mm:ss tt")), "') "), "  SELECT Ident_Current('tblMemberInfo') "));
					objCustomer.MemberID = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null));
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objCustomer.status, "Activate", TextCompare: true) == 0)
					{
						string nicNo2 = Conversions.ToString(Conversions.ToInteger(Conversions.ToString(objCustomer.MemberID) + Conversions.ToString(objCustomer.Shop.ShopID)));
						objCustomer.CardPinCode = global::Utility.Utility.SymmetricEncryption.Encrypt(new CardActivationDAL().GetRandomString(nicNo2), "f");
						commandText = "Update tblMemberInfo set Card_Pin_Code = '" + objCustomer.CardPinCode + "' where Member_id = " + Conversions.ToString(objCustomer.MemberID) + " AND Shop_id = " + Conversions.ToString(objCustomer.Shop.ShopID) + " ";
						string commandText3 = commandText;
						long RecrodAffected = 0L;
						SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText3, null, ref RecrodAffected);
					}
					commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("insert into tblMemberInfo(member_id,shop_id, member_no, member_ref_no, fee_exemption,  member_type_id, start_date, expiry_date, member_name, member_occupation, spouse_name, spouse_occupation,  house_address, block_address, street_address, City_Area_ID, City_ID, country, email, phone_Res, phone_Off,   phone_Mobile, status, mailing_status, group_id, card_duplicate_no, comments, member_dob, member_anni, nic_no, gender, end_date,Member_Security_Code,allow_credit,credit_limit,gl_acc_member,cust_Address,alternate_card_no , card_approval,Card_Pin_Code,GST_Reg_No, CustomerTitle, defaultbranch,Mobile_Network,Marital_Status,InvoiceNo,EnteredBy,EnteredDate)  values(" + Conversions.ToString(objCustomer.MemberID), ","), Conversions.ToString(objCustomer.Shop.ShopID)), ","), Conversions.ToString(objCustomer.MemberNo)), ","), Conversions.ToString(objCustomer.MemberRefNo)), ","), Conversions.ToString(objCustomer.FeeExemption)), ","), Conversions.ToString(objCustomer.MemberTypeID)), ",'"), Strings.Format(objCustomer.StartDate, "yyyy-MM-dd hh:mm:ss tt")), "','"), Strings.Format(objCustomer.ExpiryDate, "yyyy-MM-dd hh:mm:ss tt")), "',N'"), objCustomer.MemberName), "',N'"), objCustomer.MemberOccupation), "',N'"), objCustomer.SpouseName), "',N'"), objCustomer.SpouseOccupation), "','',N'"), objCustomer.BlockAddress), "','',"), Interaction.IIf(objCustomer.CityArea.CityAreaID <= 0, "NULL", objCustomer.CityArea.CityAreaID)), ", "), Interaction.IIf(objCustomer.CityArea.CityID <= 0, "NULL", objCustomer.CityArea.CityID)), ",N'"), objCustomer.country), "', '"), objCustomer.Email), "', '"), objCustomer.PhoneRes), "','"), objCustomer.PhoneOff), "','"), objCustomer.PhoneMobile), "','"), objCustomer.status), "','"), objCustomer.MailingStatus), "', "), objCustomer.GroupID), ", "), objCustomer.CardDuplicateNO), ",N'"), objCustomer.Comments), "',"), Interaction.IIf(DateTime.Compare(objCustomer.MemberDOB, DateTime.MinValue) == 0, "NULL", "'" + Strings.Format(objCustomer.MemberDOB, "yyyy-MM-dd hh:mm:ss tt") + "'")), ","), Interaction.IIf(DateTime.Compare(objCustomer.MemberAnni, DateTime.MinValue) == 0, "Null", "'" + Strings.Format(objCustomer.MemberAnni, "yyyy-MM-dd hh:mm:ss tt") + "'")), ",'"), objCustomer.NICNo), "','"), objCustomer.Gender), "',"), Interaction.IIf(DateTime.Compare(objCustomer.EndDate, DateTime.MinValue) == 0, "Null", "'" + Strings.Format(objCustomer.EndDate, "yyyy-MM-dd hh:mm:ss tt") + "'")), ",'"), objCustomer.MemberSecurityCode), "',"), Interaction.IIf(!objCustomer.AllowCredit, 0, 1)), ","), objCustomer.CreditLimit), ","), objCustomer.GlAccNumber), ",N'"), objCustomer.CustAddress.Trim().Replace("'", "''")), "','"), objCustomer.AlternateCardNo), "' , '"), objCustomer.CardApproval), "','"), objCustomer.CardPinCode), "','"), objCustomer.GSTRegNo), "', N'"), objCustomer.CustomerTitle), "' , "), Interaction.IIf(objCustomer.Defaultbranch == -1, "NULL", objCustomer.Defaultbranch)), ","), objCustomer.MobileNetwork), ","), objCustomer.MaritalStatus), ",'"), objCustomer.InvoiceNo), "',"), objCustomer.EnteredBy), ",'"), Strings.Format(objCustomer.EnteredDate, "yyyy-MM-dd hh:mm:ss tt")), "') "));
					objCustomer.ActivityLog.SQLType = "INSERT";
					objCustomer.ActivityLog.TableName = "tblMemberInfo";
					objCustomer.ActivityLog.SQL = commandText;
					UtilityDAL.BuildSQLLog(objCustomer.ActivityLog, sqlTransaction);
					commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("insert into tblMemberInfo(member_id,shop_id, member_no, member_ref_no, fee_exemption,  member_type_id, start_date, expiry_date, member_name, member_occupation, spouse_name, spouse_occupation,  house_address, block_address, street_address, City_Area_ID, City_ID, country, email, phone_Res, phone_Off,   phone_Mobile, status, mailing_status, group_id, card_duplicate_no, comments, member_dob, member_anni, nic_no, gender, end_date,Member_Security_Code,allow_credit,credit_limit,gl_acc_member,cust_Address,candela_client_id,alternate_card_no , Card_Approval,Card_Pin_Code,GST_Reg_No,EnteredBy,EnteredDate )  values(" + Conversions.ToString(objCustomer.MemberID), ","), Conversions.ToString(objCustomer.Shop.ShopID)), ","), Conversions.ToString(objCustomer.MemberNo)), ","), Conversions.ToString(objCustomer.MemberRefNo)), ","), Conversions.ToString(objCustomer.FeeExemption)), ","), Conversions.ToString(objCustomer.MemberTypeID)), ",'"), Strings.Format(objCustomer.StartDate, "yyyy-MM-dd HH:mm:ss")), "','"), Strings.Format(objCustomer.ExpiryDate, "yyyy-MM-dd HH:mm:ss")), "','"), objCustomer.MemberName), "','"), objCustomer.MemberOccupation), "','"), objCustomer.SpouseName), "','"), objCustomer.SpouseOccupation), "','','"), objCustomer.BlockAddress), "','',"), Interaction.IIf(objCustomer.CityArea.CityAreaID <= 0, "NULL", objCustomer.CityArea.CityAreaID)), ", "), Interaction.IIf(objCustomer.CityArea.CityID <= 0, "NULL", objCustomer.CityArea.CityID)), ",'"), objCustomer.country), "', '"), objCustomer.Email), "', '"), objCustomer.PhoneRes), "','"), objCustomer.PhoneOff), "','"), objCustomer.PhoneMobile), "','"), objCustomer.status), "','"), objCustomer.MailingStatus), "', "), objCustomer.GroupID), ", "), objCustomer.CardDuplicateNO), ",'"), objCustomer.Comments), "',"), Interaction.IIf(DateTime.Compare(objCustomer.MemberDOB, DateTime.MinValue) == 0, "NULL", "'" + Strings.Format(objCustomer.MemberDOB, "yyyy-MM-dd HH:mm:ss") + "'")), ","), Interaction.IIf(DateTime.Compare(objCustomer.MemberAnni, DateTime.MinValue) == 0, "Null", "'" + Strings.Format(objCustomer.MemberAnni, "yyyy-MM-dd HH:mm:ss") + "'")), ",'"), objCustomer.NICNo), "','"), objCustomer.Gender), "',"), Interaction.IIf(DateTime.Compare(objCustomer.EndDate, DateTime.MinValue) == 0, "Null", "'" + Strings.Format(objCustomer.EndDate, "yyyy-MM-dd HH:mm:ss") + "'")), ",'"), objCustomer.MemberSecurityCode), "',"), Interaction.IIf(!objCustomer.AllowCredit, 0, 1)), ","), objCustomer.CreditLimit), ","), objCustomer.GlAccNumber), ",'"), objCustomer.CustAddress.Trim().Replace("'", "\\'")), "',"), global::Utility.Utility.gintWebStoreID), ",'"), objCustomer.AlternateCardNo), "' , '"), objCustomer.CardApproval), "','"), objCustomer.CardPinCode), "','"), objCustomer.GSTRegNo), "',"), objCustomer.EnteredBy), ",'"), Strings.Format(objCustomer.EnteredDate, "yyyy-MM-dd hh:mm:ss tt")), "') "));
					objCustomer.ActivityLog.SQLType = "INSERT";
					objCustomer.ActivityLog.TableName = "tblMemberInfo";
					objCustomer.ActivityLog.SQL = commandText;
					UtilityDAL.BuildSQLLogForWebstore(objCustomer.ActivityLog, sqlTransaction);
				}
			}
			else if (global::Utility.Utility.blnIsLoyaltyClubOn)
			{
				objCustomer.MemberID = new DALReports().GetMaxID("tblMemberInfo", "member_id", objCustomer.Shop.ShopID, sqlTransaction);
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objCustomer.status, "Activate", TextCompare: true) == 0)
				{
					string nicNo3 = Conversions.ToString(Conversions.ToInteger(Conversions.ToString(objCustomer.MemberID) + Conversions.ToString(objCustomer.Shop.ShopID)));
					objCustomer.CardPinCode = global::Utility.Utility.SymmetricEncryption.Encrypt(new CardActivationDAL().GetRandomString(nicNo3), "f");
				}
				commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("insert into tblMemberInfo(member_id,shop_id, member_no, member_ref_no, fee_exemption,  member_type_id, start_date, expiry_date, member_name, member_occupation, spouse_name, spouse_occupation,  house_address, block_address, street_address, City_Area_ID, City_ID, country, email, phone_Res, phone_Off,  phone_Mobile, status, mailing_status, group_id, card_duplicate_no, comments, member_dob, member_anni, nic_no, gender, end_date,Member_Security_Code,allow_credit,credit_limit,gl_acc_member,cust_Address,family_code,alternate_card_no , card_approval,Card_Pin_Code,GST_Reg_No, CustomerTitle , defaultbranch, Mobile_Network,Marital_Status,InvoiceNo, EnteredBy,EnteredDate)  values(" + Conversions.ToString(objCustomer.MemberID), ","), Conversions.ToString(objCustomer.Shop.ShopID)), ","), Conversions.ToString(objCustomer.MemberNo)), ","), Conversions.ToString(objCustomer.MemberRefNo)), ","), Conversions.ToString(objCustomer.FeeExemption)), ","), Conversions.ToString(objCustomer.MemberTypeID)), ",'"), Strings.Format(objCustomer.StartDate, "yyyy-MM-dd hh:mm:ss tt")), "','"), Strings.Format(objCustomer.ExpiryDate, "yyyy-MM-dd hh:mm:ss tt")), "',N'"), objCustomer.MemberName), "',N'"), objCustomer.MemberOccupation), "',N'"), objCustomer.SpouseName), "',N'"), objCustomer.SpouseOccupation), "','',N'"), objCustomer.BlockAddress), "','',"), Interaction.IIf(objCustomer.CityArea.CityAreaID <= 0, "NULL", objCustomer.CityArea.CityAreaID)), ", "), Interaction.IIf(objCustomer.CityArea.CityID <= 0, "NULL", objCustomer.CityArea.CityID)), ",N'"), objCustomer.country), "', '"), objCustomer.Email), "', "), Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objCustomer.PhoneRes, "", TextCompare: true) == 0, "NULL", "'" + objCustomer.PhoneRes + "'")), ","), Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objCustomer.PhoneOff, "", TextCompare: true) == 0, "NULL", "'" + objCustomer.PhoneOff + "'")), ","), Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objCustomer.PhoneMobile, "", TextCompare: true) == 0, "NULL", "'" + objCustomer.PhoneMobile + "'")), ",'"), objCustomer.status), "','"), objCustomer.MailingStatus), "', "), objCustomer.GroupID), ", "), objCustomer.CardDuplicateNO), ",N'"), objCustomer.Comments), "',"), Interaction.IIf(DateTime.Compare(objCustomer.MemberDOB, DateTime.MinValue) == 0, "NULL", "'" + Strings.Format(objCustomer.MemberDOB, "yyyy-MM-dd hh:mm:ss tt") + "'")), ","), Interaction.IIf(DateTime.Compare(objCustomer.MemberAnni, DateTime.MinValue) == 0, "Null", "'" + Strings.Format(objCustomer.MemberAnni, "yyyy-MM-dd hh:mm:ss tt") + "'")), ",'"), objCustomer.NICNo), "','"), objCustomer.Gender), "',"), Interaction.IIf(DateTime.Compare(objCustomer.EndDate, DateTime.MinValue) == 0, "Null", "'" + Strings.Format(objCustomer.EndDate, "yyyy-MM-dd hh:mm:ss tt") + "'")), ",'"), objCustomer.MemberSecurityCode), "',"), Interaction.IIf(!objCustomer.AllowCredit, 0, 1)), ","), objCustomer.CreditLimit), ","), objCustomer.GlAccNumber), ",N'"), objCustomer.CustAddress.Trim().Replace("'", "''")), "', '"), objCustomer.FamilyCode), "', '"), objCustomer.AlternateCardNo), "' , '"), objCustomer.CardApproval), "','"), objCustomer.CardPinCode), "','"), objCustomer.GSTRegNo), "', N'"), objCustomer.CustomerTitle), "' ,"), Interaction.IIf(objCustomer.Defaultbranch == -1, "NULL", objCustomer.Defaultbranch)), ","), objCustomer.MobileNetwork), ","), objCustomer.MaritalStatus), ",'"), objCustomer.InvoiceNo), "',"), objCustomer.EnteredBy), ",'"), Strings.Format(objCustomer.EnteredDate, "yyyy-MM-dd hh:mm:ss tt")), "') "));
				SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null);
				objCustomer.ActivityLog.SQLType = "INSERT";
				objCustomer.ActivityLog.TableName = "tblMemberInfo";
				objCustomer.ActivityLog.SQL = commandText;
				UtilityDAL.BuildSQLLog(objCustomer.ActivityLog, sqlTransaction);
				commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("insert into tblmemberinfo(member_id,shop_id, member_no, member_ref_no, fee_exemption,  member_type_id, start_date, expiry_date, member_name, member_occupation, spouse_name, spouse_occupation,  house_address, block_address, street_address, city_area_id, city_id, country, email, phone_res, phone_off,   phone_mobile, status, mailing_status, group_id, card_duplicate_no, comments, member_dob, member_anni, nic_no, gender, end_date,member_security_code,allow_credit,credit_limit,gl_acc_member,cust_address,family_code,alternate_card_no, card_approval ,card_pin_code,gst_reg_no, member_redemption_shop_id, customertitle , defaultbranch, mobile_network, candela_client_id,EnteredBy,EnteredDate )  values(" + Conversions.ToString(objCustomer.MemberID), ","), Conversions.ToString(objCustomer.Shop.ShopID)), ","), Conversions.ToString(objCustomer.MemberNo)), ","), Conversions.ToString(objCustomer.MemberRefNo)), ","), Conversions.ToString(objCustomer.FeeExemption)), ","), Conversions.ToString(objCustomer.MemberTypeID)), ",'"), Strings.Format(objCustomer.StartDate, "yyyy-MM-dd HH:mm:ss")), "','"), Strings.Format(objCustomer.ExpiryDate, "yyyy-MM-dd HH:mm:ss")), "','"), objCustomer.MemberName), "','"), objCustomer.MemberOccupation), "','"), objCustomer.SpouseName), "','"), objCustomer.SpouseOccupation), "','','"), objCustomer.BlockAddress), "','',"), Interaction.IIf(objCustomer.CityArea.CityAreaID <= 0, "NULL", objCustomer.CityArea.CityAreaID)), ", "), Interaction.IIf(objCustomer.CityArea.CityID <= 0, "NULL", objCustomer.CityArea.CityID)), ",'"), objCustomer.country), "', '"), objCustomer.Email), "', '"), objCustomer.PhoneRes), "','"), objCustomer.PhoneOff), "','"), objCustomer.PhoneMobile), "','"), objCustomer.status), "','"), objCustomer.MailingStatus), "', "), objCustomer.GroupID), ", "), objCustomer.CardDuplicateNO), ",'"), objCustomer.Comments), "',"), Interaction.IIf(DateTime.Compare(objCustomer.MemberDOB, DateTime.MinValue) == 0, "NULL", "'" + Strings.Format(objCustomer.MemberDOB, "yyyy-MM-dd HH:mm:ss") + "'")), ","), Interaction.IIf(DateTime.Compare(objCustomer.MemberAnni, DateTime.MinValue) == 0, "Null", "'" + Strings.Format(objCustomer.MemberAnni, "yyyy-MM-dd HH:mm:ss") + "'")), ",'"), objCustomer.NICNo), "','"), objCustomer.Gender), "',"), Interaction.IIf(DateTime.Compare(objCustomer.EndDate, DateTime.MinValue) == 0, "Null", "'" + Strings.Format(objCustomer.EndDate, "yyyy-MM-dd HH:mm:ss") + "'")), ",'"), objCustomer.MemberSecurityCode), "',"), Interaction.IIf(!objCustomer.AllowCredit, 0, 1)), ","), objCustomer.CreditLimit), ","), objCustomer.GlAccNumber), ",'"), objCustomer.CustAddress.Trim().Replace("'", "\\'")), "', '"), objCustomer.FamilyCode), "', '"), objCustomer.AlternateCardNo), "' , '"), objCustomer.CardApproval), "','"), objCustomer.CardPinCode), "','"), objCustomer.GSTRegNo), "',"), Interaction.IIf(string.IsNullOrEmpty(objCustomer.MemberRedemptionShopID.ToString()), "NULL", objCustomer.MemberRedemptionShopID)), ", N'"), objCustomer.CustomerTitle), "' ,"), Interaction.IIf(objCustomer.Defaultbranch == -1, "NULL", objCustomer.Defaultbranch)), ","), objCustomer.MobileNetwork), ","), global::Utility.Utility.gintWebStoreID), ","), objCustomer.EnteredBy), ",'"), Strings.Format(objCustomer.EnteredDate, "yyyy-MM-dd hh:mm:ss tt")), "') "));
				objCustomer.ActivityLog.SQLType = "INSERT";
				objCustomer.ActivityLog.TableName = "tblMemberInfo";
				objCustomer.ActivityLog.SQL = commandText;
				UtilityDAL.BuildSQLLogForWebstore(objCustomer.ActivityLog, sqlTransaction);
				long num = new DALReports().GetMaxID("tblDefMemberCardRenewal", "membercard_renewal_id", objCustomer.Shop.ShopID, sqlTransaction);
				if (objCustomer.ReNewCard)
				{
					commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("INSERT INTO tblDefMemberCardRenewal (membercard_renewal_id,Member_id,shop_id,Prev_card_status_id,PrevCard_id,Renewal_Date,Remarks,Creation_date,Modification_date)VALUES (" + Conversions.ToString(num), ","), Conversions.ToString(objCustomer.MemberID)), ","), Conversions.ToString(objCustomer.Shop.ShopID)), ","), Conversions.ToString(objCustomer.CardRenewReason)), ", Null, "), Interaction.IIf(DateTime.Compare(objCustomer.RenewDate, DateTime.MinValue) == 0, DateTime.Now, " convert(datetime,'" + Strings.Format(objCustomer.RenewDate, "dd-MMM-yyyy hh:m tt") + "',108)  ")), ",'"), objCustomer.RenewRemarks), "', '"), DateTime.Now), "',' "), DateTime.Now), "' )"));
					SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null);
					objCustomer.ActivityLog.SQLType = "INSERT";
					objCustomer.ActivityLog.TableName = "tblDefMemberCardRenewal";
					objCustomer.ActivityLog.SQL = commandText;
					UtilityDAL.BuildSQLLog(objCustomer.ActivityLog, sqlTransaction);
					commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("insert into tbldefmembercardrenewal (membercard_renewal_id,member_id,shop_id,prev_card_status_id,prevcard_id,renewal_date,remarks,creation_date,modification_date,candela_client_id)values (" + Conversions.ToString(num), ","), Conversions.ToString(objCustomer.MemberID)), ","), Conversions.ToString(objCustomer.Shop.ShopID)), ","), Conversions.ToString(objCustomer.CardRenewReason)), ", Null, "), Interaction.IIf(DateTime.Compare(objCustomer.RenewDate, DateTime.MinValue) == 0, DateTime.Now, " '" + Strings.Format(objCustomer.RenewDate, "yyyy-MM-dd HH:mm:ss") + "'")), ",'"), objCustomer.RenewRemarks), "', '"), DateTime.Now), "',' "), DateTime.Now), "',"), global::Utility.Utility.gintWebStoreID), " )"));
					objCustomer.ActivityLog.SQLType = "INSERT";
					objCustomer.ActivityLog.TableName = "tblDefMemberCardRenewal";
					objCustomer.ActivityLog.SQL = commandText;
					UtilityDAL.BuildSQLLogForWebstore(objCustomer.ActivityLog, sqlTransaction);
				}
			}
			else
			{
				objCustomer.MemberID = new DALReports().GetMaxID("tblMemberInfo", "member_id", objCustomer.Shop.ShopID, sqlTransaction);
				commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("insert into tblMemberInfo(member_id,shop_id, member_no, member_ref_no, fee_exemption,  member_type_id, start_date, expiry_date, member_name, member_occupation, spouse_name, spouse_occupation,  house_address, block_address, street_address, City_Area_ID, City_ID, country, email, phone_Res, phone_Off,   phone_Mobile, status, mailing_status, group_id, card_duplicate_no, comments, member_dob, member_anni, nic_no, gender, end_date,Member_Security_Code,allow_credit,credit_limit,gl_acc_member,cust_Address,alternate_card_no , card_approval,Card_Pin_Code,GST_Reg_No, CustomerTitle , defaultbranch,Mobile_Network,Marital_Status,InvoiceNo,EnteredBy,EnteredDate)  values(" + Conversions.ToString(objCustomer.MemberID), ","), Conversions.ToString(objCustomer.Shop.ShopID)), ","), Conversions.ToString(objCustomer.MemberNo)), ","), Conversions.ToString(objCustomer.MemberRefNo)), ","), Conversions.ToString(objCustomer.FeeExemption)), ","), Conversions.ToString(objCustomer.MemberTypeID)), ",'"), Strings.Format(objCustomer.StartDate, "yyyy-MM-dd hh:mm:ss tt")), "','"), Strings.Format(objCustomer.ExpiryDate, "yyyy-MM-dd hh:mm:ss tt")), "',N'"), objCustomer.MemberName), "',N'"), objCustomer.MemberOccupation), "',N'"), objCustomer.SpouseName), "',N'"), objCustomer.SpouseOccupation), "','',N'"), objCustomer.BlockAddress), "','',"), Interaction.IIf(objCustomer.CityArea.CityAreaID <= 0, "NULL", objCustomer.CityArea.CityAreaID)), ", "), Interaction.IIf(objCustomer.CityArea.CityID <= 0, "NULL", objCustomer.CityArea.CityID)), ",N'"), objCustomer.country), "', '"), objCustomer.Email), "', '"), objCustomer.PhoneRes), "','"), objCustomer.PhoneOff), "','"), objCustomer.PhoneMobile), "','"), objCustomer.status), "','"), objCustomer.MailingStatus), "', "), objCustomer.GroupID), ", "), objCustomer.CardDuplicateNO), ",N'"), objCustomer.Comments.Trim().Replace("'", "''")), "',"), Interaction.IIf(DateTime.Compare(objCustomer.MemberDOB, DateTime.MinValue) == 0, "NULL", "'" + Strings.Format(objCustomer.MemberDOB, "yyyy-MM-dd hh:mm:ss tt") + "'")), ","), Interaction.IIf(DateTime.Compare(objCustomer.MemberAnni, DateTime.MinValue) == 0, "Null", "'" + Strings.Format(objCustomer.MemberAnni, "yyyy-MM-dd hh:mm:ss tt") + "'")), ",'"), objCustomer.NICNo), "','"), objCustomer.Gender), "',"), Interaction.IIf(DateTime.Compare(objCustomer.EndDate, DateTime.MinValue) == 0, "Null", "'" + Strings.Format(objCustomer.EndDate, "yyyy-MM-dd hh:mm:ss tt") + "'")), ",'"), objCustomer.MemberSecurityCode), "',"), Interaction.IIf(!objCustomer.AllowCredit, 0, 1)), ","), objCustomer.CreditLimit), ","), objCustomer.GlAccNumber), ",N'"), objCustomer.CustAddress.Trim().Replace("'", "''")), "','"), objCustomer.AlternateCardNo), "' , '"), objCustomer.CardApproval), "' ,'"), objCustomer.CardPinCode), "','"), objCustomer.GSTRegNo), "', N'"), objCustomer.CustomerTitle), "' , "), Interaction.IIf(objCustomer.Defaultbranch == -1, "NULL", objCustomer.Defaultbranch)), ","), objCustomer.MobileNetwork), ","), objCustomer.MaritalStatus), ",'"), objCustomer.InvoiceNo), "',"), objCustomer.EnteredBy), ",'"), Strings.Format(objCustomer.EnteredDate, "yyyy-MM-dd hh:mm:ss tt")), "') "));
				SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null);
				objCustomer.ActivityLog.SQLType = "INSERT";
				objCustomer.ActivityLog.TableName = "tblMemberInfo";
				objCustomer.ActivityLog.SQL = commandText;
				UtilityDAL.BuildSQLLog(objCustomer.ActivityLog, sqlTransaction);
				commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("insert into tblmemberinfo(member_id,shop_id, member_no, member_ref_no, fee_exemption,  member_type_id, start_date, expiry_date, member_name, member_occupation, spouse_name, spouse_occupation,  house_address, block_address, street_address, city_area_id, city_id, country, email, phone_res, phone_off,   phone_mobile, status, mailing_status, group_id, card_duplicate_no, comments, member_dob, member_anni, nic_no, gender, end_date,member_security_code,allow_credit,credit_limit,gl_acc_member,cust_address,alternate_card_no , card_approval,card_pin_code,gst_reg_no, member_redemption_shop_id, customertitle , defaultbranch, mobile_network, candela_client_id,EnteredBy,EnteredDate)  values(" + Conversions.ToString(objCustomer.MemberID), ","), Conversions.ToString(objCustomer.Shop.ShopID)), ","), Conversions.ToString(objCustomer.MemberNo)), ","), Conversions.ToString(objCustomer.MemberRefNo)), ","), Conversions.ToString(objCustomer.FeeExemption)), ","), Conversions.ToString(objCustomer.MemberTypeID)), ",'"), Strings.Format(objCustomer.StartDate, "yyyy-MM-dd HH:mm:ss")), "','"), Strings.Format(objCustomer.ExpiryDate, "yyyy-MM-dd HH:mm:ss")), "','"), objCustomer.MemberName), "','"), objCustomer.MemberOccupation), "','"), objCustomer.SpouseName), "','"), objCustomer.SpouseOccupation), "','','"), objCustomer.BlockAddress), "','',"), Interaction.IIf(objCustomer.CityArea.CityAreaID <= 0, "NULL", objCustomer.CityArea.CityAreaID)), ", "), Interaction.IIf(objCustomer.CityArea.CityID <= 0, "NULL", objCustomer.CityArea.CityID)), ",'"), objCustomer.country), "', '"), objCustomer.Email), "', '"), objCustomer.PhoneRes), "','"), objCustomer.PhoneOff), "','"), objCustomer.PhoneMobile), "','"), objCustomer.status), "','"), objCustomer.MailingStatus), "', "), objCustomer.GroupID), ", "), objCustomer.CardDuplicateNO), ",'"), objCustomer.Comments.Trim().Replace("'", "\\'")), "',"), Interaction.IIf(DateTime.Compare(objCustomer.MemberDOB, DateTime.MinValue) == 0, "NULL", "'" + Strings.Format(objCustomer.MemberDOB, "yyyy-MM-dd HH:mm:ss") + "'")), ","), Interaction.IIf(DateTime.Compare(objCustomer.MemberAnni, DateTime.MinValue) == 0, "Null", "'" + Strings.Format(objCustomer.MemberAnni, "yyyy-MM-dd HH:mm:ss") + "'")), ",'"), objCustomer.NICNo), "','"), objCustomer.Gender), "',"), Interaction.IIf(DateTime.Compare(objCustomer.EndDate, DateTime.MinValue) == 0, "Null", "'" + Strings.Format(objCustomer.EndDate, "yyyy-MM-dd HH:mm:ss") + "'")), ",'"), objCustomer.MemberSecurityCode), "',"), Interaction.IIf(!objCustomer.AllowCredit, 0, 1)), ","), objCustomer.CreditLimit), ","), objCustomer.GlAccNumber), ",'"), objCustomer.CustAddress.Trim().Replace("'", "\\'")), "','"), objCustomer.AlternateCardNo), "' , '"), objCustomer.CardApproval), "','"), objCustomer.CardPinCode), "','"), objCustomer.GSTRegNo), "',"), Interaction.IIf(string.IsNullOrEmpty(objCustomer.MemberRedemptionShopID.ToString()), "NULL", objCustomer.MemberRedemptionShopID)), ", N'"), objCustomer.CustomerTitle), "' ,"), Interaction.IIf(objCustomer.Defaultbranch == -1, "NULL", objCustomer.Defaultbranch)), ","), objCustomer.MobileNetwork), ","), global::Utility.Utility.gintWebStoreID), ","), objCustomer.MobileNetwork), ","), objCustomer.MaritalStatus), ",'"), objCustomer.InvoiceNo), "',"), objCustomer.EnteredBy), ",'"), Strings.Format(objCustomer.EnteredDate, "yyyy-MM-dd hh:mm:ss tt")), "') "));
				objCustomer.ActivityLog.SQLType = "INSERT";
				objCustomer.ActivityLog.TableName = "tblMemberInfo";
				objCustomer.ActivityLog.SQL = commandText;
				UtilityDAL.BuildSQLLogForWebstore(objCustomer.ActivityLog, sqlTransaction);
			}
			if ((objCustomer.AlternateCardNo.ToString().Trim().ToUpper()
				.EndsWith("-R0E0D?") && ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objCustomer.CardPinCode.ToString().Trim(), string.Empty, TextCompare: true) == 0) | (objCustomer.CardPinCode.ToString().Trim().Length < 2))) ? true : false)
			{
				string nicNo4 = Conversions.ToString(Conversions.ToInteger(Conversions.ToString(objCustomer.MemberID) + Conversions.ToString(objCustomer.Shop.ShopID)));
				objCustomer.CardPinCode = global::Utility.Utility.SymmetricEncryption.Encrypt(new CardActivationDAL().GetRandomString(nicNo4), "f");
			}
			commandText = "update  tbldefshops  set last_membership_no =last_membership_no + 1  where shop_id = " + Conversions.ToString(objCustomer.Shop.ShopID);
			SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null);
			objCustomer.ActivityLog.SQLType = "Update";
			objCustomer.ActivityLog.TableName = "tbldefshops";
			objCustomer.ActivityLog.SQL = commandText;
			UtilityDAL.BuildSQLLog(objCustomer.ActivityLog, sqlTransaction);
			DateTime openingDate = objCustomer.OpeningDate;
			if (objCustomer.AllowCredit)
			{
				if (!DatalogEntery)
				{
					commandText = "insert into tblMemberClosing (member_id, shop_id , closing_date, closing_balance,transcation_time) values (" + Conversions.ToString(objCustomer.MemberID) + "," + Conversions.ToString(objCustomer.Shop.ShopID) + ",'" + Strings.Format(openingDate, "yyyy-MM-dd hh:mm:ss tt") + "'," + Conversions.ToString(objCustomer.OpeningBalance) + ", '" + Strings.Format(openingDate, "yyyy-MM-dd hh:mm:ss tt") + "') Select Ident_Current('tblMemberClosing')";
					int num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null));
				}
				else
				{
					int maxID = new DALReports().GetMaxID("tblMemberClosing", "member_closing_id", objCustomer.Shop.ShopID, sqlTransaction);
					commandText = "insert into tblMemberClosing (member_closing_id,member_id, shop_id , closing_date, closing_balance,transcation_time) values (" + Conversions.ToString(maxID) + "," + Conversions.ToString(objCustomer.MemberID) + "," + Conversions.ToString(objCustomer.Shop.ShopID) + ",'" + Strings.Format(openingDate, "yyyy-MM-dd hh:mm:ss tt") + "'," + Conversions.ToString(objCustomer.OpeningBalance) + ", '" + Strings.Format(openingDate, "yyyy-MM-dd hh:mm:ss tt") + "')";
					string commandText4 = commandText;
					long RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText4, null, ref RecrodAffected);
				}
				objCustomer.ActivityLog.SQLType = "insert";
				objCustomer.ActivityLog.TableName = "tblMemberClosing";
				objCustomer.ActivityLog.SQL = commandText;
				UtilityDAL.BuildSQLLog(objCustomer.ActivityLog, sqlTransaction);
			}
			funcSaveMemberAccountInfo(ref objCustomer, sqlTransaction);
			if (Conversions.ToBoolean(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("integrated_with_gl"), "f")))
			{
				if (Conversions.ToDouble(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f")) == 1.0)
				{
					if (Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("IsAutoCreateCusSuppinGL")))
					{
						SaveCustomerInGL(ref objCustomer, sqlTransaction);
						MapCustomer(ref objCustomer, sqlTransaction);
					}
				}
				else if (user.GroupInfo.GroupType != 1 && Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("IsAutoCreateCusSuppinGL")) && !user.ShopInfo.IsReplicatedShop)
				{
					SaveCustomerInGL(ref objCustomer, sqlTransaction);
					MapCustomer(ref objCustomer, sqlTransaction);
				}
			}
			objCustomer.ActivityLog.FormAction = "Save";
			objCustomer.ActivityLog.LogRef = Conversions.ToString(objCustomer.MemberID);
			objCustomer.ActivityLog.RefType = "Customer ID";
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

	public bool UpdateCustomerFromOnlineFetch(Customer objCustomer)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		string empty = string.Empty;
		try
		{
			empty = "UPDATE tblMemberInfo SET tblMemberInfo.expiry_date = '" + Conversions.ToString(objCustomer.ExpiryDate) + "',tblMemberInfo.Card_Pin_Code='" + objCustomer.CardPinCode + "' WHERE tblMemberInfo.member_id= " + Conversions.ToString(objCustomer.MemberID) + " and shop_id=" + Conversions.ToString(objCustomer.Shop.ShopID) + "";
			SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null);
			objCustomer.ActivityLog.SQLType = "Update";
			objCustomer.ActivityLog.TableName = "tblMemberInfo";
			objCustomer.ActivityLog.SQL = empty;
			objCustomer.ActivityLog.ShopID = 0;
			UtilityDAL.BuildSQLLog(objCustomer.ActivityLog, sqlTransaction);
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

	public bool DeleteCustomerFromLocalDBWhenOnlineWriteFailed(Customer objCustomer)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		string empty = string.Empty;
		try
		{
			empty = "Delete from tblMemberInfo WHERE tblMemberInfo.member_id= " + Conversions.ToString(objCustomer.MemberID) + " and shop_id=" + Conversions.ToString(objCustomer.Shop.ShopID) + "";
			SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null);
			objCustomer.ActivityLog.SQLType = "Delete";
			objCustomer.ActivityLog.TableName = "tblMemberInfo";
			objCustomer.ActivityLog.SQL = empty;
			objCustomer.ActivityLog.ShopID = 0;
			UtilityDAL.BuildSQLLog(objCustomer.ActivityLog, sqlTransaction);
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

	public bool AddBulkCardInfo(List<Customer> objCustomer)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		checked
		{
			try
			{
				string text = string.Empty;
				foreach (Customer item in objCustomer)
				{
					DateTime openingDate = item.OpeningDate;
					int num;
					string text2;
					if (!DatalogEntery)
					{
						text2 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("insert into tblMemberInfo(shop_id, member_no,member_type_id, start_date, expiry_date, member_name, City_Area_ID, City_ID, country,status, mailing_status, group_id, card_duplicate_no, end_date,Member_Security_Code,allow_credit,credit_limit)  values(" + Conversions.ToString(item.Shop.ShopID), ","), Conversions.ToString(item.MemberNo)), ","), Conversions.ToString(item.MemberTypeID)), ",'"), Strings.Format(item.StartDate, "dd/MMM/yyyy")), "','"), Strings.Format(item.ExpiryDate, "dd/MMM/yyyy")), "','"), item.MemberName), "',"), ""), Conversions.ToString(item.CityArea.CityAreaID)), ","), Conversions.ToString(item.CityArea.CityID)), ",'"), item.country), "','"), item.status), "',"), Conversions.ToString(item.MailingStatus)), ","), Conversions.ToString(item.GroupID)), ", "), Conversions.ToString(item.CardDuplicateNO)), ","), Interaction.IIf(DateTime.Compare(item.EndDate, DateTime.MinValue) == 0, "Null", "'" + Conversions.ToString(item.EndDate) + "'")), ", '"), item.MemberSecurityCode), "', "), Interaction.IIf(!item.AllowCredit, 0, 1)), ", "), item.CreditLimit), ")"));
						text2 += "  Select ident_current('tblMemberInfo')";
						num = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text2, null)));
						item.ActivityLog.SQLType = "INSERT";
						item.ActivityLog.TableName = "tblMemberInfo";
						item.ActivityLog.SQL = text2;
						UtilityDAL.BuildSQLLog(item.ActivityLog, sqlTransaction);
						text2 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("insert into tblmemberinfo(shop_id, member_no,member_type_id, start_date, expiry_date, member_name, city_area_id, city_id, country,status, mailing_status, group_id, card_duplicate_no, end_date,member_security_code,candela_client_id,allow_credit,credit_limit)  values(" + Conversions.ToString(item.Shop.ShopID), ","), Conversions.ToString(item.MemberNo)), ","), Conversions.ToString(item.MemberTypeID)), ",'"), Strings.Format(item.StartDate, "yyyy-MM-dd HH:mm:ss")), "','"), Strings.Format(item.ExpiryDate, "yyyy-MM-dd HH:mm:ss")), "','"), item.MemberName), "',"), ""), Conversions.ToString(item.CityArea.CityAreaID)), ","), Conversions.ToString(item.CityArea.CityID)), ",'"), item.country), "','"), item.status), "',"), Conversions.ToString(item.MailingStatus)), ","), Conversions.ToString(item.GroupID)), ", "), Conversions.ToString(item.CardDuplicateNO)), ","), Interaction.IIf(DateTime.Compare(item.EndDate, DateTime.MinValue) == 0, "Null", "'" + Conversions.ToString(item.EndDate) + "'")), ", '"), item.MemberSecurityCode), "',"), global::Utility.Utility.gintWebStoreID), ", "), Interaction.IIf(!item.AllowCredit, 0, 1)), ", "), item.CreditLimit), ")"));
					}
					else
					{
						num = new DALReports().GetMaxID("tblMemberInfo", "member_id", item.Shop.ShopID, sqlTransaction);
						text2 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("insert into tblMemberInfo(member_id,shop_id, member_no,member_type_id, start_date, expiry_date, member_name, City_Area_ID, City_ID, country,status, mailing_status, group_id, card_duplicate_no, end_date,Member_Security_Code,allow_credit,credit_limit)  values(" + Conversions.ToString(num), ","), Conversions.ToString(item.Shop.ShopID)), ","), Conversions.ToString(item.MemberNo)), ","), Conversions.ToString(item.MemberTypeID)), ",'"), Strings.Format(item.StartDate, "dd/MMM/yyyy")), "','"), Strings.Format(item.ExpiryDate, "dd/MMM/yyyy")), "','"), item.MemberName), "',"), ""), Conversions.ToString(item.CityArea.CityAreaID)), ","), Conversions.ToString(item.CityArea.CityID)), ",'"), item.country), "','"), item.status), "',"), Conversions.ToString(item.MailingStatus)), ","), Conversions.ToString(item.GroupID)), ", "), Conversions.ToString(item.CardDuplicateNO)), ","), Interaction.IIf(DateTime.Compare(item.EndDate, DateTime.MinValue) == 0, "Null", "'" + Conversions.ToString(item.EndDate) + "'")), ", '"), item.MemberSecurityCode), "', "), Interaction.IIf(!item.AllowCredit, 0, 1)), ", "), item.CreditLimit), ")"));
						string commandText = text2;
						long RecrodAffected = 0L;
						SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(item.status, "Activate", TextCompare: true) == 0)
						{
							string nicNo = Conversions.ToString(Conversions.ToInteger(Conversions.ToString(num) + Conversions.ToString(item.Shop.ShopID)));
							item.CardPinCode = global::Utility.Utility.SymmetricEncryption.Encrypt(new CardActivationDAL().GetRandomString(nicNo), "f");
							text2 = "Update tblMemberInfo set Card_Pin_Code = '" + item.CardPinCode + "', Card_approval= 1 where Member_id = " + Conversions.ToString(num) + " AND Shop_id = " + Conversions.ToString(item.Shop.ShopID) + " ";
							string commandText2 = text2;
							RecrodAffected = 0L;
							SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected);
						}
						item.ActivityLog.SQLType = "INSERT";
						item.ActivityLog.TableName = "tblMemberInfo";
						item.ActivityLog.SQL = text2;
						UtilityDAL.BuildSQLLog(item.ActivityLog, sqlTransaction);
						text2 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("insert into tblmemberinfo(member_id,shop_id, member_no,member_type_id, start_date, expiry_date, member_name, city_area_id, city_id, country,status, mailing_status, group_id, card_duplicate_no, end_date,member_security_code,candela_client_id,allow_credit,credit_limit)  values(" + Conversions.ToString(num), ","), Conversions.ToString(item.Shop.ShopID)), ","), Conversions.ToString(item.MemberNo)), ","), Conversions.ToString(item.MemberTypeID)), ",'"), Strings.Format(item.StartDate, "yyyy-MM-dd HH:mm:ss")), "','"), Strings.Format(item.ExpiryDate, "yyyy-MM-dd HH:mm:ss")), "','"), item.MemberName), "',"), ""), Conversions.ToString(item.CityArea.CityAreaID)), ","), Conversions.ToString(item.CityArea.CityID)), ",'"), item.country), "','"), item.status), "',"), Conversions.ToString(item.MailingStatus)), ","), Conversions.ToString(item.GroupID)), ", "), Conversions.ToString(item.CardDuplicateNO)), ","), Interaction.IIf(DateTime.Compare(item.EndDate, DateTime.MinValue) == 0, "Null", "'" + Conversions.ToString(item.EndDate) + "'")), ", '"), item.MemberSecurityCode), "',"), global::Utility.Utility.gintWebStoreID), ", "), Interaction.IIf(!item.AllowCredit, 0, 1)), ", "), item.CreditLimit), ")"));
					}
					item.ActivityLog.SQLType = "INSERT";
					item.ActivityLog.TableName = "tblMemberInfo";
					item.ActivityLog.SQL = text2;
					UtilityDAL.BuildSQLLogForWebstore(item.ActivityLog, sqlTransaction);
					if (item.AllowCredit)
					{
						if (!DatalogEntery)
						{
							text2 = "insert into tblMemberClosing (member_id, shop_id , closing_date, closing_balance,transcation_time) values (" + Conversions.ToString(num) + "," + Conversions.ToString(item.Shop.ShopID) + ",'" + Strings.Format(openingDate, "yyyy-MM-dd hh:mm:ss tt") + "'," + Conversions.ToString(item.OpeningBalance) + ", '" + Strings.Format(openingDate, "yyyy-MM-dd hh:mm:ss tt") + "') Select Ident_Current('tblMemberClosing')";
							int num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text2, null));
						}
						else
						{
							int maxID = new DALReports().GetMaxID("tblMemberClosing", "member_closing_id", item.Shop.ShopID, sqlTransaction);
							text2 = "insert into tblMemberClosing (member_closing_id,member_id, shop_id , closing_date, closing_balance,transcation_time) values (" + Conversions.ToString(maxID) + "," + Conversions.ToString(num) + "," + Conversions.ToString(item.Shop.ShopID) + ",'" + Strings.Format(openingDate, "yyyy-MM-dd hh:mm:ss tt") + "'," + Conversions.ToString(item.OpeningBalance) + ", '" + Strings.Format(openingDate, "yyyy-MM-dd hh:mm:ss tt") + "')";
							string commandText3 = text2;
							long RecrodAffected = 0L;
							SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText3, null, ref RecrodAffected);
						}
						item.ActivityLog.SQLType = "insert";
						item.ActivityLog.TableName = "tblMemberClosing";
						item.ActivityLog.SQL = text2;
						UtilityDAL.BuildSQLLog(item.ActivityLog, sqlTransaction);
					}
					text = text + Conversions.ToString(num) + ",";
				}
				if (text.Length > 0)
				{
					text = text.Remove(text.Length - 1, 1);
				}
				try
				{
					text = Strings.Mid(text, 1, Strings.InStr(text, ",", CompareMethod.Text) - 1) + " to " + Strings.Mid(text, Strings.InStrRev(text, ",", text.Length, CompareMethod.Text) + 1, text.Length);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					ProjectData.ClearProjectError();
				}
				int num3 = 0;
				foreach (Customer item2 in objCustomer)
				{
					string text2 = "update  tbldefshops  set last_membership_no =" + Conversions.ToString(item2.MemberNo + 1) + " where shop_id = " + Conversions.ToString(item2.Shop.ShopID);
					SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text2, null);
					item2.ActivityLog.SQLType = "Update";
					item2.ActivityLog.TableName = "tbldefshops";
					item2.ActivityLog.SQL = text2;
					UtilityDAL.BuildSQLLog(item2.ActivityLog, sqlTransaction);
					text2 = "update  tbldefshops  set last_membership_no =" + Conversions.ToString(item2.MemberNo + 1) + " where candela_client_id = " + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + " and shop_id = " + Conversions.ToString(item2.Shop.ShopID);
					item2.ActivityLog.SQLType = "Update";
					item2.ActivityLog.TableName = "tbldefshops";
					item2.ActivityLog.SQL = text2;
					UtilityDAL.BuildSQLLogForWebstore(item2.ActivityLog, sqlTransaction);
					num3++;
					if (num3 == 1)
					{
						item2.ActivityLog.FormAction = "Save";
						item2.ActivityLog.LogRef = text;
						item2.ActivityLog.RefType = "Customer IDs";
						UtilityDAL.BuildActivityLog(item2.ActivityLog, sqlTransaction);
					}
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
			catch (Exception ex5)
			{
				ProjectData.SetProjectError(ex5);
				Exception ex6 = ex5;
				sqlTransaction.Rollback();
				throw ex6;
			}
			finally
			{
				sqlConnection.Close();
			}
		}
	}

	public bool GetMemberFeeInfo(Customer ObjCustomer)
	{
		try
		{
			string commandText = "SELECT membership_card_expiry, membership_fee, renewal_fee FROM tblMushroomCommon";
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader.HasRows)
				{
					while (sqlDataReader.Read())
					{
						ObjCustomer.ExpiryDate = Convert.ToDateTime(RuntimeHelpers.GetObjectValue(sqlDataReader["membership_card_expiry"]));
						ObjCustomer.RenewFee = Convert.ToDouble(RuntimeHelpers.GetObjectValue(sqlDataReader["renewal_fee"]));
						ObjCustomer.MmebershipFee = Convert.ToDouble(RuntimeHelpers.GetObjectValue(sqlDataReader["membership_fee"]));
					}
				}
				else
				{
					ObjCustomer.EndDate = DateTime.Now;
					ObjCustomer.MmebershipFee = 0.0;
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

	public bool GetMemberFeeInfoForCustHelp(Customer ObjCustomer)
	{
		try
		{
			string commandText = "SELECT membership_card_expiry, membership_fee, renewal_fee FROM tblMushroomCommon";
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader.HasRows)
				{
					while (sqlDataReader.Read())
					{
						ObjCustomer.RenewFee = Convert.ToDouble(RuntimeHelpers.GetObjectValue(sqlDataReader["renewal_fee"]));
						ObjCustomer.MmebershipFee = Convert.ToDouble(RuntimeHelpers.GetObjectValue(sqlDataReader["membership_fee"]));
					}
				}
				else
				{
					ObjCustomer.MmebershipFee = 0.0;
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

	public bool GetReferencesInfo(Customer ObjCustomer)
	{
		try
		{
			string commandText = "SELECT member_no, member_name, phone_Res  From tblMemberInfo  Where (member_no ='" + Conversions.ToString(ObjCustomer.MemberRefNo) + "')";
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (!sqlDataReader.HasRows)
				{
					return false;
				}
				while (sqlDataReader.Read())
				{
					ObjCustomer.CustomerRefName = Convert.ToString(RuntimeHelpers.GetObjectValue(sqlDataReader["member_no"]));
					ObjCustomer.RefPhoneRes = Convert.ToString(RuntimeHelpers.GetObjectValue(sqlDataReader["phone_Res"]));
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

	public DataTable GetAll(string WhereClause = "", string SubClause = "", string condition = "")
	{
		try
		{
			string text = string.Empty;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(condition, "OnLoad", TextCompare: true) == 0)
			{
				text = " Top(10) ";
			}
			string text2 = "select " + text + " tblMemberInfo.member_id [Member Id], RIGHT('000' + tblDefShops.ShopMembershipCode, 3) + '-' + RIGHT('000000' + CONVERT(varchar(6), tblMemberInfo.member_no), 6) + '-' + RIGHT('00' + CONVERT(varchar(2), tblMemberInfo.card_duplicate_no), 2) AS [Customer No], tblMemberInfo.member_no [Member No], tblDefShops.ShopMembershipCode as [Shop Code],tblMemberInfo.member_name [Member Name],tblMemberInfo.spouse_name [Spouse Name],tblMemberInfo.shop_id [Shop Id],tblMemberInfo.member_ref_no [Member Ref No],tblMemberInfo.fee_exemption [Fee Exemption], tblMemberInfo.member_type_id [Member Type Id],tblMemberInfo.start_date [Start date],tblMemberInfo.expiry_date [Expiry Date],tblMemberInfo.member_occupation [Member Occupation],tblMemberInfo.spouse_occupation [Spouse Occupation],  tblMemberInfo.house_address [House Address],tblMemberInfo.block_address [Block Address],tblMemberInfo.street_address [Street Address],tblMemberInfo.city_ID [City Id],tblMemberInfo.City_Area_ID [City Area Id],tblMemberInfo.country,email [Country Email], tblMemberInfo.phone_Res [Phone Res],tblMemberInfo.phone_Off [Phone Off], tblMemberInfo.phone_Mobile [Phone Mobile],tblMemberInfo.status [Status],tblMemberInfo.mailing_status [Mailing Status],tblMemberInfo.group_id [Group Id],tblMemberInfo.card_duplicate_no [Card Duplicate No],tblMemberInfo.comments [Comments], tblMemberInfo.member_dob [Member Dob],tblMemberInfo.member_anni [Member Anni],tblMemberInfo.nic_no [NIC No],tblMemberInfo.gender [Gender],tblMemberInfo.end_date [End Date],tblMemberInfo.Member_Security_Code [Member Security Code],tblMemberInfo.credit_limit [Credit Limit],tblMemberInfo.allow_credit [Allow Credit],tblMemberInfo.cust_Address [Cust Address], tblMemberInfo.member_redemption_shop_id [Member Redemption Sop ID],tblMemberInfo.gl_acc_member [GL Account No],tblMemberInfo.family_code [Family Code],tblMemberInfo.alternate_card_no [Alternate Card No],tblmemberinfo.GST_Reg_NO as [GST Reg No],ThirdPrtyIntg as [Third Party Integration], CustomerTitle as [Customer Title], Mobile_Network as [Mobile Net], DefaultBranch, isnull(cboTableCollection.engl_us,'') as [Mobile Network],isnull(ctcMaritalStatus.engl_us,'') as [Marital Status], isnull(invoiceno,'') as [Invoice No], marital_status as [MaritalStatusId] , tblDefMemberTypes.field_name [Customer Type]  from tblMemberInfo INNER JOIN tblDefShops ON tblMemberInfo.shop_id = tblDefShops.shop_id  INNER JOIN tblDefMemberTypes ON tblMemberInfo.member_type_id = tblDefMemberTypes.member_type_id  Left Outer Join (Select cboID, engl_us from cboTableCollection Where CboTableName = 'cboMobileNetworks' ) cboTableCollection on cboTableCollection.cboID = tblMemberInfo.Mobile_Network  Left Outer Join (Select cboID, engl_us from cboTableCollection Where CboTableName = 'cboMaritalStatus' ) ctcMaritalStatus on ctcMaritalStatus.cboID = tblMemberInfo.Marital_Status ";
			text2 += SubClause;
			text2 += WhereClause;
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(text2, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.FetchCustomersList.ToString());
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

	public string GetPrevCustomerCode(string CustomerCode)
	{
		try
		{
			string result = default(string);
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(commandText: (!Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("IsMembershipSecurity"), "True", TextCompare: true) == 0, true, false), true, TextCompare: true)) ? ("SELECT RIGHT('000' + tblDefShops.ShopMembershipCode, 3) + '-' + RIGHT('000000' + CONVERT(varchar(6),   tblMemberInfo.member_no), 6) + '-' + CONVERT(varchar(2), tblDefMemberTypes.percentage_code) + '-' + RIGHT('0' + CONVERT(varchar(2),  tblMemberInfo.card_duplicate_no), 2) AS [Customer No] FROM  tblMemberInfo INNER JOIN  tblDefShops ON tblMemberInfo.shop_id = tblDefShops.shop_id INNER JOIN  tblDefMemberTypes ON tblMemberInfo.member_type_id = tblDefMemberTypes.member_type_id  Where RIGHT('000000' + CONVERT(varchar(6), tblMemberInfo.member_no), 6) + '-' + RIGHT('0' + CONVERT(varchar(2), tblMemberInfo.card_duplicate_no), 2)='" + CustomerCode + "'") : (" SELECT RIGHT('000' + tbldefshops.ShopMembershipCode, 3) + '-' +   RIGHT('000000' + CONVERT(varchar(6), tblMemberInfo.member_no), 6) + '-' +   RIGHT('0' + CONVERT(varchar(2), tblMemberInfo.card_duplicate_no), 2) +   Isnull(tblMemberInfo.Member_Security_Code,'') AS [Customer No]  FROM  tblMemberInfo INNER JOIN  tblDefShops ON tblMemberInfo.shop_id = tblDefShops.shop_id   INNER JOIN  tblDefMemberTypes ON tblMemberInfo.member_type_id = tblDefMemberTypes.member_type_id   Where RIGHT('000000' + CONVERT(varchar(6), tblMemberInfo.member_no), 6) + '-' +   RIGHT('0' + CONVERT(varchar(2), tblMemberInfo.card_duplicate_no), 2) ='" + CustomerCode + "'"), connectionString: SQLHelper.CON_STR, commandType: CommandType.Text, commandParameters: null))
			{
				if (sqlDataReader.HasRows)
				{
					while (sqlDataReader.Read())
					{
						result = sqlDataReader["Customer No"].ToString();
					}
				}
				else
				{
					result = "";
				}
			}
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public DataTable GetCustomerTitles()
	{
		string selectCommandText = " select distinct CustomerTitle as CustomerTitle from tblMemberInfo where CustomerTitle is not null and CustomerTitle <> '' ";
		try
		{
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable();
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

	public DataTable GetAllFor_MemberAddressBlock(Customer objModal)
	{
		string text = "";
		try
		{
			string text2 = "SELECT tblMemberInfo.member_id [Member Id],tblMemberInfo.shop_id [shop Id],CASE WHEN  mailing_status = 0 THEN convert(bit,1) ELSE convert(bit,0) END [Block], tblMemberInfo.member_no [Member No],tblMemberInfo.member_name [Member Name], tblMemberInfo.spouse_name [Spouse Name],  tblMemberInfo.phone_Res [Phone Residance], tblMemberInfo.phone_Off [Phone Office],   tblMemberInfo.phone_Mobile [Phone Mobile], tblDefCityAreas.field_name AS  [Area], tblDefCities.field_name AS [City],tblMemberInfo.Cust_address [Address] FROM tblMemberInfo   LEFT OUTER JOIN tblDefCities ON tblMemberInfo.city_ID = tblDefCities.city_id LEFT OUTER JOIN  tblDefCityAreas  ON tblMemberInfo.City_Area_ID = tblDefCityAreas.City_Area_ID";
			if (objModal.SingleSearch)
			{
				text = " WHERE tblmemberinfo.shop_id= " + Conversions.ToString(objModal.Shop.ShopID) + "";
				if (objModal.MemberID != 0)
				{
					text = text + " and tblmemberinfo.member_id = " + Conversions.ToString(objModal.MemberID) + "";
				}
				if (objModal.MailingStatus >= 0)
				{
					text = text + " and mailing_status =" + Conversions.ToString(objModal.MailingStatus) + "";
				}
			}
			else if (!objModal.SingleSearch)
			{
				if ((objModal.MemberName.Length > 0 && objModal.ExactValue) ? true : false)
				{
					text = " where tblMemberInfo.member_name=N'" + objModal.MemberName + "'";
				}
				else if ((objModal.MemberName.Length > 0 && !objModal.ExactValue) ? true : false)
				{
					text = " where tblMemberInfo.member_name  like  N'%" + objModal.MemberName + "%'";
				}
				if ((objModal.CustAddress.Length > 0 && objModal.ExactValue) ? true : false)
				{
					text = " where tblMemberInfo.Cust_address= N'" + objModal.CustAddress.Trim().Replace("'", "''") + "'";
				}
				else if ((objModal.CustAddress.Length > 0 && !objModal.ExactValue) ? true : false)
				{
					text = " where tblMemberInfo.Cust_address like  N'%" + objModal.CustAddress.Trim().Replace("'", "''") + "%'";
				}
				if ((objModal.PhoneOff.Length > 0 && objModal.ExactValue) ? true : false)
				{
					text = " where tblMemberInfo.phone_Off ='" + objModal.PhoneOff + "'";
				}
				else if ((objModal.PhoneOff.Length > 0 && !objModal.ExactValue) ? true : false)
				{
					text = " where tblMemberInfo.phone_Off  like  '%" + objModal.PhoneOff + "%'";
				}
				if ((objModal.PhoneRes.Length > 0 && objModal.ExactValue) ? true : false)
				{
					text = " where tblMemberInfo.phone_Res='" + objModal.PhoneRes + "'";
				}
				else if ((objModal.PhoneRes.Length > 0 && !objModal.ExactValue) ? true : false)
				{
					text = " where tblMemberInfo.phone_Res like  '%" + objModal.PhoneRes + "%'";
				}
			}
			text2 += text;
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(text2, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.FetchCustomersList.ToString());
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

	public DataTable GetAll(Customer ObjCustomer)
	{
		string text = "Active";
		string text2 = "";
		try
		{
			string text3 = "SELECT tblMemberInfo.member_id as [Member Id], RIGHT('000' + tblDefShops.ShopMembershipCode, 3) + '-' + RIGHT('000000' + CONVERT(varchar(6), tblMemberInfo.member_no), 6) + '-' + RIGHT('00' + CONVERT(varchar(2), tblMemberInfo.card_duplicate_no),  2) AS [Customer No] ,  tblMemberInfo.member_name [Member Name], tblDefShops.shop_name [Shop Name], CASE WHEN len(tblMemberInfo.member_no) = 1 THEN '00000' + CONVERT(varchar(20), tblMemberInfo.member_no) WHEN len(tblMemberInfo.member_no) = 2 THEN '0000' + CONVERT(varchar(20), tblMemberInfo.member_no) WHEN len(tblMemberInfo.member_no) = 3 THEN '000' + CONVERT(varchar(20), tblMemberInfo.member_no) WHEN len(tblMemberInfo.member_no) = 4 THEN '00' +CONVERT(varchar(20), tblMemberInfo.member_no) WHEN len(tblMemberInfo.member_no) = 5 THEN '0' + CONVERT(varchar(20),tblMemberInfo.member_no) ELSE CONVERT(varchar(20), tblMemberInfo.member_no) END + '-' + tblDefMemberTypes.percentage_code + '-' + CASE WHEN tblMemberInfo.card_duplicate_no < 10 THEN '0' + CONVERT(varchar(20), tblMemberInfo.card_duplicate_no) ELSE CONVERT(varchar(20), tblMemberInfo.card_duplicate_no) END AS [Member No String],tblMemberInfo.start_date [Start Date], tblMemberInfo.expiry_date as [Expiry Date], tblDefMemberGroups.title [Field Name],CASE When (isnull(tblmemberinfo.end_date,GETDATE()+1) >= DATEADD(dd, 0, DATEDIFF(dd, 0, getdate()))) THEN  tblMemberInfo.status  ELSE 'Expired'  END AS Status,convert(bit,0) AS [Print Card], tblDefShops.shop_id [shop id] FROM tblMemberInfo INNER JOIN tblDefShops ON tblMemberInfo.shop_id = tblDefShops.shop_id INNER JOIN (SELECT  CboID as ID, " + global::Utility.Utility.gstrSystemLanguage + " as title   FROM  cboTableCollection  WHERE CboTableName = 'tblDefMamberShipGroups') AS tblDefMemberGroups ON tblMemberInfo.group_id = tblDefMemberGroups.ID INNER JOIN tblDefMemberTypes ON tblMemberInfo.member_type_id = tblDefMemberTypes.member_type_id";
			text2 = ((ObjCustomer.MemberNo != 0) ? (" WHERE tblmemberinfo.shop_id= " + Conversions.ToString(ObjCustomer.Shop.ShopID) + " and tblmemberinfo.member_id = " + Conversions.ToString(ObjCustomer.MemberID) + "") : "");
			if ((ObjCustomer.OnlyApplied && ObjCustomer.MemberNo == 0) ? true : false)
			{
				text2 = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text2.ToString(), string.Empty, TextCompare: true) != 0) ? (text2 + "  and tblMemberInfo.status <>'" + text + "'") : (" WHERE   tblMemberInfo.status <>'" + text + "'"));
				if (ObjCustomer.ShowExpired)
				{
					text2 = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text2.ToString(), string.Empty, TextCompare: true) != 0) ? (text2 + " OR isnull(tblmemberinfo.end_date,GETDATE()+1) >= DATEADD(dd, 0, DATEDIFF(dd, 0, getdate()))") : " Where isnull(tblmemberinfo.end_date,GETDATE()+1) >= DATEADD(dd, 0, DATEDIFF(dd, 0, getdate()))");
				}
			}
			if (!ObjCustomer.ShowExpired)
			{
				text2 = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text2.ToString(), string.Empty, TextCompare: true) != 0) ? (text2 + " and isnull(tblmemberinfo.end_date,GETDATE()+1) >= DATEADD(dd, 0, DATEDIFF(dd, 0, getdate()))") : " Where isnull(tblmemberinfo.end_date,GETDATE()+1) >= DATEADD(dd, 0, DATEDIFF(dd, 0, getdate()))");
			}
			text3 += text2;
			text3 += " ORDER BY tblDefShops.Sort_Order, shop_name, [Member No String]";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(text3, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable("CustomerCardsPrinting");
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

	public DataTable GetAllBulkInfo(Customer ObjCustomer)
	{
		string text = "";
		try
		{
			string selectCommandText = "SELECT ISNULL(tblDefShops.membership_from,0) as [Membership From], ISNULL(tblDefShops.membership_to,0) as [Membership To], isnull(last_membership_no,0) as [Last Membership No],tblDefShops.city_id as [City ID] FROM  tblDefShops  Where tblDefShops.shop_id = " + Conversions.ToString(ObjCustomer.Shop.ShopID) + "";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable("MembershipBulkInfo");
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

	public bool Update(Customer objCustomer, SecurityUser user)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			if (global::Utility.Utility.blnIsLoyaltyClubOn)
			{
				string text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("Update  tblMemberInfo set  fee_exemption  = " + Conversions.ToString(objCustomer.FeeExemption), ","), " member_type_id = '"), Conversions.ToString(objCustomer.MemberTypeID)), "',"), " start_date  = '"), Strings.Format(objCustomer.StartDate, "dd/MMM/yyyy hh:mm:ss tt")), "',"), " expiry_date  = '"), Strings.Format(objCustomer.ExpiryDate, "dd/MMM/yyyy hh:mm:ss tt")), "',"), " member_name  = N'"), objCustomer.MemberName), "' ,"), " group_id  = '"), Conversions.ToString(objCustomer.GroupID)), "' ,"), " member_dob = "), Interaction.IIf(DateTime.Compare(objCustomer.MemberDOB, DateTime.MinValue) == 0, "NULL", "'" + Strings.Format(objCustomer.MemberDOB, "dd/MMM/yyyy hh:mm:ss tt") + "'")), ","), " member_anni = "), Interaction.IIf(DateTime.Compare(objCustomer.MemberAnni, DateTime.MinValue) == 0, "NULL", "'" + Strings.Format(objCustomer.MemberAnni, "dd/MMM/yyyy hh:mm:ss tt") + "'")), ", "), " status='"), objCustomer.status), "' ,"), " gender = '"), objCustomer.Gender), "'"), " , spouse_name  = N'"), objCustomer.SpouseName), "',block_address= N'"), objCustomer.BlockAddress), "',gl_acc_member = "), objCustomer.GlAccNumber), ""), ", member_ref_no='"), objCustomer.MemberRefNo), "' ,"), " Member_occupation = N'"), objCustomer.MemberOccupation), "',"), " spouse_occupation = N'"), objCustomer.SpouseOccupation), "',"), "  City_Area_ID = "), Interaction.IIf(objCustomer.CityArea.CityAreaID <= 0, "NULL", objCustomer.CityArea.CityAreaID)), " ,City_ID="), Interaction.IIf(objCustomer.CityArea.CityID <= 0, "NULL", objCustomer.CityArea.CityID)), ", "), " country= N'"), objCustomer.country), "',"), " email='"), objCustomer.Email), "', "), " GST_Reg_No='"), objCustomer.GSTRegNo), "', "), " phone_Res='"), objCustomer.PhoneRes), "',"), " phone_Off='"), objCustomer.PhoneOff), "',phone_Mobile='"), objCustomer.PhoneMobile), "', "), " mailing_status='"), objCustomer.MailingStatus), "',"), " nic_no = '"), objCustomer.NICNo), "',"), " end_date="), Interaction.IIf(DateTime.Compare(objCustomer.EndDate, DateTime.MinValue) == 0, "NULL", "'" + Strings.Format(objCustomer.EndDate, "yyyy-MM-dd HH:mm:ss") + "'")), ",cust_Address= N'"), objCustomer.CustAddress.Trim().Replace("'", "''")), "',Member_Security_Code='"), objCustomer.MemberSecurityCode), "',family_code = '"), objCustomer.FamilyCode), "',alternate_card_no = '"), objCustomer.AlternateCardNo), "',ThirdPrtyIntg='"), objCustomer.ThirdPartyInteg), "'"), " ,CustomerTitle= N'"), objCustomer.CustomerTitle), "'"), ", Mobile_Network="), objCustomer.MobileNetwork), " "), ", DefaultBranch="), Interaction.IIf(objCustomer.Defaultbranch == -1, "NULL", objCustomer.Defaultbranch)), ""), ", Marital_Status="), objCustomer.MaritalStatus), " "), ", InvoiceNo= '"), objCustomer.InvoiceNo), "',EditedBy='"), objCustomer.EditedBy), "' ,EditedDate='"), objCustomer.EditedDate), "'"));
				if (objCustomer.DuplicateCard)
				{
					text = text + " , card_duplicate_no = '" + Conversions.ToString(objCustomer.CardDuplicateNO) + "'";
				}
				if (objCustomer.ReNewCard)
				{
					text = text + " , card_duplicate_no = '" + Conversions.ToString(Convert.ToInt32(objCustomer.ReNewCard)) + "'";
				}
				text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text + " ,allow_credit = ", Interaction.IIf(objCustomer.AllowCredit, 1, 0)), ", credit_limit = "), objCustomer.CreditLimit), ","), " Comments ='"), objCustomer.Comments.Trim().Replace("'", "''")), "' "));
				text = text + " WHERE shop_id = " + Conversions.ToString(objCustomer.Shop.ShopID) + " and  member_no  = '" + Conversions.ToString(objCustomer.MemberNo) + "' AND member_id = " + Conversions.ToString(objCustomer.MemberID);
				SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null);
				objCustomer.ActivityLog.SQLType = "UPDATE";
				objCustomer.ActivityLog.TableName = "tblMemberInfo";
				objCustomer.ActivityLog.SQL = text;
				UtilityDAL.BuildSQLLog(objCustomer.ActivityLog, sqlTransaction);
				text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("update  tblmemberinfo set  fee_exemption  = " + Conversions.ToString(objCustomer.FeeExemption), ","), " member_type_id = '"), Conversions.ToString(objCustomer.MemberTypeID)), "',"), " start_date  = '"), Strings.Format(objCustomer.StartDate, "yyyy-MM-dd HH:mm:ss")), "',"), " expiry_date  = '"), Strings.Format(objCustomer.ExpiryDate, "yyyy-MM-dd HH:mm:ss")), "',"), " member_name  = '"), objCustomer.MemberName), "' ,"), " group_id  = '"), Conversions.ToString(objCustomer.GroupID)), "' ,"), " member_dob = "), Interaction.IIf(DateTime.Compare(objCustomer.MemberDOB, DateTime.MinValue) == 0, "NULL", "'" + Strings.Format(objCustomer.MemberDOB, "yyyy-MM-dd HH:mm:ss") + "'")), ","), " member_anni = "), Interaction.IIf(DateTime.Compare(objCustomer.MemberAnni, DateTime.MinValue) == 0, "NULL", "'" + Strings.Format(objCustomer.MemberAnni, "yyyy-MM-dd HH:mm:ss") + "'")), ", "), " status='"), objCustomer.status), "' ,"), " gender = '"), objCustomer.Gender), "'"), " , spouse_name  = '"), objCustomer.SpouseName), "',block_address= N'"), objCustomer.BlockAddress), "',gl_acc_member = "), objCustomer.GlAccNumber), ""), ", member_ref_no='"), objCustomer.MemberRefNo), "' ,"), " member_occupation = '"), objCustomer.MemberOccupation), "',"), " spouse_occupation = '"), objCustomer.SpouseOccupation), "',"), "  city_area_id = "), Interaction.IIf(objCustomer.CityArea.CityAreaID <= 0, "NULL", objCustomer.CityArea.CityAreaID)), " ,city_id="), Interaction.IIf(objCustomer.CityArea.CityID <= 0, "NULL", objCustomer.CityArea.CityID)), ", "), " country= '"), objCustomer.country), "',"), " email='"), objCustomer.Email), "', "), " gst_reg_no = '"), objCustomer.GSTRegNo), "',"), " phone_res='"), objCustomer.PhoneRes), "',"), " phone_off='"), objCustomer.PhoneOff), "' ,phone_mobile='"), objCustomer.PhoneMobile), "', "), " mailing_status='"), objCustomer.MailingStatus), "',"), " nic_no = '"), objCustomer.NICNo), "',"), " end_date="), Interaction.IIf(DateTime.Compare(objCustomer.EndDate, DateTime.MinValue) == 0, "NULL", "'" + Strings.Format(objCustomer.EndDate, "yyyy-MM-dd HH:mm:ss") + "'")), ",cust_address= '"), objCustomer.CustAddress.Trim().Replace("'", "\\'")), "',member_security_code='"), objCustomer.MemberSecurityCode), "',family_code = '"), objCustomer.FamilyCode), "',alternate_card_no = '"), objCustomer.AlternateCardNo), "',thirdprtyintg='"), objCustomer.ThirdPartyInteg), "'"), " ,member_redemption_shop_id= "), objCustomer.MemberRedemptionShopID), " "), " ,customertitle= N'"), objCustomer.CustomerTitle), "'"), ", mobile_network="), objCustomer.MobileNetwork), " "), ", defaultbranch="), Interaction.IIf(objCustomer.Defaultbranch == -1, "NULL", objCustomer.Defaultbranch)), ",EditedBy='"), objCustomer.EditedBy), "' ,EditedDate='"), objCustomer.EditedDate), "'"));
				if (objCustomer.DuplicateCard)
				{
					text = text + " , card_duplicate_no = '" + Conversions.ToString(objCustomer.CardDuplicateNO) + "'";
				}
				if (objCustomer.ReNewCard)
				{
					text = text + " , card_duplicate_no = '" + Conversions.ToString(Convert.ToInt32(objCustomer.ReNewCard)) + "'";
				}
				text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text + " ,allow_credit = ", Interaction.IIf(objCustomer.AllowCredit, 1, 0)), ", credit_limit = "), objCustomer.CreditLimit), ","), " comments ='"), objCustomer.Comments.Trim().Replace("'", "\\'")), "' "));
				text = text + " where shop_id = " + Conversions.ToString(objCustomer.Shop.ShopID) + " and  member_no  = '" + Conversions.ToString(objCustomer.MemberNo) + "' and member_id = " + Conversions.ToString(objCustomer.MemberID) + " and candela_client_id = " + Conversions.ToString(global::Utility.Utility.gintWebStoreID);
				objCustomer.ActivityLog.SQLType = "UPDATE";
				objCustomer.ActivityLog.TableName = "tblMemberInfo";
				objCustomer.ActivityLog.SQL = text;
				UtilityDAL.BuildSQLLogForWebstore(objCustomer.ActivityLog, sqlTransaction);
				if (objCustomer.ReNewCard)
				{
					text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("UPDATE tblDefMemberCardRenewal SET member_id = '" + Conversions.ToString(objCustomer.MemberID), "', "), "shop_id = '"), Conversions.ToString(objCustomer.Shop.ShopID)), "',"), "Prev_card_status_id = '"), Conversions.ToString(objCustomer.CardRenewReason)), "',"), "PrevCard_id = Null ,"), "Renewal_Date = "), Interaction.IIf(DateTime.Compare(objCustomer.RenewDate, DateTime.MinValue) == 0, "'" + DateTime.Now.ToString("yyyy-MM-dd") + "'", "'" + Strings.Format(objCustomer.RenewDate, "yyyy-MM-dd") + "'")), ", "), "Remarks = '"), objCustomer.RenewRemarks), "',"), "Creation_date = '"), DateTime.Now.ToString("yyyy-MM-dd")), "',"), "Modification_date = '"), DateTime.Now.ToString("yyyy-MM-dd")), "'"));
					text = text + " WHERE shop_id = '" + Conversions.ToString(objCustomer.Shop.ShopID) + "' AND member_id = '" + Conversions.ToString(objCustomer.MemberID) + "'";
					SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null);
					objCustomer.ActivityLog.SQLType = "UPDATE";
					objCustomer.ActivityLog.TableName = "tblDefMemberCardRenewal";
					objCustomer.ActivityLog.SQL = text;
					UtilityDAL.BuildSQLLog(objCustomer.ActivityLog, sqlTransaction);
					text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("update tbldefmembercardrenewal set member_id = '" + Conversions.ToString(objCustomer.MemberID), "', "), "shop_id = '"), Conversions.ToString(objCustomer.Shop.ShopID)), "',"), "prev_card_status_id = '"), Conversions.ToString(objCustomer.CardRenewReason)), "',"), "prevcard_id = null ,"), "renewal_date = "), Interaction.IIf(DateTime.Compare(objCustomer.RenewDate, DateTime.MinValue) == 0, "'" + DateTime.Now.ToString("yyyy-MM-dd") + "'", "'" + Strings.Format(objCustomer.RenewDate, "yyyy-MM-dd HH:mm:ss") + "'")), ", "), "remarks = '"), objCustomer.RenewRemarks), "',"), "creation_date = '"), DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")), "',"), "modification_date = '"), DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")), "'"));
					text = text + " where candela_client_id = " + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + " and shop_id = '" + Conversions.ToString(objCustomer.Shop.ShopID) + "' AND member_id = '" + Conversions.ToString(objCustomer.MemberID) + "'";
					objCustomer.ActivityLog.SQLType = "UPDATE";
					objCustomer.ActivityLog.TableName = "tblDefMemberCardRenewal";
					objCustomer.ActivityLog.SQL = text;
					UtilityDAL.BuildSQLLogForWebstore(objCustomer.ActivityLog, sqlTransaction);
				}
				if (objCustomer.Shop.ShopID > 0 && objCustomer.ReNewCard)
				{
					funcSaveMemberAccountInfo(ref objCustomer, sqlTransaction);
				}
			}
			else
			{
				string text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("Update  tblMemberInfo set  fee_exemption  = " + Conversions.ToString(objCustomer.FeeExemption), ","), " member_type_id = '"), Conversions.ToString(objCustomer.MemberTypeID)), "',"), " start_date  = '"), Strings.Format(objCustomer.StartDate, "dd/MMM/yyyy hh:mm:ss tt")), "',"), " expiry_date  = '"), Strings.Format(objCustomer.ExpiryDate, "dd/MMM/yyyy hh:mm:ss tt")), "',"), " member_name  = N'"), objCustomer.MemberName), "' ,"), " group_id  = '"), Conversions.ToString(objCustomer.GroupID)), "' ,"), " member_dob = "), Interaction.IIf(DateTime.Compare(objCustomer.MemberDOB, DateTime.MinValue) == 0, "NULL", "'" + Strings.Format(objCustomer.MemberDOB, "dd/MMM/yyyy hh:mm:ss tt") + "'")), ","), " member_anni = "), Interaction.IIf(DateTime.Compare(objCustomer.MemberAnni, DateTime.MinValue) == 0, "NULL", "'" + Strings.Format(objCustomer.MemberAnni, "dd/MMM/yyyy hh:mm:ss tt") + "'")), ", "), " status='"), objCustomer.status), "' ,"), " gender = '"), objCustomer.Gender), "'"), " , spouse_name  = N'"), objCustomer.SpouseName), "',block_address= N'"), objCustomer.BlockAddress), "',gl_acc_member = "), objCustomer.GlAccNumber), ""), ", member_ref_no='"), objCustomer.MemberRefNo), "' ,"), " Member_occupation = N'"), objCustomer.MemberOccupation), "',"), " spouse_occupation = N'"), objCustomer.SpouseOccupation), "',"), "  City_Area_ID = "), Interaction.IIf(objCustomer.CityArea.CityAreaID <= 0, "NULL", objCustomer.CityArea.CityAreaID)), " ,City_ID="), Interaction.IIf(objCustomer.CityArea.CityID <= 0, "NULL", objCustomer.CityArea.CityID)), ", "), " country= N'"), objCustomer.country), "',"), " email='"), objCustomer.Email), "', "), " GST_Reg_No = '"), objCustomer.GSTRegNo), "',"), " phone_Res='"), objCustomer.PhoneRes), "',"), " phone_Off='"), objCustomer.PhoneOff), "' ,phone_Mobile='"), objCustomer.PhoneMobile), "', "), " mailing_status='"), objCustomer.MailingStatus), "',"), " nic_no = '"), objCustomer.NICNo), "',"), " end_date="), Interaction.IIf(DateTime.Compare(objCustomer.EndDate, DateTime.MinValue) == 0, "NULL", "'" + Strings.Format(objCustomer.EndDate, "yyyy-MM-dd HH:mm:ss") + "'")), ",cust_Address= N'"), objCustomer.CustAddress.Trim().Replace("'", "''")), "',Member_Security_Code='"), objCustomer.MemberSecurityCode), "',alternate_card_no = '"), objCustomer.AlternateCardNo), "',ThirdPrtyIntg='"), objCustomer.ThirdPartyInteg), "'"), " ,CustomerTitle= N'"), objCustomer.CustomerTitle), "'"), " ,Mobile_Network="), objCustomer.MobileNetwork), " "), " ,DefaultBranch="), Interaction.IIf(objCustomer.Defaultbranch == -1, "NULL", objCustomer.Defaultbranch)), " "), " ,Marital_Status="), objCustomer.MaritalStatus), " "), ", InvoiceNo='"), objCustomer.InvoiceNo), "',EditedBy='"), objCustomer.EditedBy), "' ,EditedDate='"), objCustomer.EditedDate), "'"));
				if (objCustomer.DuplicateCard)
				{
					text = text + " , card_duplicate_no = '" + Conversions.ToString(objCustomer.CardDuplicateNO) + "'";
				}
				if (objCustomer.ReNewCard)
				{
					text = text + " , card_duplicate_no = " + Conversions.ToString(Convert.ToInt32(objCustomer.ReNewCard)) + "";
				}
				text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text + " ,allow_credit = ", Interaction.IIf(objCustomer.AllowCredit, 1, 0)), ", credit_limit = "), objCustomer.CreditLimit), ","), " Comments ='"), objCustomer.Comments.Trim().Replace("'", "''")), "' "));
				text = text + " WHERE shop_id = " + Conversions.ToString(objCustomer.Shop.ShopID) + " and  member_no  = '" + Conversions.ToString(objCustomer.MemberNo) + "' AND member_id = " + Conversions.ToString(objCustomer.MemberID);
				SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null);
				objCustomer.ActivityLog.SQLType = "UPDATE";
				objCustomer.ActivityLog.TableName = "tblMemberInfo";
				objCustomer.ActivityLog.SQL = text;
				UtilityDAL.BuildSQLLog(objCustomer.ActivityLog, sqlTransaction);
				text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("update  tblmemberinfo set  fee_exemption  = " + Conversions.ToString(objCustomer.FeeExemption), ","), " member_type_id = '"), Conversions.ToString(objCustomer.MemberTypeID)), "',"), " start_date  = '"), Strings.Format(objCustomer.StartDate, "yyyy-MM-dd HH:mm:ss")), "',"), " expiry_date  = '"), Strings.Format(objCustomer.ExpiryDate, "yyyy-MM-dd HH:mm:ss")), "',"), " member_name  = '"), objCustomer.MemberName), "' ,"), " group_id  = '"), Conversions.ToString(objCustomer.GroupID)), "' ,"), " member_dob = "), Interaction.IIf(DateTime.Compare(objCustomer.MemberDOB, DateTime.MinValue) == 0, "NULL", "'" + Strings.Format(objCustomer.MemberDOB, "yyyy-MM-dd HH:mm:ss") + "'")), ","), " member_anni = "), Interaction.IIf(DateTime.Compare(objCustomer.MemberAnni, DateTime.MinValue) == 0, "NULL", "'" + Strings.Format(objCustomer.MemberAnni, "yyyy-MM-dd HH:mm:ss") + "'")), ", "), " status='"), objCustomer.status), "' ,"), " gender = '"), objCustomer.Gender), "'"), " , spouse_name  = '"), objCustomer.SpouseName), "',block_address= '"), objCustomer.BlockAddress), "',gl_acc_member = "), objCustomer.GlAccNumber), ""), ", member_ref_no='"), objCustomer.MemberRefNo), "' ,"), " member_occupation = '"), objCustomer.MemberOccupation), "',"), " spouse_occupation = '"), objCustomer.SpouseOccupation), "',"), "  city_area_id = "), Interaction.IIf(objCustomer.CityArea.CityAreaID <= 0, "NULL", objCustomer.CityArea.CityAreaID)), " ,city_id="), Interaction.IIf(objCustomer.CityArea.CityID <= 0, "NULL", objCustomer.CityArea.CityID)), ", "), " country= '"), objCustomer.country), "',"), " email='"), objCustomer.Email), "', "), " gst_reg_no = '"), objCustomer.GSTRegNo), "',"), " phone_res='"), objCustomer.PhoneRes), "',"), " phone_off='"), objCustomer.PhoneOff), "' ,phone_mobile='"), objCustomer.PhoneMobile), "', "), " mailing_status='"), objCustomer.MailingStatus), "',"), " nic_no = '"), objCustomer.NICNo), "',"), " end_date="), Interaction.IIf(DateTime.Compare(objCustomer.EndDate, DateTime.MinValue) == 0, "NULL", "'" + Strings.Format(objCustomer.EndDate, "yyyy-MM-dd HH:mm:ss") + "'")), ",cust_address= '"), objCustomer.CustAddress.Trim().Replace("'", "\\'")), "',member_security_code='"), objCustomer.MemberSecurityCode), "',alternate_card_no = '"), objCustomer.AlternateCardNo), "',thirdprtyintg='"), objCustomer.ThirdPartyInteg), "'"), " ,member_redemption_shop_id= "), objCustomer.MemberRedemptionShopID), " "), " ,customertitle= N'"), objCustomer.CustomerTitle), "'"), " ,mobile_network="), objCustomer.MobileNetwork), " "), " ,defaultbranch="), Interaction.IIf(objCustomer.Defaultbranch == -1, "NULL", objCustomer.Defaultbranch)), ",EditedBy='"), objCustomer.EditedBy), "' ,EditedDate='"), objCustomer.EditedDate), "' "));
				if (objCustomer.DuplicateCard)
				{
					text = text + " , card_duplicate_no = '" + Conversions.ToString(objCustomer.CardDuplicateNO) + "'";
				}
				if (objCustomer.ReNewCard)
				{
					text = text + " , card_duplicate_no = " + Conversions.ToString(Convert.ToInt32(objCustomer.ReNewCard)) + "";
				}
				text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text + " ,allow_credit = ", Interaction.IIf(objCustomer.AllowCredit, 1, 0)), ", credit_limit = "), objCustomer.CreditLimit), ","), " comments ='"), objCustomer.Comments.Trim().Replace("'", "\\'")), "' "));
				text = text + " where shop_id = " + Conversions.ToString(objCustomer.Shop.ShopID) + " and  member_no  = '" + Conversions.ToString(objCustomer.MemberNo) + "' and member_id = " + Conversions.ToString(objCustomer.MemberID) + " and candela_client_id = " + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + "";
				objCustomer.ActivityLog.SQLType = "UPDATE";
				objCustomer.ActivityLog.TableName = "tblMemberInfo";
				objCustomer.ActivityLog.SQL = text;
				UtilityDAL.BuildSQLLogForWebstore(objCustomer.ActivityLog, sqlTransaction);
				if (objCustomer.Shop.ShopID > 0 && objCustomer.ReNewCard)
				{
					funcSaveMemberAccountInfo(ref objCustomer, sqlTransaction);
				}
				objCustomer.ActivityLog.FormAction = "UPDATE";
				objCustomer.ActivityLog.LogRef = Conversions.ToString(objCustomer.MemberID);
				objCustomer.ActivityLog.RefType = "Customer ID";
				UtilityDAL.BuildActivityLog(objCustomer.ActivityLog, sqlTransaction);
			}
			if (objCustomer.ReasonOfDuplicatCard > 0)
			{
				string text = " insert into tblmembercardduplicate(Member_id,shop_id,reason_id,duplication_date,description,deductedPoints) Values(" + Conversions.ToString(objCustomer.MemberID) + "," + Conversions.ToString(objCustomer.Shop.ShopID) + "," + Conversions.ToString(objCustomer.ReasonOfDuplicatCard) + ",'" + Conversions.ToString(objCustomer.DateOfDuplicateCard) + "','" + objCustomer.DescOfDuplicateCard + "'," + Conversions.ToString(objCustomer.PointsForDup) + ") ";
				string commandText = text;
				long RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
				PointsRedemptionDAL pointsRedemptionDAL = new PointsRedemptionDAL();
				PointsRedemption pointsRedemption = new PointsRedemption();
				pointsRedemption.Member_Id = objCustomer.MemberID;
				pointsRedemption.Member_Shop_Id = objCustomer.Shop.ShopID;
				pointsRedemption.Sale_Id = 0;
				pointsRedemption.Shop_Id = 0;
				pointsRedemption.RedeemedPoints = Convert.ToInt32(objCustomer.PointsForDup);
				pointsRedemption.RedeemedValue = 0m;
				pointsRedemption.RedemptionDateTime = DateTime.Now;
				AddRedeemedPoints(pointsRedemption, sqlTransaction, objCustomer.Shop.ShopID);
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

	public bool Update_CustomerCardPrint(Customer Objcustomer, ArrayList arrlst)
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
					text = "update tblmemberinfo set status = 'Active' where member_Id=" + text2 + " and Shop_Id=" + text3;
					SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null);
					Objcustomer.ActivityLog.SQLType = "UPDATE";
					Objcustomer.ActivityLog.TableName = "tblmemberinfo";
					Objcustomer.ActivityLog.SQL = text;
					Objcustomer.ActivityLog.ShopID = -1;
					UtilityDAL.BuildSQLLog(Objcustomer.ActivityLog, sqlTransaction);
					text = "update tblmemberinfo set status = 'Active' where candela_client_id = " + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + " and member_id=" + text2 + " and shop_id=" + text3;
					Objcustomer.ActivityLog.SQLType = "UPDATE";
					Objcustomer.ActivityLog.TableName = "tblmemberinfo";
					Objcustomer.ActivityLog.SQL = text;
					Objcustomer.ActivityLog.ShopID = -1;
					UtilityDAL.BuildSQLLogForWebstore(Objcustomer.ActivityLog, sqlTransaction);
					num2++;
				}
				Objcustomer.ActivityLog.FormAction = "UPDATE";
				Objcustomer.ActivityLog.LogRef = text2;
				Objcustomer.ActivityLog.RefType = "Customer ID";
				UtilityDAL.BuildActivityLog(Objcustomer.ActivityLog, sqlTransaction);
				sqlTransaction.Commit();
				return true;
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

	public bool Update_MailingStatus(ArrayList arrlst, Customer mobjModal)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		string text = "";
		checked
		{
			try
			{
				int num = arrlst.Count - 1;
				int num2 = 0;
				string text2 = default(string);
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
					string right = array[1];
					bool expression = Conversions.ToBoolean(array[2]);
					text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("update tblmemberinfo set mailing_status = ", Interaction.IIf(expression, 0, 1)), "   where member_Id="), text2), " and Shop_Id="), right));
					SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null);
					mobjModal.ActivityLog.SQLType = "UPDATE";
					mobjModal.ActivityLog.TableName = "tblmemberinfo";
					mobjModal.ActivityLog.SQL = text;
					mobjModal.ActivityLog.ShopID = -1;
					UtilityDAL.BuildSQLLog(mobjModal.ActivityLog, sqlTransaction);
					text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("update tblmemberinfo set mailing_status = ", Interaction.IIf(expression, 0, 1)), "  where candela_client_id = "), global::Utility.Utility.gintWebStoreID), " and member_id="), text2), " and shop_id="), right));
					mobjModal.ActivityLog.SQLType = "UPDATE";
					mobjModal.ActivityLog.TableName = "tblmemberinfo";
					mobjModal.ActivityLog.SQL = text;
					mobjModal.ActivityLog.ShopID = -1;
					UtilityDAL.BuildSQLLogForWebstore(mobjModal.ActivityLog, sqlTransaction);
					num2++;
				}
				mobjModal.ActivityLog.FormAction = "UPDATE";
				mobjModal.ActivityLog.LogRef = text2;
				mobjModal.ActivityLog.RefType = "Customer ID";
				UtilityDAL.BuildActivityLog(mobjModal.ActivityLog, sqlTransaction);
				sqlTransaction.Commit();
				return true;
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
				Customer customer = null;
			}
		}
	}

	public bool Deleted(Customer ObjCustomer)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			bool result = default(bool);
			return result;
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

	public int GetNextNo(int ShopId)
	{
		try
		{
			string commandText = "Select ISNULL(max(member_no),0) as MaxNo from  tblMemberInfo  where shop_id  = " + Conversions.ToString(ShopId);
			int num = default(int);
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader.HasRows)
				{
					while (sqlDataReader.Read())
					{
						num = Convert.ToInt32(RuntimeHelpers.GetObjectValue(sqlDataReader["MaxNo"]));
						num = checked(num + 1);
					}
				}
				else
				{
					num = 1;
				}
			}
			return num;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public int GetDefaultMemberType()
	{
		try
		{
			string commandText = " select top 1 member_type_id as Type from tblDefMemberTypes where default_type <> 0 ";
			int result = default(int);
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader.HasRows)
				{
					while (sqlDataReader.Read())
					{
						result = Convert.ToInt32(RuntimeHelpers.GetObjectValue(sqlDataReader["Type"]));
					}
				}
				else
				{
					result = 1;
				}
			}
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public bool ValidateCustomerPhoneNo(string CustomerNoMobile, string CustomerNoOffice, string CustomerNoRes)
	{
		try
		{
			int num = 0;
			string text = " select count(phone_mobile) from tblmemberinfo where ( phone_mobile = '" + CustomerNoMobile + "' and phone_mobile <> '' ) or ( phone_off = '" + CustomerNoMobile + "' and phone_off <> '' )  or ( phone_res = '" + CustomerNoMobile + "' and phone_res <> '')  ";
			if (Conversions.ToInteger(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, text.ToString(), null)) == 0)
			{
				text = " select count(phone_off) from tblmemberinfo where ( phone_mobile = '" + CustomerNoMobile + "' and phone_mobile <> '' ) or ( phone_off = '" + CustomerNoMobile + "' and phone_off <> '' )  or ( phone_res = '" + CustomerNoMobile + "' and phone_res <> '')  ";
				if (Conversions.ToInteger(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, text.ToString(), null)) == 0)
				{
					text = " select count(phone_res) from tblmemberinfo where ( phone_mobile = '" + CustomerNoMobile + "' and phone_mobile <> '' ) or ( phone_off = '" + CustomerNoMobile + "' and phone_off <> '' )  or ( phone_res = '" + CustomerNoMobile + "' and phone_res <> '')  ";
					if (Conversions.ToInteger(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, text.ToString(), null)) == 0)
					{
						text = " select count(phone_mobile) from tblmemberinfo where ( phone_mobile = '" + CustomerNoOffice + "' and phone_mobile <> '' ) or ( phone_off = '" + CustomerNoOffice + "'  and phone_off <> '' ) or ( phone_res = '" + CustomerNoOffice + "' and phone_res <> '')  ";
						if (Conversions.ToInteger(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, text.ToString(), null)) == 0)
						{
							text = " select count(phone_off) from tblmemberinfo where ( phone_mobile = '" + CustomerNoOffice + "' and phone_mobile <> '' ) or ( phone_off = '" + CustomerNoOffice + "' and phone_off <> '' )  or ( phone_res = '" + CustomerNoOffice + "' and phone_res <> '')  ";
							if (Conversions.ToInteger(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, text.ToString(), null)) == 0)
							{
								text = " select count(phone_res) from tblmemberinfo where ( phone_mobile = '" + CustomerNoOffice + "' and phone_mobile <> '' ) or ( phone_off = '" + CustomerNoOffice + "' and phone_off <> '' )  or ( phone_res = '" + CustomerNoOffice + "' and phone_res <> '')  ";
								if (Conversions.ToInteger(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, text.ToString(), null)) == 0)
								{
									text = " select count(phone_mobile) from tblmemberinfo where ( phone_mobile = '" + CustomerNoRes + "' and phone_mobile <> '' )  or ( phone_off = '" + CustomerNoRes + "' and phone_off <> '' )  or ( phone_res = '" + CustomerNoRes + "' and phone_res <> '')  ";
									if (Conversions.ToInteger(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, text.ToString(), null)) == 0)
									{
										text = " select count(phone_off) from tblmemberinfo where ( phone_mobile = '" + CustomerNoRes + "' and phone_mobile <> '' )  or ( phone_off = '" + CustomerNoRes + "' and phone_off <> '' )  or ( phone_res = '" + CustomerNoRes + "' and phone_res <> '')  ";
										if (Conversions.ToInteger(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, text.ToString(), null)) == 0)
										{
											text = " select count(phone_res) from tblmemberinfo where ( phone_mobile = '" + CustomerNoRes + "' and phone_mobile <> '' )  or ( phone_off = '" + CustomerNoRes + "' and phone_off <> '' ) or ( phone_res = '" + CustomerNoRes + "' and phone_res <> '')  ";
											if (Conversions.ToInteger(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, text.ToString(), null)) == 0)
											{
												return true;
											}
											return false;
										}
										return false;
									}
									return false;
								}
								return false;
							}
							return false;
						}
						return false;
					}
					return false;
				}
				return false;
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

	public bool ValidateCustomerPhoneNoForUpdate(string CustomerNoMobile, string CustomerNoOffice, string CustomerNoRes, int customrId, int shopId)
	{
		try
		{
			string commandText = " select member_id, shop_id  from tblmemberInfo where  ( (phone_mobile = '" + CustomerNoMobile + "' and phone_mobile <> '')  OR (phone_mobile = '" + CustomerNoOffice + "' and phone_mobile <> '')   OR (phone_mobile = '" + CustomerNoRes + "' and phone_mobile <> '')   OR (phone_off = '" + CustomerNoMobile + "' and phone_off <> '')  OR (phone_off = '" + CustomerNoOffice + "' and phone_off <> '')   OR (phone_off = '" + CustomerNoRes + "' and phone_off <> '')   OR (phone_res = '" + CustomerNoMobile + "' and phone_res <> '')  OR (phone_res = '" + CustomerNoOffice + "' and phone_res <> '')  OR (phone_res = '" + CustomerNoRes + "' and phone_res <> '') )   and member_id <> " + Conversions.ToString(customrId) + "  ";
			using SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			if (sqlDataReader.HasRows)
			{
				return false;
			}
			return true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
		return false;
	}

	public int GetDuplicateNo(int ShopId, int MemberNo, int MemberId)
	{
		int result = 1;
		try
		{
			string commandText = "Select ISNULL(card_duplicate_no,1) as CardDuplicateNo from  tblMemberInfo  where shop_id  = " + Conversions.ToString(ShopId) + " and member_no=" + Conversions.ToString(MemberNo) + "  AND member_id = " + Conversions.ToString(MemberId);
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader.HasRows)
				{
					while (sqlDataReader.Read())
					{
						result = Convert.ToInt32(RuntimeHelpers.GetObjectValue(sqlDataReader["CardDuplicateNo"]));
					}
				}
				else
				{
					result = 1;
				}
			}
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public int GetCOAID(int DetailId)
	{
		int result = 1;
		try
		{
			string commandText = "select ISNULL(coa_detail_id,0)  as COAID from tblGlCOAMainSubSubDetail  where detail_code='" + Conversions.ToString(DetailId) + "'";
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader.HasRows)
				{
					while (sqlDataReader.Read())
					{
						result = Convert.ToInt32(RuntimeHelpers.GetObjectValue(sqlDataReader["COAID"]));
					}
				}
				else
				{
					result = 0;
				}
			}
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public int GetDefaultTypeID(bool RedCard = false)
	{
		int result = 0;
		try
		{
			string commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("SELECT Top(1) field_name, member_type_id From tblDefMemberTypes WHERE ", Interaction.IIf(RedCard, "  ( IsredCardType   = 'True' ) ", "(default_type = 1)")));
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader.HasRows)
				{
					while (sqlDataReader.Read())
					{
						result = Convert.ToInt32(RuntimeHelpers.GetObjectValue(sqlDataReader["member_type_id"]));
					}
				}
				else
				{
					result = 0;
				}
			}
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private bool funcSaveMemberAccountInfo(ref Customer ObjCustomer, SqlTransaction Trans)
	{
		try
		{
			int num = 2;
			string systemConfigurationValue = global::Utility.Utility.GetSystemConfigurationValue("Shift_Type");
			string commandText = "Select Getdate()";
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				DateTime dateTime = default(DateTime);
				while (sqlDataReader.Read())
				{
					dateTime = Convert.ToDateTime(RuntimeHelpers.GetObjectValue(sqlDataReader[0]));
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(systemConfigurationValue, "Time", TextCompare: true) == 0)
				{
					dateTime = Conversions.ToDate(Strings.Format(dateTime));
				}
				else
				{
					dateTime = Conversions.ToDate(Strings.Format(dateTime, "yyyy-MM-dd") + " 11:59:00 pm");
				}
			}
			string right;
			string right2;
			int num2 = default(int);
			if (ObjCustomer.PaymentMode == 1)
			{
				commandText = "SELECT account_id  FROM tblDefAccountHeads  WHERE (field_name = 'Membership Cash')";
				right = "Membership fee Cash Payment by Customer (Customer No:" + Conversions.ToString(ObjCustomer.MemberNo) + ")";
				right2 = "Membership Via Cash";
			}
			else
			{
				right = "Membership fee Credit Card Payment by Customer (Customer No:" + Conversions.ToString(ObjCustomer.MemberNo) + ")";
				right2 = "Membership Via Credit Card";
				commandText = "SELECT credit_card_commission  FROM tblDefShopCreditCards  WHERE (shop_id = " + Conversions.ToString(ObjCustomer.Shop.ShopID) + ") AND (credit_card_id = " + Conversions.ToString(ObjCustomer.CreditCardID) + ")";
				using (SqlDataReader sqlDataReader2 = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
				{
					if (sqlDataReader2.HasRows)
					{
						while (sqlDataReader2.Read())
						{
							num2 = Convert.ToInt32(RuntimeHelpers.GetObjectValue(sqlDataReader2["credit_card_commission"]));
						}
					}
					else
					{
						num2 = 0;
					}
				}
				num2 = checked((int)Math.Round((double)num2 / 100.0 * ObjCustomer.TotalPayable));
				commandText = "SELECT account_id  FROM tblDefAccountHeads  WHERE (field_name = 'Credit Card')";
			}
			int num3 = default(int);
			using (SqlDataReader sqlDataReader3 = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (!sqlDataReader3.HasRows)
				{
					throw new Exception("Membership account not defined. Account transaction could not be handled");
				}
				while (sqlDataReader3.Read())
				{
					num3 = Convert.ToInt32(RuntimeHelpers.GetObjectValue(sqlDataReader3["account_id"]));
				}
			}
			if (num3 == 0)
			{
				Interaction.MsgBox("membership account not defined. Account transaction could not be handled.", MsgBoxStyle.Critical);
			}
			else
			{
				if (!DatalogEntery)
				{
					commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("insert into tblaccounttransactions (shop_id,account_id,transaction_Date,amount, comments,credit_for,cc_commission,transaction_time,pos_code,member_id)  values(" + Conversions.ToString(ObjCustomer.Shop.ShopID), ","), Conversions.ToString(num3)), ",'"), Strings.Format(ObjCustomer.StartDate, "yyyy-MM-dd hh:mm:ss tt")), "',"), Interaction.IIf(Information.IsDBNull(ObjCustomer.TotalPayable), 0, ObjCustomer.TotalPayable)), ",'"), right), "','"), right2), "',"), num2), ",'"), Strings.Format(ObjCustomer.StartDate, "yyyy-MM-dd hh:mm:ss tt")), "' , '"), ObjCustomer.PosCode), "',"), ObjCustomer.MemberID), ")"), " Select Ident_current('tblaccounttransactions')"));
					long num4 = Convert.ToInt64(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(Trans, CommandType.Text, commandText, null)));
				}
				else
				{
					long num5 = new DALReports().GetMaxID("tblaccounttransactions", "account_record_id", ObjCustomer.Shop.ShopID, Trans);
					commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("insert into tblaccounttransactions (account_record_id , shop_id,account_id,transaction_Date,amount, comments,credit_for,cc_commission,transaction_time,pos_code,member_id)  values(" + Conversions.ToString(num5), ","), Conversions.ToString(ObjCustomer.Shop.ShopID)), ","), Conversions.ToString(num3)), ",'"), Strings.Format(ObjCustomer.StartDate, "yyyy-MM-dd hh:mm:ss tt")), "',"), Interaction.IIf(Information.IsDBNull(ObjCustomer.TotalPayable), 0, ObjCustomer.TotalPayable)), ",'"), right), "','"), right2), "',"), num2), ",'"), Strings.Format(ObjCustomer.StartDate, "yyyy-MM-dd hh:mm:ss tt")), "' , '"), ObjCustomer.PosCode), "',"), ObjCustomer.MemberID), ")"));
					string commandText2 = commandText;
					long RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(Trans, CommandType.Text, commandText2, null, ref RecrodAffected);
				}
				ObjCustomer.ActivityLog.SQLType = "Insert";
				ObjCustomer.ActivityLog.TableName = "tblaccounttransactions";
				ObjCustomer.ActivityLog.SQL = commandText;
				UtilityDAL.BuildSQLLog(ObjCustomer.ActivityLog, Trans);
				commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("update tblAccountShopBAB set Accumulative_balance = Accumulative_balance+", Interaction.IIf(Information.IsDBNull(ObjCustomer.TotalPayable), 0, ObjCustomer.TotalPayable)), " where shop_id = "), ObjCustomer.Shop.ShopID), " and account_id = "), num3));
				SQLHelper.ExecuteScaler(Trans, CommandType.Text, commandText, null);
				ObjCustomer.ActivityLog.SQLType = "Update";
				ObjCustomer.ActivityLog.TableName = "tblAccountShopBAB";
				ObjCustomer.ActivityLog.SQL = commandText;
				UtilityDAL.BuildSQLLog(ObjCustomer.ActivityLog, Trans);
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

	public DataTable GetLetterPrintingdata(string strListOfSelectedCities, string strListOfSelectedAreas, string strListOfSelectedShops, bool IsTerminated, bool IsExpired, bool IsActive = false)
	{
		try
		{
			string text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("SELECT 0 AS Selected, tblMemberInfo.Member_id as [Member ID] , tblMemberInfo.member_no, RIGHT('000' + tblDefShops.ShopMembershipCode, 3) + '-' + RIGHT('000000' + CONVERT(varchar(6), tblMemberInfo.member_no), 6) + '-' + RIGHT('00' + CONVERT(varchar(2), tblMemberInfo.card_duplicate_no),  2) AS [Member No] , tblMemberInfo.member_name as [Member Name], tblMemberInfo.Cust_address as [Customer Address], tblDefCityAreas.field_name AS [City Area], tblDefCities.field_name AS City  , tblMemberInfo.alternate_card_no, isnull(tblMemberInfo.Card_Pin_Code,0) as Card_Pin_Code  , tblMemberInfo.phone_Mobile as [Mobile No]  FROM tblMemberInfo LEFT OUTER JOIN tblDefShops ON tblMemberInfo.shop_id = tblDefShops.shop_id LEFT OUTER JOIN tblDefMemberTypes ON tblMemberInfo.member_type_id = tblDefMemberTypes.member_type_id LEFT OUTER JOIN tblDefMembershipGroups ON tblMemberInfo.group_id = tblDefMembershipGroups.group_id LEFT OUTER JOIN tblDefCities ON tblMemberInfo.city_ID = tblDefCities.city_id LEFT OUTER JOIN tblDefCityAreas ON tblMemberInfo.City_Area_ID = tblDefCityAreas.City_Area_ID WHERE Mailing_Status = 1", Interaction.IIf((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strListOfSelectedCities, "", TextCompare: true) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strListOfSelectedCities, "0", TextCompare: true) == 0), "", " AND tblDefCities.City_ID IN (" + strListOfSelectedCities + ")")), Interaction.IIf((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strListOfSelectedAreas, "", TextCompare: true) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strListOfSelectedAreas, "0", TextCompare: true) == 0), "", " AND tblDefCityAreas.City_Area_ID IN (" + strListOfSelectedAreas + ")")), Interaction.IIf((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strListOfSelectedShops, "", TextCompare: true) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strListOfSelectedShops, "0", TextCompare: true) == 0), "", " AND tblDefShops.Shop_ID IN (" + strListOfSelectedShops + ")")));
			if (IsTerminated)
			{
				text += " AND (isnull(tblmemberinfo.end_date,GETDATE()+1) < DATEADD(dd, 0, DATEDIFF(dd, 0, getdate())))";
			}
			else if (IsExpired)
			{
				text += " AND (tblMemberInfo.expiry_date < GETDATE())";
			}
			else if (IsActive)
			{
				text += " AND ( tblMemberInfo.expiry_date > GETDATE() AND isnull(tblmemberinfo.end_date,GETDATE()+1) >= DATEADD(dd, 0, DATEDIFF(dd, 0, getdate()))  ) ";
			}
			text += " ORDER BY tblMemberInfo.member_no";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(text, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.FetchCustomersList.ToString());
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

	public static double GetCustomerTypeBasedSKUPrice(long CustomerTypeID, long SKUID)
	{
		try
		{
			string commandText = "SELECT     Price  FROM         tblDefProductPriceCustomerBased   where customer_id = " + Conversions.ToString(CustomerTypeID) + " and Item_id =  " + Conversions.ToString(SKUID) + "  ";
			using SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			if (sqlDataReader.HasRows)
			{
				sqlDataReader.Read();
				return Conversions.ToDouble(sqlDataReader["price"]);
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

	public static double GetOpeningBalance(int CustomerId, int ShopId)
	{
		try
		{
			string commandText = "Select Closing_balance from tblMemberClosing where member_Closing_id=(Select Min(Member_Closing_id) from tblMemberClosing  where member_id = '" + Conversions.ToString(CustomerId) + "' and shop_id='" + Conversions.ToString(ShopId) + "')";
			double result = default(double);
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader.HasRows)
				{
					while (sqlDataReader.Read())
					{
						result = Convert.ToInt64(RuntimeHelpers.GetObjectValue(sqlDataReader["Closing_balance"]));
					}
				}
				else
				{
					result = 0.0;
				}
			}
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public static DateTime GetOpeningDate(int CustomerId, int ShopId)
	{
		try
		{
			string commandText = "Select Closing_Date from tblMemberClosing where member_Closing_id=(Select Min(Member_Closing_id) from tblMemberClosing  where member_id = '" + Conversions.ToString(CustomerId) + "' and shop_id='" + Conversions.ToString(ShopId) + "')";
			DateTime result = default(DateTime);
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader.HasRows)
				{
					while (sqlDataReader.Read())
					{
						result = Convert.ToDateTime(RuntimeHelpers.GetObjectValue(sqlDataReader["Closing_Date"]));
					}
				}
				else
				{
					result = CBOCollectionDAL.GetServerDateTime().Date.AddDays(-1.0);
				}
			}
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private bool SaveCustomerInGL(ref Customer ObjCustomer, SqlTransaction Trans)
	{
		string text = "";
		string text2 = "";
		DataTable dataTable = new DataTable();
		DataView dataView = new DataView();
		string empty = string.Empty;
		try
		{
			text2 = GetNewAccountCode(Conversions.ToInteger(global::Utility.Utility.GetSystemConfigurationValue("CustomerSubSubAccHead")));
			empty = GetMainSubSubCode(Conversions.ToInteger(global::Utility.Utility.GetSystemConfigurationValue("CustomerSubSubAccHead")));
			text2 = empty + "-" + text2;
			int num = Conversions.ToInteger(global::Utility.Utility.GetSystemConfigurationValue("CustomerSubSubAccHead"));
			text = " Insert into tblGlCOAMainSubSubDetail (main_sub_sub_id, detail_code, detail_title,end_date) Values(" + Conversions.ToString(num) + ", '" + text2 + "','" + ObjCustomer.MemberName + "',NULL)  Select Ident_Current('tblGlCOAMainSubSubDetail')";
			ObjCustomer.GlAccNumber = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(Trans, CommandType.Text, text, null)));
			ObjCustomer.ActivityLog.SQLType = "INSERT";
			ObjCustomer.ActivityLog.TableName = "tblGlCOAMainSubSubDetail";
			ObjCustomer.ActivityLog.SQL = text;
			UtilityDAL.BuildSQLLog(ObjCustomer.ActivityLog, Trans);
			return true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public string GetNewAccountCode(int MainSubSubId)
	{
		try
		{
			string text = "";
			text = " SELECT MAX(detail_code) AS NewCode FROM tblGlCOAMainSubSubDetail GROUP BY main_sub_sub_id HAVING (main_sub_sub_id = " + Conversions.ToString(MainSubSubId) + " ) ";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(text, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable("AccountSubSubData");
			sqlDataAdapter.Fill(dataTable);
			if ((dataTable.Rows.Count != 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataTable.Rows[0]["NewCode"].ToString(), "", TextCompare: true) != 0) ? true : false)
			{
				return (Conversion.Val(Strings.Right(dataTable.Rows[0]["NewCode"].ToString(), 5)) + 1.0).ToString().PadLeft(5, '0');
			}
			return Conversion.Val("1").ToString().PadLeft(5, '0');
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

	public string GetMainSubSubCode(int GLSubSubId)
	{
		try
		{
			string text = "";
			text = " Select sub_sub_code from tblGlCOAMainSubSub where main_sub_sub_id=" + Conversions.ToString(GLSubSubId) + " ";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(text, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable("AccountSubSubData");
			sqlDataAdapter.Fill(dataTable);
			if ((dataTable.Rows.Count != 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataTable.Rows[0]["sub_sub_code"].ToString(), "", TextCompare: true) != 0) ? true : false)
			{
				return dataTable.Rows[0]["sub_sub_code"].ToString();
			}
			return "";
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

	private bool MapCustomer(ref Customer ObjCustomer, SqlTransaction Trans)
	{
		string text = "";
		try
		{
			text = "Update  tblMemberInfo set gl_acc_member = " + Conversions.ToString(ObjCustomer.GlAccNumber);
			text = text + " WHERE shop_id = " + Conversions.ToString(ObjCustomer.Shop.ShopID) + " and  member_no  = '" + Conversions.ToString(ObjCustomer.MemberNo) + "' AND member_id = " + Conversions.ToString(ObjCustomer.MemberID);
			SQLHelper.ExecuteScaler(Trans, CommandType.Text, text, null);
			return true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private bool UpdateCustomerInGL(ref Customer ObjCustomer, SqlTransaction Trans)
	{
		string text = "";
		string text2 = "";
		DataTable dataTable = new DataTable();
		DataView dataView = new DataView();
		try
		{
			text = "Update tblGlCOAMainSubSubDetail Set detail_title ='" + ObjCustomer.MemberName + "' where coa_detail_id = " + Conversions.ToString(ObjCustomer.GlAccNumber);
			SQLHelper.ExecuteScaler(Trans, CommandType.Text, text, null);
			ObjCustomer.ActivityLog.SQLType = "Update";
			ObjCustomer.ActivityLog.TableName = "tblGlCOAMainSubSubDetail";
			ObjCustomer.ActivityLog.SQL = text;
			UtilityDAL.BuildSQLLog(ObjCustomer.ActivityLog, Trans);
			return true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public DataTable GetMememberMailinglbl(int Flag, string CityIds, string shopIds)
	{
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			SqlConnection connection = new SqlConnection(SQLHelper.CON_STR);
			SqlCommand sqlCommand = new SqlCommand();
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.CommandText = "spMembershipMailingLabel";
			sqlCommand.Connection = connection;
			sqlCommand.CommandTimeout = 500;
			sqlCommand.Parameters.Add("@Flag", SqlDbType.Int);
			sqlCommand.Parameters.Add("@CityIds", SqlDbType.NVarChar, 1000);
			sqlCommand.Parameters.Add("@ShopIds", SqlDbType.NVarChar, 1000);
			sqlCommand.Parameters["@Flag"].Value = Flag;
			sqlCommand.Parameters["@CityIds"].Value = CityIds;
			sqlCommand.Parameters["@ShopIds"].Value = shopIds;
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(sqlCommand);
			DataTable dataTable = new DataTable("GetRecords");
			sqlDataAdapter.Fill(dataTable);
			sqlCommand.Dispose();
			sqlCommand = null;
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

	public int GetNextNoForCustomerLoader(int ShopId, SqlTransaction Trans)
	{
		try
		{
			string strSql = "Select ISNULL(max(member_no),0) as MaxNo from  tblMemberInfo  where shop_id  = " + Conversions.ToString(ShopId);
			DataRow dataRow = new DALReports().ReturnDataRow(strSql, Trans);
			int num = Convert.ToInt32(RuntimeHelpers.GetObjectValue(dataRow[0]));
			return checked(num + 1);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public DataTable GetAllCustomerToExport(string WhereClause = "", string SubClause = "")
	{
		try
		{
			string text = "select tblMemberInfo.member_id [Member Id],RIGHT('000' + tblDefShops.ShopMembershipCode ,3) + '-' + RIGHT('000000' + CONVERT(varchar(6), tblMemberInfo.member_no), 6) + '-' + RIGHT('0' + CONVERT(varchar(2), tblMemberInfo.card_duplicate_no), 2) AS [Customer No], tblMemberInfo.member_no [Member No], tblDefShops.ShopMembershipCode as [Shop Code],tblMemberInfo.member_name [Member Name],tblMemberInfo.spouse_name [Spouse Name],tblMemberInfo.shop_id [Shop Id],tblMemberInfo.member_ref_no [Member Ref No],tblMemberInfo.fee_exemption [Fee Exemption], tblMemberInfo.member_type_id [Member Type Id],tblMemberInfo.start_date [Start date],tblMemberInfo.expiry_date [Expiry Date],tblMemberInfo.member_occupation [Member Occupation],tblMemberInfo.spouse_occupation [Spouse Occupation],  tblMemberInfo.house_address [House Address],tblMemberInfo.block_address [Block Address],tblMemberInfo.street_address [Street Address],tblMemberInfo.city_ID [City Id],tblMemberInfo.City_Area_ID [City Area Id],tblMemberInfo.country,email [Country Email], tblMemberInfo.phone_Res [Phone Res],tblMemberInfo.phone_Off [Phone Off], tblMemberInfo.phone_Mobile [Phone Mobile],tblMemberInfo.status [Status],tblMemberInfo.mailing_status [Mailing Status],tblMemberInfo.group_id [Group Id],tblMemberInfo.card_duplicate_no [Card Duplicate No],tblMemberInfo.comments [Comments], tblMemberInfo.member_dob [Member Dob],tblMemberInfo.member_anni [Member Anni],tblMemberInfo.nic_no [NIC No],tblMemberInfo.gender [Gender],tblMemberInfo.end_date [End Date],tblMemberInfo.Member_Security_Code [Member Security Code],tblMemberInfo.credit_limit [Credit Limit],tblMemberInfo.allow_credit [Allow Credit],tblMemberInfo.cust_Address [Cust Address], tblMemberInfo.member_redemption_shop_id [Member Redemption Sop ID],tblMemberInfo.gl_acc_member [GL Account No],tblMemberInfo.family_code [Family Code],tblMemberInfo.alternate_card_no [Alternate Card No] from tblMemberInfo INNER JOIN tblDefShops ON tblMemberInfo.shop_id = tblDefShops.shop_id  INNER JOIN tblDefMemberTypes ON tblMemberInfo.member_type_id = tblDefMemberTypes.member_type_id ";
			text += SubClause;
			text += WhereClause;
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(text, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.FetchCustomersList.ToString());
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

	public DataTable GetCardType(string strCondition = "")
	{
		try
		{
			string selectCommandText = "SELECT ID as [Card Type ID], Description as [Card Type Name] FROM tblMemberCardStatus";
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

	public bool IsValidNICNo(string NIC, SqlTransaction trans = null, Customer Objcustomer = null)
	{
		try
		{
			string strSql = ((Objcustomer != null) ? ("select Count(*) as CustomerCount from tblmemberinfo where  nic_no='" + NIC + "' and convert(varchar(50),member_id)+'-'+convert(varchar(50),shop_id)<>(Select convert(varchar(50),member_id)+'-'+convert(varchar(50),shop_id) from tblmemberinfo where tblmemberinfo.member_id =" + Conversions.ToString(Objcustomer.MemberID) + " and tblmemberinfo.shop_id=" + Conversions.ToString(Objcustomer.Shop.ShopID) + ")") : ("select count(*) as CustomerCount from tblmemberinfo where nic_no='" + NIC + "'"));
			DataRow dataRow = new DALReports().ReturnDataRow(strSql, trans);
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(dataRow["Customercount"], 0, TextCompare: true))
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

	public DataTable PopulateCustomerList(SecurityUser gObjUser, string strCondition = "")
	{
		string left = global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f");
		try
		{
			string selectCommandText = ((!((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "1", TextCompare: true) == 0) | ((double)gObjUser.GroupInfo.GroupType != Conversions.ToDouble("3")))) ? Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat("SELECT     tblMemberInfo.member_id AS [Customer ID], tblMemberInfo.shop_id AS [Shop ID], RIGHT('000' + tblDefShops.ShopMembershipCode, 3)  + '-' + RIGHT('000000' + CONVERT(varchar(6), tblMemberInfo.member_no), 6) + '-' +  RIGHT('0' + CONVERT(varchar(2), tblMemberInfo.card_duplicate_no), 2) AS [Customer No], tblMemberInfo.member_name AS [Customer Name],  tblMemberInfo.Member_Security_Code AS [Customer Security Code], tblMemberInfo.credit_limit AS [Credit Limit],  tblMemberInfo.allow_credit AS [Allow Credit], tblDefMemberTypes.discount_percentage AS [Discount Percentage],  isnull(tblMemberInfo.phone_Mobile,'') AS [Phone Mobile], tblDefMemberTypes.member_type_id AS [Customer Type ID], tblMemberInfo.end_date AS [End Date],  tblDefGroupPolicy.Cash_Discount as [Cash Discount], tblDefGroupPolicy.Points as [card Points],ISNULL(tblDefGroupPolicy.One_Point_Equal,0) AS [One Point Price],IsNull(tblMemberInfo.[Card_Pin_Code],'') as [Pin Code],  ISNULL(tblDefGroupPolicy.Min_PointOf_Redemption, 0)  as [Min Point For Redemption],CASE WHEN (tblMemberInfo.Status Is Null Or  tblMemberInfo.Status='Applied')  THEN 0 ELSE 1 END as [Status]   ,ISnull(tblMemberInfo.Alternate_card_No,'') as [Alternate Card No],ISnull(tblDefMemberTypes.IsVisibleOnAllShops ,0) as [AllowCreditOnAllShop],isnull(tblDefMemberTypes.IsSecurityOn,0) as IsSecurityOn   ,isnull(tblMemberInfo.Cust_Address,'') AS [Customer Address], isnull(tblMemberInfo.phone_mobile,'') AS [Mobile No.]  ,tblMemberInfo.DefaultBranch as [Default Branch] ,isnull(tblmemberinfo.mobile_network,'') as [Mobile Network], isnull(tblmemberinfo.nic_no,'') as [Customer CNIC],tblMemberInfo.expiry_date AS [Expiry Date], isnull(tblMemberInfo.InvoiceNO,'') AS [NTN #], isnull(tblMemberInfo.email,'') AS [Email]  FROM         tblMemberInfo INNER JOIN  tblDefShops ON tblMemberInfo.shop_id = tblDefShops.shop_id INNER JOIN  tblDefMemberTypes ON tblMemberInfo.member_type_id = tblDefMemberTypes.member_type_id LEFT OUTER JOIN  tblDefGroupPolicy ON tblDefMemberTypes.member_type_id = tblDefGroupPolicy.member_type_id  Where (tblDefMemberTypes.IsVisibleOnAllShops=1 OR tblDefMemberTypes.IsVisibleOnAllShops IS NULL OR tblMemberInfo.shop_id=" + Conversions.ToString(gObjUser.ShopInfo.ShopID), ") "), Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strCondition, string.Empty, TextCompare: true) != 0, " and " + strCondition, "")), " ORDER BY [Customer Name]")) : Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("SELECT     tblMemberInfo.member_id AS [Customer ID], tblMemberInfo.shop_id AS [Shop ID], RIGHT('000' + tblDefShops.ShopMembershipCode, 3)  + '-' + RIGHT('000000' + CONVERT(varchar(6), tblMemberInfo.member_no), 6) + '-' + RIGHT('0' + CONVERT(varchar(2), tblMemberInfo.card_duplicate_no), 2)  AS [Customer No], tblMemberInfo.member_name AS [Customer Name],  tblMemberInfo.Member_Security_Code AS [Customer Security Code], tblMemberInfo.credit_limit AS [Credit Limit],  tblMemberInfo.allow_credit AS [Allow Credit], tblDefMemberTypes.discount_percentage AS [Discount Percentage],  tblMemberInfo.phone_Mobile AS [Phone Mobile], tblDefMemberTypes.member_type_id AS [Customer Type ID], tblMemberInfo.end_date AS [End Date],  tblDefGroupPolicy.Cash_Discount as [Cash Discount], tblDefGroupPolicy.Points as [card Points],ISNULL(tblDefGroupPolicy.One_Point_Equal,0) AS [One Point Price],IsNull(tblMemberInfo.[Card_Pin_Code],'') as [Pin Code],  ISNULL(tblDefGroupPolicy.Min_PointOf_Redemption, 0)  as [Min Point For Redemption],CASE WHEN (tblMemberInfo.Status Is Null Or  tblMemberInfo.Status='Applied')  THEN 0 ELSE 1 END as [Status]   ,ISnull(tblMemberInfo.Alternate_card_No,'') as [Alternate Card No],ISnull(tblDefMemberTypes.IsVisibleOnAllShops ,0) as [AllowCreditOnAllShop],isnull(tblDefMemberTypes.IsSecurityOn,0) as IsSecurityOn   ,isnull(tblMemberInfo.Cust_Address,'') AS [Customer Address], isnull(tblMemberInfo.phone_mobile,'') AS [Mobile No.]  ,tblMemberInfo.DefaultBranch as [Default Branch] ,isnull(tblmemberinfo.mobile_network,'') as [Mobile Network], isnull(tblmemberinfo.nic_no,'') as [Customer CNIC],tblMemberInfo.expiry_date AS [Expiry Date], isnull(tblMemberInfo.InvoiceNO,'') AS [NTN #], isnull(tblMemberInfo.email,'') AS [Email]  FROM tblMemberInfo INNER JOIN  tblDefShops ON tblMemberInfo.shop_id = tblDefShops.shop_id INNER JOIN  tblDefMemberTypes ON tblMemberInfo.member_type_id = tblDefMemberTypes.member_type_id LEFT OUTER JOIN  tblDefGroupPolicy ON tblDefMemberTypes.member_type_id = tblDefGroupPolicy.member_type_id ", Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strCondition, string.Empty, TextCompare: true) != 0, " Where " + strCondition, "")), " ORDER BY [Customer Name]")));
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.FetchCustomersList.ToString());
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

	/// <summary>
	///  Returns a signle customer with all the columns available in Customer Collection and query to database. This function written in case of CR # 7908 in which we have excluded customer collection not be 
	///  filled at the time of login
	///  </summary>
	/// <param name="CustomerID"></param>
	/// <param name="CustomerShopID"></param>
	/// <returns> Datatable </returns>
	/// <remarks> CR # 7908 </remarks>
	public DataTable PopulateCustomerList(int CustomerID, int CustomerShopID)
	{
		try
		{
			string strSql = "SELECT     tblMemberInfo.member_id AS [Customer ID], tblMemberInfo.shop_id AS [Shop ID], RIGHT('000' + tblDefShops.ShopMembershipCode, 3)  + '-' + RIGHT('000000' + CONVERT(varchar(6), tblMemberInfo.member_no), 6) + '-' +  RIGHT('0' + CONVERT(varchar(2), tblMemberInfo.card_duplicate_no), 2) AS [Customer No], tblMemberInfo.member_name AS [Customer Name],  tblMemberInfo.Member_Security_Code AS [Customer Security Code], tblMemberInfo.credit_limit AS [Credit Limit],  tblMemberInfo.allow_credit AS [Allow Credit], tblDefMemberTypes.discount_percentage AS [Discount Percentage],  tblMemberInfo.phone_Mobile AS [Phone Mobile], tblDefMemberTypes.member_type_id AS [Customer Type ID], tblMemberInfo.end_date AS [End Date],  tblDefGroupPolicy.Cash_Discount as [Cash Discount], tblDefGroupPolicy.Points as [card Points],ISNULL(tblDefGroupPolicy.One_Point_Equal,0) AS [One Point Price],IsNull(tblMemberInfo.[Card_Pin_Code],'') as [Pin Code],  ISNULL(tblDefGroupPolicy.Min_PointOf_Redemption, 0)  as [Min Point For Redemption],CASE WHEN (tblMemberInfo.Status Is Null Or  tblMemberInfo.Status='Applied')  THEN 0 ELSE 1 END as [Status]   ,ISnull(tblMemberInfo.Alternate_card_No,'') as [Alternate Card No],ISnull(tblDefMemberTypes.IsVisibleOnAllShops ,0) as [AllowCreditOnAllShop],isnull(tblDefMemberTypes.IsSecurityOn,0) as IsSecurityOn   ,isnull(tblMemberInfo.Cust_Address,'') AS [Customer Address], isnull(tblMemberInfo.phone_mobile,'') AS [Mobile No]  ,tblMemberInfo.DefaultBranch as [Default Branch] ,isnull(tblmemberinfo.mobile_network,'') as [Mobile Network], isnull(tblMemberInfo.InvoiceNO,'') AS [NTN #]  FROM         tblMemberInfo INNER JOIN  tblDefShops ON tblMemberInfo.shop_id = tblDefShops.shop_id INNER JOIN  tblDefMemberTypes ON tblMemberInfo.member_type_id = tblDefMemberTypes.member_type_id LEFT OUTER JOIN  tblDefGroupPolicy ON tblDefMemberTypes.member_type_id = tblDefGroupPolicy.member_type_id  Where tblMemberInfo.shop_id=" + Conversions.ToString(CustomerShopID) + " and tblMemberInfo.member_id =" + Conversions.ToString(CustomerID) + " ORDER BY [Customer Name]";
			return new DALReports().GetDataTable(strSql);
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

	public DataTable PopulateCustomersSecurityList(SecurityUser gObjUser, string strCondition = "")
	{
		try
		{
			string selectCommandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("SELECT     tblMemberInfo.member_id AS [Customer ID], tblMemberInfo.shop_id AS [Shop ID] ,RIGHT('000' + tblDefShops.ShopMembershipCode ,3) + '-' + RIGHT('000000' + CONVERT(varchar(6) , tblMemberInfo.member_no), 6) + '-' + RIGHT('0' + CONVERT(varchar(2), tblMemberInfo.card_duplicate_no), 2)  AS [Customer No]  , tblMemberInfo.member_name AS [Customer Name],   RIGHT('000' + tblDefShops.ShopMembershipCode ,3) + '-' + RIGHT('000000' + CONVERT(varchar(6) , tblMemberInfo.member_no), 6) + '-' + RIGHT('0' + CONVERT(varchar(2), tblMemberInfo.card_duplicate_no), 2) + tblMemberInfo.Member_Security_Code AS [Customer Security Code], tblMemberInfo.credit_limit AS [Credit Limit],  tblMemberInfo.allow_credit AS [Allow Credit], tblDefMemberTypes.discount_percentage AS [Discount Percentage], tblMemberInfo.phone_Mobile AS [Phone Mobile], tblDefMemberTypes.member_type_id AS [Customer Type ID],  tblMemberInfo.end_date AS [End Date],  tblDefGroupPolicy.Cash_Discount as [Cash Discount],  tblDefGroupPolicy.Points as [card Points],ISNULL(tblDefGroupPolicy.One_Point_Equal,0)  AS [One Point Price],IsNull(tblMemberInfo.[Card_Pin_Code],'') as [Pin Code],   ISNULL(tblDefGroupPolicy.Min_PointOf_Redemption, 0)  as [Min Point For Redemption], CASE WHEN (tblMemberInfo.Status Is Null Or  tblMemberInfo.Status='Applied')   THEN 0 ELSE 1 END as [Status]  , ISnull(tblMemberInfo.Alternate_card_No,'') as [Alternate Card No]  ,ISnull(tblDefMemberTypes.IsVisibleOnAllShops ,0) as [AllowCreditOnAllShop],isnull(tblDefMemberTypes.IsSecurityOn,0) as IsSecurityOn, tblMemberInfo.Cust_Address AS [Customer Address], tblMemberInfo.phone_mobile AS [Mobile No]  ,tblMemberInfo.DefaultBranch as [Default Branch],tblmemberinfo.mobile_network as [Mobile Network],tblMemberInfo.expiry_date AS [Expiry Date], isnull(tblMemberInfo.InvoiceNO,'') AS [NTN #],isnull(tblmemberinfo.nic_no,'') as [Customer CNIC] FROM  tblMemberInfo INNER JOIN  tblDefShops ON tblMemberInfo.shop_id = tblDefShops.shop_id  INNER JOIN  tblDefMemberTypes ON tblMemberInfo.member_type_id = tblDefMemberTypes.member_type_id  LEFT OUTER JOIN  tblDefGroupPolicy ON tblDefMemberTypes.member_type_id = tblDefGroupPolicy.member_type_id ", Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strCondition, string.Empty, TextCompare: true) != 0, " Where " + strCondition, "")), " ORDER BY [Customer Name]"));
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.FetchCustomerSecurityList.ToString());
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

	public string GetCustomerStatus(int MemberId, int shopId)
	{
		try
		{
			string text = "";
			text = "select isnull(status,'') as status from tblmemberinfo where member_id=" + Conversions.ToString(MemberId) + " and shop_id=" + Conversions.ToString(shopId) + "";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(text, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable();
			sqlDataAdapter.Fill(dataTable);
			if ((dataTable.Rows.Count != 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataTable.Rows[0]["status"].ToString(), "", TextCompare: true) != 0) ? true : false)
			{
				return dataTable.Rows[0]["status"].ToString();
			}
			return "";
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

	public decimal GetCustomerPoints(object Member_Id, object member_shop_id)
	{
		string empty = string.Empty;
		DataTable dataTable = new DataTable();
		try
		{
			empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" SELECT     SUM(ISNULL(TBLPOINTSEARN.earned_points, 0)) - ISNULL(POINTRED.REDEEMED_POINTS, 0) AS POINTS_AVAILABLE,  (SUM(ISNULL(TBLPOINTSEARN.earned_points, 0)) - ISNULL(POINTRED.REDEEMED_POINTS, 0))*isnull(tblDefGroupPolicy.One_point_equal,0) AS VALUE_AVAILABLE,  TBLPOINTSEARN.Member_Id, tblDefGroupPolicy.One_point_equal  FROM         tblMemberPointsEarnings AS TBLPOINTSEARN INNER JOIN  tblMemberInfo ON TBLPOINTSEARN.Member_Id = tblMemberInfo.member_id AND   TBLPOINTSEARN.Member_Shop_Id = tblMemberInfo.shop_id INNER JOIN  tblDefMemberTypes ON tblMemberInfo.member_type_id = tblDefMemberTypes.member_type_id INNER JOIN  tblDefGroupPolicy ON tblDefMemberTypes.member_type_id = tblDefGroupPolicy.member_type_id LEFT OUTER JOIN  (SELECT     SUM(ISNULL(Redeemed_points, 0)) AS REDEEMED_POINTS, SUM(ISNULL(Redeemed_points_value, 0)) AS REDEEMED_VAL, member_id,  Member_Shop_Id FROM          tblMemberPointsRedeemed AS TBLPOINTSREDEEM  GROUP BY member_id, Member_Shop_Id) AS POINTRED ON TBLPOINTSEARN.Member_Id = POINTRED.member_id AND  TBLPOINTSEARN.Member_Shop_Id = POINTRED.Member_Shop_Id  WHERE     (TBLPOINTSEARN.Member_Id = ", Member_Id), ") AND (TBLPOINTSEARN.Member_Shop_Id = "), member_shop_id), " ) "), " GROUP BY TBLPOINTSEARN.Member_Id, POINTRED.REDEEMED_POINTS, POINTRED.REDEEMED_VAL, tblDefGroupPolicy.One_point_equal"));
			dataTable = new DALReports().GetDataTable(empty);
			if (dataTable.Rows.Count <= 0)
			{
				return 0m;
			}
			return new decimal(Convert.ToInt64(RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["POINTS_AVAILABLE"])));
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

	public bool AddRedeemedPoints(PointsRedemption objRedeemedPoints, SqlTransaction trans, int ShopID)
	{
		try
		{
			string empty = string.Empty;
			empty = "select IsNull(Max(Redeemed_id),0)+1 from tblMemberPointsRedeemed";
			int num = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(trans, CommandType.Text, empty, null)));
			empty = string.Empty;
			empty = "INSERT INTO [dbo].[tblMemberPointsRedeemed]([Redeemed_id],[member_id],[Member_Shop_Id], [sale_id],[shop_id],[Redeemed_points],[Redeemed_points_value],  [Redeemed_DateTime],[Creation_date])  Values(" + Conversions.ToString(num) + "," + Conversions.ToString(objRedeemedPoints.Member_Id) + "," + Conversions.ToString(objRedeemedPoints.Member_Shop_Id) + "," + Conversions.ToString(objRedeemedPoints.Sale_Id) + "," + Conversions.ToString(objRedeemedPoints.Shop_Id) + "," + Conversions.ToString(objRedeemedPoints.RedeemedPoints) + "," + Conversions.ToString(objRedeemedPoints.RedeemedValue) + ", ' " + Strings.Format(objRedeemedPoints.RedemptionDateTime, "yyyy/MM/dd hh:m:ss tt") + "' ,getdate())";
			num = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(trans, CommandType.Text, empty, null)));
			objRedeemedPoints.ActivityLog.FormAction = "INSERT";
			objRedeemedPoints.ActivityLog.LogRef = Conversions.ToString(num);
			objRedeemedPoints.ActivityLog.RefType = "MemberRedemptionPoint ID";
			UtilityDAL.BuildActivityLog(objRedeemedPoints.ActivityLog, trans);
			return true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public DataTable GetAllNetworks(string strCondition = "")
	{
		try
		{
			string selectCommandText = " select cboID, engl_us [ENGL_US]  FROM cboTableCollection  WHERE (CboTableName = 'cboMobileNetworks') order by sortorder ";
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

	public DataTable GetMaritalStatuses(string strCondition = "")
	{
		try
		{
			string selectCommandText = " select cboID, engl_us [ENGL_US]  FROM cboTableCollection  WHERE (CboTableName = 'cboMaritalStatus') order by sortorder ";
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

	public static double GetCustomerTypeBasedNestedSKUPrice(int _ProductItemID, int _NestedID, DateTime _SaleDateTime, double _CustomerId = 0.0)
	{
		try
		{
			double result = 0.0;
			string commandText = "select top(1)  Price AS Product_price from tblDefNestedProductPriceCustomerBased  where item_id=" + Conversions.ToString(_ProductItemID) + " and customer_id=" + Conversions.ToString(_CustomerId) + " and Nested_ID=" + Conversions.ToString(_NestedID) + " ";
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader.HasRows)
				{
					while (sqlDataReader.Read())
					{
						result = Conversions.ToDouble(sqlDataReader["product_price"]);
					}
				}
			}
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public bool UpdateCustomerInfo(Customer objCustomer)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		string empty = string.Empty;
		try
		{
			empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("UPDATE tblMemberInfo SET tblMemberInfo.Cust_Address = '" + objCustomer.CustAddress.Trim().Replace("'", "''"), "',tblMemberInfo.InvoiceNo='"), objCustomer.InvoiceNo.Replace("'", "''")), "',tblMemberInfo.nic_no = '"), objCustomer.NICNo), "',phone_Mobile='"), objCustomer.PhoneMobile), "', Mobile_Network="), Conversions.ToString(objCustomer.MobileNetwork)), " "), ",tblMemberInfo.member_anni="), Interaction.IIf(DateTime.Compare(objCustomer.MemberAnni, DateTime.MinValue) == 0, "Null", "'" + Strings.Format(objCustomer.MemberAnni, "yyyy-MM-dd hh:mm:ss tt") + "'")), ",tblMemberInfo.member_dob="), Interaction.IIf(DateTime.Compare(objCustomer.MemberDOB, DateTime.MinValue) == 0, "Null", "'" + Strings.Format(objCustomer.MemberDOB, "yyyy-MM-dd hh:mm:ss tt") + "'")), ",tblmemberinfo.city_id="), objCustomer.CityArea.CityID), ",tblmemberinfo.city_area_id="), objCustomer.CityArea.CityAreaID), ",tblmemberinfo.email='"), objCustomer.Email), "'"), ""), ""), ",tblmemberinfo.phone_res='"), objCustomer.PhoneRes), "',"), ""), "tblmemberinfo.phone_off='"), objCustomer.PhoneOff), "',EditedBy='"), objCustomer.EditedBy), "' ,EditedDate='"), objCustomer.EditedDate), "', member_type_id = "), objCustomer.MemberTypeID), " "), " WHERE tblMemberInfo.member_id= "), objCustomer.MemberID), " and shop_id="), objCustomer.Shop.ShopID), ""));
			SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null);
			objCustomer.ActivityLog.SQLType = "Update";
			objCustomer.ActivityLog.TableName = "tblMemberInfo";
			objCustomer.ActivityLog.SQL = empty;
			objCustomer.ActivityLog.Source = "Quick Customer Def.";
			objCustomer.ActivityLog.ShopID = 0;
			UtilityDAL.BuildSQLLog(objCustomer.ActivityLog, sqlTransaction);
			empty = Strings.Replace(empty, "'", "''", 1, -1, CompareMethod.Text);
			empty = " Insert Into tblDataLogTemp ([time_stamp],[sql_type], [table_name] ,[sql_statement] ,[user_id], Shop_ids)  VALUES( getdate(), 'Update', 'tblMemberInfo', '" + empty + "', " + Conversions.ToString(objCustomer.ActivityLog.UserID) + ", 0 )";
			objCustomer.ActivityLog.SQLType = "Insert";
			objCustomer.ActivityLog.TableName = "tblDataLogTemp";
			objCustomer.ActivityLog.SQL = empty;
			objCustomer.ActivityLog.Source = "Quick Customer Def.";
			objCustomer.ActivityLog.ShopID = 0;
			UtilityDAL.BuildSQLLog(objCustomer.ActivityLog, sqlTransaction);
			sqlTransaction.Commit();
			return true;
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

	public static double GetCustomerWholeSalePrice(long SKUID)
	{
		try
		{
			string commandText = "SELECT WholeSalePrice as  Price  FROM         tblProductItem   where  Product_Item_id =  " + Conversions.ToString(SKUID) + "  ";
			using SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			if (sqlDataReader.HasRows)
			{
				sqlDataReader.Read();
				return Conversions.ToDouble(sqlDataReader["price"]);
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

	public bool InsertAltCardNoFromMaxis(string AltCardNo, int MemberID, int ShopID)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string commandText = "UPDATE tblMemberInfo SET alternate_card_no = " + AltCardNo + " where member_id = " + Conversions.ToString(MemberID) + " and shop_id = " + Conversions.ToString(ShopID);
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

	public void MaxisCustomerAPICallsLog(string Mode, DateTime TimeStamp, string JSON, string Response, string URL, string RedirectedURL, string OrignalResponse, string ScreenName)
	{
		try
		{
			string text = Application.StartupPath + "\\MaxisCustomerAPICallsLog.txt";
			if (File.Exists(text))
			{
				FileInfo fileInfo = new FileInfo(text);
				if (fileInfo.Length > 1048576)
				{
					File.WriteAllText(text, string.Empty);
				}
			}
			using FileStream stream = new FileStream(text, FileMode.Append, FileAccess.Write);
			using StreamWriter streamWriter = new StreamWriter(stream);
			streamWriter.WriteLine("----------------------Screen Name: " + ScreenName + "-----------------------------------------");
			streamWriter.WriteLine("Mode: " + Mode + ", Time stamp: " + Strings.Format(TimeStamp, "yyyy-MM-dd hh:mm:ss tt") + ", JSON string: " + JSON + ", Response: " + Response);
			streamWriter.WriteLine("--------------------------------------------------------------------------------");
			streamWriter.WriteLine("URL: " + URL + ", RedirectedURL: " + RedirectedURL + ", Orignal_URL_Response: " + OrignalResponse);
			streamWriter.WriteLine("--------------------------------------------------------------------------------");
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}
}
