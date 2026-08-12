using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.ServiceModel;
using Microsoft.VisualBasic.CompilerServices;

namespace DAL.MakGlobalService;
[DebuggerStepThrough]
[MessageContract(IsWrapped = false)]
[EditorBrowsable(EditorBrowsableState.Advanced)]
[GeneratedCode("System.ServiceModel", "4.0.0.0")]
public class GetTransactionDetailsForVoidResponse
{
	[MessageBodyMember(Name = "GetTransactionDetailsForVoidResponse", Namespace = "http://tempuri.org/", Order = 0)]
	public GetTransactionDetailsForVoidResponseBody Body;

	public GetTransactionDetailsForVoidResponse()
	{
	}

	public GetTransactionDetailsForVoidResponse(GetTransactionDetailsForVoidResponseBody Body)
	{
		this.Body = Body;
	}
}
