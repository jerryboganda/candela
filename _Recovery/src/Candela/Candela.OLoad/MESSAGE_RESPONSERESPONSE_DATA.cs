using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Candela.OLoad;

[Serializable]
[XmlType(AnonymousType = true, Namespace = "http://xml.netbeans.org/schema/BuyResponse")]
[DebuggerStepThrough]
[GeneratedCode("System.Xml", "4.0.30319.34209")]
[DesignerCategory("code")]
public class MESSAGE_RESPONSERESPONSE_DATA
{
	private string vOUCHER_NUMBERField;

	private string sERIAL_NUMBERField;

	private string tRANSACTION_IDField;

	private DateTime tRANSACTION_DATEField;

	public string VOUCHER_NUMBER
	{
		get
		{
			return vOUCHER_NUMBERField;
		}
		set
		{
			vOUCHER_NUMBERField = value;
		}
	}

	/// <remarks />
	public string SERIAL_NUMBER
	{
		get
		{
			return sERIAL_NUMBERField;
		}
		set
		{
			sERIAL_NUMBERField = value;
		}
	}

	public string TRANSACTION_ID
	{
		get
		{
			return tRANSACTION_IDField;
		}
		set
		{
			tRANSACTION_IDField = value;
		}
	}

	/// <remarks />
	public DateTime TRANSACTION_DATE
	{
		get
		{
			return tRANSACTION_DATEField;
		}
		set
		{
			tRANSACTION_DATEField = value;
		}
	}

	[DebuggerNonUserCode]
	public MESSAGE_RESPONSERESPONSE_DATA()
	{
	}
}
