using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic.CompilerServices;

namespace Candela.HOWebService;

/// <remarks />
[GeneratedCode("System.Web.Services", "4.8.4084.0")]
[DesignerCategory("code")]
[DebuggerStepThrough]
public class IsValidForReturnCompletedEventArgs : AsyncCompletedEventArgs
{
	private object[] results;

	public double Result
	{
		get
		{
			RaiseExceptionIfNecessary();
			return Conversions.ToDouble(results[0]);
		}
	}

	internal IsValidForReturnCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState)
		: base(exception, cancelled, RuntimeHelpers.GetObjectValue(userState))
	{
		this.results = results;
	}
}
