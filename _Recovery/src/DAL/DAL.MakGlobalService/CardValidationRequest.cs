using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.ServiceModel;
using Microsoft.VisualBasic.CompilerServices;

namespace DAL.MakGlobalService;
[EditorBrowsable(EditorBrowsableState.Advanced)]
[DebuggerStepThrough]
[MessageContract(IsWrapped = false)]
[GeneratedCode("System.ServiceModel", "4.0.0.0")]
public class CardValidationRequest
{
	[MessageBodyMember(Name = "CardValidation", Namespace = "http://tempuri.org/", Order = 0)]
	public CardValidationRequestBody Body;

	public CardValidationRequest()
	{
	}

	public CardValidationRequest(CardValidationRequestBody Body)
	{
		this.Body = Body;
	}
}
