using System.IO;
using System.Security.Cryptography;
using Microsoft.VisualBasic.CompilerServices;

namespace EncryptionClassLibrary.Encryption;

public class Symmetric
{
	public enum Provider
	{
		DES,
		RC2,
		Rijndael,
		TripleDES
	}

	private const string _DefaultIntializationVector = "%1Az=-@qT";

	private const int _BufferSize = 2048;

	private Data _data;

	private Data _key;

	private Data _iv;

	private SymmetricAlgorithm _crypto;

	private byte[] _EncryptedBytes;

	private bool _UseDefaultInitializationVector;

	public int KeySizeBytes
	{
		get
		{
			return _crypto.KeySize / 8;
		}
		set
		{
			_crypto.KeySize = checked(value * 8);
			_key.MaxBytes = value;
		}
	}

	public int KeySizeBits
	{
		get
		{
			return _crypto.KeySize;
		}
		set
		{
			_crypto.KeySize = value;
			_key.MaxBits = value;
		}
	}

	public Data Key
	{
		get
		{
			return _key;
		}
		set
		{
			_key = value;
			_key.MaxBytes = _crypto.LegalKeySizes[0].MaxSize / 8;
			_key.MinBytes = _crypto.LegalKeySizes[0].MinSize / 8;
			_key.StepBytes = _crypto.LegalKeySizes[0].SkipSize / 8;
		}
	}

	public Data IntializationVector
	{
		get
		{
			return _iv;
		}
		set
		{
			_iv = value;
			_iv.MaxBytes = _crypto.BlockSize / 8;
			_iv.MinBytes = _crypto.BlockSize / 8;
		}
	}

	private Symmetric()
	{
	}

	public Symmetric(Provider provider, bool useDefaultInitializationVector = true)
	{
		switch ((int)provider)
		{
		case 0:
			_crypto = new DESCryptoServiceProvider();
			break;
		case 1:
			_crypto = new RC2CryptoServiceProvider();
			break;
		case 2:
			_crypto = new RijndaelManaged();
			break;
		case 3:
			_crypto = new TripleDESCryptoServiceProvider();
			break;
		}
		Key = RandomKey();
		if (useDefaultInitializationVector)
		{
			IntializationVector = new Data("%1Az=-@qT");
		}
		else
		{
			IntializationVector = RandomInitializationVector();
		}
	}

	public Data RandomInitializationVector()
	{
		_crypto.GenerateIV();
		return new Data(_crypto.IV);
	}

	public Data RandomKey()
	{
		_crypto.GenerateKey();
		return new Data(_crypto.Key);
	}

	private void ValidateKeyAndIv(bool isEncrypting)
	{
		if (_key.IsEmpty)
		{
			if (!isEncrypting)
			{
				throw new CryptographicException("No key was provided for the decryption operation!");
			}
			_key = RandomKey();
		}
		if (_iv.IsEmpty)
		{
			if (!isEncrypting)
			{
				throw new CryptographicException("No initialization vector was provided for the decryption operation!");
			}
			_iv = RandomInitializationVector();
		}
		_crypto.Key = _key.Bytes;
		_crypto.IV = _iv.Bytes;
	}

	public Data Encrypt(Data d, Data key)
	{
		Key = key;
		return Encrypt(d);
	}

	public Data Encrypt(Data d)
	{
		MemoryStream memoryStream = new MemoryStream();
		ValidateKeyAndIv(isEncrypting: true);
		CryptoStream cryptoStream = new CryptoStream(memoryStream, _crypto.CreateEncryptor(), CryptoStreamMode.Write);
		cryptoStream.Write(d.Bytes, 0, d.Bytes.Length);
		cryptoStream.Close();
		memoryStream.Close();
		return new Data(memoryStream.ToArray());
	}

	public Data Encrypt(Stream s, Data key, Data iv)
	{
		IntializationVector = iv;
		Key = key;
		return Encrypt(s);
	}

	public Data Encrypt(Stream s, Data key)
	{
		Key = key;
		return Encrypt(s);
	}

	public Data Encrypt(Stream s)
	{
		MemoryStream memoryStream = new MemoryStream();
		byte[] buffer = new byte[2049];
		ValidateKeyAndIv(isEncrypting: true);
		CryptoStream cryptoStream = new CryptoStream(memoryStream, _crypto.CreateEncryptor(), CryptoStreamMode.Write);
		for (int num = s.Read(buffer, 0, 2048); num > 0; num = s.Read(buffer, 0, 2048))
		{
			cryptoStream.Write(buffer, 0, num);
		}
		cryptoStream.Close();
		memoryStream.Close();
		return new Data(memoryStream.ToArray());
	}

	public Data Decrypt(Data encryptedData, Data key)
	{
		Key = key;
		return Decrypt(encryptedData);
	}

	public Data Decrypt(Stream encryptedStream, Data key)
	{
		Key = key;
		return Decrypt(encryptedStream);
	}

	public Data Decrypt(Stream encryptedStream)
	{
		MemoryStream memoryStream = new MemoryStream();
		byte[] buffer = new byte[2049];
		ValidateKeyAndIv(isEncrypting: false);
		CryptoStream cryptoStream = new CryptoStream(encryptedStream, _crypto.CreateDecryptor(), CryptoStreamMode.Read);
		for (int num = cryptoStream.Read(buffer, 0, 2048); num > 0; num = cryptoStream.Read(buffer, 0, 2048))
		{
			memoryStream.Write(buffer, 0, num);
		}
		cryptoStream.Close();
		memoryStream.Close();
		return new Data(memoryStream.ToArray());
	}

	public Data Decrypt(Data encryptedData)
	{
		MemoryStream stream = new MemoryStream(encryptedData.Bytes, 0, encryptedData.Bytes.Length);
		checked
		{
			byte[] array = new byte[encryptedData.Bytes.Length - 1 + 1];
			ValidateKeyAndIv(isEncrypting: false);
			CryptoStream cryptoStream = new CryptoStream(stream, _crypto.CreateDecryptor(), CryptoStreamMode.Read);
			try
			{
				cryptoStream.Read(array, 0, encryptedData.Bytes.Length - 1);
			}
			catch (CryptographicException ex)
			{
				ProjectData.SetProjectError(ex);
				CryptographicException inner = ex;
				throw new CryptographicException("Unable to decrypt data. The provided key may be invalid.", inner);
			}
			finally
			{
				cryptoStream.Close();
			}
			return new Data(array);
		}
	}
}
