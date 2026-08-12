using System.CodeDom.Compiler;
using System.Diagnostics;
using System.ServiceModel;
using Microsoft.VisualBasic.CompilerServices;

namespace DAL.MakGlobalService;

[MessageContract(IsWrapped = false)]
[DebuggerStepThrough]
[GeneratedCode("System.ServiceModel", "4.0.0.0")]
public class PointsRedeemByorderResponse
{
	[MessageBodyMember(Name = "PointsRedeemByorderResponse", Namespace = "http://tempuri.org/", Order = 0)]
	public PointsRedeemByorderResponseBody Body;

	public PointsRedeemByorderResponse()
	{
	}

	public PointsRedeemByorderResponse(PointsRedeemByorderResponseBody Body)
	{
		this.Body = Body;
	}
}
