using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Candela.Online_Activation;

[Serializable]
[XmlInclude(typeof(MySqlConnection))]
[DesignerCategory("code")]
[GeneratedCode("System.Xml", "4.8.4084.0")]
[XmlType(Namespace = "http://schemas.datacontract.org/2004/07/System.Data.Common")]
[DebuggerStepThrough]
public class DbConnection : Component
{
	private string connectionStringField;

	/// <remarks />
	[XmlElement(IsNullable = true)]
	public string ConnectionString
	{
		get
		{
			return connectionStringField;
		}
		set
		{
			connectionStringField = value;
		}
	}

	[DebuggerNonUserCode]
	public DbConnection()
	{
	}
}
