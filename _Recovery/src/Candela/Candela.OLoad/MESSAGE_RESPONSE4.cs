using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Candela.OLoad;

[Serializable]
[XmlType(AnonymousType = true, Namespace = "http://xml.netbeans.org/schema/BuyResponse")]
[GeneratedCode("System.Xml", "4.0.30319.34209")]
[DesignerCategory("code")]
[DebuggerStepThrough]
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

	/// <remarks />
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

	[DebuggerNonUserCode]
	public MESSAGE_RESPONSE4()
	{
	}
}
