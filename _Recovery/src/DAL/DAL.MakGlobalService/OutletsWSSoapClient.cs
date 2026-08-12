using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.Threading.Tasks;
using Microsoft.VisualBasic.CompilerServices;

namespace DAL.MakGlobalService;

[DebuggerStepThrough]
[GeneratedCode("System.ServiceModel", "4.0.0.0")]
public class OutletsWSSoapClient : ClientBase<OutletsWSSoap>, OutletsWSSoap
{
	public OutletsWSSoapClient()
	{
	}

	public OutletsWSSoapClient(string endpointConfigurationName)
		: base(endpointConfigurationName)
	{
	}

	public OutletsWSSoapClient(string endpointConfigurationName, string remoteAddress)
		: base(endpointConfigurationName, remoteAddress)
	{
	}

	public OutletsWSSoapClient(string endpointConfigurationName, EndpointAddress remoteAddress)
		: base(endpointConfigurationName, remoteAddress)
	{
	}

	public OutletsWSSoapClient(Binding binding, EndpointAddress remoteAddress)
		: base(binding, remoteAddress)
	{
	}

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public PointsEarningResponse MakGlobalService_OutletsWSSoap_PointsEarning(PointsEarningRequest request)
	{
		return base.Channel.PointsEarning(request);
	}

	PointsEarningResponse OutletsWSSoap.PointsEarning(PointsEarningRequest request)
	{
		//ILSpy generated this explicit interface implementation from .override directive in MakGlobalService_OutletsWSSoap_PointsEarning
		return this.MakGlobalService_OutletsWSSoap_PointsEarning(request);
	}

	public PurchaseResponse PointsEarning(string ShopName, ref string ShopCode, string InvoiceNumber, string CustomerCardNumber, DateTime InvoiceDataTime, double TotalSalevalue, double PointsToRedeem, double TotalDiscountValue, TransactionProduct[] ListofProducts)
	{
		PointsEarningRequest pointsEarningRequest = new PointsEarningRequest();
		pointsEarningRequest.Body = new PointsEarningRequestBody();
		pointsEarningRequest.Body.ShopName = ShopName;
		pointsEarningRequest.Body.ShopCode = ShopCode;
		pointsEarningRequest.Body.InvoiceNumber = InvoiceNumber;
		pointsEarningRequest.Body.CustomerCardNumber = CustomerCardNumber;
		pointsEarningRequest.Body.InvoiceDataTime = InvoiceDataTime;
		pointsEarningRequest.Body.TotalSalevalue = TotalSalevalue;
		pointsEarningRequest.Body.PointsToRedeem = PointsToRedeem;
		pointsEarningRequest.Body.TotalDiscountValue = TotalDiscountValue;
		pointsEarningRequest.Body.ListofProducts = ListofProducts;
		PointsEarningResponse pointsEarningResponse = ((OutletsWSSoap)this).PointsEarning(pointsEarningRequest);
		ShopCode = pointsEarningResponse.Body.ShopCode;
		return pointsEarningResponse.Body.PointsEarningResult;
	}

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public Task<PointsEarningResponse> MakGlobalService_OutletsWSSoap_PointsEarningAsync(PointsEarningRequest request)
	{
		return base.Channel.PointsEarningAsync(request);
	}

	Task<PointsEarningResponse> OutletsWSSoap.PointsEarningAsync(PointsEarningRequest request)
	{
		//ILSpy generated this explicit interface implementation from .override directive in MakGlobalService_OutletsWSSoap_PointsEarningAsync
		return this.MakGlobalService_OutletsWSSoap_PointsEarningAsync(request);
	}

	public Task<PointsEarningResponse> PointsEarningAsync(string ShopName, string ShopCode, string InvoiceNumber, string CustomerCardNumber, DateTime InvoiceDataTime, double TotalSalevalue, double PointsToRedeem, double TotalDiscountValue, TransactionProduct[] ListofProducts)
	{
		PointsEarningRequest pointsEarningRequest = new PointsEarningRequest();
		pointsEarningRequest.Body = new PointsEarningRequestBody();
		pointsEarningRequest.Body.ShopName = ShopName;
		pointsEarningRequest.Body.ShopCode = ShopCode;
		pointsEarningRequest.Body.InvoiceNumber = InvoiceNumber;
		pointsEarningRequest.Body.CustomerCardNumber = CustomerCardNumber;
		pointsEarningRequest.Body.InvoiceDataTime = InvoiceDataTime;
		pointsEarningRequest.Body.TotalSalevalue = TotalSalevalue;
		pointsEarningRequest.Body.PointsToRedeem = PointsToRedeem;
		pointsEarningRequest.Body.TotalDiscountValue = TotalDiscountValue;
		pointsEarningRequest.Body.ListofProducts = ListofProducts;
		return ((OutletsWSSoap)this).PointsEarningAsync(pointsEarningRequest);
	}

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public PointsReversalResponse MakGlobalService_OutletsWSSoap_PointsReversal(PointsReversalRequest request)
	{
		return base.Channel.PointsReversal(request);
	}

	PointsReversalResponse OutletsWSSoap.PointsReversal(PointsReversalRequest request)
	{
		//ILSpy generated this explicit interface implementation from .override directive in MakGlobalService_OutletsWSSoap_PointsReversal
		return this.MakGlobalService_OutletsWSSoap_PointsReversal(request);
	}

	public PurchaseReversalResponse PointsReversal(string ShopName, ref string ShopCode, string OriginalInvoiceNumber, string InvoiceNumber, string CustomerCardNumber, DateTime InvoiceDataTime, double TotalSalevalue, double PointsRedeemed, double TotalDiscountValue, TransactionProduct[] ListofProducts)
	{
		PointsReversalRequest pointsReversalRequest = new PointsReversalRequest();
		pointsReversalRequest.Body = new PointsReversalRequestBody();
		pointsReversalRequest.Body.ShopName = ShopName;
		pointsReversalRequest.Body.ShopCode = ShopCode;
		pointsReversalRequest.Body.OriginalInvoiceNumber = OriginalInvoiceNumber;
		pointsReversalRequest.Body.InvoiceNumber = InvoiceNumber;
		pointsReversalRequest.Body.CustomerCardNumber = CustomerCardNumber;
		pointsReversalRequest.Body.InvoiceDataTime = InvoiceDataTime;
		pointsReversalRequest.Body.TotalSalevalue = TotalSalevalue;
		pointsReversalRequest.Body.PointsRedeemed = PointsRedeemed;
		pointsReversalRequest.Body.TotalDiscountValue = TotalDiscountValue;
		pointsReversalRequest.Body.ListofProducts = ListofProducts;
		PointsReversalResponse pointsReversalResponse = ((OutletsWSSoap)this).PointsReversal(pointsReversalRequest);
		ShopCode = pointsReversalResponse.Body.ShopCode;
		return pointsReversalResponse.Body.PointsReversalResult;
	}

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public Task<PointsReversalResponse> MakGlobalService_OutletsWSSoap_PointsReversalAsync(PointsReversalRequest request)
	{
		return base.Channel.PointsReversalAsync(request);
	}

	Task<PointsReversalResponse> OutletsWSSoap.PointsReversalAsync(PointsReversalRequest request)
	{
		//ILSpy generated this explicit interface implementation from .override directive in MakGlobalService_OutletsWSSoap_PointsReversalAsync
		return this.MakGlobalService_OutletsWSSoap_PointsReversalAsync(request);
	}

	public Task<PointsReversalResponse> PointsReversalAsync(string ShopName, string ShopCode, string OriginalInvoiceNumber, string InvoiceNumber, string CustomerCardNumber, DateTime InvoiceDataTime, double TotalSalevalue, double PointsRedeemed, double TotalDiscountValue, TransactionProduct[] ListofProducts)
	{
		PointsReversalRequest pointsReversalRequest = new PointsReversalRequest();
		pointsReversalRequest.Body = new PointsReversalRequestBody();
		pointsReversalRequest.Body.ShopName = ShopName;
		pointsReversalRequest.Body.ShopCode = ShopCode;
		pointsReversalRequest.Body.OriginalInvoiceNumber = OriginalInvoiceNumber;
		pointsReversalRequest.Body.InvoiceNumber = InvoiceNumber;
		pointsReversalRequest.Body.CustomerCardNumber = CustomerCardNumber;
		pointsReversalRequest.Body.InvoiceDataTime = InvoiceDataTime;
		pointsReversalRequest.Body.TotalSalevalue = TotalSalevalue;
		pointsReversalRequest.Body.PointsRedeemed = PointsRedeemed;
		pointsReversalRequest.Body.TotalDiscountValue = TotalDiscountValue;
		pointsReversalRequest.Body.ListofProducts = ListofProducts;
		return ((OutletsWSSoap)this).PointsReversalAsync(pointsReversalRequest);
	}

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public PointsBalanceInquiryResponse MakGlobalService_OutletsWSSoap_PointsBalanceInquiry(PointsBalanceInquiryRequest request)
	{
		return base.Channel.PointsBalanceInquiry(request);
	}

	PointsBalanceInquiryResponse OutletsWSSoap.PointsBalanceInquiry(PointsBalanceInquiryRequest request)
	{
		//ILSpy generated this explicit interface implementation from .override directive in MakGlobalService_OutletsWSSoap_PointsBalanceInquiry
		return this.MakGlobalService_OutletsWSSoap_PointsBalanceInquiry(request);
	}

	public PointBalanceResponse PointsBalanceInquiry(string CardNumber)
	{
		PointsBalanceInquiryRequest pointsBalanceInquiryRequest = new PointsBalanceInquiryRequest();
		pointsBalanceInquiryRequest.Body = new PointsBalanceInquiryRequestBody();
		pointsBalanceInquiryRequest.Body.CardNumber = CardNumber;
		PointsBalanceInquiryResponse pointsBalanceInquiryResponse = ((OutletsWSSoap)this).PointsBalanceInquiry(pointsBalanceInquiryRequest);
		return pointsBalanceInquiryResponse.Body.PointsBalanceInquiryResult;
	}

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public Task<PointsBalanceInquiryResponse> MakGlobalService_OutletsWSSoap_PointsBalanceInquiryAsync(PointsBalanceInquiryRequest request)
	{
		return base.Channel.PointsBalanceInquiryAsync(request);
	}

	Task<PointsBalanceInquiryResponse> OutletsWSSoap.PointsBalanceInquiryAsync(PointsBalanceInquiryRequest request)
	{
		//ILSpy generated this explicit interface implementation from .override directive in MakGlobalService_OutletsWSSoap_PointsBalanceInquiryAsync
		return this.MakGlobalService_OutletsWSSoap_PointsBalanceInquiryAsync(request);
	}

	public Task<PointsBalanceInquiryResponse> PointsBalanceInquiryAsync(string CardNumber)
	{
		PointsBalanceInquiryRequest pointsBalanceInquiryRequest = new PointsBalanceInquiryRequest();
		pointsBalanceInquiryRequest.Body = new PointsBalanceInquiryRequestBody();
		pointsBalanceInquiryRequest.Body.CardNumber = CardNumber;
		return ((OutletsWSSoap)this).PointsBalanceInquiryAsync(pointsBalanceInquiryRequest);
	}

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public CardValidationResponse MakGlobalService_OutletsWSSoap_CardValidation(CardValidationRequest request)
	{
		return base.Channel.CardValidation(request);
	}

	CardValidationResponse OutletsWSSoap.CardValidation(CardValidationRequest request)
	{
		//ILSpy generated this explicit interface implementation from .override directive in MakGlobalService_OutletsWSSoap_CardValidation
		return this.MakGlobalService_OutletsWSSoap_CardValidation(request);
	}

	public Card_ValidationResponse CardValidation(string CardNumber)
	{
		CardValidationRequest cardValidationRequest = new CardValidationRequest();
		cardValidationRequest.Body = new CardValidationRequestBody();
		cardValidationRequest.Body.CardNumber = CardNumber;
		CardValidationResponse cardValidationResponse = ((OutletsWSSoap)this).CardValidation(cardValidationRequest);
		return cardValidationResponse.Body.CardValidationResult;
	}

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public Task<CardValidationResponse> MakGlobalService_OutletsWSSoap_CardValidationAsync(CardValidationRequest request)
	{
		return base.Channel.CardValidationAsync(request);
	}

	Task<CardValidationResponse> OutletsWSSoap.CardValidationAsync(CardValidationRequest request)
	{
		//ILSpy generated this explicit interface implementation from .override directive in MakGlobalService_OutletsWSSoap_CardValidationAsync
		return this.MakGlobalService_OutletsWSSoap_CardValidationAsync(request);
	}

	public Task<CardValidationResponse> CardValidationAsync(string CardNumber)
	{
		CardValidationRequest cardValidationRequest = new CardValidationRequest();
		cardValidationRequest.Body = new CardValidationRequestBody();
		cardValidationRequest.Body.CardNumber = CardNumber;
		return ((OutletsWSSoap)this).CardValidationAsync(cardValidationRequest);
	}

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public GetTransactionDetailsForVoidResponse MakGlobalService_OutletsWSSoap_GetTransactionDetailsForVoid(GetTransactionDetailsForVoidRequest request)
	{
		return base.Channel.GetTransactionDetailsForVoid(request);
	}

	GetTransactionDetailsForVoidResponse OutletsWSSoap.GetTransactionDetailsForVoid(GetTransactionDetailsForVoidRequest request)
	{
		//ILSpy generated this explicit interface implementation from .override directive in MakGlobalService_OutletsWSSoap_GetTransactionDetailsForVoid
		return this.MakGlobalService_OutletsWSSoap_GetTransactionDetailsForVoid(request);
	}

	public TransactionDataForVoid GetTransactionDetailsForVoid(string ShopCode, string InvoiceNumber)
	{
		GetTransactionDetailsForVoidRequest getTransactionDetailsForVoidRequest = new GetTransactionDetailsForVoidRequest();
		getTransactionDetailsForVoidRequest.Body = new GetTransactionDetailsForVoidRequestBody();
		getTransactionDetailsForVoidRequest.Body.ShopCode = ShopCode;
		getTransactionDetailsForVoidRequest.Body.InvoiceNumber = InvoiceNumber;
		GetTransactionDetailsForVoidResponse transactionDetailsForVoid = ((OutletsWSSoap)this).GetTransactionDetailsForVoid(getTransactionDetailsForVoidRequest);
		return transactionDetailsForVoid.Body.GetTransactionDetailsForVoidResult;
	}

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public Task<GetTransactionDetailsForVoidResponse> MakGlobalService_OutletsWSSoap_GetTransactionDetailsForVoidAsync(GetTransactionDetailsForVoidRequest request)
	{
		return base.Channel.GetTransactionDetailsForVoidAsync(request);
	}

	Task<GetTransactionDetailsForVoidResponse> OutletsWSSoap.GetTransactionDetailsForVoidAsync(GetTransactionDetailsForVoidRequest request)
	{
		//ILSpy generated this explicit interface implementation from .override directive in MakGlobalService_OutletsWSSoap_GetTransactionDetailsForVoidAsync
		return this.MakGlobalService_OutletsWSSoap_GetTransactionDetailsForVoidAsync(request);
	}

	public Task<GetTransactionDetailsForVoidResponse> GetTransactionDetailsForVoidAsync(string ShopCode, string InvoiceNumber)
	{
		GetTransactionDetailsForVoidRequest getTransactionDetailsForVoidRequest = new GetTransactionDetailsForVoidRequest();
		getTransactionDetailsForVoidRequest.Body = new GetTransactionDetailsForVoidRequestBody();
		getTransactionDetailsForVoidRequest.Body.ShopCode = ShopCode;
		getTransactionDetailsForVoidRequest.Body.InvoiceNumber = InvoiceNumber;
		return ((OutletsWSSoap)this).GetTransactionDetailsForVoidAsync(getTransactionDetailsForVoidRequest);
	}

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public PointsRedeemByorderResponse MakGlobalService_OutletsWSSoap_PointsRedeemByorder(PointsRedeemByorderRequest request)
	{
		return base.Channel.PointsRedeemByorder(request);
	}

	PointsRedeemByorderResponse OutletsWSSoap.PointsRedeemByorder(PointsRedeemByorderRequest request)
	{
		//ILSpy generated this explicit interface implementation from .override directive in MakGlobalService_OutletsWSSoap_PointsRedeemByorder
		return this.MakGlobalService_OutletsWSSoap_PointsRedeemByorder(request);
	}

	public redemptionResponse PointsRedeemByorder(string ShopName, ref string ShopCode, string OrderNumber, string CustomerCardNumber, DateTime OrderDataTime, double PointsToRedeem)
	{
		PointsRedeemByorderRequest pointsRedeemByorderRequest = new PointsRedeemByorderRequest();
		pointsRedeemByorderRequest.Body = new PointsRedeemByorderRequestBody();
		pointsRedeemByorderRequest.Body.ShopName = ShopName;
		pointsRedeemByorderRequest.Body.ShopCode = ShopCode;
		pointsRedeemByorderRequest.Body.OrderNumber = OrderNumber;
		pointsRedeemByorderRequest.Body.CustomerCardNumber = CustomerCardNumber;
		pointsRedeemByorderRequest.Body.OrderDataTime = OrderDataTime;
		pointsRedeemByorderRequest.Body.PointsToRedeem = PointsToRedeem;
		PointsRedeemByorderResponse pointsRedeemByorderResponse = ((OutletsWSSoap)this).PointsRedeemByorder(pointsRedeemByorderRequest);
		ShopCode = pointsRedeemByorderResponse.Body.ShopCode;
		return pointsRedeemByorderResponse.Body.PointsRedeemByorderResult;
	}

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public Task<PointsRedeemByorderResponse> MakGlobalService_OutletsWSSoap_PointsRedeemByorderAsync(PointsRedeemByorderRequest request)
	{
		return base.Channel.PointsRedeemByorderAsync(request);
	}

	Task<PointsRedeemByorderResponse> OutletsWSSoap.PointsRedeemByorderAsync(PointsRedeemByorderRequest request)
	{
		//ILSpy generated this explicit interface implementation from .override directive in MakGlobalService_OutletsWSSoap_PointsRedeemByorderAsync
		return this.MakGlobalService_OutletsWSSoap_PointsRedeemByorderAsync(request);
	}

	public Task<PointsRedeemByorderResponse> PointsRedeemByorderAsync(string ShopName, string ShopCode, string OrderNumber, string CustomerCardNumber, DateTime OrderDataTime, double PointsToRedeem)
	{
		PointsRedeemByorderRequest pointsRedeemByorderRequest = new PointsRedeemByorderRequest();
		pointsRedeemByorderRequest.Body = new PointsRedeemByorderRequestBody();
		pointsRedeemByorderRequest.Body.ShopName = ShopName;
		pointsRedeemByorderRequest.Body.ShopCode = ShopCode;
		pointsRedeemByorderRequest.Body.OrderNumber = OrderNumber;
		pointsRedeemByorderRequest.Body.CustomerCardNumber = CustomerCardNumber;
		pointsRedeemByorderRequest.Body.OrderDataTime = OrderDataTime;
		pointsRedeemByorderRequest.Body.PointsToRedeem = PointsToRedeem;
		return ((OutletsWSSoap)this).PointsRedeemByorderAsync(pointsRedeemByorderRequest);
	}

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public CancelPointsRedeemByorderResponse MakGlobalService_OutletsWSSoap_CancelPointsRedeemByorder(CancelPointsRedeemByorderRequest request)
	{
		return base.Channel.CancelPointsRedeemByorder(request);
	}

	CancelPointsRedeemByorderResponse OutletsWSSoap.CancelPointsRedeemByorder(CancelPointsRedeemByorderRequest request)
	{
		//ILSpy generated this explicit interface implementation from .override directive in MakGlobalService_OutletsWSSoap_CancelPointsRedeemByorder
		return this.MakGlobalService_OutletsWSSoap_CancelPointsRedeemByorder(request);
	}

	public redemptionResponse CancelPointsRedeemByorder(string ShopName, ref string ShopCode, string OrderNumber, string CustomerCardNumber)
	{
		CancelPointsRedeemByorderRequest cancelPointsRedeemByorderRequest = new CancelPointsRedeemByorderRequest();
		cancelPointsRedeemByorderRequest.Body = new CancelPointsRedeemByorderRequestBody();
		cancelPointsRedeemByorderRequest.Body.ShopName = ShopName;
		cancelPointsRedeemByorderRequest.Body.ShopCode = ShopCode;
		cancelPointsRedeemByorderRequest.Body.OrderNumber = OrderNumber;
		cancelPointsRedeemByorderRequest.Body.CustomerCardNumber = CustomerCardNumber;
		CancelPointsRedeemByorderResponse cancelPointsRedeemByorderResponse = ((OutletsWSSoap)this).CancelPointsRedeemByorder(cancelPointsRedeemByorderRequest);
		ShopCode = cancelPointsRedeemByorderResponse.Body.ShopCode;
		return cancelPointsRedeemByorderResponse.Body.CancelPointsRedeemByorderResult;
	}

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public Task<CancelPointsRedeemByorderResponse> MakGlobalService_OutletsWSSoap_CancelPointsRedeemByorderAsync(CancelPointsRedeemByorderRequest request)
	{
		return base.Channel.CancelPointsRedeemByorderAsync(request);
	}

	Task<CancelPointsRedeemByorderResponse> OutletsWSSoap.CancelPointsRedeemByorderAsync(CancelPointsRedeemByorderRequest request)
	{
		//ILSpy generated this explicit interface implementation from .override directive in MakGlobalService_OutletsWSSoap_CancelPointsRedeemByorderAsync
		return this.MakGlobalService_OutletsWSSoap_CancelPointsRedeemByorderAsync(request);
	}

	public Task<CancelPointsRedeemByorderResponse> CancelPointsRedeemByorderAsync(string ShopName, string ShopCode, string OrderNumber, string CustomerCardNumber)
	{
		CancelPointsRedeemByorderRequest cancelPointsRedeemByorderRequest = new CancelPointsRedeemByorderRequest();
		cancelPointsRedeemByorderRequest.Body = new CancelPointsRedeemByorderRequestBody();
		cancelPointsRedeemByorderRequest.Body.ShopName = ShopName;
		cancelPointsRedeemByorderRequest.Body.ShopCode = ShopCode;
		cancelPointsRedeemByorderRequest.Body.OrderNumber = OrderNumber;
		cancelPointsRedeemByorderRequest.Body.CustomerCardNumber = CustomerCardNumber;
		return ((OutletsWSSoap)this).CancelPointsRedeemByorderAsync(cancelPointsRedeemByorderRequest);
	}

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public PointsEarningByOrderResponse MakGlobalService_OutletsWSSoap_PointsEarningByOrder(PointsEarningByOrderRequest request)
	{
		return base.Channel.PointsEarningByOrder(request);
	}

	PointsEarningByOrderResponse OutletsWSSoap.PointsEarningByOrder(PointsEarningByOrderRequest request)
	{
		//ILSpy generated this explicit interface implementation from .override directive in MakGlobalService_OutletsWSSoap_PointsEarningByOrder
		return this.MakGlobalService_OutletsWSSoap_PointsEarningByOrder(request);
	}

	public PurchaseResponse PointsEarningByOrder(string ShopName, ref string ShopCode, string InvoiceNumber, string CustomerCardNumber, DateTime InvoiceDataTime, double TotalSalevalue, double TotalDiscountValue, string Ordernumber, TransactionProduct[] ListofProducts)
	{
		PointsEarningByOrderRequest pointsEarningByOrderRequest = new PointsEarningByOrderRequest();
		pointsEarningByOrderRequest.Body = new PointsEarningByOrderRequestBody();
		pointsEarningByOrderRequest.Body.ShopName = ShopName;
		pointsEarningByOrderRequest.Body.ShopCode = ShopCode;
		pointsEarningByOrderRequest.Body.InvoiceNumber = InvoiceNumber;
		pointsEarningByOrderRequest.Body.CustomerCardNumber = CustomerCardNumber;
		pointsEarningByOrderRequest.Body.InvoiceDataTime = InvoiceDataTime;
		pointsEarningByOrderRequest.Body.TotalSalevalue = TotalSalevalue;
		pointsEarningByOrderRequest.Body.TotalDiscountValue = TotalDiscountValue;
		pointsEarningByOrderRequest.Body.Ordernumber = Ordernumber;
		pointsEarningByOrderRequest.Body.ListofProducts = ListofProducts;
		PointsEarningByOrderResponse pointsEarningByOrderResponse = ((OutletsWSSoap)this).PointsEarningByOrder(pointsEarningByOrderRequest);
		ShopCode = pointsEarningByOrderResponse.Body.ShopCode;
		return pointsEarningByOrderResponse.Body.PointsEarningByOrderResult;
	}

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public Task<PointsEarningByOrderResponse> MakGlobalService_OutletsWSSoap_PointsEarningByOrderAsync(PointsEarningByOrderRequest request)
	{
		return base.Channel.PointsEarningByOrderAsync(request);
	}

	Task<PointsEarningByOrderResponse> OutletsWSSoap.PointsEarningByOrderAsync(PointsEarningByOrderRequest request)
	{
		//ILSpy generated this explicit interface implementation from .override directive in MakGlobalService_OutletsWSSoap_PointsEarningByOrderAsync
		return this.MakGlobalService_OutletsWSSoap_PointsEarningByOrderAsync(request);
	}

	public Task<PointsEarningByOrderResponse> PointsEarningByOrderAsync(string ShopName, string ShopCode, string InvoiceNumber, string CustomerCardNumber, DateTime InvoiceDataTime, double TotalSalevalue, double TotalDiscountValue, string Ordernumber, TransactionProduct[] ListofProducts)
	{
		PointsEarningByOrderRequest pointsEarningByOrderRequest = new PointsEarningByOrderRequest();
		pointsEarningByOrderRequest.Body = new PointsEarningByOrderRequestBody();
		pointsEarningByOrderRequest.Body.ShopName = ShopName;
		pointsEarningByOrderRequest.Body.ShopCode = ShopCode;
		pointsEarningByOrderRequest.Body.InvoiceNumber = InvoiceNumber;
		pointsEarningByOrderRequest.Body.CustomerCardNumber = CustomerCardNumber;
		pointsEarningByOrderRequest.Body.InvoiceDataTime = InvoiceDataTime;
		pointsEarningByOrderRequest.Body.TotalSalevalue = TotalSalevalue;
		pointsEarningByOrderRequest.Body.TotalDiscountValue = TotalDiscountValue;
		pointsEarningByOrderRequest.Body.Ordernumber = Ordernumber;
		pointsEarningByOrderRequest.Body.ListofProducts = ListofProducts;
		return ((OutletsWSSoap)this).PointsEarningByOrderAsync(pointsEarningByOrderRequest);
	}
}
