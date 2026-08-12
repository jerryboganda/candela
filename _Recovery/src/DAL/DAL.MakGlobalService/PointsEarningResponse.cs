using System.CodeDom.Compiler;
using System.Diagnostics;
using System.ServiceModel;
using Microsoft.VisualBasic.CompilerServices;

namespace DAL.MakGlobalService;

[DebuggerStepThrough]
[GeneratedCode("System.ServiceModel", "4.0.0.0")]
[MessageContract(IsWrapped = false)]
public class PointsEarningResponse
{
	[MessageBodyMember(Name = "PointsEarningResponse", Namespace = "http://tempuri.org/", Order = 0)]
	public PointsEarningResponseBody Body;

	public PointsEarningResponse()
	{
	}

	public PointsEarningResponse(PointsEarningResponseBody Body)
	{
		this.Body = Body;
	}
}
