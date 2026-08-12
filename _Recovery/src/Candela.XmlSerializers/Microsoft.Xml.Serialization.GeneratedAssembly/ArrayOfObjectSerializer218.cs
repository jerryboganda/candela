using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly;

public sealed class ArrayOfObjectSerializer218 : XmlSerializer1
{
	public override bool CanDeserialize(XmlReader xmlReader)
	{
		return xmlReader.IsStartElement("getDenominationInHeaders", "http://j2ee.netbeans.org/wsdl/oneload-client-services/wsdl/oneload-partnter");
	}

	protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
	{
		((XmlSerializationWriter1)writer).Write163_getDenominationInHeaders((object[])objectToSerialize);
	}
}
