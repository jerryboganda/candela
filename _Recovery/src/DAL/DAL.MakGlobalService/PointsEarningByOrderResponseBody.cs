using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;
using Microsoft.VisualBasic.CompilerServices;

namespace DAL.MakGlobalService;

[GeneratedCode("System.ServiceModel", "4.0.0.0")]
[DebuggerStepThrough]
[DataContract(Namespace = "http://tempuri.org/")]
public class PointsEarningByOrderResponseBody
{
	[DataMember(EmitDefaultValue = false, Order = 0)]
	public PurchaseResponse PointsEarningByOrderResult;

	[DataMember(EmitDefaultValue = false, Order = 1)]
	public string ShopCode;

	public PointsEarningByOrderResponseBody()
	{
	}

	public PointsEarningByOrderResponseBody(PurchaseResponse PointsEarningByOrderResult, string ShopCode)
	{
		this.PointsEarningByOrderResult = PointsEarningByOrderResult;
		this.ShopCode = ShopCode;
	}
}
