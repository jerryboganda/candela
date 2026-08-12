using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;
using Microsoft.VisualBasic.CompilerServices;

namespace DAL.MakGlobalService;

[DataContract(Namespace = "http://tempuri.org/")]
[DebuggerStepThrough]
[GeneratedCode("System.ServiceModel", "4.0.0.0")]
public class CancelPointsRedeemByorderRequestBody
{
	[DataMember(EmitDefaultValue = false, Order = 0)]
	public string ShopName;

	[DataMember(EmitDefaultValue = false, Order = 1)]
	public string ShopCode;

	[DataMember(EmitDefaultValue = false, Order = 2)]
	public string OrderNumber;

	[DataMember(EmitDefaultValue = false, Order = 3)]
	public string CustomerCardNumber;

	public CancelPointsRedeemByorderRequestBody()
	{
	}

	public CancelPointsRedeemByorderRequestBody(string ShopName, string ShopCode, string OrderNumber, string CustomerCardNumber)
	{
		this.ShopName = ShopName;
		this.ShopCode = ShopCode;
		this.OrderNumber = OrderNumber;
		this.CustomerCardNumber = CustomerCardNumber;
	}
}
