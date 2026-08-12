using System.CodeDom.Compiler;
using System.Diagnostics;
using System.ServiceModel;
using Microsoft.VisualBasic.CompilerServices;

namespace DAL.MakGlobalService;

[DebuggerStepThrough]
[MessageContract(IsWrapped = false)]
[GeneratedCode("System.ServiceModel", "4.0.0.0")]
public class PointsReversalRequest
{
	[MessageBodyMember(Name = "PointsReversal", Namespace = "http://tempuri.org/", Order = 0)]
	public PointsReversalRequestBody Body;

	public PointsReversalRequest()
	{
	}

	public PointsReversalRequest(PointsReversalRequestBody Body)
	{
		this.Body = Body;
	}
}
