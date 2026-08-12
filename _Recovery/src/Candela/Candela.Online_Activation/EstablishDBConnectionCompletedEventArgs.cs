using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace Candela.Online_Activation;

[DebuggerStepThrough]
[GeneratedCode("System.Web.Services", "4.8.4084.0")]
[DesignerCategory("code")]
public class EstablishDBConnectionCompletedEventArgs : AsyncCompletedEventArgs
{
	private object[] results;

	/// <remarks />
	public MySqlConnection Result
	{
		get
		{
			RaiseExceptionIfNecessary();
			return (MySqlConnection)results[0];
		}
	}

	internal EstablishDBConnectionCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState)
		: base(exception, cancelled, RuntimeHelpers.GetObjectValue(userState))
	{
		this.results = results;
	}
}
