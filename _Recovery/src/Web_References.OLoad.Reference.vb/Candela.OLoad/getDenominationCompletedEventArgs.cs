using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace Candela.OLoad;

[DesignerCategory("code")]
[GeneratedCode("System.Web.Services", "4.0.30319.34209")]
[DebuggerStepThrough]
public class getDenominationCompletedEventArgs : AsyncCompletedEventArgs
{
	private object[] results;

	public MESSAGE_RESPONSE Result
	{
		get
		{
			RaiseExceptionIfNecessary();
			return (MESSAGE_RESPONSE)results[0];
		}
	}

	internal getDenominationCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState)
		: base(exception, cancelled, RuntimeHelpers.GetObjectValue(userState))
	{
		this.results = results;
	}
}
