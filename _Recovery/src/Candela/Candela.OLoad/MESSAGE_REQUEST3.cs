using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Candela.OLoad;

[Serializable]
[GeneratedCode("System.Xml", "4.0.30319.34209")]
[XmlType(AnonymousType = true, Namespace = "http://api.oneloadpk.com/schema/AuthenticationRequest")]
[DesignerCategory("code")]
[DebuggerStepThrough]
public class MESSAGE_REQUEST3
{
	private string uSER_NAMEField;

	private string pASSWORDField;

	private string sOURCE_IDField;

	/// <remarks />
	public string USER_NAME
	{
		get
		{
			return uSER_NAMEField;
		}
		set
		{
			uSER_NAMEField = value;
		}
	}

	public string PASSWORD
	{
		get
		{
			return pASSWORDField;
		}
		set
		{
			pASSWORDField = value;
		}
	}

	/// <remarks />
	public string SOURCE_ID
	{
		get
		{
			return sOURCE_IDField;
		}
		set
		{
			sOURCE_IDField = value;
		}
	}

	[DebuggerNonUserCode]
	public MESSAGE_REQUEST3()
	{
	}
}
