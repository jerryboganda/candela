using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Candela.OLoad;

[Serializable]
[XmlType(AnonymousType = true, Namespace = "http://xml.netbeans.org/schema/DenominationRequest")]
[GeneratedCode("System.Xml", "4.0.30319.34209")]
[DesignerCategory("code")]
[DebuggerStepThrough]
public class MESSAGE_REQUEST
{
	private string sOURCE_IDField;

	private string cOMPANY_SHORT_NAMEField;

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
}
