using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Candela.OLoad;

[Serializable]
[XmlType(AnonymousType = true, Namespace = "http://xml.netbeans.org/schema/ServiceProviderRequest")]
[DesignerCategory("code")]
[DebuggerStepThrough]
[GeneratedCode("System.Xml", "4.0.30319.34209")]
public class MESSAGE_REQUEST1
{
	private string sOURCE_IDField;

	/// <remarks />
	public string SOURCE_ID
	{
		get
		{
			return sOURCE_IDField;
		}
		set
		{
			sOURCE_IDField = value;
		}
	}

	[DebuggerNonUserCode]
	public MESSAGE_REQUEST1()
	{
	}
}
