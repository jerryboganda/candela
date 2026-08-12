using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;
using Microsoft.VisualBasic.CompilerServices;

namespace DAL.MakGlobalService;

[DebuggerStepThrough]
[DataContract(Namespace = "http://tempuri.org/")]
[GeneratedCode("System.ServiceModel", "4.0.0.0")]
public class PointsReversalRequestBody
{
	[DataMember(EmitDefaultValue = false, Order = 0)]
	public string ShopName;

	[DataMember(EmitDefaultValue = false, Order = 1)]
	public string ShopCode;

	[DataMember(EmitDefaultValue = false, Order = 2)]
	public string OriginalInvoiceNumber;

	[DataMember(EmitDefaultValue = false, Order = 3)]
	public string InvoiceNumber;

	[DataMember(EmitDefaultValue = false, Order = 4)]
	public string CustomerCardNumber;

	[DataMember(Order = 5)]
	public DateTime InvoiceDataTime;

	[DataMember(Order = 6)]
	public double TotalSalevalue;

	[DataMember(Order = 7)]
	public double PointsRedeemed;

	[DataMember(Order = 8)]
	public double TotalDiscountValue;

	[DataMember(EmitDefaultValue = false, Order = 9)]
	public TransactionProduct[] ListofProducts;

	public PointsReversalRequestBody()
	{
	}

	public PointsReversalRequestBody(string ShopName, string ShopCode, string OriginalInvoiceNumber, string InvoiceNumber, string CustomerCardNumber, DateTime InvoiceDataTime, double TotalSalevalue, double PointsRedeemed, double TotalDiscountValue, TransactionProduct[] ListofProducts)
	{
		this.ShopName = ShopName;
		this.ShopCode = ShopCode;
		this.OriginalInvoiceNumber = OriginalInvoiceNumber;
		this.InvoiceNumber = InvoiceNumber;
		this.CustomerCardNumber = CustomerCardNumber;
		this.InvoiceDataTime = InvoiceDataTime;
		this.TotalSalevalue = TotalSalevalue;
		this.PointsRedeemed = PointsRedeemed;
		this.TotalDiscountValue = TotalDiscountValue;
		this.ListofProducts = ListofProducts;
	}
}
