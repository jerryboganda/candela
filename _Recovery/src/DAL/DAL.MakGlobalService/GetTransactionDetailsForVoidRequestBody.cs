using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.Serialization;
using Microsoft.VisualBasic.CompilerServices;

namespace DAL.MakGlobalService;

[EditorBrowsable(EditorBrowsableState.Advanced)]
[DataContract(Namespace = "http://tempuri.org/")]
[GeneratedCode("System.ServiceModel", "4.0.0.0")]
[DebuggerStepThrough]
public class GetTransactionDetailsForVoidRequestBody
{
	[DataMember(EmitDefaultValue = false, Order = 0)]
	public string ShopCode;

	[DataMember(EmitDefaultValue = false, Order = 1)]
	public string InvoiceNumber;

	public GetTransactionDetailsForVoidRequestBody()
	{
	}

	public GetTransactionDetailsForVoidRequestBody(string ShopCode, string InvoiceNumber)
	{
		this.ShopCode = ShopCode;
		this.InvoiceNumber = InvoiceNumber;
	}
}
