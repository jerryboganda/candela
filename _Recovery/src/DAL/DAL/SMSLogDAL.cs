using System;
using System.Collections.Specialized;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Net;
using System.ServiceModel;
using System.Text;
using System.Web;
using DAL.ZongSmsService;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace DAL;
public class SMSLogDAL
{
	private int FailedCount;

	private int SuccessCount;

	public SMSLogDAL()
	{
		FailedCount = 0;
		SuccessCount = 0;
	}

	public DataTable SMSSendToRecipients(string strCondition = "")
	{
		try
		{
			string selectCommandText = " SELECT     SMS_id , SMS_Number , SMS_Text , Send_Status    FROM         tblSMSLog where Send_status =  'false' and len(sms_number) > 7 ";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetSMSConfigurationList.ToString());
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

	public void UpdateStatus(string SMSId, bool SmsNotSendBit, SqlTransaction Trans)
	{
		try
		{
			string text = "UPDATE TblSMSLog SET ";
			text = ((!SmsNotSendBit) ? (text + " Send_Status = null ") : (text + " Send_Status = 'True' "));
			text = text + " WHERE SMS_id = '" + SMSId + "'";
			string commandText = text;
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(Trans, CommandType.Text, commandText, null, ref RecrodAffected));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public bool SendSMSToRecipientsFromAPi(string UserName, string Password, string PhoneNumber, string MessageText, bool Unicode = false, bool multiMessage = false, string CompanyName = "Lumensoft", string Path = "", bool NewSMSAPI = true, string Language = "English")
	{
		HttpWebResponse httpWebResponse = null;
		try
		{
			string text = "http://69.64.74.216";
			if (NewSMSAPI)
			{
				string text2 = readHtmlPage(UserName.ToString(), Password.ToString(), MessageText.ToString(), PhoneNumber.ToString(), CompanyName.ToString(), Language.ToString());
				writeFile(text2.ToString(), Path.ToString());
				if (text2.Contains("<response>Insufficient Credit in account for this SMS.</response>"))
				{
					throw new Exception("Insufficient Credit in account for this SMS.");
				}
				if (text2.Contains("<response>Customer account has expired.</response>"))
				{
					throw new Exception("Your SMS Account has been Expired, Contact Lumensoft for Account Renewal");
				}
				if (text2.Contains("<response>Invalid Destination Number, Please Check Format i-e 92345xxxxxxx</response>"))
				{
					throw new Exception("Cell number you entered is not Correct");
				}
				if (!text2.Contains("<type>Success</type>"))
				{
					return false;
				}
			}
			else
			{
				try
				{
					MessageText = HttpUtility.UrlEncode(MessageText.ToString());
					string requestUriString = ((!multiMessage) ? (text + "/my/api/sms-http.php?username=" + UserName.ToString().Trim() + "&password=" + Password.ToString().Trim() + "&code=92&number=" + PhoneNumber.ToString().Trim() + "&msg=" + MessageText.ToString().Trim() + "") : ((!Unicode) ? (text + "/my/api/sms-http-multi.php?un=" + UserName.ToString() + "&pass=" + Password.ToString() + "&code=92&numb=" + PhoneNumber.ToString() + ",&msg=" + MessageText + "&mt=1") : (text + "/my/api/sms-http.php?username=" + UserName.ToString().Trim() + "&password=" + Password.ToString().Trim() + "&code=92&number=" + PhoneNumber.ToString().Trim() + "&msg=" + MessageText.ToString().Trim() + "&unicode=1")));
					HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(requestUriString);
					httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse();
					if (Operators.CompareString(httpWebResponse.StatusDescription, "OK", TextCompare: true) != 0)
					{
						return false;
					}
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					throw ex2;
				}
				finally
				{
					httpWebResponse.Close();
				}
			}
			return true;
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

	public string SendSMSToRecipientsFromBizSMSAPi(string UserName, string Password, string[] PhoneNumbers, string MessageText, bool Unicode = false, bool multiMessage = false, string CompanyName = "Lumensoft", string Path = "", bool NewSMSAPI = true, string Language = "English")
	{
		HttpWebResponse httpWebResponse = null;
		string text = "";
		checked
		{
			try
			{
				string text2 = "http://mass.bizsms.pk";
				try
				{
					string text3 = "";
					CompanyName = HttpUtility.UrlEncode(CompanyName);
					MessageText = HttpUtility.UrlEncode(MessageText.ToString());
					foreach (string text4 in PhoneNumbers)
					{
						text3 = text4.Trim().Replace("-", "").Replace(" ", "")
							.Replace(".", "");
						string requestUriString = text2 + "/api-send-branded-sms.aspx?username=" + UserName.ToString().Trim() + "&pass=" + Password.ToString().Trim() + "&text=" + MessageText + "&masking=" + CompanyName + "&destinationnum=" + text3.TrimEnd(',') + "&language=" + Language.ToString().Trim();
						HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(requestUriString);
						httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse();
						string empty = string.Empty;
						using (StreamReader streamReader = new StreamReader(httpWebResponse.GetResponseStream()))
						{
							while (~streamReader.Read() != 0)
							{
								empty = streamReader.ReadLine();
								if (empty.Contains("lblmessage"))
								{
									string text5 = "<span id=\"lblmessage\">";
									int num = empty.IndexOf(text5) + text5.Length;
									string value = "</span>";
									int num2 = empty.IndexOf(value);
									text = empty.Substring(num, num2 - num);
								}
							}
						}
						if (text.Contains("SMS Failed To Send"))
						{
							string text6 = "SMS Failed To Send";
							int num3 = text.IndexOf(text6) + text6.Length;
							int length = text.Length;
							FailedCount = (int)(FailedCount + Convert.ToInt64(text.Substring(num3, length - num3)));
						}
						if (text.Contains("SMS Sent Successfully"))
						{
							string value2 = "SMS Sent Successfully";
							int num4 = 0;
							int num5 = text.IndexOf(value2);
							if (num5 != 0)
							{
								SuccessCount = (int)(SuccessCount + Convert.ToInt64(text.Substring(num4, num5 - num4)));
							}
						}
					}
					if ((FailedCount > 0) | (SuccessCount > 0))
					{
						text = Conversions.ToString(SuccessCount) + " SMS Sent Successfully. SMS Failed To Send " + Conversions.ToString(FailedCount);
					}
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					throw ex2;
				}
				finally
				{
					httpWebResponse.Close();
				}
				return text;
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
	}

	public object SendSmsUsingZong(string UserName, string Password, string Number, string Message, string Language)
	{
		object result;
		try
		{
			BasicHttpBinding binding = new BasicHttpBinding();
			EndpointAddress remoteAddress = new EndpointAddress("http://cbs.zong.com.pk/ReachCWSv2/CorporateSMS.svc");
			CorporateCBSClient corporateCBSClient = new CorporateCBSClient(binding, remoteAddress);
			QuickSMSResquest quickSMSResquest = new QuickSMSResquest();
			string systemConfigurationValue = global::Utility.Utility.GetSystemConfigurationValue("BrandName");
			string uniCode = ((Operators.CompareString(Language, "English", TextCompare: true) != 0) ? "1" : "0");
			quickSMSResquest.loginId = UserName;
			quickSMSResquest.loginPassword = Password;
			quickSMSResquest.Mask = systemConfigurationValue;
			quickSMSResquest.Destination = Number;
			quickSMSResquest.Message = Message;
			quickSMSResquest.UniCode = uniCode;
			quickSMSResquest.ShortCodePrefered = "n";
			string text = corporateCBSClient.QuickSMS(quickSMSResquest);
			result = text;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			result = ex2.Message;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public object SendSmsUsingZongBulk(string BulkNumbers, string Message, string Language)
	{
		checked
		{
			object result;
			try
			{
				BasicHttpBinding binding = new BasicHttpBinding();
				EndpointAddress remoteAddress = new EndpointAddress("http://cbs.zong.com.pk/ReachCWSv2/CorporateSMS.svc");
				CorporateCBSClient corporateCBSClient = new CorporateCBSClient(binding, remoteAddress);
				string uniCode = ((Operators.CompareString(Language, "English", TextCompare: true) != 0) ? "1" : "0");
				BulkSMSResquest bulkSMSResquest = new BulkSMSResquest();
				bulkSMSResquest.loginId = global::Utility.Utility.GetSystemConfigurationValue("SMSAPIUserName");
				bulkSMSResquest.loginPassword = global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("SMSAPIPassword"), "f");
				bulkSMSResquest.CampaignName = CBOCollectionDAL.GetServerDateTime().ToString("MM/dd/yyyy hh:mm:ss tt");
				bulkSMSResquest.Mask = global::Utility.Utility.GetSystemConfigurationValue("BrandName");
				bulkSMSResquest.Message = Message;
				bulkSMSResquest.UniCode = uniCode;
				bulkSMSResquest.CampaignDate = CBOCollectionDAL.GetServerDateTime().AddMinutes(5.0).ToString("MM/dd/yyyy hh:mm:ss tt");
				bulkSMSResquest.ShortCodePrefered = "n";
				numbersList[] array = new numbersList[0];
				string[] array2 = BulkNumbers.Split(',');
				string[] array3 = array2;
				foreach (string text in array3)
				{
					numbersList numbersList2 = new numbersList();
					numbersList2.Number = text.Trim();
					array = (numbersList[])Utils.CopyArray(array, new numbersList[array.Length + 1]);
					array[array.Length - 1] = numbersList2;
				}
				bulkSMSResquest.lstNL = array;
				string text2 = corporateCBSClient.BulkSMS(bulkSMSResquest);
				result = text2;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				result = ex2.Message;
				ProjectData.ClearProjectError();
			}
			return result;
		}
	}

	public object FetchZongSmsAccountBalance()
	{
		object result;
		try
		{
			BasicHttpBinding binding = new BasicHttpBinding();
			EndpointAddress remoteAddress = new EndpointAddress("http://cbs.zong.com.pk/ReachCWSv2/CorporateSMS.svc");
			CorporateCBSClient corporateCBSClient = new CorporateCBSClient(binding, remoteAddress);
			CounterRequest counterRequest = new CounterRequest();
			counterRequest.loginId = global::Utility.Utility.GetSystemConfigurationValue("SMSAPIUserName");
			counterRequest.loginPassword = global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("SMSAPIPassword"), "f");
			CounterResponse[] accountSummary = corporateCBSClient.GetAccountSummary(counterRequest);
			int num = 0;
			if ((accountSummary != null && accountSummary.Length > 0) ? true : false)
			{
				num = checked((int)Convert.ToInt64(accountSummary[0].Total_Balance));
			}
			result = num;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			result = -1;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public string SendSMSToUsingSMSBundleService(string UserName, string Password, string PhoneNumber, string MessageText, bool Unicode = false, bool multiMessage = false, string CompanyName = "Lumensoft", string Path = "", bool NewSMSAPI = true, string Language = "English")
	{
		HttpWebResponse httpWebResponse = null;
		string text = string.Empty;
		string result = default(string);
		try
		{
			if (!Unicode)
			{
				CompanyName = HttpUtility.UrlEncode(CompanyName);
				using (WebClient webClient = new WebClient())
				{
					NameValueCollection nameValueCollection = new NameValueCollection();
					nameValueCollection["Username"] = UserName;
					nameValueCollection["Password"] = Password;
					nameValueCollection["From"] = CompanyName;
					nameValueCollection["To"] = PhoneNumber;
					nameValueCollection["Message"] = HttpUtility.UrlEncode(MessageText);
					byte[] bytes = webClient.UploadValues("https://portal.smsbundles.com/sendsms_post.html", "POST", nameValueCollection);
					text = Encoding.ASCII.GetString(bytes);
				}
				result = text;
				return result;
			}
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
		return result;
	}

	public static string encode(string str)
	{
		UTF8Encoding uTF8Encoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: true);
		byte[] bytes = uTF8Encoding.GetBytes(str);
		return str.Replace(" ", "+");
	}

	public void writeFile(string str, string path)
	{
		try
		{
			string text = "";
			if (!File.Exists(path + "\\SentSMSLog.txt"))
			{
				FileStream fileStream = new FileStream(path + "\\SentSMSLog.txt", FileMode.Create, FileAccess.ReadWrite);
				fileStream.Flush();
				fileStream.Close();
				fileStream.Dispose();
				using StreamWriter streamWriter = new StreamWriter(path + "\\SentSMSLog.txt");
				streamWriter.Write(str.ToString());
				streamWriter.Close();
				return;
			}
			using StreamWriter streamWriter2 = new StreamWriter(path + "\\SentSMSLog.txt", append: true);
			streamWriter2.WriteLine(str.ToString());
			streamWriter2.Close();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public string readHtmlPage(string USErName, string password, string MessageText, string number, string CompanyName, string Language)
	{
		string result;
		try
		{
			string requestUriString = "http://www.sms4connect.com/api/sendsms.php/sendsms/url";
			string text = "";
			CompanyName = HttpUtility.UrlEncode(CompanyName.ToString());
			string text2 = HttpUtility.UrlEncode(MessageText.ToString());
			string text3 = "id=" + USErName.ToString() + "&pass=" + password.ToString() + "&msg=" + text2 + "&to=" + number + "&mask=" + CompanyName.ToString() + "&type=xml&lang=" + Language;
			StreamWriter streamWriter = null;
			HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(requestUriString);
			httpWebRequest.Method = "POST";
			ServicePointManager.Expect100Continue = false;
			httpWebRequest.ContentLength = Encoding.UTF8.GetByteCount(text3);
			httpWebRequest.ContentType = "application/x-www-form-urlencoded";
			try
			{
				streamWriter = new StreamWriter(httpWebRequest.GetRequestStream());
				streamWriter.Write(text3);
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				result = ex2.Message;
				ProjectData.ClearProjectError();
				goto end_IL_0002;
			}
			finally
			{
				streamWriter.Close();
			}
			HttpWebResponse httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse();
			using (StreamReader streamReader = new StreamReader(httpWebResponse.GetResponseStream()))
			{
				text = streamReader.ReadToEnd();
			}
			result = text;
			end_IL_0002:;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			if (ex4.ToString().Contains("The remote server returned an error"))
			{
				throw new Exception("Please rewrite connection file.");
			}
			throw ex4;
		}
		return result;
	}

	public int ReadCurrentBalanceOfSMS(string UserName, string Password, string CompanyName)
	{
		try
		{
			int result = 0;
			string requestUriString = "http://sms4connect.com/api/sendsms.php/balance/status?id=" + UserName.ToString() + "&pass=" + Password.ToString() + "";
			HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(requestUriString);
			httpWebRequest.Method = "POST";
			string empty = string.Empty;
			HttpWebResponse httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse();
			using (StreamReader streamReader = new StreamReader(httpWebResponse.GetResponseStream()))
			{
				while (~streamReader.Read() != 0)
				{
					empty = streamReader.ReadLine();
					if (empty.Contains("response"))
					{
						result = checked((int)Convert.ToInt64(empty.ToString().Substring(empty.ToString().IndexOf(">") + 1, empty.ToString().IndexOf("/") - empty.ToString().IndexOf(">") - 2)));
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

	public int ReadCurrentBalanceOfHoboTechSMS(string UserName, string Password, string CompanyName)
	{
		try
		{
			int result = 0;
			string requestUriString = "https://portal.smsbundles.com/request_balance_sms.html?Username=" + UserName.ToString() + "&Password=" + Password.ToString() + "";
			HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(requestUriString);
			httpWebRequest.Method = "POST";
			string empty = string.Empty;
			HttpWebResponse httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse();
			using (StreamReader streamReader = new StreamReader(httpWebResponse.GetResponseStream()))
			{
				while (~streamReader.Read() != 0)
				{
					empty = streamReader.ReadLine();
					if (empty.Contains("SMS"))
					{
						result = checked((int)Convert.ToInt64(Strings.Left(empty, empty.IndexOf("<") - 2).Split(' ')[4].ToString()));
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

	public int ReadCurrentBalanceOfBizSMS(string UserName, string Password)
	{
		HttpWebResponse httpWebResponse = null;
		checked
		{
			try
			{
				int result = 0;
				string requestUriString = "http://api.bizsms.pk/api-balance-enquiry.aspx?username=" + UserName.ToString().Trim() + "&pass=" + Password.ToString().Trim();
				HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(requestUriString);
				string empty = string.Empty;
				httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse();
				using (StreamReader streamReader = new StreamReader(httpWebResponse.GetResponseStream()))
				{
					while (~streamReader.Read() != 0)
					{
						empty = streamReader.ReadLine();
						if (empty.Contains("lblMessage"))
						{
							if (empty.Contains("Your Package Has Been Expire") | empty.Contains("Invalid Username or Password"))
							{
								throw new Exception("Either your SMS package has been expired or you have provided invalid user name or password");
							}
							string value = ":";
							int num = empty.IndexOf(value) + 1;
							string value2 = "</span>";
							int num2 = empty.IndexOf(value2);
							string text = empty.Substring(num, num2 - num);
							result = (int)Convert.ToInt64(text.ToString());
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
			finally
			{
				httpWebResponse.Close();
			}
		}
	}

	/// <summary>
	///  This Function is used to get package expiry date from new SMS service API.
	///  </summary>
	/// <param name="UserName"></param>
	/// <param name="Password"></param>
	/// <returns></returns>
	/// <remarks></remarks>
	public string PackageExpiryOfBizSMS(string UserName, string Password)
	{
		HttpWebResponse httpWebResponse = null;
		checked
		{
			try
			{
				string result = "";
				string requestUriString = "http://api.bizsms.pk/api-expiry-enquiry.aspx?username=" + UserName.ToString().Trim() + "&pass=" + Password.ToString().Trim();
				HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(requestUriString);
				string empty = string.Empty;
				httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse();
				using (StreamReader streamReader = new StreamReader(httpWebResponse.GetResponseStream()))
				{
					while (~streamReader.Read() != 0)
					{
						empty = streamReader.ReadLine();
						if (empty.Contains("lblMessage"))
						{
							if (empty.Contains("Your Package Has Been Expire") | empty.Contains("Invalid Username or Password"))
							{
								throw new Exception("Either your SMS package has been expired or you have provided invalid user name or password");
							}
							string value = ":";
							int num = empty.IndexOf(value) + 1;
							string value2 = "</span>";
							int num2 = empty.IndexOf(value2);
							result = empty.Substring(num, num2 - num);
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
			finally
			{
				httpWebResponse.Close();
			}
		}
	}

	public string SendAtPortedBizSMSAPi(string UserName, string Password, string[] PhoneNumbers, string MessageText, bool Unicode = false, bool multiMessage = false, string CompanyName = "Lumensoft", string Path = "", bool NewSMSAPI = true, string Language = "English", int Network = 0)
	{
		HttpWebResponse httpWebResponse = null;
		string text = "";
		checked
		{
			try
			{
				string text2 = "http://api.bizsms.pk";
				try
				{
					string text3 = "";
					foreach (string text4 in PhoneNumbers)
					{
						text3 = text4.Trim().Replace("-", "").Replace(" ", "")
							.Replace(".", "");
						string requestUriString = text2 + "/api-mnp-send-branded-sms.aspx?username=" + UserName.ToString().Trim() + "&pass=" + Password.ToString().Trim() + "&text=" + MessageText + "&masking=" + CompanyName + "&destinationnum=" + text3.TrimEnd(',') + "&language=English&network=" + Network + "";
						HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(requestUriString);
						httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse();
						string empty = string.Empty;
						using (StreamReader streamReader = new StreamReader(httpWebResponse.GetResponseStream()))
						{
							while (~streamReader.Read() != 0)
							{
								empty = streamReader.ReadLine();
								if (empty.Contains("lblmessage"))
								{
									string text5 = "<span id=\"lblmessage\">";
									int num = empty.IndexOf(text5) + text5.Length;
									string value = "</span>";
									int num2 = empty.IndexOf(value);
									text = empty.Substring(num, num2 - num);
								}
							}
						}
						if (text.Contains("SMS Failed To Send"))
						{
							string text6 = "SMS Failed To Send";
							int num3 = text.IndexOf(text6) + text6.Length;
							int length = text.Length;
							FailedCount = (int)(FailedCount + Convert.ToInt64(text.Substring(num3, length - num3)));
						}
						if (text.Contains("SMS Sent Successfully"))
						{
							string value2 = "SMS Sent Successfully";
							int num4 = 0;
							int num5 = text.IndexOf(value2);
							if (num5 != 0)
							{
								SuccessCount = (int)(SuccessCount + Convert.ToInt64(text.Substring(num4, num5 - num4)));
							}
						}
					}
					if ((FailedCount > 0) | (SuccessCount > 0))
					{
						text = Conversions.ToString(SuccessCount) + " SMS Sent Successfully. SMS Failed To Send " + Conversions.ToString(FailedCount);
					}
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					throw ex2;
				}
				finally
				{
					httpWebResponse.Close();
				}
				return text;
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
	}
}
