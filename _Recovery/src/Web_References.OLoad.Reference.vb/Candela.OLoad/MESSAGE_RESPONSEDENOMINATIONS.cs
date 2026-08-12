using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Candela.OLoad;

[Serializable]
[GeneratedCode("System.Xml", "4.0.30319.34209")]
[XmlType(AnonymousType = true, Namespace = "http://xml.netbeans.org/schema/GetDenominationsResponse")]
[DesignerCategory("code")]
[DebuggerStepThrough]
public class MESSAGE_RESPONSEDENOMINATIONS
{
	private string cOMPANY_SHORT_NAMEField;

	private double aMOUNTField;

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

	public double AMOUNT
	{
		get
		{
			return aMOUNTField;
		}
		set
		{
			aMOUNTField = value;
		}
	}
}
