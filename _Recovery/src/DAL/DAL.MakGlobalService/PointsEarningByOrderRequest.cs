using System.CodeDom.Compiler;
using System.Diagnostics;
using System.ServiceModel;
using Microsoft.VisualBasic.CompilerServices;

namespace DAL.MakGlobalService;

[MessageContract(IsWrapped = false)]
[GeneratedCode("System.ServiceModel", "4.0.0.0")]
[DebuggerStepThrough]
public class PointsEarningByOrderRequest
{
	[MessageBodyMember(Name = "PointsEarningByOrder", Namespace = "http://tempuri.org/", Order = 0)]
	public PointsEarningByOrderRequestBody Body;

	public PointsEarningByOrderRequest()
	{
	}

	public PointsEarningByOrderRequest(PointsEarningByOrderRequestBody Body)
	{
		this.Body = Body;
	}
}
