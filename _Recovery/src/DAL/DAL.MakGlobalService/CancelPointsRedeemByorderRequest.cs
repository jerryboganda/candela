using System.CodeDom.Compiler;
using System.Diagnostics;
using System.ServiceModel;
using Microsoft.VisualBasic.CompilerServices;

namespace DAL.MakGlobalService;

[GeneratedCode("System.ServiceModel", "4.0.0.0")]
[DebuggerStepThrough]
[MessageContract(IsWrapped = false)]
public class CancelPointsRedeemByorderRequest
{
	[MessageBodyMember(Name = "CancelPointsRedeemByorder", Namespace = "http://tempuri.org/", Order = 0)]
	public CancelPointsRedeemByorderRequestBody Body;

	public CancelPointsRedeemByorderRequest()
	{
	}

	public CancelPointsRedeemByorderRequest(CancelPointsRedeemByorderRequestBody Body)
	{
		this.Body = Body;
	}
}
