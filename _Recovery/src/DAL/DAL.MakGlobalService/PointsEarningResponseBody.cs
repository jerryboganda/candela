using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;
using Microsoft.VisualBasic.CompilerServices;

namespace DAL.MakGlobalService;
[GeneratedCode("System.ServiceModel", "4.0.0.0")]
[DebuggerStepThrough]
[DataContract(Namespace = "http://tempuri.org/")]
public class PointsEarningResponseBody
{
	[DataMember(EmitDefaultValue = false, Order = 0)]
	public PurchaseResponse PointsEarningResult;

	[DataMember(EmitDefaultValue = false, Order = 1)]
	public string ShopCode;

	public PointsEarningResponseBody()
	{
	}

	public PointsEarningResponseBody(PurchaseResponse PointsEarningResult, string ShopCode)
	{
		this.PointsEarningResult = PointsEarningResult;
		this.ShopCode = ShopCode;
	}
}
