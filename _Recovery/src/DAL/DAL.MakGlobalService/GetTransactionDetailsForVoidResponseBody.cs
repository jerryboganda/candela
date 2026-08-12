using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.Serialization;
using Microsoft.VisualBasic.CompilerServices;

namespace DAL.MakGlobalService;

[GeneratedCode("System.ServiceModel", "4.0.0.0")]
[DebuggerStepThrough]
[DataContract(Namespace = "http://tempuri.org/")]
[EditorBrowsable(EditorBrowsableState.Advanced)]
public class GetTransactionDetailsForVoidResponseBody
{
	[DataMember(EmitDefaultValue = false, Order = 0)]
	public TransactionDataForVoid GetTransactionDetailsForVoidResult;

	public GetTransactionDetailsForVoidResponseBody()
	{
	}

	public GetTransactionDetailsForVoidResponseBody(TransactionDataForVoid GetTransactionDetailsForVoidResult)
	{
		this.GetTransactionDetailsForVoidResult = GetTransactionDetailsForVoidResult;
	}
}
