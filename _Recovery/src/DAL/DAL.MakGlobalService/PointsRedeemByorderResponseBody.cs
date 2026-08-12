using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;
using Microsoft.VisualBasic.CompilerServices;

namespace DAL.MakGlobalService;
[GeneratedCode("System.ServiceModel", "4.0.0.0")]
[DataContract(Namespace = "http://tempuri.org/")]
[DebuggerStepThrough]
public class PointsRedeemByorderResponseBody
{
	[DataMember(EmitDefaultValue = false, Order = 0)]
	public redemptionResponse PointsRedeemByorderResult;

	[DataMember(EmitDefaultValue = false, Order = 1)]
	public string ShopCode;

	public PointsRedeemByorderResponseBody()
	{
	}

	public PointsRedeemByorderResponseBody(redemptionResponse PointsRedeemByorderResult, string ShopCode)
	{
		this.PointsRedeemByorderResult = PointsRedeemByorderResult;
		this.ShopCode = ShopCode;
	}
}
