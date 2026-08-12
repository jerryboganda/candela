using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Candela.OLoad;

[Serializable]
[XmlType(AnonymousType = true, Namespace = "http://xml.netbeans.org/schema/GetDenominationsResponse")]
[DebuggerStepThrough]
[GeneratedCode("System.Xml", "4.0.30319.34209")]
[DesignerCategory("code")]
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

	/// <remarks />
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

	[DebuggerNonUserCode]
	public MESSAGE_RESPONSEDENOMINATIONS()
	{
	}
}
