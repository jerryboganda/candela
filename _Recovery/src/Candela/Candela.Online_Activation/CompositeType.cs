using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Candela.Online_Activation;

[Serializable]
[XmlType(Namespace = "http://schemas.datacontract.org/2004/07/ActivationWebService")]
[DebuggerStepThrough]
[GeneratedCode("System.Xml", "4.8.4084.0")]
[DesignerCategory("code")]
public class CompositeType
{
	private bool boolValueField;

	private bool boolValueFieldSpecified;

	private string stringValueField;

	/// <remarks />
	public bool BoolValue
	{
		get
		{
			return boolValueField;
		}
		set
		{
			boolValueField = value;
		}
	}

	[XmlIgnore]
	public bool BoolValueSpecified
	{
		get
		{
			return boolValueFieldSpecified;
		}
		set
		{
			boolValueFieldSpecified = value;
		}
	}

	/// <remarks />
	[XmlElement(IsNullable = true)]
	public string StringValue
	{
		get
		{
			return stringValueField;
		}
		set
		{
			stringValueField = value;
		}
	}

	[DebuggerNonUserCode]
	public CompositeType()
	{
	}
}
