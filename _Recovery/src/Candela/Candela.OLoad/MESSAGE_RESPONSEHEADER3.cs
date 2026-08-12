using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Candela.OLoad;

/// <remarks />
[Serializable]
[DebuggerStepThrough]
[GeneratedCode("System.Xml", "4.0.30319.34209")]
[XmlType(AnonymousType = true, Namespace = "http://api.oneloadpk.com/schema/BalanceResponse")]
[DesignerCategory("code")]
public class MESSAGE_RESPONSEHEADER3
{
	private string rESPONSE_CODEField;

	private string dESCRIPTIONField;

	/// <remarks />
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

	[DebuggerNonUserCode]
	public MESSAGE_RESPONSEHEADER3()
	{
	}
}
