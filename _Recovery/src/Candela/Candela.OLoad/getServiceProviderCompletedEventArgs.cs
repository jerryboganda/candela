using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace Candela.OLoad;

/// <remarks />
[GeneratedCode("System.Web.Services", "4.0.30319.34209")]
[DesignerCategory("code")]
[DebuggerStepThrough]
public class getServiceProviderCompletedEventArgs : AsyncCompletedEventArgs
{
	private object[] results;

	public MESSAGE_RESPONSE2 Result
	{
		get
		{
			RaiseExceptionIfNecessary();
			return (MESSAGE_RESPONSE2)results[0];
		}
	}

	internal getServiceProviderCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState)
		: base(exception, cancelled, RuntimeHelpers.GetObjectValue(userState))
	{
		this.results = results;
	}
}
