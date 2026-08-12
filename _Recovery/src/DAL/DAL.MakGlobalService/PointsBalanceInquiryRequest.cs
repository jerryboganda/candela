using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.ServiceModel;
using Microsoft.VisualBasic.CompilerServices;

namespace DAL.MakGlobalService;
[EditorBrowsable(EditorBrowsableState.Advanced)]
[DebuggerStepThrough]
[MessageContract(IsWrapped = false)]
[GeneratedCode("System.ServiceModel", "4.0.0.0")]
public class PointsBalanceInquiryRequest
{
	[MessageBodyMember(Name = "PointsBalanceInquiry", Namespace = "http://tempuri.org/", Order = 0)]
	public PointsBalanceInquiryRequestBody Body;

	public PointsBalanceInquiryRequest()
	{
	}

	public PointsBalanceInquiryRequest(PointsBalanceInquiryRequestBody Body)
	{
		this.Body = Body;
	}
}
