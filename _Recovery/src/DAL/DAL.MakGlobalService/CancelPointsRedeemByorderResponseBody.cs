using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;
using Microsoft.VisualBasic.CompilerServices;

namespace DAL.MakGlobalService;

[DebuggerStepThrough]
[GeneratedCode("System.ServiceModel", "4.0.0.0")]
[DataContract(Namespace = "http://tempuri.org/")]
public class CancelPointsRedeemByorderResponseBody
{
	[DataMember(EmitDefaultValue = false, Order = 0)]
	public redemptionResponse CancelPointsRedeemByorderResult;

	[DataMember(EmitDefaultValue = false, Order = 1)]
	public string ShopCode;

	public CancelPointsRedeemByorderResponseBody()
	{
	}

	public CancelPointsRedeemByorderResponseBody(redemptionResponse CancelPointsRedeemByorderResult, string ShopCode)
	{
		this.CancelPointsRedeemByorderResult = CancelPointsRedeemByorderResult;
		this.ShopCode = ShopCode;
	}
}
