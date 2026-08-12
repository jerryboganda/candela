using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Candela.OLoad;

[Serializable]
[XmlType(AnonymousType = true, Namespace = "http://api.oneloadpk.com/schema/BalanceResponse")]
[DesignerCategory("code")]
[DebuggerStepThrough]
[GeneratedCode("System.Xml", "4.0.30319.34209")]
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
}
