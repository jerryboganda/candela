using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Web.Services;
using System.Web.Services.Description;
using System.Web.Services.Protocols;
using System.Xml.Serialization;
using DAL.My;
using Microsoft.VisualBasic.CompilerServices;

namespace DAL.TcpService;
[DebuggerStepThrough]
[GeneratedCode("System.Web.Services", "4.7.3056.0")]
[DesignerCategory("code")]
[WebServiceBinding(Name = "BasicHttpBinding_ITcpService", Namespace = "http://tempuri.org/")]
public class TcpService : SoapHttpClientProtocol
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private SendOrPostCallback GetFBRInvoiceNumberByModelOperationCompleted;

	private SendOrPostCallback CloseOfDaySummaryOperationCompleted;

	private bool useDefaultCredentialsSetExplicitly;

	public new string Url
	{
		get
		{
			return base.Url;
		}
		set
		{
			if ((IsLocalFileSystemWebService(base.Url) && !useDefaultCredentialsSetExplicitly && !IsLocalFileSystemWebService(value)) ? true : false)
			{
				base.UseDefaultCredentials = false;
			}
			base.Url = value;
		}
	}

	public new bool UseDefaultCredentials
	{
		get
		{
			return base.UseDefaultCredentials;
		}
		set
		{
			base.UseDefaultCredentials = value;
			useDefaultCredentialsSetExplicitly = true;
		}
	}

	/// <remarks />
	[method: DebuggerNonUserCode]
	public event GetFBRInvoiceNumberByModelCompletedEventHandler GetFBRInvoiceNumberByModelCompleted;

	[method: DebuggerNonUserCode]
	public event CloseOfDaySummaryCompletedEventHandler CloseOfDaySummaryCompleted;

	[DebuggerNonUserCode]
	private static void __ENCAddToList(object value)
	{
		checked
		{
			lock (__ENCList)
			{
				if (__ENCList.Count == __ENCList.Capacity)
				{
					int num = 0;
					int num2 = __ENCList.Count - 1;
					int num3 = 0;
					while (true)
					{
						int num4 = num3;
						int num5 = num2;
						if (num4 > num5)
						{
							break;
						}
						WeakReference weakReference = __ENCList[num3];
						if (weakReference.IsAlive)
						{
							if (num3 != num)
							{
								__ENCList[num] = __ENCList[num3];
							}
							num++;
						}
						num3++;
					}
					__ENCList.RemoveRange(num, __ENCList.Count - num);
					__ENCList.Capacity = __ENCList.Count;
				}
				__ENCList.Add(new WeakReference(RuntimeHelpers.GetObjectValue(value)));
			}
		}
	}

	public TcpService()
	{
		__ENCAddToList(this);
		Url = MySettings.Default.DAL_TcpService_TcpService;
		if (IsLocalFileSystemWebService(Url))
		{
			UseDefaultCredentials = true;
			useDefaultCredentialsSetExplicitly = false;
		}
		else
		{
			useDefaultCredentialsSetExplicitly = true;
		}
	}

	/// <remarks />
	[SoapDocumentMethod("http://tempuri.org/ITcpService/GetFBRInvoiceNumberByModel", RequestNamespace = "http://tempuri.org/", ResponseNamespace = "http://tempuri.org/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	[return: XmlElement(IsNullable = true)]
	public string GetFBRInvoiceNumberByModel([XmlElement(IsNullable = true)] Invoice invoice)
	{
		object[] array = Invoke("GetFBRInvoiceNumberByModel", new object[1] { invoice });
		return Conversions.ToString(array[0]);
	}

	public void GetFBRInvoiceNumberByModelAsync(Invoice invoice)
	{
		GetFBRInvoiceNumberByModelAsync(invoice, null);
	}

	/// <remarks />
	public void GetFBRInvoiceNumberByModelAsync(Invoice invoice, object userState)
	{
		if (GetFBRInvoiceNumberByModelOperationCompleted == null)
		{
			GetFBRInvoiceNumberByModelOperationCompleted = OnGetFBRInvoiceNumberByModelOperationCompleted;
		}
		InvokeAsync("GetFBRInvoiceNumberByModel", new object[1] { invoice }, GetFBRInvoiceNumberByModelOperationCompleted, RuntimeHelpers.GetObjectValue(userState));
	}

	private void OnGetFBRInvoiceNumberByModelOperationCompleted(object arg)
	{
		if (GetFBRInvoiceNumberByModelCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			GetFBRInvoiceNumberByModelCompleted?.Invoke(this, new GetFBRInvoiceNumberByModelCompletedEventArgs(e.Results, e.Error, e.Cancelled, RuntimeHelpers.GetObjectValue(e.UserState)));
		}
	}

	[SoapDocumentMethod("http://tempuri.org/ITcpService/CloseOfDaySummary", RequestNamespace = "http://tempuri.org/", ResponseNamespace = "http://tempuri.org/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	[return: XmlElement(IsNullable = true)]
	public string CloseOfDaySummary([XmlElement(IsNullable = true)] Summary summary)
	{
		object[] array = Invoke("CloseOfDaySummary", new object[1] { summary });
		return Conversions.ToString(array[0]);
	}

	/// <remarks />
	public void CloseOfDaySummaryAsync(Summary summary)
	{
		CloseOfDaySummaryAsync(summary, null);
	}

	public void CloseOfDaySummaryAsync(Summary summary, object userState)
	{
		if (CloseOfDaySummaryOperationCompleted == null)
		{
			CloseOfDaySummaryOperationCompleted = OnCloseOfDaySummaryOperationCompleted;
		}
		InvokeAsync("CloseOfDaySummary", new object[1] { summary }, CloseOfDaySummaryOperationCompleted, RuntimeHelpers.GetObjectValue(userState));
	}

	private void OnCloseOfDaySummaryOperationCompleted(object arg)
	{
		if (CloseOfDaySummaryCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			CloseOfDaySummaryCompleted?.Invoke(this, new CloseOfDaySummaryCompletedEventArgs(e.Results, e.Error, e.Cancelled, RuntimeHelpers.GetObjectValue(e.UserState)));
		}
	}

	/// <remarks />
	public new void CancelAsync(object userState)
	{
		base.CancelAsync(RuntimeHelpers.GetObjectValue(userState));
	}

	private bool IsLocalFileSystemWebService(string url)
	{
		if (url == null || (((object)url == string.Empty) ? true : false))
		{
			return false;
		}
		Uri uri = new Uri(url);
		if ((uri.Port >= 1024 && string.Compare(uri.Host, "localHost", StringComparison.OrdinalIgnoreCase) == 0) ? true : false)
		{
			return true;
		}
		return false;
	}
}
