using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Candela.OLoad;

/// <remarks />
[Serializable]
[DesignerCategory("code")]
[DebuggerStepThrough]
[GeneratedCode("System.Xml", "4.0.30319.34209")]
[XmlType(AnonymousType = true, Namespace = "http://xml.netbeans.org/schema/GetServiceProvidersResponse")]
public class MESSAGE_RESPONSE2
{
	private MESSAGE_RESPONSEHEADER1 hEADERField;

	private MESSAGE_RESPONSECOMPANIES_LIST[] rESPONSE_DATAField;

	/// <remarks />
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

	[DebuggerNonUserCode]
	public MESSAGE_RESPONSE2()
	{
	}
}
