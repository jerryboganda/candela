using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic.CompilerServices;

namespace DAL.HOWebService;

/// <remarks />
[DebuggerStepThrough]
[GeneratedCode("System.Web.Services", "4.6.1586.0")]
[DesignerCategory("code")]
public class FetchDataLog1CompletedEventArgs : AsyncCompletedEventArgs
{
	private object[] results;

	public DataLog[] Result
	{
		get
		{
			RaiseExceptionIfNecessary();
			return (DataLog[])results[0];
		}
	}

	internal FetchDataLog1CompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState)
		: base(exception, cancelled, RuntimeHelpers.GetObjectValue(userState))
	{
		this.results = results;
	}
}
