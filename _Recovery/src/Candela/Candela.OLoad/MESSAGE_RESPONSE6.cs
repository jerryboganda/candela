using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Candela.OLoad;

[Serializable]
[DebuggerStepThrough]
[GeneratedCode("System.Xml", "4.0.30319.34209")]
[XmlType(AnonymousType = true, Namespace = "http://api.oneloadpk.com/schema/BalanceResponse")]
[DesignerCategory("code")]
public class MESSAGE_RESPONSE6
{
	private MESSAGE_RESPONSEHEADER3 hEADERField;

	private MESSAGE_RESPONSERESPONSE_DATA1 rESPONSE_DATAField;

	public MESSAGE_RESPONSEHEADER3 HEADER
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
	public MESSAGE_RESPONSERESPONSE_DATA1 RESPONSE_DATA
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
	public MESSAGE_RESPONSE6()
	{
	}
}
