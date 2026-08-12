using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.Serialization;
using Microsoft.VisualBasic.CompilerServices;

namespace DAL.MakGlobalService;

[DataContract(Namespace = "http://tempuri.org/")]
[EditorBrowsable(EditorBrowsableState.Advanced)]
[GeneratedCode("System.ServiceModel", "4.0.0.0")]
[DebuggerStepThrough]
public class PointsBalanceInquiryResponseBody
{
	[DataMember(EmitDefaultValue = false, Order = 0)]
	public PointBalanceResponse PointsBalanceInquiryResult;

	public PointsBalanceInquiryResponseBody()
	{
	}

	public PointsBalanceInquiryResponseBody(PointBalanceResponse PointsBalanceInquiryResult)
	{
		this.PointsBalanceInquiryResult = PointsBalanceInquiryResult;
	}
}
