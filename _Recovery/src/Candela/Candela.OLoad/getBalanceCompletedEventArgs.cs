using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace Candela.OLoad;

[DesignerCategory("code")]
[DebuggerStepThrough]
[GeneratedCode("System.Web.Services", "4.0.30319.34209")]
public class getBalanceCompletedEventArgs : AsyncCompletedEventArgs
{
	private object[] results;

	/// <remarks />
	public MESSAGE_RESPONSE6 Result
	{
		get
		{
			RaiseExceptionIfNecessary();
			return (MESSAGE_RESPONSE6)results[0];
		}
	}

	internal getBalanceCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState)
		: base(exception, cancelled, RuntimeHelpers.GetObjectValue(userState))
	{
		this.results = results;
	}
}
