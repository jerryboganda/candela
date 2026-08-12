using System;
using System.Text;

namespace EncryptionClassLibrary.Encryption;

public class Data
{
	private byte[] _b;

	private int _MaxBytes;

	private int _MinBytes;

	private int _StepBytes;

	public static Encoding DefaultEncoding = Encoding.GetEncoding("Windows-1252");

	public Encoding Encoding;

	public bool IsEmpty
	{
		get
		{
			if (_b == null)
			{
				return true;
			}
			if (_b.Length == 0)
			{
				return true;
			}
			return false;
		}
	}

	public int StepBytes
	{
		get
		{
			return _StepBytes;
		}
		set
		{
			_StepBytes = value;
		}
	}

	public int StepBits
	{
		get
		{
			return checked(_StepBytes * 8);
		}
		set
		{
			_StepBytes = value / 8;
		}
	}

	public int MinBytes
	{
		get
		{
			return _MinBytes;
		}
		set
		{
			_MinBytes = value;
		}
	}

	public int MinBits
	{
		get
		{
			return checked(_MinBytes * 8);
		}
		set
		{
			_MinBytes = value / 8;
		}
	}

	public int MaxBytes
	{
		get
		{
			return _MaxBytes;
		}
		set
		{
			_MaxBytes = value;
		}
	}

	public int MaxBits
	{
		get
		{
			return checked(_MaxBytes * 8);
		}
		set
		{
			_MaxBytes = value / 8;
		}
	}

	public byte[] Bytes
	{
		get
		{
			checked
			{
				if (_MaxBytes > 0 && _b.Length > _MaxBytes)
				{
					byte[] array = new byte[_MaxBytes - 1 + 1];
					Array.Copy(_b, array, array.Length);
					_b = array;
				}
				if (_MinBytes > 0 && _b.Length < _MinBytes)
				{
					byte[] array2 = new byte[_MinBytes - 1 + 1];
					Array.Copy(_b, array2, _b.Length);
					_b = array2;
				}
				return _b;
			}
		}
		set
		{
			_b = value;
		}
	}

	public string Text
	{
		get
		{
			if (_b == null)
			{
				return "";
			}
			int num = Array.IndexOf(_b, (byte)0);
			if (num >= 0)
			{
				return Encoding.GetString(_b, 0, num);
			}
			return Encoding.GetString(_b);
		}
		set
		{
			_b = Encoding.GetBytes(value);
		}
	}

	public string Hex
	{
		get
		{
			return Utils.ToHex(_b);
		}
		set
		{
			_b = Utils.FromHex(value);
		}
	}

	public string Base64
	{
		get
		{
			return Utils.ToBase64(_b);
		}
		set
		{
			_b = Utils.FromBase64(value);
		}
	}

	public Data()
	{
		_MaxBytes = 0;
		_MinBytes = 0;
		_StepBytes = 0;
		Encoding = DefaultEncoding;
	}

	public Data(byte[] b)
	{
		_MaxBytes = 0;
		_MinBytes = 0;
		_StepBytes = 0;
		Encoding = DefaultEncoding;
		_b = b;
	}

	public Data(string s)
	{
		_MaxBytes = 0;
		_MinBytes = 0;
		_StepBytes = 0;
		Encoding = DefaultEncoding;
		Text = s;
	}

	public Data(string s, Encoding encoding)
	{
		_MaxBytes = 0;
		_MinBytes = 0;
		_StepBytes = 0;
		Encoding = DefaultEncoding;
		Encoding = encoding;
		Text = s;
	}

	public new string ToString()
	{
		return Text;
	}

	public string ToBase64()
	{
		return Base64;
	}

	public string ToHex()
	{
		return Hex;
	}
}
