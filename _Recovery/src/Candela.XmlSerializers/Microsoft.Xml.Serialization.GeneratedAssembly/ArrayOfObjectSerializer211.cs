using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly;

public sealed class ArrayOfObjectSerializer211 : XmlSerializer1
{
	public override bool CanDeserialize(XmlReader xmlReader)
	{
		return xmlReader.IsStartElement("authenticateResponseOutHeaders", "http://j2ee.netbeans.org/wsdl/oneload-client-services/wsdl/oneload-partnter");
	}

	protected override object Deserialize(XmlSerializationReader reader)
	{
		return ((XmlSerializationReader1)reader).Read159_authenticateResponseOutHeaders();
	}
}
