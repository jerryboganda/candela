using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Candela.OLoad;

/// <remarks />
[Serializable]
[GeneratedCode("System.Xml", "4.0.30319.34209")]
[XmlType(AnonymousType = true, Namespace = "http://api.oneloadpk.com/schema/BalanceResponse")]
[DebuggerStepThrough]
[DesignerCategory("code")]
public class MESSAGE_RESPONSERESPONSE_DATA1
{
	private string bALANCEField;

	public string BALANCE
	{
		get
		{
			return bALANCEField;
		}
		set
		{
			bALANCEField = value;
		}
	}

	[DebuggerNonUserCode]
	public MESSAGE_RESPONSERESPONSE_DATA1()
	{
	}
}
