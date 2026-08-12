using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace Candela.Online_Activation;

/// <remarks />
[DesignerCategory("code")]
[DebuggerStepThrough]
[GeneratedCode("System.Web.Services", "4.8.4084.0")]
public class GetDataUsingDataContractCompletedEventArgs : AsyncCompletedEventArgs
{
	private object[] results;

	public CompositeType Result
	{
		get
		{
			RaiseExceptionIfNecessary();
			return (CompositeType)results[0];
		}
	}

	internal GetDataUsingDataContractCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState)
		: base(exception, cancelled, RuntimeHelpers.GetObjectValue(userState))
	{
		this.results = results;
	}
}
