using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Candela.OLoad;

[Serializable]
[GeneratedCode("System.Xml", "4.0.30319.34209")]
[XmlType(AnonymousType = true, Namespace = "http://api.oneloadpk.com/schema/BalanceRequest")]
[DesignerCategory("code")]
[DebuggerStepThrough]
public class MESSAGE_REQUEST4
{
	private string uSER_NAMEField;

	private string pASSWORDField;

	private string sOURCE_IDField;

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
}
