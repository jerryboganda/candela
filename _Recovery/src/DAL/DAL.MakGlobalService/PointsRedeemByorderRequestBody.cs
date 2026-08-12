using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;
using Microsoft.VisualBasic.CompilerServices;

namespace DAL.MakGlobalService;
[DebuggerStepThrough]
[GeneratedCode("System.ServiceModel", "4.0.0.0")]
[DataContract(Namespace = "http://tempuri.org/")]
public class PointsRedeemByorderRequestBody
{
	[DataMember(EmitDefaultValue = false, Order = 0)]
	public string ShopName;

	[DataMember(EmitDefaultValue = false, Order = 1)]
	public string ShopCode;

	[DataMember(EmitDefaultValue = false, Order = 2)]
	public string OrderNumber;

	[DataMember(EmitDefaultValue = false, Order = 3)]
	public string CustomerCardNumber;

	[DataMember(Order = 4)]
	public DateTime OrderDataTime;

	[DataMember(Order = 5)]
	public double PointsToRedeem;

	public PointsRedeemByorderRequestBody()
	{
	}

	public PointsRedeemByorderRequestBody(string ShopName, string ShopCode, string OrderNumber, string CustomerCardNumber, DateTime OrderDataTime, double PointsToRedeem)
	{
		this.ShopName = ShopName;
		this.ShopCode = ShopCode;
		this.OrderNumber = OrderNumber;
		this.CustomerCardNumber = CustomerCardNumber;
		this.OrderDataTime = OrderDataTime;
		this.PointsToRedeem = PointsToRedeem;
	}
}
