using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;

namespace Candela.Online_Activation;

[Serializable]
[XmlType(Namespace = "http://schemas.datacontract.org/2004/07/System.ComponentModel")]
[GeneratedCode("System.Xml", "4.8.4084.0")]
[XmlInclude(typeof(MySqlConnection))]
[XmlInclude(typeof(DbConnection))]
[DesignerCategory("code")]
[DebuggerStepThrough]
public class Component : MarshalByRefObject
{
	private object siteField;

	/// <remarks />
	[XmlElement(IsNullable = true)]
	public object Site
	{
		get
		{
			return siteField;
		}
		set
		{
			siteField = RuntimeHelpers.GetObjectValue(value);
		}
	}

	[DebuggerNonUserCode]
	public Component()
	{
	}
}
