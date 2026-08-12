using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Candela.OLoad;

[Serializable]
[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("System.Xml", "4.0.30319.34209")]
[XmlType(AnonymousType = true, Namespace = "http://xml.netbeans.org/schema/GetServiceProvidersResponse")]
public class MESSAGE_RESPONSECOMPANIES_LIST
{
	private string cOMPANY_NAMEField;

	private string cOMPANY_SHORT_NAMEField;

	private string cOMPANY_TYPEField;

	/// <remarks />
	public string COMPANY_NAME
	{
		get
		{
			return cOMPANY_NAMEField;
		}
		set
		{
			cOMPANY_NAMEField = value;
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

	/// <remarks />
	public string COMPANY_TYPE
	{
		get
		{
			return cOMPANY_TYPEField;
		}
		set
		{
			cOMPANY_TYPEField = value;
		}
	}

	[DebuggerNonUserCode]
	public MESSAGE_RESPONSECOMPANIES_LIST()
	{
	}
}
