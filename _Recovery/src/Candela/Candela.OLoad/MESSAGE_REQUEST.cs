using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Candela.OLoad;

/// <remarks />
[Serializable]
[XmlType(AnonymousType = true, Namespace = "http://xml.netbeans.org/schema/DenominationRequest")]
[DebuggerStepThrough]
[GeneratedCode("System.Xml", "4.0.30319.34209")]
[DesignerCategory("code")]
public class MESSAGE_REQUEST
{
	private string sOURCE_IDField;

	private string cOMPANY_SHORT_NAMEField;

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

	public string COMPANY_SHORT_NAME
	{
		get
		{
			return cOMPANY_SHORT_NAMEField;
		}
		set
		{
			cOMPANY_SHORT_NAMEField = value;
		}
	}

	[DebuggerNonUserCode]
	public MESSAGE_REQUEST()
	{
	}
}
