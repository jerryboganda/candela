using System.CodeDom.Compiler;
using System.Diagnostics;
using System.ServiceModel;
using Microsoft.VisualBasic.CompilerServices;

namespace DAL.MakGlobalService;

[MessageContract(IsWrapped = false)]
[GeneratedCode("System.ServiceModel", "4.0.0.0")]
[DebuggerStepThrough]
public class PointsRedeemByorderRequest
{
	[MessageBodyMember(Name = "PointsRedeemByorder", Namespace = "http://tempuri.org/", Order = 0)]
	public PointsRedeemByorderRequestBody Body;

	public PointsRedeemByorderRequest()
	{
	}

	public PointsRedeemByorderRequest(PointsRedeemByorderRequestBody Body)
	{
		this.Body = Body;
	}
}
