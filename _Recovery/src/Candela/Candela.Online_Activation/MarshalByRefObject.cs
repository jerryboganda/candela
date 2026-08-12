using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;

namespace Candela.Online_Activation;

[Serializable]
[XmlType(Namespace = "http://schemas.datacontract.org/2004/07/System")]
[XmlInclude(typeof(Component))]
[XmlInclude(typeof(DbConnection))]
[DebuggerStepThrough]
[XmlInclude(typeof(MySqlConnection))]
[DesignerCategory("code")]
[GeneratedCode("System.Xml", "4.8.4084.0")]
public class MarshalByRefObject
{
	private object __identityField;

	/// <remarks />
	[XmlElement(IsNullable = true)]
	public object __identity
	{
		get
		{
			return __identityField;
		}
		set
		{
			__identityField = RuntimeHelpers.GetObjectValue(value);
		}
	}

	[DebuggerNonUserCode]
	public MarshalByRefObject()
	{
	}
}
