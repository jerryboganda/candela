using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace Candela;

public class TLVCls
{
	private byte[] Seller;

	private byte[] VatNo;

	private byte[] dateTime;

	private byte[] Total;

	private byte[] Tax;

	public TLVCls(string Seller, string TaxNo, string dateTime, double Total, double Tax)
	{
		this.Seller = Encoding.UTF8.GetBytes(Seller);
		VatNo = Encoding.UTF8.GetBytes(TaxNo);
		this.dateTime = Encoding.UTF8.GetBytes(dateTime.ToString());
		this.Total = Encoding.UTF8.GetBytes(Total.ToString());
		this.Tax = Encoding.UTF8.GetBytes(Tax.ToString());
	}

	private string getasText(int Tag, byte[] Value)
	{
		return Tag.ToString("X2") + Value.Length.ToString("X2") + BitConverter.ToString(Value).Replace("-", string.Empty);
	}

	private byte[] getBytes(int id, byte[] Value)
	{
		checked
		{
			byte[] array = new byte[2 + Value.Length - 1 + 1];
			array[0] = (byte)id;
			array[1] = (byte)Value.Length;
			Value.CopyTo(array, 2);
			return array;
		}
	}

	private string getString()
	{
		string text = "";
		text += getasText(1, Seller);
		text += getasText(2, VatNo);
		text += getasText(3, dateTime);
		text += getasText(4, Total);
		return text + getasText(5, Tax);
	}

	public override string ToString()
	{
		return getString();
	}

	public string ToBase64()
	{
		List<byte> list = new List<byte>();
		list.AddRange(getBytes(1, Seller));
		list.AddRange(getBytes(2, VatNo));
		list.AddRange(getBytes(3, dateTime));
		list.AddRange(getBytes(4, Total));
		list.AddRange(getBytes(5, Tax));
		return Convert.ToBase64String(list.ToArray());
	}

	public Bitmap toQrCode(int width = 250, int height = 250)
	{
		Bitmap result = default(Bitmap);
		return result;
	}
}
