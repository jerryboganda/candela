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
public class RegisterNewClientDAL
{
	[DebuggerNonUserCode]
	public RegisterNewClientDAL()
	{
	}

	public bool IsValidateForSave(RegisterNewClient objRegisterNewClient, string strValidateFor)
	{
		try
		{
			string commandText = "SELECT computer_name, POS_Code FROM tblComputerList  WHERE  computer_name = '" + objRegisterNewClient.ComputerName.Replace("'", "''") + "' AND computer_id <> " + Conversions.ToString(objRegisterNewClient.ComputerID);
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader.HasRows)
				{
					throw new Exception(global::Utility.Utility.gstrMsgDuplicateName);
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

	public bool IsValidateForSaveOffline(RegisterNewClient objRegisterNewClient, string strValidateFor)
	{
		try
		{
			string commandText = "SELECT computer_name, POS_Code FROM tblComputerList  WHERE  computer_name = '" + objRegisterNewClient.ComputerName.Replace("'", "''") + "' AND computer_id <> " + Conversions.ToString(objRegisterNewClient.ComputerID);
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (!sqlDataReader.HasRows)
				{
					commandText = "SELECT computer_name, POS_Code FROM tblComputerList  WHERE  POS_Code = '" + objRegisterNewClient.POSCode.Replace("'", "''") + "' AND computer_id <> " + Conversions.ToString(objRegisterNewClient.ComputerID);
					using SqlDataReader sqlDataReader2 = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
					if (sqlDataReader2.HasRows)
					{
						throw new Exception(global::Utility.Utility.gstrMsgDuplicateCode);
					}
				}
				else if (sqlDataReader.HasRows)
				{
					throw new Exception(global::Utility.Utility.gstrMsgDuplicateName);
				}
			}
			commandText = "select distinct shop_id from tblShopconfiguration where config_name='OfflinePOS' ";
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strValidateFor, "Save", TextCompare: true) != 0)
			{
				commandText = commandText + " and shop_id not in (" + Conversions.ToString(objRegisterNewClient.ShopID) + ")";
			}
			DataTable dataTable = new DataTable();
			dataTable = new DALReports().GetDataTable(commandText);
			foreach (DataRow row in dataTable.Rows)
			{
				DataTable dataTable2 = global::Utility.Utility.GetFilterDataFromDataTable(GetOfflineTills(Conversions.ToInteger(row[0].ToString())), "[Pos Code]='" + objRegisterNewClient.POSCode + "'").ToTable("Temp");
				if (dataTable2.Rows.Count > 0)
				{
					throw new Exception(global::Utility.Utility.gstrMsgDuplicateCode);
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

	public bool MoreLicensesAllowed(RegisterNewClient objRegisterNewClient)
	{
		try
		{
			string commandText = "SELECT COUNT(computer_Name) FROM tblComputerList where isnull(inactive,0) = 0 ";
			int num = Conversions.ToInteger(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null));
			int num2 = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("POS_License"), "", TextCompare: true) == 0) ? 1 : Conversions.ToInteger(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("POS_License"), "f")));
			if (checked(num + 1) > num2)
			{
				throw new Exception("License is required for definition of new POS");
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

	public bool IsValidForDelete(RegisterNewClient objRegisterNewClient)
	{
		try
		{
			string commandText = "SELECT COUNT(*) FROM tblSales WHERE POS_Code = '" + objRegisterNewClient.POSCode + "'";
			int num = Conversions.ToInteger(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null));
			if (num > 0)
			{
				throw new Exception(global::Utility.Utility.gstrMsgDependentRecordExist);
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

	public bool ValidateNoOfLicenses(int intNoOfPOSLicenses)
	{
		try
		{
			string commandText = "SELECT COUNT(*) FROM tblComputerList";
			int num = Conversions.ToInteger(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null));
			if (num > intNoOfPOSLicenses)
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

	public bool Add(RegisterNewClient objRegisterNewClient)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat("INSERT INTO tblComputerList(computer_name ,POS_code, ISHeadOfficeComputer, computer_Type, NP_Till,Shop_id,IsOfflineTill,MerchantId,IsTouchPOSEnabled,Passcode,POSID, InActive,FBRLineItemID,POS_IP_ESD,POS_Port_ESD,Port_ESD) VALUES( '" + objRegisterNewClient.ComputerName, "', "), "'"), objRegisterNewClient.POSCode), "', "), Interaction.IIf(objRegisterNewClient.IsHeadOfficeComputer, 1, 0)), ", "), "'"), Interaction.IIf(string.IsNullOrEmpty(objRegisterNewClient.ComputerType), DBNull.Value, objRegisterNewClient.ComputerType)), "', "), Interaction.IIf(objRegisterNewClient.IsNonPaymentTill, 1, 0)), ","), objRegisterNewClient.ShopID), ""), ","), Interaction.IIf(objRegisterNewClient.IsOfflineTill, 1, 0)), ""), ","), Interaction.IIf(string.IsNullOrEmpty(objRegisterNewClient.MerchantId), "NULL", objRegisterNewClient.MerchantId)), ""), ","), Interaction.IIf(objRegisterNewClient.IsTouchPOS, 1, 0)), ""), ","), Interaction.IIf(string.IsNullOrEmpty(objRegisterNewClient.Passcode), "NULL", "N'" + global::Utility.Utility.SymmetricEncryption.Encrypt(objRegisterNewClient.Passcode.Trim(), "f") + "'")), ",'"), objRegisterNewClient.POSID), "', "), Interaction.IIf(objRegisterNewClient.InActive, 1, 0)), ", "), objRegisterNewClient.LineItemID), ",'"), Interaction.IIf(string.IsNullOrEmpty(objRegisterNewClient.POSIP), "NULL", objRegisterNewClient.POSIP)), "',"), objRegisterNewClient.POSPort), " "), ",'"), Interaction.IIf(string.IsNullOrEmpty(objRegisterNewClient.Port), DBNull.Value, objRegisterNewClient.Port.Replace("'", "''"))), "'"), ") SELECT IDENT_CURRENT('tblComputerList')"));
			objRegisterNewClient.ComputerID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null)));
			commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("INSERT INTO tblComputerList(computer_id,computer_name ,POS_code, ISHeadOfficeComputer, computer_Type, NP_Till,Shop_id,IsOfflineTill,MerchantId,IsTouchPOSEnabled,Passcode,POSID, InActive,FBRLineItemID,POS_IP_ESD,POS_Port_ESD,Port_ESD) VALUES( " + Conversions.ToString(objRegisterNewClient.ComputerID), " , "), "'"), objRegisterNewClient.ComputerName), "', "), "'"), objRegisterNewClient.POSCode), "', "), Interaction.IIf(objRegisterNewClient.IsHeadOfficeComputer, 1, 0)), ", "), "'"), Interaction.IIf(string.IsNullOrEmpty(objRegisterNewClient.ComputerType), DBNull.Value, objRegisterNewClient.ComputerType)), "', "), Interaction.IIf(objRegisterNewClient.IsNonPaymentTill, 1, 0)), ","), objRegisterNewClient.ShopID), ""), ","), Interaction.IIf(objRegisterNewClient.IsOfflineTill, 1, 0)), ""), ","), Interaction.IIf(string.IsNullOrEmpty(objRegisterNewClient.MerchantId), "NULL", objRegisterNewClient.MerchantId)), ""), ","), Interaction.IIf(objRegisterNewClient.IsTouchPOS, 1, 0)), ""), ","), Interaction.IIf(string.IsNullOrEmpty(objRegisterNewClient.Passcode), "NULL", "N'" + global::Utility.Utility.SymmetricEncryption.Encrypt(objRegisterNewClient.Passcode.Trim(), "f") + "'")), ",'"), objRegisterNewClient.POSID), "', "), Interaction.IIf(objRegisterNewClient.InActive, 1, 0)), ", "), objRegisterNewClient.LineItemID), ",'"), Interaction.IIf(string.IsNullOrEmpty(objRegisterNewClient.POSIP), "NULL", objRegisterNewClient.POSIP)), "',"), objRegisterNewClient.POSPort), " "), ",'"), Interaction.IIf(string.IsNullOrEmpty(objRegisterNewClient.Port), DBNull.Value, objRegisterNewClient.Port.Replace("'", "''"))), "'"), ") "));
			objRegisterNewClient.ActivityLog.SQLType = "INSERT";
			objRegisterNewClient.ActivityLog.TableName = "tblComputerList";
			objRegisterNewClient.ActivityLog.SQL = commandText;
			UtilityDAL.BuildSQLLog(objRegisterNewClient.ActivityLog, sqlTransaction);
			objRegisterNewClient.ActivityLog.FormAction = "Save";
			objRegisterNewClient.ActivityLog.LogRef = Conversions.ToString(objRegisterNewClient.ComputerID);
			objRegisterNewClient.ActivityLog.RefType = "Computer ID";
			UtilityDAL.BuildActivityLog(objRegisterNewClient.ActivityLog, sqlTransaction);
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

	public bool AddOfflineTill(RegisterNewClient objRegisterNewClient, string Condition = "")
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		bool result = default(bool);
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "Connection", TextCompare: true) == 0)
			{
				string commandText = "delete from tblofflineposinfo where posCode='" + objRegisterNewClient.POSCode + "'";
				SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null);
				commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat("INSERT INTO tblOfflinePosInfo (PosCode, ConnectionInfo,defaultconnectionMode) VALUES ('" + objRegisterNewClient.POSCode, "','"), objRegisterNewClient.SyncOfflinePosData), "','"), objRegisterNewClient.IsOnlineTill), "')"));
				SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null);
				sqlTransaction.Commit();
				result = true;
				return result;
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
		}
		return result;
	}

	public bool Update(RegisterNewClient objRegisterNewClient)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat("UPDATE tblComputerList SET  computer_name = '" + objRegisterNewClient.ComputerName, "', "), " ISHeadOfficeComputer = "), Interaction.IIf(objRegisterNewClient.IsHeadOfficeComputer, 1, 0)), ", "), " NP_Till = "), Interaction.IIf(objRegisterNewClient.IsNonPaymentTill, 1, 0)), ",Shop_id= "), objRegisterNewClient.ShopID), " , "), " IsOfflineTill = "), Interaction.IIf(objRegisterNewClient.IsOfflineTill, 1, 0)), ""), ", MerchantId = "), Interaction.IIf(string.IsNullOrEmpty(objRegisterNewClient.MerchantId), "Null", objRegisterNewClient.MerchantId)), ""), ", computer_Type = '"), Interaction.IIf(string.IsNullOrEmpty(objRegisterNewClient.ComputerType), DBNull.Value, objRegisterNewClient.ComputerType)), "'"), ", IsTouchPOSEnabled = "), Interaction.IIf(objRegisterNewClient.IsTouchPOS, 1, 0)), ""), ", PassCode= "), Interaction.IIf(string.IsNullOrEmpty(objRegisterNewClient.Passcode), "NULL", "N'" + global::Utility.Utility.SymmetricEncryption.Encrypt(objRegisterNewClient.Passcode.Trim(), "f") + "'")), ", POSID = '"), objRegisterNewClient.POSID), "'"), " , InActive = "), Interaction.IIf(objRegisterNewClient.InActive, 1, 0)), ", FBRLineItemID = "), objRegisterNewClient.LineItemID), " "), ", POS_IP_ESD = '"), Interaction.IIf(string.IsNullOrEmpty(objRegisterNewClient.POSIP), DBNull.Value, objRegisterNewClient.POSIP)), "'"), ", POS_Port_ESD = "), objRegisterNewClient.POSPort), " "), ",Port_ESD = '"), Interaction.IIf(string.IsNullOrEmpty(objRegisterNewClient.Port), DBNull.Value, objRegisterNewClient.Port.Replace("'", "''"))), "'"), ",POS_code = '"), objRegisterNewClient.POSCode), "'"), " WHERE computer_id = "), objRegisterNewClient.ComputerID));
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected));
			objRegisterNewClient.ActivityLog.SQLType = "UPDATE";
			objRegisterNewClient.ActivityLog.TableName = "tblComputerList";
			objRegisterNewClient.ActivityLog.SQL = text;
			UtilityDAL.BuildSQLLog(objRegisterNewClient.ActivityLog, sqlTransaction);
			objRegisterNewClient.ActivityLog.FormAction = "Update";
			objRegisterNewClient.ActivityLog.LogRef = Conversions.ToString(objRegisterNewClient.ComputerID);
			objRegisterNewClient.ActivityLog.RefType = "Computer ID";
			UtilityDAL.BuildActivityLog(objRegisterNewClient.ActivityLog, sqlTransaction);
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

	public bool Deleted(RegisterNewClient objRegisterNewClient)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "DELETE FROM tblComputerList  WHERE Computer_Id = " + Conversions.ToString(objRegisterNewClient.ComputerID);
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected));
			objRegisterNewClient.ActivityLog.SQLType = "DELETE";
			objRegisterNewClient.ActivityLog.TableName = "tblComputerList";
			objRegisterNewClient.ActivityLog.SQL = text;
			UtilityDAL.BuildSQLLog(objRegisterNewClient.ActivityLog, sqlTransaction);
			objRegisterNewClient.ActivityLog.FormAction = "Delete";
			objRegisterNewClient.ActivityLog.LogRef = Conversions.ToString(objRegisterNewClient.ComputerID);
			objRegisterNewClient.ActivityLog.RefType = "Computer ID";
			UtilityDAL.BuildActivityLog(objRegisterNewClient.ActivityLog, sqlTransaction);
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
			string selectCommandText = "SELECT computer_id AS [Computer ID], computer_name AS [Computer Name], POS_code AS [POS Code],  CASE ISHeadOfficeComputer WHEN 1 THEN 'Yes' ELSE 'No' END AS [HO System], computer_Type AS [Computer Type],  CASE NP_Till WHEN 1 THEN 'Yes' ELSE 'No' END AS [Non-Payment Till] , tblComputerList.Shop_ID, tblDefShops.shop_name AS [Shop Name],  CASE ISNULL(IsOfflineTill,0) WHEN 1 THEN 'Yes' ELSE 'No' END AS [Offline Till], MerchantId as [Merchant Id],CASE ISNULL(IsTouchPOSEnabled,0) WHEN 1 THEN 'Yes'  ELSE 'No' END AS [Touch POS], PassCode as [Passcode],POSID as [POS ID]  , CASE ISNULL(InActive,0) WHEN 1 THEN 'Yes' ELSE 'No' END AS [InActive], FBRLineItemID,POS_IP_ESD,POS_Port_ESD,CASE ISNULL(InActive,0) WHEN 1 THEN 'No' ELSE 'Yes' END AS [Active],Port_ESD  FROM tblComputerList  LEFT OUTER JOIN tblDefShops ON tblComputerList.Shop_ID = tblDefShops.shop_id ";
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

	public DataTable GetOfflineTills(int shopId, string strCondition = "")
	{
		string empty = string.Empty;
		try
		{
			empty = " SELECT POS_Code AS [POS Code],IsOfflineTill AS [Offline Enabled] FROM tblComputerList WHERE IsOfflineTill = 1 AND Shop_ID = " + Conversions.ToString(shopId) + " ";
			return new DALReports().GetDataTable(empty);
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

	public bool IsOfflineTill()
	{
		try
		{
			string text = "";
			text = "SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[tblConfigurationTransferHistory]') AND type in (N'U')";
			DataRow dataRow = new DALReports().ReturnDataRow(text);
			if (dataRow == null)
			{
				return false;
			}
			text = string.Empty;
			text = "SELECT * FROM tblConfigurationTransferHistory";
			SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, text, null);
			if (sqlDataReader.HasRows)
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
		finally
		{
		}
	}

	/// <summary>
	///  Method will return whether databse is configured as Offlin Pos database
	///  </summary>
	/// <param name="ServerName">Shop id for which Offline Pos require</param>
	/// <param name="DbName">Pos Code that is require to confirm as offline Pos</param>
	/// <returns>Method will return True/False for Offline POS</returns>
	/// <remarks></remarks>
	public bool IsOfflinePosDB(string ServerName, string DbName)
	{
		try
		{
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
		}
	}

	public bool IsShopServerForOfflinePos(string ServerName, string DbName)
	{
		try
		{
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
		}
	}

	public bool IsValidPOSID(RegisterNewClient objRegisterNewClient)
	{
		try
		{
			string commandText = "SELECT      *  FROM         tblcomputerlist  WHERE POSID = N'" + Conversions.ToString(objRegisterNewClient.POSID) + "' AND computer_id <> '" + Conversions.ToString(objRegisterNewClient.ComputerID) + "'";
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
			throw ex2;
		}
	}
}
