using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.ServiceModel;
using Microsoft.VisualBasic.CompilerServices;

namespace DAL.MakGlobalService;

[GeneratedCode("System.ServiceModel", "4.0.0.0")]
[DebuggerStepThrough]
[MessageContract(IsWrapped = false)]
[EditorBrowsable(EditorBrowsableState.Advanced)]
public class CardValidationResponse
{
	[MessageBodyMember(Name = "CardValidationResponse", Namespace = "http://tempuri.org/", Order = 0)]
	public CardValidationResponseBody Body;

	public CardValidationResponse()
	{
	}

	public CardValidationResponse(CardValidationResponseBody Body)
	{
		this.Body = Body;
	}
}
