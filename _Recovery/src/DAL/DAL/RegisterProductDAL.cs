using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.IO;
using System.Management;
using System.Net;
using System.Net.NetworkInformation;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace DAL;
public class RegisterProductDAL
{
	public struct SystemInfo
	{
		public long dwOemId;

		public long dwPageSize;

		public long lpMinimumApplicationAddress;

		public long lpMaximumApplicationAddress;

		public long dwActiveProcessorMask;

		public long dwNumberOfProcessors;

		public long dwProcessorType;

		public long dwAllocationGranularity;

		public long dwReserved;
	}

	private const int NO_ERROR = 0;

	[DebuggerNonUserCode]
	public RegisterProductDAL()
	{
	}

	[DllImport("wsock32.dll", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
	private static extern long inet_addr([MarshalAs(UnmanagedType.VBByRefStr)] ref string s);

	[DllImport("iphlpapi.dll", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
	private static extern long SendARP(long DestIP, long SrcIP, long pMacAddr, long PhyAddrLen);

	[DllImport("kernel32", CharSet = CharSet.Ansi, EntryPoint = "RtlMoveMemory", ExactSpelling = true, SetLastError = true)]
	private static extern void CopyMemory(object dst, object src, long bcount);

	[DllImport("wsock32", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
	public static extern long getHostByName([MarshalAs(UnmanagedType.VBByRefStr)] ref string hostname);

	[DllImport("kernel32", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
	private static extern void RtlMoveMemory(object hpvDest, long hpvSource, long cbCopy);

	[DllImport("kernel32", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
	public static extern void GetSystemInfo(SystemInfo lpSystemInfo);

	[DllImport("kernel32", CharSet = CharSet.Ansi, EntryPoint = "GetComputerNameA", ExactSpelling = true, SetLastError = true)]
	public static extern long apiGetComputerName([MarshalAs(UnmanagedType.VBByRefStr)] ref string lpBuffer, long nSize);

	public string GetFingerPrint()
	{
		try
		{
			string text = string.Empty;
			string text2 = string.Empty;
			string empty = string.Empty;
			string text3 = Environment.MachineName.ToString();
			string[] mACAddress = GetMACAddress();
			int upperBound = mACAddress.GetUpperBound(0);
			int num = 0;
			while (true)
			{
				int num2 = num;
				int num3 = upperBound;
				if (num2 > num3 || num > 1)
				{
					break;
				}
				switch (num)
				{
				case 0:
					text = Strings.Replace(mACAddress[num], ":", "-", 1, -1, CompareMethod.Text);
					break;
				case 1:
					text2 = Strings.Replace(mACAddress[num], ":", "-", 1, -1, CompareMethod.Text);
					break;
				}
				num = checked(num + 1);
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, "", TextCompare: true) == 0)
			{
				text = "(SendARP Call Failed)";
			}
			try
			{
				empty = GetMotherboardId().Trim();
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(empty.Trim(), "", TextCompare: true) == 0)
				{
					empty = GetMotherboardIdFromBIOS();
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				empty = GetHardDiskID();
				ProjectData.ClearProjectError();
			}
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(empty.Trim(), "", TextCompare: true) == 0) | (empty == null))
			{
				empty = GetHardDiskID();
			}
			string text4 = empty;
			string strData = text.Trim() + "," + text2.Trim() + "," + empty.Trim() + ", " + text4.Trim();
			return global::Utility.Utility.SymmetricEncryption.Encrypt(strData, "f");
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			throw ex4;
		}
	}

	public string[] GetMACAddress(string strServerName = "")
	{
		checked
		{
			try
			{
				List<string> list = new List<string>();
				int num = 0;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strServerName.Trim(), "", TextCompare: true) == 0)
				{
					ManagementClass managementClass = new ManagementClass("Win32_NetworkAdapterConfiguration");
					ManagementObjectCollection instances = managementClass.GetInstances();
					foreach (ManagementObject item in instances)
					{
						if (Conversions.ToBoolean(item["IPEnabled"]) && item["MacAddress"] != null)
						{
							list.Add(item["MacAddress"].ToString());
						}
					}
					if (list.Count == 0)
					{
						NetworkInterface networkInterface = null;
						NetworkInterface[] allNetworkInterfaces = NetworkInterface.GetAllNetworkInterfaces();
						for (int i = 0; i < allNetworkInterfaces.Length; i++)
						{
							networkInterface = allNetworkInterfaces[i];
							list.Add(networkInterface.GetPhysicalAddress().ToString());
							if (list.Count > 0)
							{
								break;
							}
						}
					}
				}
				else
				{
					ManagementScope managementScope = new ManagementScope("\\\\" + strServerName + "\\root\\cimv2");
					string text = "SELECT * FROM Win32_NetworkAdapterConfiguration WHERE IPEnabled = 1";
					ObjectQuery objectQuery = new ObjectQuery(text);
					ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher(text);
					ManagementObjectCollection managementObjectCollection = managementObjectSearcher.Get();
					foreach (ManagementObject item2 in managementObjectCollection)
					{
						if (item2["MACAddress"] != null)
						{
							list.Add(item2["MACAddress"].ToString());
						}
						num++;
					}
					if (list.Count == 0)
					{
						NetworkInterface networkInterface2 = null;
						NetworkInterface[] allNetworkInterfaces2 = NetworkInterface.GetAllNetworkInterfaces();
						for (int j = 0; j < allNetworkInterfaces2.Length; j++)
						{
							networkInterface2 = allNetworkInterfaces2[j];
							list.Add(networkInterface2.GetPhysicalAddress().ToString());
							if (list.Count > 0)
							{
								break;
							}
						}
					}
				}
				list.TrimExcess();
				return list.ToArray();
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
		}
	}

	private bool GetRemoteMACAddress1(string sRemoteIP, string sRemoteMacAddress, string sDelimiter)
	{
		long num = ConvertIPtoLong(sRemoteIP);
		bool result = default(bool);
		if (num != 0)
		{
			long num2 = 6L;
			result = false;
			long num3 = default(long);
			if (SendARP(num, 0L, num3, num2) == 0 && ((num3 != 0) & (num2 != 0)))
			{
				byte[] array = new byte[checked((int)(num2 - 1) + 1)];
				CopyMemory(array[0], num3, num2);
				sRemoteMacAddress = MakeMacAddress(array, sDelimiter);
				result = true;
			}
		}
		return result;
	}

	private long ConvertIPtoLong(object sIpAddress)
	{
		string s = Conversions.ToString(sIpAddress);
		return inet_addr(ref s);
	}

	public bool GetRemoteMACAddress(string sRemoteIP, string sRemoteMacAddress, string sDelimiter)
	{
		bool result = default(bool);
		try
		{
			long num = inet_addr(ref sRemoteIP);
			if (num != 0)
			{
				long num2 = 6L;
				result = false;
				long num3 = default(long);
				if (SendARP(num, 0L, num3, num2) == 0 && ((num3 != 0) & (num2 != 0)))
				{
					byte[] array = new byte[checked((int)(num2 - 1) + 1)];
					CopyMemory(array[0], num3, num2);
					sRemoteMacAddress = MakeMacAddress(array, sDelimiter);
					result = true;
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2.InnerException;
		}
		return result;
	}

	public string GetProcessorId()
	{
		try
		{
			string result = "";
			string text = "SELECT * FROM Win32_Processor";
			ObjectQuery objectQuery = new ObjectQuery(text);
			ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher(text);
			ManagementObjectCollection managementObjectCollection = managementObjectSearcher.Get();
			foreach (ManagementObject item in managementObjectCollection)
			{
				result = item["ProcessorID"].ToString();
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

	public string GetMotherboardId()
	{
		try
		{
			object objectValue = RuntimeHelpers.GetObjectValue(Interaction.GetObject("WinMgmts:"));
			string text = "";
			object objectValue2 = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(objectValue, null, "InstancesOf", new object[1] { "Win32_BaseBoard" }, null, null, null));
			foreach (object item in (IEnumerable)objectValue2)
			{
				object objectValue3 = RuntimeHelpers.GetObjectValue(item);
				text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text, Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(", ", NewLateBinding.LateGet(objectValue3, null, "SerialNumber", new object[0], null, null, null))));
			}
			if (text.Length > 0)
			{
				text = text.Substring(2);
			}
			if (text.Replace("0", string.Empty).Length == 0)
			{
				return string.Empty;
			}
			return text;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public string GetMotherboardIdFromBIOS()
	{
		try
		{
			string text = "";
			string text2 = "SELECT * FROM Win32_BIOS";
			ObjectQuery objectQuery = new ObjectQuery(text2);
			ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher(text2);
			ManagementObjectCollection managementObjectCollection = managementObjectSearcher.Get();
			foreach (ManagementObject item in managementObjectCollection)
			{
				text = item["SerialNumber"].ToString();
			}
			if (text.Replace("0", string.Empty).Length == 0)
			{
				return string.Empty;
			}
			return text;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public string GetComputerName()
	{
		try
		{
			string result = "";
			string text = "SELECT * FROM Win32_ComputerSystem";
			ObjectQuery objectQuery = new ObjectQuery(text);
			ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher(text);
			ManagementObjectCollection managementObjectCollection = managementObjectSearcher.Get();
			foreach (ManagementObject item in managementObjectCollection)
			{
				result = item["name"].ToString();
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

	private string MakeMacAddress(byte[] b, string sDelim)
	{
		int try0001_dispatch = -1;
		int num3 = default(int);
		int num = default(int);
		int num2 = default(int);
		string text = default(string);
		string text2 = default(string);
		long num4 = default(long);
		while (true)
		{
			try
			{
				/*Note: ILSpy has introduced the following switch to emulate a goto from catch-block to try-block*/;
				long num5;
				long num6;
				int num7;
				switch (try0001_dispatch)
				{
				default:
					ProjectData.ClearProjectError();
					num3 = 2;
					goto IL_0008;
				case 255:
					{
						num = num2;
						switch ((num3 <= -2) ? 1 : num3)
						{
						case 2:
							break;
						case 1:
							goto IL_00b9;
						default:
							goto end_IL_0001;
						}
						goto IL_0089;
					}
					IL_0057:
					num2 = 6;
					text += Strings.Right("00" + Conversion.Hex(b[5]), 2);
					goto IL_007a;
					IL_007a:
					num2 = 8;
					text2 = text;
					goto end_IL_0001_2;
					IL_0045:
					num2 = 5;
					num4 = checked(num4 + 1);
					num5 = num4;
					num6 = 4L;
					if (num5 <= num6)
					{
						goto IL_0021;
					}
					goto IL_0057;
					IL_00b9:
					num7 = num + 1;
					num = 0;
					switch (num7)
					{
					case 1:
						break;
					case 2:
						goto IL_0008;
					case 3:
						goto IL_001b;
					case 4:
						goto IL_0021;
					case 5:
						goto IL_0045;
					case 6:
						goto IL_0057;
					case 7:
					case 8:
						goto IL_007a;
					case 10:
						goto IL_0089;
					case 11:
						goto end_IL_0001_3;
					default:
						goto end_IL_0001;
					case 9:
					case 12:
					case 13:
						goto end_IL_0001_2;
					}
					goto default;
					IL_0089:
					num2 = 10;
					text2 = "Error";
					break;
					IL_0008:
					num2 = 2;
					if (Information.UBound(b) == 5)
					{
						goto IL_001b;
					}
					goto IL_007a;
					IL_001b:
					num2 = 3;
					num4 = 0L;
					goto IL_0021;
					IL_0021:
					num2 = 4;
					text = text + Strings.Right("00" + Conversion.Hex(b[checked((int)num4)]), 2) + sDelim;
					goto IL_0045;
					end_IL_0001_3:
					break;
				}
				num2 = 11;
				ProjectData.ClearProjectError();
				if (num == 0)
				{
					throw ProjectData.CreateProjectError(-2146828268);
				}
				num = 0;
				break;
				end_IL_0001:;
			}
			catch (Exception obj) when ((obj is Exception) & (num3 != 0) & (num == 0))
			{
				ProjectData.SetProjectError((Exception)obj);
				try0001_dispatch = 255;
				continue;
			}
			throw ProjectData.CreateProjectError(-2146828237);
			continue;
			end_IL_0001_2:
			break;
		}
		string result = text2;
		if (num != 0)
		{
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private string NameToAddr(string strHost)
	{
		checked
		{
			string result = default(string);
			try
			{
				long hostByName = getHostByName(ref strHost);
				IPHostEntry iPHostEntry = default(IPHostEntry);
				IPAddress[] addressList = iPHostEntry.AddressList;
				int upperBound = addressList.GetUpperBound(0);
				int num = 0;
				string text = default(string);
				while (true)
				{
					int num2 = num;
					int num3 = upperBound;
					if (num2 > num3)
					{
						break;
					}
					text = text + addressList[num].ToString() + ".";
					num++;
				}
				text = Strings.Mid(text, 1, Strings.Len(text) - 1);
				result = text;
				return result;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
			return result;
		}
	}

	private string NameToAddress(string strName)
	{
		return NameToAddr(strName);
	}

	public string GetHardDiskID()
	{
		ManagementObject managementObject = new ManagementObject("Win32_LogicalDisk.DeviceID=\"C:\"");
		PropertyData propertyData = managementObject.Properties["VolumeSerialNumber"];
		return propertyData.Value.ToString();
	}

	public bool RegisterProduct(string strFingerPrint, string strRegistrationKey, string strOnlineKey = "", string LicenseExpirateDate = "")
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		checked
		{
			try
			{
				bool flag = false;
				bool flag2 = false;
				bool flag3 = false;
				string[] array = Strings.Split(global::Utility.Utility.SymmetricEncryption.Decrypt(strFingerPrint, "f"), ",", -1, CompareMethod.Text);
				array[0] = array[0].ToString().Trim();
				array[1] = array[1].ToString().Trim();
				array[2] = array[2].ToString().Trim();
				array[3] = array[3].ToString().Trim();
				string[] array2 = Strings.Split(strRegistrationKey, "\r\n", -1, CompareMethod.Text);
				if (array2.Length == 1)
				{
					array2 = strRegistrationKey.Split("".ToCharArray());
				}
				flag = Microsoft.VisualBasic.CompilerServices.Operators.CompareString(array[0], "", TextCompare: true) != 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(array[0], global::Utility.Utility.SymmetricEncryption.Decrypt(array2[0], "f"), TextCompare: true) == 0;
				flag2 = Microsoft.VisualBasic.CompilerServices.Operators.CompareString(array[1], "", TextCompare: true) != 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(array[1], global::Utility.Utility.SymmetricEncryption.Decrypt(array2[1], "f"), TextCompare: true) == 0;
				flag3 = Microsoft.VisualBasic.CompilerServices.Operators.CompareString(array[2], "", TextCompare: true) != 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(array[2], global::Utility.Utility.SymmetricEncryption.Decrypt(array2[2], "f"), TextCompare: true) == 0;
				if (!(flag | flag2 | flag3))
				{
					return false;
				}
				string text = global::Utility.Utility.SymmetricEncryption.Decrypt(array2[3], "f");
				string[] array3 = Strings.Split(Strings.Trim(strRegistrationKey), "\r\n", -1, CompareMethod.Text);
				if (array3.Length == 1)
				{
					array3 = strRegistrationKey.Trim().Split("".ToCharArray());
				}
				int num = array3.Length - 1;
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
					switch (num2)
					{
					case 0:
						text2 = "UPDATE tblRCMSConfiguration SET config_value = '" + array3[num2] + "' WHERE (config_name = 'CANDELA_ID')";
						break;
					case 1:
						text2 = "UPDATE tblRCMSConfiguration SET config_value = '" + array3[num2] + "' WHERE (config_name = 'CANDELA_ID1')";
						break;
					case 2:
						text2 = "UPDATE tblRCMSConfiguration SET config_value = '" + array3[num2] + "' WHERE (config_name = 'CANDELA_ID2')";
						break;
					case 3:
						text2 = "UPDATE tblRCMSConfiguration SET config_value = '" + text.Trim() + "' WHERE (config_name = 'CANDELA_ID3')";
						break;
					}
					string commandText = text2;
					long RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
					ActivityLog activityLog = new ActivityLog();
					activityLog.TableName = "tblRCMSConfiguration";
					activityLog.SQL = text2;
					activityLog.SQLType = "UPDATE";
					UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
					num2++;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strOnlineKey, string.Empty, TextCompare: true) != 0)
				{
					text2 = "UPDATE tblRCMSConfiguration SET config_value = '" + strOnlineKey + "' WHERE (config_name = 'OnlineRegistrationKey')";
					string commandText2 = text2;
					long RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected);
					ActivityLog activityLog2 = new ActivityLog();
					activityLog2.TableName = "tblRCMSConfiguration";
					activityLog2.SQL = text2;
					activityLog2.SQLType = "UPDATE";
					UtilityDAL.BuildSQLLog(activityLog2, sqlTransaction);
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strOnlineKey, string.Empty, TextCompare: true) != 0)
				{
					text2 = "UPDATE tblRCMSConfiguration SET config_value = '" + global::Utility.Utility.SymmetricEncryption.Encrypt(LicenseExpirateDate, "f") + "' WHERE (config_name = 'CandelaLED')";
					string commandText3 = text2;
					long RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText3, null, ref RecrodAffected);
					ActivityLog activityLog3 = new ActivityLog();
					activityLog3.TableName = "tblRCMSConfiguration";
					activityLog3.SQL = text2;
					activityLog3.SQLType = "UPDATE";
					UtilityDAL.BuildSQLLog(activityLog3, sqlTransaction);
				}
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
	}

	public void GenerateRegistrationKey(string strPath, string strFingerPrint)
	{
		try
		{
			if (!Directory.Exists(strPath + "\\Registration"))
			{
				Directory.CreateDirectory(strPath + "\\Registration");
			}
			StreamWriter streamWriter = new StreamWriter(strPath + "\\Registration\\Fingerprint.txt");
			streamWriter.WriteLine(strFingerPrint);
			streamWriter.Close();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public void RegisterLater()
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = Environment.MachineName.ToString();
			string commandText = "SELECT COUNT(*) AS reccount From tblComputerList WHERE (computer_name = '" + text + "')";
			if (Conversions.ToInteger(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null)) == 0)
			{
				commandText = "INSERT INTO tblComputerList (computer_name, POS_code, ISHeadOfficeComputer, computer_Type) VALUES     ('" + text + "', '002', 1, 'POS') select ident_current('tblComputerList')";
				int num = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null)));
				commandText = "INSERT INTO tblComputerList (computer_id,  computer_name, POS_code, ISHeadOfficeComputer, computer_Type) VALUES     (" + Conversions.ToString(num) + ",   '" + text + "', '002', 1, 'POS')";
				ActivityLog activityLog = new ActivityLog();
				activityLog.TableName = "tblComputerList";
				activityLog.SQL = commandText;
				activityLog.SQLType = "INSERT";
				UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
				sqlTransaction.Commit();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			sqlTransaction.Rollback();
			throw ex2;
		}
	}

	public bool ValidateCandelaLicense(string strServerName)
	{
		checked
		{
			try
			{
				string text = default(string);
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("CANDELA_ID").ToString(), "", TextCompare: true) != 0)
				{
					text = global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("CANDELA_ID"), "f");
				}
				string text2 = default(string);
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("CANDELA_ID1").ToString(), "", TextCompare: true) != 0)
				{
					text2 = global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("CANDELA_ID1"), "f");
				}
				string text3 = default(string);
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("CANDELA_ID2").ToString(), "", TextCompare: true) != 0)
				{
					text3 = global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("CANDELA_ID2"), "f");
				}
				string systemConfigurationValue = default(string);
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("CANDELA_ID3").ToString(), "", TextCompare: true) != 0)
				{
					systemConfigurationValue = global::Utility.Utility.GetSystemConfigurationValue("CANDELA_ID3");
				}
				string[] mACAddress = GetMACAddress(strServerName);
				int num = mACAddress.Length - 1;
				int num2 = 0;
				string text4 = default(string);
				string left = default(string);
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4 || num2 > 1)
					{
						break;
					}
					switch (num2)
					{
					case 0:
						text4 = Strings.Replace(mACAddress[num2], ":", "-", 1, -1, CompareMethod.Text);
						break;
					case 1:
						left = Strings.Replace(mACAddress[num2], ":", "-", 1, -1, CompareMethod.Text);
						break;
					}
					num2++;
				}
				string text5;
				try
				{
					text5 = GetMotherboardId();
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text5.Trim(), "", TextCompare: true) == 0)
					{
						text5 = GetMotherboardIdFromBIOS();
					}
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					text5 = GetHardDiskID();
					ProjectData.ClearProjectError();
				}
				if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text5.Trim(), "", TextCompare: true) == 0) | (text5 == null))
				{
					text5 = GetHardDiskID();
				}
				text5 = text5.Trim();
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(text4), "", TextCompare: true) == 0)
				{
					text4 = "";
				}
				if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text4.Trim(), "Error", TextCompare: true) == 0) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "", TextCompare: true) == 0) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text5, "", TextCompare: true) == 0))
				{
					return false;
				}
				if (Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.OrObject(Microsoft.VisualBasic.CompilerServices.Operators.OrObject(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, "", TextCompare: true) != 0, Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text4, text, TextCompare: true) == 0, false), Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text2, "", TextCompare: true) != 0, Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, text2, TextCompare: true) == 0, false)), Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text3, "", TextCompare: true) != 0, Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text5, text3, TextCompare: true) == 0, false))))
				{
					return true;
				}
				string text6 = "";
				text6 = ((!strServerName.Contains("\\")) ? strServerName : strServerName.Split('\\')[0]);
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text6.ToString().Trim().ToUpper(), GetComputerName().ToString().Trim().ToUpper(), TextCompare: true) != 0)
				{
					if (Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text3, "", TextCompare: true) != 0, Microsoft.VisualBasic.CompilerServices.Operators.CompareString(systemConfigurationValue, text3, TextCompare: true) == 0, false)))
					{
						return true;
					}
					return false;
				}
				SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
				sqlConnection.Open();
				SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
				try
				{
					string text7 = "UPDATE tblRCMSConfiguration SET config_value = 'Trial' WHERE config_name = 'CANDELA_ID3'";
					long RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text7, null, ref RecrodAffected);
					ActivityLog activityLog = new ActivityLog();
					activityLog.TableName = "tblRCMSConfiguration";
					activityLog.SQL = text7;
					activityLog.SQLType = "UPDATE";
					UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
					sqlTransaction.Commit();
				}
				catch (Exception ex3)
				{
					ProjectData.SetProjectError(ex3);
					Exception ex4 = ex3;
					sqlTransaction.Rollback();
					ProjectData.ClearProjectError();
				}
				return false;
			}
			catch (Exception ex5)
			{
				ProjectData.SetProjectError(ex5);
				Exception ex6 = ex5;
				throw ex6;
			}
			finally
			{
			}
		}
	}

	private bool funIsServer(string strServerName)
	{
		string right = Environment.MachineName.ToString();
		if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strServerName, right, TextCompare: true) == 0)
		{
			return true;
		}
		return false;
	}

	/// <summary>
	///  'CR # 5037
	///  2 more parameters added 1) intNoOfOffLiinePOSLicenses 2)  blnGLIntegration
	///  GL Integration and Offline POS Lincenses integration through Online Activation
	///  </summary>
	/// <param name="intNoOfShopLicenses"></param>
	/// <param name="intNoOfPOSLicenses"></param>
	/// <param name="intNoOfReplicatedShopLicenses"></param>
	/// <param name="strLicenseType"></param>
	/// <param name="intNoOfOffLiinePOSLicenses"></param>
	/// <param name="blnGLIntegration"></param>
	/// <returns></returns>
	/// <remarks></remarks>
	public bool SetNoOfLicenses(int intNoOfShopLicenses, int intNoOfPOSLicenses, int intNoOfReplicatedShopLicenses, string strLicenseType, int intNoOfOffLiinePOSLicenses, bool blnGLIntegration, string strLicenseModel, string strDateKey)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		checked
		{
			try
			{
				string text = "UPDATE tblRCMSConfiguration SET config_value = '" + global::Utility.Utility.SymmetricEncryption.Encrypt(intNoOfShopLicenses.ToString(), "f") + "' WHERE config_name = 'Shop_License'";
				string commandText = text;
				int num = default(int);
				long RecrodAffected = num;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
				num = (int)RecrodAffected;
				ActivityLog activityLog = new ActivityLog();
				activityLog.TableName = "tblRCMSConfiguration";
				activityLog.SQL = text;
				activityLog.SQLType = "UPDATE";
				UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
				text = "UPDATE tblRCMSConfiguration SET config_value = '" + global::Utility.Utility.SymmetricEncryption.Encrypt(intNoOfPOSLicenses.ToString(), "f") + "' WHERE config_name = 'POS_License'";
				string commandText2 = text;
				RecrodAffected = num;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected);
				num = (int)RecrodAffected;
				activityLog.TableName = "tblRCMSConfiguration";
				activityLog.SQL = text;
				activityLog.SQLType = "UPDATE";
				UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
				text = "UPDATE tblRCMSConfiguration SET config_value = '" + global::Utility.Utility.SymmetricEncryption.Encrypt(intNoOfReplicatedShopLicenses.ToString(), "f") + "' WHERE config_name = 'replicated_shop_license'";
				string commandText3 = text;
				RecrodAffected = num;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText3, null, ref RecrodAffected);
				num = (int)RecrodAffected;
				activityLog.TableName = "tblRCMSConfiguration";
				activityLog.SQL = text;
				activityLog.SQLType = "UPDATE";
				UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
				text = "UPDATE tblRCMSConfiguration SET config_value = '" + global::Utility.Utility.SymmetricEncryption.Encrypt(strLicenseType.ToString(), "f") + "' WHERE config_name = 'Version'";
				string commandText4 = text;
				RecrodAffected = num;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText4, null, ref RecrodAffected);
				num = (int)RecrodAffected;
				activityLog.TableName = "tblRCMSConfiguration";
				activityLog.SQL = text;
				activityLog.SQLType = "UPDATE";
				UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
				text = "UPDATE tblRCMSConfiguration SET config_value = '" + global::Utility.Utility.SymmetricEncryption.Encrypt(blnGLIntegration.ToString(), "f") + "' WHERE config_name = 'GLIntegration_License'";
				string commandText5 = text;
				RecrodAffected = num;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText5, null, ref RecrodAffected);
				num = (int)RecrodAffected;
				activityLog.TableName = "tblRCMSConfiguration";
				activityLog.SQL = text;
				activityLog.SQLType = "UPDATE";
				UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
				text = "UPDATE tblRCMSConfiguration SET config_value = '" + global::Utility.Utility.SymmetricEncryption.Encrypt(intNoOfOffLiinePOSLicenses.ToString(), "f") + "' WHERE config_name = 'OfflinePOS_License'";
				string commandText6 = text;
				RecrodAffected = num;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText6, null, ref RecrodAffected);
				num = (int)RecrodAffected;
				activityLog.TableName = "tblRCMSConfiguration";
				activityLog.SQL = text;
				activityLog.SQLType = "UPDATE";
				UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
				text = "UPDATE tblRCMSConfiguration SET config_value = '" + global::Utility.Utility.SymmetricEncryption.Encrypt(strLicenseModel, "f") + "' WHERE config_name = 'License_Model'";
				string commandText7 = text;
				RecrodAffected = num;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText7, null, ref RecrodAffected);
				num = (int)RecrodAffected;
				activityLog.TableName = "tblRCMSConfiguration";
				activityLog.SQL = text;
				activityLog.SQLType = "UPDATE";
				UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
				text = "UPDATE tblRCMSConfiguration SET config_value = '" + global::Utility.Utility.SymmetricEncryption.Encrypt(strDateKey, "f") + "' WHERE config_name = 'Subscription_Expire_Date'";
				string commandText8 = text;
				RecrodAffected = num;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText8, null, ref RecrodAffected);
				num = (int)RecrodAffected;
				activityLog.TableName = "tblRCMSConfiguration";
				activityLog.SQL = text;
				activityLog.SQLType = "UPDATE";
				UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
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
	}
}
