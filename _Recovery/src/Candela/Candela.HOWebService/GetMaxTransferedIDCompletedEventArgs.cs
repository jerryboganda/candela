using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic.CompilerServices;

namespace Candela.HOWebService;

[GeneratedCode("System.Web.Services", "4.8.4084.0")]
[DesignerCategory("code")]
[DebuggerStepThrough]
public class GetMaxTransferedIDCompletedEventArgs : AsyncCompletedEventArgs
{
	private object[] results;

	/// <remarks />
	public long Result
	{
		get
		{
			RaiseExceptionIfNecessary();
			return Conversions.ToLong(results[0]);
		}
	}

	internal GetMaxTransferedIDCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState)
		: base(exception, cancelled, RuntimeHelpers.GetObjectValue(userState))
	{
		this.results = results;
	}
}
