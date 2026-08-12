using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic.CompilerServices;

namespace Candela.HOWebService;

[DebuggerStepThrough]
[GeneratedCode("System.Web.Services", "4.8.4084.0")]
[DesignerCategory("code")]
public class InsertGiftCardDataForRedemptionCompletedEventArgs : AsyncCompletedEventArgs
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

	internal InsertGiftCardDataForRedemptionCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState)
		: base(exception, cancelled, RuntimeHelpers.GetObjectValue(userState))
	{
		this.results = results;
	}
}
