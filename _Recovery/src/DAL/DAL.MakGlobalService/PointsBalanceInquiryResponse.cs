using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.ServiceModel;
using Microsoft.VisualBasic.CompilerServices;

namespace DAL.MakGlobalService;

[MessageContract(IsWrapped = false)]
[DebuggerStepThrough]
[GeneratedCode("System.ServiceModel", "4.0.0.0")]
[EditorBrowsable(EditorBrowsableState.Advanced)]
public class PointsBalanceInquiryResponse
{
	[MessageBodyMember(Name = "PointsBalanceInquiryResponse", Namespace = "http://tempuri.org/", Order = 0)]
	public PointsBalanceInquiryResponseBody Body;

	public PointsBalanceInquiryResponse()
	{
	}

	public PointsBalanceInquiryResponse(PointsBalanceInquiryResponseBody Body)
	{
		this.Body = Body;
	}
}
