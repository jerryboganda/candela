using System;
using System.IO;
using System.Security;
using System.Security.Cryptography;
using System.Security.Principal;
using System.Text;
using Microsoft.VisualBasic.CompilerServices;

namespace EncryptionClassLibrary.Encryption;

public class Asymmetric
{
	public class PublicKey
	{
		public string Modulus;

		public string Exponent;

		public PublicKey()
		{
		}

		public PublicKey(string KeyXml)
		{
			LoadFromXml(KeyXml);
		}

		public void LoadFromConfig()
		{
			Modulus = Utils.GetConfigString("PublicKey.Modulus");
			Exponent = Utils.GetConfigString("PublicKey.Exponent");
		}

		public string ToConfigSection()
		{
			StringBuilder stringBuilder = new StringBuilder();
			StringBuilder stringBuilder2 = stringBuilder;
			stringBuilder2.Append(Utils.WriteConfigKey("PublicKey.Modulus", Modulus));
			stringBuilder2.Append(Utils.WriteConfigKey("PublicKey.Exponent", Exponent));
			stringBuilder2 = null;
			return stringBuilder.ToString();
		}

		public void ExportToConfigFile(string filePath)
		{
			StreamWriter streamWriter = new StreamWriter(filePath, append: false);
			streamWriter.Write(ToConfigSection());
			streamWriter.Close();
		}

		public void LoadFromXml(string keyXml)
		{
			Modulus = Utils.GetXmlElement(keyXml, "Modulus");
			Exponent = Utils.GetXmlElement(keyXml, "Exponent");
		}

		public RSAParameters ToParameters()
		{
			return new RSAParameters
			{
				Modulus = Convert.FromBase64String(Modulus),
				Exponent = Convert.FromBase64String(Exponent)
			};
		}

		public string ToXml()
		{
			StringBuilder stringBuilder = new StringBuilder();
			StringBuilder stringBuilder2 = stringBuilder;
			stringBuilder2.Append(Utils.WriteXmlNode("RSAKeyValue"));
			stringBuilder2.Append(Utils.WriteXmlElement("Modulus", Modulus));
			stringBuilder2.Append(Utils.WriteXmlElement("Exponent", Exponent));
			stringBuilder2.Append(Utils.WriteXmlNode("RSAKeyValue", isClosing: true));
			stringBuilder2 = null;
			return stringBuilder.ToString();
		}

		public void ExportToXmlFile(string filePath)
		{
			StreamWriter streamWriter = new StreamWriter(filePath, append: false);
			streamWriter.Write(ToXml());
			streamWriter.Close();
		}
	}

	public class PrivateKey
	{
		public string Modulus;

		public string Exponent;

		public string PrimeP;

		public string PrimeQ;

		public string PrimeExponentP;

		public string PrimeExponentQ;

		public string Coefficient;

		public string PrivateExponent;

		public PrivateKey()
		{
		}

		public PrivateKey(string keyXml)
		{
			LoadFromXml(keyXml);
		}

		public void LoadFromConfig()
		{
			Modulus = Utils.GetConfigString("PublicKey.Modulus");
			Exponent = Utils.GetConfigString("PublicKey.Exponent");
			PrimeP = Utils.GetConfigString("PrivateKey.P");
			PrimeQ = Utils.GetConfigString("PrivateKey.Q");
			PrimeExponentP = Utils.GetConfigString("PrivateKey.DP");
			PrimeExponentQ = Utils.GetConfigString("PrivateKey.DQ");
			Coefficient = Utils.GetConfigString("PrivateKey.InverseQ");
			PrivateExponent = Utils.GetConfigString("PrivateKey.D");
		}

		public RSAParameters ToParameters()
		{
			return new RSAParameters
			{
				Modulus = Convert.FromBase64String(Modulus),
				Exponent = Convert.FromBase64String(Exponent),
				P = Convert.FromBase64String(PrimeP),
				Q = Convert.FromBase64String(PrimeQ),
				DP = Convert.FromBase64String(PrimeExponentP),
				DQ = Convert.FromBase64String(PrimeExponentQ),
				InverseQ = Convert.FromBase64String(Coefficient),
				D = Convert.FromBase64String(PrivateExponent)
			};
		}

		public string ToConfigSection()
		{
			StringBuilder stringBuilder = new StringBuilder();
			StringBuilder stringBuilder2 = stringBuilder;
			stringBuilder2.Append(Utils.WriteConfigKey("PublicKey.Modulus", Modulus));
			stringBuilder2.Append(Utils.WriteConfigKey("PublicKey.Exponent", Exponent));
			stringBuilder2.Append(Utils.WriteConfigKey("PrivateKey.P", PrimeP));
			stringBuilder2.Append(Utils.WriteConfigKey("PrivateKey.Q", PrimeQ));
			stringBuilder2.Append(Utils.WriteConfigKey("PrivateKey.DP", PrimeExponentP));
			stringBuilder2.Append(Utils.WriteConfigKey("PrivateKey.DQ", PrimeExponentQ));
			stringBuilder2.Append(Utils.WriteConfigKey("PrivateKey.InverseQ", Coefficient));
			stringBuilder2.Append(Utils.WriteConfigKey("PrivateKey.D", PrivateExponent));
			stringBuilder2 = null;
			return stringBuilder.ToString();
		}

		public void ExportToConfigFile(string strFilePath)
		{
			StreamWriter streamWriter = new StreamWriter(strFilePath, append: false);
			streamWriter.Write(ToConfigSection());
			streamWriter.Close();
		}

		public void LoadFromXml(string keyXml)
		{
			Modulus = Utils.GetXmlElement(keyXml, "Modulus");
			Exponent = Utils.GetXmlElement(keyXml, "Exponent");
			PrimeP = Utils.GetXmlElement(keyXml, "P");
			PrimeQ = Utils.GetXmlElement(keyXml, "Q");
			PrimeExponentP = Utils.GetXmlElement(keyXml, "DP");
			PrimeExponentQ = Utils.GetXmlElement(keyXml, "DQ");
			Coefficient = Utils.GetXmlElement(keyXml, "InverseQ");
			PrivateExponent = Utils.GetXmlElement(keyXml, "D");
		}

		public string ToXml()
		{
			StringBuilder stringBuilder = new StringBuilder();
			StringBuilder stringBuilder2 = stringBuilder;
			stringBuilder2.Append(Utils.WriteXmlNode("RSAKeyValue"));
			stringBuilder2.Append(Utils.WriteXmlElement("Modulus", Modulus));
			stringBuilder2.Append(Utils.WriteXmlElement("Exponent", Exponent));
			stringBuilder2.Append(Utils.WriteXmlElement("P", PrimeP));
			stringBuilder2.Append(Utils.WriteXmlElement("Q", PrimeQ));
			stringBuilder2.Append(Utils.WriteXmlElement("DP", PrimeExponentP));
			stringBuilder2.Append(Utils.WriteXmlElement("DQ", PrimeExponentQ));
			stringBuilder2.Append(Utils.WriteXmlElement("InverseQ", Coefficient));
			stringBuilder2.Append(Utils.WriteXmlElement("D", PrivateExponent));
			stringBuilder2.Append(Utils.WriteXmlNode("RSAKeyValue", isClosing: true));
			stringBuilder2 = null;
			return stringBuilder.ToString();
		}

		public void ExportToXmlFile(string filePath)
		{
			StreamWriter streamWriter = new StreamWriter(filePath, append: false);
			streamWriter.Write(ToXml());
			streamWriter.Close();
		}
	}

	private RSACryptoServiceProvider _rsa;

	private string _KeyContainerName;

	private bool _UseMachineKeystore;

	private int _KeySize;

	private const string _ElementParent = "RSAKeyValue";

	private const string _ElementModulus = "Modulus";

	private const string _ElementExponent = "Exponent";

	private const string _ElementPrimeP = "P";

	private const string _ElementPrimeQ = "Q";

	private const string _ElementPrimeExponentP = "DP";

	private const string _ElementPrimeExponentQ = "DQ";

	private const string _ElementCoefficient = "InverseQ";

	private const string _ElementPrivateExponent = "D";

	private const string _KeyModulus = "PublicKey.Modulus";

	private const string _KeyExponent = "PublicKey.Exponent";

	private const string _KeyPrimeP = "PrivateKey.P";

	private const string _KeyPrimeQ = "PrivateKey.Q";

	private const string _KeyPrimeExponentP = "PrivateKey.DP";

	private const string _KeyPrimeExponentQ = "PrivateKey.DQ";

	private const string _KeyCoefficient = "PrivateKey.InverseQ";

	private const string _KeyPrivateExponent = "PrivateKey.D";

	public string KeyContainerName
	{
		get
		{
			return _KeyContainerName;
		}
		set
		{
			_KeyContainerName = value;
		}
	}

	public int KeySizeBits => _rsa.KeySize;

	public int KeySizeMaxBits => _rsa.LegalKeySizes[0].MaxSize;

	public int KeySizeMinBits => _rsa.LegalKeySizes[0].MinSize;

	public int KeySizeStepBits => _rsa.LegalKeySizes[0].SkipSize;

	public PublicKey DefaultPublicKey
	{
		get
		{
			PublicKey publicKey = new PublicKey();
			publicKey.LoadFromConfig();
			return publicKey;
		}
	}

	public PrivateKey DefaultPrivateKey
	{
		get
		{
			PrivateKey privateKey = new PrivateKey();
			privateKey.LoadFromConfig();
			return privateKey;
		}
	}

	public Asymmetric()
	{
		_KeyContainerName = "Encryption.AsymmetricEncryption.DefaultContainerName";
		_UseMachineKeystore = true;
		_KeySize = 1024;
		_rsa = GetRSAProvider();
	}

	public Asymmetric(int keySize)
	{
		_KeyContainerName = "Encryption.AsymmetricEncryption.DefaultContainerName";
		_UseMachineKeystore = true;
		_KeySize = 1024;
		_KeySize = keySize;
		_rsa = GetRSAProvider();
	}

	public void GenerateNewKeyset(ref PublicKey publicKey, ref PrivateKey privateKey)
	{
		string publicKeyXML = null;
		string privateKeyXML = null;
		GenerateNewKeyset(ref publicKeyXML, ref privateKeyXML);
		publicKey = new PublicKey(publicKeyXML);
		privateKey = new PrivateKey(privateKeyXML);
	}

	public void GenerateNewKeyset(ref string publicKeyXML, ref string privateKeyXML)
	{
		RSA rSA = RSA.Create();
		publicKeyXML = rSA.ToXmlString(includePrivateParameters: false);
		privateKeyXML = rSA.ToXmlString(includePrivateParameters: true);
	}

	public Data Encrypt(Data d)
	{
		PublicKey defaultPublicKey = DefaultPublicKey;
		return Encrypt(d, defaultPublicKey);
	}

	public Data Encrypt(Data d, PublicKey publicKey)
	{
		_rsa.ImportParameters(publicKey.ToParameters());
		return EncryptPrivate(d);
	}

	public Data Encrypt(Data d, string publicKeyXML)
	{
		LoadKeyXml(publicKeyXML, isPrivate: false);
		return EncryptPrivate(d);
	}

	private Data EncryptPrivate(Data d)
	{
		try
		{
			return new Data(_rsa.Encrypt(d.Bytes, fOAEP: false));
		}
		catch (CryptographicException ex)
		{
			ProjectData.SetProjectError(ex);
			CryptographicException ex2 = ex;
			if (ex2.Message.ToLower().IndexOf("bad length") > -1)
			{
				throw new CryptographicException("Your data is too large; RSA encryption is designed to encrypt relatively small amounts of data. The exact byte limit depends on the key size. To encrypt more data, use symmetric encryption and then encrypt that symmetric key with asymmetric RSA encryption.", ex2);
			}
			throw;
		}
	}

	public Data Decrypt(Data encryptedData)
	{
		PrivateKey privateKey = new PrivateKey();
		privateKey.LoadFromConfig();
		return Decrypt(encryptedData, privateKey);
	}

	public Data Decrypt(Data encryptedData, PrivateKey PrivateKey)
	{
		_rsa.ImportParameters(PrivateKey.ToParameters());
		return DecryptPrivate(encryptedData);
	}

	public Data Decrypt(Data encryptedData, string PrivateKeyXML)
	{
		LoadKeyXml(PrivateKeyXML, isPrivate: true);
		return DecryptPrivate(encryptedData);
	}

	private void LoadKeyXml(string keyXml, bool isPrivate)
	{
		try
		{
			_rsa.FromXmlString(keyXml);
		}
		catch (XmlSyntaxException ex)
		{
			ProjectData.SetProjectError(ex);
			XmlSyntaxException inner = ex;
			string arg = ((!isPrivate) ? "public" : "private");
			throw new XmlSyntaxException($"The provided {arg} encryption key XML does not appear to be valid.", inner);
		}
	}

	private Data DecryptPrivate(Data encryptedData)
	{
		return new Data(_rsa.Decrypt(encryptedData.Bytes, fOAEP: false));
	}

	private RSACryptoServiceProvider GetRSAProvider()
	{
		RSACryptoServiceProvider rSACryptoServiceProvider = null;
		CspParameters cspParameters = null;
		try
		{
			cspParameters = new CspParameters();
			cspParameters.KeyContainerName = _KeyContainerName;
			rSACryptoServiceProvider = new RSACryptoServiceProvider(_KeySize, cspParameters);
			rSACryptoServiceProvider.PersistKeyInCsp = false;
			RSACryptoServiceProvider.UseMachineKeyStore = true;
			return rSACryptoServiceProvider;
		}
		catch (CryptographicException ex)
		{
			ProjectData.SetProjectError(ex);
			CryptographicException ex2 = ex;
			if (ex2.Message.ToLower().IndexOf("csp for this implementation could not be acquired") > -1)
			{
				throw new Exception("Unable to obtain Cryptographic Service Provider. Either the permissions are incorrect on the 'C:\\Documents and Settings\\All Users\\Application Data\\Microsoft\\Crypto\\RSA\\MachineKeys' folder, or the current security context '" + WindowsIdentity.GetCurrent().Name + "' does not have access to this folder.", ex2);
			}
			throw;
		}
		finally
		{
			if (rSACryptoServiceProvider != null)
			{
				rSACryptoServiceProvider = null;
			}
			if (cspParameters != null)
			{
				cspParameters = null;
			}
		}
	}
}
