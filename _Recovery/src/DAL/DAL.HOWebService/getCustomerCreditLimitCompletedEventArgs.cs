using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic.CompilerServices;

namespace DAL.HOWebService;

/// <remarks />
[GeneratedCode("System.Web.Services", "4.6.1586.0")]
[DesignerCategory("code")]
[DebuggerStepThrough]
public class getCustomerCreditLimitCompletedEventArgs : AsyncCompletedEventArgs
{
	private object[] results;

	public long Result
	{
		get
		{
			RaiseExceptionIfNecessary();
			return Conversions.ToLong(results[0]);
		}
	}

	internal getCustomerCreditLimitCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState)
		: base(exception, cancelled, RuntimeHelpers.GetObjectValue(userState))
	{
		this.results = results;
	}
}
