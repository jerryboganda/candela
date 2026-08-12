using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic.CompilerServices;

namespace Candela.Online_Activation;

[GeneratedCode("System.Web.Services", "4.8.4084.0")]
[DesignerCategory("code")]
[DebuggerStepThrough]
public class ActivateAndRegisterKeyCompletedEventArgs : AsyncCompletedEventArgs
{
	private object[] results;

	/// <remarks />
	public bool Result
	{
		get
		{
			RaiseExceptionIfNecessary();
			return Conversions.ToBoolean(results[0]);
		}
	}

	internal ActivateAndRegisterKeyCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState)
		: base(exception, cancelled, RuntimeHelpers.GetObjectValue(userState))
	{
		this.results = results;
	}
}
