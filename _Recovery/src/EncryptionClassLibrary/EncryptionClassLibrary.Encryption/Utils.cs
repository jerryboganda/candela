using System;
using System.Configuration;
using System.Diagnostics;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.VisualBasic.CompilerServices;

namespace EncryptionClassLibrary.Encryption;

internal class Utils
{
	[DebuggerNonUserCode]
	public Utils()
	{
	}

	internal static string ToHex(byte[] ba)
	{
		if (ba == null || ba.Length == 0)
		{
			return "";
		}
		StringBuilder stringBuilder = new StringBuilder();
		foreach (byte b in ba)
		{
			stringBuilder.Append($"{b:X2}");
		}
		return stringBuilder.ToString();
	}

	internal static byte[] FromHex(string hexEncoded)
	{
		if (hexEncoded == null || hexEncoded.Length == 0)
		{
			return null;
		}
		checked
		{
			try
			{
				int num = Convert.ToInt32((double)hexEncoded.Length / 2.0);
				byte[] array = new byte[num - 1 + 1];
				int num2 = num - 1;
				int num3 = 0;
				while (true)
				{
					int num4 = num3;
					int num5 = num2;
					if (num4 > num5)
					{
						break;
					}
					array[num3] = Convert.ToByte(hexEncoded.Substring(num3 * 2, 2), 16);
					num3++;
				}
				return array;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception innerException = ex;
				throw new FormatException("The provided string does not appear to be Hex encoded:" + Environment.NewLine + hexEncoded + Environment.NewLine, innerException);
			}
		}
	}

	internal static byte[] FromBase64(string base64Encoded)
	{
		if (base64Encoded == null || base64Encoded.Length == 0)
		{
			return null;
		}
		try
		{
			return Convert.FromBase64String(base64Encoded);
		}
		catch (FormatException ex)
		{
			ProjectData.SetProjectError(ex);
			FormatException innerException = ex;
			throw new FormatException("The provided string does not appear to be Base64 encoded:" + Environment.NewLine + base64Encoded + Environment.NewLine, innerException);
		}
	}

	internal static string ToBase64(byte[] b)
	{
		if (b == null || b.Length == 0)
		{
			return "";
		}
		return Convert.ToBase64String(b);
	}

	internal static string GetXmlElement(string xml, string element)
	{
		Match match = Regex.Match(xml, "<" + element + ">(?<Element>[^>]*)</" + element + ">", RegexOptions.IgnoreCase);
		if (match == null)
		{
			throw new Exception("Could not find <" + element + "></" + element + "> in provided Public Key XML.");
		}
		return match.Groups["Element"].ToString();
	}

	internal static string GetConfigString(string key, bool isRequired = true)
	{
		string text = ConfigurationManager.AppSettings.Get(key);
		if (Operators.CompareString(text, null, TextCompare: false) == 0)
		{
			if (isRequired)
			{
				throw new ConfigurationErrorsException("key <" + key + "> is missing from .config file");
			}
			return "";
		}
		return text;
	}

	internal static string WriteConfigKey(string key, string value)
	{
		string format = "<add key=\"{0}\" value=\"{1}\" />" + Environment.NewLine;
		return string.Format(format, key, value);
	}

	internal static string WriteXmlElement(string element, string value)
	{
		string format = "<{0}>{1}</{0}>" + Environment.NewLine;
		return string.Format(format, element, value);
	}

	internal static string WriteXmlNode(string element, bool isClosing = false)
	{
		string format = ((!isClosing) ? ("<{0}>" + Environment.NewLine) : ("</{0}>" + Environment.NewLine));
		return string.Format(format, element);
	}
}
