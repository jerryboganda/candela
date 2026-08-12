using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic.CompilerServices;

namespace DAL.HOWebService;

/// <remarks />
[DesignerCategory("code")]
[GeneratedCode("System.Web.Services", "4.6.1586.0")]
[DebuggerStepThrough]
public class QuickDefineTourTransportCompletedEventArgs : AsyncCompletedEventArgs
{
	private object[] results;

	public int Result
	{
		get
		{
			RaiseExceptionIfNecessary();
			return Conversions.ToInteger(results[0]);
		}
	}

	internal QuickDefineTourTransportCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState)
		: base(exception, cancelled, RuntimeHelpers.GetObjectValue(userState))
	{
		this.results = results;
	}
}
