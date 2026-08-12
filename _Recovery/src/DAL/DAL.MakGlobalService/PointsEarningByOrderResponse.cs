using System.CodeDom.Compiler;
using System.Diagnostics;
using System.ServiceModel;
using Microsoft.VisualBasic.CompilerServices;

namespace DAL.MakGlobalService;

[MessageContract(IsWrapped = false)]
[GeneratedCode("System.ServiceModel", "4.0.0.0")]
[DebuggerStepThrough]
public class PointsEarningByOrderResponse
{
	[MessageBodyMember(Name = "PointsEarningByOrderResponse", Namespace = "http://tempuri.org/", Order = 0)]
	public PointsEarningByOrderResponseBody Body;

	public PointsEarningByOrderResponse()
	{
	}

	public PointsEarningByOrderResponse(PointsEarningByOrderResponseBody Body)
	{
		this.Body = Body;
	}
}
