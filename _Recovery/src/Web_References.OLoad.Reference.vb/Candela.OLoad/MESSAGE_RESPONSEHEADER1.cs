using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Candela.OLoad;

[Serializable]
[GeneratedCode("System.Xml", "4.0.30319.34209")]
[DebuggerStepThrough]
[XmlType(AnonymousType = true, Namespace = "http://xml.netbeans.org/schema/GetServiceProvidersResponse")]
[DesignerCategory("code")]
public class MESSAGE_RESPONSEHEADER1
{
	private string rESPONSE_CODEField;

	private string dESCRIPTIONField;

	public string RESPONSE_CODE
	{
		get
		{
			return rESPONSE_CODEField;
		}
		set
		{
			rESPONSE_CODEField = value;
		}
	}

	public string DESCRIPTION
	{
		get
		{
			return dESCRIPTIONField;
		}
		set
		{
			dESCRIPTIONField = value;
		}
	}
}
