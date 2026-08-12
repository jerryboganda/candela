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

namespace Candela.HOWebService;

[WebServiceBinding(Name = "ServiceSoap", Namespace = "http://www.lumensoft.biz/")]
[DesignerCategory("code")]
[DebuggerStepThrough]
[GeneratedCode("System.Web.Services", "4.8.4084.0")]
public class Service : SoapHttpClientProtocol
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private SendOrPostCallback HelloWorldOperationCompleted;

	private SendOrPostCallback GetMaxTransferedIDOperationCompleted;

	private SendOrPostCallback IsValidForReturnOperationCompleted;

	private SendOrPostCallback isValidPaymentModeOperationCompleted;

	private SendOrPostCallback IsValidCustOnReturnOperationCompleted;

	private SendOrPostCallback IsValidInvoiceForReturnOperationCompleted;

	private SendOrPostCallback getCustomerAgainstInvoiceOperationCompleted;

	private SendOrPostCallback IsValidForReturn_WithDiscountOperationCompleted;

	private SendOrPostCallback GetSaleItems_ItemLevelOperationCompleted;

	private SendOrPostCallback GetServiceVersionHOOperationCompleted;

	private SendOrPostCallback TransferDataLogOperationCompleted;

	private SendOrPostCallback FetchDataLogOperationCompleted;

	private SendOrPostCallback FetchDataLog1OperationCompleted;

	private SendOrPostCallback SearchProductsOperationCompleted;

	private SendOrPostCallback SearchProducts1OperationCompleted;

	private SendOrPostCallback GetCustomerPointsOperationCompleted;

	private SendOrPostCallback GetCustomerPoints1OperationCompleted;

	private SendOrPostCallback CheckCouponStatusOperationCompleted;

	private SendOrPostCallback InsertPointsRedemptionOperationCompleted;

	private SendOrPostCallback GetDataLogCountOperationCompleted;

	private SendOrPostCallback GetTableRecordCountOperationCompleted;

	private SendOrPostCallback GetCommaSepratedIdsOperationCompleted;

	private SendOrPostCallback GetMissingRecordsOperationCompleted;

	private SendOrPostCallback IsValidateForMissingRecordsOperationCompleted;

	private SendOrPostCallback GetLicenseKeyOperationCompleted;

	private SendOrPostCallback GetCompanyInfoOperationCompleted;

	private SendOrPostCallback GetMaintenanceDateOperationCompleted;

	private SendOrPostCallback GetSubscriptionDateOperationCompleted;

	private SendOrPostCallback GetGiftCardBlncOperationCompleted;

	private SendOrPostCallback InsertGiftCardDataOperationCompleted;

	private SendOrPostCallback ConfirmWebOrderOperationCompleted;

	private SendOrPostCallback InsertGiftCardDataForRedemptionOperationCompleted;

	private SendOrPostCallback GetCustomerPointsandPinOperationCompleted;

	private SendOrPostCallback UpdatePinCodeOperationCompleted;

	private SendOrPostCallback GetPinCodeOperationCompleted;

	private SendOrPostCallback UpdateCommentOperationCompleted;

	private SendOrPostCallback QuickDefineTourCompanyOperationCompleted;

	private SendOrPostCallback QuickDefineTourLeaderOperationCompleted;

	private SendOrPostCallback QuickDefineTourGuideOperationCompleted;

	private SendOrPostCallback QuickDefineTourBusDriverOperationCompleted;

	private SendOrPostCallback QuickDefineTourTransportOperationCompleted;

	private SendOrPostCallback getDBNameOperationCompleted;

	private SendOrPostCallback getCustomerCreditLimitOperationCompleted;

	private SendOrPostCallback IsValidateForSaveTagsOperationCompleted;

	private SendOrPostCallback SaveMappedTagsOperationCompleted;

	private SendOrPostCallback AddCoupanDiscountByLoyaltyPointOperationCompleted;

	private SendOrPostCallback GenerateGiftCardByLoyaltyPointOperationCompleted;

	private SendOrPostCallback SaleGiftCardOperationCompleted;

	private SendOrPostCallback NextGiftCardNoOperationCompleted;

	private SendOrPostCallback GetUnSoldGiftCardOperationCompleted;

	private SendOrPostCallback SaleGiftCardMultipleOperationCompleted;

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
	public event HelloWorldCompletedEventHandler HelloWorldCompleted;

	[method: DebuggerNonUserCode]
	public event GetMaxTransferedIDCompletedEventHandler GetMaxTransferedIDCompleted;

	/// <remarks />
	[method: DebuggerNonUserCode]
	public event IsValidForReturnCompletedEventHandler IsValidForReturnCompleted;

	[method: DebuggerNonUserCode]
	public event isValidPaymentModeCompletedEventHandler isValidPaymentModeCompleted;

	/// <remarks />
	[method: DebuggerNonUserCode]
	public event IsValidCustOnReturnCompletedEventHandler IsValidCustOnReturnCompleted;

	[method: DebuggerNonUserCode]
	public event IsValidInvoiceForReturnCompletedEventHandler IsValidInvoiceForReturnCompleted;

	/// <remarks />
	[method: DebuggerNonUserCode]
	public event getCustomerAgainstInvoiceCompletedEventHandler getCustomerAgainstInvoiceCompleted;

	[method: DebuggerNonUserCode]
	public event IsValidForReturn_WithDiscountCompletedEventHandler IsValidForReturn_WithDiscountCompleted;

	/// <remarks />
	[method: DebuggerNonUserCode]
	public event GetSaleItems_ItemLevelCompletedEventHandler GetSaleItems_ItemLevelCompleted;

	[method: DebuggerNonUserCode]
	public event GetServiceVersionHOCompletedEventHandler GetServiceVersionHOCompleted;

	/// <remarks />
	[method: DebuggerNonUserCode]
	public event TransferDataLogCompletedEventHandler TransferDataLogCompleted;

	[method: DebuggerNonUserCode]
	public event FetchDataLogCompletedEventHandler FetchDataLogCompleted;

	/// <remarks />
	[method: DebuggerNonUserCode]
	public event FetchDataLog1CompletedEventHandler FetchDataLog1Completed;

	[method: DebuggerNonUserCode]
	public event SearchProductsCompletedEventHandler SearchProductsCompleted;

	/// <remarks />
	[method: DebuggerNonUserCode]
	public event SearchProducts1CompletedEventHandler SearchProducts1Completed;

	[method: DebuggerNonUserCode]
	public event GetCustomerPointsCompletedEventHandler GetCustomerPointsCompleted;

	/// <remarks />
	[method: DebuggerNonUserCode]
	public event GetCustomerPoints1CompletedEventHandler GetCustomerPoints1Completed;

	[method: DebuggerNonUserCode]
	public event CheckCouponStatusCompletedEventHandler CheckCouponStatusCompleted;

	/// <remarks />
	[method: DebuggerNonUserCode]
	public event InsertPointsRedemptionCompletedEventHandler InsertPointsRedemptionCompleted;

	[method: DebuggerNonUserCode]
	public event GetDataLogCountCompletedEventHandler GetDataLogCountCompleted;

	/// <remarks />
	[method: DebuggerNonUserCode]
	public event GetTableRecordCountCompletedEventHandler GetTableRecordCountCompleted;

	[method: DebuggerNonUserCode]
	public event GetCommaSepratedIdsCompletedEventHandler GetCommaSepratedIdsCompleted;

	/// <remarks />
	[method: DebuggerNonUserCode]
	public event GetMissingRecordsCompletedEventHandler GetMissingRecordsCompleted;

	[method: DebuggerNonUserCode]
	public event IsValidateForMissingRecordsCompletedEventHandler IsValidateForMissingRecordsCompleted;

	/// <remarks />
	[method: DebuggerNonUserCode]
	public event GetLicenseKeyCompletedEventHandler GetLicenseKeyCompleted;

	[method: DebuggerNonUserCode]
	public event GetCompanyInfoCompletedEventHandler GetCompanyInfoCompleted;

	/// <remarks />
	[method: DebuggerNonUserCode]
	public event GetMaintenanceDateCompletedEventHandler GetMaintenanceDateCompleted;

	[method: DebuggerNonUserCode]
	public event GetSubscriptionDateCompletedEventHandler GetSubscriptionDateCompleted;

	/// <remarks />
	[method: DebuggerNonUserCode]
	public event GetGiftCardBlncCompletedEventHandler GetGiftCardBlncCompleted;

	[method: DebuggerNonUserCode]
	public event InsertGiftCardDataCompletedEventHandler InsertGiftCardDataCompleted;

	/// <remarks />
	[method: DebuggerNonUserCode]
	public event ConfirmWebOrderCompletedEventHandler ConfirmWebOrderCompleted;

	[method: DebuggerNonUserCode]
	public event InsertGiftCardDataForRedemptionCompletedEventHandler InsertGiftCardDataForRedemptionCompleted;

	/// <remarks />
	[method: DebuggerNonUserCode]
	public event GetCustomerPointsandPinCompletedEventHandler GetCustomerPointsandPinCompleted;

	[method: DebuggerNonUserCode]
	public event UpdatePinCodeCompletedEventHandler UpdatePinCodeCompleted;

	/// <remarks />
	[method: DebuggerNonUserCode]
	public event GetPinCodeCompletedEventHandler GetPinCodeCompleted;

	[method: DebuggerNonUserCode]
	public event UpdateCommentCompletedEventHandler UpdateCommentCompleted;

	/// <remarks />
	[method: DebuggerNonUserCode]
	public event QuickDefineTourCompanyCompletedEventHandler QuickDefineTourCompanyCompleted;

	[method: DebuggerNonUserCode]
	public event QuickDefineTourLeaderCompletedEventHandler QuickDefineTourLeaderCompleted;

	/// <remarks />
	[method: DebuggerNonUserCode]
	public event QuickDefineTourGuideCompletedEventHandler QuickDefineTourGuideCompleted;

	[method: DebuggerNonUserCode]
	public event QuickDefineTourBusDriverCompletedEventHandler QuickDefineTourBusDriverCompleted;

	/// <remarks />
	[method: DebuggerNonUserCode]
	public event QuickDefineTourTransportCompletedEventHandler QuickDefineTourTransportCompleted;

	[method: DebuggerNonUserCode]
	public event getDBNameCompletedEventHandler getDBNameCompleted;

	/// <remarks />
	[method: DebuggerNonUserCode]
	public event getCustomerCreditLimitCompletedEventHandler getCustomerCreditLimitCompleted;

	[method: DebuggerNonUserCode]
	public event IsValidateForSaveTagsCompletedEventHandler IsValidateForSaveTagsCompleted;

	/// <remarks />
	[method: DebuggerNonUserCode]
	public event SaveMappedTagsCompletedEventHandler SaveMappedTagsCompleted;

	[method: DebuggerNonUserCode]
	public event AddCoupanDiscountByLoyaltyPointCompletedEventHandler AddCoupanDiscountByLoyaltyPointCompleted;

	/// <remarks />
	[method: DebuggerNonUserCode]
	public event GenerateGiftCardByLoyaltyPointCompletedEventHandler GenerateGiftCardByLoyaltyPointCompleted;

	[method: DebuggerNonUserCode]
	public event SaleGiftCardCompletedEventHandler SaleGiftCardCompleted;

	/// <remarks />
	[method: DebuggerNonUserCode]
	public event NextGiftCardNoCompletedEventHandler NextGiftCardNoCompleted;

	[method: DebuggerNonUserCode]
	public event GetUnSoldGiftCardCompletedEventHandler GetUnSoldGiftCardCompleted;

	[method: DebuggerNonUserCode]
	public event SaleGiftCardMultipleCompletedEventHandler SaleGiftCardMultipleCompleted;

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

	public Service()
	{
		__ENCAddToList(this);
		Url = MySettings.Default.Candela_localhost_Service;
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

	[SoapDocumentMethod("http://www.lumensoft.biz/HelloWorld", RequestNamespace = "http://www.lumensoft.biz/", ResponseNamespace = "http://www.lumensoft.biz/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public string HelloWorld()
	{
		object[] array = Invoke("HelloWorld", new object[0]);
		return Conversions.ToString(array[0]);
	}

	/// <remarks />
	public void HelloWorldAsync()
	{
		HelloWorldAsync(null);
	}

	public void HelloWorldAsync(object userState)
	{
		if (HelloWorldOperationCompleted == null)
		{
			HelloWorldOperationCompleted = OnHelloWorldOperationCompleted;
		}
		InvokeAsync("HelloWorld", new object[0], HelloWorldOperationCompleted, RuntimeHelpers.GetObjectValue(userState));
	}

	private void OnHelloWorldOperationCompleted(object arg)
	{
		if (HelloWorldCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			HelloWorldCompleted?.Invoke(this, new HelloWorldCompletedEventArgs(e.Results, e.Error, e.Cancelled, RuntimeHelpers.GetObjectValue(e.UserState)));
		}
	}

	/// <remarks />
	[SoapDocumentMethod("http://www.lumensoft.biz/GetMaxTransferedID", RequestNamespace = "http://www.lumensoft.biz/", ResponseNamespace = "http://www.lumensoft.biz/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public long GetMaxTransferedID(int ShopID)
	{
		object[] array = Invoke("GetMaxTransferedID", new object[1] { ShopID });
		return Conversions.ToLong(array[0]);
	}

	public void GetMaxTransferedIDAsync(int ShopID)
	{
		GetMaxTransferedIDAsync(ShopID, null);
	}

	/// <remarks />
	public void GetMaxTransferedIDAsync(int ShopID, object userState)
	{
		if (GetMaxTransferedIDOperationCompleted == null)
		{
			GetMaxTransferedIDOperationCompleted = OnGetMaxTransferedIDOperationCompleted;
		}
		InvokeAsync("GetMaxTransferedID", new object[1] { ShopID }, GetMaxTransferedIDOperationCompleted, RuntimeHelpers.GetObjectValue(userState));
	}

	private void OnGetMaxTransferedIDOperationCompleted(object arg)
	{
		if (GetMaxTransferedIDCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			GetMaxTransferedIDCompleted?.Invoke(this, new GetMaxTransferedIDCompletedEventArgs(e.Results, e.Error, e.Cancelled, RuntimeHelpers.GetObjectValue(e.UserState)));
		}
	}

	[SoapDocumentMethod("http://www.lumensoft.biz/IsValidForReturn", RequestNamespace = "http://www.lumensoft.biz/", ResponseNamespace = "http://www.lumensoft.biz/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public double IsValidForReturn(int ProductItemId, int ShopId, int InvoiceForReturn, int InvoiceForUpdate)
	{
		object[] array = Invoke("IsValidForReturn", new object[4] { ProductItemId, ShopId, InvoiceForReturn, InvoiceForUpdate });
		return Conversions.ToDouble(array[0]);
	}

	/// <remarks />
	public void IsValidForReturnAsync(int ProductItemId, int ShopId, int InvoiceForReturn, int InvoiceForUpdate)
	{
		IsValidForReturnAsync(ProductItemId, ShopId, InvoiceForReturn, InvoiceForUpdate, null);
	}

	public void IsValidForReturnAsync(int ProductItemId, int ShopId, int InvoiceForReturn, int InvoiceForUpdate, object userState)
	{
		if (IsValidForReturnOperationCompleted == null)
		{
			IsValidForReturnOperationCompleted = OnIsValidForReturnOperationCompleted;
		}
		InvokeAsync("IsValidForReturn", new object[4] { ProductItemId, ShopId, InvoiceForReturn, InvoiceForUpdate }, IsValidForReturnOperationCompleted, RuntimeHelpers.GetObjectValue(userState));
	}

	private void OnIsValidForReturnOperationCompleted(object arg)
	{
		if (IsValidForReturnCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			IsValidForReturnCompleted?.Invoke(this, new IsValidForReturnCompletedEventArgs(e.Results, e.Error, e.Cancelled, RuntimeHelpers.GetObjectValue(e.UserState)));
		}
	}

	/// <remarks />
	[SoapDocumentMethod("http://www.lumensoft.biz/isValidPaymentMode", RequestNamespace = "http://www.lumensoft.biz/", ResponseNamespace = "http://www.lumensoft.biz/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public DataTable isValidPaymentMode(int invNo, int shop_id)
	{
		object[] array = Invoke("isValidPaymentMode", new object[2] { invNo, shop_id });
		return (DataTable)array[0];
	}

	public void isValidPaymentModeAsync(int invNo, int shop_id)
	{
		isValidPaymentModeAsync(invNo, shop_id, null);
	}

	/// <remarks />
	public void isValidPaymentModeAsync(int invNo, int shop_id, object userState)
	{
		if (isValidPaymentModeOperationCompleted == null)
		{
			isValidPaymentModeOperationCompleted = OnisValidPaymentModeOperationCompleted;
		}
		InvokeAsync("isValidPaymentMode", new object[2] { invNo, shop_id }, isValidPaymentModeOperationCompleted, RuntimeHelpers.GetObjectValue(userState));
	}

	private void OnisValidPaymentModeOperationCompleted(object arg)
	{
		if (isValidPaymentModeCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			isValidPaymentModeCompleted?.Invoke(this, new isValidPaymentModeCompletedEventArgs(e.Results, e.Error, e.Cancelled, RuntimeHelpers.GetObjectValue(e.UserState)));
		}
	}

	[SoapDocumentMethod("http://www.lumensoft.biz/IsValidCustOnReturn", RequestNamespace = "http://www.lumensoft.biz/", ResponseNamespace = "http://www.lumensoft.biz/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public DataTable IsValidCustOnReturn(int invNo, int Shop_id)
	{
		object[] array = Invoke("IsValidCustOnReturn", new object[2] { invNo, Shop_id });
		return (DataTable)array[0];
	}

	/// <remarks />
	public void IsValidCustOnReturnAsync(int invNo, int Shop_id)
	{
		IsValidCustOnReturnAsync(invNo, Shop_id, null);
	}

	public void IsValidCustOnReturnAsync(int invNo, int Shop_id, object userState)
	{
		if (IsValidCustOnReturnOperationCompleted == null)
		{
			IsValidCustOnReturnOperationCompleted = OnIsValidCustOnReturnOperationCompleted;
		}
		InvokeAsync("IsValidCustOnReturn", new object[2] { invNo, Shop_id }, IsValidCustOnReturnOperationCompleted, RuntimeHelpers.GetObjectValue(userState));
	}

	private void OnIsValidCustOnReturnOperationCompleted(object arg)
	{
		if (IsValidCustOnReturnCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			IsValidCustOnReturnCompleted?.Invoke(this, new IsValidCustOnReturnCompletedEventArgs(e.Results, e.Error, e.Cancelled, RuntimeHelpers.GetObjectValue(e.UserState)));
		}
	}

	/// <remarks />
	[SoapDocumentMethod("http://www.lumensoft.biz/IsValidInvoiceForReturn", RequestNamespace = "http://www.lumensoft.biz/", ResponseNamespace = "http://www.lumensoft.biz/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public bool IsValidInvoiceForReturn(int ShopId, int InvoiceForReturn)
	{
		object[] array = Invoke("IsValidInvoiceForReturn", new object[2] { ShopId, InvoiceForReturn });
		return Conversions.ToBoolean(array[0]);
	}

	public void IsValidInvoiceForReturnAsync(int ShopId, int InvoiceForReturn)
	{
		IsValidInvoiceForReturnAsync(ShopId, InvoiceForReturn, null);
	}

	/// <remarks />
	public void IsValidInvoiceForReturnAsync(int ShopId, int InvoiceForReturn, object userState)
	{
		if (IsValidInvoiceForReturnOperationCompleted == null)
		{
			IsValidInvoiceForReturnOperationCompleted = OnIsValidInvoiceForReturnOperationCompleted;
		}
		InvokeAsync("IsValidInvoiceForReturn", new object[2] { ShopId, InvoiceForReturn }, IsValidInvoiceForReturnOperationCompleted, RuntimeHelpers.GetObjectValue(userState));
	}

	private void OnIsValidInvoiceForReturnOperationCompleted(object arg)
	{
		if (IsValidInvoiceForReturnCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			IsValidInvoiceForReturnCompleted?.Invoke(this, new IsValidInvoiceForReturnCompletedEventArgs(e.Results, e.Error, e.Cancelled, RuntimeHelpers.GetObjectValue(e.UserState)));
		}
	}

	[SoapDocumentMethod("http://www.lumensoft.biz/getCustomerAgainstInvoice", RequestNamespace = "http://www.lumensoft.biz/", ResponseNamespace = "http://www.lumensoft.biz/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public string getCustomerAgainstInvoice(int ShopId, int InvoiceForReturn)
	{
		object[] array = Invoke("getCustomerAgainstInvoice", new object[2] { ShopId, InvoiceForReturn });
		return Conversions.ToString(array[0]);
	}

	/// <remarks />
	public void getCustomerAgainstInvoiceAsync(int ShopId, int InvoiceForReturn)
	{
		getCustomerAgainstInvoiceAsync(ShopId, InvoiceForReturn, null);
	}

	public void getCustomerAgainstInvoiceAsync(int ShopId, int InvoiceForReturn, object userState)
	{
		if (getCustomerAgainstInvoiceOperationCompleted == null)
		{
			getCustomerAgainstInvoiceOperationCompleted = OngetCustomerAgainstInvoiceOperationCompleted;
		}
		InvokeAsync("getCustomerAgainstInvoice", new object[2] { ShopId, InvoiceForReturn }, getCustomerAgainstInvoiceOperationCompleted, RuntimeHelpers.GetObjectValue(userState));
	}

	private void OngetCustomerAgainstInvoiceOperationCompleted(object arg)
	{
		if (getCustomerAgainstInvoiceCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			getCustomerAgainstInvoiceCompleted?.Invoke(this, new getCustomerAgainstInvoiceCompletedEventArgs(e.Results, e.Error, e.Cancelled, RuntimeHelpers.GetObjectValue(e.UserState)));
		}
	}

	/// <remarks />
	[SoapDocumentMethod("http://www.lumensoft.biz/IsValidForReturn_WithDiscount", RequestNamespace = "http://www.lumensoft.biz/", ResponseNamespace = "http://www.lumensoft.biz/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public DataTable IsValidForReturn_WithDiscount(int ProductItemId, int ShopId, int InvoiceForReturn, int InvoiceForUpdate)
	{
		object[] array = Invoke("IsValidForReturn_WithDiscount", new object[4] { ProductItemId, ShopId, InvoiceForReturn, InvoiceForUpdate });
		return (DataTable)array[0];
	}

	public void IsValidForReturn_WithDiscountAsync(int ProductItemId, int ShopId, int InvoiceForReturn, int InvoiceForUpdate)
	{
		IsValidForReturn_WithDiscountAsync(ProductItemId, ShopId, InvoiceForReturn, InvoiceForUpdate, null);
	}

	/// <remarks />
	public void IsValidForReturn_WithDiscountAsync(int ProductItemId, int ShopId, int InvoiceForReturn, int InvoiceForUpdate, object userState)
	{
		if (IsValidForReturn_WithDiscountOperationCompleted == null)
		{
			IsValidForReturn_WithDiscountOperationCompleted = OnIsValidForReturn_WithDiscountOperationCompleted;
		}
		InvokeAsync("IsValidForReturn_WithDiscount", new object[4] { ProductItemId, ShopId, InvoiceForReturn, InvoiceForUpdate }, IsValidForReturn_WithDiscountOperationCompleted, RuntimeHelpers.GetObjectValue(userState));
	}

	private void OnIsValidForReturn_WithDiscountOperationCompleted(object arg)
	{
		if (IsValidForReturn_WithDiscountCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			IsValidForReturn_WithDiscountCompleted?.Invoke(this, new IsValidForReturn_WithDiscountCompletedEventArgs(e.Results, e.Error, e.Cancelled, RuntimeHelpers.GetObjectValue(e.UserState)));
		}
	}

	[SoapDocumentMethod("http://www.lumensoft.biz/GetSaleItems_ItemLevel", RequestNamespace = "http://www.lumensoft.biz/", ResponseNamespace = "http://www.lumensoft.biz/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public DataTable GetSaleItems_ItemLevel(int intShopID, int intSaleID, bool PriceIncludeVat, bool TagedPrice, int ProductItemID)
	{
		object[] array = Invoke("GetSaleItems_ItemLevel", new object[5] { intShopID, intSaleID, PriceIncludeVat, TagedPrice, ProductItemID });
		return (DataTable)array[0];
	}

	/// <remarks />
	public void GetSaleItems_ItemLevelAsync(int intShopID, int intSaleID, bool PriceIncludeVat, bool TagedPrice, int ProductItemID)
	{
		GetSaleItems_ItemLevelAsync(intShopID, intSaleID, PriceIncludeVat, TagedPrice, ProductItemID, null);
	}

	public void GetSaleItems_ItemLevelAsync(int intShopID, int intSaleID, bool PriceIncludeVat, bool TagedPrice, int ProductItemID, object userState)
	{
		if (GetSaleItems_ItemLevelOperationCompleted == null)
		{
			GetSaleItems_ItemLevelOperationCompleted = OnGetSaleItems_ItemLevelOperationCompleted;
		}
		InvokeAsync("GetSaleItems_ItemLevel", new object[5] { intShopID, intSaleID, PriceIncludeVat, TagedPrice, ProductItemID }, GetSaleItems_ItemLevelOperationCompleted, RuntimeHelpers.GetObjectValue(userState));
	}

	private void OnGetSaleItems_ItemLevelOperationCompleted(object arg)
	{
		if (GetSaleItems_ItemLevelCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			GetSaleItems_ItemLevelCompleted?.Invoke(this, new GetSaleItems_ItemLevelCompletedEventArgs(e.Results, e.Error, e.Cancelled, RuntimeHelpers.GetObjectValue(e.UserState)));
		}
	}

	/// <remarks />
	[SoapDocumentMethod("http://www.lumensoft.biz/GetServiceVersionHO", RequestNamespace = "http://www.lumensoft.biz/", ResponseNamespace = "http://www.lumensoft.biz/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public string GetServiceVersionHO()
	{
		object[] array = Invoke("GetServiceVersionHO", new object[0]);
		return Conversions.ToString(array[0]);
	}

	public void GetServiceVersionHOAsync()
	{
		GetServiceVersionHOAsync(null);
	}

	/// <remarks />
	public void GetServiceVersionHOAsync(object userState)
	{
		if (GetServiceVersionHOOperationCompleted == null)
		{
			GetServiceVersionHOOperationCompleted = OnGetServiceVersionHOOperationCompleted;
		}
		InvokeAsync("GetServiceVersionHO", new object[0], GetServiceVersionHOOperationCompleted, RuntimeHelpers.GetObjectValue(userState));
	}

	private void OnGetServiceVersionHOOperationCompleted(object arg)
	{
		if (GetServiceVersionHOCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			GetServiceVersionHOCompleted?.Invoke(this, new GetServiceVersionHOCompletedEventArgs(e.Results, e.Error, e.Cancelled, RuntimeHelpers.GetObjectValue(e.UserState)));
		}
	}

	[SoapDocumentMethod("http://www.lumensoft.biz/TransferDataLog", RequestNamespace = "http://www.lumensoft.biz/", ResponseNamespace = "http://www.lumensoft.biz/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public bool TransferDataLog(DataLog[] DataLogList)
	{
		object[] array = Invoke("TransferDataLog", new object[1] { DataLogList });
		return Conversions.ToBoolean(array[0]);
	}

	/// <remarks />
	public void TransferDataLogAsync(DataLog[] DataLogList)
	{
		TransferDataLogAsync(DataLogList, null);
	}

	public void TransferDataLogAsync(DataLog[] DataLogList, object userState)
	{
		if (TransferDataLogOperationCompleted == null)
		{
			TransferDataLogOperationCompleted = OnTransferDataLogOperationCompleted;
		}
		InvokeAsync("TransferDataLog", new object[1] { DataLogList }, TransferDataLogOperationCompleted, RuntimeHelpers.GetObjectValue(userState));
	}

	private void OnTransferDataLogOperationCompleted(object arg)
	{
		if (TransferDataLogCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			TransferDataLogCompleted?.Invoke(this, new TransferDataLogCompletedEventArgs(e.Results, e.Error, e.Cancelled, RuntimeHelpers.GetObjectValue(e.UserState)));
		}
	}

	/// <remarks />
	[SoapDocumentMethod("http://www.lumensoft.biz/FetchDataLog", RequestNamespace = "http://www.lumensoft.biz/", ResponseNamespace = "http://www.lumensoft.biz/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public DataLog[] FetchDataLog(int ShopID, long MaxTransferedID)
	{
		object[] array = Invoke("FetchDataLog", new object[2] { ShopID, MaxTransferedID });
		return (DataLog[])array[0];
	}

	public void FetchDataLogAsync(int ShopID, long MaxTransferedID)
	{
		FetchDataLogAsync(ShopID, MaxTransferedID, null);
	}

	/// <remarks />
	public void FetchDataLogAsync(int ShopID, long MaxTransferedID, object userState)
	{
		if (FetchDataLogOperationCompleted == null)
		{
			FetchDataLogOperationCompleted = OnFetchDataLogOperationCompleted;
		}
		InvokeAsync("FetchDataLog", new object[2] { ShopID, MaxTransferedID }, FetchDataLogOperationCompleted, RuntimeHelpers.GetObjectValue(userState));
	}

	private void OnFetchDataLogOperationCompleted(object arg)
	{
		if (FetchDataLogCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			FetchDataLogCompleted?.Invoke(this, new FetchDataLogCompletedEventArgs(e.Results, e.Error, e.Cancelled, RuntimeHelpers.GetObjectValue(e.UserState)));
		}
	}

	[SoapDocumentMethod("http://www.lumensoft.biz/WithBatchSize", RequestElementName = "WithBatchSize", RequestNamespace = "http://www.lumensoft.biz/", ResponseElementName = "WithBatchSizeResponse", ResponseNamespace = "http://www.lumensoft.biz/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	[WebMethod(MessageName = "FetchDataLog1")]
	[return: XmlArray("WithBatchSizeResult")]
	public DataLog[] FetchDataLog(int ShopID, long MaxTransferedID, int BatchSize)
	{
		object[] array = Invoke("FetchDataLog1", new object[3] { ShopID, MaxTransferedID, BatchSize });
		return (DataLog[])array[0];
	}

	/// <remarks />
	public void FetchDataLog1Async(int ShopID, long MaxTransferedID, int BatchSize)
	{
		FetchDataLog1Async(ShopID, MaxTransferedID, BatchSize, null);
	}

	public void FetchDataLog1Async(int ShopID, long MaxTransferedID, int BatchSize, object userState)
	{
		if (FetchDataLog1OperationCompleted == null)
		{
			FetchDataLog1OperationCompleted = OnFetchDataLog1OperationCompleted;
		}
		InvokeAsync("FetchDataLog1", new object[3] { ShopID, MaxTransferedID, BatchSize }, FetchDataLog1OperationCompleted, RuntimeHelpers.GetObjectValue(userState));
	}

	private void OnFetchDataLog1OperationCompleted(object arg)
	{
		if (FetchDataLog1Completed != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			FetchDataLog1Completed?.Invoke(this, new FetchDataLog1CompletedEventArgs(e.Results, e.Error, e.Cancelled, RuntimeHelpers.GetObjectValue(e.UserState)));
		}
	}

	/// <remarks />
	[SoapDocumentMethod("http://www.lumensoft.biz/SearchSKUWise", RequestElementName = "SearchSKUWise", RequestNamespace = "http://www.lumensoft.biz/", ResponseElementName = "SearchSKUWiseResponse", ResponseNamespace = "http://www.lumensoft.biz/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	[return: XmlElement("SearchSKUWiseResult")]
	public DataTable SearchProducts(long lngProductItemId, string strAllowedShopIds)
	{
		object[] array = Invoke("SearchProducts", new object[2] { lngProductItemId, strAllowedShopIds });
		return (DataTable)array[0];
	}

	public void SearchProductsAsync(long lngProductItemId, string strAllowedShopIds)
	{
		SearchProductsAsync(lngProductItemId, strAllowedShopIds, null);
	}

	/// <remarks />
	public void SearchProductsAsync(long lngProductItemId, string strAllowedShopIds, object userState)
	{
		if (SearchProductsOperationCompleted == null)
		{
			SearchProductsOperationCompleted = OnSearchProductsOperationCompleted;
		}
		InvokeAsync("SearchProducts", new object[2] { lngProductItemId, strAllowedShopIds }, SearchProductsOperationCompleted, RuntimeHelpers.GetObjectValue(userState));
	}

	private void OnSearchProductsOperationCompleted(object arg)
	{
		if (SearchProductsCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			SearchProductsCompleted?.Invoke(this, new SearchProductsCompletedEventArgs(e.Results, e.Error, e.Cancelled, RuntimeHelpers.GetObjectValue(e.UserState)));
		}
	}

	[WebMethod(MessageName = "SearchProducts1")]
	[SoapDocumentMethod("http://www.lumensoft.biz/SearchByProduct", RequestElementName = "SearchByProduct", RequestNamespace = "http://www.lumensoft.biz/", ResponseElementName = "SearchByProductResponse", ResponseNamespace = "http://www.lumensoft.biz/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	[return: XmlElement("SearchByProductResult")]
	public DataTable SearchProducts(long lngProductItemId, string strAllowedShopIds, int ProductId)
	{
		object[] array = Invoke("SearchProducts1", new object[3] { lngProductItemId, strAllowedShopIds, ProductId });
		return (DataTable)array[0];
	}

	/// <remarks />
	public void SearchProducts1Async(long lngProductItemId, string strAllowedShopIds, int ProductId)
	{
		SearchProducts1Async(lngProductItemId, strAllowedShopIds, ProductId, null);
	}

	public void SearchProducts1Async(long lngProductItemId, string strAllowedShopIds, int ProductId, object userState)
	{
		if (SearchProducts1OperationCompleted == null)
		{
			SearchProducts1OperationCompleted = OnSearchProducts1OperationCompleted;
		}
		InvokeAsync("SearchProducts1", new object[3] { lngProductItemId, strAllowedShopIds, ProductId }, SearchProducts1OperationCompleted, RuntimeHelpers.GetObjectValue(userState));
	}

	private void OnSearchProducts1OperationCompleted(object arg)
	{
		if (SearchProducts1Completed != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			SearchProducts1Completed?.Invoke(this, new SearchProducts1CompletedEventArgs(e.Results, e.Error, e.Cancelled, RuntimeHelpers.GetObjectValue(e.UserState)));
		}
	}

	/// <remarks />
	[SoapDocumentMethod("http://www.lumensoft.biz/GetCustomerPoints", RequestNamespace = "http://www.lumensoft.biz/", ResponseNamespace = "http://www.lumensoft.biz/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public DataTable GetCustomerPoints(string strQuery)
	{
		object[] array = Invoke("GetCustomerPoints", new object[1] { strQuery });
		return (DataTable)array[0];
	}

	public void GetCustomerPointsAsync(string strQuery)
	{
		GetCustomerPointsAsync(strQuery, null);
	}

	/// <remarks />
	public void GetCustomerPointsAsync(string strQuery, object userState)
	{
		if (GetCustomerPointsOperationCompleted == null)
		{
			GetCustomerPointsOperationCompleted = OnGetCustomerPointsOperationCompleted;
		}
		InvokeAsync("GetCustomerPoints", new object[1] { strQuery }, GetCustomerPointsOperationCompleted, RuntimeHelpers.GetObjectValue(userState));
	}

	private void OnGetCustomerPointsOperationCompleted(object arg)
	{
		if (GetCustomerPointsCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			GetCustomerPointsCompleted?.Invoke(this, new GetCustomerPointsCompletedEventArgs(e.Results, e.Error, e.Cancelled, RuntimeHelpers.GetObjectValue(e.UserState)));
		}
	}

	[SoapDocumentMethod("http://www.lumensoft.biz/WithPointValue", RequestElementName = "WithPointValue", RequestNamespace = "http://www.lumensoft.biz/", ResponseElementName = "WithPointValueResponse", ResponseNamespace = "http://www.lumensoft.biz/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	[WebMethod(MessageName = "GetCustomerPoints1")]
	[return: XmlElement("WithPointValueResult")]
	public DataTable GetCustomerPoints(int MemberId, int MemberShopId)
	{
		object[] array = Invoke("GetCustomerPoints1", new object[2] { MemberId, MemberShopId });
		return (DataTable)array[0];
	}

	/// <remarks />
	public void GetCustomerPoints1Async(int MemberId, int MemberShopId)
	{
		GetCustomerPoints1Async(MemberId, MemberShopId, null);
	}

	public void GetCustomerPoints1Async(int MemberId, int MemberShopId, object userState)
	{
		if (GetCustomerPoints1OperationCompleted == null)
		{
			GetCustomerPoints1OperationCompleted = OnGetCustomerPoints1OperationCompleted;
		}
		InvokeAsync("GetCustomerPoints1", new object[2] { MemberId, MemberShopId }, GetCustomerPoints1OperationCompleted, RuntimeHelpers.GetObjectValue(userState));
	}

	private void OnGetCustomerPoints1OperationCompleted(object arg)
	{
		if (GetCustomerPoints1Completed != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			GetCustomerPoints1Completed?.Invoke(this, new GetCustomerPoints1CompletedEventArgs(e.Results, e.Error, e.Cancelled, RuntimeHelpers.GetObjectValue(e.UserState)));
		}
	}

	/// <remarks />
	[SoapDocumentMethod("http://www.lumensoft.biz/CheckCouponStatus", RequestNamespace = "http://www.lumensoft.biz/", ResponseNamespace = "http://www.lumensoft.biz/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public bool CheckCouponStatus(string CouponNO, int ShopId)
	{
		object[] array = Invoke("CheckCouponStatus", new object[2] { CouponNO, ShopId });
		return Conversions.ToBoolean(array[0]);
	}

	public void CheckCouponStatusAsync(string CouponNO, int ShopId)
	{
		CheckCouponStatusAsync(CouponNO, ShopId, null);
	}

	/// <remarks />
	public void CheckCouponStatusAsync(string CouponNO, int ShopId, object userState)
	{
		if (CheckCouponStatusOperationCompleted == null)
		{
			CheckCouponStatusOperationCompleted = OnCheckCouponStatusOperationCompleted;
		}
		InvokeAsync("CheckCouponStatus", new object[2] { CouponNO, ShopId }, CheckCouponStatusOperationCompleted, RuntimeHelpers.GetObjectValue(userState));
	}

	private void OnCheckCouponStatusOperationCompleted(object arg)
	{
		if (CheckCouponStatusCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			CheckCouponStatusCompleted?.Invoke(this, new CheckCouponStatusCompletedEventArgs(e.Results, e.Error, e.Cancelled, RuntimeHelpers.GetObjectValue(e.UserState)));
		}
	}

	[SoapDocumentMethod("http://www.lumensoft.biz/InsertPointsRedemption", RequestNamespace = "http://www.lumensoft.biz/", ResponseNamespace = "http://www.lumensoft.biz/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public bool InsertPointsRedemption(PointsRedemption objPointsRedeemed)
	{
		object[] array = Invoke("InsertPointsRedemption", new object[1] { objPointsRedeemed });
		return Conversions.ToBoolean(array[0]);
	}

	/// <remarks />
	public void InsertPointsRedemptionAsync(PointsRedemption objPointsRedeemed)
	{
		InsertPointsRedemptionAsync(objPointsRedeemed, null);
	}

	public void InsertPointsRedemptionAsync(PointsRedemption objPointsRedeemed, object userState)
	{
		if (InsertPointsRedemptionOperationCompleted == null)
		{
			InsertPointsRedemptionOperationCompleted = OnInsertPointsRedemptionOperationCompleted;
		}
		InvokeAsync("InsertPointsRedemption", new object[1] { objPointsRedeemed }, InsertPointsRedemptionOperationCompleted, RuntimeHelpers.GetObjectValue(userState));
	}

	private void OnInsertPointsRedemptionOperationCompleted(object arg)
	{
		if (InsertPointsRedemptionCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			InsertPointsRedemptionCompleted?.Invoke(this, new InsertPointsRedemptionCompletedEventArgs(e.Results, e.Error, e.Cancelled, RuntimeHelpers.GetObjectValue(e.UserState)));
		}
	}

	/// <remarks />
	[SoapDocumentMethod("http://www.lumensoft.biz/GetDataLogCount", RequestNamespace = "http://www.lumensoft.biz/", ResponseNamespace = "http://www.lumensoft.biz/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public string GetDataLogCount(int ShopID, long MaxTransferedID, int BatchSize)
	{
		object[] array = Invoke("GetDataLogCount", new object[3] { ShopID, MaxTransferedID, BatchSize });
		return Conversions.ToString(array[0]);
	}

	public void GetDataLogCountAsync(int ShopID, long MaxTransferedID, int BatchSize)
	{
		GetDataLogCountAsync(ShopID, MaxTransferedID, BatchSize, null);
	}

	/// <remarks />
	public void GetDataLogCountAsync(int ShopID, long MaxTransferedID, int BatchSize, object userState)
	{
		if (GetDataLogCountOperationCompleted == null)
		{
			GetDataLogCountOperationCompleted = OnGetDataLogCountOperationCompleted;
		}
		InvokeAsync("GetDataLogCount", new object[3] { ShopID, MaxTransferedID, BatchSize }, GetDataLogCountOperationCompleted, RuntimeHelpers.GetObjectValue(userState));
	}

	private void OnGetDataLogCountOperationCompleted(object arg)
	{
		if (GetDataLogCountCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			GetDataLogCountCompleted?.Invoke(this, new GetDataLogCountCompletedEventArgs(e.Results, e.Error, e.Cancelled, RuntimeHelpers.GetObjectValue(e.UserState)));
		}
	}

	[SoapDocumentMethod("http://www.lumensoft.biz/GetTableRecordCount", RequestNamespace = "http://www.lumensoft.biz/", ResponseNamespace = "http://www.lumensoft.biz/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public long GetTableRecordCount(string tableName, int ShopID)
	{
		object[] array = Invoke("GetTableRecordCount", new object[2] { tableName, ShopID });
		return Conversions.ToLong(array[0]);
	}

	/// <remarks />
	public void GetTableRecordCountAsync(string tableName, int ShopID)
	{
		GetTableRecordCountAsync(tableName, ShopID, null);
	}

	public void GetTableRecordCountAsync(string tableName, int ShopID, object userState)
	{
		if (GetTableRecordCountOperationCompleted == null)
		{
			GetTableRecordCountOperationCompleted = OnGetTableRecordCountOperationCompleted;
		}
		InvokeAsync("GetTableRecordCount", new object[2] { tableName, ShopID }, GetTableRecordCountOperationCompleted, RuntimeHelpers.GetObjectValue(userState));
	}

	private void OnGetTableRecordCountOperationCompleted(object arg)
	{
		if (GetTableRecordCountCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			GetTableRecordCountCompleted?.Invoke(this, new GetTableRecordCountCompletedEventArgs(e.Results, e.Error, e.Cancelled, RuntimeHelpers.GetObjectValue(e.UserState)));
		}
	}

	/// <remarks />
	[SoapDocumentMethod("http://www.lumensoft.biz/GetCommaSepratedIds", RequestNamespace = "http://www.lumensoft.biz/", ResponseNamespace = "http://www.lumensoft.biz/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public string GetCommaSepratedIds(int IMinimumId, string TableName, string ColoumnNAme, int INumberOfrecords, int shopID)
	{
		object[] array = Invoke("GetCommaSepratedIds", new object[5] { IMinimumId, TableName, ColoumnNAme, INumberOfrecords, shopID });
		return Conversions.ToString(array[0]);
	}

	public void GetCommaSepratedIdsAsync(int IMinimumId, string TableName, string ColoumnNAme, int INumberOfrecords, int shopID)
	{
		GetCommaSepratedIdsAsync(IMinimumId, TableName, ColoumnNAme, INumberOfrecords, shopID, null);
	}

	/// <remarks />
	public void GetCommaSepratedIdsAsync(int IMinimumId, string TableName, string ColoumnNAme, int INumberOfrecords, int shopID, object userState)
	{
		if (GetCommaSepratedIdsOperationCompleted == null)
		{
			GetCommaSepratedIdsOperationCompleted = OnGetCommaSepratedIdsOperationCompleted;
		}
		InvokeAsync("GetCommaSepratedIds", new object[5] { IMinimumId, TableName, ColoumnNAme, INumberOfrecords, shopID }, GetCommaSepratedIdsOperationCompleted, RuntimeHelpers.GetObjectValue(userState));
	}

	private void OnGetCommaSepratedIdsOperationCompleted(object arg)
	{
		if (GetCommaSepratedIdsCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			GetCommaSepratedIdsCompleted?.Invoke(this, new GetCommaSepratedIdsCompletedEventArgs(e.Results, e.Error, e.Cancelled, RuntimeHelpers.GetObjectValue(e.UserState)));
		}
	}

	[SoapDocumentMethod("http://www.lumensoft.biz/GetMissingRecords", RequestNamespace = "http://www.lumensoft.biz/", ResponseNamespace = "http://www.lumensoft.biz/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public DataTable GetMissingRecords(string TableName, string ColoumnNAme, string Ids)
	{
		object[] array = Invoke("GetMissingRecords", new object[3] { TableName, ColoumnNAme, Ids });
		return (DataTable)array[0];
	}

	/// <remarks />
	public void GetMissingRecordsAsync(string TableName, string ColoumnNAme, string Ids)
	{
		GetMissingRecordsAsync(TableName, ColoumnNAme, Ids, null);
	}

	public void GetMissingRecordsAsync(string TableName, string ColoumnNAme, string Ids, object userState)
	{
		if (GetMissingRecordsOperationCompleted == null)
		{
			GetMissingRecordsOperationCompleted = OnGetMissingRecordsOperationCompleted;
		}
		InvokeAsync("GetMissingRecords", new object[3] { TableName, ColoumnNAme, Ids }, GetMissingRecordsOperationCompleted, RuntimeHelpers.GetObjectValue(userState));
	}

	private void OnGetMissingRecordsOperationCompleted(object arg)
	{
		if (GetMissingRecordsCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			GetMissingRecordsCompleted?.Invoke(this, new GetMissingRecordsCompletedEventArgs(e.Results, e.Error, e.Cancelled, RuntimeHelpers.GetObjectValue(e.UserState)));
		}
	}

	/// <remarks />
	[SoapDocumentMethod("http://www.lumensoft.biz/IsValidateForMissingRecords", RequestNamespace = "http://www.lumensoft.biz/", ResponseNamespace = "http://www.lumensoft.biz/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public bool IsValidateForMissingRecords(int ShopID, string TableNames)
	{
		object[] array = Invoke("IsValidateForMissingRecords", new object[2] { ShopID, TableNames });
		return Conversions.ToBoolean(array[0]);
	}

	public void IsValidateForMissingRecordsAsync(int ShopID, string TableNames)
	{
		IsValidateForMissingRecordsAsync(ShopID, TableNames, null);
	}

	/// <remarks />
	public void IsValidateForMissingRecordsAsync(int ShopID, string TableNames, object userState)
	{
		if (IsValidateForMissingRecordsOperationCompleted == null)
		{
			IsValidateForMissingRecordsOperationCompleted = OnIsValidateForMissingRecordsOperationCompleted;
		}
		InvokeAsync("IsValidateForMissingRecords", new object[2] { ShopID, TableNames }, IsValidateForMissingRecordsOperationCompleted, RuntimeHelpers.GetObjectValue(userState));
	}

	private void OnIsValidateForMissingRecordsOperationCompleted(object arg)
	{
		if (IsValidateForMissingRecordsCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			IsValidateForMissingRecordsCompleted?.Invoke(this, new IsValidateForMissingRecordsCompletedEventArgs(e.Results, e.Error, e.Cancelled, RuntimeHelpers.GetObjectValue(e.UserState)));
		}
	}

	[SoapDocumentMethod("http://www.lumensoft.biz/GetLicenseKey", RequestNamespace = "http://www.lumensoft.biz/", ResponseNamespace = "http://www.lumensoft.biz/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public string GetLicenseKey()
	{
		object[] array = Invoke("GetLicenseKey", new object[0]);
		return Conversions.ToString(array[0]);
	}

	/// <remarks />
	public void GetLicenseKeyAsync()
	{
		GetLicenseKeyAsync(null);
	}

	public void GetLicenseKeyAsync(object userState)
	{
		if (GetLicenseKeyOperationCompleted == null)
		{
			GetLicenseKeyOperationCompleted = OnGetLicenseKeyOperationCompleted;
		}
		InvokeAsync("GetLicenseKey", new object[0], GetLicenseKeyOperationCompleted, RuntimeHelpers.GetObjectValue(userState));
	}

	private void OnGetLicenseKeyOperationCompleted(object arg)
	{
		if (GetLicenseKeyCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			GetLicenseKeyCompleted?.Invoke(this, new GetLicenseKeyCompletedEventArgs(e.Results, e.Error, e.Cancelled, RuntimeHelpers.GetObjectValue(e.UserState)));
		}
	}

	/// <remarks />
	[SoapDocumentMethod("http://www.lumensoft.biz/GetCompanyInfo", RequestNamespace = "http://www.lumensoft.biz/", ResponseNamespace = "http://www.lumensoft.biz/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public string GetCompanyInfo()
	{
		object[] array = Invoke("GetCompanyInfo", new object[0]);
		return Conversions.ToString(array[0]);
	}

	public void GetCompanyInfoAsync()
	{
		GetCompanyInfoAsync(null);
	}

	/// <remarks />
	public void GetCompanyInfoAsync(object userState)
	{
		if (GetCompanyInfoOperationCompleted == null)
		{
			GetCompanyInfoOperationCompleted = OnGetCompanyInfoOperationCompleted;
		}
		InvokeAsync("GetCompanyInfo", new object[0], GetCompanyInfoOperationCompleted, RuntimeHelpers.GetObjectValue(userState));
	}

	private void OnGetCompanyInfoOperationCompleted(object arg)
	{
		if (GetCompanyInfoCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			GetCompanyInfoCompleted?.Invoke(this, new GetCompanyInfoCompletedEventArgs(e.Results, e.Error, e.Cancelled, RuntimeHelpers.GetObjectValue(e.UserState)));
		}
	}

	[SoapDocumentMethod("http://www.lumensoft.biz/GetMaintenanceDate", RequestNamespace = "http://www.lumensoft.biz/", ResponseNamespace = "http://www.lumensoft.biz/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public string GetMaintenanceDate()
	{
		object[] array = Invoke("GetMaintenanceDate", new object[0]);
		return Conversions.ToString(array[0]);
	}

	/// <remarks />
	public void GetMaintenanceDateAsync()
	{
		GetMaintenanceDateAsync(null);
	}

	public void GetMaintenanceDateAsync(object userState)
	{
		if (GetMaintenanceDateOperationCompleted == null)
		{
			GetMaintenanceDateOperationCompleted = OnGetMaintenanceDateOperationCompleted;
		}
		InvokeAsync("GetMaintenanceDate", new object[0], GetMaintenanceDateOperationCompleted, RuntimeHelpers.GetObjectValue(userState));
	}

	private void OnGetMaintenanceDateOperationCompleted(object arg)
	{
		if (GetMaintenanceDateCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			GetMaintenanceDateCompleted?.Invoke(this, new GetMaintenanceDateCompletedEventArgs(e.Results, e.Error, e.Cancelled, RuntimeHelpers.GetObjectValue(e.UserState)));
		}
	}

	/// <remarks />
	[SoapDocumentMethod("http://www.lumensoft.biz/GetSubscriptionDate", RequestNamespace = "http://www.lumensoft.biz/", ResponseNamespace = "http://www.lumensoft.biz/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public string GetSubscriptionDate()
	{
		object[] array = Invoke("GetSubscriptionDate", new object[0]);
		return Conversions.ToString(array[0]);
	}

	public void GetSubscriptionDateAsync()
	{
		GetSubscriptionDateAsync(null);
	}

	/// <remarks />
	public void GetSubscriptionDateAsync(object userState)
	{
		if (GetSubscriptionDateOperationCompleted == null)
		{
			GetSubscriptionDateOperationCompleted = OnGetSubscriptionDateOperationCompleted;
		}
		InvokeAsync("GetSubscriptionDate", new object[0], GetSubscriptionDateOperationCompleted, RuntimeHelpers.GetObjectValue(userState));
	}

	private void OnGetSubscriptionDateOperationCompleted(object arg)
	{
		if (GetSubscriptionDateCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			GetSubscriptionDateCompleted?.Invoke(this, new GetSubscriptionDateCompletedEventArgs(e.Results, e.Error, e.Cancelled, RuntimeHelpers.GetObjectValue(e.UserState)));
		}
	}

	[SoapDocumentMethod("http://www.lumensoft.biz/GetGiftCardBlnc", RequestNamespace = "http://www.lumensoft.biz/", ResponseNamespace = "http://www.lumensoft.biz/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public double GetGiftCardBlnc(int GiftCardID)
	{
		object[] array = Invoke("GetGiftCardBlnc", new object[1] { GiftCardID });
		return Conversions.ToDouble(array[0]);
	}

	/// <remarks />
	public void GetGiftCardBlncAsync(int GiftCardID)
	{
		GetGiftCardBlncAsync(GiftCardID, null);
	}

	public void GetGiftCardBlncAsync(int GiftCardID, object userState)
	{
		if (GetGiftCardBlncOperationCompleted == null)
		{
			GetGiftCardBlncOperationCompleted = OnGetGiftCardBlncOperationCompleted;
		}
		InvokeAsync("GetGiftCardBlnc", new object[1] { GiftCardID }, GetGiftCardBlncOperationCompleted, RuntimeHelpers.GetObjectValue(userState));
	}

	private void OnGetGiftCardBlncOperationCompleted(object arg)
	{
		if (GetGiftCardBlncCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			GetGiftCardBlncCompleted?.Invoke(this, new GetGiftCardBlncCompletedEventArgs(e.Results, e.Error, e.Cancelled, RuntimeHelpers.GetObjectValue(e.UserState)));
		}
	}

	/// <remarks />
	[SoapDocumentMethod("http://www.lumensoft.biz/InsertGiftCardData", RequestNamespace = "http://www.lumensoft.biz/", ResponseNamespace = "http://www.lumensoft.biz/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public bool InsertGiftCardData(int CardID, int CardNo, int Sale_Shop_id, string POS_Code, DateTime sale_date, decimal Topup_amt, int Sale_id)
	{
		object[] array = Invoke("InsertGiftCardData", new object[7] { CardID, CardNo, Sale_Shop_id, POS_Code, sale_date, Topup_amt, Sale_id });
		return Conversions.ToBoolean(array[0]);
	}

	public void InsertGiftCardDataAsync(int CardID, int CardNo, int Sale_Shop_id, string POS_Code, DateTime sale_date, decimal Topup_amt, int Sale_id)
	{
		InsertGiftCardDataAsync(CardID, CardNo, Sale_Shop_id, POS_Code, sale_date, Topup_amt, Sale_id, null);
	}

	/// <remarks />
	public void InsertGiftCardDataAsync(int CardID, int CardNo, int Sale_Shop_id, string POS_Code, DateTime sale_date, decimal Topup_amt, int Sale_id, object userState)
	{
		if (InsertGiftCardDataOperationCompleted == null)
		{
			InsertGiftCardDataOperationCompleted = OnInsertGiftCardDataOperationCompleted;
		}
		InvokeAsync("InsertGiftCardData", new object[7] { CardID, CardNo, Sale_Shop_id, POS_Code, sale_date, Topup_amt, Sale_id }, InsertGiftCardDataOperationCompleted, RuntimeHelpers.GetObjectValue(userState));
	}

	private void OnInsertGiftCardDataOperationCompleted(object arg)
	{
		if (InsertGiftCardDataCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			InsertGiftCardDataCompleted?.Invoke(this, new InsertGiftCardDataCompletedEventArgs(e.Results, e.Error, e.Cancelled, RuntimeHelpers.GetObjectValue(e.UserState)));
		}
	}

	[SoapDocumentMethod("http://www.lumensoft.biz/ConfirmWebOrder", RequestNamespace = "http://www.lumensoft.biz/", ResponseNamespace = "http://www.lumensoft.biz/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public string ConfirmWebOrder(string OrderId)
	{
		object[] array = Invoke("ConfirmWebOrder", new object[1] { OrderId });
		return Conversions.ToString(array[0]);
	}

	/// <remarks />
	public void ConfirmWebOrderAsync(string OrderId)
	{
		ConfirmWebOrderAsync(OrderId, null);
	}

	public void ConfirmWebOrderAsync(string OrderId, object userState)
	{
		if (ConfirmWebOrderOperationCompleted == null)
		{
			ConfirmWebOrderOperationCompleted = OnConfirmWebOrderOperationCompleted;
		}
		InvokeAsync("ConfirmWebOrder", new object[1] { OrderId }, ConfirmWebOrderOperationCompleted, RuntimeHelpers.GetObjectValue(userState));
	}

	private void OnConfirmWebOrderOperationCompleted(object arg)
	{
		if (ConfirmWebOrderCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			ConfirmWebOrderCompleted?.Invoke(this, new ConfirmWebOrderCompletedEventArgs(e.Results, e.Error, e.Cancelled, RuntimeHelpers.GetObjectValue(e.UserState)));
		}
	}

	/// <remarks />
	[SoapDocumentMethod("http://www.lumensoft.biz/InsertGiftCardDataForRedemption", RequestNamespace = "http://www.lumensoft.biz/", ResponseNamespace = "http://www.lumensoft.biz/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public bool InsertGiftCardDataForRedemption(GftCardList[] gftCard, int Sale_Shop_id, string POS_Code, DateTime sale_date, int Sale_id)
	{
		object[] array = Invoke("InsertGiftCardDataForRedemption", new object[5] { gftCard, Sale_Shop_id, POS_Code, sale_date, Sale_id });
		return Conversions.ToBoolean(array[0]);
	}

	public void InsertGiftCardDataForRedemptionAsync(GftCardList[] gftCard, int Sale_Shop_id, string POS_Code, DateTime sale_date, int Sale_id)
	{
		InsertGiftCardDataForRedemptionAsync(gftCard, Sale_Shop_id, POS_Code, sale_date, Sale_id, null);
	}

	/// <remarks />
	public void InsertGiftCardDataForRedemptionAsync(GftCardList[] gftCard, int Sale_Shop_id, string POS_Code, DateTime sale_date, int Sale_id, object userState)
	{
		if (InsertGiftCardDataForRedemptionOperationCompleted == null)
		{
			InsertGiftCardDataForRedemptionOperationCompleted = OnInsertGiftCardDataForRedemptionOperationCompleted;
		}
		InvokeAsync("InsertGiftCardDataForRedemption", new object[5] { gftCard, Sale_Shop_id, POS_Code, sale_date, Sale_id }, InsertGiftCardDataForRedemptionOperationCompleted, RuntimeHelpers.GetObjectValue(userState));
	}

	private void OnInsertGiftCardDataForRedemptionOperationCompleted(object arg)
	{
		if (InsertGiftCardDataForRedemptionCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			InsertGiftCardDataForRedemptionCompleted?.Invoke(this, new InsertGiftCardDataForRedemptionCompletedEventArgs(e.Results, e.Error, e.Cancelled, RuntimeHelpers.GetObjectValue(e.UserState)));
		}
	}

	[SoapDocumentMethod("http://www.lumensoft.biz/GetCustomerPointsandPin", RequestNamespace = "http://www.lumensoft.biz/", ResponseNamespace = "http://www.lumensoft.biz/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public DataTable GetCustomerPointsandPin(string Mobile, string Email)
	{
		object[] array = Invoke("GetCustomerPointsandPin", new object[2] { Mobile, Email });
		return (DataTable)array[0];
	}

	/// <remarks />
	public void GetCustomerPointsandPinAsync(string Mobile, string Email)
	{
		GetCustomerPointsandPinAsync(Mobile, Email, null);
	}

	public void GetCustomerPointsandPinAsync(string Mobile, string Email, object userState)
	{
		if (GetCustomerPointsandPinOperationCompleted == null)
		{
			GetCustomerPointsandPinOperationCompleted = OnGetCustomerPointsandPinOperationCompleted;
		}
		InvokeAsync("GetCustomerPointsandPin", new object[2] { Mobile, Email }, GetCustomerPointsandPinOperationCompleted, RuntimeHelpers.GetObjectValue(userState));
	}

	private void OnGetCustomerPointsandPinOperationCompleted(object arg)
	{
		if (GetCustomerPointsandPinCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			GetCustomerPointsandPinCompleted?.Invoke(this, new GetCustomerPointsandPinCompletedEventArgs(e.Results, e.Error, e.Cancelled, RuntimeHelpers.GetObjectValue(e.UserState)));
		}
	}

	/// <remarks />
	[SoapDocumentMethod("http://www.lumensoft.biz/UpdatePinCode", RequestNamespace = "http://www.lumensoft.biz/", ResponseNamespace = "http://www.lumensoft.biz/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public string UpdatePinCode(int MemberID, int ShopID, string MemberName, string CustomerCode, string PinCode, string ShopName, string CustomerNumber, bool IsCallFromChangePinCode)
	{
		object[] array = Invoke("UpdatePinCode", new object[8] { MemberID, ShopID, MemberName, CustomerCode, PinCode, ShopName, CustomerNumber, IsCallFromChangePinCode });
		return Conversions.ToString(array[0]);
	}

	public void UpdatePinCodeAsync(int MemberID, int ShopID, string MemberName, string CustomerCode, string PinCode, string ShopName, string CustomerNumber, bool IsCallFromChangePinCode)
	{
		UpdatePinCodeAsync(MemberID, ShopID, MemberName, CustomerCode, PinCode, ShopName, CustomerNumber, IsCallFromChangePinCode, null);
	}

	/// <remarks />
	public void UpdatePinCodeAsync(int MemberID, int ShopID, string MemberName, string CustomerCode, string PinCode, string ShopName, string CustomerNumber, bool IsCallFromChangePinCode, object userState)
	{
		if (UpdatePinCodeOperationCompleted == null)
		{
			UpdatePinCodeOperationCompleted = OnUpdatePinCodeOperationCompleted;
		}
		InvokeAsync("UpdatePinCode", new object[8] { MemberID, ShopID, MemberName, CustomerCode, PinCode, ShopName, CustomerNumber, IsCallFromChangePinCode }, UpdatePinCodeOperationCompleted, RuntimeHelpers.GetObjectValue(userState));
	}

	private void OnUpdatePinCodeOperationCompleted(object arg)
	{
		if (UpdatePinCodeCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			UpdatePinCodeCompleted?.Invoke(this, new UpdatePinCodeCompletedEventArgs(e.Results, e.Error, e.Cancelled, RuntimeHelpers.GetObjectValue(e.UserState)));
		}
	}

	[SoapDocumentMethod("http://www.lumensoft.biz/GetPinCode", RequestNamespace = "http://www.lumensoft.biz/", ResponseNamespace = "http://www.lumensoft.biz/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public string GetPinCode(int MemberID, int ShopID)
	{
		object[] array = Invoke("GetPinCode", new object[2] { MemberID, ShopID });
		return Conversions.ToString(array[0]);
	}

	/// <remarks />
	public void GetPinCodeAsync(int MemberID, int ShopID)
	{
		GetPinCodeAsync(MemberID, ShopID, null);
	}

	public void GetPinCodeAsync(int MemberID, int ShopID, object userState)
	{
		if (GetPinCodeOperationCompleted == null)
		{
			GetPinCodeOperationCompleted = OnGetPinCodeOperationCompleted;
		}
		InvokeAsync("GetPinCode", new object[2] { MemberID, ShopID }, GetPinCodeOperationCompleted, RuntimeHelpers.GetObjectValue(userState));
	}

	private void OnGetPinCodeOperationCompleted(object arg)
	{
		if (GetPinCodeCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			GetPinCodeCompleted?.Invoke(this, new GetPinCodeCompletedEventArgs(e.Results, e.Error, e.Cancelled, RuntimeHelpers.GetObjectValue(e.UserState)));
		}
	}

	/// <remarks />
	[SoapDocumentMethod("http://www.lumensoft.biz/UpdateComment", RequestNamespace = "http://www.lumensoft.biz/", ResponseNamespace = "http://www.lumensoft.biz/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public bool UpdateComment(int MemberID, int ShopID, string Comments)
	{
		object[] array = Invoke("UpdateComment", new object[3] { MemberID, ShopID, Comments });
		return Conversions.ToBoolean(array[0]);
	}

	public void UpdateCommentAsync(int MemberID, int ShopID, string Comments)
	{
		UpdateCommentAsync(MemberID, ShopID, Comments, null);
	}

	/// <remarks />
	public void UpdateCommentAsync(int MemberID, int ShopID, string Comments, object userState)
	{
		if (UpdateCommentOperationCompleted == null)
		{
			UpdateCommentOperationCompleted = OnUpdateCommentOperationCompleted;
		}
		InvokeAsync("UpdateComment", new object[3] { MemberID, ShopID, Comments }, UpdateCommentOperationCompleted, RuntimeHelpers.GetObjectValue(userState));
	}

	private void OnUpdateCommentOperationCompleted(object arg)
	{
		if (UpdateCommentCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			UpdateCommentCompleted?.Invoke(this, new UpdateCommentCompletedEventArgs(e.Results, e.Error, e.Cancelled, RuntimeHelpers.GetObjectValue(e.UserState)));
		}
	}

	[SoapDocumentMethod("http://www.lumensoft.biz/QuickDefineTourCompany", RequestNamespace = "http://www.lumensoft.biz/", ResponseNamespace = "http://www.lumensoft.biz/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public int QuickDefineTourCompany(int ID, int ParentCompany, string Code, string Name, string ContactPerson, string License, string Address, string BranchCode, string Email, int Commission, string Phone, bool IsHotel, DateTime EnteredDate, int EnteredBy)
	{
		object[] array = Invoke("QuickDefineTourCompany", new object[14]
		{
			ID, ParentCompany, Code, Name, ContactPerson, License, Address, BranchCode, Email, Commission,
			Phone, IsHotel, EnteredDate, EnteredBy
		});
		return Conversions.ToInteger(array[0]);
	}

	/// <remarks />
	public void QuickDefineTourCompanyAsync(int ID, int ParentCompany, string Code, string Name, string ContactPerson, string License, string Address, string BranchCode, string Email, int Commission, string Phone, bool IsHotel, DateTime EnteredDate, int EnteredBy)
	{
		QuickDefineTourCompanyAsync(ID, ParentCompany, Code, Name, ContactPerson, License, Address, BranchCode, Email, Commission, Phone, IsHotel, EnteredDate, EnteredBy, null);
	}

	public void QuickDefineTourCompanyAsync(int ID, int ParentCompany, string Code, string Name, string ContactPerson, string License, string Address, string BranchCode, string Email, int Commission, string Phone, bool IsHotel, DateTime EnteredDate, int EnteredBy, object userState)
	{
		if (QuickDefineTourCompanyOperationCompleted == null)
		{
			QuickDefineTourCompanyOperationCompleted = OnQuickDefineTourCompanyOperationCompleted;
		}
		InvokeAsync("QuickDefineTourCompany", new object[14]
		{
			ID, ParentCompany, Code, Name, ContactPerson, License, Address, BranchCode, Email, Commission,
			Phone, IsHotel, EnteredDate, EnteredBy
		}, QuickDefineTourCompanyOperationCompleted, RuntimeHelpers.GetObjectValue(userState));
	}

	private void OnQuickDefineTourCompanyOperationCompleted(object arg)
	{
		if (QuickDefineTourCompanyCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			QuickDefineTourCompanyCompleted?.Invoke(this, new QuickDefineTourCompanyCompletedEventArgs(e.Results, e.Error, e.Cancelled, RuntimeHelpers.GetObjectValue(e.UserState)));
		}
	}

	/// <remarks />
	[SoapDocumentMethod("http://www.lumensoft.biz/QuickDefineTourLeader", RequestNamespace = "http://www.lumensoft.biz/", ResponseNamespace = "http://www.lumensoft.biz/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public int QuickDefineTourLeader(int ID, int ParentCompany, string Code, string Name, string License, string Address, int Commissionid, string Phone, bool IsFreelance, DateTime EnteredDate, int EnteredBy, int FreelanceCommissionid, string IDNumber)
	{
		object[] array = Invoke("QuickDefineTourLeader", new object[13]
		{
			ID, ParentCompany, Code, Name, License, Address, Commissionid, Phone, IsFreelance, EnteredDate,
			EnteredBy, FreelanceCommissionid, IDNumber
		});
		return Conversions.ToInteger(array[0]);
	}

	public void QuickDefineTourLeaderAsync(int ID, int ParentCompany, string Code, string Name, string License, string Address, int Commissionid, string Phone, bool IsFreelance, DateTime EnteredDate, int EnteredBy, int FreelanceCommissionid, string IDNumber)
	{
		QuickDefineTourLeaderAsync(ID, ParentCompany, Code, Name, License, Address, Commissionid, Phone, IsFreelance, EnteredDate, EnteredBy, FreelanceCommissionid, IDNumber, null);
	}

	/// <remarks />
	public void QuickDefineTourLeaderAsync(int ID, int ParentCompany, string Code, string Name, string License, string Address, int Commissionid, string Phone, bool IsFreelance, DateTime EnteredDate, int EnteredBy, int FreelanceCommissionid, string IDNumber, object userState)
	{
		if (QuickDefineTourLeaderOperationCompleted == null)
		{
			QuickDefineTourLeaderOperationCompleted = OnQuickDefineTourLeaderOperationCompleted;
		}
		InvokeAsync("QuickDefineTourLeader", new object[13]
		{
			ID, ParentCompany, Code, Name, License, Address, Commissionid, Phone, IsFreelance, EnteredDate,
			EnteredBy, FreelanceCommissionid, IDNumber
		}, QuickDefineTourLeaderOperationCompleted, RuntimeHelpers.GetObjectValue(userState));
	}

	private void OnQuickDefineTourLeaderOperationCompleted(object arg)
	{
		if (QuickDefineTourLeaderCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			QuickDefineTourLeaderCompleted?.Invoke(this, new QuickDefineTourLeaderCompletedEventArgs(e.Results, e.Error, e.Cancelled, RuntimeHelpers.GetObjectValue(e.UserState)));
		}
	}

	[SoapDocumentMethod("http://www.lumensoft.biz/QuickDefineTourGuide", RequestNamespace = "http://www.lumensoft.biz/", ResponseNamespace = "http://www.lumensoft.biz/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public int QuickDefineTourGuide(int ID, int ParentCompany, string Code, string Name, string License, string Address, int Commission, string Phone, bool IsFreelance, DateTime EnteredDate, int EnteredBy, int FreelanceCommission, string IDNumber)
	{
		object[] array = Invoke("QuickDefineTourGuide", new object[13]
		{
			ID, ParentCompany, Code, Name, License, Address, Commission, Phone, IsFreelance, EnteredDate,
			EnteredBy, FreelanceCommission, IDNumber
		});
		return Conversions.ToInteger(array[0]);
	}

	/// <remarks />
	public void QuickDefineTourGuideAsync(int ID, int ParentCompany, string Code, string Name, string License, string Address, int Commission, string Phone, bool IsFreelance, DateTime EnteredDate, int EnteredBy, int FreelanceCommission, string IDNumber)
	{
		QuickDefineTourGuideAsync(ID, ParentCompany, Code, Name, License, Address, Commission, Phone, IsFreelance, EnteredDate, EnteredBy, FreelanceCommission, IDNumber, null);
	}

	public void QuickDefineTourGuideAsync(int ID, int ParentCompany, string Code, string Name, string License, string Address, int Commission, string Phone, bool IsFreelance, DateTime EnteredDate, int EnteredBy, int FreelanceCommission, string IDNumber, object userState)
	{
		if (QuickDefineTourGuideOperationCompleted == null)
		{
			QuickDefineTourGuideOperationCompleted = OnQuickDefineTourGuideOperationCompleted;
		}
		InvokeAsync("QuickDefineTourGuide", new object[13]
		{
			ID, ParentCompany, Code, Name, License, Address, Commission, Phone, IsFreelance, EnteredDate,
			EnteredBy, FreelanceCommission, IDNumber
		}, QuickDefineTourGuideOperationCompleted, RuntimeHelpers.GetObjectValue(userState));
	}

	private void OnQuickDefineTourGuideOperationCompleted(object arg)
	{
		if (QuickDefineTourGuideCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			QuickDefineTourGuideCompleted?.Invoke(this, new QuickDefineTourGuideCompletedEventArgs(e.Results, e.Error, e.Cancelled, RuntimeHelpers.GetObjectValue(e.UserState)));
		}
	}

	/// <remarks />
	[SoapDocumentMethod("http://www.lumensoft.biz/QuickDefineTourBusDriver", RequestNamespace = "http://www.lumensoft.biz/", ResponseNamespace = "http://www.lumensoft.biz/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public int QuickDefineTourBusDriver(int ID, int ParentCompany, string Code, string Name, string License, string Address, int Commission, string Phone, bool IsFreelance, DateTime EnteredDate, int EnteredBy, int FreelanceCommission, string IDNumber)
	{
		object[] array = Invoke("QuickDefineTourBusDriver", new object[13]
		{
			ID, ParentCompany, Code, Name, License, Address, Commission, Phone, IsFreelance, EnteredDate,
			EnteredBy, FreelanceCommission, IDNumber
		});
		return Conversions.ToInteger(array[0]);
	}

	public void QuickDefineTourBusDriverAsync(int ID, int ParentCompany, string Code, string Name, string License, string Address, int Commission, string Phone, bool IsFreelance, DateTime EnteredDate, int EnteredBy, int FreelanceCommission, string IDNumber)
	{
		QuickDefineTourBusDriverAsync(ID, ParentCompany, Code, Name, License, Address, Commission, Phone, IsFreelance, EnteredDate, EnteredBy, FreelanceCommission, IDNumber, null);
	}

	/// <remarks />
	public void QuickDefineTourBusDriverAsync(int ID, int ParentCompany, string Code, string Name, string License, string Address, int Commission, string Phone, bool IsFreelance, DateTime EnteredDate, int EnteredBy, int FreelanceCommission, string IDNumber, object userState)
	{
		if (QuickDefineTourBusDriverOperationCompleted == null)
		{
			QuickDefineTourBusDriverOperationCompleted = OnQuickDefineTourBusDriverOperationCompleted;
		}
		InvokeAsync("QuickDefineTourBusDriver", new object[13]
		{
			ID, ParentCompany, Code, Name, License, Address, Commission, Phone, IsFreelance, EnteredDate,
			EnteredBy, FreelanceCommission, IDNumber
		}, QuickDefineTourBusDriverOperationCompleted, RuntimeHelpers.GetObjectValue(userState));
	}

	private void OnQuickDefineTourBusDriverOperationCompleted(object arg)
	{
		if (QuickDefineTourBusDriverCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			QuickDefineTourBusDriverCompleted?.Invoke(this, new QuickDefineTourBusDriverCompletedEventArgs(e.Results, e.Error, e.Cancelled, RuntimeHelpers.GetObjectValue(e.UserState)));
		}
	}

	[SoapDocumentMethod("http://www.lumensoft.biz/QuickDefineTourTransport", RequestNamespace = "http://www.lumensoft.biz/", ResponseNamespace = "http://www.lumensoft.biz/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public int QuickDefineTourTransport(int ID, int Mode, string Name, string VehiceNumber, int Commission, DateTime EnteredDate, int EnteredBy, string IDNumber)
	{
		object[] array = Invoke("QuickDefineTourTransport", new object[8] { ID, Mode, Name, VehiceNumber, Commission, EnteredDate, EnteredBy, IDNumber });
		return Conversions.ToInteger(array[0]);
	}

	/// <remarks />
	public void QuickDefineTourTransportAsync(int ID, int Mode, string Name, string VehiceNumber, int Commission, DateTime EnteredDate, int EnteredBy, string IDNumber)
	{
		QuickDefineTourTransportAsync(ID, Mode, Name, VehiceNumber, Commission, EnteredDate, EnteredBy, IDNumber, null);
	}

	public void QuickDefineTourTransportAsync(int ID, int Mode, string Name, string VehiceNumber, int Commission, DateTime EnteredDate, int EnteredBy, string IDNumber, object userState)
	{
		if (QuickDefineTourTransportOperationCompleted == null)
		{
			QuickDefineTourTransportOperationCompleted = OnQuickDefineTourTransportOperationCompleted;
		}
		InvokeAsync("QuickDefineTourTransport", new object[8] { ID, Mode, Name, VehiceNumber, Commission, EnteredDate, EnteredBy, IDNumber }, QuickDefineTourTransportOperationCompleted, RuntimeHelpers.GetObjectValue(userState));
	}

	private void OnQuickDefineTourTransportOperationCompleted(object arg)
	{
		if (QuickDefineTourTransportCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			QuickDefineTourTransportCompleted?.Invoke(this, new QuickDefineTourTransportCompletedEventArgs(e.Results, e.Error, e.Cancelled, RuntimeHelpers.GetObjectValue(e.UserState)));
		}
	}

	/// <remarks />
	[SoapDocumentMethod("http://www.lumensoft.biz/getDBName", RequestNamespace = "http://www.lumensoft.biz/", ResponseNamespace = "http://www.lumensoft.biz/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public string getDBName()
	{
		object[] array = Invoke("getDBName", new object[0]);
		return Conversions.ToString(array[0]);
	}

	public void getDBNameAsync()
	{
		getDBNameAsync(null);
	}

	/// <remarks />
	public void getDBNameAsync(object userState)
	{
		if (getDBNameOperationCompleted == null)
		{
			getDBNameOperationCompleted = OngetDBNameOperationCompleted;
		}
		InvokeAsync("getDBName", new object[0], getDBNameOperationCompleted, RuntimeHelpers.GetObjectValue(userState));
	}

	private void OngetDBNameOperationCompleted(object arg)
	{
		if (getDBNameCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			getDBNameCompleted?.Invoke(this, new getDBNameCompletedEventArgs(e.Results, e.Error, e.Cancelled, RuntimeHelpers.GetObjectValue(e.UserState)));
		}
	}

	[SoapDocumentMethod("http://www.lumensoft.biz/getCustomerCreditLimit", RequestNamespace = "http://www.lumensoft.biz/", ResponseNamespace = "http://www.lumensoft.biz/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public long getCustomerCreditLimit(int MemberID, int ShopID)
	{
		object[] array = Invoke("getCustomerCreditLimit", new object[2] { MemberID, ShopID });
		return Conversions.ToLong(array[0]);
	}

	/// <remarks />
	public void getCustomerCreditLimitAsync(int MemberID, int ShopID)
	{
		getCustomerCreditLimitAsync(MemberID, ShopID, null);
	}

	public void getCustomerCreditLimitAsync(int MemberID, int ShopID, object userState)
	{
		if (getCustomerCreditLimitOperationCompleted == null)
		{
			getCustomerCreditLimitOperationCompleted = OngetCustomerCreditLimitOperationCompleted;
		}
		InvokeAsync("getCustomerCreditLimit", new object[2] { MemberID, ShopID }, getCustomerCreditLimitOperationCompleted, RuntimeHelpers.GetObjectValue(userState));
	}

	private void OngetCustomerCreditLimitOperationCompleted(object arg)
	{
		if (getCustomerCreditLimitCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			getCustomerCreditLimitCompleted?.Invoke(this, new getCustomerCreditLimitCompletedEventArgs(e.Results, e.Error, e.Cancelled, RuntimeHelpers.GetObjectValue(e.UserState)));
		}
	}

	/// <remarks />
	[SoapDocumentMethod("http://www.lumensoft.biz/IsValidateForSaveTags", RequestNamespace = "http://www.lumensoft.biz/", ResponseNamespace = "http://www.lumensoft.biz/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public bool IsValidateForSaveTags(RFIDMappingDetail[] RFIDMappingDetails)
	{
		object[] array = Invoke("IsValidateForSaveTags", new object[1] { RFIDMappingDetails });
		return Conversions.ToBoolean(array[0]);
	}

	public void IsValidateForSaveTagsAsync(RFIDMappingDetail[] RFIDMappingDetails)
	{
		IsValidateForSaveTagsAsync(RFIDMappingDetails, null);
	}

	/// <remarks />
	public void IsValidateForSaveTagsAsync(RFIDMappingDetail[] RFIDMappingDetails, object userState)
	{
		if (IsValidateForSaveTagsOperationCompleted == null)
		{
			IsValidateForSaveTagsOperationCompleted = OnIsValidateForSaveTagsOperationCompleted;
		}
		InvokeAsync("IsValidateForSaveTags", new object[1] { RFIDMappingDetails }, IsValidateForSaveTagsOperationCompleted, RuntimeHelpers.GetObjectValue(userState));
	}

	private void OnIsValidateForSaveTagsOperationCompleted(object arg)
	{
		if (IsValidateForSaveTagsCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			IsValidateForSaveTagsCompleted?.Invoke(this, new IsValidateForSaveTagsCompletedEventArgs(e.Results, e.Error, e.Cancelled, RuntimeHelpers.GetObjectValue(e.UserState)));
		}
	}

	[SoapDocumentMethod("http://www.lumensoft.biz/SaveMappedTags", RequestNamespace = "http://www.lumensoft.biz/", ResponseNamespace = "http://www.lumensoft.biz/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public bool SaveMappedTags(RFIDMappingDetail[] RFIDMappingDetails, string shopids, int ProductItemId, int ShopID, string ProductCode)
	{
		object[] array = Invoke("SaveMappedTags", new object[5] { RFIDMappingDetails, shopids, ProductItemId, ShopID, ProductCode });
		return Conversions.ToBoolean(array[0]);
	}

	/// <remarks />
	public void SaveMappedTagsAsync(RFIDMappingDetail[] RFIDMappingDetails, string shopids, int ProductItemId, int ShopID, string ProductCode)
	{
		SaveMappedTagsAsync(RFIDMappingDetails, shopids, ProductItemId, ShopID, ProductCode, null);
	}

	public void SaveMappedTagsAsync(RFIDMappingDetail[] RFIDMappingDetails, string shopids, int ProductItemId, int ShopID, string ProductCode, object userState)
	{
		if (SaveMappedTagsOperationCompleted == null)
		{
			SaveMappedTagsOperationCompleted = OnSaveMappedTagsOperationCompleted;
		}
		InvokeAsync("SaveMappedTags", new object[5] { RFIDMappingDetails, shopids, ProductItemId, ShopID, ProductCode }, SaveMappedTagsOperationCompleted, RuntimeHelpers.GetObjectValue(userState));
	}

	private void OnSaveMappedTagsOperationCompleted(object arg)
	{
		if (SaveMappedTagsCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			SaveMappedTagsCompleted?.Invoke(this, new SaveMappedTagsCompletedEventArgs(e.Results, e.Error, e.Cancelled, RuntimeHelpers.GetObjectValue(e.UserState)));
		}
	}

	/// <remarks />
	[SoapDocumentMethod("http://www.lumensoft.biz/AddCoupanDiscountByLoyaltyPoint", RequestNamespace = "http://www.lumensoft.biz/", ResponseNamespace = "http://www.lumensoft.biz/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public int AddCoupanDiscountByLoyaltyPoint(DiscountCouponsByPoints objDiscountCoupons)
	{
		object[] array = Invoke("AddCoupanDiscountByLoyaltyPoint", new object[1] { objDiscountCoupons });
		return Conversions.ToInteger(array[0]);
	}

	public void AddCoupanDiscountByLoyaltyPointAsync(DiscountCouponsByPoints objDiscountCoupons)
	{
		AddCoupanDiscountByLoyaltyPointAsync(objDiscountCoupons, null);
	}

	/// <remarks />
	public void AddCoupanDiscountByLoyaltyPointAsync(DiscountCouponsByPoints objDiscountCoupons, object userState)
	{
		if (AddCoupanDiscountByLoyaltyPointOperationCompleted == null)
		{
			AddCoupanDiscountByLoyaltyPointOperationCompleted = OnAddCoupanDiscountByLoyaltyPointOperationCompleted;
		}
		InvokeAsync("AddCoupanDiscountByLoyaltyPoint", new object[1] { objDiscountCoupons }, AddCoupanDiscountByLoyaltyPointOperationCompleted, RuntimeHelpers.GetObjectValue(userState));
	}

	private void OnAddCoupanDiscountByLoyaltyPointOperationCompleted(object arg)
	{
		if (AddCoupanDiscountByLoyaltyPointCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			AddCoupanDiscountByLoyaltyPointCompleted?.Invoke(this, new AddCoupanDiscountByLoyaltyPointCompletedEventArgs(e.Results, e.Error, e.Cancelled, RuntimeHelpers.GetObjectValue(e.UserState)));
		}
	}

	[SoapDocumentMethod("http://www.lumensoft.biz/GenerateGiftCardByLoyaltyPoint", RequestNamespace = "http://www.lumensoft.biz/", ResponseNamespace = "http://www.lumensoft.biz/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public string GenerateGiftCardByLoyaltyPoint(GiftCardGenerationService[] objCards)
	{
		object[] array = Invoke("GenerateGiftCardByLoyaltyPoint", new object[1] { objCards });
		return Conversions.ToString(array[0]);
	}

	/// <remarks />
	public void GenerateGiftCardByLoyaltyPointAsync(GiftCardGenerationService[] objCards)
	{
		GenerateGiftCardByLoyaltyPointAsync(objCards, null);
	}

	public void GenerateGiftCardByLoyaltyPointAsync(GiftCardGenerationService[] objCards, object userState)
	{
		if (GenerateGiftCardByLoyaltyPointOperationCompleted == null)
		{
			GenerateGiftCardByLoyaltyPointOperationCompleted = OnGenerateGiftCardByLoyaltyPointOperationCompleted;
		}
		InvokeAsync("GenerateGiftCardByLoyaltyPoint", new object[1] { objCards }, GenerateGiftCardByLoyaltyPointOperationCompleted, RuntimeHelpers.GetObjectValue(userState));
	}

	private void OnGenerateGiftCardByLoyaltyPointOperationCompleted(object arg)
	{
		if (GenerateGiftCardByLoyaltyPointCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			GenerateGiftCardByLoyaltyPointCompleted?.Invoke(this, new GenerateGiftCardByLoyaltyPointCompletedEventArgs(e.Results, e.Error, e.Cancelled, RuntimeHelpers.GetObjectValue(e.UserState)));
		}
	}

	/// <remarks />
	[SoapDocumentMethod("http://www.lumensoft.biz/SaleGiftCard", RequestNamespace = "http://www.lumensoft.biz/", ResponseNamespace = "http://www.lumensoft.biz/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public string SaleGiftCard(int CardID, int cardNo, decimal TopupAmt, decimal cash_amt, decimal Card_amt, int shopID, string POS_code, DataTable tenderDtl, string POSCode, int ExpDays)
	{
		object[] array = Invoke("SaleGiftCard", new object[10] { CardID, cardNo, TopupAmt, cash_amt, Card_amt, shopID, POS_code, tenderDtl, POSCode, ExpDays });
		return Conversions.ToString(array[0]);
	}

	public void SaleGiftCardAsync(int CardID, int cardNo, decimal TopupAmt, decimal cash_amt, decimal Card_amt, int shopID, string POS_code, DataTable tenderDtl, string POSCode, int ExpDays)
	{
		SaleGiftCardAsync(CardID, cardNo, TopupAmt, cash_amt, Card_amt, shopID, POS_code, tenderDtl, POSCode, ExpDays, null);
	}

	/// <remarks />
	public void SaleGiftCardAsync(int CardID, int cardNo, decimal TopupAmt, decimal cash_amt, decimal Card_amt, int shopID, string POS_code, DataTable tenderDtl, string POSCode, int ExpDays, object userState)
	{
		if (SaleGiftCardOperationCompleted == null)
		{
			SaleGiftCardOperationCompleted = OnSaleGiftCardOperationCompleted;
		}
		InvokeAsync("SaleGiftCard", new object[10] { CardID, cardNo, TopupAmt, cash_amt, Card_amt, shopID, POS_code, tenderDtl, POSCode, ExpDays }, SaleGiftCardOperationCompleted, RuntimeHelpers.GetObjectValue(userState));
	}

	private void OnSaleGiftCardOperationCompleted(object arg)
	{
		if (SaleGiftCardCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			SaleGiftCardCompleted?.Invoke(this, new SaleGiftCardCompletedEventArgs(e.Results, e.Error, e.Cancelled, RuntimeHelpers.GetObjectValue(e.UserState)));
		}
	}

	[SoapDocumentMethod("http://www.lumensoft.biz/NextGiftCardNo", RequestNamespace = "http://www.lumensoft.biz/", ResponseNamespace = "http://www.lumensoft.biz/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public int NextGiftCardNo(int ShopId)
	{
		object[] array = Invoke("NextGiftCardNo", new object[1] { ShopId });
		return Conversions.ToInteger(array[0]);
	}

	/// <remarks />
	public void NextGiftCardNoAsync(int ShopId)
	{
		NextGiftCardNoAsync(ShopId, null);
	}

	public void NextGiftCardNoAsync(int ShopId, object userState)
	{
		if (NextGiftCardNoOperationCompleted == null)
		{
			NextGiftCardNoOperationCompleted = OnNextGiftCardNoOperationCompleted;
		}
		InvokeAsync("NextGiftCardNo", new object[1] { ShopId }, NextGiftCardNoOperationCompleted, RuntimeHelpers.GetObjectValue(userState));
	}

	private void OnNextGiftCardNoOperationCompleted(object arg)
	{
		if (NextGiftCardNoCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			NextGiftCardNoCompleted?.Invoke(this, new NextGiftCardNoCompletedEventArgs(e.Results, e.Error, e.Cancelled, RuntimeHelpers.GetObjectValue(e.UserState)));
		}
	}

	[SoapDocumentMethod("http://www.lumensoft.biz/GetUnSoldGiftCard", RequestNamespace = "http://www.lumensoft.biz/", ResponseNamespace = "http://www.lumensoft.biz/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public DataTable GetUnSoldGiftCard()
	{
		object[] array = Invoke("GetUnSoldGiftCard", new object[0]);
		return (DataTable)array[0];
	}

	public void GetUnSoldGiftCardAsync()
	{
		GetUnSoldGiftCardAsync(null);
	}

	public void GetUnSoldGiftCardAsync(object userState)
	{
		if (GetUnSoldGiftCardOperationCompleted == null)
		{
			GetUnSoldGiftCardOperationCompleted = OnGetUnSoldGiftCardOperationCompleted;
		}
		InvokeAsync("GetUnSoldGiftCard", new object[0], GetUnSoldGiftCardOperationCompleted, RuntimeHelpers.GetObjectValue(userState));
	}

	private void OnGetUnSoldGiftCardOperationCompleted(object arg)
	{
		if (GetUnSoldGiftCardCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			GetUnSoldGiftCardCompleted?.Invoke(this, new GetUnSoldGiftCardCompletedEventArgs(e.Results, e.Error, e.Cancelled, RuntimeHelpers.GetObjectValue(e.UserState)));
		}
	}

	[SoapDocumentMethod("http://www.lumensoft.biz/SaleGiftCardMultiple", RequestNamespace = "http://www.lumensoft.biz/", ResponseNamespace = "http://www.lumensoft.biz/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public string SaleGiftCardMultiple(int CardID, int cardNo, decimal TopupAmt, decimal cash_amt, decimal Card_amt, int shopID, string POS_code, DataTable tenderDtl, string POSCode, int ExpDays, DataTable GiftCardRecords)
	{
		object[] array = Invoke("SaleGiftCardMultiple", new object[11]
		{
			CardID, cardNo, TopupAmt, cash_amt, Card_amt, shopID, POS_code, tenderDtl, POSCode, ExpDays,
			GiftCardRecords
		});
		return Conversions.ToString(array[0]);
	}

	public void SaleGiftCardMultipleAsync(int CardID, int cardNo, decimal TopupAmt, decimal cash_amt, decimal Card_amt, int shopID, string POS_code, DataTable tenderDtl, string POSCode, int ExpDays, DataTable GiftCardRecords)
	{
		SaleGiftCardMultipleAsync(CardID, cardNo, TopupAmt, cash_amt, Card_amt, shopID, POS_code, tenderDtl, POSCode, ExpDays, GiftCardRecords, null);
	}

	public void SaleGiftCardMultipleAsync(int CardID, int cardNo, decimal TopupAmt, decimal cash_amt, decimal Card_amt, int shopID, string POS_code, DataTable tenderDtl, string POSCode, int ExpDays, DataTable GiftCardRecords, object userState)
	{
		if (SaleGiftCardMultipleOperationCompleted == null)
		{
			SaleGiftCardMultipleOperationCompleted = OnSaleGiftCardMultipleOperationCompleted;
		}
		InvokeAsync("SaleGiftCardMultiple", new object[11]
		{
			CardID, cardNo, TopupAmt, cash_amt, Card_amt, shopID, POS_code, tenderDtl, POSCode, ExpDays,
			GiftCardRecords
		}, SaleGiftCardMultipleOperationCompleted, RuntimeHelpers.GetObjectValue(userState));
	}

	private void OnSaleGiftCardMultipleOperationCompleted(object arg)
	{
		if (SaleGiftCardMultipleCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			SaleGiftCardMultipleCompleted?.Invoke(this, new SaleGiftCardMultipleCompletedEventArgs(e.Results, e.Error, e.Cancelled, RuntimeHelpers.GetObjectValue(e.UserState)));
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
