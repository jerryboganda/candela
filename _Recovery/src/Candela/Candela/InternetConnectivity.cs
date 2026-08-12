using System;
using System.Diagnostics;
using System.Net;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Candela;

internal sealed class InternetConnectivity
{
	[DebuggerNonUserCode]
	public InternetConnectivity()
	{
	}

	public static bool CheckInternetConnectivity()
	{
		bool result;
		try
		{
			Application.DoEvents();
			object obj = new WebClient();
			try
			{
				object objectValue = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(obj, null, "OpenRead", new object[1] { "http://www.google.com" }, null, null, null));
				try
				{
					Application.DoEvents();
					result = true;
				}
				finally
				{
					if (objectValue != null)
					{
						((IDisposable)objectValue).Dispose();
					}
				}
			}
			finally
			{
				if (obj != null)
				{
					((IDisposable)obj).Dispose();
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			result = false;
			ProjectData.ClearProjectError();
		}
		return result;
	}
}
