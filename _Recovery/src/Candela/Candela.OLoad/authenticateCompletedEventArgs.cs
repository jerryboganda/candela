using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace Candela.OLoad;

/// <remarks />
[DebuggerStepThrough]
[GeneratedCode("System.Web.Services", "4.0.30319.34209")]
[DesignerCategory("code")]
public class authenticateCompletedEventArgs : AsyncCompletedEventArgs
{
	private object[] results;

	public MESSAGE_RESPONSE5 Result
	{
		get
		{
			RaiseExceptionIfNecessary();
			return (MESSAGE_RESPONSE5)results[0];
		}
	}

	internal authenticateCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState)
		: base(exception, cancelled, RuntimeHelpers.GetObjectValue(userState))
	{
		this.results = results;
	}
}
