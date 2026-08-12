using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Candela.OLoad;

[Serializable]
[GeneratedCode("System.Xml", "4.0.30319.34209")]
[XmlType(AnonymousType = true, Namespace = "http://xml.netbeans.org/schema/GetServiceProvidersResponse")]
[DesignerCategory("code")]
[DebuggerStepThrough]
public class MESSAGE_RESPONSE2
{
	private MESSAGE_RESPONSEHEADER1 hEADERField;

	private MESSAGE_RESPONSECOMPANIES_LIST[] rESPONSE_DATAField;

	public MESSAGE_RESPONSEHEADER1 HEADER
	{
		get
		{
			return hEADERField;
		}
		set
		{
			hEADERField = value;
		}
	}

	[XmlArrayItem("COMPANIES_LIST", IsNullable = false)]
	public MESSAGE_RESPONSECOMPANIES_LIST[] RESPONSE_DATA
	{
		get
		{
			return rESPONSE_DATAField;
		}
		set
		{
			rESPONSE_DATAField = value;
		}
	}
}
