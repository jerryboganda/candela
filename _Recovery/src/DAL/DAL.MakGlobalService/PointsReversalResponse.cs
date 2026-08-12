using System.CodeDom.Compiler;
using System.Diagnostics;
using System.ServiceModel;
using Microsoft.VisualBasic.CompilerServices;

namespace DAL.MakGlobalService;

[DebuggerStepThrough]
[MessageContract(IsWrapped = false)]
[GeneratedCode("System.ServiceModel", "4.0.0.0")]
public class PointsReversalResponse
{
	[MessageBodyMember(Name = "PointsReversalResponse", Namespace = "http://tempuri.org/", Order = 0)]
	public PointsReversalResponseBody Body;

	public PointsReversalResponse()
	{
	}

	public PointsReversalResponse(PointsReversalResponseBody Body)
	{
		this.Body = Body;
	}
}
