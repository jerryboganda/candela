using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic.CompilerServices;

namespace DAL.HOWebService;
[DesignerCategory("code")]
[GeneratedCode("System.Web.Services", "4.6.1586.0")]
[DebuggerStepThrough]
public class IsValidForReturn_WithDiscountCompletedEventArgs : AsyncCompletedEventArgs
{
	private object[] results;

	/// <remarks />
	public DataTable Result
	{
		get
		{
			RaiseExceptionIfNecessary();
			return (DataTable)results[0];
		}
	}

	internal IsValidForReturn_WithDiscountCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState)
		: base(exception, cancelled, RuntimeHelpers.GetObjectValue(userState))
	{
		this.results = results;
	}
}
