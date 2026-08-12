using System;
using System.Diagnostics;
using System.IO;
using System.IO.Ports;
using System.Security;
using System.Security.Permissions;
using System.Text;
using System.Threading;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Candela.PayECR;

public class ECR
{
	private class CSharpImpl
	{
		[DebuggerNonUserCode]
		public CSharpImpl()
		{
		}

		[Obsolete("Please refactor calling code to use normal Visual Basic assignment")]
		public static T __Assign<T>(ref T target, T value)
		{
			target = value;
			return value;
		}
	}

	private static string gs_com;

	private static int gi_baudRate;

	private static int gs_databits;

	private static Parity g_parity;

	private static StopBits g_stopbits;

	private static int gi_timeout;

	private int gi_buff_size;

	private SerialPort _serialPort;

	private static string LogPath;

	private static string ErrorLogPath;

	private static bool Do_Log;

	private static bool Do_Error_Log;

	private byte[] Abort;

	public bool _stop;

	public ECR(string _com, int _baudrate, int _databits, string _parity, string _stopbits, int _timeout, int _receive_buffer_size, string _log_path, bool _log, bool _error_log)
	{
		Abort = Encoding.ASCII.GetBytes("ABORT");
		_stop = false;
		if ((_com != null && Operators.CompareString(_com, "", TextCompare: false) != 0 && _com.ToUpper().Contains("COM")) ? true : false)
		{
			gs_com = _com;
		}
		else
		{
			gs_com = "COM1";
		}
		if ((_parity != null && Operators.CompareString(_parity, "", TextCompare: false) != 0) ? true : false)
		{
			switch (_parity)
			{
			case "NONE":
				g_parity = Parity.None;
				break;
			case "EVEN":
				g_parity = Parity.Even;
				break;
			case "MARK":
				g_parity = Parity.Mark;
				break;
			case "ODD":
				g_parity = Parity.Odd;
				break;
			case "SPACE":
				g_parity = Parity.Space;
				break;
			default:
				g_parity = Parity.None;
				break;
			}
		}
		else
		{
			g_parity = Parity.None;
		}
		if ((_stopbits != null && Operators.CompareString(_stopbits, "", TextCompare: false) != 0) ? true : false)
		{
			switch (_stopbits)
			{
			case "NONE":
				g_stopbits = StopBits.None;
				break;
			case "ONE":
				g_stopbits = StopBits.One;
				break;
			case "ONEPOINTFIVE":
				g_stopbits = StopBits.OnePointFive;
				break;
			case "TWO":
				g_stopbits = StopBits.Two;
				break;
			default:
				g_stopbits = StopBits.None;
				break;
			}
		}
		else
		{
			g_stopbits = StopBits.None;
		}
		if (_databits > 0)
		{
			gs_databits = _databits;
		}
		else
		{
			gs_databits = 8;
		}
		if (_baudrate > 0)
		{
			gi_baudRate = _baudrate;
		}
		else
		{
			gi_baudRate = 9600;
		}
		if (_timeout > 0)
		{
			gi_timeout = _timeout;
		}
		else
		{
			gi_timeout = 120000;
		}
		if (_receive_buffer_size > 0)
		{
			gi_buff_size = _receive_buffer_size;
		}
		else
		{
			gi_buff_size = 1000;
		}
		if (Operators.CompareString(_log_path, "", TextCompare: false) != 0)
		{
			if (IsWrite(_log_path))
			{
				LogPath = _log_path;
				ErrorLogPath = _log_path;
				Do_Log = _log;
				Do_Error_Log = _error_log;
			}
			else
			{
				Do_Log = false;
				Do_Error_Log = false;
			}
		}
		else
		{
			Do_Log = false;
			Do_Error_Log = false;
		}
	}

	public ECR(string _com, int _timeout, int _receive_buffer_size, string _log_path, bool _log, bool _error_log)
	{
		Abort = Encoding.ASCII.GetBytes("ABORT");
		_stop = false;
		if ((_com != null && Operators.CompareString(_com, "", TextCompare: false) != 0 && _com.ToUpper().Contains("COM")) ? true : false)
		{
			gs_com = _com;
		}
		else
		{
			gs_com = "COM1";
		}
		gi_baudRate = 9600;
		gs_databits = 8;
		g_parity = Parity.None;
		g_stopbits = StopBits.One;
		if (_timeout > 0)
		{
			gi_timeout = _timeout;
		}
		else
		{
			gi_timeout = 120000;
		}
		if (_receive_buffer_size > 0)
		{
			gi_buff_size = _receive_buffer_size;
		}
		else
		{
			gi_buff_size = 1000;
		}
		if (Operators.CompareString(_log_path, "", TextCompare: false) != 0)
		{
			if (IsWrite(_log_path))
			{
				LogPath = _log_path;
				ErrorLogPath = _log_path;
				Do_Log = _log;
				Do_Error_Log = _error_log;
			}
			else
			{
				Do_Log = false;
				Do_Error_Log = false;
			}
		}
		else
		{
			Do_Log = false;
			Do_Error_Log = false;
		}
	}

	public void SendReceive(string writedata, ref string readdata, ref int status_code, ref string status_remark, int receive_buffer_size)
	{
		try
		{
			using (CSharpImpl.__Assign(ref _serialPort, new SerialPort(gs_com, gi_baudRate, g_parity, gs_databits, g_stopbits)))
			{
				int num = 0;
				string text = "";
				text = "\u0002";
				status_code = 0;
				writedata += "\u0003";
				num = computeLRC(writedata);
				text = text + writedata + Conversions.ToString(Convert.ToChar(num));
				try
				{
					if (!_serialPort.IsOpen)
					{
						_serialPort.Open();
					}
					if (Enquiry(ref status_code, ref status_remark))
					{
						if (WriteToCOM(ref status_code, ref status_remark, text))
						{
							if (ReadFromCOM(ref status_code, ref status_remark, ref readdata))
							{
								_serialPort.Close();
							}
							else
							{
								_serialPort.Close();
							}
						}
						else
						{
							_serialPort.Close();
						}
					}
					else
					{
						_serialPort.Close();
					}
				}
				catch (TimeoutException ex2)
				{
					ProjectData.SetProjectError(ex2);
					TimeoutException ex3 = ex2;
					status_code = 4;
					status_remark = ex3.Message;
					ErrorLog(ex3.Message);
					ProjectData.ClearProjectError();
				}
			}
		}
		catch (Exception ex4)
		{
			ProjectData.SetProjectError(ex4);
			Exception ex5 = ex4;
			status_code = 4;
			status_remark = ex5.Message;
			ErrorLog(ex5.Message);
			ProjectData.ClearProjectError();
		}
	}

	private bool Enquiry(ref int status_code, ref string status_remark)
	{
		bool result = false;
		int num = 0;
		int num2 = 0;
		status_code = 0;
		_serialPort.WriteTimeout = 2000;
		_serialPort.ReadTimeout = 2000;
		while (num < 4)
		{
			num = checked(num + 1);
			try
			{
				if (num == 4)
				{
					status_code = 1;
					status_remark = "ENQ failed";
					_serialPort.Write("\u0004");
					Log("ENQ:-Write <EOT>");
					Thread.Sleep(1);
					break;
				}
				if (status_code == 1)
				{
					_serialPort.Write("\u0004");
					Log("ENQ:-Write <EOT>");
					Thread.Sleep(1);
				}
				_serialPort.Write("\u0005");
				Log("ENQ:-Write <ENQ>");
				num2 = _serialPort.ReadChar();
				if (_stop)
				{
					_serialPort.Write("ABORT");
					Log("WriteToCOM:-Write <ABORT>");
					break;
				}
				switch (num2)
				{
				case 6:
					num = 3;
					result = true;
					status_code = 0;
					status_remark = "ENQ Success";
					Log("ENQ:-Read <ACK> " + status_remark);
					goto end_IL_01bf;
				case 21:
					status_code = 1;
					status_remark = "ENQ failed";
					Log("ENQ:-Read <NAK> " + status_remark);
					break;
				default:
					Log("ENQ:-Read " + asciiOctets2String(Encoding.UTF8.GetBytes(num2.ToString())));
					break;
				}
			}
			catch (TimeoutException ex2)
			{
				ProjectData.SetProjectError(ex2);
				TimeoutException ex3 = ex2;
				status_code = 1;
				status_remark = ex3.Message;
				ErrorLog("ENQ- " + ex3.Message);
				ErrorLog("ENQ:- ENQ Timeout...");
				ProjectData.ClearProjectError();
			}
			continue;
			end_IL_01bf:
			break;
		}
		return result;
	}

	private bool WriteToCOM(ref int status_code, ref string status_remark, string writedata)
	{
		bool result = false;
		int num = 0;
		int num2 = 0;
		status_code = 0;
		_serialPort.WriteTimeout = gi_timeout;
		_serialPort.ReadTimeout = gi_timeout;
		while (num < 3)
		{
			num = checked(num + 1);
			try
			{
				if (status_code == 2)
				{
					_serialPort.Write("\u0004");
					Log("WriteToCOM:-Write <EOT>");
					Thread.Sleep(1);
				}
				_serialPort.Write(writedata);
				Log("WriteToCOM:-Write " + asciiOctets2String(Encoding.UTF8.GetBytes(writedata)));
				num2 = _serialPort.ReadChar();
				if (_stop)
				{
					_serialPort.Write("ABORT");
					Log("WriteToCOM:-Write <ABORT>");
					break;
				}
				switch (num2)
				{
				case 6:
					num = 3;
					result = true;
					status_code = 0;
					status_remark = "Write Sucess";
					Log("WriteToCOM:-Read <ACK> " + status_remark);
					goto end_IL_0189;
				case 21:
					result = false;
					status_code = 2;
					status_remark = "Write failed";
					Log("WriteToCOM:-Read <NAK> " + status_remark);
					break;
				default:
					Log("WriteToCOM:-Read " + asciiOctets2String(Encoding.UTF8.GetBytes(num2.ToString())));
					break;
				}
			}
			catch (TimeoutException ex2)
			{
				ProjectData.SetProjectError(ex2);
				TimeoutException ex3 = ex2;
				status_code = 2;
				status_remark = ex3.Message;
				ErrorLog("WriteToCOM:- " + ex3.Message);
				ProjectData.ClearProjectError();
			}
			continue;
			end_IL_0189:
			break;
		}
		return result;
	}

	private bool ReadFromCOM(ref int status_code, ref string status_remark, ref string readdata)
	{
		bool result = false;
		int num = 0;
		int num2 = 0;
		status_code = 0;
		_serialPort.WriteTimeout = gi_timeout;
		_serialPort.ReadTimeout = gi_timeout;
		int num3 = 0;
		checked
		{
			while (num3 == 0)
			{
				byte[] array = ((gi_buff_size <= 1000) ? new byte[1000] : new byte[gi_buff_size - 1 + 1]);
				while (_serialPort.BytesToRead < 1)
				{
					if (_stop)
					{
						_serialPort.Write("ABORT");
						Log("WriteToCOM:-Write <ABORT>");
						break;
					}
				}
				num2 = ((_serialPort.BytesToRead > 2) ? RcvData(array, 0, 1000) : _serialPort.ReadChar());
				num3 = 1;
				switch (num2)
				{
				case 5:
					Log("ReadFromCOM:-Read <ENQ>");
					_serialPort.Write("\u0006");
					Log("ReadFromCOM:-Write <ACK>");
					_serialPort.ReadTimeout = 2000;
					while (num < 3)
					{
						num++;
						try
						{
							num2 = RcvData(array, 0, 1000);
							readdata = Encoding.ASCII.GetString(array);
							try
							{
								Log("ReadFromCOM:-Read in Hex " + BitConverter.ToString(array, 0, num2).Replace("-", string.Empty));
							}
							catch (Exception ex2)
							{
								ProjectData.SetProjectError(ex2);
								Exception ex3 = ex2;
								ErrorLog(ex3.Message);
								ProjectData.ClearProjectError();
							}
							Log("ReadFromCOM:-Read " + asciiOctets2String(Encoding.UTF8.GetBytes(readdata.Replace("\0", string.Empty).Trim())));
							if (computeLRCforByte(array))
							{
								status_remark = "LRC OK";
								Log("ReadFromCOM:-" + status_remark);
								_serialPort.Write("\u0006");
								Log("ReadFromCOM:-Write <ACK>");
								readdata = readdata.Substring(1, num2 - 3);
								result = true;
								num = 3;
								status_code = 0;
								break;
							}
							status_remark = "LRC Error!";
							Log("ReadFromCOM:-" + status_remark);
							_serialPort.Write("\u0015");
							Log("ReadFromCOM:-Write <NAK>");
							_serialPort.ReadTimeout = 2000;
							status_code = 5;
							result = false;
						}
						catch (TimeoutException ex4)
						{
							ProjectData.SetProjectError(ex4);
							TimeoutException ex5 = ex4;
							status_code = 1;
							status_remark = ex5.Message;
							ErrorLog("ReadFromCOM:- " + ex5.Message);
							ProjectData.ClearProjectError();
						}
					}
					try
					{
						_serialPort.ReadTimeout = 2000;
						int num4 = _serialPort.ReadChar();
						if (num4 == 4)
						{
							status_remark = "EOT Sucess";
							Log("ReadFromCOM:-Read <EOT>");
						}
					}
					catch (Exception ex6)
					{
						ProjectData.SetProjectError(ex6);
						Exception ex7 = ex6;
						status_remark = "EOT Timeout- " + ex7.Message;
						ErrorLog("ReadFromCOM:- " + status_remark);
						ProjectData.ClearProjectError();
					}
					break;
				case 21:
					num = 3;
					result = false;
					status_code = 3;
					status_remark = " Read NAK";
					Log("ReadFromCOM:- <NAK>" + status_remark);
					break;
				default:
					Log("ReadFromCOM:- Read " + asciiOctets2String(Encoding.UTF8.GetBytes(num2.ToString())));
					_serialPort.Write("\u0006");
					num3 = 0;
					break;
				}
			}
			return result;
		}
	}

	private bool VerifyLRC(string orig_data, string rtn_data, int length)
	{
		bool flag = false;
		if ((rtn_data.IndexOf("R200") >= 0 && rtn_data.IndexOf("12\u0003") >= 0) ? true : false)
		{
			Log("LRC bypassed!");
			return true;
		}
		if (Convert.ToChar(orig_data.Substring(checked(length - 1), 1)) == Convert.ToChar(computeLRC(rtn_data)))
		{
			return true;
		}
		return false;
	}

	private int computeLRC(string str)
	{
		int num = 0;
		checked
		{
			int num2 = str.Length - 1;
			int num3 = 0;
			while (true)
			{
				int num4 = num3;
				int num5 = num2;
				if (num4 > num5)
				{
					break;
				}
				num ^= str[num3];
				num3++;
			}
			return num;
		}
	}

	private bool computeLRCforByte(byte[] str)
	{
		char c10 = '\u0002';
		char c11 = '\u0003';
		int num = -1;
		int num2 = -1;
		int num3 = 0;
		checked
		{
			int num4 = str.Length - 1;
			int num5 = 0;
			while (true)
			{
				int num6 = num5;
				int num7 = num4;
				if (num6 > num7)
				{
					break;
				}
				if (Strings.ChrW(str[num5]) == c10)
				{
					num = num5;
				}
				if (Strings.ChrW(str[num5]) == c11)
				{
					num2 = num5;
				}
				if ((num5 > num && num2 < 0) ? true : false)
				{
					num3 ^= str[num5];
				}
				if (num5 == num2)
				{
					num3 ^= str[num2];
					break;
				}
				num5++;
			}
			if (num3 == str[num2 + 1])
			{
				return true;
			}
			return false;
		}
	}

	private int RcvData(byte[] rcvBuff, int offset, int MaxBytes)
	{
		int num = 0;
		int num2 = 0;
		while (true)
		{
			if ((num == _serialPort.BytesToRead && num >= 4) ? true : false)
			{
				return (num2 >= MaxBytes) ? _serialPort.Read(rcvBuff, offset, MaxBytes) : _serialPort.Read(rcvBuff, offset, num);
			}
			num = _serialPort.BytesToRead;
			Thread.Sleep(100);
		}
		int result;
		return result;
	}

	private void logreport(string message)
	{
	}

	private void logevent(string message)
	{
	}

	private static void Log(string outStr)
	{
		if (!Do_Log || LogPath.Length < 3)
		{
			return;
		}
		try
		{
			if (!Directory.Exists(LogPath))
			{
				Directory.CreateDirectory(LogPath);
			}
			DateTime dateTime = default(DateTime);
			dateTime = DateTime.Now;
			string text = $"{dateTime.Year:0000}{dateTime.Month:00}{dateTime.Day:00}";
			string path = LogPath + "/L_P_" + text + ".txt";
			string value = dateTime.ToLongTimeString() + " " + outStr;
			using StreamWriter streamWriter = File.AppendText(path);
			streamWriter.WriteLine(value);
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ProjectData.ClearProjectError();
		}
	}

	private static void ErrorLog(string outStr)
	{
		if (!Do_Error_Log)
		{
			return;
		}
		try
		{
			if (!Directory.Exists(ErrorLogPath))
			{
				Directory.CreateDirectory(ErrorLogPath);
			}
			DateTime dateTime = default(DateTime);
			dateTime = DateTime.Now;
			string text = $"{dateTime.Year:0000}{dateTime.Month:00}{dateTime.Day:00}";
			string path = ErrorLogPath + "/E_P_" + text + ".txt";
			string value = dateTime.ToLongTimeString() + " " + outStr;
			using StreamWriter streamWriter = File.AppendText(path);
			streamWriter.WriteLine(value);
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Exception ex3 = ex2;
			ProjectData.ClearProjectError();
		}
	}

	private bool IsWrite(string as_path)
	{
		FileIOPermission fileIOPermission = new FileIOPermission(FileIOPermissionAccess.Write, as_path);
		bool result;
		try
		{
			fileIOPermission.Demand();
			result = true;
		}
		catch (SecurityException ex2)
		{
			ProjectData.SetProjectError(ex2);
			SecurityException ex3 = ex2;
			result = false;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static string asciiOctets2String(byte[] bytes)
	{
		checked
		{
			string result;
			try
			{
				StringBuilder stringBuilder = new StringBuilder(bytes.Length);
				char[] array = Encoding.UTF8.GetString(bytes).ToCharArray();
				foreach (char c10 in array)
				{
					switch (c10)
					{
					case '\0':
						stringBuilder.Append("<NUL>");
						continue;
					case '\u0001':
						stringBuilder.Append("<SOH>");
						continue;
					case '\u0002':
						stringBuilder.Append("<STX>");
						continue;
					case '\u0003':
						stringBuilder.Append("<ETX>");
						continue;
					case '\u0004':
						stringBuilder.Append("<EOT>");
						continue;
					case '\u0005':
						stringBuilder.Append("<ENQ>");
						continue;
					case '\u0006':
						stringBuilder.Append("<ACK>");
						continue;
					case '\a':
						stringBuilder.Append("<BEL>");
						continue;
					case '\b':
						stringBuilder.Append("<BS>");
						continue;
					case '\t':
						stringBuilder.Append("<HT>");
						continue;
					case '\n':
						stringBuilder.Append("<LF>");
						continue;
					case '\v':
						stringBuilder.Append("<VT>");
						continue;
					case '\f':
						stringBuilder.Append("<FF>");
						continue;
					case '\r':
						stringBuilder.Append("<CR>");
						continue;
					case '\u000e':
						stringBuilder.Append("<SO>");
						continue;
					case '\u000f':
						stringBuilder.Append("<SI>");
						continue;
					case '\u0010':
						stringBuilder.Append("<DLE>");
						continue;
					case '\u0011':
						stringBuilder.Append("<DC1>");
						continue;
					case '\u0012':
						stringBuilder.Append("<DC2>");
						continue;
					case '\u0013':
						stringBuilder.Append("<DC3>");
						continue;
					case '\u0014':
						stringBuilder.Append("<DC4>");
						continue;
					case '\u0015':
						stringBuilder.Append("<NAK>");
						continue;
					case '\u0016':
						stringBuilder.Append("<SYN>");
						continue;
					case '\u0017':
						stringBuilder.Append("<ETB>");
						continue;
					case '\u0018':
						stringBuilder.Append("<CAN>");
						continue;
					case '\u0019':
						stringBuilder.Append("<EM>");
						continue;
					case '\u001a':
						stringBuilder.Append("<SUB>");
						continue;
					case '\u001b':
						stringBuilder.Append("<ESC>");
						continue;
					case '\u001c':
						stringBuilder.Append("<FS>");
						continue;
					case '\u001d':
						stringBuilder.Append("<GS>");
						continue;
					case '\u001e':
						stringBuilder.Append("<RS>");
						continue;
					case '\u001f':
						stringBuilder.Append("<US>");
						continue;
					case '\u007f':
						stringBuilder.Append("<DEL>");
						continue;
					}
					if (c10 > '\u007f')
					{
						stringBuilder.AppendFormat("\\u{0:X4}", (ushort)unchecked((int)c10));
					}
					else
					{
						stringBuilder.Append(c10);
					}
				}
				result = stringBuilder.ToString();
			}
			catch (Exception ex2)
			{
				ProjectData.SetProjectError(ex2);
				Exception ex3 = ex2;
				result = "";
				ProjectData.ClearProjectError();
			}
			return result;
		}
	}
}
