using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;
using Microsoft.VisualBasic.CompilerServices;

namespace DAL.MakGlobalService;
[GeneratedCode("System.ServiceModel", "4.0.0.0")]
[DataContract(Namespace = "http://tempuri.org/")]
[DebuggerStepThrough]
public class PointsEarningByOrderRequestBody
{
	[DataMember(EmitDefaultValue = false, Order = 0)]
	public string ShopName;

	[DataMember(EmitDefaultValue = false, Order = 1)]
	public string ShopCode;

	[DataMember(EmitDefaultValue = false, Order = 2)]
	public string InvoiceNumber;

	[DataMember(EmitDefaultValue = false, Order = 3)]
	public string CustomerCardNumber;

	[DataMember(Order = 4)]
	public DateTime InvoiceDataTime;

	[DataMember(Order = 5)]
	public double TotalSalevalue;

	[DataMember(Order = 6)]
	public double TotalDiscountValue;

	[DataMember(EmitDefaultValue = false, Order = 7)]
	public string Ordernumber;

	[DataMember(EmitDefaultValue = false, Order = 8)]
	public TransactionProduct[] ListofProducts;

	public PointsEarningByOrderRequestBody()
	{
	}

	public PointsEarningByOrderRequestBody(string ShopName, string ShopCode, string InvoiceNumber, string CustomerCardNumber, DateTime InvoiceDataTime, double TotalSalevalue, double TotalDiscountValue, string Ordernumber, TransactionProduct[] ListofProducts)
	{
		this.ShopName = ShopName;
		this.ShopCode = ShopCode;
		this.InvoiceNumber = InvoiceNumber;
		this.CustomerCardNumber = CustomerCardNumber;
		this.InvoiceDataTime = InvoiceDataTime;
		this.TotalSalevalue = TotalSalevalue;
		this.TotalDiscountValue = TotalDiscountValue;
		this.Ordernumber = Ordernumber;
		this.ListofProducts = ListofProducts;
	}
}
