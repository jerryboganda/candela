using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;
using Microsoft.VisualBasic.CompilerServices;

namespace DAL.MakGlobalService;

[DataContract(Namespace = "http://tempuri.org/")]
[DebuggerStepThrough]
[GeneratedCode("System.ServiceModel", "4.0.0.0")]
public class PointsReversalResponseBody
{
	[DataMember(EmitDefaultValue = false, Order = 0)]
	public PurchaseReversalResponse PointsReversalResult;

	[DataMember(EmitDefaultValue = false, Order = 1)]
	public string ShopCode;

	public PointsReversalResponseBody()
	{
	}

	public PointsReversalResponseBody(PurchaseReversalResponse PointsReversalResult, string ShopCode)
	{
		this.PointsReversalResult = PointsReversalResult;
		this.ShopCode = ShopCode;
	}
}
