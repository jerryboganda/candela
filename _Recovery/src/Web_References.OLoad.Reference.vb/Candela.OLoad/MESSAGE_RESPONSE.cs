using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Candela.OLoad;

[Serializable]
[GeneratedCode("System.Xml", "4.0.30319.34209")]
[XmlType(AnonymousType = true, Namespace = "http://xml.netbeans.org/schema/GetDenominationsResponse")]
[DesignerCategory("code")]
[DebuggerStepThrough]
public class MESSAGE_RESPONSE
{
	private MESSAGE_RESPONSEHEADER hEADERField;

	private MESSAGE_RESPONSEDENOMINATIONS[] rESPONSE_DATAField;

	public MESSAGE_RESPONSEHEADER HEADER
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

	[XmlArrayItem("DENOMINATIONS", IsNullable = false)]
	public MESSAGE_RESPONSEDENOMINATIONS[] RESPONSE_DATA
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
