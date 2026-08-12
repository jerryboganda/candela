using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.Serialization;
using Microsoft.VisualBasic.CompilerServices;

namespace DAL.MakGlobalService;

[DataContract(Namespace = "http://tempuri.org/")]
[DebuggerStepThrough]
[GeneratedCode("System.ServiceModel", "4.0.0.0")]
[EditorBrowsable(EditorBrowsableState.Advanced)]
public class CardValidationResponseBody
{
	[DataMember(EmitDefaultValue = false, Order = 0)]
	public Card_ValidationResponse CardValidationResult;

	public CardValidationResponseBody()
	{
	}

	public CardValidationResponseBody(Card_ValidationResponse CardValidationResult)
	{
		this.CardValidationResult = CardValidationResult;
	}
}
