using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.Serialization;
using Microsoft.VisualBasic.CompilerServices;

namespace DAL.MakGlobalService;
[DebuggerStepThrough]
[GeneratedCode("System.ServiceModel", "4.0.0.0")]
[DataContract(Namespace = "http://tempuri.org/")]
[EditorBrowsable(EditorBrowsableState.Advanced)]
public class PointsBalanceInquiryRequestBody
{
	[DataMember(EmitDefaultValue = false, Order = 0)]
	public string CardNumber;

	public PointsBalanceInquiryRequestBody()
	{
	}

	public PointsBalanceInquiryRequestBody(string CardNumber)
	{
		this.CardNumber = CardNumber;
	}
}
