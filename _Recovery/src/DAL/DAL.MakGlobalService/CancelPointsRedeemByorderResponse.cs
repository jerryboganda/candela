using System.CodeDom.Compiler;
using System.Diagnostics;
using System.ServiceModel;
using Microsoft.VisualBasic.CompilerServices;

namespace DAL.MakGlobalService;
[DebuggerStepThrough]
[GeneratedCode("System.ServiceModel", "4.0.0.0")]
[MessageContract(IsWrapped = false)]
public class CancelPointsRedeemByorderResponse
{
	[MessageBodyMember(Name = "CancelPointsRedeemByorderResponse", Namespace = "http://tempuri.org/", Order = 0)]
	public CancelPointsRedeemByorderResponseBody Body;

	public CancelPointsRedeemByorderResponse()
	{
	}

	public CancelPointsRedeemByorderResponse(CancelPointsRedeemByorderResponseBody Body)
	{
		this.Body = Body;
	}
}
