using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic.CompilerServices;

namespace DAL.TcpService;
[DesignerCategory("code")]
[DebuggerStepThrough]
[GeneratedCode("System.Web.Services", "4.7.3056.0")]
public class GetFBRInvoiceNumberByModelCompletedEventArgs : AsyncCompletedEventArgs
{
	private object[] results;

	/// <remarks />
	public string Result
	{
		get
		{
			RaiseExceptionIfNecessary();
			return Conversions.ToString(results[0]);
		}
	}

	internal GetFBRInvoiceNumberByModelCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState)
		: base(exception, cancelled, RuntimeHelpers.GetObjectValue(userState))
	{
		this.results = results;
	}
}
