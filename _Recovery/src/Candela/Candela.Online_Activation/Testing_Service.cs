using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Web.Services;
using System.Web.Services.Description;
using System.Web.Services.Protocols;
using System.Xml.Serialization;
using Candela.My;
using Microsoft.VisualBasic.CompilerServices;

namespace Candela.Online_Activation;

[DebuggerStepThrough]
[WebServiceBinding(Name = "BasicHttpBinding_IService1", Namespace = "http://tempuri.org/")]
[DesignerCategory("code")]
[GeneratedCode("System.Web.Services", "4.8.4084.0")]
[XmlInclude(typeof(MarshalByRefObject))]
public class Testing_Service : SoapHttpClientProtocol
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private SendOrPostCallback GetDataOperationCompleted;

	private SendOrPostCallback GetDataUsingDataContractOperationCompleted;

	private SendOrPostCallback EstablishDBConnectionOperationCompleted;

	private SendOrPostCallback getKeyData_oldOperationCompleted;

	private SendOrPostCallback getKeyDataOperationCompleted;

	private SendOrPostCallback getAPILicenseOperationCompleted;

	private SendOrPostCallback getKeyData_ListOperationCompleted;

	private SendOrPostCallback ActivateAndRegisterKeyOperationCompleted;

	private SendOrPostCallback RegisterKeyOperationCompleted;

	private SendOrPostCallback ActivateKeyOperationCompleted;

	private SendOrPostCallback ExpiryDateUpdationOperationCompleted;

	private SendOrPostCallback ReleaseUpdateOperationCompleted;

	private SendOrPostCallback UpdateLicenseInfoInCandelaOperationCompleted;

	private SendOrPostCallback CandelaReleasesOperationCompleted;

	private SendOrPostCallback CandelaReleaseInfoOperationCompleted;

	private SendOrPostCallback getCompanyNameOperationCompleted;

	private SendOrPostCallback UpdateLatestFingerPrintOperationCompleted;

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
	public event GetDataCompletedEventHandler GetDataCompleted;

	[method: DebuggerNonUserCode]
	public event GetDataUsingDataContractCompletedEventHandler GetDataUsingDataContractCompleted;

	/// <remarks />
	[method: DebuggerNonUserCode]
	public event EstablishDBConnectionCompletedEventHandler EstablishDBConnectionCompleted;

	[method: DebuggerNonUserCode]
	public event getKeyData_oldCompletedEventHandler getKeyData_oldCompleted;

	/// <remarks />
	[method: DebuggerNonUserCode]
	public event getKeyDataCompletedEventHandler getKeyDataCompleted;

	[method: DebuggerNonUserCode]
	public event getAPILicenseCompletedEventHandler getAPILicenseCompleted;

	[method: DebuggerNonUserCode]
	public event getKeyData_ListCompletedEventHandler getKeyData_ListCompleted;

	/// <remarks />
	[method: DebuggerNonUserCode]
	public event ActivateAndRegisterKeyCompletedEventHandler ActivateAndRegisterKeyCompleted;

	[method: DebuggerNonUserCode]
	public event RegisterKeyCompletedEventHandler RegisterKeyCompleted;

	/// <remarks />
	[method: DebuggerNonUserCode]
	public event ActivateKeyCompletedEventHandler ActivateKeyCompleted;

	[method: DebuggerNonUserCode]
	public event ExpiryDateUpdationCompletedEventHandler ExpiryDateUpdationCompleted;

	/// <remarks />
	[method: DebuggerNonUserCode]
	public event ReleaseUpdateCompletedEventHandler ReleaseUpdateCompleted;

	[method: DebuggerNonUserCode]
	public event UpdateLicenseInfoInCandelaCompletedEventHandler UpdateLicenseInfoInCandelaCompleted;

	/// <remarks />
	[method: DebuggerNonUserCode]
	public event CandelaReleasesCompletedEventHandler CandelaReleasesCompleted;

	[method: DebuggerNonUserCode]
	public event CandelaReleaseInfoCompletedEventHandler CandelaReleaseInfoCompleted;

	/// <remarks />
	[method: DebuggerNonUserCode]
	public event getCompanyNameCompletedEventHandler getCompanyNameCompleted;

	[method: DebuggerNonUserCode]
	public event UpdateLatestFingerPrintCompletedEventHandler UpdateLatestFingerPrintCompleted;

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

	public Testing_Service()
	{
		__ENCAddToList(this);
		Url = MySettings.Default.Candela_Online_Activation_Testing_Service;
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

	[SoapDocumentMethod("http://tempuri.org/IService1/GetData", RequestNamespace = "http://tempuri.org/", ResponseNamespace = "http://tempuri.org/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	[return: XmlElement(IsNullable = true)]
	public string GetData(int value, [XmlIgnore] bool valueSpecified)
	{
		object[] array = Invoke("GetData", new object[2] { value, valueSpecified });
		return Conversions.ToString(array[0]);
	}

	/// <remarks />
	public void GetDataAsync(int value, bool valueSpecified)
	{
		GetDataAsync(value, valueSpecified, null);
	}

	public void GetDataAsync(int value, bool valueSpecified, object userState)
	{
		if (GetDataOperationCompleted == null)
		{
			GetDataOperationCompleted = OnGetDataOperationCompleted;
		}
		InvokeAsync("GetData", new object[2] { value, valueSpecified }, GetDataOperationCompleted, RuntimeHelpers.GetObjectValue(userState));
	}

	private void OnGetDataOperationCompleted(object arg)
	{
		if (GetDataCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			GetDataCompleted?.Invoke(this, new GetDataCompletedEventArgs(e.Results, e.Error, e.Cancelled, RuntimeHelpers.GetObjectValue(e.UserState)));
		}
	}

	/// <remarks />
	[SoapDocumentMethod("http://tempuri.org/IService1/GetDataUsingDataContract", RequestNamespace = "http://tempuri.org/", ResponseNamespace = "http://tempuri.org/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	[return: XmlElement(IsNullable = true)]
	public CompositeType GetDataUsingDataContract([XmlElement(IsNullable = true)] CompositeType composite)
	{
		object[] array = Invoke("GetDataUsingDataContract", new object[1] { composite });
		return (CompositeType)array[0];
	}

	public void GetDataUsingDataContractAsync(CompositeType composite)
	{
		GetDataUsingDataContractAsync(composite, null);
	}

	/// <remarks />
	public void GetDataUsingDataContractAsync(CompositeType composite, object userState)
	{
		if (GetDataUsingDataContractOperationCompleted == null)
		{
			GetDataUsingDataContractOperationCompleted = OnGetDataUsingDataContractOperationCompleted;
		}
		InvokeAsync("GetDataUsingDataContract", new object[1] { composite }, GetDataUsingDataContractOperationCompleted, RuntimeHelpers.GetObjectValue(userState));
	}

	private void OnGetDataUsingDataContractOperationCompleted(object arg)
	{
		if (GetDataUsingDataContractCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			GetDataUsingDataContractCompleted?.Invoke(this, new GetDataUsingDataContractCompletedEventArgs(e.Results, e.Error, e.Cancelled, RuntimeHelpers.GetObjectValue(e.UserState)));
		}
	}

	[SoapDocumentMethod("http://tempuri.org/IService1/EstablishDBConnection", RequestNamespace = "http://tempuri.org/", ResponseNamespace = "http://tempuri.org/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	[return: XmlElement(IsNullable = true)]
	public MySqlConnection EstablishDBConnection()
	{
		object[] array = Invoke("EstablishDBConnection", new object[0]);
		return (MySqlConnection)array[0];
	}

	/// <remarks />
	public void EstablishDBConnectionAsync()
	{
		EstablishDBConnectionAsync(null);
	}

	public void EstablishDBConnectionAsync(object userState)
	{
		if (EstablishDBConnectionOperationCompleted == null)
		{
			EstablishDBConnectionOperationCompleted = OnEstablishDBConnectionOperationCompleted;
		}
		InvokeAsync("EstablishDBConnection", new object[0], EstablishDBConnectionOperationCompleted, RuntimeHelpers.GetObjectValue(userState));
	}

	private void OnEstablishDBConnectionOperationCompleted(object arg)
	{
		if (EstablishDBConnectionCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			EstablishDBConnectionCompleted?.Invoke(this, new EstablishDBConnectionCompletedEventArgs(e.Results, e.Error, e.Cancelled, RuntimeHelpers.GetObjectValue(e.UserState)));
		}
	}

	/// <remarks />
	[SoapDocumentMethod("http://tempuri.org/IService1/getKeyData_old", RequestNamespace = "http://tempuri.org/", ResponseNamespace = "http://tempuri.org/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	[return: XmlElement(IsNullable = true)]
	public string getKeyData_old([XmlElement(IsNullable = true)] string ProductKey)
	{
		object[] array = Invoke("getKeyData_old", new object[1] { ProductKey });
		return Conversions.ToString(array[0]);
	}

	public void getKeyData_oldAsync(string ProductKey)
	{
		getKeyData_oldAsync(ProductKey, null);
	}

	/// <remarks />
	public void getKeyData_oldAsync(string ProductKey, object userState)
	{
		if (getKeyData_oldOperationCompleted == null)
		{
			getKeyData_oldOperationCompleted = OngetKeyData_oldOperationCompleted;
		}
		InvokeAsync("getKeyData_old", new object[1] { ProductKey }, getKeyData_oldOperationCompleted, RuntimeHelpers.GetObjectValue(userState));
	}

	private void OngetKeyData_oldOperationCompleted(object arg)
	{
		if (getKeyData_oldCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			getKeyData_oldCompleted?.Invoke(this, new getKeyData_oldCompletedEventArgs(e.Results, e.Error, e.Cancelled, RuntimeHelpers.GetObjectValue(e.UserState)));
		}
	}

	[SoapDocumentMethod("http://tempuri.org/IService1/getKeyData", RequestNamespace = "http://tempuri.org/", ResponseNamespace = "http://tempuri.org/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	[return: XmlElement(IsNullable = true)]
	public DataTable getKeyData([XmlElement(IsNullable = true)] string ProductKey)
	{
		object[] array = Invoke("getKeyData", new object[1] { ProductKey });
		return (DataTable)array[0];
	}

	/// <remarks />
	public void getKeyDataAsync(string ProductKey)
	{
		getKeyDataAsync(ProductKey, null);
	}

	public void getKeyDataAsync(string ProductKey, object userState)
	{
		if (getKeyDataOperationCompleted == null)
		{
			getKeyDataOperationCompleted = OngetKeyDataOperationCompleted;
		}
		InvokeAsync("getKeyData", new object[1] { ProductKey }, getKeyDataOperationCompleted, RuntimeHelpers.GetObjectValue(userState));
	}

	private void OngetKeyDataOperationCompleted(object arg)
	{
		if (getKeyDataCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			getKeyDataCompleted?.Invoke(this, new getKeyDataCompletedEventArgs(e.Results, e.Error, e.Cancelled, RuntimeHelpers.GetObjectValue(e.UserState)));
		}
	}

	[SoapDocumentMethod("http://tempuri.org/IService1/getAPILicense", RequestNamespace = "http://tempuri.org/", ResponseNamespace = "http://tempuri.org/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	[return: XmlElement(IsNullable = true)]
	public DataTable getAPILicense([XmlElement(IsNullable = true)] string ProductKey)
	{
		object[] array = Invoke("getAPILicense", new object[1] { ProductKey });
		return (DataTable)array[0];
	}

	public void getAPILicenseAsync(string ProductKey)
	{
		getAPILicenseAsync(ProductKey, null);
	}

	public void getAPILicenseAsync(string ProductKey, object userState)
	{
		if (getAPILicenseOperationCompleted == null)
		{
			getAPILicenseOperationCompleted = OngetAPILicenseOperationCompleted;
		}
		InvokeAsync("getAPILicense", new object[1] { ProductKey }, getAPILicenseOperationCompleted, RuntimeHelpers.GetObjectValue(userState));
	}

	private void OngetAPILicenseOperationCompleted(object arg)
	{
		if (getAPILicenseCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			getAPILicenseCompleted?.Invoke(this, new getAPILicenseCompletedEventArgs(e.Results, e.Error, e.Cancelled, RuntimeHelpers.GetObjectValue(e.UserState)));
		}
	}

	/// <remarks />
	[SoapDocumentMethod("http://tempuri.org/IService1/getKeyData_List", RequestNamespace = "http://tempuri.org/", ResponseNamespace = "http://tempuri.org/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	[return: XmlElement(IsNullable = true)]
	public string getKeyData_List([XmlElement(IsNullable = true)] string ProductKey)
	{
		object[] array = Invoke("getKeyData_List", new object[1] { ProductKey });
		return Conversions.ToString(array[0]);
	}

	public void getKeyData_ListAsync(string ProductKey)
	{
		getKeyData_ListAsync(ProductKey, null);
	}

	/// <remarks />
	public void getKeyData_ListAsync(string ProductKey, object userState)
	{
		if (getKeyData_ListOperationCompleted == null)
		{
			getKeyData_ListOperationCompleted = OngetKeyData_ListOperationCompleted;
		}
		InvokeAsync("getKeyData_List", new object[1] { ProductKey }, getKeyData_ListOperationCompleted, RuntimeHelpers.GetObjectValue(userState));
	}

	private void OngetKeyData_ListOperationCompleted(object arg)
	{
		if (getKeyData_ListCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			getKeyData_ListCompleted?.Invoke(this, new getKeyData_ListCompletedEventArgs(e.Results, e.Error, e.Cancelled, RuntimeHelpers.GetObjectValue(e.UserState)));
		}
	}

	[SoapDocumentMethod("http://tempuri.org/IService1/ActivateAndRegisterKey", RequestNamespace = "http://tempuri.org/", ResponseNamespace = "http://tempuri.org/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public bool ActivateAndRegisterKey(string ProductKey, string FingerPrints, string FingerPrintsSent)
	{
		object[] array = Invoke("ActivateAndRegisterKey", new object[3] { ProductKey, FingerPrints, FingerPrintsSent });
		return Conversions.ToBoolean(array[0]);
	}

	/// <remarks />
	public void ActivateAndRegisterKeyAsync(string ProductKey, string FingerPrints, string FingerPrintsSent)
	{
		ActivateAndRegisterKeyAsync(ProductKey, FingerPrints, FingerPrintsSent, null);
	}

	public void ActivateAndRegisterKeyAsync(string ProductKey, string FingerPrints, string FingerPrintsSent, object userState)
	{
		if (ActivateAndRegisterKeyOperationCompleted == null)
		{
			ActivateAndRegisterKeyOperationCompleted = OnActivateAndRegisterKeyOperationCompleted;
		}
		InvokeAsync("ActivateAndRegisterKey", new object[3] { ProductKey, FingerPrints, FingerPrintsSent }, ActivateAndRegisterKeyOperationCompleted, RuntimeHelpers.GetObjectValue(userState));
	}

	private void OnActivateAndRegisterKeyOperationCompleted(object arg)
	{
		if (ActivateAndRegisterKeyCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			ActivateAndRegisterKeyCompleted?.Invoke(this, new ActivateAndRegisterKeyCompletedEventArgs(e.Results, e.Error, e.Cancelled, RuntimeHelpers.GetObjectValue(e.UserState)));
		}
	}

	/// <remarks />
	[SoapDocumentMethod("http://tempuri.org/IService1/RegisterKey", RequestNamespace = "http://tempuri.org/", ResponseNamespace = "http://tempuri.org/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public bool RegisterKey(string ProductKey, string FingerPrints)
	{
		object[] array = Invoke("RegisterKey", new object[2] { ProductKey, FingerPrints });
		return Conversions.ToBoolean(array[0]);
	}

	public void RegisterKeyAsync(string ProductKey, string FingerPrints)
	{
		RegisterKeyAsync(ProductKey, FingerPrints, null);
	}

	/// <remarks />
	public void RegisterKeyAsync(string ProductKey, string FingerPrints, object userState)
	{
		if (RegisterKeyOperationCompleted == null)
		{
			RegisterKeyOperationCompleted = OnRegisterKeyOperationCompleted;
		}
		InvokeAsync("RegisterKey", new object[2] { ProductKey, FingerPrints }, RegisterKeyOperationCompleted, RuntimeHelpers.GetObjectValue(userState));
	}

	private void OnRegisterKeyOperationCompleted(object arg)
	{
		if (RegisterKeyCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			RegisterKeyCompleted?.Invoke(this, new RegisterKeyCompletedEventArgs(e.Results, e.Error, e.Cancelled, RuntimeHelpers.GetObjectValue(e.UserState)));
		}
	}

	[SoapDocumentMethod("http://tempuri.org/IService1/ActivateKey", RequestNamespace = "http://tempuri.org/", ResponseNamespace = "http://tempuri.org/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public bool ActivateKey(string ProductKey)
	{
		object[] array = Invoke("ActivateKey", new object[1] { ProductKey });
		return Conversions.ToBoolean(array[0]);
	}

	/// <remarks />
	public void ActivateKeyAsync(string ProductKey)
	{
		ActivateKeyAsync(ProductKey, null);
	}

	public void ActivateKeyAsync(string ProductKey, object userState)
	{
		if (ActivateKeyOperationCompleted == null)
		{
			ActivateKeyOperationCompleted = OnActivateKeyOperationCompleted;
		}
		InvokeAsync("ActivateKey", new object[1] { ProductKey }, ActivateKeyOperationCompleted, RuntimeHelpers.GetObjectValue(userState));
	}

	private void OnActivateKeyOperationCompleted(object arg)
	{
		if (ActivateKeyCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			ActivateKeyCompleted?.Invoke(this, new ActivateKeyCompletedEventArgs(e.Results, e.Error, e.Cancelled, RuntimeHelpers.GetObjectValue(e.UserState)));
		}
	}

	/// <remarks />
	[SoapDocumentMethod("http://tempuri.org/IService1/ExpiryDateUpdation", RequestNamespace = "http://tempuri.org/", ResponseNamespace = "http://tempuri.org/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	[return: XmlElement(IsNullable = true)]
	public string ExpiryDateUpdation([XmlElement(IsNullable = true)] string ProductKey)
	{
		object[] array = Invoke("ExpiryDateUpdation", new object[1] { ProductKey });
		return Conversions.ToString(array[0]);
	}

	public void ExpiryDateUpdationAsync(string ProductKey)
	{
		ExpiryDateUpdationAsync(ProductKey, null);
	}

	/// <remarks />
	public void ExpiryDateUpdationAsync(string ProductKey, object userState)
	{
		if (ExpiryDateUpdationOperationCompleted == null)
		{
			ExpiryDateUpdationOperationCompleted = OnExpiryDateUpdationOperationCompleted;
		}
		InvokeAsync("ExpiryDateUpdation", new object[1] { ProductKey }, ExpiryDateUpdationOperationCompleted, RuntimeHelpers.GetObjectValue(userState));
	}

	private void OnExpiryDateUpdationOperationCompleted(object arg)
	{
		if (ExpiryDateUpdationCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			ExpiryDateUpdationCompleted?.Invoke(this, new ExpiryDateUpdationCompletedEventArgs(e.Results, e.Error, e.Cancelled, RuntimeHelpers.GetObjectValue(e.UserState)));
		}
	}

	[SoapDocumentMethod("http://tempuri.org/IService1/ReleaseUpdate", RequestNamespace = "http://tempuri.org/", ResponseNamespace = "http://tempuri.org/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public bool ReleaseUpdate([XmlElement("releaseUpdate")] string releaseUpdate1, string releaseDate, string productKey, string TotalPOS, string TotalShops, string TotalReplshops)
	{
		object[] array = Invoke("ReleaseUpdate", new object[6] { releaseUpdate1, releaseDate, productKey, TotalPOS, TotalShops, TotalReplshops });
		return Conversions.ToBoolean(array[0]);
	}

	/// <remarks />
	public void ReleaseUpdateAsync(string releaseUpdate1, string releaseDate, string productKey, string TotalPOS, string TotalShops, string TotalReplshops)
	{
		ReleaseUpdateAsync(releaseUpdate1, releaseDate, productKey, TotalPOS, TotalShops, TotalReplshops, null);
	}

	public void ReleaseUpdateAsync(string releaseUpdate1, string releaseDate, string productKey, string TotalPOS, string TotalShops, string TotalReplshops, object userState)
	{
		if (ReleaseUpdateOperationCompleted == null)
		{
			ReleaseUpdateOperationCompleted = OnReleaseUpdateOperationCompleted;
		}
		InvokeAsync("ReleaseUpdate", new object[6] { releaseUpdate1, releaseDate, productKey, TotalPOS, TotalShops, TotalReplshops }, ReleaseUpdateOperationCompleted, RuntimeHelpers.GetObjectValue(userState));
	}

	private void OnReleaseUpdateOperationCompleted(object arg)
	{
		if (ReleaseUpdateCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			ReleaseUpdateCompleted?.Invoke(this, new ReleaseUpdateCompletedEventArgs(e.Results, e.Error, e.Cancelled, RuntimeHelpers.GetObjectValue(e.UserState)));
		}
	}

	/// <remarks />
	[SoapDocumentMethod("http://tempuri.org/IService1/UpdateLicenseInfoInCandela", RequestNamespace = "http://tempuri.org/", ResponseNamespace = "http://tempuri.org/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	[return: XmlElement(IsNullable = true)]
	public string UpdateLicenseInfoInCandela([XmlElement(IsNullable = true)] string productKey, [XmlElement(IsNullable = true)] string fingerPrints, [XmlElement(IsNullable = true)] string fingerprintsent)
	{
		object[] array = Invoke("UpdateLicenseInfoInCandela", new object[3] { productKey, fingerPrints, fingerprintsent });
		return Conversions.ToString(array[0]);
	}

	public void UpdateLicenseInfoInCandelaAsync(string productKey, string fingerPrints, string fingerprintsent)
	{
		UpdateLicenseInfoInCandelaAsync(productKey, fingerPrints, fingerprintsent, null);
	}

	/// <remarks />
	public void UpdateLicenseInfoInCandelaAsync(string productKey, string fingerPrints, string fingerprintsent, object userState)
	{
		if (UpdateLicenseInfoInCandelaOperationCompleted == null)
		{
			UpdateLicenseInfoInCandelaOperationCompleted = OnUpdateLicenseInfoInCandelaOperationCompleted;
		}
		InvokeAsync("UpdateLicenseInfoInCandela", new object[3] { productKey, fingerPrints, fingerprintsent }, UpdateLicenseInfoInCandelaOperationCompleted, RuntimeHelpers.GetObjectValue(userState));
	}

	private void OnUpdateLicenseInfoInCandelaOperationCompleted(object arg)
	{
		if (UpdateLicenseInfoInCandelaCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			UpdateLicenseInfoInCandelaCompleted?.Invoke(this, new UpdateLicenseInfoInCandelaCompletedEventArgs(e.Results, e.Error, e.Cancelled, RuntimeHelpers.GetObjectValue(e.UserState)));
		}
	}

	[SoapDocumentMethod("http://tempuri.org/IService1/CandelaReleases", RequestNamespace = "http://tempuri.org/", ResponseNamespace = "http://tempuri.org/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	[return: XmlElement(IsNullable = true)]
	public string CandelaReleases([XmlElement(IsNullable = true)] string str)
	{
		object[] array = Invoke("CandelaReleases", new object[1] { str });
		return Conversions.ToString(array[0]);
	}

	/// <remarks />
	public void CandelaReleasesAsync(string str)
	{
		CandelaReleasesAsync(str, null);
	}

	public void CandelaReleasesAsync(string str, object userState)
	{
		if (CandelaReleasesOperationCompleted == null)
		{
			CandelaReleasesOperationCompleted = OnCandelaReleasesOperationCompleted;
		}
		InvokeAsync("CandelaReleases", new object[1] { str }, CandelaReleasesOperationCompleted, RuntimeHelpers.GetObjectValue(userState));
	}

	private void OnCandelaReleasesOperationCompleted(object arg)
	{
		if (CandelaReleasesCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			CandelaReleasesCompleted?.Invoke(this, new CandelaReleasesCompletedEventArgs(e.Results, e.Error, e.Cancelled, RuntimeHelpers.GetObjectValue(e.UserState)));
		}
	}

	/// <remarks />
	[SoapDocumentMethod("http://tempuri.org/IService1/CandelaReleaseInfo", RequestNamespace = "http://tempuri.org/", ResponseNamespace = "http://tempuri.org/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	[return: XmlElement(IsNullable = true)]
	public string CandelaReleaseInfo([XmlElement(IsNullable = true)] string ReleaseNo)
	{
		object[] array = Invoke("CandelaReleaseInfo", new object[1] { ReleaseNo });
		return Conversions.ToString(array[0]);
	}

	public void CandelaReleaseInfoAsync(string ReleaseNo)
	{
		CandelaReleaseInfoAsync(ReleaseNo, null);
	}

	/// <remarks />
	public void CandelaReleaseInfoAsync(string ReleaseNo, object userState)
	{
		if (CandelaReleaseInfoOperationCompleted == null)
		{
			CandelaReleaseInfoOperationCompleted = OnCandelaReleaseInfoOperationCompleted;
		}
		InvokeAsync("CandelaReleaseInfo", new object[1] { ReleaseNo }, CandelaReleaseInfoOperationCompleted, RuntimeHelpers.GetObjectValue(userState));
	}

	private void OnCandelaReleaseInfoOperationCompleted(object arg)
	{
		if (CandelaReleaseInfoCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			CandelaReleaseInfoCompleted?.Invoke(this, new CandelaReleaseInfoCompletedEventArgs(e.Results, e.Error, e.Cancelled, RuntimeHelpers.GetObjectValue(e.UserState)));
		}
	}

	[SoapDocumentMethod("http://tempuri.org/IService1/getCompanyName", RequestNamespace = "http://tempuri.org/", ResponseNamespace = "http://tempuri.org/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	[return: XmlElement(IsNullable = true)]
	public string getCompanyName([XmlElement(IsNullable = true)] string CompanyName)
	{
		object[] array = Invoke("getCompanyName", new object[1] { CompanyName });
		return Conversions.ToString(array[0]);
	}

	/// <remarks />
	public void getCompanyNameAsync(string CompanyName)
	{
		getCompanyNameAsync(CompanyName, null);
	}

	public void getCompanyNameAsync(string CompanyName, object userState)
	{
		if (getCompanyNameOperationCompleted == null)
		{
			getCompanyNameOperationCompleted = OngetCompanyNameOperationCompleted;
		}
		InvokeAsync("getCompanyName", new object[1] { CompanyName }, getCompanyNameOperationCompleted, RuntimeHelpers.GetObjectValue(userState));
	}

	private void OngetCompanyNameOperationCompleted(object arg)
	{
		if (getCompanyNameCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			getCompanyNameCompleted?.Invoke(this, new getCompanyNameCompletedEventArgs(e.Results, e.Error, e.Cancelled, RuntimeHelpers.GetObjectValue(e.UserState)));
		}
	}

	[SoapDocumentMethod("http://tempuri.org/IService1/UpdateLatestFingerPrint", RequestNamespace = "http://tempuri.org/", ResponseNamespace = "http://tempuri.org/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	[return: XmlElement(IsNullable = true)]
	public string UpdateLatestFingerPrint([XmlElement(IsNullable = true)] string ProductKey, [XmlElement(IsNullable = true)] string FingerPrint)
	{
		object[] array = Invoke("UpdateLatestFingerPrint", new object[2] { ProductKey, FingerPrint });
		return Conversions.ToString(array[0]);
	}

	public void UpdateLatestFingerPrintAsync(string ProductKey, string FingerPrint)
	{
		UpdateLatestFingerPrintAsync(ProductKey, FingerPrint, null);
	}

	public void UpdateLatestFingerPrintAsync(string ProductKey, string FingerPrint, object userState)
	{
		if (UpdateLatestFingerPrintOperationCompleted == null)
		{
			UpdateLatestFingerPrintOperationCompleted = OnUpdateLatestFingerPrintOperationCompleted;
		}
		InvokeAsync("UpdateLatestFingerPrint", new object[2] { ProductKey, FingerPrint }, UpdateLatestFingerPrintOperationCompleted, RuntimeHelpers.GetObjectValue(userState));
	}

	private void OnUpdateLatestFingerPrintOperationCompleted(object arg)
	{
		if (UpdateLatestFingerPrintCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			UpdateLatestFingerPrintCompleted?.Invoke(this, new UpdateLatestFingerPrintCompletedEventArgs(e.Results, e.Error, e.Cancelled, RuntimeHelpers.GetObjectValue(e.UserState)));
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
