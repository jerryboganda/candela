using System.CodeDom.Compiler;
using System.Diagnostics;
using System.ServiceModel;
using Microsoft.VisualBasic.CompilerServices;

namespace DAL.MakGlobalService;

[GeneratedCode("System.ServiceModel", "4.0.0.0")]
[DebuggerStepThrough]
[MessageContract(IsWrapped = false)]
public class PointsEarningRequest
{
	[MessageBodyMember(Name = "PointsEarning", Namespace = "http://tempuri.org/", Order = 0)]
	public PointsEarningRequestBody Body;

	public PointsEarningRequest()
	{
	}

	public PointsEarningRequest(PointsEarningRequestBody Body)
	{
		this.Body = Body;
	}
}
