using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Windows.Forms;
using Candela.My;
using DAL;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Microsoft.Win32;
using Utility;

namespace Candela;

[StandardModule]
internal sealed class ModVersionScripts
{
	public static bool ChangeEncryption(ref string strMessageLog)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		checked
		{
			try
			{
				string commandText = "SELECT config_value FROM tblRCMSConfiguration WHERE config_name = 'IsEncryptionUpdated'";
				string left = Conversions.ToString(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null));
				if (Operators.CompareString(left, "True", TextCompare: false) == 0)
				{
					strMessageLog = "";
				}
				else
				{
					strMessageLog = "Updating encrypted flags...\r\n";
					strMessageLog += "Changing encryption for version ...\r\n";
					commandText = "SELECT config_value FROM tblRCMSConfiguration  WHERE config_name = 'Version'";
					string strData = Conversions.ToString(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null));
					strData = global::Utility.Utility.DecryptWithALP(strData);
					if (strData == null)
					{
						strData = "";
					}
					commandText = "UPDATE tblRCMSConfiguration SET config_value = '" + global::Utility.Utility.SymmetricEncryption.Encrypt(strData, "f") + "' WHERE config_name = 'Version'";
					string commandText2 = commandText;
					int num = default(int);
					long RecrodAffected = num;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected);
					num = (int)RecrodAffected;
					if (num > 0)
					{
						strMessageLog += "Version updated successfully\r\n";
					}
					else
					{
						strMessageLog += "Configuration value not found\r\n";
					}
					strMessageLog += "Changing encryption for Shop License ...\r\n";
					commandText = "SELECT config_value FROM tblRCMSConfiguration  WHERE config_name = 'Shop_License'";
					strData = Conversions.ToString(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null));
					strData = global::Utility.Utility.DecryptWithALP(strData);
					if (strData == null)
					{
						strData = "";
					}
					commandText = "UPDATE tblRCMSConfiguration SET config_value = '" + global::Utility.Utility.SymmetricEncryption.Encrypt(strData, "f") + "' WHERE config_name = 'Shop_License'";
					string commandText3 = commandText;
					RecrodAffected = num;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText3, null, ref RecrodAffected);
					num = (int)RecrodAffected;
					if (num > 0)
					{
						strMessageLog += "Shop License updated successfully\r\n";
					}
					else
					{
						strMessageLog += "Configuration value not found\r\n";
					}
					strMessageLog += "Changing encryption for POS License ...\r\n";
					commandText = "SELECT config_value FROM tblRCMSConfiguration  WHERE config_name = 'POS_License'";
					strData = Conversions.ToString(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null));
					strData = global::Utility.Utility.DecryptWithALP(strData);
					if (strData == null)
					{
						strData = "";
					}
					commandText = "UPDATE tblRCMSConfiguration SET config_value = '" + global::Utility.Utility.SymmetricEncryption.Encrypt(strData, "f") + "' WHERE config_name = 'POS_License'";
					string commandText4 = commandText;
					RecrodAffected = num;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText4, null, ref RecrodAffected);
					num = (int)RecrodAffected;
					if (num > 0)
					{
						strMessageLog += "POS License updated successfully\r\n";
					}
					else
					{
						strMessageLog += "Configuration value not found\r\n";
					}
					strMessageLog += "Changing encryption for Terminal License ...\r\n";
					commandText = "SELECT config_value FROM tblRCMSConfiguration  WHERE config_name = 'Terminal_License'";
					strData = Conversions.ToString(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null));
					strData = global::Utility.Utility.DecryptWithALP(strData);
					if (strData == null)
					{
						strData = "";
					}
					commandText = "UPDATE tblRCMSConfiguration SET config_value = '" + global::Utility.Utility.SymmetricEncryption.Encrypt(strData, "f") + "' WHERE config_name = 'Terminal_License'";
					string commandText5 = commandText;
					RecrodAffected = num;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText5, null, ref RecrodAffected);
					num = (int)RecrodAffected;
					if (num > 0)
					{
						strMessageLog += "Terminal License updated successfully\r\n";
					}
					else
					{
						strMessageLog += "Configuration value not found\r\n";
					}
					strMessageLog += "Changing encryption for Replicated Shop License ...\r\n";
					commandText = "SELECT config_value FROM tblRCMSConfiguration  WHERE config_name = 'replicated_shop_license'";
					strData = Conversions.ToString(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null));
					strData = global::Utility.Utility.DecryptWithALP(strData);
					if (strData == null)
					{
						strData = "";
					}
					commandText = "UPDATE tblRCMSConfiguration SET config_value = '" + global::Utility.Utility.SymmetricEncryption.Encrypt(strData, "f") + "' WHERE config_name = 'replicated_shop_license'";
					string commandText6 = commandText;
					RecrodAffected = num;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText6, null, ref RecrodAffected);
					num = (int)RecrodAffected;
					if (num > 0)
					{
						strMessageLog += "Replicated Shop License updated successfully\r\n";
					}
					else
					{
						strMessageLog += "Configuration value not found\r\n";
					}
					strMessageLog += "Changing encryption for Candela IDs ...\r\n";
					commandText = "SELECT config_name, config_value From tblRCMSConfiguration  WHERE (config_name IN ('CANDELA_ID', 'CANDELA_ID1', 'CANDELA_ID2'))";
					DataTable dataTable = new DataTable();
					dataTable = new DAL.DALReports().GetDataTable(commandText, sqlTransaction);
					string text = global::Utility.Utility.DecryptWithALP(dataTable.Rows[0]["config_value"].ToString());
					string text2 = global::Utility.Utility.DecryptWithALP(dataTable.Rows[1]["config_value"].ToString());
					string text3 = global::Utility.Utility.DecryptWithALP(dataTable.Rows[2]["config_value"].ToString());
					if (Operators.CompareString(text, "", TextCompare: false) != 0)
					{
						text = global::Utility.Utility.SymmetricEncryption.Encrypt(text, "f");
						commandText = "UPDATE tblRCMSConfiguration SET  config_value = '" + text + "' WHERE config_name = 'CANDELA_ID'";
						string commandText7 = commandText;
						RecrodAffected = num;
						SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText7, null, ref RecrodAffected);
						num = (int)RecrodAffected;
						if (num > 0)
						{
							strMessageLog += "CANDELA_ID updated successfully\r\n";
						}
						else
						{
							strMessageLog += "Configuration value not found\r\n";
						}
					}
					if (Operators.CompareString(text2, "", TextCompare: false) != 0)
					{
						text2 = global::Utility.Utility.SymmetricEncryption.Encrypt(text2, "f");
						commandText = "UPDATE tblRCMSConfiguration SET  config_value = '" + text2 + "' WHERE config_name = 'CANDELA_ID1'";
						string commandText8 = commandText;
						RecrodAffected = num;
						SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText8, null, ref RecrodAffected);
						num = (int)RecrodAffected;
						if (num > 0)
						{
							strMessageLog += "CANDELA_ID1 updated successfully\r\n";
						}
						else
						{
							strMessageLog += "Configuration value not found\r\n";
						}
					}
					if (Operators.CompareString(text3, "", TextCompare: false) != 0)
					{
						text3 = global::Utility.Utility.SymmetricEncryption.Encrypt(text3, "f");
						commandText = "UPDATE tblRCMSConfiguration SET  config_value = '" + text3 + "' WHERE config_name = 'CANDELA_ID2'";
						string commandText9 = commandText;
						RecrodAffected = num;
						SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText9, null, ref RecrodAffected);
						num = (int)RecrodAffected;
						if (num > 0)
						{
							strMessageLog += "CANDELA_ID2 updated successfully\r\n";
						}
						else
						{
							strMessageLog += "Configuration value not found\r\n";
						}
					}
					strMessageLog += "Changing encryption for User Passwords ...\r\n";
					commandText = "SELECT user_id, user_log_password FROM tblSecurityUser ";
					DataTable dataTable2 = new DataTable();
					dataTable2 = new DAL.DALReports().GetDataTable(commandText, sqlTransaction);
					foreach (DataRow row in dataTable2.Rows)
					{
						strData = row[1].ToString();
						strData = global::Utility.Utility.DecryptWithALP(strData);
						if (strData == null)
						{
							strData = "";
						}
						commandText = "UPDATE tblSecurityUser SET user_log_password = '" + global::Utility.Utility.SymmetricEncryption.Encrypt(strData, "f") + "' WHERE user_id = " + Conversions.ToString(Conversions.ToInteger(row[0]));
						string commandText10 = commandText;
						RecrodAffected = num;
						SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText10, null, ref RecrodAffected);
						num = (int)RecrodAffected;
					}
					strMessageLog += "Password encrytpion changed successfully\r\n";
					commandText = "INSERT INTO tblRCMSConfiguration (config_no, config_name, config_value)  VALUES (153,'IsEncryptionUpdated','True') ";
					string commandText11 = commandText;
					RecrodAffected = num;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText11, null, ref RecrodAffected);
					num = (int)RecrodAffected;
					sqlTransaction.Commit();
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				sqlTransaction.Rollback();
				strMessageLog += "Conversion aborted.";
				throw ex2;
			}
			bool result = default(bool);
			return result;
		}
	}

	public static bool funVersionUpdate(double dblSchemaVer)
	{
		bool result = true;
		try
		{
			WritePathInRegistry();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
		if (dblSchemaVer == 6011.0)
		{
			if (!funUpdateVersion6011())
			{
				result = false;
			}
		}
		else if (dblSchemaVer == 6012.0)
		{
			if (!funUpdateVersion6012())
			{
				result = false;
			}
		}
		else if (dblSchemaVer == 6013.0)
		{
			if (!funUpdateVersion6013())
			{
				result = false;
			}
		}
		else if (dblSchemaVer == 6014.0)
		{
			if (!funUpdateVersion6014())
			{
				result = false;
			}
		}
		else if (dblSchemaVer == 6015.0)
		{
			if (!funUpdateVersion6015())
			{
				result = false;
			}
		}
		else if (dblSchemaVer == 6016.0)
		{
			if (!funUpdateVersion6016())
			{
				result = false;
			}
		}
		else if (dblSchemaVer == 6017.0)
		{
			if (!funUpdateVersion6017())
			{
				result = false;
			}
		}
		else if (dblSchemaVer == 6018.0)
		{
			if (!funUpdateVersion6018())
			{
				result = false;
			}
		}
		else if (dblSchemaVer == 6019.0)
		{
			if (!funUpdateVersion6019())
			{
				result = false;
			}
		}
		else if (dblSchemaVer == 6020.0)
		{
			if (!funUpdateVersion6020())
			{
				result = false;
			}
		}
		else if (dblSchemaVer == 6021.0)
		{
			if (!funUpdateVersion6021())
			{
				result = false;
			}
		}
		else if (dblSchemaVer == 6022.0)
		{
			if (!funUpdateVersion6022())
			{
				result = false;
			}
		}
		else if (dblSchemaVer == 6023.0)
		{
			if (!funUpdateVersion6023())
			{
				result = false;
			}
		}
		else if (dblSchemaVer == 6024.0)
		{
			if (!funUpdateVersion6024())
			{
				result = false;
			}
		}
		else if (dblSchemaVer == 6025.0)
		{
			if (!funUpdateVersion6025())
			{
				result = false;
			}
		}
		else if (dblSchemaVer == 6026.0)
		{
			if (!funUpdateVersion6026())
			{
				result = false;
			}
		}
		else if (dblSchemaVer == 6027.0)
		{
			if (!funUpdateVersion6027())
			{
				result = false;
			}
		}
		else if (dblSchemaVer == 6028.0)
		{
			if (!funUpdateVersion6028())
			{
				result = false;
			}
		}
		else if (dblSchemaVer == 6029.0)
		{
			if (!funUpdateVersion6029())
			{
				result = false;
			}
		}
		else if (dblSchemaVer == 6030.0)
		{
			if (!funUpdateVersion6030())
			{
				result = false;
			}
		}
		else if (dblSchemaVer == 6031.0)
		{
			if (!funUpdateVersion6031())
			{
				result = false;
			}
		}
		else if (dblSchemaVer == 6032.0)
		{
			if (!funUpdateVersion6032())
			{
				result = false;
			}
		}
		else if (dblSchemaVer == 6033.0)
		{
			if (!funUpdateVersion6033())
			{
				result = false;
			}
		}
		else if (dblSchemaVer == 6034.0)
		{
			if (!funUpdateVersion6034())
			{
				result = false;
			}
		}
		else if (dblSchemaVer == 6035.0)
		{
			if (!funUpdateVersion6035())
			{
				result = false;
			}
		}
		else if (dblSchemaVer == 6036.0)
		{
			if (!funUpdateVersion6036())
			{
				result = false;
			}
		}
		else if (dblSchemaVer == 6037.0)
		{
			if (!funUpdateVersion6037())
			{
				result = false;
			}
		}
		else if (dblSchemaVer == 6038.0)
		{
			if (!funUpdateVersion6038())
			{
				result = false;
			}
		}
		else if (dblSchemaVer == 6039.0)
		{
			if (!funUpdateVersion6039())
			{
				result = false;
			}
		}
		else if (dblSchemaVer == 6040.0)
		{
			if (!funUpdateVersion6040())
			{
				result = false;
			}
		}
		else if (dblSchemaVer == 6041.0)
		{
			if (!funUpdateVersion6041())
			{
				result = false;
			}
		}
		else if (dblSchemaVer == 6042.0)
		{
			if (!funUpdateVersion6042())
			{
				result = false;
			}
		}
		else if (dblSchemaVer == 6043.0)
		{
			if (!funUpdateVersion6043())
			{
				result = false;
			}
		}
		else if (dblSchemaVer == 6044.0)
		{
			if (!funUpdateVersion6044())
			{
				result = false;
			}
		}
		else if (dblSchemaVer == 6045.0)
		{
			if (!funUpdateVersion6045())
			{
				result = false;
			}
		}
		else if (dblSchemaVer == 6046.0)
		{
			if (!funUpdateVersion6046())
			{
				result = false;
			}
		}
		else if (dblSchemaVer == 6050.0)
		{
			if (!funUpdateVersion6050())
			{
				result = false;
			}
		}
		else if (dblSchemaVer == 6051.0)
		{
			if (!funUpdateVersion6051())
			{
				result = false;
			}
		}
		else if (dblSchemaVer == 6052.0)
		{
			if (!funUpdateVersion6052())
			{
				result = false;
			}
		}
		else if (dblSchemaVer == 6060.0)
		{
			if (!funUpdateVersion6060())
			{
				result = false;
			}
		}
		else if (dblSchemaVer == 6061.0)
		{
			if (!funUpdateVersion6061())
			{
				result = false;
			}
		}
		else if (dblSchemaVer == 6062.0)
		{
			if (!funUpdateVersion6062())
			{
				result = false;
			}
		}
		else if (dblSchemaVer == 6063.0)
		{
			if (!funUpdateVersion6063())
			{
				result = false;
			}
		}
		else if (dblSchemaVer == 6070.0)
		{
			if (!funUpdateVersion6070())
			{
				result = false;
			}
		}
		else if (dblSchemaVer == 6071.0)
		{
			if (!funUpdateVersion6071())
			{
				result = false;
			}
		}
		else if (dblSchemaVer == 6072.0)
		{
			if (!funUpdateVersion6072())
			{
				result = false;
			}
		}
		else if (dblSchemaVer == 6073.0)
		{
			if (!funUpdateVersion6073())
			{
				result = false;
			}
		}
		else if (dblSchemaVer == 6074.0)
		{
			if (!funUpdateVersion6074())
			{
				result = false;
			}
		}
		else if (dblSchemaVer == 6075.0)
		{
			if (!funUpdateVersion6075())
			{
				result = false;
			}
		}
		else if (dblSchemaVer == 6076.0)
		{
			if (!funUpdateVersion6076())
			{
				result = false;
			}
		}
		else if (dblSchemaVer == 6080.0)
		{
			if (!funUpdateVersion6080())
			{
				result = false;
			}
		}
		else if (dblSchemaVer == 6081.0)
		{
			if (!funUpdateVersion6081())
			{
				result = false;
			}
		}
		else if (dblSchemaVer == 6082.0)
		{
			if (!funUpdateVersion6082())
			{
				result = false;
			}
		}
		else if (dblSchemaVer == 6083.0)
		{
			if (!funUpdateVersion6083())
			{
				result = false;
			}
		}
		else if (dblSchemaVer == 6090.0)
		{
			if (!funUpdateVersion6090())
			{
				result = false;
			}
		}
		else if (dblSchemaVer == 6091.0)
		{
			if (!funUpdateVersion6091())
			{
				result = false;
			}
		}
		else if (dblSchemaVer == 6092.0)
		{
			if (!funUpdateVersion6092())
			{
				result = false;
			}
		}
		else if (dblSchemaVer == 6093.0)
		{
			if (!funUpdateVersion6093())
			{
				result = false;
			}
		}
		else if (dblSchemaVer == 6094.0)
		{
			if (!funUpdateVersion6094())
			{
				result = false;
			}
		}
		else if (dblSchemaVer == 6095.0)
		{
			if (!funUpdateVersion6095())
			{
				result = false;
			}
		}
		else if (dblSchemaVer == 6096.0)
		{
			if (!funUpdateVersion6096())
			{
				result = false;
			}
		}
		else if (dblSchemaVer == 6097.0)
		{
			if (!funUpdateVersion6097())
			{
				result = false;
			}
		}
		else if (dblSchemaVer == 6098.0)
		{
			if (!funUpdateVersion6098())
			{
				result = false;
			}
		}
		else if (dblSchemaVer == 6099.0)
		{
			if (!funUpdateVersion6099())
			{
				result = false;
			}
		}
		else if (dblSchemaVer == 6100.0)
		{
			if (!funUpdateVersion6100())
			{
				result = false;
			}
		}
		else if (dblSchemaVer == 6101.0)
		{
			if (!funUpdateVersion6101())
			{
				result = false;
			}
		}
		else if (dblSchemaVer == 6102.0)
		{
			if (!funUpdateVersion6102())
			{
				result = false;
			}
		}
		else if (dblSchemaVer == 6103.0)
		{
			if (!funUpdateVersion6103())
			{
				result = false;
			}
		}
		else if (dblSchemaVer == 6104.0)
		{
			if (!funUpdateVersion6104())
			{
				result = false;
			}
		}
		else if (dblSchemaVer == 6105.0)
		{
			if (!funUpdateVersion6105())
			{
				result = false;
			}
		}
		else if (dblSchemaVer == 6106.0)
		{
			if (!funUpdateVersion6106())
			{
				result = false;
			}
		}
		else if (dblSchemaVer == 6107.0)
		{
			if (!funUpdateVersion6107())
			{
				result = false;
			}
		}
		else if (dblSchemaVer == 6108.0)
		{
			if (!funUpdateVersion6108())
			{
				result = false;
			}
		}
		else if (dblSchemaVer == 6109.0)
		{
			if (!funUpdateVersion6109())
			{
				result = false;
			}
		}
		else if (dblSchemaVer == 6110.0)
		{
			if (!funUpdateVersion6110())
			{
				result = false;
			}
		}
		else if (dblSchemaVer == 6111.0)
		{
			if (!funUpdateVersion6111())
			{
				result = false;
			}
		}
		else if (dblSchemaVer == 6112.0)
		{
			if (!funUpdateVersion6112())
			{
				result = false;
			}
		}
		else if (dblSchemaVer == 6113.0)
		{
			if (!funUpdateVersion6113())
			{
				result = false;
			}
		}
		else if (dblSchemaVer == 6114.0)
		{
			if (!funUpdateVersion6114())
			{
				result = false;
			}
		}
		else if (dblSchemaVer == 6115.0)
		{
			if (!funUpdateVersion6115())
			{
				result = false;
			}
		}
		else if (dblSchemaVer == 6116.0)
		{
			if (!funUpdateVersion6116())
			{
				result = false;
			}
		}
		else if (dblSchemaVer == 6117.0)
		{
			if (!funUpdateVersion6117())
			{
				result = false;
			}
		}
		else if (dblSchemaVer == 6118.0)
		{
			if (!funUpdateVersion6118())
			{
				result = false;
			}
		}
		else if (dblSchemaVer == 6119.0)
		{
			if (!funUpdateVersion6119())
			{
				result = false;
			}
		}
		else if (dblSchemaVer == 6120.0)
		{
			if (!funUpdateVersion6120())
			{
				result = false;
			}
		}
		else if (dblSchemaVer == 6121.0)
		{
			if (!funUpdateVersion6121())
			{
				result = false;
			}
		}
		else if (dblSchemaVer == 6122.0)
		{
			if (!funUpdateVersion6122())
			{
				result = false;
			}
		}
		else if (dblSchemaVer == 6123.0 && !funUpdateVersion6123())
		{
			result = false;
		}
		return result;
	}

	private static bool funCopyReport(string strFolderName, string strFileName, bool blnisNew = false)
	{
		bool result = default(bool);
		try
		{
			string text = ((Operators.CompareString(Strings.Right(Application.StartupPath, 1), "\\", TextCompare: false) != 0) ? (Application.StartupPath + "\\") : Application.StartupPath);
			if (!Directory.Exists(text + "Reports\\" + strFolderName))
			{
				Directory.CreateDirectory(text + "Reports\\" + strFolderName);
			}
			string text2 = text + "Release\\" + strFolderName + strFileName;
			string text3 = text + "Reports\\" + strFolderName + strFileName;
			string text4 = text + "OldReports\\" + strFolderName + strFileName;
			if (File.Exists(text2))
			{
				if (File.Exists(text3))
				{
					FileInfo fileInfo = MyProject.Computer.FileSystem.GetFileInfo(text3);
					fileInfo.IsReadOnly = false;
					if (!Directory.Exists(text + "OldReports\\" + strFolderName))
					{
						Directory.CreateDirectory(text + "OldReports\\" + strFolderName);
					}
					try
					{
						FileInfo fileInfo2 = MyProject.Computer.FileSystem.GetFileInfo(text4);
						fileInfo2.IsReadOnly = false;
					}
					catch (Exception ex)
					{
						ProjectData.SetProjectError(ex);
						Exception ex2 = ex;
						ProjectData.ClearProjectError();
					}
					File.Copy(text3, text4, overwrite: true);
					File.Delete(text3);
				}
				File.Copy(text2, text3, overwrite: true);
				result = true;
			}
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			result = false;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public static double[] GetVersionsDelta(double dblSchemaVersion, double dblApplicaitonVersion)
	{
		checked
		{
			try
			{
				if (dblSchemaVersion < 6010.0)
				{
					throw new Exception(ModUtlGlobalFunctions.GetMessageString("gMsgSchemaVerMsg"), new Exception(ModUtlGlobalFunctions.GetMessageString("gMsgSchemaVerTitle")));
				}
				if (dblSchemaVersion < dblApplicaitonVersion)
				{
					double num = dblApplicaitonVersion - dblSchemaVersion;
					double[] array = new double[(int)Math.Round(num) + 1];
					int num2 = (int)Math.Round(num - 1.0);
					int num3 = 0;
					while (true)
					{
						int num4 = num3;
						int num5 = num2;
						if (num4 > num5)
						{
							break;
						}
						if (dblSchemaVersion + (double)num3 + 1.0 > 6010.0)
						{
							array[num3] = dblSchemaVersion + (double)num3 + 1.0;
						}
						num3++;
					}
					return array;
				}
				return new double[1];
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
		}
	}

	private static DateTime ExpiryDate()
	{
		try
		{
			string commandText = "SELECT isnull(config_value,'2000-01-01') FROM tblRCMSConfiguration WHERE config_name='CandelaLED'";
			DateTime result = default(DateTime);
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (!sqlDataReader.HasRows)
				{
					throw new Exception("Key doesn't Exists");
				}
				while (sqlDataReader.Read())
				{
					result = Convert.ToDateTime(sqlDataReader[0].ToString());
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

	private static bool funUpdateVersion6123()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog";
			Collection collection = new Collection();
			double num = 6123.0;
			bool flag = !(!frmLogin.IsPublisher() & frmLogin.IsReplicationDone());
			collection.Add("Release\\6123_1_Ali_3005_WebstoreIntegrationr_Security_Script.sql");
			collection.Add("Release\\6123_2-Ali_3005_WebstoreIntegrationr_Language_Script.sql");
			collection.Add("Release\\6123_3_Ali_2987_DefaultValueSCript.sql");
			collection.Add("Release\\6123_4-Ali_2956_Drop_SPClosingBlance.sql");
			collection.Add("Release\\6123_5_Ali_2956_Create_SPClosingBlance.sql");
			collection.Add("Release\\6123_6_Arsl_2878_MessageScript.sql");
			collection.Add("Release\\6123_7_frq_Drop_spPackingSalesShop.sql");
			collection.Add("Release\\6123_8_frq_spPackingSalesShop.sql");
			collection.Add("Release\\6123_9_Ndm_2603_Change_Label_J02Report.sql");
			collection.Add("Release\\6123_10_Ndm_2771_ChangeCaption_CCF#.sql");
			collection.Add("Release\\6123_11_Ndm_2670_Change_DropdownMenu_ProductDefinition.sql");
			collection.Add("Release\\6123_12_Ndm_2951_STR_msg.sql");
			collection.Add("Release\\6123_13_RSd_2994_Shop Status_Language Script.sql");
			collection.Add("Release\\6123_14-Ali_2977_Drop_SPPurchaseOrder.sql");
			collection.Add("Release\\6123_15-Ali_2977_Create_SPPurchaseOrder.sql");
			collection.Add("Release\\6123_16_AK_CreateTable_3029_tblPOTransferHistory.sql");
			collection.Add("Release\\6123_17_Ftma_Drop_vwCustomerOredrAndAlterationPrintInfo.sql");
			collection.Add("Release\\6123_18_Ftma_CreateView_customerOrderandAlteration.sql");
			if (flag)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
				funCopyReport("Purchase\\", "crptNewPurchaseOrder.rpt", blnisNew: true);
				funCopyReport("Purchase\\", "crptPurchaseWithPreviousCost.rpt", blnisNew: true);
				funCopyReport("Purchase\\", "rptGRNDateWiseReport.rpt", blnisNew: true);
				funCopyReport("Purchase\\", "rptPurchaseInvoice.rpt", blnisNew: true);
				funCopyReport("Purchase\\", "crptPurchaseOrder.rpt", blnisNew: true);
				funCopyReport("Purchase\\", "rptPurchaseInvoiceLandscape.rpt", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices\\", "rptInvoice5Inch.rdlc", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices\\", "rptInvoice5InchWithDisc.rdlc", blnisNew: true);
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	/// <summary>
	///  Function to update version to 6122 on head office
	///  </summary>
	/// <returns></returns>
	/// <remarks>R@!:  15-DEC-2011 </remarks>
	private static bool funUpdateVersion6122()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog";
			Collection collection = new Collection();
			double num = 6122.0;
			bool flag = !(!frmLogin.IsPublisher() & frmLogin.IsReplicationDone());
			collection.Add("Release\\6122_1_frq_Language_script_for_Purchase_invoice.sql");
			collection.Add("Release\\6122_2_RSd_LanguageScript For GRN Criteria Loader.sql");
			collection.Add("Release\\6122_3_Khd_1_Drop_SP_StockForPhysicalAudit.sql");
			collection.Add("Release\\6122_4_Khd_2_Create_SP_Stock_For_PhysicalAudit.sql");
			collection.Add("Release\\6122_5_RSa_2934_btnPrevCostReport_Tooltip_Script.sql");
			collection.Add("Release\\6122_6_AA_2885_tblOfflinePosInfo.sql");
			collection.Add("Release\\6122_7_RSd_1_2934_Drop_[spPurchase_GRNWithPrevCost].sql");
			collection.Add("Release\\6122_8_RSd_2_2934_Create_[spPurchase_GRNWithPrevCost].sql");
			collection.Add("Release\\6122_9_AA_2879_tblSalesTransferHistory.sql");
			collection.Add("Release\\6122_10_AA_2875_tblConfigurationTransferHistory.sql");
			collection.Add("Release\\6122_11_RSh_2873_1_Security Script for Offline Pos Form.sql");
			collection.Add("Release\\6122_12_RSh_2873_2_Lag_frmOffilePosConfiguration.sql");
			collection.Add("Release\\6122_13_RSh_2702_1_Drop_Sp_Stock.sql");
			collection.Add("Release\\6122_14_RSh_2702_2_Create_Sp_Stock.sql");
			collection.Add("Release\\6122_15_RSh_2884_1_Drop_Sp_SalesInvoiceNew.sql");
			collection.Add("Release\\6122_16_RSh_2884_2_Create_Sp_SalesInvoiceNew.sql");
			collection.Add("Release\\6122_17_Khd_1_Drop_SP_Stock_For_GRN.sql");
			collection.Add("Release\\6122_18_Khd_2_Create_SP_Stock_For_GRN.sql");
			collection.Add("Release\\6122_19_QSh_gMsgSessionUpdate.sql");
			collection.Add("Release\\6122_20_RSh_2768_1_Security Script for Sales Status Form.sql");
			collection.Add("Release\\6122_20_RSh_2768_2_tblSalesStatus.sql");
			collection.Add("Release\\6120_Qas_2729_1_STR_iveQty_Reight.sql");
			collection.Add("Release\\6120_Qas_2729_2_StrProcessDefualtrights.sql");
			if (flag)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
				funCopyReport("Purchase\\", "rptPurchaseInvoiceLandscape.rpt", blnisNew: true);
				funCopyReport("Purchase\\", "crptPurchaseWithPreviousCost.rpt", blnisNew: true);
				funCopyReport("Purchase\\", "rptPurchaseInvoice.rpt", blnisNew: true);
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6121()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog";
			Collection scriptCollection = new Collection();
			double num = 6121.0;
			if (!(!frmLogin.IsPublisher() & frmLogin.IsReplicationDone()))
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile(Application.StartupPath.ToString(), scriptCollection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				scriptCollection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	/// <summary>
	///  Function to update version to 6120 on head office
	///  </summary>
	/// <returns></returns>
	/// <remarks>R@!:  21-Oct-2011 </remarks>
	private static bool funUpdateVersion6120()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog";
			Collection collection = new Collection();
			double num = 6120.0;
			bool flag = !(!frmLogin.IsPublisher() & frmLogin.IsReplicationDone());
			collection.Add("Release\\6120_AAS_1_2808_File Converter_Security_Script.sql");
			collection.Add("Release\\6120_AAS_2_2808_MsgBoxScripts.sql");
			collection.Add("Release\\6120_AAS_3_2808_CompileScript.sql");
			collection.Add("Release\\6120_Ars_2755.sql");
			collection.Add("Release\\6120_Nad_2769_Tooltip_Help.sql");
			collection.Add("Release\\6120_Nad_2779_gMsgSTRUpdation.sql");
			collection.Add("Release\\6120_Qas_2563_gMsgSKUValidation.sql");
			collection.Add("Release\\6120_Qas_2729_1_STR_iveQty_Reight.sql");
			collection.Add("Release\\6120_Qas_2729_2_StrProcessDefualtrights.sql");
			if (flag)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
				funCopyReport("Purchase\\", "crptPurchaseOrder.rpt", blnisNew: true);
				funCopyReport("Purchase\\", "RptPOManufacturer.rpt", blnisNew: true);
				funCopyReport("Purchase\\", "rptPOReport.rpt", blnisNew: true);
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6119()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog";
			Collection collection = new Collection();
			double num = 6119.0;
			bool flag = !(!frmLogin.IsPublisher() & frmLogin.IsReplicationDone());
			collection.Add("Release\\6119_KH_1_2752_SP_GetStock_GRN.sql");
			collection.Add("Release\\6119_KH_2_2752_SP_GetStock_GRN.sql");
			collection.Add("Release\\6119_RAS_2757_Drop_[spSalesInvoiceNew].sql");
			collection.Add("Release\\6119_RAS_2757_Drop_[spBillInvoiceNew].sql");
			collection.Add("Release\\6119_RAS_2749_Drop_[spPurchaseOrderPharamacy].sql");
			collection.Add("Release\\6119_RAS_2757_[spBillInvoiceNew].sql");
			collection.Add("Release\\6119_RAS_2757_[spSalesInvoiceNew].sql");
			collection.Add("Release\\6119_RSA_2749_spPurchaseOrderPharamacy.sql");
			collection.Add("Release\\6119_AK_2638_SecurityScript.sql");
			if (flag)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
				funCopyReport("Purchase\\", "RptPOManufacturer.rpt", blnisNew: true);
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	/// <summary>
	///  Function to update version to 6118 on head office
	///  </summary>
	/// <returns></returns>
	/// <remarks>R@!:  26-Sep-2011 </remarks>
	private static bool funUpdateVersion6118()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog";
			Collection collection = new Collection();
			double num = 6118.0;
			bool flag = !(!frmLogin.IsPublisher() & frmLogin.IsReplicationDone());
			collection.Add("Release\\6118_NQA_2592_ChangeCaption_RetailPrice.sql");
			collection.Add("Release\\6118_NQA_2597_MissingUrduScripts.sql");
			collection.Add("Release\\6118_NQA_2661_ChangeCaption_Payment_Mode.sql");
			collection.Add("Release\\6118_QA_AddColumn_Script.sql");
			collection.Add("Release\\6118_RSD_2635_E_25 Control Drug Report.sql");
			collection.Add("Release\\6118_RSD_2635_Help Form.sql");
			collection.Add("Release\\6118_RSD_2710_frmControlDrugReport_ToolTip.sql");
			if (flag)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
				funCopyReport("Purchase\\", "crptNewPurchase.rpt", blnisNew: true);
				funCopyReport("Purchase\\", "crptPurchase.rpt", blnisNew: true);
				funCopyReport("Movement Reports\\", "rptControlDrug.rpt", blnisNew: true);
				funCopyReport("Inventory Reports\\", "crptStr3inch.rpt", blnisNew: true);
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6117()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog";
			Collection collection = new Collection();
			double num = 6117.0;
			bool flag = !(!frmLogin.IsPublisher() & frmLogin.IsReplicationDone());
			collection.Add("Release\\6117_FA_AlterView_customerOrderandAlteration.sql");
			collection.Add("Release\\6117_KH_1_SP_GetItemOPBal.sql");
			collection.Add("Release\\6117_KH_2_SP_GetItemOPBal_MultipleShops.sql");
			collection.Add("Release\\6117_QA_1_PO_LanguageScript_Updated.sql");
			collection.Add("Release\\6117_QA_gMsgPOZeroQty.sql");
			collection.Add("Release\\6117_QA_PO_Aler_Message.sql");
			collection.Add("Release\\6117_RS_1_2635_Help Form.sql");
			collection.Add("Release\\6117_RS_1_2635_E-25 Control Drug Report.sql");
			collection.Add("Release\\6117_RS_2_2635_E-25 Control Drug Report Help Language Script.sql");
			collection.Add("Release\\6117_RS_2_2635_E-25 Control Drug Report Language Script.sql");
			if (flag)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
				funCopyReport("Inventory Reports", "crptStr3inch.rpt", blnisNew: true);
				funCopyReport("Movement Reports", "crptStr3inch.rpt", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices", "rptInvoice3Inch.rdlc", blnisNew: true);
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6011()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog";
			Collection collection = new Collection();
			double num = 6011.0;
			bool flag = !(!frmLogin.IsPublisher() & frmLogin.IsReplicationDone());
			collection.Add("Release\\6011_1_spPurchase.sql");
			collection.Add("Release\\6011_2_tblDefTemplate_AlterCollation.sql");
			collection.Add("Release\\6011_3_New Fields Added.sql");
			collection.Add("Release\\6011_4_Update Statements.sql");
			collection.Add("Release\\6011_5_spSalesInvoiceNew.sql");
			if (flag)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6012()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog";
			Collection collection = new Collection();
			double num = 6012.0;
			bool flag = !(!frmLogin.IsPublisher() & frmLogin.IsReplicationDone());
			collection.Add("Release\\6012_1_AccessKeysScript.sql");
			collection.Add("Release\\6012_2_RegisterNewClient_Security_Script.sql");
			collection.Add("Release\\6012_3_AddCol_Toolbar.sql");
			collection.Add("Release\\6012_4_RenameTables.sql");
			if (flag)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6013()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog";
			Collection collection = new Collection();
			double num = 6013.0;
			bool flag = !(!frmLogin.IsPublisher() & frmLogin.IsReplicationDone());
			collection.Add("Release\\6013_1_Replace with DiscountType IDs.sql");
			if (flag)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6014()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog";
			Collection scriptCollection = new Collection();
			double num = 6014.0;
			if (!(!frmLogin.IsPublisher() & frmLogin.IsReplicationDone()))
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile(Application.StartupPath.ToString(), scriptCollection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				scriptCollection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6015()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog";
			Collection collection = new Collection();
			double num = 6015.0;
			bool flag = !(!frmLogin.IsPublisher() & frmLogin.IsReplicationDone());
			collection.Add("Release\\6015_1_Add RCMS Keys.sql");
			collection.Add("Release\\6015_2_cboTableCollection.sql");
			collection.Add("Release\\6015_3_Employee Attendence_Security_Script.sql");
			collection.Add("Release\\6015_4_Employee Attendence Report_Security_Script.sql");
			collection.Add("Release\\6015_5_sp_Stock.sql");
			collection.Add("Release\\6015_6_AlterTableShop&Customerbased.sql");
			collection.Add("Release\\6015_7_CustomerAndShopBasedPricers_SecurityScript.sql");
			collection.Add("Release\\6015_8_SyncImages_SecurityScript.sql");
			collection.Add("Release\\6015_9_RegisterNewClient_Security_Script.sql");
			collection.Add("Release\\6015_10_CustomerTypeBasedPricesChangeFormLabel.sql");
			if (flag)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6016()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog";
			Collection collection = new Collection();
			double num = 6016.0;
			bool flag = !(!frmLogin.IsPublisher() & frmLogin.IsReplicationDone());
			collection.Add("Release\\6016_1_Add RCMS Keys.sql");
			collection.Add("Release\\6016_2_UpdateLanguageBasedControls.sql");
			collection.Add("Release\\6016_3_AddValueInCboTableCollection.sql");
			if (flag)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
				funCopyReport("Shop Activiites", "\\crptPosCashFlowSummaryReport.rpt", blnisNew: true);
				funCopyReport("Shop Activiites", "\\crptPosCashFlowClientReport.rpt", blnisNew: true);
				funCopyReport("Shop Activiites", "\\crptShiftInventoryDetails.rpt", blnisNew: true);
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6017()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog";
			Collection collection = new Collection();
			double num = 6017.0;
			bool flag = !(!frmLogin.IsPublisher() & frmLogin.IsReplicationDone());
			collection.Add("Release\\6017_1_LanguageBasedScriptChanges.sql");
			collection.Add("Release\\6017_2_UpdateSecurityScripts.sql");
			collection.Add("Release\\6017_3_AlterTable.sql");
			collection.Add("Release\\6017_4_Drop_spPurchaseReturn.sql");
			collection.Add("Release\\6017_4_Create_spPurchaseReturn.sql");
			collection.Add("Release\\6017_5_KIOSK_SecurityScript.sql");
			collection.Add("Release\\6017_6_ALTER_tblSecurityUser_ApplyAdjustment.sql");
			collection.Add("Release\\6017_7_Add_RCMSConfigKey.sql");
			collection.Add("Release\\6017_8_UpdateGRNSecScript.sql");
			collection.Add("Release\\6017_9_UpdateStockReportSecScript.sql");
			collection.Add("Release\\6017_10_UpdateArticleMovementReportCaption.sql");
			if (flag)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
				funCopyReport("Purchase", "\\crptPurchaseReturn.rpt", blnisNew: true);
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6018()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog";
			Collection collection = new Collection();
			double num = 6018.0;
			bool flag = !(!frmLogin.IsPublisher() & frmLogin.IsReplicationDone());
			collection.Add("Release\\6018_1_MessagesScript.sql");
			collection.Add("Release\\6018_2_NewEngMsgs.sql");
			if (flag)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
				funCopyReport("Account Reports", "\\RptVendorLedger.rpt", blnisNew: true);
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6019()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog";
			Collection collection = new Collection();
			double num = 6019.0;
			bool flag = !(!frmLogin.IsPublisher() & frmLogin.IsReplicationDone());
			collection.Add("Release\\6019_1_Security_Customer_Sale_Summary.sql");
			collection.Add("Release\\6019_2a_Drop_SPCustomerSaleSummary.sql");
			collection.Add("Release\\6019_2b_Create_SPCustomerSaleSummary.sql");
			collection.Add("Release\\6019_3_CboTableCollection.sql");
			collection.Add("Release\\6019_4_Missing_Security_Script.sql");
			collection.Add("Release\\6019_5_QuickDef_Tooltip_Script.sql");
			collection.Add("Release\\6019_6_Alter_tblMemberReceipt.sql");
			collection.Add("Release\\6019_7_EnglMessages.sql");
			collection.Add("Release\\6019_8_UpdateStockReportSecScript.sql");
			collection.Add("Release\\6019_10_Add_RCMSConfigKey.sql");
			collection.Add("Release\\6019_11_UniqueKeyOnShopProductInventory.sql");
			collection.Add("Release\\6019_12_D25_Secrurity_Script.sql");
			if (flag)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
				funCopyReport("Customer Reports", "\\rptCustomerSaleSummary.rpt", blnisNew: true);
				funCopyReport("Customer Reports", "\\RptCustomerOrder.rpt", blnisNew: true);
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6020()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog";
			Collection collection = new Collection();
			double num = 6020.0;
			bool flag = !(!frmLogin.IsPublisher() & frmLogin.IsReplicationDone());
			collection.Add("Release\\6020_1_Add_RCMSConfigKey.sql");
			collection.Add("Release\\6020_2_UpdateCreditCardLable.sql");
			collection.Add("Release\\6020_3_SP_Stock_ForallShop.sql");
			collection.Add("Release\\6020_4_Update_STRMenu.sql");
			collection.Add("Release\\6020_5_Khalid_msgs.sql");
			collection.Add("Release\\6020_6_spRevenueOtherIncome.sql");
			collection.Add("Release\\6020_7_spRevenueOtherIncome1.sql");
			collection.Add("Release\\6020_8_Update_TblLanguageBasedCtrl.sql");
			collection.Add("Release\\6020_9_Update_TblLanguageBasedCtrl_ForCustomerLedger.sql");
			collection.Add("Release\\6020_10_Update_TblLanguageBasedCtrl_ForSupplierLedger.sql");
			collection.Add("Release\\6020_11a_vwtemp.sql");
			collection.Add("Release\\6020_11b_vwtemp.sql");
			collection.Add("Release\\6020_12_AlterTbReceivableandPayable.sql");
			if (flag)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
				funCopyReport("Purchase", "\\crptPurchaseOrderBal.rpt", blnisNew: true);
				funCopyReport("Purchase", "\\rptgrnreport.rpt", blnisNew: true);
				funCopyReport("Purchase", "\\rptPurchaseInvoice.rpt", blnisNew: true);
				funCopyReport("Purchase", "\\rptGRNDateWiseReport.rpt", blnisNew: true);
				funCopyReport("Purchase", "\\rptgrnsummaryReport.rpt", blnisNew: true);
				funCopyReport("Account Reports", "\\rptRevenueOtherIncome.rpt", blnisNew: true);
				funCopyReport("Inventory Reports", "\\crptStrCrossTab.rpt", blnisNew: true);
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6021()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog";
			Collection collection = new Collection();
			double num = 6021.0;
			bool flag = !(!frmLogin.IsPublisher() & frmLogin.IsReplicationDone());
			collection.Add("Release\\6021_1_spPurchase.sql");
			collection.Add("Release\\6021_2_Final Message Script.sql");
			collection.Add("Release\\6021_3_frmSystemConfiguration_Use Enhanced Invoice.sql");
			collection.Add("Release\\6021_4_Language_NewCtrls_Script.sql");
			collection.Add("Release\\6021_5_alter_tbReceivableandPayable.sql");
			if (flag)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
				funCopyReport("Account Reports", "\\rptBusinessWorth.rpt", blnisNew: true);
				funCopyReport("Account Reports", "\\RptCustomerReport.rpt", blnisNew: true);
				funCopyReport("Account Reports", "\\rptRevenueOtherIncome.rpt", blnisNew: true);
				funCopyReport("Account Reports", "\\RptVendorLedger.rpt", blnisNew: true);
				funCopyReport("Customer Reports", "\\rptCustomerSalesReport.rpt", blnisNew: true);
				funCopyReport("Customer Reports", "\\rptCustomerSaleSummary.rpt", blnisNew: true);
				funCopyReport("Purchase", "\\crptPurchase.rpt", blnisNew: true);
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6022()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog";
			Collection collection = new Collection();
			double num = 6022.0;
			bool flag = !(!frmLogin.IsPublisher() & frmLogin.IsReplicationDone());
			collection.Add("Release\\6022_1_DuplicateSessionName.sql");
			collection.Add("Release\\6022_2_SessionNameRequired.sql");
			collection.Add("Release\\6022_3_C31GridCaptionChange.sql");
			collection.Add("Release\\6022_4_NewMsgScript.sql");
			collection.Add("Release\\6022_5_SPStockForAllShops.sql");
			collection.Add("Release\\6022_6_StrCorssTab.sql");
			collection.Add("Release\\6022_7_frmGrdRptBinCard_HeaddingLabel.sql");
			collection.Add("Release\\6022_8_sp_dailyReconciliation.sql");
			collection.Add("Release\\6022_9_sp_stock_Modified.sql");
			collection.Add("Release\\6022_10_Alter_SPCostExpenses.sql");
			collection.Add("Release\\6022_11_spRevenueOtherIncome.sql");
			if (flag)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
				funCopyReport("Account Reports", "\\rptRevenueOtherIncome.rpt", blnisNew: true);
				funCopyReport("Inventory Reports", "\\crptStrCrossTab.rpt", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoice3Inch.rdlc", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoiceA4.rdlc", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoice5Inch.rdlc", blnisNew: true);
				funCopyReport("Purchase", "\\crptPurchaseOrderBal.rpt", blnisNew: true);
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6023()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog";
			Collection collection = new Collection();
			double num = 6023.0;
			bool flag = !(!frmLogin.IsPublisher() & frmLogin.IsReplicationDone());
			collection.Add("Release\\6023_1_ChangeLableC31.sql");
			collection.Add("Release\\6023_2_SP_StockMultiShop.sql");
			collection.Add("Release\\6023_3_STRCaptionChange.sql");
			collection.Add("Release\\6023_4_AlterTable_tblComputerList.sql");
			collection.Add("Release\\6023_5_Security Script for Invoice Page Setup Form.sql");
			collection.Add("Release\\6023_6_Language Script for frmIvoicePageSettings.sql");
			collection.Add("Release\\6023_7_E-17 Language Script.sql");
			collection.Add("Release\\6023_8_R Tool Tip_Script.sql");
			collection.Add("Release\\6023_9_Stock Master for Multi Sotes_Security_Script.sql");
			collection.Add("Release\\6023_10_frmRptStockMasterReportForMultiStore.sql");
			if (flag)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
				funCopyReport("Purchase", "\\rptPurchaseInvoice.rpt", blnisNew: true);
				funCopyReport("Account Reports", "\\rptAgeingPayable.rpt", blnisNew: true);
				funCopyReport("Account Reports", "\\rptAgeingReceivable.rpt", blnisNew: true);
				funCopyReport("Account Reports", "\\rptDaliySalesPositionReport.rpt", blnisNew: true);
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6024()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog";
			Collection collection = new Collection();
			double num = 6024.0;
			bool flag = !(!frmLogin.IsPublisher() & frmLogin.IsReplicationDone());
			collection.Add("Release\\6024_1_AddCboTableCollection_ProdPrice.sql");
			collection.Add("Release\\6024_2_ActionMsg.sql");
			collection.Add("Release\\6024_3_LanguageScript_ProductCostPriceChange.sql");
			collection.Add("Release\\6024_4_SetProdRetPrice_FrmNameNew.sql");
			collection.Add("Release\\6024_5_ProductDef_ButtonsScript.sql");
			collection.Add("Release\\6024_6_Language_Translater_Sec_Script.sql");
			collection.Add("Release\\6024_7_frmLanguageTranslater.sql");
			collection.Add("Release\\6024_8_NewMsgSCript.sql");
			if (flag)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
				funCopyReport("Purchase", "\\rptGRNDateWiseReport.rpt", blnisNew: true);
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6025()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog";
			Collection collection = new Collection();
			double num = 6025.0;
			bool flag = !(!frmLogin.IsPublisher() & frmLogin.IsReplicationDone());
			collection.Add("Release\\6025_1_Add RCMS Keys.sql");
			collection.Add("Release\\6025_2_Create_Table_tblAlertsMaster.sql");
			collection.Add("Release\\6025_3_Create_Table_tblAlertsDetail.sql");
			collection.Add("Release\\6025_4_Create_Table_tblAlertMessages.sql");
			collection.Add("Release\\6025_5_Email_Alert_On_Script.sql");
			collection.Add("Release\\6025_6_Security Script for frmAlertRcmsConfigurations.sql");
			collection.Add("Release\\6025_7_frmAlertRcmsConfigurations.sql");
			collection.Add("Release\\6025_8_Security Script for frmDefAlerts.sql");
			collection.Add("Release\\6025_9_frmDefReportAlerts.sql");
			collection.Add("Release\\6025_10_POSCashdiff_SecurityScript.sql");
			collection.Add("Release\\6025_11_frmRptPOSCashDifference.sql");
			collection.Add("Release\\6025_12_GroupScript.sql");
			collection.Add("Release\\6025_13_Rizwan_Language Script.sql");
			if (flag)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
				funCopyReport("Purchase", "\\rptPurchaseInvoice.rpt", blnisNew: true);
				funCopyReport("Purchase", "\\rptProductLabels.rpt", blnisNew: true);
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6026()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog";
			Collection collection = new Collection();
			double num = 6026.0;
			bool flag = !(!frmLogin.IsPublisher() & frmLogin.IsReplicationDone());
			collection.Add("Release\\6026_1_strProcess_Msg.sql");
			collection.Add("Release\\6026_2_frmKIOSK_FormNameNew.sql");
			collection.Add("Release\\6026_3_Language Script for frmEmail_Buttons.sql");
			if (flag)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
				funCopyReport("Customer Reports", "\\rptMemberClublist.rpt", blnisNew: true);
				funCopyReport("Customer Reports", "\\rptMemberDiscountCoupons.rpt", blnisNew: true);
				funCopyReport("Customer Reports", "\\rptMemberLetters.rpt", blnisNew: true);
				funCopyReport("Customer Reports", "\\rptMembershipCards.rpt", blnisNew: true);
				funCopyReport("Customer Reports", "\\rptMembershipMailingLabel.rpt", blnisNew: true);
				funCopyReport("Sales Reports", "\\rptDateWiseSalesReport.rpt", blnisNew: true);
				funCopyReport("Purchase", "\\rptProductLabels.rpt", blnisNew: true);
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6027()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog";
			Collection collection = new Collection();
			double num = 6027.0;
			bool flag = !(!frmLogin.IsPublisher() & frmLogin.IsReplicationDone());
			collection.Add("Release\\6027_1_AlterView_vwGrnDateWiseReport.sql");
			collection.Add("Release\\6027_2_B03_LangScript.sql");
			collection.Add("Release\\6027_3_Fahad_C30_LangScript.sql");
			collection.Add("Release\\6027_4_Fahad_MembershipLetterPrint_FormNameNew.sql");
			collection.Add("Release\\6027_5_PO Lang Script.sql");
			collection.Add("Release\\6027_6_Purchase Order Matrix Title.sql");
			collection.Add("Release\\6027_7_Tariq POS Scripts.sql");
			collection.Add("Release\\6027_8_V_StrReport_a.sql");
			collection.Add("Release\\6027_8_V_StrReport_b.sql");
			collection.Add("Release\\6027_9_vwExpense_a.sql");
			collection.Add("Release\\6027_9_vwExpense_b.sql");
			collection.Add("Release\\6027_10_vwPosCash_a.sql");
			collection.Add("Release\\6027_10_vwPosCash_b.sql");
			collection.Add("Release\\6027_11_vwPosCashFlowMaster_a.sql");
			collection.Add("Release\\6027_11_vwPosCashFlowMaster_b.sql");
			collection.Add("Release\\6027_12_vwShiftInv_a.sql");
			collection.Add("Release\\6027_12_vwShiftInv_b.sql");
			collection.Add("Release\\6027_13_tbltmpPosReport.sql");
			if (flag)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
				funCopyReport("Inventory Reports", "\\crptStrSS.rpt", blnisNew: true);
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6028()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog";
			Collection collection = new Collection();
			double num = 6028.0;
			bool flag = !(!frmLogin.IsPublisher() & frmLogin.IsReplicationDone());
			collection.Add("Release\\6028_1_RASIF_Forms.sql");
			collection.Add("Release\\6028_2_RASIF_Menus Script.sql");
			collection.Add("Release\\6028_3_RAsif Grn Captions.sql");
			collection.Add("Release\\6028_4_Ra! Add RCMS Keys.sql");
			collection.Add("Release\\6028_5_SP_Stock_MultipleShops.sql");
			collection.Add("Release\\6028_6_frmLanguageTranslaterNewMethodAdded.sql");
			collection.Add("Release\\6028_7_frmSaleAndReturnMissingGridCaption.sql");
			collection.Add("Release\\6028_8_Add_RCMSConfig.sql");
			collection.Add("Release\\6028_9_CashFlow_Security_Update.sql");
			collection.Add("Release\\6028_10_spSalesInvoiceNew.sql");
			collection.Add("Release\\6028_11_SystemConfig_LanguageScript.sql");
			if (flag)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
				funCopyReport("Shop Activiites", "\\crptPosCashFlowClientReport.rpt", blnisNew: true);
				funCopyReport("Shop Activiites", "\\crptPosCashFlowSummaryReport.rpt", blnisNew: true);
				funCopyReport("Shop Activiites", "\\crptShiftInventoryDetails.rpt", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoice3Inch.rdlc", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoice5Inch.rdlc", blnisNew: true);
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6029()
	{
		try
		{
			string text = "UpdateLog";
			Collection collection = new Collection();
			double num = 6029.0;
			bool flag = !(!frmLogin.IsPublisher() & frmLogin.IsReplicationDone());
			collection.Add("Release\\6029_1_SetProductStatus_ChangeCategory.sql");
			collection.Add("Release\\6029_2_ShpAcctClosing_NotInUse.sql");
			collection.Add("Release\\6029_3_MissingLanguageScript.sql");
			collection.Add("Release\\6029_4_Prchase Return No Message_Script.sql");
			collection.Add("Release\\6029_5_spProductSizes.sql");
			if (flag)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
				funCopyReport("Purchase", "\\rptCongnitiveLabels.rpt", blnisNew: true);
				funCopyReport("Purchase", "\\rptProductLabelHush.rpt", blnisNew: true);
				funCopyReport("Purchase", "\\rptProductLabels3.rpt", blnisNew: true);
				funCopyReport("Purchase", "\\rptProductLabels4.rpt", blnisNew: true);
				funCopyReport("Purchase", "\\rptProductLabels6.rpt", blnisNew: true);
				funCopyReport("Purchase", "\\rptProductLabels7.rpt", blnisNew: true);
				funCopyReport("Purchase", "\\rptProductLabels8.rpt", blnisNew: true);
				funCopyReport("Purchase", "\\rptProductLabels9.rpt", blnisNew: true);
				funCopyReport("Purchase", "\\rptProductLabels10.rpt", blnisNew: true);
				funCopyReport("Purchase", "\\rptProductLabels11.rpt", blnisNew: true);
				funCopyReport("Purchase", "\\rptProductLabels15.rpt", blnisNew: true);
				funCopyReport("Purchase", "\\rptProductLabels16.rpt", blnisNew: true);
				funCopyReport("Purchase", "\\rptProductLabels17.rpt", blnisNew: true);
				funCopyReport("Purchase", "\\rptProductLabels.rpt", blnisNew: true);
				funCopyReport("Purchase", "\\rptZebraLabels2.rpt", blnisNew: true);
				funCopyReport("Purchase", "\\rptZebraLabels.rpt", blnisNew: true);
				funCopyReport("Purchase", "\\rptZebraLabelsWithCompany.rpt", blnisNew: true);
				funCopyReport("Product Reports", "\\crptProduct.rpt", blnisNew: true);
				funCopyReport("Inventory Reports", "\\crptSt.rpt", blnisNew: true);
			}
			return true;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			throw ex4;
		}
	}

	private static bool funUpdateVersion6030()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog";
			Collection collection = new Collection();
			double num = 6030.0;
			bool flag = !(!frmLogin.IsPublisher() & frmLogin.IsReplicationDone());
			collection.Add("Release\\6030_1_SpStockMultishop.sql");
			collection.Add("Release\\6030_2_spSalesInvoiceNew.sql");
			collection.Add("Release\\6030_3_ NewMessageEnterPackQuantity.sql");
			collection.Add("Release\\6030_4_CBOTableCollection_RenameDesignedToAssembly.sql");
			collection.Add("Release\\6030_5_G-01GridCaptions_Script.sql");
			collection.Add("Release\\6030_6_Supplier_Payments_Opening_Balance_Label_Script.sql");
			collection.Add("Release\\6030_7_gmsgShiftCantDelete.sql");
			if (flag)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
				funCopyReport("Shop Activiites", "\\crptPosCashFlowClientReport.rpt", blnisNew: true);
				funCopyReport("Shop Activiites", "\\crptPosCashFlowSummaryReport.rpt", blnisNew: true);
				funCopyReport("Shop Activiites", "\\crptShiftInventoryDetails.rpt", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoice3Inch.rdlc", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoice5Inch.rdlc", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoiceA4.rdlc", blnisNew: true);
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6031()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog";
			Collection collection = new Collection();
			double num = 6031.0;
			bool flag = !(!frmLogin.IsPublisher() & frmLogin.IsReplicationDone());
			collection.Add("Release\\6031_1_New Mesage Scripts_Script.sql");
			collection.Add("Release\\6031_2_spSalesInvoice.sql");
			collection.Add("Release\\6031_3_Grid_CSV_Button_Language_Script.sql");
			collection.Add("Release\\6031_4_Add_RCMSConfigKey.sql");
			collection.Add("Release\\6031_5_C-41.sql");
			collection.Add("Release\\6031_6_Tariq_LanguageScripts.sql");
			collection.Add("Release\\6031_7_tempTable.sql");
			collection.Add("Release\\6031_8_PhysicalAudit_UnExpectedError.sql");
			if (flag)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
				funCopyReport("Shop Activiites", "\\crptPosCashFlowClientReport.rpt", blnisNew: true);
				funCopyReport("Shop Activiites", "\\crptShiftInventoryDetails.rpt", blnisNew: true);
				funCopyReport("Shop Activiites", "\\crptPosCashFlowSummaryReport.rpt", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoice3Inch.rdlc", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoice5Inch.rdlc", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoiceA4.rdlc", blnisNew: true);
				funCopyReport("Purchase", "\\crptPurchaseNew.rpt", blnisNew: true);
				funCopyReport("Purchase", "\\crptPurchaseReturn.rpt", blnisNew: true);
				funCopyReport("Purchase", "\\crptPurchaseOrderNew.rpt", blnisNew: true);
				funCopyReport("Purchase", "\\rptCongnitiveLabels.rpt", blnisNew: true);
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6032()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog";
			Collection collection = new Collection();
			double num = 6032.0;
			bool flag = !(!frmLogin.IsPublisher() & frmLogin.IsReplicationDone());
			collection.Add("Release\\6032_1_IncomeAcctAmtValidation.sql");
			collection.Add("Release\\6032_2_ New Message Shop Closing.sql");
			collection.Add("Release\\6032_3_Message Alter for strProcessAdjustment.sql");
			collection.Add("Release\\6032_4a_Add20RsCol_tblPosCashFlowReport.sql");
			collection.Add("Release\\6032_4b_Add20RsCol_tblPosCashFlowReport.sql");
			collection.Add("Release\\6032_5a_POSScripts.sql");
			collection.Add("Release\\6032_5b_POSScripts.sql");
			collection.Add("Release\\6032_6_ New Message STR InProcess Save.sql");
			collection.Add("Release\\6032_7a_WeightedAvgCostAddedinTblProductionInventory.sql");
			collection.Add("Release\\6032_7b_WeightedAvgCostAddedinTblProductionInventory.sql");
			collection.Add("Release\\6032_8_Update STR Delivery Media.sql");
			collection.Add("Release\\6032_9_Update tblSTR.sql");
			if (flag)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
				funCopyReport("Shop Activiites", "\\crptPosCashFlowSummaryReport.rpt", blnisNew: true);
				funCopyReport("Shop Activiites", "\\crptPosCashFlowClientReport.rpt", blnisNew: true);
				funCopyReport("Inventory Reports", "\\crptStrSS.rpt", blnisNew: true);
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6033()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog";
			Collection collection = new Collection();
			double num = 6033.0;
			bool flag = !(!frmLogin.IsPublisher() & frmLogin.IsReplicationDone());
			collection.Add("Release\\6033_1a_SecurityUser_AllowPOSDiscountEditing.sql");
			collection.Add("Release\\6033_1b_SecurityUser_AllowPOSDiscountEditing.sql");
			collection.Add("Release\\6033_2a_SecurityUser_AllowPOSPriceEditing.sql");
			collection.Add("Release\\6033_2b_SecurityUser_AllowPOSPriceEditing.sql");
			collection.Add("Release\\6033_3a_SecurityUser_RestrictPOSCustomerEntry.sql");
			collection.Add("Release\\6033_3b_SecurityUser_RestrictPOSCustomerEntry.sql");
			collection.Add("Release\\6033_4a_SecurityUser_RestrictPOSProductEntry.sql");
			collection.Add("Release\\6033_4b_SecurityUser_RestrictPOSProductEntry.sql");
			collection.Add("Release\\6033_5_KIOSK_FormNameNew.sql");
			collection.Add("Release\\6033_6_RCMSKey_DefaultBackupLoc.sql");
			collection.Add("Release\\6033_7_RCMSKey_DefaultBackupLoc_LangScript.sql");
			collection.Add("Release\\6033_8_RCMSKey_WghtBarcodePattern_LangScript.sql");
			collection.Add("Release\\6033_9_SecurityUser_LangScript.sql");
			collection.Add("Release\\6033_10_SaleStockLabelAdd.sql");
			collection.Add("Release\\6033_11_sp_stock.sql");
			collection.Add("Release\\6033_12a_sp_Stock_for_GRN.sql");
			collection.Add("Release\\6033_12b_sp_Stock_for_GRN.sql");
			collection.Add("Release\\6033_13a_Translator_Script.sql");
			collection.Add("Release\\6033_13b_Translator_Script.sql");
			collection.Add("Release\\6033_13c_Translator_Script.sql");
			collection.Add("Release\\6033_13d_Translator_Script.sql");
			collection.Add("Release\\6033_13e_Translator_Script.sql");
			collection.Add("Release\\6033_13f_Translator_Script.sql");
			collection.Add("Release\\6033_13g_Translator_Script.sql");
			collection.Add("Release\\6033_13h_Translator_Script.sql");
			if (flag)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoice3Inch.rdlc", blnisNew: true);
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6034()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog";
			Collection collection = new Collection();
			double num = 6034.0;
			bool flag = !(!frmLogin.IsPublisher() & frmLogin.IsReplicationDone());
			collection.Add("Release\\6034_1_gstrMsgCustomerMappingReq.sql");
			collection.Add("Release\\6034_2_gstrMsgSupplierMappingReq.sql");
			collection.Add("Release\\6034_3_AddLang_chkCreateCusSupinGLtoo.sql");
			collection.Add("Release\\6034_4_AddLang_grpGLMapping.sql");
			collection.Add("Release\\6034_5_AddLang_lblCustomerAccHead.sql");
			collection.Add("Release\\6034_6_AddLang_lblSupplierAccHead.sql");
			collection.Add("Release\\6034_7_AddRCMSKey_CustomerSubSubAccHead.sql");
			collection.Add("Release\\6034_8_AddRCMSKey_IsAutoCreateCusSuppinGL.sql");
			collection.Add("Release\\6034_9_AddRCMSKey_SupplierSubSubAccHead.sql");
			collection.Add("Release\\6034_10_gstrMsgCashInHandUnMappped.sql");
			collection.Add("Release\\6034_11_gstrMsgCostofGoodsSoldAccUnMapped.sql");
			collection.Add("Release\\6034_12_gstrMsgSaleAccUnMappped.sql");
			collection.Add("Release\\6034_13_gstrMsgShopExpAccUnMapped.sql");
			collection.Add("Release\\6034_14_gstrMsgStockValAccUnMapped.sql");
			collection.Add("Release\\6034_15_gstrMsgUnMapppedCust1.sql");
			collection.Add("Release\\6034_16_gstrMsgUnMapppedCust2.sql");
			collection.Add("Release\\6034_17_NonReplicated_tblDefShopOpenBalance.sql");
			collection.Add("Release\\6034_18_Replicated_tblDefShopOpenBalance.sql");
			collection.Add("Release\\6034_19_CompList_NonPayTil_NonReplicated.sql");
			collection.Add("Release\\6034_20_CompList_NonPayTil_Replicated.sql");
			collection.Add("Release\\6034_21_InvLevelManual_ChangeCaptions.sql");
			collection.Add("Release\\6034_22_InvLevelManual_MoveToConfig.sql");
			collection.Add("Release\\6034_23_RegNewClient_NonPaymentTil_LangScript.sql");
			collection.Add("Release\\6034_24_UtilityMenuChange.sql");
			collection.Add("Release\\6034_25_CrateTableTblSalesNPTill.sql");
			collection.Add("Release\\6034_26_CrateTableTblSalesLineItemsNPTill.sql");
			collection.Add("Release\\6034_27_Security Script frmNonPaymentTill.sql");
			collection.Add("Release\\6034_28_frmNonPaymentTill_LanguageScript.sql");
			collection.Add("Release\\6034_29a_spBillInvoiceNew.sql");
			collection.Add("Release\\6034_29b_spBillInvoiceNew.sql");
			collection.Add("Release\\6034_30_ChangeSTR_FormCaption.sql");
			collection.Add("Release\\6034_31_Inventory Ageing Report_Security_Script.sql");
			collection.Add("Release\\6034_32_D-30 InventoryAgeingReport.sql");
			if (flag)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
				funCopyReport("Sales Reports\\Sales Invoices\\Custom Invoice", "\\rptCustomInvoiceGroupA4(ATALFA).rdlc", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoice3Inch.rdlc", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoice3InchNP.rdlc", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoice5Inch.rdlc", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoice5InchNP.rdlc", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoiceA4.rdlc", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoiceA4NP.rdlc", blnisNew: true);
				funCopyReport("Sales Reports", "\\rptSaleInvoice.rdlc", blnisNew: true);
				funCopyReport("Audit Reports", "\\rptShopAuditing.rpt", blnisNew: true);
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6035()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog";
			Collection collection = new Collection();
			double num = 6035.0;
			bool flag = !(!frmLogin.IsPublisher() & frmLogin.IsReplicationDone());
			collection.Add("Release\\6035_1_cboTableCollection.sql");
			collection.Add("Release\\6035_2_sp_stock.sql");
			collection.Add("Release\\6035_3_CboTableCollection1.sql");
			collection.Add("Release\\6035_4_CboTableCollection2.sql");
			collection.Add("Release\\6035_5_CboTableCollection3.sql");
			collection.Add("Release\\6035_6_CboTableCollection4.sql");
			collection.Add("Release\\6035_7_CboTableCollection5.sql");
			collection.Add("Release\\6035_8_CboTableCollection6.sql");
			collection.Add("Release\\6035_9_CboTableCollection7.sql");
			collection.Add("Release\\6035_10_LangDisc_btnCloseDaysList.sql");
			collection.Add("Release\\6035_11_LangDisc_btnCloseShopList.sql");
			collection.Add("Release\\6035_12_GridDeleteButton.sql");
			collection.Add("Release\\6035_13_frmSystemConfiguration.sql");
			collection.Add("Release\\6035_14_Rizwan_NewMenus.sql");
			collection.Add("Release\\6035_15_Account Help.sql");
			collection.Add("Release\\6035_16_Add Config values.sql");
			collection.Add("Release\\6035_17_Add New Customer.sql");
			collection.Add("Release\\6035_18_Add Supplier.sql");
			collection.Add("Release\\6035_19_Attribute Selection Help.sql");
			collection.Add("Release\\6035_20_Customer Help.sql");
			collection.Add("Release\\6035_21_Employee Help.sql");
			collection.Add("Release\\6035_22_Invoice Help.sql");
			collection.Add("Release\\6035_23_Product Code Help.sql");
			collection.Add("Release\\6035_24_Product Combo Help.sql");
			collection.Add("Release\\6035_25_Product Template Help.sql");
			collection.Add("Release\\6035_26_Progress Bar.sql");
			collection.Add("Release\\6035_27_Report Attribute.sql");
			collection.Add("Release\\6035_28_Report Template.sql");
			collection.Add("Release\\6035_29_Shop Selection Help.sql");
			collection.Add("Release\\6035_30_STR Help.sql");
			collection.Add("Release\\6035_31_frmAccountHelp.sql");
			collection.Add("Release\\6035_32_frmAddSupplier.sql");
			collection.Add("Release\\6035_33_frmAttributeSelection.sql");
			collection.Add("Release\\6035_34_frmAttributeSelectionHelp.sql");
			collection.Add("Release\\6035_35_frmCustomerHelp.sql");
			collection.Add("Release\\6035_36_frmDefProduct.sql");
			collection.Add("Release\\6035_37_frmEmployeeHelp.sql");
			collection.Add("Release\\6035_38_frmHelpAddNewCustomer.sql");
			collection.Add("Release\\6035_39_frmInvoiceHelp.sql");
			collection.Add("Release\\6035_40_frmProductCodeHelp.sql");
			collection.Add("Release\\6035_41_frmProductTemplateHelp.sql");
			collection.Add("Release\\6035_42_frmReportTemplate.sql");
			collection.Add("Release\\6035_43_frmShopSelectionHelp.sql");
			collection.Add("Release\\6035_44_ValidateReversal_Msg.sql");
			if (flag)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
				funCopyReport("Purchase", "\\crptPurchaseOrder.rpt", blnisNew: true);
				funCopyReport("Audit Reports", "\\rptProductAudit.rpt", blnisNew: true);
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6036()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog";
			Collection collection = new Collection();
			double num = 6036.0;
			bool flag = !(!frmLogin.IsPublisher() & frmLogin.IsReplicationDone());
			collection.Add("Release\\6036_1_CboCollection_Customer_Order_Status.sql");
			collection.Add("Release\\6036_2_faraz_AddRCMSKey.sql");
			collection.Add("Release\\6036_3_frmGRNMultiCoboScript.sql");
			collection.Add("Release\\6036_4_frmPurchaseReturnMultiComboScript.sql");
			collection.Add("Release\\6036_5_D27SizeLableScript.sql");
			collection.Add("Release\\6036_6_PO&POMatrix.sql");
			collection.Add("Release\\6036_7_GRN & GRN Matrix.sql");
			collection.Add("Release\\6036_8_CSVButton.sql");
			collection.Add("Release\\6036_9_GRNMatrixMultiComboScript.sql");
			collection.Add("Release\\6036_10_POStatusChangeScript.sql");
			collection.Add("Release\\6036_11_Welcom Screen Security Script.sql");
			collection.Add("Release\\6036_12_frmDefCalendarSeasonFormTitleScript.sql");
			collection.Add("Release\\6036_13_WelcomeScreenMenuScript.sql");
			collection.Add("Release\\6036_14_frmSaleAndReturnScript.sql");
			collection.Add("Release\\6036_15_frmSystemConfigurationScript.sql");
			collection.Add("Release\\6036_16_SoftwareEditionScript.sql");
			collection.Add("Release\\6036_17_NewColumnInTblLineItem_IsAssorttmentEnabled_NonReplicated.sql");
			collection.Add("Release\\6036_18_NewColumnInTblLineItem_IsAssorttmentEnabled_Replicated.sql");
			collection.Add("Release\\6036_19_Schema Validation menu Script.sql");
			collection.Add("Release\\6036_20_Set_DefaultValue_For_IsAssortmentEnabled_in_tblDefLineItems.sql");
			collection.Add("Release\\6036_21_frmPurchaseReturnLanguageScript.sql");
			collection.Add("Release\\6036_22_SchemaValidation_SecurityScript.sql");
			collection.Add("Release\\6036_23_SchemaValidation_LangScript.sql");
			collection.Add("Release\\6036_24_SchemaValidation_MsgScript.sql");
			collection.Add("Release\\6036_25_AddLang_lblCustomerAlterationSKU.sql");
			collection.Add("Release\\6036_26_AddLang_lblCustomerOrderSKU.sql");
			collection.Add("Release\\6036_27_AddRCMSKey_Customer_Alteration_SKUID.sql");
			collection.Add("Release\\6036_28_AddRCMSKey_Customer_Order_SKUID.sql");
			collection.Add("Release\\6036_29_gstrMsgProductAlreadyExist.sql");
			collection.Add("Release\\6036_30_NonReplicated_tblSales_extRefID.sql");
			collection.Add("Release\\6036_31_NonReplicated_tblSales_extRefType.sql");
			collection.Add("Release\\6036_32_Replicated_tblSales_extRefID.sql");
			collection.Add("Release\\6036_33_Replicated_tblSales_extRefType.sql");
			if (flag)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
				funCopyReport("Sales Reports", "\\rptInvoice5Inch_Urdu.rdlc", blnisNew: true);
				funCopyReport("Purchase", "\\crptPurchaseOrder.rpt", blnisNew: true);
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6037()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog";
			Collection collection = new Collection();
			double num = 6037.0;
			bool flag = !(!frmLogin.IsPublisher() & frmLogin.IsReplicationDone());
			collection.Add("Release\\6037_1_AddRCMSKey_Customer_Alteration_SKUID.sql");
			collection.Add("Release\\6037_2_AddRCMSKey_Customer_Order_SKUID.sql");
			collection.Add("Release\\6037_3_gstrCashInHandUnMappped.sql");
			collection.Add("Release\\6037_4_gstrMsgFrieghtExpUnMappped.sql");
			collection.Add("Release\\6037_5_gstrMsgLoadExpUnMappped.sql");
			collection.Add("Release\\6037_6_gstrMsgOtherExpUnMappped.sql");
			collection.Add("Release\\6037_7_gstrMsgSTaxUnMappped.sql");
			collection.Add("Release\\6037_8_gstrMsgSuppUnMappped.sql");
			collection.Add("Release\\6037_9_gstrStockAccUnMappped.sql");
			collection.Add("Release\\6037_10_Lng2Discount.sql");
			collection.Add("Release\\6037_11_LngDiscount.sql");
			collection.Add("Release\\6037_12_Set_VariableLengthCode.sql");
			collection.Add("Release\\6037_13_Sp_Stock.sql");
			if (flag)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6038()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog";
			Collection scriptCollection = new Collection();
			double num = 6038.0;
			if (!(!frmLogin.IsPublisher() & frmLogin.IsReplicationDone()))
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile(Application.StartupPath.ToString(), scriptCollection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				scriptCollection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6039()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog";
			Collection collection = new Collection();
			double num = 6039.0;
			bool flag = !(!frmLogin.IsPublisher() & frmLogin.IsReplicationDone());
			collection.Add("Release\\6039_1_frmAlterationUDisc.SQL");
			collection.Add("Release\\6039_2_PurchaseReturnSearchButtonCaption.sql");
			collection.Add("Release\\6039_3_spPurchaseReturn.sql");
			collection.Add("Release\\6039_4_spPurchase.sql");
			collection.Add("Release\\6039_5_Sp_Stock_MultiShop.sql");
			collection.Add("Release\\6039_6a_SP_GRN_Cost.sql");
			collection.Add("Release\\6039_6b_SP_GRN_Cost.sql");
			collection.Add("Release\\6039_7_Fahad_TerminalLicense_MsgScript.sql");
			collection.Add("Release\\6039_8_Faraz_LanguatScript_InvoiceCaptionLable.sql");
			collection.Add("Release\\6039_9_SysConfig_VariableLenCode_LangScript.sql");
			collection.Add("Release\\6039_10a_spPurchase_GRN.sql");
			collection.Add("Release\\6039_10b_spPurchase_GRN.sql");
			collection.Add("Release\\6039_11_Sp_Stock.sql");
			if (flag)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
				funCopyReport("Purchase", "\\crptPurchase.rpt", blnisNew: true);
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6040()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog";
			Collection collection = new Collection();
			double num = 6040.0;
			bool flag = !(!frmLogin.IsPublisher() & frmLogin.IsReplicationDone());
			collection.Add("Release\\6040_1_Sp_Stock.sql");
			collection.Add("Release\\6040_2a_SP_Stock_For_GRN1.sql");
			collection.Add("Release\\6040_2b_SP_Stock_For_GRN1.sql");
			collection.Add("Release\\6040_3a_SP_Stock_for_PhysicalAudit.sql");
			collection.Add("Release\\6040_3b_SP_Stock_for_PhysicalAudit.sql");
			if (flag)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6041()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog";
			Collection collection = new Collection();
			double num = 6041.0;
			bool flag = !(!frmLogin.IsPublisher() & frmLogin.IsReplicationDone());
			collection.Add("Release\\6041_1_Purchase Return Matrix_Security_Script.sql");
			collection.Add("Release\\6041_2_Pur_Ret_Matrix_MsgScript.sql");
			collection.Add("Release\\6041_3_frmPurchaseReturnMatrix.sql");
			collection.Add("Release\\6041_4_Fahad_CreditCard_ChangeAccHead.sql");
			collection.Add("Release\\6041_5_Fahad_CustomerBarcode_ConfigScript.sql");
			collection.Add("Release\\6041_6_Fahad_CustomerSKUCode_SecurityScript.sql");
			collection.Add("Release\\6041_7_Fahad_CustomerSKUCode_MsgScript.sql");
			collection.Add("Release\\6041_8_Fahad_CustomerSKUCode_LangScript.sql");
			collection.Add("Release\\6041_9_DefSizesFormTitlel.sql");
			collection.Add("Release\\6041_10_frmDefCombinitionFormTitle.sql");
			collection.Add("Release\\6041_11_AJabbar_LanlblCustSearch.sql");
			if (flag)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
				funCopyReport("Purchase", "\\rptReturnMatrix.rpt", blnisNew: true);
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6042()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog";
			Collection collection = new Collection();
			double num = 6042.0;
			bool flag = !(!frmLogin.IsPublisher() & frmLogin.IsReplicationDone());
			collection.Add("Release\\6042_1_D29YearStartDateLangScript.sql");
			collection.Add("Release\\6042_2_Enable Etidable Rate On GRN.sql");
			collection.Add("Release\\6042_3_EnableWeightedAvgAddedInSystemConfiguration.sql");
			collection.Add("Release\\6042_4a_TblTempPO_ArticlePF_Modified.sql");
			collection.Add("Release\\6042_4b_TblTempPO_ArticlePF_Modified.sql");
			if (flag)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
				funCopyReport("Purchase", "\\crptPurchase.rpt", blnisNew: true);
				funCopyReport("Purchase", "\\crptPurchaseOrderNew.rpt", blnisNew: true);
				funCopyReport("Purchase", "\\crptPurchaseOrder.rpt", blnisNew: true);
				funCopyReport("Inventory Reports", "\\crptStrSS16.rpt", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoice3Inch.rdlc", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoiceA4.rdlc", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoice5Inch.rdlc", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoice3InchNP.rdlc", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoiceA4NP.rdlc", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoice5InchNP.rdlc", blnisNew: true);
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6043()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog";
			Collection collection = new Collection();
			double num = 6043.0;
			bool flag = !(!frmLogin.IsPublisher() & frmLogin.IsReplicationDone());
			collection.Add("Release\\6043_1_frmGLAccConfig_Security.sql");
			collection.Add("Release\\6043_2_frmGLAccConfig_Lang.sql");
			collection.Add("Release\\6043_3_ShopMessagesPlacedUnderUtilities_Script.sql");
			collection.Add("Release\\6043_4_STR Process_Button_Security.sql");
			collection.Add("Release\\6043_5_frmGRN_BarcodeTemplateLabel.sql");
			collection.Add("Release\\6043_6_frmProductBarcodes_BarcodeTemplateLable.sql");
			collection.Add("Release\\6043_7_ShopDeviceConfig_SecurityScript.sql");
			collection.Add("Release\\6043_8_ShopDeviceConfig_LangScript.sql");
			collection.Add("Release\\6043_11__AltertblComputerList_PortInfo.sql");
			collection.Add("Release\\6043_12_AltertblComputerList_PortInfo_NonRepl.sql");
			collection.Add("Release\\6043_10_ShopDeviceConfig_MsgScript.sql");
			if (flag)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
				funCopyReport("Account Reports", "\\RptCustomerReport.rpt", blnisNew: true);
				funCopyReport("Account Reports", "\\RptVendorLedger.rpt", blnisNew: true);
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6044()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog";
			Collection collection = new Collection();
			double num = 6044.0;
			bool flag = !(!frmLogin.IsPublisher() & frmLogin.IsReplicationDone());
			collection.Add("Release\\6044_1_sqlTempSelection.sql");
			collection.Add("Release\\6044_2_sqlLang_BulkCardGen.sql");
			collection.Add("Release\\6044_3_sqlLang_CustomerTitle.sql");
			collection.Add("Release\\6044_4_sqlLang_MnuCustomer.sql");
			collection.Add("Release\\6044_5_sqlLang_msgBulkMember.sql");
			collection.Add("Release\\6044_6_LngMsgScript_MemberMailinglbl.sql");
			collection.Add("Release\\6044_7_AlterSP_Membershipletter_New.sql");
			collection.Add("Release\\6044_8_spMembershipMailinglbl.sql");
			collection.Add("Release\\6044_9_AddRCMSKey_Block_Negative_Inventory_Sale.sql");
			collection.Add("Release\\6044_10_SalesAndReturn_SearchInvoice_SecurityScript.sql");
			collection.Add("Release\\6044_11_GLAccpountMappingLangScript.sql");
			collection.Add("Release\\6044_12_NonPaymentTillLangScript.sql");
			collection.Add("Release\\6044_13_NonPaymentTillLangScript2.sql");
			collection.Add("Release\\6044_14_STR_RecvDate.sql");
			collection.Add("Release\\6044_15_TmpLablesProductNameColumnLength250.sql");
			collection.Add("Release\\6044_16_SystemConfig_Flag.sql");
			collection.Add("Release\\6044_17_tblSalesLineItems_Alter_Table.sql");
			if (flag)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
				funCopyReport("Inventory Reports", "\\crptSt.rpt", blnisNew: true);
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6045()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog";
			Collection collection = new Collection();
			double num = 6045.0;
			bool flag = !(!frmLogin.IsPublisher() & frmLogin.IsReplicationDone());
			collection.Add("Release\\6045_1_NegitiveInventorySaleMsgScript.sql");
			collection.Add("Release\\6045_2__Alternate Barcode Script.sql");
			collection.Add("Release\\6045_3__STRProcess_Rpt_MsgScript.sql");
			collection.Add("Release\\6045_4__SystemConfig_LabelScript.sql");
			collection.Add("Release\\6045_5__AlterTblDefShops.sql");
			collection.Add("Release\\6045_6__LngSelectedBarCode.sql");
			collection.Add("Release\\6045_7_SpSalesInvoiceNew.sql");
			collection.Add("Release\\6045_8_frmSystemConfiguration.sql");
			collection.Add("Release\\6045_9__LngMsgScript_WelcomeScreen.sql");
			collection.Add("Release\\6045_10__WecomeScreen_ConfigurationKey.sql");
			collection.Add("Release\\6045_11_DefaultScanningMode@SystemConfig.sql");
			collection.Add("Release\\6045_12__SystemConfig.sql");
			if (flag)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
				funCopyReport("Inventory Reports", "\\crptStrSS16.rpt", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoice3Inch.rdlc", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoice5Inch.rdlc", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoiceA4.rdlc", blnisNew: true);
				funCopyReport("Purchase", "\\rptProductLabels5.rpt", blnisNew: true);
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6046()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog";
			Collection collection = new Collection();
			double num = 6046.0;
			bool flag = !(!frmLogin.IsPublisher() & frmLogin.IsReplicationDone());
			collection.Add("Release\\6046_1_AlterFun_GetSaleOtherIncome.sql");
			collection.Add("Release\\6046_2_Shop_MsgReplication.sql");
			collection.Add("Release\\6046_3_Shop_NewButton.sql");
			collection.Add("Release\\6046_4_SystemConfigurationMissingUrdu.sql");
			collection.Add("Release\\6046_5_Translator_Script.sql");
			if (flag)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
				funCopyReport("Inventory Reports", "\\crptStrSS.rpt", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoice3Inch.rdlc", blnisNew: true);
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public static bool ChangeGLEncryption(ref string strMessageLog)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		checked
		{
			try
			{
				string commandText = "SELECT config_value FROM tblGlConfiguration WHERE config_name = 'IsEncryptionUpdated'";
				string left = Conversions.ToString(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null));
				if (Operators.CompareString(left, "True", TextCompare: false) == 0)
				{
					strMessageLog = "";
				}
				else
				{
					strMessageLog += "Changing encryption for GL IDs ...\r\n";
					commandText = "SELECT * From tblGlConfiguration WHERE (config_name IN ('GL_ID', 'GL_ID1', 'GL_ID2'))";
					DataTable dataTable = new DataTable();
					dataTable = new DAL.DALReports().GetDataTable(commandText, sqlTransaction);
					string text = global::Utility.Utility.DecryptWithALP(dataTable.Rows[0]["config_value"].ToString());
					string text2 = global::Utility.Utility.DecryptWithALP(dataTable.Rows[1]["config_value"].ToString());
					string text3 = global::Utility.Utility.DecryptWithALP(dataTable.Rows[2]["config_value"].ToString());
					long RecrodAffected;
					int num = default(int);
					if (Operators.CompareString(text, "", TextCompare: false) != 0)
					{
						text = global::Utility.Utility.SymmetricEncryption.Encrypt(text, "f");
						commandText = "UPDATE tblGlConfiguration SET  config_value = '" + text + "' WHERE config_name = 'GL_ID'";
						string commandText2 = commandText;
						RecrodAffected = num;
						SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected);
						num = (int)RecrodAffected;
						if (num > 0)
						{
							strMessageLog += "GL_ID updated successfully\r\n";
						}
						else
						{
							strMessageLog += "Configuration value not found\r\n";
						}
					}
					if (Operators.CompareString(text2, "", TextCompare: false) != 0)
					{
						text2 = global::Utility.Utility.SymmetricEncryption.Encrypt(text2, "f");
						commandText = "UPDATE tblGlConfiguration SET  config_value = '" + text2 + "' WHERE config_name = 'GL_ID1'";
						string commandText3 = commandText;
						RecrodAffected = num;
						SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText3, null, ref RecrodAffected);
						num = (int)RecrodAffected;
						if (num > 0)
						{
							strMessageLog += "GL_ID1 updated successfully\r\n";
						}
						else
						{
							strMessageLog += "Configuration value not found\r\n";
						}
					}
					if (Operators.CompareString(text3, "", TextCompare: false) != 0)
					{
						text3 = global::Utility.Utility.SymmetricEncryption.Encrypt(text3, "f");
						commandText = "UPDATE tblGlConfiguration SET  config_value = '" + text3 + "' WHERE config_name = 'GL_ID2'";
						string commandText4 = commandText;
						RecrodAffected = num;
						SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText4, null, ref RecrodAffected);
						num = (int)RecrodAffected;
						if (num > 0)
						{
							strMessageLog += "GL_ID2 updated successfully\r\n";
						}
						else
						{
							strMessageLog += "Configuration value not found\r\n";
						}
					}
					strMessageLog += "Password encrytpion changed successfully\r\n";
					commandText = "INSERT INTO tblGlConfiguration (config_no, config_name, config_value)  VALUES (24,'IsEncryptionUpdated','True') ";
					string commandText5 = commandText;
					RecrodAffected = num;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText5, null, ref RecrodAffected);
					num = (int)RecrodAffected;
					sqlTransaction.Commit();
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				sqlTransaction.Rollback();
				strMessageLog += "Conversion aborted.";
				throw ex2;
			}
			bool result = default(bool);
			return result;
		}
	}

	private static bool funUpdateVersion6050()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog";
			Collection collection = new Collection();
			double num = 6050.0;
			bool flag = !(!frmLogin.IsPublisher() & frmLogin.IsReplicationDone());
			collection.Add("Release\\6050_1_gmsgCompanySelection.sql");
			collection.Add("Release\\6050_2__msgIntValidation.sql");
			collection.Add("Release\\6050_3__PO_Product Purchase History_Security_Script.sql");
			collection.Add("Release\\6050_4_Product Purchase History_Security_Script.sql");
			collection.Add("Release\\6050_5_LanguageScript_SalesPersonRequire.sql");
			collection.Add("Release\\6050_6_SalesPersonRequire.sql");
			collection.Add("Release\\6050_7_D-30 Form Titel and Label_Script.sql");
			collection.Add("Release\\6050_8_D-30 Menu Script.sql");
			collection.Add("Release\\6050_9_D-31 Menu and Label_Script.sql");
			collection.Add("Release\\6050_10_ D-30 Inventory Ageing Report label Update Script.sql");
			collection.Add("Release\\6050_11_D-31 Ageing Report(Sale Based)  Menu,Title and Label Udated Script.sql");
			collection.Add("Release\\6050_12__D31 Language Security Script1.sql");
			collection.Add("Release\\6050_13__LanguageScript_New Message Enter Printer.sql");
			collection.Add("Release\\6050_14_D-31 Laguage_Script2.sql");
			collection.Add("Release\\6050_15__ New Message Sales Person Require.sql");
			collection.Add("Release\\6050_16_Translator_Script_1.sql");
			collection.Add("Release\\6050_17_Translator_Script.sql");
			if (flag)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoice3InchNP.rdlc", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoice5InchNP.rdlc", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoiceA4NP.rdlc", blnisNew: true);
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6051()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog";
			Collection scriptCollection = new Collection();
			double num = 6051.0;
			if (!(!frmLogin.IsPublisher() & frmLogin.IsReplicationDone()))
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile(Application.StartupPath.ToString(), scriptCollection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				scriptCollection = null;
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6052()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog";
			Collection collection = new Collection();
			double num = 6052.0;
			bool flag = !(!frmLogin.IsPublisher() & frmLogin.IsReplicationDone());
			collection.Add("Release\\6052_1_a_Drop_fnGetSalesOtherIncome.sql");
			collection.Add("Release\\6052_1_b_Create_fnGetSalesOtherIncome.sql");
			if (flag)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6060()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog";
			Collection collection = new Collection();
			double num = 6060.0;
			bool flag = !(!frmLogin.IsPublisher() & frmLogin.IsReplicationDone());
			collection.Add("Release\\6060_1_a_vewDeliveryChallan.sql");
			collection.Add("Release\\6060_1_b_vewDeliveryChallan.sql");
			collection.Add("Release\\6060_2_a_vewInvoiceDetails.sql");
			collection.Add("Release\\6060_2_b_vewInvoiceDetails.sql");
			collection.Add("Release\\6060_5_InvoiceReports.sql");
			collection.Add("Release\\6060_6_BlockAdjustment.sql");
			collection.Add("Release\\6060_7_WastageDeifinition.sql");
			collection.Add("Release\\6060_8_AutoBackupFormScheduling_SecurityScript.sql");
			collection.Add("Release\\6060_9_BackupTime2.sql");
			collection.Add("Release\\6060_10_BackupTime3.sql");
			collection.Add("Release\\6060_11_ReplicationInterval.sql");
			collection.Add("Release\\6060_12_SchemaMappingLabel.sql");
			collection.Add("Release\\6060_13_ReplicateShop_LoginMessage.sql");
			collection.Add("Release\\6060_14_frmShiftProduct_Security.sql");
			collection.Add("Release\\6060_15_LngfrmShiftProduct.sql");
			collection.Add("Release\\6060_16_gmsgShiftProduct_gstrMsgSureToSwitch_a.sql");
			collection.Add("Release\\6060_17_gmsgShiftProduct_gstrMsgSureToSwitch_b.sql");
			collection.Add("Release\\6060_18_gmsgShiftProduct_SameLineItm.sql");
			collection.Add("Release\\6060_19_gmsgShiftProduct_SelectPrducts.sql");
			collection.Add("Release\\6060_20_gmsgShiftProduct_SourceLItem.sql");
			collection.Add("Release\\6060_21_gmsgShiftProduct_TargetLItem.sql");
			collection.Add("Release\\6060_22_LngScript_MembershipCards.sql");
			collection.Add("Release\\6060_23_Security Script_frmAutoBackup.sql");
			collection.Add("Release\\6060_24_NPaymentTill.sql");
			collection.Add("Release\\6060_25_G-05_GridColum_Title Changed.sql");
			collection.Add("Release\\6060_26_Message For Invoice_Script.sql");
			collection.Add("Release\\6060_27_Add_SysConfig_Key.sql");
			collection.Add("Release\\6060_28_H06CustomerReceipts_Security_Script.sql");
			collection.Add("Release\\6060_29_H06CustomerReceipts_LanguageScript.sql");
			collection.Add("Release\\6060_30_Scriptforkhaadi(oldbarcodeflagmissing).sql");
			collection.Add("Release\\6060_31_Alter_Table_TempLabels_Script.sql");
			collection.Add("Release\\6060_32_H06CustomerReceiptsMenu_Script.sql");
			collection.Add("Release\\6060_33_Waseem_LangScript_ProductBasedPrice.sql");
			collection.Add("Release\\6060_34_Waseem_LostInTransit.sql");
			collection.Add("Release\\6060_35_ShopAuditReport_Lang Script.sql");
			collection.Add("Release\\6060_36_H06_Drop_Query.sql");
			collection.Add("Release\\6060_37_H06_CustomerReceipts_StoredProcedure.sql");
			collection.Add("Release\\6060_38_Alter_tblSalesNPTill.sql");
			collection.Add("Release\\6060_BackupTime1.sql");
			if (flag)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
				funCopyReport("Account Reports", "\\rptDaliySalesPositionReport.rpt", blnisNew: true);
				funCopyReport("Customer Reports", "\\rptCustomerReceivableReport.rpt", blnisNew: true);
				funCopyReport("Sales Reports", "\\rptChallanDelievery.rpt", blnisNew: true);
				funCopyReport("Sales Reports", "\\rptInvoiceDetail.rpt", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoice3InchWithPriceQty.rdlc", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoice3InchWithPriceQtyNP.rdlc", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoice5InchNPWithDisc.rdlc", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoice5InchWithDisc.rdlc", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoiceA4NPWithDisc.rdlc", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoiceA4WithDisc.rdlc", blnisNew: true);
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6061()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog";
			Collection collection = new Collection();
			double num = 6061.0;
			bool flag = !(!frmLogin.IsPublisher() & frmLogin.IsReplicationDone());
			collection.Add("Release\\6061_1_AlterDefShop_Replicated.sql");
			collection.Add("Release\\6061_2_AlterDefShop_NonReplicated.sql");
			collection.Add("Release\\6061_3_Alter_spMemberInfoShopWise.sql");
			collection.Add("Release\\6061_4_Alter_SPMemberShipCards.sql");
			collection.Add("Release\\6061_5_SP_Stock_MutliShop.sql");
			if (flag)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
				funCopyReport("Customer Reports", "\\rptMemberClublist.rpt", blnisNew: true);
				funCopyReport("Customer Reports", "\\rptMembershipCards.rpt", blnisNew: true);
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6062()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog";
			Collection collection = new Collection();
			double num = 6062.0;
			bool flag = !(!frmLogin.IsPublisher() & frmLogin.IsReplicationDone());
			collection.Add("Release\\6062_1_CR1209.sql");
			collection.Add("Release\\6062_2_CR 1209 Sale&ReturnCopies.sql");
			if (flag)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6063()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog";
			Collection collection = new Collection();
			double num = 6063.0;
			bool flag = !(!frmLogin.IsPublisher() & frmLogin.IsReplicationDone());
			collection.Add("Release\\6063_1_UpdateSale.sql");
			collection.Add("Release\\6063_2_CR1208.sql");
			collection.Add("Release\\6063_3_CR1208_nptillDeleteLoaded.sql");
			collection.Add("Release\\6063_4_CR1209.sql");
			collection.Add("Release\\6063_5_Drop_spMembershipLetters.sql");
			collection.Add("Release\\6063_6_spMembershipLetters.sql");
			collection.Add("Release\\6063_7_Update_tblmemberinfo_Script.sql");
			collection.Add("Release\\6063_8_MemberShip_NewColumnadd_Script.sql");
			collection.Add("Release\\6063_9_CR1209_nptillCopies.sql");
			collection.Add("Release\\6063_10_ChangeProductRetailPrice.sql");
			collection.Add("Release\\6063_11_CR1208_npTillSearchINvioce.sql");
			collection.Add("Release\\6063_12_spMembershipMailingLabel.sql");
			collection.Add("Release\\6063_13_spMembershipMailingLabel.sql");
			collection.Add("Release\\6063_14_Stock_MutliShop.sql");
			if (flag)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
				funCopyReport("Account Reports", "\\RptCustomerReport.rpt", blnisNew: true);
				funCopyReport("Customer Reports", "\\rptCustomerSalesReport.rpt", blnisNew: true);
				funCopyReport("Customer Reports", "\\rptMemberDiscountCoupons.rpt", blnisNew: true);
				funCopyReport("Customer Reports", "\\rptMemberLetters.rpt", blnisNew: true);
				funCopyReport("Purchase", "\\rpt60_sheet.rpt", blnisNew: true);
				funCopyReport("Customer Reports", "\\rptMembershipMailingLabel.rpt", blnisNew: true);
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6071()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog";
			Collection collection = new Collection();
			double num = 6071.0;
			bool flag = !(!frmLogin.IsPublisher() & frmLogin.IsReplicationDone());
			collection.Add("Release\\6070_1_POS_ShowSystemCashCheckBox.sql");
			collection.Add("Release\\6070_2_Lang_Script_NP_Till.sql");
			collection.Add("Release\\6070_3_Script_tblDefMemberTypes.sql");
			collection.Add("Release\\6070_4_Lang_Script_NP_Till.sql");
			collection.Add("Release\\6070_5_CR1331.sql");
			collection.Add("Release\\6070_6_CR1331.sql");
			collection.Add("Release\\6070_7_K01ShopSales Report_MenuScript.sql");
			collection.Add("Release\\6070_8_MenuScript_DateWiseCustomerReceipt.sql");
			collection.Add("Release\\6070_9_MenuScriptDateWiseSupplierPaymentReport.sql");
			collection.Add("Release\\6070_10_K05CurrentInventoryReport_MenuScript.sql");
			collection.Add("Release\\6070_11_02MenuScript_DailyPurchaseReport.sql");
			collection.Add("Release\\6070_12_D26LabelChangeingInGroupRights.sql");
			collection.Add("Release\\6070_13_Add_Flag_GRN_Security.sql");
			collection.Add("Release\\6070_14_Add_Key_SysConfig.sql");
			collection.Add("Release\\6070_15_PostedGRNs_Security Script.sql");
			collection.Add("Release\\6070_16_STR_AURO_DISPATCH KEY.sql");
			collection.Add("Release\\6070_17_Drop_sp_CustomerCashReceipt.sql");
			collection.Add("Release\\6070_17_STR_AUTO_DISPATCH Language Script.sql");
			collection.Add("Release\\6070_18_sp_CustomerCashReceipt.sql");
			collection.Add("Release\\6070_19_Customer Receipt Button Language Script.sql");
			collection.Add("Release\\6070_20_BlockAdjustmentSytemConfiguration.sql");
			collection.Add("Release\\6070_21_gMsgErrorScannedInvoice.sql");
			collection.Add("Release\\6070_22_1_Re Scaning.sql");
			collection.Add("Release\\6070_23_2_Re Scaning Default Rights.sql");
			collection.Add("Release\\6070_24_SystemConfiguration By Pass Collection At Replicated Shop Urdu Script.sql");
			collection.Add("Release\\6070_25_SystemConfiguration Saleperson Require Urdu Script.sql");
			collection.Add("Release\\6070_26_ystemConfiguration Block Adjustment Urdu Script.sql");
			collection.Add("Release\\6070_27_CR 1232_a_ SpPurchase_GRN.sql");
			collection.Add("Release\\6070_27_CR 1232_b_ SpPurchase_GRN.sql");
			collection.Add("Release\\6070_28_A-09 DateWiseCustomerReceipt_Secuirty_Script.sql");
			collection.Add("Release\\6070_29_LanguageScript_A-09 Date Wise Customer Receipt Report.sql");
			collection.Add("Release\\6070_30_A09DateWiseCustomerReceiptsMenu_Script.sql");
			collection.Add("Release\\6070_31_A-10 DateWiseSupplierPaymentReport_Secuirty_Script.sql");
			collection.Add("Release\\6070_32_ Language_Script_A-10 Date Wise Suppiler Paments Report.sql");
			collection.Add("Release\\6070_33_Menu_Script_A-10 Date Wise Supplier Payments Report.sql");
			collection.Add("Release\\6070_34_Spplier Payment Button Laguage Script.sql");
			collection.Add("Release\\6070_35_CR1245.sql");
			collection.Add("Release\\6070_36_Create Assebly Product Script.sql");
			collection.Add("Release\\6070_37_Dismantle Assembly Product.sql");
			collection.Add("Release\\6070_38_STRBeforeGeneration_MasterSTRLabel_Script.sql");
			collection.Add("Release\\6070_39_1_All POS.sql");
			collection.Add("Release\\6070_40_2_ All POS Default Rights.sql");
			collection.Add("Release\\6070_41_1_Allow Return.sql");
			collection.Add("Release\\6070_42_2_Allow Return Default Rights.sql");
			collection.Add("Release\\6070_43_gMsgReturnNotAllowed.sql");
			collection.Add("Release\\6070_44_A21.sql");
			collection.Add("Release\\6070_45_ReportFormattingScripts.sql");
			collection.Add("Release\\6070_45_Add_RCMS_Key.sql");
			collection.Add("Release\\6070_46_Lang_Script_frmSystemConfiguration.sql");
			collection.Add("Release\\6070_47_1_Lang_Script_Sales_Return.sql");
			collection.Add("Release\\6070_48_Update_Customer_Receipt_Grid_Caption_Script.sql");
			collection.Add("Release\\6070_49_gMsgInvAmtLessThanTotal.sql");
			collection.Add("Release\\6070_50_J-03Report_Security_Script.sql");
			collection.Add("Release\\6070_51_J-03Report_Language_Script.sql");
			collection.Add("Release\\6070_52_J-03Report_MenuScript.sql");
			collection.Add("Release\\6070_53_Lang_Script_Sales_Return.sql");
			collection.Add("Release\\6070_54_Lang_Script_frmDefShop.sql");
			collection.Add("Release\\6070_55_frmGRNPosting_LangScript.sql");
			collection.Add("Release\\6070_56_GRN_Post_Table.sql");
			collection.Add("Release\\6070_57_tblDefTouchGroupProduct.sql");
			collection.Add("Release\\6070_58_tblDefTouchGroups.sql");
			collection.Add("Release\\6070_59_TouchScreen_Security_Script.sql");
			collection.Add("Release\\6070_60_frmTouchProduct_LS.sql");
			collection.Add("Release\\6070_61_Add_Key_SysConfig.sql");
			if (flag)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
				funCopyReport("Account Reports", "\\rptDaliySalesPositionReport.rpt", blnisNew: true);
				funCopyReport("Account Reports", "\\rptDateWiseBankDepositReport.rpt", blnisNew: true);
				funCopyReport("Account Reports", "\\rptDateWiseCCBanksReport.rpt", blnisNew: true);
				funCopyReport("Customer Reports", "\\CustomerCashReceipt.rpt", blnisNew: true);
				funCopyReport("Customer Reports", "\\rptCustomerReceipt.rpt", blnisNew: true);
				funCopyReport("Inventory Reports", "\\crptStWithSKU.rpt", blnisNew: true);
				funCopyReport("Purchase", "\\rptDateWiseSupplierPayment.rpt", blnisNew: true);
				funCopyReport("Purchase", "\\rptgrnItemWiseReport.rpt", blnisNew: true);
				funCopyReport("Purchase", "\\rptgrnSummary.rpt", blnisNew: true);
				funCopyReport("Purchase", "\\rptSupplierPayment.rpt", blnisNew: true);
				funCopyReport("Sales Reports", "\\rptShopSaleReport.rpt", blnisNew: true);
				funCopyReport("Shop Activiites", "\\crptPosCashFlowClientReport.rpt", blnisNew: true);
				funCopyReport("Shop Activiites", "\\crptPosCashFlowSummaryReport.rpt", blnisNew: true);
				funCopyReport("Shop Activiites", "\\crptShiftInventoryDetails.rpt", blnisNew: true);
				funCopyReport("Stock Reports", "\\rptCurrentInventoryReport.rpt", blnisNew: true);
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6070()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog";
			Collection scriptCollection = new Collection();
			double num = 6070.0;
			if (!(!frmLogin.IsPublisher() & frmLogin.IsReplicationDone()))
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile(Application.StartupPath.ToString(), scriptCollection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				scriptCollection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6072()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog";
			Collection collection = new Collection();
			double num = 6072.0;
			bool flag = !(!frmLogin.IsPublisher() & frmLogin.IsReplicationDone());
			collection.Add("Release\\6072_1_HelpForKeysToolTip.sql");
			collection.Add("Release\\6072_2_QuickDefination.sql");
			if (flag)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6073()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog";
			Collection collection = new Collection();
			double num = 6073.0;
			bool flag = !(!frmLogin.IsPublisher() & frmLogin.IsReplicationDone());
			collection.Add("Release\\6073_1_TextChangedinH-3.sql");
			collection.Add("Release\\6073_2_DropSPMemberInfoShopWise.sql");
			collection.Add("Release\\6073_3_spMemberInfoShopWise.sql");
			collection.Add("Release\\6073_4_1327-B03.sql");
			collection.Add("Release\\6073_5_Rai@CR#1294-SP_Stock.sql");
			if (flag)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
				funCopyReport("Customer Reports", "\\rptMemberClublist.rpt", blnisNew: true);
				funCopyReport("Customer Reports", "\\rptMemberInfoShopWise.rpt", blnisNew: true);
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6074()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog";
			Collection collection = new Collection();
			double num = 6074.0;
			bool flag = !(!frmLogin.IsPublisher() & frmLogin.IsReplicationDone());
			collection.Add("Release\\6074_1_1403_AdvanceCancelButton.sql");
			collection.Add("Release\\6074_2_1403_AdvanceHelpButton.sql");
			collection.Add("Release\\6074_3_1403_Invert All.sql");
			collection.Add("Release\\6074_4_1403_ManageTemplate.sql");
			collection.Add("Release\\6074_5_1403_ManageTemplateText.sql");
			collection.Add("Release\\6074_6_1403_POLinear.sql");
			collection.Add("Release\\6074_7_1403_POMatrix.sql");
			collection.Add("Release\\6074_8_1403_ProductDefination.sql");
			collection.Add("Release\\6074_9_1403_ProductListControl.sql");
			collection.Add("Release\\6074_10_1403_ProductSelectionForm.sql");
			collection.Add("Release\\6074_11_1403_Purchase Return.sql");
			collection.Add("Release\\6074_12_1403_Reset All.sql");
			collection.Add("Release\\6074_13_1403_Search.sql");
			collection.Add("Release\\6074_14_1403_Select All.sql");
			collection.Add("Release\\6074_15_1407_CriteriaLoader.sql");
			collection.Add("Release\\6074_16_1407_POLandPOM.sql");
			collection.Add("Release\\6074_17_1407_ProductDefination.sql");
			collection.Add("Release\\6074_18_1407_PurchaseReturn.sql");
			collection.Add("Release\\6074_19_1407-POMatrix.sql");
			collection.Add("Release\\6074_20_187_PetroleumProductLineItem_SysConfiguration.sql");
			collection.Add("Release\\6074_22_frmMeterReport_SecurityScript.sql");
			collection.Add("Release\\6074_21_frmMeter_LanguageScript.sql");
			collection.Add("Release\\6074_23_c65InvoiceReports.sql");
			collection.Add("Release\\6074_24_Script_to change Assembly value.sql");
			collection.Add("Release\\6074_25_Script_DeleteUser.sql");
			collection.Add("Release\\6074_26_TouchScreen_Security_Script2.sql");
			collection.Add("Release\\6074_27_menuscriptTouchScreen.sql");
			collection.Add("Release\\6074_31_CR#1419_AlterationCtrlLangScript.sql");
			collection.Add("Release\\6074_33_1345_Partial Schema_Security_Script.sql");
			collection.Add("Release\\6074_32_1345_frmPartialSchema Lang Script.sql");
			collection.Add("Release\\6074_34_RCMSKey_LanguageScript_PetroleumProductLineItem.sql");
			collection.Add("Release\\6074_35_PetroleumProductLineItem_MenuScript.sql");
			if (flag)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6075()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog";
			Collection collection = new Collection();
			double num = 6075.0;
			bool flag = !(!frmLogin.IsPublisher() & frmLogin.IsReplicationDone());
			collection.Add("Release\\6075_1_T1_DataRangeLanguageScript_A22.sql");
			if (flag)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6076()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog";
			Collection scriptCollection = new Collection();
			double num = 6076.0;
			if (!(!frmLogin.IsPublisher() & frmLogin.IsReplicationDone()))
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile(Application.StartupPath.ToString(), scriptCollection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				scriptCollection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6080()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog";
			Collection collection = new Collection();
			double num = 6080.0;
			bool flag = !(!frmLogin.IsPublisher() & frmLogin.IsReplicationDone());
			collection.Add("Release\\6080_1_CR#1523_LangRefreshColl_Checkbox.sql");
			collection.Add("Release\\6080_2_1_Drop_SP_Stock_For_PhysicalAudit.sql");
			collection.Add("Release\\6080_3_2_Create_SP_Stock_For_PhysicalAudit.sql");
			collection.Add("Release\\6080_4_8_MultipleLineItemDisc_Drop_Function_Script.sql");
			collection.Add("Release\\6080_5_9_Function_MultipleLineitemDiscount.sql");
			collection.Add("Release\\6080_6_10_Multiplelineitemdiscount_Script.sql");
			collection.Add("Release\\6080_7_11_Multiplelineitemdiscount_Checkbox_LanguageScript.sql");
			collection.Add("Release\\6080_8_12_Message_Script.sql");
			collection.Add("Release\\6080_9_gstrMsgDefaultType_CustomerType.sql");
			collection.Add("Release\\6080_10_Credit_Limit_Security_Script_SalenReturn.sql");
			collection.Add("Release\\6080_11_Invoice_Credit_Limit_Enforce_Message.sql");
			collection.Add("Release\\6080_12_EditableGRN(1).sql");
			collection.Add("Release\\6080_13_EditableGRN(2).sql");
			collection.Add("Release\\6080_14_EditablePO(1).sql");
			collection.Add("Release\\6080_15_EditabePO(2).sql");
			collection.Add("Release\\6080_16_EditableGRNM(1).sql");
			collection.Add("Release\\6080_17_EditableGRNM(2).sql");
			collection.Add("Release\\6080_18_EditablePOM(1).sql");
			collection.Add("Release\\6080_18_EditablePOM(2).sql");
			collection.Add("Release\\6080_19_1390_HideAmountOnSearch.sql");
			collection.Add("Release\\6080_20_ReplicationReport_SecurityScript_1.sql");
			collection.Add("Release\\6080_21_ReplicationReport_LangScript_2.sql");
			collection.Add("Release\\6080_22_Add_Key_SysConfig.sql");
			collection.Add("Release\\6080_23_1346_Language Script.sql");
			collection.Add("Release\\6080_24_Msg_WarnCostSales.sql");
			collection.Add("Release\\6080_25_Security Script for Cost Restriction.sql");
			collection.Add("Release\\6080_26_Lang_Script_SC_Restrict_Cost.sql");
			collection.Add("Release\\6080_27_gMsgRestrictCostTotal.sql");
			collection.Add("Release\\6080_28_gMsgRestrictCostSingle.sql");
			collection.Add("Release\\6080_29_Add RCMS Key.sql");
			collection.Add("Release\\6080_30_frmSaleAndReturn_Lang.sql");
			collection.Add("Release\\6080_29_Add RCMS Key.sql");
			collection.Add("Release\\6080_30_frmSaleAndReturn_Lang.sql");
			collection.Add("Release\\6080_31_ReplicationReport_MenuItem.sql");
			if (flag)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6081()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog";
			Collection scriptCollection = new Collection();
			double num = 6081.0;
			if (!(!frmLogin.IsPublisher() & frmLogin.IsReplicationDone()))
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile(Application.StartupPath.ToString(), scriptCollection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				scriptCollection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6082()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog";
			Collection collection = new Collection();
			double num = 6082.0;
			bool flag = !(!frmLogin.IsPublisher() & frmLogin.IsReplicationDone());
			collection.Add("Release\\6082_1_Atiq_Licence_Script.sql");
			collection.Add("Release\\6082_2_Atiq_attributeSelecion.sql");
			collection.Add("Release\\6082_3_Atiq_GRNPosting.sql");
			collection.Add("Release\\6082_4_Atiq_Change_view_SAR.sql");
			collection.Add("Release\\6082_5_Atiq_Change_view_NPT.sql");
			collection.Add("Release\\6082_6_Atiq_STR Auto Dispach.sql");
			collection.Add("Release\\6082_7_Atiq_EnableTouchScreenView.sql");
			collection.Add("Release\\6082_8_Qasim_Alter_tblDefProduct_Table(Purchase_Con_Factor)_Column.sql");
			collection.Add("Release\\6082_9_AlterspMemberInfoShopWise.sql");
			collection.Add("Release\\6082_10_E-02_Report_SecurityScript_and_FormLabel_Updated.sql");
			collection.Add("Release\\6082_11_J-02_Report_Security_and_Label_UpdateScript.sql");
			collection.Add("Release\\6082_12_Assembly_Product_Qtyvalidation_Script.sql");
			collection.Add("Release\\6082_13_fromvalidation_LabelUpdateScript.sql");
			collection.Add("Release\\6082_14_CR#1224_spMembershipCards.sql");
			collection.Add("Release\\6082_15_GrnMatrix_Chkbox_added_LanguageScript.sql");
			collection.Add("Release\\6082_16_chkbox_added_LanguageScrip.sql");
			collection.Add("Release\\6082_17_DisallowDispatchQtyFlag_SeurityScript.sql");
			collection.Add("Release\\6082_18_185_SaleMessage_SysConfiguration.sql");
			collection.Add("Release\\6082_19_186_HONumber_SysConfiguration.sql");
			collection.Add("Release\\6082_20_trgInsertingSMS_1.sql");
			collection.Add("Release\\6082_21_trgInsertingSMS_2.sql");
			collection.Add("Release\\6082_22_Add RCMS Key TouchPad.sql");
			collection.Add("Release\\6082_23_frmSystemConfiguration.sql");
			collection.Add("Release\\6082_24_vw_tmpDuplicates_Drop.sql");
			collection.Add("Release\\6082_25_vw_tmpDuplicates.sql");
			collection.Add("Release\\6082_26_3_frmDuplicateProducts.sql");
			collection.Add("Release\\6082_27_frmDuplicateProducts_lang_script.sql");
			collection.Add("Release\\6082_28_spCustomerSaleSummary1.sql");
			collection.Add("Release\\6082_29_spCustomerSaleSummary2.sql");
			collection.Add("Release\\6082_30_NewLanguageScripts.sql");
			if (flag)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
				funCopyReport("Customer Reports", "\\RptCustomerOrder.rpt", blnisNew: true);
				funCopyReport("Customer Reports", "\\rptCustomerSaleSummary.rpt", blnisNew: true);
				funCopyReport("Shop Activiites", "\\crptPosCashFlowSummaryReport.rpt", blnisNew: true);
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6083()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog";
			Collection collection = new Collection();
			double num = 6083.0;
			bool flag = !(!frmLogin.IsPublisher() & frmLogin.IsReplicationDone());
			collection.Add("Release\\6083_1_CR#1547_Dropspstockforgmroi.sql");
			collection.Add("Release\\6083_2_CR#1547_Createspstockforgmroi.sql");
			collection.Add("Release\\6083_3_CR#1547_AlterSP_Stock_for_GRN1.sql");
			collection.Add("Release\\6083_4_CR#1547_AlterSP_Stock_for_GRN.sql");
			collection.Add("Release\\6083_5_CR#1547_Alter_SPGet_ItemClosingBalance_MultipleShops.sql");
			collection.Add("Release\\6083_6_CR#1547_Alter_SP_Stock_for_PhysicalAudit.sql");
			collection.Add("Release\\6083_7_B05_SecurityScript_1.sql");
			collection.Add("Release\\6083_8_B05_LanguageScript_2.sql");
			collection.Add("Release\\6083_9_B05_MenuScript_3.sql");
			collection.Add("Release\\6083_10_tmpFutureDateTransactions_B05_TempTable_4a.sql");
			collection.Add("Release\\6083_11_tmpFutureDateTransactions_B05_TempTable_4b.sql");
			collection.Add("Release\\6083_12_spFutureDateTransactions_b05_5a.sql");
			collection.Add("Release\\6083_13_spFutureDateTransactions_b05_5b.sql");
			collection.Add("Release\\6083_14_FranchiseReport_SecurityScript_1.sql");
			collection.Add("Release\\6083_15_FranchiseReport_LanguageScript_2.sql");
			collection.Add("Release\\6083_16_FranchiseReport_MenuScript.sql");
			collection.Add("Release\\6083_17_SP_Stock.sql");
			collection.Add("Release\\6083_18_CR#1592_gstrMsg_ExitApp.sql.sql");
			collection.Add("Release\\6083_19_MissingUrdurScripts.sql");
			collection.Add("Release\\6083_20_CR#1555_LangMsg_Discount.sql");
			collection.Add("Release\\6083_21_GMROI_Security_Script.sql");
			collection.Add("Release\\6083_22_CR#22_DropSPStockForGMROI_a.sql");
			collection.Add("Release\\6083_22_SpStockForGMROI.sql");
			collection.Add("Release\\6083_23_POS_BASEDLINEITEM_CHECKBOX_And_GridColumn_Language_Script.sql");
			collection.Add("Release\\6083_24_RCMS_KEY_POS_BASEDLINEITEMS.sql");
			collection.Add("Release\\6083_25_Allow Date Change.sql");
			collection.Add("Release\\6083_26_2_Allow Date Default Rights.sql");
			if (flag)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
				funCopyReport("Customer Reports", "\\rptCustomerSaleSummary.rpt", blnisNew: true);
				funCopyReport("Audit Reports", "\\FutureDateTransactionReport.rpt", blnisNew: true);
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6090()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog";
			Collection collection = new Collection();
			double num = 6090.0;
			bool flag = !(!frmLogin.IsPublisher() & frmLogin.IsReplicationDone());
			collection.Add("Release\\6090_1_Qm_C41_StockCheckbox_LanguageScript.sql");
			collection.Add("Release\\6090_2_Qm_gMessageStockChk.sql");
			collection.Add("Release\\6090_3_Qa_SP_Get_ItemClosingBalance_MultipleShops.sql");
			collection.Add("Release\\6090_4_SP_Get_ItemClosingBalance_MultipleShops.sql");
			collection.Add("Release\\6090_5_H_Create_tblAdvanceOrder.sql");
			collection.Add("Release\\6090_5b_H_Create_tblAdvanceOrderDetail.sql");
			collection.Add("Release\\6090_6_H_AdvanceOrder_Drop_spAdvanceOrder.sql");
			collection.Add("Release\\6090_7_H_AdvanceOrder_spAdvanceOrder.sql");
			collection.Add("Release\\6090_8_H_Create_Table_tblDispatchOrder.sql");
			collection.Add("Release\\6090_9_H_Create_Table_tblDispatchOrderDetail.sql");
			collection.Add("Release\\6090_10_H_DispatchAdvanceOrder_Drop_spDispatchOrder.sql");
			collection.Add("Release\\6090_11_H_DispatchAdvanceOrder_spDispatchOrder.sql");
			collection.Add("Release\\6090_12_H_AdvanceOrdering_Security_Script.sql");
			collection.Add("Release\\6090_13_H_AdvanceOrdering_Menu_Script.sql");
			collection.Add("Release\\6090_14_H_AdvanceOrdering_Language_Script.sql");
			collection.Add("Release\\6090_15_H_Advanceordering_Message.sql");
			collection.Add("Release\\6090_16_H_DispatchAdvanceOrder_Security_Script.sql");
			collection.Add("Release\\6090_17_H_DispatchAdvanceOrder_Menu_Script.sql");
			collection.Add("Release\\6090_18_H_DispatchAdvanceOrder_Language_Script.sql");
			collection.Add("Release\\6090_19_H_DispatchAdvanceorder_Message.sql");
			collection.Add("Release\\6090_20_H_ProdcutTransferToShop_Security_Script.sql");
			collection.Add("Release\\6090_21_H_TransferProductToShop_Menu_Script.sql");
			collection.Add("Release\\6090_22_H_TransferProductToShop_LangScript.sql");
			collection.Add("Release\\6090_23_H_ShopOpenningBalance_Security_Script.sql");
			collection.Add("Release\\6090_24_H_ShopOpenningBalnace_Menu_Script.sql");
			collection.Add("Release\\6090_25_H_D-11 Block Products_Security_Script.sql");
			collection.Add("Release\\6090_26_H_D-11 Block Proudcts_Menu_Script.sql");
			collection.Add("Release\\6090_27_H_D-11 Block Proudcts_Language_Script.sql");
			collection.Add("Release\\6090_28_H_ShopOpenningBalance_Lang_Script.sql");
			collection.Add("Release\\6090_29_RA_1593_OpeningSupplierKey.sql");
			collection.Add("Release\\6090_30_RA_1593_OpeningSupplierKey.sql");
			collection.Add("Release\\6090_31_R@_frmSystemConfiguration_LangScript.sql");
			collection.Add("Release\\6090_32_R@_Add RCMS Key.sql");
			collection.Add("Release\\6090_33_TQ_trgForSMS_1.sql");
			collection.Add("Release\\6090_34_TQ_trgForSMS_2.sql");
			collection.Add("Release\\6090_35_TQ_EmailArticleMovementReport.sql");
			collection.Add("Release\\6090_36_TQ_ShowLogoOnInvoice_SystemConfiguration.sql");
			collection.Add("Release\\6090_37_TQ_spSalesInvoiceNew_1.sql");
			collection.Add("Release\\6090_38_TQ_spSalesInvoiceNew_2.sql");
			collection.Add("Release\\6090_39_TQ_HideStockInHelpWndow.sql");
			collection.Add("Release\\6090_40_CR1641HD_NonRep_tblSalesLineItems_AddCol_produtct_batch_no.sql");
			collection.Add("Release\\6090_41_CR1641HD_Rep_tblSalesLineItems_AddCol_produtct_batch_no.sql");
			collection.Add("Release\\6090_42_CR1641HD_tblSalesLineItemsHolding_AddCol_produtct_batch_no.sql");
			collection.Add("Release\\6090_43_CR#1570_RA_Product Sale Purchase History_Security_Script.sql");
			collection.Add("Release\\6090_44_TQ_UpdateColumn_RestrictPOSCustomerEntry.sql");
			collection.Add("Release\\6090_45_R_Tool_Tip_frmSaleAndReturn.sql");
			collection.Add("Release\\6090_46_Q_gMsgProductNotFoundOnSales.sql");
			collection.Add("Release\\6090_47_R_button_caption_frmSaleAndReturn.sql");
			collection.Add("Release\\6090_48_R_message_script.sql");
			collection.Add("Release\\6090_49_R_2_Add RCMS Key.sql");
			collection.Add("Release\\6090_50_H_CR1652_Add_RCMSKey_EnableBatchOnSale.sql");
			collection.Add("Release\\6090_51_H_CR1652_ConfigBatchNoCheckBox_Lang_Script.sql");
			collection.Add("Release\\6090_52_CR1641HD_NonRep_tblSalesLineItems_AddCol_produtct_batch_no.sql");
			collection.Add("Release\\6090_53_CR1641HD_Rep_tblSalesLineItems_AddCol_produtct_batch_no.sql");
			collection.Add("Release\\6090_54_CR1641HD_tblSalesLineItemsHolding_AddCol_produtct_batch_no.sql");
			collection.Add("Release\\6090_55_Qm_NonRep_tblSalesLineItemsNPTill_AddCol_produtct_batch_no.sql");
			collection.Add("Release\\6090_56_TQ_UpdateColumn_RestrictPOSCustomerEntry.sql");
			collection.Add("Release\\6090_57_TQ_gMsgCustomrCodeAlreadyExists.sql");
			collection.Add("Release\\6090_58_W_1578_CustomerLoader_LangScript.sql");
			collection.Add("Release\\6090_59_W_CustomerLoader_DropConstraints.sql");
			collection.Add("Release\\6090_60_W_CustomerLoader_SecurityScript2.sql");
			collection.Add("Release\\6090_61_W_SpSalesInvoiceNew_Drop.sql");
			collection.Add("Release\\6090_62_W_SPSalesInvoiceNew-Create.sql");
			collection.Add("Release\\6090_63_W_1679_SystemConfig_langScript.sql");
			if (flag)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoice3Inch.rdlc", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoice3InchWithPriceQty.rdlc", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoice5Inch.rdlc", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoice5InchWithDisc.rdlc", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoiceA4.rdlc", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoiceA4WithDisc.rdlc", blnisNew: true);
				funCopyReport("Shop Activiites", "\\crptAdvanceOrder.rpt", blnisNew: true);
				funCopyReport("Shop Activiites", "\\crptDispatchOrder.rpt", blnisNew: true);
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6091()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog";
			Collection collection = new Collection();
			double num = 6091.0;
			bool flag = !(!frmLogin.IsPublisher() & frmLogin.IsReplicationDone());
			collection.Add("Release\\6091_1_Q_LanguageScript_ofButto_MoveInvoicetocustom.sql");
			collection.Add("Release\\6091_2_Q_gMsgMoveInvoicetoCustome_Script.sql");
			collection.Add("Release\\6091_3_Q_gMessageReportSelection.sql");
			collection.Add("Release\\6091_4_Q_gMsgPrinterInstall.sql");
			collection.Add("Release\\6091_5_1648_W_ByPassLangScript.sql");
			collection.Add("Release\\6091_6_W_1650_ReportsTitles.sql");
			collection.Add("Release\\6091_7_AJ_1682_TblShopOrderAlteration_TechDet.sql");
			collection.Add("Release\\6091_8_AJ_1683_NonRep_tblDefProductAssembly_Qty.sql");
			if (flag)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6092()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog";
			Collection collection = new Collection();
			double num = 6092.0;
			bool flag = !(!frmLogin.IsPublisher() & frmLogin.IsReplicationDone());
			collection.Add("Release\\6092_1_RA_1570_OnlineRegistrationKey.sql");
			collection.Add("Release\\6092_2_AJ_HD_tblSalesLineItemsHolding_AddCol_produtct_batch_no.sql");
			collection.Add("Release\\6092_3_AJ_Qm_NonRep_tblSalesLineItemsNPTill_AddCol_produtct_batch_no.sql");
			collection.Add("Release\\6092_4_H_1672_Message Script.sql");
			if (flag)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
				funCopyImages("Images", "\\grid_Setting_Saved.jpg", blnisNew: true);
				funCopyReport("Images", "\\save_grid_Setting.jpg", blnisNew: true);
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6093()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog";
			Collection collection = new Collection();
			double num = 6093.0;
			bool flag = !(!frmLogin.IsPublisher() & frmLogin.IsReplicationDone());
			collection.Add("Release\\6093_1_H_1709_Customer Profitability Report_Security_Script.sql");
			collection.Add("Release\\6093_2_H_1709_Customer Profitability Report_Menu_Script.sql");
			collection.Add("Release\\6093_3_H_1709_Customer Profitability Report_Language_Script.sql");
			collection.Add("Release\\6093_4_Q_B06_ReportSercurity_Script.sql");
			collection.Add("Release\\6093_5_Q_B06_Report_LanguageScript.sql");
			collection.Add("Release\\6093_6_Q_B06ToolStripMenuItem_Script.sql");
			collection.Add("Release\\6093_7_Q_Enable_AutoupdateAssembly_CostPrice_CheckBox_LanguageScript.sql");
			collection.Add("Release\\6093_8_Q_AutoAssembly_Security_Script.sql");
			collection.Add("Release\\6093_9_Q_Menu_AutoAssemblyCreationToolStripMenuItem_Script.sql");
			collection.Add("Release\\6093_10_Q_AutoAssemblyCreation_LanguageScript.sql");
			collection.Add("Release\\6093_11_Q_LockButton_Toolotip_Script_For_NonPaymentTill.sql");
			collection.Add("Release\\6093_12_Q_LockButton_ToolTip_For_Salenreturn.sql");
			collection.Add("Release\\6093_13_Q_NonPaymentTill_Btnlastinvoice_Tooltipscript.sql");
			collection.Add("Release\\6093_14_Q_DefultSaleUnit_RCMS_KEY_Script.sql");
			collection.Add("Release\\6093_15_T_1633_gMsgConverstionFactor.sql");
			collection.Add("Release\\6093_16_T_1657_GridFormatting_Tooltips.sql");
			collection.Add("Release\\6093_17_T_1708_InsDiscType.sql");
			collection.Add("Release\\6093_18_T_1708_UpdDiscType.sql");
			collection.Add("Release\\6093_19_T_1708_updLangScript.sql");
			collection.Add("Release\\6093_20_T_1771_gstrMsgReceiptsExist.sql");
			collection.Add("Release\\6093_21_T_1743_gMsgUpdatePOValidation.sql");
			collection.Add("Release\\6093_22_RA_LicenseExpiryDate_RCMS key.sql");
			collection.Add("Release\\6093_24_H_1788_Product_Lang_Script.sql");
			collection.Add("Release\\6093_25_H_1778_PurchaseOrder_Message.sql");
			collection.Add("Release\\6093_28_H_1315_Message_Script.sql");
			if (flag)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
				funCopydLL("LsUserControls.dll", "LsUserControls.dll");
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static void WritePathInRegistry()
	{
		string empty = string.Empty;
		object obj = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Lumensoft\\", writable: true);
		if (obj == null)
		{
			RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\", writable: true);
			RegistryKey registryKey2 = registryKey.CreateSubKey("Lumensoft\\");
			registryKey2.SetValue("Candela Path", Application.StartupPath.ToString());
		}
	}

	private static bool funCopyImages(string strFolderName, string strFileName, bool blnisNew = false)
	{
		bool result = default(bool);
		try
		{
			string text = ((Operators.CompareString(Strings.Right(Application.StartupPath, 1), "\\", TextCompare: false) != 0) ? (Application.StartupPath + "\\") : Application.StartupPath);
			if (!Directory.Exists(text + strFolderName))
			{
				Directory.CreateDirectory(text + strFolderName);
			}
			string text2 = text + "Release\\" + strFolderName + strFileName;
			string text3 = text + strFolderName + strFileName;
			if (File.Exists(text2))
			{
				if (File.Exists(text3))
				{
					result = true;
				}
				else
				{
					File.Copy(text2, text3, overwrite: true);
					result = true;
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			result = false;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funCopydLL(string strFileName, string strFile)
	{
		bool result = default(bool);
		try
		{
			string text = ((Operators.CompareString(Strings.Right(Application.StartupPath, 1), "\\", TextCompare: false) != 0) ? (Application.StartupPath + "\\") : Application.StartupPath);
			string text2 = text + "Release\\" + strFileName;
			string text3 = text + strFile;
			if (File.Exists(text2))
			{
				if (File.Exists(text3))
				{
					File.Delete(text3);
				}
				File.Copy(text2, text3, overwrite: true);
				result = true;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			result = false;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6094()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog";
			Collection collection = new Collection();
			double num = 6094.0;
			bool flag = !(!frmLogin.IsPublisher() & frmLogin.IsReplicationDone());
			collection.Add("Release\\6093_26_W_1697_ReorderforNonReplicated.sql");
			if (flag)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
				funCopydLL("LsUserControls.dll", "LsUserControls.dll");
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6095()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog";
			Collection collection = new Collection();
			double num = 6095.0;
			bool flag = !(!frmLogin.IsPublisher() & frmLogin.IsReplicationDone());
			collection.Add("Release\\6095_1_RA_1630_Str_By_Sales_Security_Script.sql");
			collection.Add("Release\\6095_2_Q_1770_Button_Export_Updated_ToolTip_Script.sql");
			collection.Add("Release\\6095_3_Q_1781_SalenReturn_SearchInvoice_Tooltip_Update_Script.sql");
			collection.Add("Release\\6095_4_R_1801_Translator_Script.sql");
			collection.Add("Release\\6095_5_T_1816_GridMessages.sql");
			if (flag)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6096()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog";
			Collection collection = new Collection();
			double num = 6096.0;
			WritePathInRegistry();
			bool flag = !(!frmLogin.IsPublisher() & frmLogin.IsReplicationDone());
			collection.Add("Release\\6096_1_RA_1669_Purchase Detail Rport_Security_Script.sql");
			collection.Add("Release\\6096_2_H_1674_D-12 STR Detail Report_Security_Script.sql");
			collection.Add("Release\\6096_3_H_1674_D-12 STR Detail Report_Language_Script.sql");
			collection.Add("Release\\6096_4_H_1674_D-12 STR Detail Report_Menu_Script.sql");
			collection.Add("Release\\6096_5_H_1674_D-12 STR Detail Report_Message_Script.sql");
			collection.Add("Release\\6096_6_Q_1766_PO_DesAddress_Language_Script.sql");
			collection.Add("Release\\6096_7_Q_1773_SystemConfig_Language_Script_Changed.sql");
			collection.Add("Release\\6096_8_Q_1779_System_Config_Language_Sript.sql");
			collection.Add("Release\\6096_9_H_1819_Product_Lang_Script.sql");
			if (flag)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
				funCopyReport("Purchase", "\\crptPurchase.rpt", blnisNew: true);
				funCopyReport("Shop Activiites", "\\crptAdvanceOrder.rpt", blnisNew: true);
				funCopyReport("Shop Activiites", "\\crptDispatchOrder.rpt", blnisNew: true);
				funCopydLL("LSUserControl\\6096\\LsUserControls.dll", "LsUserControls.dll");
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6098()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog";
			Collection collection = new Collection();
			double num = 6098.0;
			bool flag = !(!frmLogin.IsPublisher() & frmLogin.IsReplicationDone());
			collection.Add("Release\\6098_1_H_1884_Drop_spGetUpperExpiryItem.sql");
			collection.Add("Release\\6098_2_H_1884_Create_spGetUpperExpiryItem.sql");
			collection.Add("Release\\6098_3_N_1936_C31_DayWiseSalesReport.sql");
			collection.Add("Release\\6098_4_N_1937_frmArticleMovementReportMultipleShop.sql");
			collection.Add("Release\\6098_5_N_1934_gMsgAcSeletion_ShopForm.sql");
			collection.Add("Release\\6098_6_N_1934_gMsgCntUpdShopInv.sql");
			collection.Add("Release\\6098_7_N_1934_gMsgConverstionFactor.sql");
			collection.Add("Release\\6098_8_N_1934_gMsgDeleteComments.sql");
			collection.Add("Release\\6098_9_N_1934_gMsgDeleteConfirm_PrdForm.sql");
			collection.Add("Release\\6098_10_N_1934_gMsgEmployeeSelection.sql");
			collection.Add("Release\\6098_11_N_1934_gMsgEnterLogicalShop.sql");
			collection.Add("Release\\6098_12_N_1934_gMsgMemberBlockUnblockComp.sql");
			collection.Add("Release\\6098_13_N_1934_gMsgMemberCardGenerated.sql");
			collection.Add("Release\\6098_14_N_1934_gMsgNoDataToSave.sql");
			collection.Add("Release\\6098_15_N_1934_gMsgNoMemberSelected.sql");
			collection.Add("Release\\6098_16_N_1934_gMsgOverlapingRange.sql");
			collection.Add("Release\\6098_17_N_1934_gMsgPhAuditReindex.sql");
			collection.Add("Release\\6098_18_N_1934_gMsgPOProductZeroQty.sql");
			collection.Add("Release\\6098_19_N_1934_gMsgPrdAlreadyExistsGRN.sql");
			collection.Add("Release\\6098_20_N_1934_gMsgProductCombValidation.sql");
			collection.Add("Release\\6098_21_N_1934_gMsgProductNotFoundOnSales.sql");
			collection.Add("Release\\6098_22_N_1934_gMsgQtyMustLessEqlToWarehouse.sql");
			collection.Add("Release\\6098_23_N_1934_gMsgSelectMemberForPrinting.sql");
			collection.Add("Release\\6098_24_N_1934_gMsgShopClosingDateValidation.sql");
			collection.Add("Release\\6098_25_N_1934_gMsgSTRDispAtleaseOneQty.sql");
			collection.Add("Release\\6098_26_N_1934_gMsgToDateLessEqlFromDate.sql");
			collection.Add("Release\\6098_27_N_1934_gstrMsgPortValidation.sql");
			collection.Add("Release\\6098_28_N_1934_CodeAlreadyExists.sql");
			collection.Add("Release\\6098_29_N_1934_MsgDuplicateUserID.sql");
			collection.Add("Release\\6098_30_N_1935_B01ToolStripMenuItem.sql");
			collection.Add("Release\\6098_31_N_1935_CSalesReportsToolStripMenuItem.sql");
			collection.Add("Release\\6098_32_N_1935_D30InventoryAgeingReportToolStripMenuItem.sql");
			collection.Add("Release\\6098_33_N_1935_D31InentoryToolStripMenuItem.sql");
			collection.Add("Release\\6098_34_N_1935_mnuChangeProductNo.sql");
			collection.Add("Release\\6098_35_N_1935_mnuD06ShopBasedOrderPointReport.sql");
			collection.Add("Release\\6098_36_N_1935_AuditReportsToolStripMenuItem.sql");
			collection.Add("Release\\6098_36A_N_1935_mnuShopSalesReport.sql");
			collection.Add("Release\\6098_37_N_1935_GRN_Messages.sql");
			collection.Add("Release\\6098_38_N_1935_grdSaleReturn.Sr#.sql");
			collection.Add("Release\\6098_39_RA_1760_ConfigurationMenuAccessKeyScript.sql");
			collection.Add("Release\\6098_40_T_1920_ReProductLevel.sql");
			collection.Add("Release\\6098_41_T_1852_BlockSTRAdjustment.sql");
			collection.Add("Release\\6098_42_T_toolTip_PhysicalAudit_1258.sql");
			collection.Add("Release\\6098_43_T_1853_VendorCodeAndDispatchDetails.sql");
			collection.Add("Release\\6098_44_Drop_spBillInvoiceNew.sql");
			collection.Add("Release\\6098_45_Qasim_spBillInvoiceNew.sql");
			collection.Add("Release\\6098_46_Q_Update_IsEnableDecimal_Point.sql");
			if (flag)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6116()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog";
			Collection collection = new Collection();
			double num = 6116.0;
			bool flag = !(!frmLogin.IsPublisher() & frmLogin.IsReplicationDone());
			collection.Add("Release\\6116_RA_2601_BusinessTypeRCMSKey.sql");
			if (flag)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6115()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog";
			Collection collection = new Collection();
			double num = 6115.0;
			bool flag = !(!frmLogin.IsPublisher() & frmLogin.IsReplicationDone());
			collection.Add("Release\\6115_1_N_2616_ChangeCaption_RPUnit.sql");
			collection.Add("Release\\6115_2_N_2623_Change_Caption_Translator.sql");
			collection.Add("Release\\6115_3_Q_UpdateMessageScript.sql");
			collection.Add("Release\\6115_4_Q_PackQty_Message_Update.sql");
			collection.Add("Release\\6115_5_Q_SP_Get_Item_MultipleShops.sql");
			collection.Add("Release\\6115_6_Q_SP_Get_Item_MultipleShops.sql");
			collection.Add("Release\\6115_7_Q_FocusAfterSave_RCMS_Key.sql");
			collection.Add("Release\\6115_8_gMessageSupplierPayments.sql");
			collection.Add("Release\\6115_9_R_tblSaleTransferHistory.sql");
			collection.Add("Release\\6115_10_RA_2602_ScreenCustomization.sql");
			collection.Add("Release\\6115_11_ra_2624_Configuration Transfer Utility_SecurityScript.sql");
			collection.Add("Release\\6115_12_2618_Show_Pack_In_Reports.sql");
			collection.Add("Release\\6115_13_RS_2608_Refresh Product Collection.sql");
			collection.Add("Release\\6115_14_R_1_Security Script for Transfer Invoices.sql");
			collection.Add("Release\\6115_15_R_2_Translator_Script.sql");
			collection.Add("Release\\6115_16_R_3_TransferInvoices_Lang_Script.sql");
			collection.Add("Release\\6115_17_Asif_2634_LanguageScript.sql");
			if (flag)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
				funCopyReport("Purchase", "\\crptNewPurchase.rpt", blnisNew: true);
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6114()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog";
			Collection scriptCollection = new Collection();
			double num = 6114.0;
			if (!(!frmLogin.IsPublisher() & frmLogin.IsReplicationDone()))
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile(Application.StartupPath.ToString(), scriptCollection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				scriptCollection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
				funCopydLL("LSUserControl\\6114\\LsUserControls.dll", "LsUserControls.dll");
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6113()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog";
			Collection collection = new Collection();
			double num = 6113.0;
			collection.Add("Release\\6113_1_N_2552_frmPOSCashFlow.sql");
			collection.Add("Release\\6113_2_N_2546_ChangeCaptionVendorToSupplier.sql");
			collection.Add("Release\\6113_3_N_2565__ChangeCaption_Reports.sql");
			if (!(!frmLogin.IsPublisher() & frmLogin.IsReplicationDone()))
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
				funCopyReport("Purchase", "\\crptPurchaseNew.rpt", blnisNew: true);
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6112()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog";
			Collection collection = new Collection();
			double num = 6112.0;
			collection.Add("Release\\6112_1_N_2452_Product_Code.sql");
			collection.Add("Release\\6112_2_N_2504_grdAllRecordsPrice.sql");
			collection.Add("Release\\6112_3_N_2541_ChangeCaption_Columns.sql");
			collection.Add("Release\\6112_4_Q_Reports_Menu_Update_Script.sql");
			collection.Add("Release\\6112_5_Q_C-33_Report_ColUpdate_Script.sql");
			collection.Add("Release\\6112_6_Q_ShopDefinition_VatScript.sql");
			collection.Add("Release\\6112_7_gMsgStratEndDateValidation.sql");
			collection.Add("Release\\6112_8_Q_2368_1_Drop_Procedure_Script.sql");
			collection.Add("Release\\6112_9_Q_2368_2_Create_Sp_PoIntransit_Script.sql");
			collection.Add("Release\\6112_10_gmsgemailvalidation.sql");
			collection.Add("Release\\6112_11_gMsgSubjectvalidation.sql");
			collection.Add("Release\\6112_12_RA_CR 2389_ShopMessagesScript.sql");
			if (!(!frmLogin.IsPublisher() & frmLogin.IsReplicationDone()))
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
				funCopyReport("Purchase", "\\rptPOReport.rpt", blnisNew: true);
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6111()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog";
			Collection collection = new Collection();
			double num = 6111.0;
			collection.Add("Release\\6111_1_2450_1_T_DropProc_spPuchaseOrder.sql");
			collection.Add("Release\\6111_2_2450_2_T_CreateProc_spPuchaseOrder.sql");
			collection.Add("Release\\6111_3_2433_ToolTip_T.sql");
			collection.Add("Release\\6111_4_RA_2380_SetRetailCostPriceFormTitleScripts.sql");
			collection.Add("Release\\6111_5_Q_Account_Transction_Script_Update.sql");
			collection.Add("Release\\6111_6_N_2446_ChangeOtherCodeCaption.sql");
			collection.Add("Release\\6111_7_Q_gMessageMailSender.sql");
			if (!(!frmLogin.IsPublisher() & frmLogin.IsReplicationDone()))
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
				funCopyReport("Purchase", "\\crptPurchaseNew.rpt", blnisNew: true);
				funCopyReport("Purchase", "\\rptPOReport.rpt", blnisNew: true);
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6110()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog";
			Collection scriptCollection = new Collection();
			double num = 6110.0;
			if (!(!frmLogin.IsPublisher() & frmLogin.IsReplicationDone()))
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile(Application.StartupPath.ToString(), scriptCollection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				scriptCollection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
				funCopydLL("Janus.Windows.GridEX.v3.dll", "Janus.Windows.GridEX.v3.dll");
				funCopydLL("Janus.Windows.Common.v3.dll", "Janus.Windows.Common.v3.dll");
				funCopydLL("Janus.Data.v3.dll", "Janus.Data.v3.dll");
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6109()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog";
			Collection collection = new Collection();
			double num = 6110.0;
			bool flag = !(!frmLogin.IsPublisher() & frmLogin.IsReplicationDone());
			collection.Add("Release\\6109_1_N_2336_F11PurchaseOrderInTransitReportToolStripMenuItem.sql");
			if (flag)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
				funCopyReport("Purchase", "\\crptPurchaseNew.rpt", blnisNew: true);
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6108()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog";
			Collection collection = new Collection();
			double num = 6108.0;
			bool flag = !(!frmLogin.IsPublisher() & frmLogin.IsReplicationDone());
			collection.Add("Release\\6108_1_R_NonRep_tblSalesLineItems_AddCol_TagedPrice.sql");
			collection.Add("Release\\6108_2_R@!_Rep_tblSalesLineItems_AddCol_TagedPrice.sql");
			collection.Add("Release\\6108_3_Q_spsalesinvoicenew_Drop_Script.sql");
			collection.Add("Release\\6108_4_Q_spSalesInvoiceNew_Create_Script.sql");
			collection.Add("Release\\6108_5_Q_AutoHolding_Key_Add.sql");
			collection.Add("Release\\6108_6_Q_DeleteButton_Security_Script.sql");
			collection.Add("Release\\6108_7_Q_Comments_Security_Script.sql");
			collection.Add("Release\\6108_8_Q_Cancelbutton_Security_Script.sql");
			collection.Add("Release\\6108_9_Q_SalenReturn_Card_Script_Updated.sql");
			collection.Add("Release\\6108_10_H_CR2269_Message_Script.sql");
			if (flag)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6107()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog";
			Collection collection = new Collection();
			double num = 6107.0;
			bool flag = !(!frmLogin.IsPublisher() & frmLogin.IsReplicationDone());
			collection.Add("Release\\6107_1_H_2014_Security_Script.sql");
			collection.Add("Release\\6107_2_H_2014_Lang_Script.sql");
			collection.Add("Release\\6107_3_H_2014_Menu_Script.sql");
			collection.Add("Release\\6107_4_N_2164_rptDayWiseSaleReport.sql");
			collection.Add("Release\\6107_5_N_2290_gMsgDeleteConfirm_PrdForm.sql");
			collection.Add("Release\\6107_6_Q_2203_tooltip.sql");
			collection.Add("Release\\6107_7_Q_2162_gMsgSourceShopValidation.sql");
			collection.Add("Release\\6107_8_H_2057_Lang_Script.sql");
			collection.Add("Release\\6107_9_Q_1968_Tooltip.sql");
			collection.Add("Release\\6107_10_Nadim_2320_gMsglogoutvalidation.sql");
			if (flag)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
				funCopyReport("Account Reports", "\\RptVendorLedger.rpt", blnisNew: true);
				funCopyReport("Inventory Reports", "\\crptStDiscount.rpt", blnisNew: true);
				funCopyReport("Purchase", "\\crptPurchase.rpt", blnisNew: true);
				funCopyReport("Purchase", "\\crptPurchaseNew.rpt", blnisNew: true);
				funCopyReport("Shop Activiites", "\\crptPosCashFlowClientReport3inch.rpt", blnisNew: true);
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6106()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog";
			Collection collection = new Collection();
			double num = 6106.0;
			bool flag = !(!frmLogin.IsPublisher() & frmLogin.IsReplicationDone());
			collection.Add("Release\\6106_1_H_2050_1_Create_tblBarcodePrinterTemplate.sql");
			collection.Add("Release\\6106_2_H_2050_2_Create_tblBarcodePrinterTemplateDetail.sql");
			collection.Add("Release\\6106_3_H_2050_CustomizeBarcodePrinting_Security_Script.sql");
			collection.Add("Release\\6106_4_H_2050_CustomizeBarcodePrinting_Menu_Script.sql");
			collection.Add("Release\\6106_5_H_2050_CustomizeBarcodePrinting_Lang_Script.sql");
			collection.Add("Release\\6106_6_Q_1996_DiscountCoulmnAdd_Script.sql");
			collection.Add("Release\\6106_7_H_2274_1_Drop_spGetUpperExpiryItem.sql");
			collection.Add("Release\\6106_8_H_2274_2_Create_spGetUpperExpiryItem.sql");
			collection.Add("Release\\6106_9_RA_2234_E-06_Cost_Cols_Script.sql");
			collection.Add("Release\\6106_10_Q_No_of_Pieces_Changescript.sql");
			collection.Add("Release\\6106_11_Q_2154_hold_Security_Script.sql");
			collection.Add("Release\\6106_12_Q_New_ColumnAddin_tblsaleholding.sql");
			collection.Add("Release\\6106_13_H_2176_SupplierPayment_Lang_Script.sql");
			collection.Add("Release\\6106_14_Q_2205_TooltipUpdate_Script.sql");
			collection.Add("Release\\6106_15_Q_2171_tooltip.sql");
			collection.Add("Release\\6106_16_Q_2248_ColumnAdd_Script.sql");
			collection.Add("Release\\6106_17_2241_Quic definition.sql");
			if (flag)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
				funCopyReport("Customer Reports", "\\rptCustomerOderNew.rpt", blnisNew: true);
				funCopyBarcodedLL("TSCLib.dll");
				funCopyBarcodedLL("TSCLib.lib");
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funCopyBarcodedLL(string strFileName)
	{
		bool result = default(bool);
		try
		{
			string text;
			if (Directory.Exists("c:\\lumensoft"))
			{
				text = "c:\\lumensoft";
			}
			else
			{
				Directory.CreateDirectory("c:\\lumensoft");
				text = "c:\\lumensoft";
			}
			string text2 = Application.StartupPath + "\\Release\\" + strFileName;
			string text3 = text + "\\" + strFileName;
			if (File.Exists(text2))
			{
				if (File.Exists(text3))
				{
					File.Delete(text3);
				}
				File.Copy(text2, text3, overwrite: true);
				result = true;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			result = false;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6105()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog";
			Collection collection = new Collection();
			double num = 6105.0;
			bool flag = !(!frmLogin.IsPublisher() & frmLogin.IsReplicationDone());
			collection.Add("Release\\6105_1_Q_gMsgRecordChanged_ForUpdateproductutility.sql");
			collection.Add("Release\\6105_2_Q_Updateproductinfomation_Security_Script.sql");
			collection.Add("Release\\6105_3_Q_frmUpdateProductInformation_Language_Script.sql");
			collection.Add("Release\\6105_4_Q_frmUpdateProductInformation_Menu_Script.sql");
			collection.Add("Release\\6105_5_Q_CR#2123tooltip_ForcopyButton.sql");
			collection.Add("Release\\6105_6_T_toolTips_STRProcess_1967_T.sql");
			collection.Add("Release\\6105_7_T_script_MSGs_T_2200_STRProcess.sql");
			collection.Add("Release\\6105_8_H_CR2187_CustomerLoader_Lang_Script.sql");
			collection.Add("Release\\6105_9_H_CR2187_CustomerLoader_Message_Script.sql");
			collection.Add("Release\\6105_10_Q_spsalesinvoicenew_Dropprocedure.sql");
			collection.Add("Release\\6105_11_Q_spSalesInvoiceNew_Update_Script.sql");
			if (flag)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
				funCopyReport("Shop Activiites", "\\crptPosCashFlowClientReport.rpt", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoice3Inch.rdlc", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoice3InchWithPriceQty.rdlc", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoice5Inch.rdlc", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoiceA4.rdlc", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoiceA4WithDisc.rdlc", blnisNew: true);
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6104()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog";
			Collection collection = new Collection();
			double num = 6104.0;
			bool flag = !(!frmLogin.IsPublisher() & frmLogin.IsReplicationDone());
			collection.Add("Release\\6104_1_H_2201_ShopBasePrice_Lang_Script.sql");
			collection.Add("Release\\6104_2_H_2201_ShopBasePrice_Update_Script.sql");
			collection.Add("Release\\6104_3_H_2192_CustomerTypeBasePrice_Lang_Script.sql");
			collection.Add("Release\\6104_4_H_2192_CustomerTypeBasePrice_Update_Script.sql");
			collection.Add("Release\\6104_5_H_2095_Add_RCMS_Key.sql");
			collection.Add("Release\\6104_6_Q_Cbotabelcollection_NewValue_For_shopconfig.sql");
			collection.Add("Release\\6104_7_Q_DefShopLanguage_Script_Updated.sql");
			collection.Add("Release\\6104_8_Q_2204_Tooltipfor_btnCopy.sql");
			collection.Add("Release\\6104_9_Q_spsalesinvoicenew_Dropprocedure.sql");
			collection.Add("Release\\6104_10_Q_spSalesInvoiceNew_Update_Script.sql");
			if (flag)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6103()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog";
			Collection collection = new Collection();
			double num = 6103.0;
			bool flag = !(!frmLogin.IsPublisher() & frmLogin.IsReplicationDone());
			collection.Add("Release\\6103_1_K_Add_Flag_GRNMatrix_Security.sql");
			collection.Add("Release\\6103_2_RA_2134_ProductCodeTemplate_Script.sql");
			collection.Add("Release\\6103_3_Q_CR#2151_FormTitle_Update_Script.sql");
			if (flag)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
				funCopyReport("Inventory Reports", "\\crptStrSS.rpt", blnisNew: true);
				funCopyReport("Inventory Reports", "\\crptStrSS16.rpt", blnisNew: true);
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6102()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog";
			Collection collection = new Collection();
			double num = 6102.0;
			bool flag = !(!frmLogin.IsPublisher() & frmLogin.IsReplicationDone());
			collection.Add("Release\\6102_1_H_2068_CustomerReceipt_Message_Script.sql");
			collection.Add("Release\\6102_2_1988_T_DiscountCantBeDeleted.sql");
			collection.Add("Release\\6102_3_1992_T_gMsgSelectOneDay.sql");
			collection.Add("Release\\6102_4_RA_1789_1_tblScreenCustomization_TableScript.sql");
			collection.Add("Release\\6102_5_RA_1789_2_tblScreenCustomization_DataScript.sql");
			collection.Add("Release\\6102_6_RA__1789_3_ScreenCustomization_SecurityScript.sql");
			if (flag)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6101()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog";
			Collection collection = new Collection();
			double num = 6101.0;
			bool flag = !(!frmLogin.IsPublisher() & frmLogin.IsReplicationDone());
			collection.Add("Release\\6101_1_Q_BrowseTooltip.sql");
			collection.Add("Release\\6101_2_2002_T_ExceedAmountTotal.sql");
			collection.Add("Release\\6101_3_R_gMessagecheckvalidPrice.sql");
			collection.Add("Release\\6101_4_R_gMessagecheckvalidqty.sql");
			if (flag)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6100()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog";
			Collection collection = new Collection();
			double num = 6100.0;
			bool flag = !(!frmLogin.IsPublisher() & frmLogin.IsReplicationDone());
			collection.Add("Release\\6100_1_H_2052_Add_RCMS_Key.sql");
			collection.Add("Release\\6100_2_R_TouchNotes_Add RCMS Key.sql");
			collection.Add("Release\\6100_3_H_1964_Deletion Utility_Security_Script.sql");
			collection.Add("Release\\6100_4_H_1964_Deletion Utility_Menu_Script.sql");
			collection.Add("Release\\6100_5_H_1964_Deletion Utility_Lang_Script.sql");
			collection.Add("Release\\6100_6_R_Add_RCMS_Key.sql");
			if (flag)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
				funCopyReport("Sales Reports", "\\rptChallanDelievery.rpt", blnisNew: true);
				funCopyReport("Sales Reports", "\\rptInvoiceDetail.rpt", blnisNew: true);
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6099()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog";
			Collection collection = new Collection();
			double num = 6099.0;
			bool flag = !(!frmLogin.IsPublisher() & frmLogin.IsReplicationDone());
			collection.Add("Release\\6099_1_H_1963_Add_RCMS_Key.sql");
			collection.Add("Release\\6099_2_Q_1938_PO_Tooltips.sql");
			collection.Add("Release\\6099_3_RA_1957_POMatrixTitleScript.sql");
			collection.Add("Release\\6099_4_N_1965_gMsgSelectAtleastOnePrd.sql");
			collection.Add("Release\\6099_5_N_1976_gMsgEnterValidInvNo.sql");
			collection.Add("Release\\6099_6_N_1976_gMsgProductZeroPrice.sql");
			collection.Add("Release\\6099_7_H_CR1923_Lang_Script.sql");
			collection.Add("Release\\6099_8_H_2007_1_Drop_spGetUpperExpiryItem.sql");
			collection.Add("Release\\6099_9_H_2007_2_Create_spGetUpperExpiryItem.sql");
			collection.Add("Release\\6099_10_H_2011_Lang_Script.sql");
			if (flag)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoice3Inch.rdlc", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoice3InchNP.rdlc", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoice3InchWithPriceQty.rdlc", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoice3InchWithPriceQtyNP.rdlc", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoice5Inch.rdlc", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoice5InchNP.rdlc", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoice5InchNPWithDisc.rdlc", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoice5InchWithDisc.rdlc", blnisNew: true);
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static bool funUpdateVersion6097()
	{
		bool result = default(bool);
		try
		{
			string text = "UpdateLog";
			Collection collection = new Collection();
			double num = 6097.0;
			bool flag = !(!frmLogin.IsPublisher() & frmLogin.IsReplicationDone());
			collection.Add("Release\\6097_1_H_1680_Create_tblShopStockAudit.sql");
			collection.Add("Release\\6097_2_H_1680_Create_tblWarehouseTransfer.sql");
			collection.Add("Release\\6097_3_H_1680_Create_tblShopStockAuditDetail.sql");
			collection.Add("Release\\6097_4_H_1680_Create_tblWarehouseTransferDetail.sql");
			collection.Add("Release\\6097_5_H_1680_Drop_spShopStockAudit.sql");
			collection.Add("Release\\6097_6_H_1680_Drop_spWarehouseTransfer.sql");
			collection.Add("Release\\6097_7_H_1680_Create_spShopStockAudit.sql");
			collection.Add("Release\\6097_8_H_1680_Create_spWarehouseTransfer.sql");
			collection.Add("Release\\6097_9_H_1680_Message_Script.sql");
			collection.Add("Release\\6097_10_H_1680_Add_RCMS_Keys.sql");
			collection.Add("Release\\6097_11_H_1680_ShopStockAudit_Security_Script.sql");
			collection.Add("Release\\6097_12_H_1680_ShopStockAudit_Language_Script.sql");
			collection.Add("Release\\6097_13_H_1680_ShopStockAudit_Menu_Script.sql");
			collection.Add("Release\\6097_14_H_1680_WarehouseTransfer_Security_Script.sql");
			collection.Add("Release\\6097_15_H_1680_WarehouseTransfer_Language_Script.sql");
			collection.Add("Release\\6097_16_H_1680_WarehouseTransfer_Menu_Script.sql");
			collection.Add("Release\\6097_17_H_1802_G-02 Product Retail Price_Lang-Script.sql");
			collection.Add("Release\\6097_18_H_1848_C-61 Sales Analysis_Lang_Scipt.sql");
			collection.Add("Release\\6097_19_N_1804_Message_Script.sql");
			collection.Add("Release\\6097_20_Q_Cash_CreditCard_Script.sql");
			collection.Add("Release\\6097_21_Q_LockScreen_Tooltip_For_Whole_Application.sql");
			collection.Add("Release\\6097_22_Q_AssemblyCreation_MessageScript.sql");
			collection.Add("Release\\6097_23_Q_GrnAndPo_ToolTip_Script.sql");
			collection.Add("Release\\6097_24_H_1797_Drop_tblTempPurchase.sql");
			collection.Add("Release\\6097_25_Q_1902_Drop_SpBillInvoiceNew_Script.sql");
			collection.Add("Release\\6097_26_Q_1902_spBillInvoiceNew.sql");
			collection.Add("Release\\6097_27_Q_1902_Drop_spSalesInvoiceNew_Script.sql");
			collection.Add("Release\\6097_28_Q_1902_spSalesInvoiceNew.sql");
			if (flag)
			{
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===================  " + Conversions.ToString(num) + " =============================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "===============================================================", num);
				UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, "Update Date: " + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "", num);
				try
				{
					UtilityDAL.funExecuteScriptFile(Application.StartupPath.ToString(), collection, num);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					UtilityDAL.funSaveToFile(Application.StartupPath.ToString() + "\\" + text, ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate") + Information.Err().Description, num);
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgErrVerUpdate"));
					ProjectData.ClearProjectError();
				}
				collection = null;
			}
			if (Directory.Exists(Application.StartupPath + "\\Release"))
			{
				funCopyReport("Purchase", "\\crptPurchase.rpt", blnisNew: true);
				funCopyReport("Purchase", "\\crptPurchase.rpt", blnisNew: true);
				funCopyReport("Shop Activiites", "\\crptShopStockAudit.rpt", blnisNew: true);
				funCopyReport("Shop Activiites", "\\crptWarehouseTransfer.rpt", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoice3Inch.rdlc", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoice3InchNP.rdlc", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoice3InchWithPriceQty.rdlc", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoice3InchWithPriceQtyNP.rdlc", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoice5Inch.rdlc", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoice5InchNP.rdlc", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoice5InchNPWithDisc.rdlc", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoice5InchWithDisc.rdlc", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoiceA4.rdlc", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoiceA4NP.rdlc", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoiceA4NPWithDisc.rdlc", blnisNew: true);
				funCopyReport("Sales Reports\\Sales Invoices", "\\rptInvoiceA4WithDisc.rdlc", blnisNew: true);
			}
			result = true;
			return result;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}
}
