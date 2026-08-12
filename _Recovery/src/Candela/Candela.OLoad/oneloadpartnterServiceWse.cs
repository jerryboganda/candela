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
using Candela.My;
using Microsoft.Web.Services3;

namespace Candela.OLoad;

/// <remarks />
[WebServiceBinding(Name = "oneload-partnter", Namespace = "http://j2ee.netbeans.org/wsdl/oneload-client-services/wsdl/oneload-partnter")]
[DebuggerStepThrough]
[GeneratedCode("System.Web.Services", "4.0.30319.34209")]
[DesignerCategory("code")]
public class oneloadpartnterServiceWse : WebServicesClientProtocol
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private SendOrPostCallback getDenominationOperationCompleted;

	private SendOrPostCallback getServiceProviderOperationCompleted;

	private SendOrPostCallback buyVoucherOperationCompleted;

	private SendOrPostCallback authenticateOperationCompleted;

	private SendOrPostCallback getBalanceOperationCompleted;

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

	[method: DebuggerNonUserCode]
	public event getDenominationCompletedEventHandler getDenominationCompleted;

	/// <remarks />
	[method: DebuggerNonUserCode]
	public event getServiceProviderCompletedEventHandler getServiceProviderCompleted;

	[method: DebuggerNonUserCode]
	public event buyVoucherCompletedEventHandler buyVoucherCompleted;

	/// <remarks />
	[method: DebuggerNonUserCode]
	public event authenticateCompletedEventHandler authenticateCompleted;

	[method: DebuggerNonUserCode]
	public event getBalanceCompletedEventHandler getBalanceCompleted;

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

	/// <remarks />
	public oneloadpartnterServiceWse()
	{
		__ENCAddToList(this);
		Url = MySettings.Default.Candela_OLoad_oneload_partnterService;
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
	[SoapDocumentMethod("getDenomination", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Bare)]
	[return: XmlElement("MESSAGE_RESPONSE", Namespace = "http://xml.netbeans.org/schema/GetDenominationsResponse")]
	public MESSAGE_RESPONSE getDenomination([XmlElement(Namespace = "http://xml.netbeans.org/schema/DenominationRequest")] MESSAGE_REQUEST MESSAGE_REQUEST)
	{
		object[] array = Invoke("getDenomination", new object[1] { MESSAGE_REQUEST });
		return (MESSAGE_RESPONSE)array[0];
	}

	public void getDenominationAsync(MESSAGE_REQUEST MESSAGE_REQUEST)
	{
		getDenominationAsync(MESSAGE_REQUEST, null);
	}

	/// <remarks />
	public void getDenominationAsync(MESSAGE_REQUEST MESSAGE_REQUEST, object userState)
	{
		if (getDenominationOperationCompleted == null)
		{
			getDenominationOperationCompleted = OngetDenominationOperationCompleted;
		}
		InvokeAsync("getDenomination", new object[1] { MESSAGE_REQUEST }, getDenominationOperationCompleted, RuntimeHelpers.GetObjectValue(userState));
	}

	private void OngetDenominationOperationCompleted(object arg)
	{
		if (getDenominationCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			getDenominationCompleted?.Invoke(this, new getDenominationCompletedEventArgs(e.Results, e.Error, e.Cancelled, RuntimeHelpers.GetObjectValue(e.UserState)));
		}
	}

	[SoapDocumentMethod("getServiceProvider", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Bare)]
	[return: XmlElement("MESSAGE_RESPONSE", Namespace = "http://xml.netbeans.org/schema/GetServiceProvidersResponse")]
	public MESSAGE_RESPONSE2 getServiceProvider([XmlElement(Namespace = "http://xml.netbeans.org/schema/ServiceProviderRequest")] MESSAGE_REQUEST1 MESSAGE_REQUEST)
	{
		object[] array = Invoke("getServiceProvider", new object[1] { MESSAGE_REQUEST });
		return (MESSAGE_RESPONSE2)array[0];
	}

	/// <remarks />
	public void getServiceProviderAsync(MESSAGE_REQUEST1 MESSAGE_REQUEST)
	{
		getServiceProviderAsync(MESSAGE_REQUEST, null);
	}

	public void getServiceProviderAsync(MESSAGE_REQUEST1 MESSAGE_REQUEST, object userState)
	{
		if (getServiceProviderOperationCompleted == null)
		{
			getServiceProviderOperationCompleted = OngetServiceProviderOperationCompleted;
		}
		InvokeAsync("getServiceProvider", new object[1] { MESSAGE_REQUEST }, getServiceProviderOperationCompleted, RuntimeHelpers.GetObjectValue(userState));
	}

	private void OngetServiceProviderOperationCompleted(object arg)
	{
		if (getServiceProviderCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			getServiceProviderCompleted?.Invoke(this, new getServiceProviderCompletedEventArgs(e.Results, e.Error, e.Cancelled, RuntimeHelpers.GetObjectValue(e.UserState)));
		}
	}

	/// <remarks />
	[SoapDocumentMethod("buyVoucher", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Bare)]
	[return: XmlElement("MESSAGE_RESPONSE", Namespace = "http://xml.netbeans.org/schema/BuyResponse")]
	public MESSAGE_RESPONSE4 buyVoucher([XmlElement(Namespace = "http://xml.netbeans.org/schema/BuyRequest")] MESSAGE_REQUEST2 MESSAGE_REQUEST)
	{
		object[] array = Invoke("buyVoucher", new object[1] { MESSAGE_REQUEST });
		return (MESSAGE_RESPONSE4)array[0];
	}

	public void buyVoucherAsync(MESSAGE_REQUEST2 MESSAGE_REQUEST)
	{
		buyVoucherAsync(MESSAGE_REQUEST, null);
	}

	/// <remarks />
	public void buyVoucherAsync(MESSAGE_REQUEST2 MESSAGE_REQUEST, object userState)
	{
		if (buyVoucherOperationCompleted == null)
		{
			buyVoucherOperationCompleted = OnbuyVoucherOperationCompleted;
		}
		InvokeAsync("buyVoucher", new object[1] { MESSAGE_REQUEST }, buyVoucherOperationCompleted, RuntimeHelpers.GetObjectValue(userState));
	}

	private void OnbuyVoucherOperationCompleted(object arg)
	{
		if (buyVoucherCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			buyVoucherCompleted?.Invoke(this, new buyVoucherCompletedEventArgs(e.Results, e.Error, e.Cancelled, RuntimeHelpers.GetObjectValue(e.UserState)));
		}
	}

	[SoapDocumentMethod("authenticate", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Bare)]
	[return: XmlElement("MESSAGE_RESPONSE", Namespace = "http://api.oneloadpk.com/schema/AuthenticationResponse")]
	public MESSAGE_RESPONSE5 authenticate([XmlElement(Namespace = "http://api.oneloadpk.com/schema/AuthenticationRequest")] MESSAGE_REQUEST3 MESSAGE_REQUEST)
	{
		object[] array = Invoke("authenticate", new object[1] { MESSAGE_REQUEST });
		return (MESSAGE_RESPONSE5)array[0];
	}

	/// <remarks />
	public void authenticateAsync(MESSAGE_REQUEST3 MESSAGE_REQUEST)
	{
		authenticateAsync(MESSAGE_REQUEST, null);
	}

	public void authenticateAsync(MESSAGE_REQUEST3 MESSAGE_REQUEST, object userState)
	{
		if (authenticateOperationCompleted == null)
		{
			authenticateOperationCompleted = OnauthenticateOperationCompleted;
		}
		InvokeAsync("authenticate", new object[1] { MESSAGE_REQUEST }, authenticateOperationCompleted, RuntimeHelpers.GetObjectValue(userState));
	}

	private void OnauthenticateOperationCompleted(object arg)
	{
		if (authenticateCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			authenticateCompleted?.Invoke(this, new authenticateCompletedEventArgs(e.Results, e.Error, e.Cancelled, RuntimeHelpers.GetObjectValue(e.UserState)));
		}
	}

	/// <remarks />
	[SoapDocumentMethod("getBalance", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Bare)]
	[return: XmlElement("MESSAGE_RESPONSE", Namespace = "http://api.oneloadpk.com/schema/BalanceResponse")]
	public MESSAGE_RESPONSE6 getBalance([XmlElement(Namespace = "http://api.oneloadpk.com/schema/BalanceRequest")] MESSAGE_REQUEST4 MESSAGE_REQUEST)
	{
		object[] array = Invoke("getBalance", new object[1] { MESSAGE_REQUEST });
		return (MESSAGE_RESPONSE6)array[0];
	}

	public void getBalanceAsync(MESSAGE_REQUEST4 MESSAGE_REQUEST)
	{
		getBalanceAsync(MESSAGE_REQUEST, null);
	}

	/// <remarks />
	public void getBalanceAsync(MESSAGE_REQUEST4 MESSAGE_REQUEST, object userState)
	{
		if (getBalanceOperationCompleted == null)
		{
			getBalanceOperationCompleted = OngetBalanceOperationCompleted;
		}
		InvokeAsync("getBalance", new object[1] { MESSAGE_REQUEST }, getBalanceOperationCompleted, RuntimeHelpers.GetObjectValue(userState));
	}

	private void OngetBalanceOperationCompleted(object arg)
	{
		if (getBalanceCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			getBalanceCompleted?.Invoke(this, new getBalanceCompletedEventArgs(e.Results, e.Error, e.Cancelled, RuntimeHelpers.GetObjectValue(e.UserState)));
		}
	}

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
