using System.CodeDom.Compiler;
using System.ServiceModel;
using System.Threading.Tasks;

namespace DAL.MakGlobalService;

[GeneratedCode("System.ServiceModel", "4.0.0.0")]
[ServiceContract(ConfigurationName = "MakGlobalService.OutletsWSSoap")]
public interface OutletsWSSoap
{
	[OperationContract(Action = "http://tempuri.org/PointsEarning", ReplyAction = "*")]
	PointsEarningResponse PointsEarning(PointsEarningRequest request);

	[OperationContract(Action = "http://tempuri.org/PointsEarning", ReplyAction = "*")]
	Task<PointsEarningResponse> PointsEarningAsync(PointsEarningRequest request);

	[OperationContract(Action = "http://tempuri.org/PointsReversal", ReplyAction = "*")]
	PointsReversalResponse PointsReversal(PointsReversalRequest request);

	[OperationContract(Action = "http://tempuri.org/PointsReversal", ReplyAction = "*")]
	Task<PointsReversalResponse> PointsReversalAsync(PointsReversalRequest request);

	[OperationContract(Action = "http://tempuri.org/PointsBalanceInquiry", ReplyAction = "*")]
	PointsBalanceInquiryResponse PointsBalanceInquiry(PointsBalanceInquiryRequest request);

	[OperationContract(Action = "http://tempuri.org/PointsBalanceInquiry", ReplyAction = "*")]
	Task<PointsBalanceInquiryResponse> PointsBalanceInquiryAsync(PointsBalanceInquiryRequest request);

	[OperationContract(Action = "http://tempuri.org/CardValidation", ReplyAction = "*")]
	CardValidationResponse CardValidation(CardValidationRequest request);

	[OperationContract(Action = "http://tempuri.org/CardValidation", ReplyAction = "*")]
	Task<CardValidationResponse> CardValidationAsync(CardValidationRequest request);

	[OperationContract(Action = "http://tempuri.org/GetTransactionDetailsForVoid", ReplyAction = "*")]
	GetTransactionDetailsForVoidResponse GetTransactionDetailsForVoid(GetTransactionDetailsForVoidRequest request);

	[OperationContract(Action = "http://tempuri.org/GetTransactionDetailsForVoid", ReplyAction = "*")]
	Task<GetTransactionDetailsForVoidResponse> GetTransactionDetailsForVoidAsync(GetTransactionDetailsForVoidRequest request);

	[OperationContract(Action = "http://tempuri.org/PointsRedeemByorder", ReplyAction = "*")]
	PointsRedeemByorderResponse PointsRedeemByorder(PointsRedeemByorderRequest request);

	[OperationContract(Action = "http://tempuri.org/PointsRedeemByorder", ReplyAction = "*")]
	Task<PointsRedeemByorderResponse> PointsRedeemByorderAsync(PointsRedeemByorderRequest request);

	[OperationContract(Action = "http://tempuri.org/CancelPointsRedeemByorder", ReplyAction = "*")]
	CancelPointsRedeemByorderResponse CancelPointsRedeemByorder(CancelPointsRedeemByorderRequest request);

	[OperationContract(Action = "http://tempuri.org/CancelPointsRedeemByorder", ReplyAction = "*")]
	Task<CancelPointsRedeemByorderResponse> CancelPointsRedeemByorderAsync(CancelPointsRedeemByorderRequest request);

	[OperationContract(Action = "http://tempuri.org/PointsEarningByOrder", ReplyAction = "*")]
	PointsEarningByOrderResponse PointsEarningByOrder(PointsEarningByOrderRequest request);

	[OperationContract(Action = "http://tempuri.org/PointsEarningByOrder", ReplyAction = "*")]
	Task<PointsEarningByOrderResponse> PointsEarningByOrderAsync(PointsEarningByOrderRequest request);
}
