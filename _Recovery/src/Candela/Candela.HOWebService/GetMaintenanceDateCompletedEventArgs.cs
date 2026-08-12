using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic.CompilerServices;

namespace Candela.HOWebService;

/// <remarks />
[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("System.Web.Services", "4.8.4084.0")]
public class GetMaintenanceDateCompletedEventArgs : AsyncCompletedEventArgs
{
	private object[] results;

	public string Result
	{
		get
		{
			RaiseExceptionIfNecessary();
			return Conversions.ToString(results[0]);
		}
	}

	internal GetMaintenanceDateCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState)
		: base(exception, cancelled, RuntimeHelpers.GetObjectValue(userState))
	{
		this.results = results;
	}
}
