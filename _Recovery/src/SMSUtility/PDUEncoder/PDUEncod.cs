using System;
using System.IO.Ports;
using System.Threading;
using Microsoft.VisualBasic;

namespace PDUEncoder;

public class PDUEncod
{
	public string Resp = "";

	private string PDU = "";

	private string data = "";

	public string SendSMS(string Phone, string data)
	{
		PDU = SetPhInHex(Phone);
		data = MakeHex(data);
		PDU = "001101" + PDU + "00001D" + data;
		return PDU;
	}

	private string SetPhInHex(string phone)
	{
		string text = "";
		int length = phone.Length;
		string text2 = Strings.Format(length, "X2");
		text = ((!phone.Contains("+")) ? "81" : "91");
		if (length % 2 == 1)
		{
			phone += "F";
		}
		phone = InvertPhone(phone);
		phone = text2 + text + phone;
		return phone;
	}

	private string InvertPhone(string ph)
	{
		char[] array = ph.ToCharArray();
		char[] array2 = new char[array.Length];
		string text = "";
		for (int i = 0; i < ph.Length; i += 2)
		{
			array2[i] = array[i + 1];
			array2[i + 1] = array[i];
		}
		for (int i = 0; i < array2.Length; i++)
		{
			text += array2[i];
		}
		return text;
	}

	private string MakeHex(string data)
	{
		int length = data.Length;
		string text = Strings.Format(length, "X2");
		char[] array = data.ToCharArray();
		string text2 = "";
		char[] array2 = array;
		foreach (char c in array2)
		{
			text2 = CharToBits(c) + text2;
		}
		int num = 0;
		if (text2.Length % 8 != 0)
		{
			int num2 = 8 - text2.Length % 8;
			for (num = 1; num <= num2; num++)
			{
				text2 = "0" + text2;
			}
		}
		string text3 = "";
		for (num = text2.Length - 8; num >= 0; num -= 8)
		{
			text3 += BitsToHex(Strings.Mid(text2, num + 1, 8));
		}
		return text + text3;
	}

	private string CharToBits(char c)
	{
		if (c == '@')
		{
			return "0000000";
		}
		string text = "";
		int num = 0;
		for (num = 0; num <= 6; num++)
		{
			int num2 = Strings.Asc(c);
			int num3 = (int)Math.Pow(2.0, num);
			text = (((num2 & num3) <= 0) ? ("0" + text) : ("1" + text));
		}
		return text;
	}

	private string BitsToHex(string Bits)
	{
		int num = 0;
		int num2 = 0;
		for (num = 0; num <= Bits.Length - 1; num++)
		{
			int num3 = (int)Conversion.Val(Strings.Mid(Bits, num + 1, 1));
			int num4 = (int)Math.Pow(2.0, 7 - num);
			num2 += num3 * num4;
		}
		string text = "";
		return Strings.Format(num2, "X2");
	}

	public bool Response(string res, SerialPort pt)
	{
		bool result = true;
		int num = 0;
		while (!data.Contains(res))
		{
			if (data.Contains("Error"))
			{
				result = false;
				break;
			}
			Thread.Sleep(100);
			num++;
			if (num >= 4)
			{
				result = false;
				break;
			}
			data = pt.ReadExisting();
		}
		Resp = data;
		data = "";
		return result;
	}

	public void SendCmd(string cmd, string res, SerialPort pt)
	{
		do
		{
			pt.Write(cmd + "\r\n");
		}
		while (!Response(res, pt));
	}

	public int GetMsgIndex(string res)
	{
		string[] separator = new string[2] { "\r", "\n" };
		string[] array = res.Split(separator, StringSplitOptions.None);
		string[] array2 = new string[array.Length];
		int num = 0;
		try
		{
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i] != "")
				{
					array2[num] = array[i];
					num++;
				}
			}
			for (int i = 0; i < array2.Length; i++)
			{
				if (array2[i].Contains("+"))
				{
					res = array2[i];
					break;
				}
			}
			array = res.Split(':');
			num = Convert.ToInt32(array[1].Trim());
			array = null;
			array2 = null;
			res = null;
		}
		catch (Exception ex)
		{
			Console.Write(ex.Message);
		}
		return num;
	}
}
