using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Globalization;
using System.Reflection;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace DAL;
public class SecurityUserDAL
{
	[DebuggerNonUserCode]
	public SecurityUserDAL()
	{
	}

	public bool IsValidateForSave(SecurityUser objUser)
	{
		try
		{
			string commandText = "SELECT      User_name  FROM         tblSecurityUser  WHERE user_log_id = N'" + objUser.LoginID.Replace("'", "''") + "' AND User_id <> '" + Conversions.ToString(objUser.UserID) + "'";
			using SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			if (sqlDataReader.HasRows)
			{
				throw new Exception(global::Utility.Utility.gstrDuplicateUserID);
			}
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

	/// <summary>
	/// </summary>
	public bool Add(SecurityUser objUser)
	{
		try
		{
			IsValidateForSave(objUser);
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
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string commandText = "INSERT INTO [TblSecurityUser] ([GROUP_ID],[User_name],[user_log_id] ,[User_log_Password] ,[USER_EMAIL]  ,[USER_COMMENTS],[Shop_id],[end_date] ,[isCostUser],[SystemLanguage],[IsRightToLeft],[IsWebUser], [ApplyAdjustment], [ApplyOpenAdjustment], [RestrictPOSCustomerEntry],[RestrictPOSProductEntry],[AllowPOSDiscountEditing],[AllowPOSPriceEditing],[showSecondaryCost],[IsByPassBudgetValidation],[ByPassRFIDRestriction],[GlobalUser]) VALUES ( @GroupID , @UserName, @UserLogID , @UserLogPassword, @UserEmail,  @UserComments , @ShopID , @EndDate , @IsCostUser, @SystemLanguage, @IsRightToLeft, @IsWebUser, @ApplyAdjustment, @ApplyOpenAdjustment, @RestrictPOSCustomerEntry , @RestrictPOSProductEntry , @AllowPOSDiscountEditing , @AllowPOSPriceEditing,@ShowSecondaryCost,@IsByPassBudgetValidation,@ByPassRFIDRestriction,@IsGlobalUser)  Select Ident_Current('TblSecurityUser')";
			SqlParameter[] array = new SqlParameter[22]
			{
				SQLHelper.CreateParameter("@GroupID", SqlDbType.BigInt, objUser.GroupInfo.GroupID),
				SQLHelper.CreateParameter("@UserName", SqlDbType.NVarChar, objUser.UserName.Trim()),
				SQLHelper.CreateParameter("@UserLogID", SqlDbType.NVarChar, objUser.LoginID.Trim()),
				SQLHelper.CreateParameter("@UserLogPassword", SqlDbType.NVarChar, global::Utility.Utility.SymmetricEncryption.Encrypt(objUser.LoginPassword.Trim(), "f")),
				SQLHelper.CreateParameter("@UserEmail", SqlDbType.NVarChar, objUser.UserEmail.Trim()),
				SQLHelper.CreateParameter("@UserComments", SqlDbType.NVarChar, objUser.UserComments.Trim()),
				SQLHelper.CreateParameter("@ShopID", SqlDbType.BigInt, objUser.ShopInfo.ShopID),
				null,
				null,
				null,
				null,
				null,
				null,
				null,
				null,
				null,
				null,
				null,
				null,
				null,
				null,
				null
			};
			DateTime minValue = DateTime.MinValue;
			DateTime? userEndDate = objUser.UserEndDate;
			bool? flag;
			if (!userEndDate.HasValue)
			{
				flag = null;
			}
			else
			{
				bool? flag2 = DateTime.Compare(userEndDate.GetValueOrDefault(), minValue) == 0;
				flag = flag2;
			}
			array[7] = SQLHelper.CreateParameter("@EndDate", SqlDbType.DateTime, RuntimeHelpers.GetObjectValue(Interaction.IIf((bool)flag, null, objUser.UserEndDate)));
			array[8] = SQLHelper.CreateParameter("@IsCostUser", SqlDbType.Bit, Convert.ToByte(objUser.IsCostUser));
			array[9] = SQLHelper.CreateParameter("@SystemLanguage", SqlDbType.NVarChar, objUser.SystemLanguage);
			array[10] = SQLHelper.CreateParameter("@IsRightToLeft", SqlDbType.Bit, Convert.ToByte(objUser.IsRightToLeft));
			array[11] = SQLHelper.CreateParameter("@IsWebUser", SqlDbType.Bit, Convert.ToByte(objUser.IsWebUser));
			array[12] = SQLHelper.CreateParameter("@ApplyAdjustment", SqlDbType.Bit, Convert.ToByte(objUser.ApplyAdjustment));
			array[13] = SQLHelper.CreateParameter("@ApplyOpenAdjustment", SqlDbType.Bit, Convert.ToByte(objUser.ApplyOpenAdjustment));
			array[14] = SQLHelper.CreateParameter("@RestrictPOSCustomerEntry", SqlDbType.Bit, Convert.ToByte(objUser.RestrictPOSCustomerEntry));
			array[15] = SQLHelper.CreateParameter("@RestrictPOSProductEntry", SqlDbType.Bit, Convert.ToByte(objUser.AllowReleaseDownload));
			array[16] = SQLHelper.CreateParameter("@AllowPOSDiscountEditing", SqlDbType.Bit, Convert.ToByte(objUser.AllowPOSDiscountEditing));
			array[17] = SQLHelper.CreateParameter("@AllowPOSPriceEditing", SqlDbType.Bit, Convert.ToByte(objUser.AllowPOSPriceEditing));
			array[18] = SQLHelper.CreateParameter("@ShowSecondaryCost", SqlDbType.Bit, Convert.ToByte(objUser.ShowSecondaryCost));
			array[19] = SQLHelper.CreateParameter("@IsByPassBudgetValidation", SqlDbType.Bit, Convert.ToByte(objUser.IsByPassBudgetLimit));
			array[20] = SQLHelper.CreateParameter("@ByPassRFIDRestriction", SqlDbType.Bit, Convert.ToByte(objUser.IsByPassRFIDRestriction));
			array[21] = SQLHelper.CreateParameter("@IsGlobalUser", SqlDbType.Bit, Convert.ToByte(objUser.chkglobaluser));
			objUser.UserID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, array)));
			object left = Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat("INSERT INTO [TblSecurityUser] (user_id, [GROUP_ID],[User_name],[user_log_id] ,[User_log_Password] ,[USER_EMAIL]  ,[USER_COMMENTS],[Shop_id],[end_date] ,[isCostUser],[SystemLanguage],[IsRightToLeft],[IsWebUser], [ApplyAdjustment], [ApplyOpenAdjustment], [RestrictPOSCustomerEntry],[RestrictPOSProductEntry],[AllowPOSDiscountEditing],[AllowPOSPriceEditing],[showSecondaryCost],[IsByPassBudgetValidation],[ByPassRFIDRestriction],[GlobalUser]) VALUES (" + Conversions.ToString(objUser.UserID), " , "), array[0].Value), " ,N'"), array[1].Value.ToString().Replace("'", "''")), "'  ,N'"), array[2].Value.ToString().Replace("'", "''")), "'  ,N'"), array[3].Value.ToString().Replace("'", "''")), "' ,N'"), array[4].Value.ToString().Replace("'", "''")), "', "), "'"), array[5].Value.ToString().Replace("'", "''")), "',"), array[6].Value), ",");
			minValue = DateTime.MinValue;
			userEndDate = objUser.UserEndDate;
			bool? flag3;
			if (!userEndDate.HasValue)
			{
				flag3 = null;
			}
			else
			{
				bool? flag2 = DateTime.Compare(userEndDate.GetValueOrDefault(), minValue) == 0;
				flag3 = flag2;
			}
			commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(left, Interaction.IIf((bool)flag3, "NULL", "'" + Strings.Format(objUser.UserEndDate.Value, "yyyy/MM/dd") + "'")), ","), array[8].Value), ",N'"), array[9].Value), "',"), array[10].Value), "  ,"), array[11].Value), " ,"), array[12].Value), ","), array[13].Value), " , "), array[14].Value), ","), array[15].Value), ","), array[16].Value), ","), array[17].Value), ","), array[18].Value), ","), array[19].Value), ","), array[20].Value), ","), array[21].Value), ") "));
			objUser.ActivityLog.SQLType = "INSERT";
			objUser.ActivityLog.TableName = "TblSecurityUser";
			objUser.ActivityLog.SQL = commandText;
			UtilityDAL.BuildSQLLog(objUser.ActivityLog, sqlTransaction);
			objUser.ActivityLog.FormAction = "Save";
			objUser.ActivityLog.RefType = "User ID";
			objUser.ActivityLog.LogRef = Conversions.ToString(objUser.UserID);
			UtilityDAL.BuildActivityLog(objUser.ActivityLog, sqlTransaction);
			if (objUser.chkglobaluser)
			{
				commandText = "";
				commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("select shop_id, shop_name from tbldefshops where IsReplecatedShop = 1 and shop_id <> ", array[6].Value), " "));
				DataTable dataTable = new DALReports().GetDataTable(commandText);
				foreach (DataRow row in dataTable.Rows)
				{
					int num = Conversions.ToInteger(row["shop_id"]);
					object left2 = Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat("INSERT INTO [TblSecurityUser] (user_id, [GROUP_ID],[User_name],[user_log_id] ,[User_log_Password] ,[USER_EMAIL]  ,[USER_COMMENTS],[Shop_id],[end_date] ,[isCostUser],[SystemLanguage],[IsRightToLeft],[IsWebUser], [ApplyAdjustment], [ApplyOpenAdjustment], [RestrictPOSCustomerEntry],[RestrictPOSProductEntry],[AllowPOSDiscountEditing],[AllowPOSPriceEditing],[showSecondaryCost],[IsByPassBudgetValidation],[ByPassRFIDRestriction],[GlobalUser]) VALUES (" + Conversions.ToString(objUser.UserID), " , "), array[0].Value), " ,N'"), array[1].Value.ToString().Replace("'", "''")), "'  ,N'"), array[2].Value.ToString().Replace("'", "''")), "'  ,N'"), array[3].Value.ToString().Replace("'", "''")), "' ,N'"), array[4].Value.ToString().Replace("'", "''")), "', "), "'"), array[5].Value.ToString().Replace("'", "''")), "',"), num), ",");
					minValue = DateTime.MinValue;
					userEndDate = objUser.UserEndDate;
					bool? flag4;
					if (!userEndDate.HasValue)
					{
						flag4 = null;
					}
					else
					{
						bool? flag2 = DateTime.Compare(userEndDate.GetValueOrDefault(), minValue) == 0;
						flag4 = flag2;
					}
					commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(left2, Interaction.IIf((bool)flag4, "NULL", "'" + Strings.Format(objUser.UserEndDate.Value, "yyyy/MM/dd") + "'")), ","), array[8].Value), ",N'"), array[9].Value), "',"), array[10].Value), "  ,"), array[11].Value), " ,"), array[12].Value), ","), array[13].Value), " , "), array[14].Value), ","), array[15].Value), ","), array[16].Value), ","), array[17].Value), ","), array[18].Value), ","), array[19].Value), ","), array[20].Value), ","), array[21].Value), ") "));
					objUser.ActivityLog.SQLType = "INSERT";
					objUser.ActivityLog.TableName = "TblSecurityUser";
					objUser.ActivityLog.SQL = commandText;
					objUser.ActivityLog.ShopIDList = Conversions.ToString(num);
					objUser.ActivityLog.ShopID = num;
					UtilityDAL.BuildSQLLog(objUser.ActivityLog, sqlTransaction);
				}
			}
			sqlTransaction.Commit();
			return true;
		}
		catch (SqlException ex5)
		{
			ProjectData.SetProjectError(ex5);
			SqlException ex6 = ex5;
			sqlTransaction.Rollback();
			throw ex6;
		}
		catch (Exception ex7)
		{
			ProjectData.SetProjectError(ex7);
			Exception ex8 = ex7;
			sqlTransaction.Rollback();
			throw ex8;
		}
		finally
		{
			sqlConnection.Close();
		}
	}

	public bool Update(SecurityUser objUser, string PreviousShopID = "0", bool IsPreviousShopReplecated = false)
	{
		try
		{
			IsValidateForSave(objUser);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "UPDATE [TblSecurityUser] SET  [GROUP_ID] = @GroupID , [User_name] = @UserName ,  [user_log_id] = @UserLogID , [User_log_Password] =  @UserLogPassword , [USER_EMAIL] = @UserEmail , [USER_COMMENTS] = @UserComments ,  [Shop_id] = @ShopID  , [end_date] =  @EndDate ,  [isCostUser] = @IsCostUser ,  [SystemLanguage] = @SystemLanguage ,  [IsRightToLeft] =  @IsRightToLeft ,   [IsWebUser] =  @IsWebUser,   [ApplyAdjustment] =  @ApplyAdjustment,   [ApplyOpenAdjustment] =  @ApplyOpenAdjustment,   [RestrictPOSCustomerEntry] =  @RestrictPOSCustomerEntry,   [RestrictPOSProductEntry] =  @RestrictPOSProductEntry,   [AllowPOSDiscountEditing] =  @AllowPOSDiscountEditing,   [AllowPOSPriceEditing] =  @AllowPOSPriceEditing   , [ShowSecondaryCost] = @ShowSecondaryCost  , [IsByPassBudgetValidation] = @IsByPassBudgetValidation  , [ByPassRFIDRestriction] = @ByPassRFIDRestriction  ,[GlobalUser] = @IsGlobalUser  WHERE User_ID = @UserID ";
			SqlParameter[] array = new SqlParameter[23]
			{
				SQLHelper.CreateParameter("@GroupID", SqlDbType.BigInt, objUser.GroupInfo.GroupID),
				SQLHelper.CreateParameter("@UserName", SqlDbType.NVarChar, objUser.UserName.Trim()),
				SQLHelper.CreateParameter("@UserLogID", SqlDbType.NVarChar, objUser.LoginID.Trim()),
				SQLHelper.CreateParameter("@UserLogPassword", SqlDbType.NVarChar, global::Utility.Utility.SymmetricEncryption.Encrypt(objUser.LoginPassword.Trim(), "f")),
				SQLHelper.CreateParameter("@UserEmail", SqlDbType.NVarChar, objUser.UserEmail.Trim()),
				SQLHelper.CreateParameter("@UserComments", SqlDbType.NVarChar, objUser.UserComments.Trim()),
				SQLHelper.CreateParameter("@ShopID", SqlDbType.BigInt, objUser.ShopInfo.ShopID),
				null,
				null,
				null,
				null,
				null,
				null,
				null,
				null,
				null,
				null,
				null,
				null,
				null,
				null,
				null,
				null
			};
			DateTime minValue = DateTime.MinValue;
			DateTime? userEndDate = objUser.UserEndDate;
			bool? flag;
			if (!userEndDate.HasValue)
			{
				flag = null;
			}
			else
			{
				bool? flag2 = DateTime.Compare(userEndDate.GetValueOrDefault(), minValue) == 0;
				flag = flag2;
			}
			array[7] = SQLHelper.CreateParameter("@EndDate", SqlDbType.DateTime, RuntimeHelpers.GetObjectValue(Interaction.IIf((bool)flag, null, objUser.UserEndDate)));
			array[8] = SQLHelper.CreateParameter("@IsCostUser", SqlDbType.Bit, Convert.ToByte(objUser.IsCostUser));
			array[9] = SQLHelper.CreateParameter("@SystemLanguage", SqlDbType.NVarChar, objUser.SystemLanguage);
			array[10] = SQLHelper.CreateParameter("@IsRightToLeft", SqlDbType.Bit, Convert.ToByte(objUser.IsRightToLeft));
			array[11] = SQLHelper.CreateParameter("@UserID", SqlDbType.BigInt, objUser.UserID);
			array[12] = SQLHelper.CreateParameter("@IsWebUser", SqlDbType.Bit, Convert.ToByte(objUser.IsWebUser));
			array[13] = SQLHelper.CreateParameter("@ApplyAdjustment", SqlDbType.Bit, Convert.ToByte(objUser.ApplyAdjustment));
			array[14] = SQLHelper.CreateParameter("@ApplyOpenAdjustment", SqlDbType.Bit, Convert.ToByte(objUser.ApplyOpenAdjustment));
			array[15] = SQLHelper.CreateParameter("@RestrictPOSCustomerEntry", SqlDbType.Bit, Convert.ToByte(objUser.RestrictPOSCustomerEntry));
			array[16] = SQLHelper.CreateParameter("@RestrictPOSProductEntry", SqlDbType.Bit, Convert.ToByte(objUser.AllowReleaseDownload));
			array[17] = SQLHelper.CreateParameter("@AllowPOSDiscountEditing", SqlDbType.Bit, Convert.ToByte(objUser.AllowPOSDiscountEditing));
			array[18] = SQLHelper.CreateParameter("@AllowPOSPriceEditing", SqlDbType.Bit, Convert.ToByte(objUser.AllowPOSPriceEditing));
			array[19] = SQLHelper.CreateParameter("@ShowSecondaryCost", SqlDbType.Bit, Convert.ToByte(objUser.ShowSecondaryCost));
			array[20] = SQLHelper.CreateParameter("@IsByPassBudgetValidation", SqlDbType.Bit, Convert.ToByte(objUser.IsByPassBudgetLimit));
			array[21] = SQLHelper.CreateParameter("@ByPassRFIDRestriction", SqlDbType.Bit, Convert.ToByte(objUser.IsByPassRFIDRestriction));
			array[22] = SQLHelper.CreateParameter("@IsGlobalUser", SqlDbType.Bit, Convert.ToByte(objUser.chkglobaluser));
			if ((Conversions.ToDouble(PreviousShopID) == (double)objUser.ShopInfo.ShopID) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(PreviousShopID, "0", TextCompare: true) == 0))
			{
				string commandText = text;
				long RecrodAffected = 0L;
				Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, array, ref RecrodAffected));
				object left = Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("UPDATE [TblSecurityUser] SET  [GROUP_ID] = ", array[0].Value), ","), " [User_name] = N'"), array[1].Value.ToString().Replace("'", "''")), "' , "), " [user_log_id] = N'"), array[2].Value.ToString().Replace("'", "''")), "',"), " [User_log_Password] = N'"), array[3].Value.ToString().Replace("'", "''")), "',"), " [USER_EMAIL] = N'"), array[4].Value.ToString().Replace("'", "''")), "' ,"), " [USER_COMMENTS] =N'"), array[5].Value.ToString().Replace("'", "''")), "', "), " [Shop_id] = "), array[6].Value), " ,"), " [end_date] = ");
				minValue = DateTime.MinValue;
				userEndDate = objUser.UserEndDate;
				bool? flag3;
				if (!userEndDate.HasValue)
				{
					flag3 = null;
				}
				else
				{
					bool? flag2 = DateTime.Compare(userEndDate.GetValueOrDefault(), minValue) == 0;
					flag3 = flag2;
				}
				text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(left, Interaction.IIf((bool)flag3, "NULL", "'" + Strings.Format(objUser.UserEndDate.Value, "yyyy/MM/dd") + "'")), " , "), " [isCostUser] = '"), array[8].Value), "' , "), " [SystemLanguage] =N'"), array[9].Value), "' , "), " [IsRightToLeft] =  '"), array[10].Value), "' ,  "), " [IsWebUser] =  '"), array[12].Value), "',  "), " [ApplyAdjustment] =  '"), array[13].Value), "' ,  "), " [ApplyOpenAdjustment] =  '"), array[14].Value), "',  "), " [RestrictPOSCustomerEntry] =  '"), array[15].Value), "' ,  "), " [RestrictPOSProductEntry] = '"), array[16].Value), "' ,  "), " [AllowPOSDiscountEditing] =  '"), array[17].Value), "'  ,  "), " [AllowPOSPriceEditing] =  '"), array[18].Value), "' "), " ,[ShowSecondaryCost] = '"), array[19].Value), "' "), " ,[IsByPassBudgetValidation] = '"), array[20].Value), "' "), " ,[ByPassRFIDRestriction] = '"), array[21].Value), "' "), " ,[GlobalUser] = '"), array[22].Value), "' "), " WHERE User_ID = "), objUser.UserID));
				objUser.ActivityLog.SQLType = "UPDATE";
				objUser.ActivityLog.TableName = "TblSecurityUser";
				objUser.ActivityLog.SQL = text;
				UtilityDAL.BuildSQLLog(objUser.ActivityLog, sqlTransaction);
				objUser.ActivityLog.FormAction = "Update";
				objUser.ActivityLog.RefType = "User ID";
				objUser.ActivityLog.LogRef = Conversions.ToString(objUser.UserID);
				UtilityDAL.BuildActivityLog(objUser.ActivityLog, sqlTransaction);
			}
			else
			{
				object left2 = Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(" IF EXISTS (SELECT * FROM TblSecurityUser WHERE User_ID='" + Conversions.ToString(objUser.UserID), "') "), " UPDATE [TblSecurityUser] SET "), " [GROUP_ID] = "), array[0].Value), ","), " [User_name] = N'"), array[1].Value.ToString().Replace("'", "''")), "' , "), " [user_log_id] = N'"), array[2].Value.ToString().Replace("'", "''")), "',"), " [User_log_Password] = N'"), array[3].Value.ToString().Replace("'", "''")), "',"), " [USER_EMAIL] = N'"), array[4].Value.ToString().Replace("'", "''")), "' ,"), " [USER_COMMENTS] =N'"), array[5].Value.ToString().Replace("'", "''")), "', "), " [Shop_id] = "), array[6].Value), " ,"), " [end_date] = NULL,"), " [isCostUser] = '"), array[8].Value), "' , "), " [SystemLanguage] =N'"), array[9].Value), "' , "), " [IsRightToLeft] =  '"), array[10].Value), "' ,  "), " [IsWebUser] =  '"), array[12].Value), "',  "), " [ApplyAdjustment] =  '"), array[13].Value), "' ,  "), " [ApplyOpenAdjustment] =  '"), array[14].Value), "',  "), " [RestrictPOSCustomerEntry] =  '"), array[15].Value), "' ,  "), " [RestrictPOSProductEntry] = '"), array[16].Value), "' ,  "), " [AllowPOSDiscountEditing] =  '"), array[17].Value), "'  ,  "), " [AllowPOSPriceEditing] =  '"), array[18].Value), "' "), " ,[ShowSecondaryCost] = '"), array[19].Value), "' "), " ,[IsByPassBudgetValidation] = '"), array[20].Value), "' "), " ,[ByPassRFIDRestriction] = '"), array[21].Value), "' "), " ,[GlobalUser] = '"), array[22].Value), "' "), " WHERE User_ID = "), objUser.UserID), " "), " ELSE "), "INSERT INTO [TblSecurityUser] (user_id, [GROUP_ID],[User_name],[user_log_id] ,[User_log_Password] ,[USER_EMAIL] "), " ,[USER_COMMENTS],[Shop_id],[end_date] ,[isCostUser],[SystemLanguage],[IsRightToLeft],[IsWebUser], [ApplyAdjustment], [ApplyOpenAdjustment], [RestrictPOSCustomerEntry],[RestrictPOSProductEntry],[AllowPOSDiscountEditing],[AllowPOSPriceEditing],[showSecondaryCost],[IsByPassBudgetValidation],[ByPassRFIDRestriction],[GlobalUser])"), " VALUES ("), objUser.UserID), " , "), array[0].Value), " ,N'"), array[1].Value.ToString().Replace("'", "''")), "'  ,N'"), array[2].Value.ToString().Replace("'", "''")), "'  ,N'"), array[3].Value.ToString().Replace("'", "''")), "' ,N'"), array[4].Value.ToString().Replace("'", "''")), "', "), "'"), array[5].Value.ToString().Replace("'", "''")), "',"), array[6].Value), ",");
				minValue = DateTime.MinValue;
				userEndDate = objUser.UserEndDate;
				bool? flag4;
				if (!userEndDate.HasValue)
				{
					flag4 = null;
				}
				else
				{
					bool? flag2 = DateTime.Compare(userEndDate.GetValueOrDefault(), minValue) == 0;
					flag4 = flag2;
				}
				text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(left2, Interaction.IIf((bool)flag4, "NULL", "'" + Strings.Format(objUser.UserEndDate.Value, "yyyy/MM/dd") + "'")), ","), array[8].Value), ",N'"), array[9].Value), "',"), array[10].Value), "  ,"), array[11].Value), " ,"), array[12].Value), ","), array[13].Value), " , "), array[14].Value), ","), array[15].Value), ","), array[16].Value), ","), array[17].Value), ","), array[18].Value), ","), array[19].Value), ","), array[20].Value), ","), array[22].Value), ") "));
				string commandText2 = text;
				long RecrodAffected = 0L;
				Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, array, ref RecrodAffected));
				objUser.ActivityLog.SQLType = "UPDATE";
				objUser.ActivityLog.TableName = "TblSecurityUser";
				objUser.ActivityLog.SQL = text;
				UtilityDAL.BuildSQLLog(objUser.ActivityLog, sqlTransaction);
				objUser.ActivityLog.FormAction = "Update";
				objUser.ActivityLog.RefType = "User ID";
				objUser.ActivityLog.LogRef = Conversions.ToString(objUser.UserID);
				UtilityDAL.BuildActivityLog(objUser.ActivityLog, sqlTransaction);
				text = "UPDATE [TblSecurityUser] SET  [end_date] = '" + DateTime.Now.Date.AddDays(-1.0).ToString("yyyy-MM-dd") + "' WHERE User_ID = " + Conversions.ToString(objUser.UserID);
				objUser.ActivityLog.ShopID = Conversions.ToInteger(PreviousShopID);
				objUser.ActivityLog.SQLType = "UPDATE";
				objUser.ActivityLog.TableName = "TblSecurityUser";
				objUser.ActivityLog.SQL = text;
				UtilityDAL.BuildSQLLog(objUser.ActivityLog, sqlTransaction);
				objUser.ActivityLog.FormAction = "Update";
				objUser.ActivityLog.RefType = "User ID";
				objUser.ActivityLog.LogRef = Conversions.ToString(objUser.UserID);
				UtilityDAL.BuildActivityLog(objUser.ActivityLog, sqlTransaction);
			}
			if (objUser.chkglobaluser)
			{
				text = "";
				text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("select shop_id, shop_name from tbldefshops where IsReplecatedShop = 1 and shop_id <> ", array[6].Value), " "));
				DataTable dataTable = new DALReports().GetDataTable(text);
				foreach (DataRow row in dataTable.Rows)
				{
					int num = Conversions.ToInteger(row["shop_id"]);
					object left3 = Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(" IF EXISTS (SELECT * FROM TblSecurityUser WHERE User_ID='" + Conversions.ToString(objUser.UserID), "') begin "), " UPDATE [TblSecurityUser] SET "), " [GROUP_ID] = "), array[0].Value), ","), " [User_name] = N'"), array[1].Value.ToString().Replace("'", "''")), "' , "), " [user_log_id] = N'"), array[2].Value.ToString().Replace("'", "''")), "',"), " [User_log_Password] = N'"), array[3].Value.ToString().Replace("'", "''")), "',"), " [USER_EMAIL] = N'"), array[4].Value.ToString().Replace("'", "''")), "' ,"), " [USER_COMMENTS] =N'"), array[5].Value.ToString().Replace("'", "''")), "', "), " [Shop_id] = "), num), " ,"), " [end_date] = NULL,"), " [isCostUser] = '"), array[8].Value), "' , "), " [SystemLanguage] =N'"), array[9].Value), "' , "), " [IsRightToLeft] =  '"), array[10].Value), "' ,  "), " [IsWebUser] =  '"), array[12].Value), "',  "), " [ApplyAdjustment] =  '"), array[13].Value), "' ,  "), " [ApplyOpenAdjustment] =  '"), array[14].Value), "',  "), " [RestrictPOSCustomerEntry] =  '"), array[15].Value), "' ,  "), " [RestrictPOSProductEntry] = '"), array[16].Value), "' ,  "), " [AllowPOSDiscountEditing] =  '"), array[17].Value), "'  ,  "), " [AllowPOSPriceEditing] =  '"), array[18].Value), "' "), " ,[ShowSecondaryCost] = '"), array[19].Value), "' "), " ,[IsByPassBudgetValidation] = '"), array[20].Value), "' "), " ,[ByPassRFIDRestriction] = '"), array[21].Value), "' "), " ,[GlobalUser] = '"), array[22].Value), "' "), " WHERE User_ID = "), objUser.UserID), " "), "END "), " ELSE begin "), " INSERT INTO [TblSecurityUser] (user_id, [GROUP_ID],[User_name],[user_log_id] ,[User_log_Password] ,[USER_EMAIL] "), " ,[USER_COMMENTS],[Shop_id],[end_date] ,[isCostUser],[SystemLanguage],[IsRightToLeft],[IsWebUser], [ApplyAdjustment], [ApplyOpenAdjustment], [RestrictPOSCustomerEntry],[RestrictPOSProductEntry],[AllowPOSDiscountEditing],[AllowPOSPriceEditing],[showSecondaryCost],[IsByPassBudgetValidation],[ByPassRFIDRestriction],[GlobalUser])"), " VALUES ("), objUser.UserID), " , "), array[0].Value), " ,N'"), array[1].Value.ToString().Replace("'", "''")), "'  ,N'"), array[2].Value.ToString().Replace("'", "''")), "'  ,N'"), array[3].Value.ToString().Replace("'", "''")), "' ,N'"), array[4].Value.ToString().Replace("'", "''")), "', "), "'"), array[5].Value.ToString().Replace("'", "''")), "',"), num), ",");
					minValue = DateTime.MinValue;
					userEndDate = objUser.UserEndDate;
					bool? flag5;
					if (!userEndDate.HasValue)
					{
						flag5 = null;
					}
					else
					{
						bool? flag2 = DateTime.Compare(userEndDate.GetValueOrDefault(), minValue) == 0;
						flag5 = flag2;
					}
					text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(left3, Interaction.IIf((bool)flag5, "NULL", "'" + Strings.Format(objUser.UserEndDate.Value, "yyyy/MM/dd") + "'")), ","), array[8].Value), ",N'"), array[9].Value), "',"), array[10].Value), "  ,"), array[11].Value), " ,"), array[12].Value), ","), array[13].Value), " , "), array[14].Value), ","), array[15].Value), ","), array[16].Value), ","), array[17].Value), ","), array[18].Value), ","), array[19].Value), ","), array[20].Value), ",'"), array[22].Value), "  ') end "));
					objUser.ActivityLog.SQLType = "UPDATE";
					objUser.ActivityLog.TableName = "TblSecurityUser";
					objUser.ActivityLog.SQL = text;
					objUser.ActivityLog.ShopID = num;
					objUser.ActivityLog.ShopIDList = Conversions.ToString(num);
					UtilityDAL.BuildSQLLog(objUser.ActivityLog, sqlTransaction);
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

	/// <summary>
	/// </summary>
	public DataTable GetAll(int GroupID)
	{
		try
		{
			string selectCommandText = "SELECT TblSecurityUser.User_id as [User ID],TblSecurityUser.GROUP_ID as [Group ID], TblSecurityUser.[User_name] as [User Name],TblSecurityUser.[user_log_id] as [User Log ID], TblSecurityUser.[User_log_Password] as [User Log Password], TblSecurityUser.[USER_EMAIL] as [User Email] , TblSecurityUser.[USER_COMMENTS] as [User Comments],TblSecurityUser.[Shop_id] as [Shop ID], tblDefShops.shop_name as [Shop] , TblSecurityUser.[end_date] as [End Date], TblSecurityUser.[isCostUser] as [View Cost Price], TblSecurityUser.[SystemLanguage] [System Language] , TblSecurityUser.[IsRightToLeft] as [Is Right To Left] ,  IsNULL(TblSecurityUser.[IsWebUser],0) as [Is Web User],  IsNULL(TblSecurityUser.[ApplyAdjustment],0) as [Apply Adjustment],  IsNULL(TblSecurityUser.[ApplyOpenAdjustment],0) as [Apply Open Adjustment],   IsNULL(TblSecurityUser.[RestrictPOSCustomerEntry],0) as [Hide Stock In Help Window],  IsNULL(TblSecurityUser.[RestrictPOSProductEntry],0) as [Allow Release Download],  IsNULL(TblSecurityUser.[AllowPOSDiscountEditing],0) as [Allow POS Discount Editing],  IsNULL(TblSecurityUser.[AllowPOSPriceEditing],0) as [Allow POS Price Editing]  , IsNULL(TblSecurityUser.[showSecondaryCost],0) as [show Secondary Cost]  , IsNULL(TblSecurityUser.[IsByPassBudgetValidation],0) as [Bypass PO Budget Limit]  , ISNULL(TblSecurityUser.[ByPassRFIDRestriction],0) as [Bypass RFID Restriction], ISNULL(tblDefShops.IsReplecatedShop,0) AS [IsReplecatedShop] ,  ISNULL(TblSecurityUser.[GlobalUser],0) as [GlobalUser]   FROM TblSecurityUser LEFT OUTER JOIN tblDefShops ON TblSecurityUser.Shop_id = tblDefShops.shop_id WHERE TblSecurityUser.GROUP_ID = " + Conversions.ToString(GroupID) + " ORDER BY TblSecurityUser.User_id DESC ";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable("SecurityUsers");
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

	public SecurityUser GetByID(int intUserID)
	{
		SecurityUser result = default(SecurityUser);
		return result;
	}

	/// <summary>
	///  This function will get an object of SecurityUser class
	///  and will query to database for the valid user information 
	///  against the ginven values of loginDI and LoginPassword.
	///  If userID not found or Password does't match then the function will throw an Exception
	///  other wise the same class object would be return with details of the login user
	///  </summary>
	public SecurityUser FindValidUser(string strUserLoginID, string strUserLoginPassword)
	{
		try
		{
			string commandText = " select a.group_name [Group Name], a.group_type [Group Type], b.user_id [User ID], b.User_log_id [User Log ID], b.User_log_password [User Log Password], b.User_name [User Name], b.shop_id [Shop ID], tblDefShops.[shop_code], tblDefShops.[shop_name], b.isCostUser [Is Cost User], b.USER_COMMENTS [User Comments], b.USER_EMAIL [User Email], b.End_date [End Date], b.SystemLanguage [System Language], b.IsRightToLeft [Is RightToLeft], tblDefShops.ShopMembershipCode AS [Shop Membership Code], tblDefShops.IsReplecatedShop [Is Replicated Shop], a.IsSelectedShop [Is Selected Shop], a.group_ID [Group ID], b.ApplyAdjustment [Apply Adjustment], b.ApplyOpenAdjustment [Apply Open Adjustment], AllowPOSDiscountEditing [Allow POS Discount Editing], AllowPOSPriceEditing [Allow POS Price Editing], RestrictPOSCustomerEntry [Hide Stock In Help],tblDefShops.address,RestrictPOSProductEntry [Allow Release Update],isnull(showSecondaryCost,0) as showSecondaryCost  FROM tblSecurityGroup a INNER JOIN   TblSecurityUser b ON a.GROUP_ID = b.GROUP_ID LEFT OUTER JOIN    tblDefShops ON b.Shop_id = tblDefShops.shop_id   where b.user_log_id = '" + strUserLoginID.Replace("'", "''") + "' and isnull(b.end_date,GETDATE()+1) >= DATEADD(dd, 0, DATEDIFF(dd, 0, getdate())) and tblDefShops.closing_date is null";
			SecurityUser securityUser;
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (!sqlDataReader.HasRows)
				{
					throw new Exception("Login ID not found.");
				}
				securityUser = new SecurityUser();
				sqlDataReader.Read();
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(sqlDataReader["User log password"].ToString(), string.Empty, TextCompare: true) == 0)
				{
					throw new Exception("Invalid Password.");
				}
				if (!strUserLoginPassword.Equals(global::Utility.Utility.SymmetricEncryption.Decrypt(Conversions.ToString(sqlDataReader["User log password"]), "f")))
				{
					throw new Exception("Invalid Password.");
				}
				securityUser.UserID = Conversions.ToInteger(sqlDataReader["user id"]);
				securityUser.UserName = Conversions.ToString(sqlDataReader["User name"]);
				securityUser.LoginID = Conversions.ToString(sqlDataReader["User log id"]);
				securityUser.LoginPassword = global::Utility.Utility.SymmetricEncryption.Decrypt(Conversions.ToString(sqlDataReader["User log password"]), "f");
				securityUser.UserEmail = Conversions.ToString(sqlDataReader["user email"]);
				securityUser.UserComments = Conversions.ToString(sqlDataReader["user Comments"]);
				object obj = Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(sqlDataReader["end date"])), null, RuntimeHelpers.GetObjectValue(sqlDataReader["end date"]));
				DateTime? dateTime = default(DateTime?);
				securityUser.UserEndDate = ((obj != null) ? ((DateTime?)obj) : dateTime);
				securityUser.IsCostUser = Conversions.ToBoolean(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(sqlDataReader["is Cost User"])), false, RuntimeHelpers.GetObjectValue(sqlDataReader["is Cost User"])));
				securityUser.ShopInfo.ShopID = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(sqlDataReader["shop id"])), null, RuntimeHelpers.GetObjectValue(sqlDataReader["shop id"])));
				securityUser.ShopInfo.ShopName = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(sqlDataReader["shop_name"])), null, RuntimeHelpers.GetObjectValue(sqlDataReader["shop_name"])));
				securityUser.ShopInfo.ShopCode = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(sqlDataReader["shop_code"])), null, RuntimeHelpers.GetObjectValue(sqlDataReader["shop_code"])));
				securityUser.ShopInfo.shopAddress = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(sqlDataReader["address"])), null, RuntimeHelpers.GetObjectValue(sqlDataReader["address"])));
				securityUser.GroupInfo.GroupType = checked((int)Math.Round(Conversion.Val(sqlDataReader["group type"].ToString())));
				securityUser.GroupInfo.GroupName = Conversions.ToString(sqlDataReader["group name"]);
				securityUser.GroupInfo.GroupID = Conversions.ToInteger(sqlDataReader["group ID"]);
				securityUser.SystemLanguage = sqlDataReader["System Language"].ToString();
				securityUser.IsRightToLeft = Conversions.ToBoolean(Interaction.IIf(Information.IsDBNull(sqlDataReader["Is RightToLeft"].ToString()) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(sqlDataReader["Is RightToLeft"].ToString().Trim(), "", TextCompare: true) == 0), false, sqlDataReader["Is RightToLeft"].ToString()));
				securityUser.ShowSecondaryCost = Conversions.ToBoolean(Interaction.IIf(Information.IsDBNull(sqlDataReader["showSecondaryCost"].ToString()) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(sqlDataReader["showSecondaryCost"].ToString().Trim(), "", TextCompare: true) == 0), false, sqlDataReader["showSecondaryCost"].ToString()));
				securityUser.ShopInfo.shopMembershipCode = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(sqlDataReader["Shop Membership Code"])), "", RuntimeHelpers.GetObjectValue(sqlDataReader["Shop Membership Code"])));
				if (Conversions.ToBoolean(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(sqlDataReader["Is Replicated Shop"])), false, true)))
				{
					securityUser.ShopInfo.IsReplicatedShop = Convert.ToByte(RuntimeHelpers.GetObjectValue(sqlDataReader["Is Replicated Shop"])) != 0;
				}
				else
				{
					securityUser.ShopInfo.IsReplicatedShop = false;
				}
				if (Conversions.ToBoolean(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(sqlDataReader["Is Selected Shop"])), false, true)))
				{
					securityUser.GroupInfo.IsSelectedShop = Convert.ToByte(RuntimeHelpers.GetObjectValue(sqlDataReader["Is Selected Shop"])) != 0;
				}
				else
				{
					securityUser.GroupInfo.IsSelectedShop = false;
				}
				securityUser.ApplyAdjustment = Conversions.ToBoolean(Interaction.IIf(Information.IsDBNull(sqlDataReader["Apply Adjustment"].ToString()) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(sqlDataReader["Apply Adjustment"].ToString().Trim(), "", TextCompare: true) == 0), false, sqlDataReader["Apply Adjustment"].ToString()));
				securityUser.ApplyOpenAdjustment = Conversions.ToBoolean(Interaction.IIf(Information.IsDBNull(sqlDataReader["Apply Open Adjustment"].ToString()) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(sqlDataReader["Apply Open Adjustment"].ToString().Trim(), "", TextCompare: true) == 0), false, sqlDataReader["Apply Open Adjustment"].ToString()));
				securityUser.AllowPOSDiscountEditing = Conversions.ToBoolean(Interaction.IIf(Information.IsDBNull(sqlDataReader["Allow POS Discount Editing"].ToString()) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(sqlDataReader["Allow POS Discount Editing"].ToString().Trim(), "", TextCompare: true) == 0), false, sqlDataReader["Allow POS Discount Editing"].ToString()));
				securityUser.AllowPOSPriceEditing = Conversions.ToBoolean(Interaction.IIf(Information.IsDBNull(sqlDataReader["Allow POS Price Editing"].ToString()) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(sqlDataReader["Allow POS Price Editing"].ToString().Trim(), "", TextCompare: true) == 0), false, sqlDataReader["Allow POS Price Editing"].ToString()));
				securityUser.RestrictPOSCustomerEntry = Conversions.ToBoolean(Interaction.IIf(Information.IsDBNull(sqlDataReader["Hide Stock In Help"].ToString()) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(sqlDataReader["Hide Stock In Help"].ToString().Trim(), "", TextCompare: true) == 0), false, sqlDataReader["Hide Stock In Help"].ToString()));
				securityUser.AllowReleaseDownload = Conversions.ToBoolean(Interaction.IIf(Information.IsDBNull(sqlDataReader["Allow Release Update"].ToString()) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(sqlDataReader["Allow Release Update"].ToString().Trim(), "", TextCompare: true) == 0), false, sqlDataReader["Allow Release Update"].ToString()));
				commandText = "Select * from tblComputerList  where computer_name ='" + Environment.MachineName + "' and isnull(InActive,0) = 0 ";
				using SqlDataReader sqlDataReader2 = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
				if (!sqlDataReader2.HasRows)
				{
					securityUser.POSCode = "";
					securityUser.POSType = "";
					securityUser.AttachedFBRPOSID = 0;
					global::Utility.Utility.gObjComputerID = 0;
					throw new Exception("Computer not found!");
				}
				sqlDataReader2.Read();
				securityUser.POSCode = sqlDataReader2["pos_code"].ToString();
				securityUser.POSType = "" + sqlDataReader2["Computer_Type"].ToString();
				securityUser.AttachedFBRPOSID = Conversions.ToInteger(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(sqlDataReader2["POSID"].ToString(), string.Empty, TextCompare: true) == 0, 0, "" + sqlDataReader2["POSID"].ToString()));
				global::Utility.Utility.gObjComputerID = Conversions.ToInteger(sqlDataReader2["Computer_ID"].ToString());
			}
			return securityUser;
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

	public DataTable GetUserFormRights(int intUserID)
	{
		try
		{
			string selectCommandText = "SELECT     tblSecurityForm.FORM_Name_New as [Form Name], tblSecurityFormControl.ControlCaption as [Control Caption], tblSecurityFormControl.ControlName as [Control Name] ,tblSecurityForm.Form_Category as  [Form Category], tblSecurityForm.VisibleAt as [Visible At] FROM         tblSecurityGroup INNER JOIN TblSecurityUser ON tblSecurityGroup.GROUP_ID = TblSecurityUser.GROUP_ID INNER JOIN tblSecurityControlRight ON tblSecurityGroup.GROUP_ID = tblSecurityControlRight.GroupID INNER JOIN tblSecurityFormControl ON tblSecurityControlRight.ControlID = tblSecurityFormControl.ControlID INNER JOIN tblSecurityForm ON tblSecurityFormControl.FormID = tblSecurityForm.FORM_ID  WHERE     (TblSecurityUser.User_id = " + Conversions.ToString(intUserID) + ")";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetUserFormList.ToString());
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

	public DataTable GetUserShops(SecurityUser objUser)
	{
		try
		{
			string text;
			if (objUser.GroupInfo.GroupType == 3)
			{
				text = "SELECT  c.shop_code as [Shop Code] , c.shop_name  as [Shop Name] , '['+ c.shop_code +']   '+ c.shop_name  as Shop , c.shop_id as [Shop ID], b.User_id as  [User ID],  tblDefShopGroups1.field_name as [Group Name] , c.sort_order as [Sort Order], c.shop_code as [Shop Code], c.ownership as [Owner Ship], c.isreplecatedshop, c.closing_date  FROM tblSecurityGroup a INNER JOIN TblSecurityUser b ON a.GROUP_ID = b.GROUP_ID INNER JOIN tblDefShops c ON b.Shop_id = c.shop_id INNER JOIN tblDefShopGroups d ON  c.shop_group_id = d.shop_group_id INNER JOIN tblDefShopGroups tblDefShopGroups1 ON c.shop_group_id = tblDefShopGroups1.shop_group_id    WHERE (b.User_id = '" + Conversions.ToString(objUser.UserID) + "') order by  c.sort_order, c.shop_Name";
			}
			else if (objUser.GroupInfo.GroupType == 1)
			{
				text = "SELECT    a.shop_code as [Shop Code] , a.shop_name  as  [Shop Name], '['+ a.shop_code +']   '+ a.shop_name  as Shop  , a.shop_id as [Shop ID],  a.sort_order as [Sort Order] , a.shop_code as [Shop Code], a.ownership as [Owner Ship] , a.isreplecatedshop, a.closing_date  FROM  tblDefShops a , tblDefShopGroups b  WHERE a.shop_group_id = b.shop_group_id  Order by  a.sort_order, a.shop_Name";
			}
			else if (objUser.GroupInfo.GroupType == 2)
			{
				text = "SELECT    tblDefShops.shop_code as [Shop Code] , tblDefShops.shop_name  as  [Shop Name], '['+ tblDefShops.shop_code +']   '+ tblDefShops.shop_name  as Shop  , tblDefShops.shop_id as [Shop ID],  tblDefShops.sort_order as [Sort Order] , tblDefShops.shop_code as [Shop Code], tblDefShops.ownership as [Owner Ship], tblDefShops.isreplecatedshop, tblDefShops.closing_date  FROM         tblDefShops  INNER JOIN                      tblDefShopGroups ON tblDefShops.shop_group_id = tblDefShopGroups.shop_group_id INNER JOIN                      tblSecurityGroupShops ON tblDefShops.shop_id = tblSecurityGroupShops.Shop_Id INNER JOIN                      tblSecurityGroup ON tblSecurityGroupShops.Group_Id = tblSecurityGroup.GROUP_ID WHERE     (tblSecurityGroup.GROUP_ID =                          (SELECT     TblSecurityUser.group_id                            From TblSecurityUser                            WHERE      User_id = '" + Conversions.ToString(objUser.UserID) + "')) ORDER BY tblDefShops.sort_order,  tblDefShops.shop_name";
				using SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, text, null);
				if (!sqlDataReader.HasRows)
				{
					text = "SELECT    a.shop_code as [Shop Code] , a.shop_name  as  [Shop Name], '['+ a.shop_code +']   '+ a.shop_name  as Shop  , a.shop_id as [Shop ID],  a.sort_order as [Sort Order] , a.shop_code as [Shop Code], a.ownership as [Owner Ship], a.isreplecatedshop, a.closing_date FROM  tblDefShops a , tblDefShopGroups b  WHERE a.shop_group_id = b.shop_group_id  Order by  a.sort_order, a.shop_Name";
				}
			}
			else
			{
				text = "SELECT    a.shop_code as [Shop Code] , a.shop_name  as  [Shop Name], '['+ a.shop_code +']   '+ a.shop_name  as Shop  , a.shop_id as [Shop ID],  a.sort_order as [Sort Order] , a.shop_code as [Shop Code], a.isreplecatedshop  FROM tblDefShops a INNER JOIN tblDefShopGroups ON a.shop_group_id = tblDefShopGroups.shop_group_id ORDER BY a.sort_order, a.Shop_Name, a.ownership , a.isreplecatedshop, a.closing_date";
			}
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(text, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetUserShopList.ToString());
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

	public DataTable GetUserList()
	{
		try
		{
			string selectCommandText = "SELECT TblSecurityUser.User_name, TblSecurityUser.User_id FROM tblSecurityGroup INNER JOIN  TblSecurityUser ON tblSecurityGroup.GROUP_ID = TblSecurityUser.GROUP_ID  WHERE (tblSecurityGroup.GROUP_TYPE = 1 OR tblSecurityGroup.GROUP_TYPE = 2)  Order By TblSecurityUser.User_name ";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable();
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

	public DataTable GetActiveUser()
	{
		try
		{
			string selectCommandText = "SELECT TblSecurityUser.User_name, TblSecurityUser.User_id FROM tblSecurityGroup INNER JOIN  TblSecurityUser ON tblSecurityGroup.GROUP_ID = TblSecurityUser.GROUP_ID  WHERE (tblSecurityGroup.GROUP_TYPE = 1 OR tblSecurityGroup.GROUP_TYPE = 2)  and TblSecurityUser.end_date is null Order By TblSecurityUser.User_name ";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable();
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

	public DataTable GetUserListWithShopID()
	{
		try
		{
			string selectCommandText = "SELECT TblSecurityUser.User_name, TblSecurityUser.User_id, TblSecurityUser.Shop_id FROM TblSecurityUser";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable();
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

	public bool ChangePassword(SecurityUser objUser)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "UPDATE tblSecurityUser SET user_log_password = N'" + global::Utility.Utility.SymmetricEncryption.Encrypt(objUser.LoginPassword.Trim(), "f") + "' WHERE user_log_id=N'" + objUser.LoginID + "'";
			string commandText = text;
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected));
			objUser.ActivityLog.SQLType = "UPDATE";
			objUser.ActivityLog.TableName = "TblSecurityUser";
			objUser.ActivityLog.SQL = text;
			UtilityDAL.BuildSQLLog(objUser.ActivityLog, sqlTransaction);
			text = "update tblsecurityuser set user_log_password = '" + global::Utility.Utility.SymmetricEncryption.Encrypt(objUser.LoginPassword.Trim(), "f") + "' where candela_client_id = " + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + " and user_log_id='" + objUser.LoginID + "'";
			objUser.ActivityLog.SQLType = "UPDATE";
			objUser.ActivityLog.TableName = "TblSecurityUser";
			objUser.ActivityLog.SQL = text;
			UtilityDAL.BuildSQLLogForWebstore(objUser.ActivityLog, sqlTransaction);
			objUser.ActivityLog.FormAction = "UPDATE";
			objUser.ActivityLog.RefType = "user_log_id";
			objUser.ActivityLog.LogRef = Conversions.ToString(objUser.UserID);
			UtilityDAL.BuildActivityLog(objUser.ActivityLog, sqlTransaction);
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
	}

	public DateTime ExpiryDate()
	{
		checked
		{
			DateTime result = default(DateTime);
			try
			{
				string commandText = "SELECT config_value FROM tblRCMSConfiguration WHERE config_name='CandelaLED'";
				string text = global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("CandelaLED"), "f");
				string text2 = "";
				DateTime dateTime = default(DateTime);
				if (text.Contains("/"))
				{
					string text3 = text.Split(' ')[0];
					string[] array = default(string[]);
					if (text3.Contains("/"))
					{
						array = text3.Split('/');
					}
					int num = 0;
					if (array.Length != 0)
					{
						int num2 = array.Length - 1;
						num = 0;
						while (true)
						{
							int num3 = num;
							int num4 = num2;
							if (num3 <= num4)
							{
								if ((num == 0) & (array[0].Length == 1))
								{
									array[num] = "0" + array[num];
								}
								if ((num == 1) & (array[1].Length == 1))
								{
									array[num] = "0" + array[num];
								}
								text2 = text2 + array[num] + "-";
								num++;
								continue;
							}
							break;
						}
					}
					else
					{
						text2 = "2000-01-01";
					}
					text2 = text2.TrimEnd('-');
					dateTime = DateTime.ParseExact(text2, "MM-dd-yyyy", CultureInfo.InvariantCulture);
				}
				else
				{
					using SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
					if (!sqlDataReader.HasRows)
					{
						throw new Exception("Key doesn't Exists");
					}
					while (sqlDataReader.Read())
					{
						dateTime = Convert.ToDateTime(global::Utility.Utility.SymmetricEncryption.Decrypt(sqlDataReader[0].ToString(), "f"));
					}
				}
				result = dateTime.AddDays(28.0);
				return result;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				DateTime dateTime = Convert.ToDateTime("2000-01-01");
				ProjectData.ClearProjectError();
			}
			return result;
		}
	}

	public bool ChkDbConfig(SecurityUser objuser)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		bool result;
		try
		{
			string empty = string.Empty;
			empty = "if exists (select * from dbo.sysobjects where name = 'datalog_insert' and OBJECTPROPERTY(id, 'IsTrigger') = 1)  begin  Drop Trigger datalog_insert INSERT INTO tblActivityLog([shop_id],[form_caption] ,[form_action],[user_id],[action_date],[log_ref],[ref_type] ,[log_group], ApplicationVersion)  VALUES(" + Conversions.ToString(objuser.ShopInfo.ShopID) + " , 'Login', 'Drop trigger' , " + Conversions.ToString(objuser.UserID) + " , getdate() , '' , '' , 'Drop trigger datalog_insert','" + Assembly.GetEntryAssembly().GetName().Version.ToString().Replace(".", "") + "') end ";
			SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, empty, null);
			empty = "select * from dbo.sysobjects where name = 'DataLogTemp_insert' and OBJECTPROPERTY(id, 'IsTrigger') = 1 ";
			DataRow dataRow = new DALReports().ReturnDataRow(empty);
			if (dataRow == null)
			{
				empty = (((double)objuser.GroupInfo.GroupType != Conversions.ToDouble("3")) ? "Create TRIGGER [DataLogTemp_insert] ON [dbo].[tblDataLogTemp] FOR INSERT AS DECLARE @DId varchar(100) select @DId=(SELECT  pk_id FROM INSERTED) Declare @Items as table(items varchar (8000))\tDeclare @ShopIDs nvarchar(4000) select @ShopIDs = (select Shop_ids from inserted) if @ShopIds = '' or @shopIDs is null or @shopIDs = '0' or @shopIDs = '-1' begin INSERT into tblDataLogShopWiseTemp(DataId, ShopId) select @DId,shop_id from tblDefshops where isReplecatedShop=1 UNION select @DId,shop_id from tblShopconfiguration where config_name='IsWebShop' and config_value='True'; End else if @shopIDs <> '' begin insert into @Items Select * from dbo.split2(@shopIDs , ',') Declare @Id int while ( select count(*) from @Items) > 0 begin select top 1  @ID = Items from @Items INSERT into tblDataLogShopWiseTemp(DataId, ShopId) select @DId,@ID from tblDefshops where isReplecatedShop=1 and Shop_ID = @ID; Delete @Items Where items = @Id End End " : " Create TRIGGER [DataLogTemp_insert] ON [dbo].[tblDataLogTemp] FOR INSERT AS DECLARE @DId varchar(100) SELECT @DId = (SELECT pk_id FROM INSERTED) DECLARE @Items AS table(items varchar (8000)) DECLARE @ShopIDs nvarchar(4000) SELECT @ShopIDs = (SELECT Shop_ids FROM INSERTED) IF @ShopIds = '' OR @shopIDs IS NULL or @shopIDs = '-1' or @shopIDs = '0' BEGIN INSERT INTO tblDataLogShopWiseTemp(DataId,ShopId) SELECT @DId,shop_id FROM tblDefShops WHERE  Shop_id=(select distinct Shop_ID from tblsecurityuser where isnull(shop_id,0)<>0); END ELSE IF @shopIDs <> '' BEGIN INSERT INTO @Items SELECT * FROM dbo.split2(@shopIDs , ',') DECLARE @Id int WHILE (SELECT count(*) FROM @Items) > 0  BEGIN SELECT TOP 1 @ID = Items FROM  @Items INSERT INTO tblDataLogShopWiseTemp(DataId, ShopId) SELECT @DId,@ID FROM tblDefshops WHERE isReplecatedShop = 1 And Shop_ID = @ID; DELETE @Items WHERE Items = @Id  END END ");
				SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, empty, null);
				objuser.ActivityLog.ShopID = objuser.ShopInfo.ShopID;
				objuser.ActivityLog.ScreenTitle = "Login";
				objuser.ActivityLog.LogGroup = "Create trigger DataLogTemp_insert ";
				objuser.ActivityLog.UserID = objuser.UserID;
				objuser.ActivityLog.FormAction = "Create trigger";
				objuser.ActivityLog.TableName = "DataLogTemp_insert";
				objuser.ActivityLog.SQL = empty;
				UtilityDAL.BuildActivityLog(objuser.ActivityLog, sqlTransaction);
			}
			sqlTransaction.Commit();
			result = true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			result = false;
			ProjectData.ClearProjectError();
		}
		finally
		{
			sqlConnection.Close();
		}
		return result;
	}

	public DateTime GetLastRecoveryDate(string dbname)
	{
		try
		{
			string empty = string.Empty;
			empty = "DECLARE @DB nvarchar(max) SET @DB = N'" + dbname + "'; DECLARE @Command nvarchar(max); DECLARE @ExecCommand nvarchar(max); CREATE TABLE #DBInfoTemp ( ParentObject varchar(255)  , [Object] varchar(255)  , Field varchar(255)  , [Value] varchar(255)  );  CREATE TABLE #LastCkTemp  (  DatabaseName varchar(255) , LastKnownGoodDate varchar(255)  );  IF @DB IS NULL  BEGIN  SET @Command = N'  INSERT INTO #DBInfoTemp  EXEC (''DBCC DBINFO([?]) WITH TABLERESULTS'');'  End  Else  BEGIN  SET @Command = N'  INSERT INTO #DBInfoTemp  EXEC (''DBCC DBINFO([' + @DB + ']) WITH TABLERESULTS'');'  End  SET @ExecCommand = @Command + N'  INSERT INTO #LastCkTemp  SELECT  MAX(CASE WHEN di.Field = ''dbi_dbname''  THEN di.Value  ELSE NULL  END) AS DatabaseName     , MAX(CASE WHEN di.Field = ''dbi_dbccLastKnownGood''  THEN di.Value  ELSE NULL  END) AS LastCheckDBDate  FROM #DBInfoTemp di  WHERE  di.Field = ''dbi_dbccLastKnownGood''  OR di.Field = ''dbi_dbname'';  TRUNCATE TABLE #DBInfoTemp;';  IF @DB IS NULL  BEGIN  EXEC sp_MSforeachdb @ExecCommand;  End  Else  BEGIN  EXEC (@ExecCommand);  End SELECT  ck.DatabaseName ,convert(varchar(24),ck.LastKnownGoodDate,101) as date  FROM #LastCkTemp ck;  DROP TABLE #LastCkTemp, #DBInfoTemp; ";
			DataRow dataRow = new DALReports().ReturnDataRow(empty);
			if (dataRow != null)
			{
				return Conversions.ToDate(dataRow["date"]);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		DateTime result = default(DateTime);
		return result;
	}

	public DataTable GetAllUsersPOLimit(int GroupID)
	{
		try
		{
			string selectCommandText = " Select User_id [User ID], User_name [User Name], isnull(Po_Approval_Limit,0.00) [PO Approval Limit]  FROM TblSecurityUser  WHERE GROUP_ID = " + Conversions.ToString(GroupID) + " ORDER BY TblSecurityUser.User_name ASC ";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable("SecurityUsersLimit");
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

	public bool UpdatePoApprovalLimit(List<SecurityUser> objUser)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			foreach (SecurityUser item in objUser)
			{
				string text = "UPDATE [TblSecurityUser] SET  [PO_Approval_Limit] =  " + Conversions.ToString(item.PoApprovalLimit) + "  WHERE User_ID =" + Conversions.ToString(item.UserID);
				long RecrodAffected = 0L;
				Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected));
				item.ActivityLog.SQLType = "UPDATE";
				item.ActivityLog.TableName = "TblSecurityUser";
				item.ActivityLog.SQL = text;
				UtilityDAL.BuildSQLLog(item.ActivityLog, sqlTransaction);
				item.ActivityLog.FormAction = "Update";
				item.ActivityLog.RefType = "User ID";
				item.ActivityLog.LogRef = Conversions.ToString(item.UserID);
				UtilityDAL.BuildActivityLog(item.ActivityLog, sqlTransaction);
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

	public DataTable GetUsers()
	{
		try
		{
			string selectCommandText = "SELECT TblSecurityUser.User_name, TblSecurityUser.User_id FROM   TblSecurityUser   Order By TblSecurityUser.User_name ";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable();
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
