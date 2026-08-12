using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Candela.OLoad;

[Serializable]
[DesignerCategory("code")]
[XmlType(AnonymousType = true, Namespace = "http://xml.netbeans.org/schema/BuyResponse")]
[DebuggerStepThrough]
[GeneratedCode("System.Xml", "4.0.30319.34209")]
public class MESSAGE_RESPONSE4
{
	private MESSAGE_RESPONSEHEADER2 hEADERField;

	private MESSAGE_RESPONSERESPONSE_DATA rESPONSE_DATAField;

	public MESSAGE_RESPONSEHEADER2 HEADER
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

	public MESSAGE_RESPONSERESPONSE_DATA RESPONSE_DATA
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
