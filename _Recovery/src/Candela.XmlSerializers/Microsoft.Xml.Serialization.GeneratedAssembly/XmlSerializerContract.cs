using System;
using System.Collections;
using System.Xml.Serialization;
using Candela.HOWebService;
using Candela.OLoad;
using Candela.Online_Activation;

namespace Microsoft.Xml.Serialization.GeneratedAssembly;

public class XmlSerializerContract : XmlSerializerImplementation
{
	private Hashtable readMethods;

	private Hashtable writeMethods;

	private Hashtable typedSerializers;

	public override XmlSerializationReader Reader => new XmlSerializationReader1();

	public override XmlSerializationWriter Writer => new XmlSerializationWriter1();

	public override Hashtable ReadMethods
	{
		get
		{
			if (readMethods == null)
			{
				Hashtable hashtable = new Hashtable();
				hashtable["Candela.HOWebService.Service:Int32 QuickDefineTourGuide(Int32, Int32, System.String, System.String, System.String, System.String, Int32, System.String, Boolean, System.DateTime, Int32, Int32, System.String):Response"] = "Read54_QuickDefineTourGuideResponse";
				hashtable["Candela.HOWebService.Service:Int32 QuickDefineTourGuide(Int32, Int32, System.String, System.String, System.String, System.String, Int32, System.String, Boolean, System.DateTime, Int32, Int32, System.String):OutHeaders"] = "Read55_Item";
				hashtable["Candela.HOWebService.Service:Int32 QuickDefineTourBusDriver(Int32, Int32, System.String, System.String, System.String, System.String, Int32, System.String, Boolean, System.DateTime, Int32, Int32, System.String):Response"] = "Read56_Item";
				hashtable["Candela.HOWebService.Service:Int32 QuickDefineTourBusDriver(Int32, Int32, System.String, System.String, System.String, System.String, Int32, System.String, Boolean, System.DateTime, Int32, Int32, System.String):OutHeaders"] = "Read57_Item";
				hashtable["Candela.HOWebService.Service:Int32 QuickDefineTourTransport(Int32, Int32, System.String, System.String, Int32, System.DateTime, Int32, System.String):Response"] = "Read58_Item";
				hashtable["Candela.HOWebService.Service:Int32 QuickDefineTourTransport(Int32, Int32, System.String, System.String, Int32, System.DateTime, Int32, System.String):OutHeaders"] = "Read59_Item";
				hashtable["Candela.HOWebService.Service:System.String getDBName():Response"] = "Read60_getDBNameResponse";
				hashtable["Candela.HOWebService.Service:System.String getDBName():OutHeaders"] = "Read61_getDBNameResponseOutHeaders";
				hashtable["Candela.HOWebService.Service:Int64 getCustomerCreditLimit(Int32, Int32):Response"] = "Read62_getCustomerCreditLimitResponse";
				hashtable["Candela.HOWebService.Service:Int64 getCustomerCreditLimit(Int32, Int32):OutHeaders"] = "Read63_Item";
				hashtable["Candela.HOWebService.Service:Boolean IsValidateForSaveTags(Candela.HOWebService.RFIDMappingDetail[]):Response"] = "Read64_IsValidateForSaveTagsResponse";
				hashtable["Candela.HOWebService.Service:Boolean IsValidateForSaveTags(Candela.HOWebService.RFIDMappingDetail[]):OutHeaders"] = "Read65_Item";
				hashtable["Candela.HOWebService.Service:Boolean SaveMappedTags(Candela.HOWebService.RFIDMappingDetail[], System.String, Int32, Int32, System.String):Response"] = "Read66_SaveMappedTagsResponse";
				hashtable["Candela.HOWebService.Service:Boolean SaveMappedTags(Candela.HOWebService.RFIDMappingDetail[], System.String, Int32, Int32, System.String):OutHeaders"] = "Read67_Item";
				hashtable["Candela.HOWebService.Service:Int32 AddCoupanDiscountByLoyaltyPoint(Candela.HOWebService.DiscountCouponsByPoints):Response"] = "Read68_Item";
				hashtable["Candela.HOWebService.Service:Int32 AddCoupanDiscountByLoyaltyPoint(Candela.HOWebService.DiscountCouponsByPoints):OutHeaders"] = "Read69_Item";
				hashtable["Candela.HOWebService.Service:System.String GenerateGiftCardByLoyaltyPoint(Candela.HOWebService.GiftCardGenerationService[]):Response"] = "Read70_Item";
				hashtable["Candela.HOWebService.Service:System.String GenerateGiftCardByLoyaltyPoint(Candela.HOWebService.GiftCardGenerationService[]):OutHeaders"] = "Read71_Item";
				hashtable["Candela.HOWebService.Service:System.String SaleGiftCard(Int32, Int32, System.Decimal, System.Decimal, System.Decimal, Int32, System.String, System.Data.DataTable, System.String, Int32):Response"] = "Read72_SaleGiftCardResponse";
				hashtable["Candela.HOWebService.Service:System.String SaleGiftCard(Int32, Int32, System.Decimal, System.Decimal, System.Decimal, Int32, System.String, System.Data.DataTable, System.String, Int32):OutHeaders"] = "Read73_SaleGiftCardResponseOutHeaders";
				hashtable["Candela.HOWebService.Service:Int32 NextGiftCardNo(Int32):Response"] = "Read74_NextGiftCardNoResponse";
				hashtable["Candela.HOWebService.Service:Int32 NextGiftCardNo(Int32):OutHeaders"] = "Read75_Item";
				hashtable["Candela.HOWebService.Service:Boolean CheckCouponStatus(System.String, Int32):Response"] = "Read76_CheckCouponStatusResponse";
				hashtable["Candela.HOWebService.Service:Boolean CheckCouponStatus(System.String, Int32):OutHeaders"] = "Read77_Item";
				hashtable["Candela.HOWebService.Service:Boolean InsertPointsRedemption(Candela.HOWebService.PointsRedemption):Response"] = "Read78_InsertPointsRedemptionResponse";
				hashtable["Candela.HOWebService.Service:Boolean InsertPointsRedemption(Candela.HOWebService.PointsRedemption):OutHeaders"] = "Read79_Item";
				hashtable["Candela.HOWebService.Service:System.String GetDataLogCount(Int32, Int64, Int32):Response"] = "Read80_GetDataLogCountResponse";
				hashtable["Candela.HOWebService.Service:System.String GetDataLogCount(Int32, Int64, Int32):OutHeaders"] = "Read81_Item";
				hashtable["Candela.HOWebService.Service:Int64 GetTableRecordCount(System.String, Int32):Response"] = "Read82_GetTableRecordCountResponse";
				hashtable["Candela.HOWebService.Service:Int64 GetTableRecordCount(System.String, Int32):OutHeaders"] = "Read83_Item";
				hashtable["Candela.HOWebService.Service:System.String GetCommaSepratedIds(Int32, System.String, System.String, Int32, Int32):Response"] = "Read84_GetCommaSepratedIdsResponse";
				hashtable["Candela.HOWebService.Service:System.String GetCommaSepratedIds(Int32, System.String, System.String, Int32, Int32):OutHeaders"] = "Read85_Item";
				hashtable["Candela.HOWebService.Service:System.Data.DataTable GetMissingRecords(System.String, System.String, System.String):Response"] = "Read86_GetMissingRecordsResponse";
				hashtable["Candela.HOWebService.Service:System.Data.DataTable GetMissingRecords(System.String, System.String, System.String):OutHeaders"] = "Read87_Item";
				hashtable["Candela.HOWebService.Service:Boolean IsValidateForMissingRecords(Int32, System.String):Response"] = "Read88_Item";
				hashtable["Candela.HOWebService.Service:Boolean IsValidateForMissingRecords(Int32, System.String):OutHeaders"] = "Read89_Item";
				hashtable["Candela.HOWebService.Service:System.String GetLicenseKey():Response"] = "Read90_GetLicenseKeyResponse";
				hashtable["Candela.HOWebService.Service:System.String GetLicenseKey():OutHeaders"] = "Read91_Item";
				hashtable["Candela.HOWebService.Service:System.String GetCompanyInfo():Response"] = "Read92_GetCompanyInfoResponse";
				hashtable["Candela.HOWebService.Service:System.String GetCompanyInfo():OutHeaders"] = "Read93_Item";
				hashtable["Candela.HOWebService.Service:System.String GetMaintenanceDate():Response"] = "Read94_GetMaintenanceDateResponse";
				hashtable["Candela.HOWebService.Service:System.String GetMaintenanceDate():OutHeaders"] = "Read95_Item";
				hashtable["Candela.HOWebService.Service:System.String GetSubscriptionDate():Response"] = "Read96_GetSubscriptionDateResponse";
				hashtable["Candela.HOWebService.Service:System.String GetSubscriptionDate():OutHeaders"] = "Read97_Item";
				hashtable["Candela.HOWebService.Service:Double GetGiftCardBlnc(Int32):Response"] = "Read98_GetGiftCardBlncResponse";
				hashtable["Candela.HOWebService.Service:Double GetGiftCardBlnc(Int32):OutHeaders"] = "Read99_Item";
				hashtable["Candela.HOWebService.Service:Boolean InsertGiftCardData(Int32, Int32, Int32, System.String, System.DateTime, System.Decimal, Int32):Response"] = "Read100_InsertGiftCardDataResponse";
				hashtable["Candela.HOWebService.Service:Boolean InsertGiftCardData(Int32, Int32, Int32, System.String, System.DateTime, System.Decimal, Int32):OutHeaders"] = "Read101_Item";
				hashtable["Candela.HOWebService.Service:System.String ConfirmWebOrder(System.String):Response"] = "Read102_ConfirmWebOrderResponse";
				hashtable["Candela.HOWebService.Service:System.String ConfirmWebOrder(System.String):OutHeaders"] = "Read103_Item";
				hashtable["Candela.HOWebService.Service:Boolean InsertGiftCardDataForRedemption(Candela.HOWebService.GftCardList[], Int32, System.String, System.DateTime, Int32):Response"] = "Read104_Item";
				hashtable["Candela.HOWebService.Service:Boolean InsertGiftCardDataForRedemption(Candela.HOWebService.GftCardList[], Int32, System.String, System.DateTime, Int32):OutHeaders"] = "Read105_Item";
				hashtable["Candela.HOWebService.Service:System.Data.DataTable GetCustomerPointsandPin(System.String, System.String):Response"] = "Read106_Item";
				hashtable["Candela.HOWebService.Service:System.Data.DataTable GetCustomerPointsandPin(System.String, System.String):OutHeaders"] = "Read107_Item";
				hashtable["Candela.HOWebService.Service:System.String UpdatePinCode(Int32, Int32, System.String, System.String, System.String, System.String, System.String, Boolean):Response"] = "Read108_UpdatePinCodeResponse";
				hashtable["Candela.HOWebService.Service:System.String UpdatePinCode(Int32, Int32, System.String, System.String, System.String, System.String, System.String, Boolean):OutHeaders"] = "Read109_Item";
				hashtable["Candela.HOWebService.Service:System.String GetPinCode(Int32, Int32):Response"] = "Read110_GetPinCodeResponse";
				hashtable["Candela.HOWebService.Service:System.String GetPinCode(Int32, Int32):OutHeaders"] = "Read111_GetPinCodeResponseOutHeaders";
				hashtable["Candela.HOWebService.Service:Boolean UpdateComment(Int32, Int32, System.String):Response"] = "Read112_UpdateCommentResponse";
				hashtable["Candela.HOWebService.Service:Boolean UpdateComment(Int32, Int32, System.String):OutHeaders"] = "Read113_Item";
				hashtable["Candela.HOWebService.Service:Int32 QuickDefineTourCompany(Int32, Int32, System.String, System.String, System.String, System.String, System.String, System.String, System.String, Int32, System.String, Boolean, System.DateTime, Int32):Response"] = "Read114_QuickDefineTourCompanyResponse";
				hashtable["Candela.HOWebService.Service:Int32 QuickDefineTourCompany(Int32, Int32, System.String, System.String, System.String, System.String, System.String, System.String, System.String, Int32, System.String, Boolean, System.DateTime, Int32):OutHeaders"] = "Read115_Item";
				hashtable["Candela.HOWebService.Service:Int32 QuickDefineTourLeader(Int32, Int32, System.String, System.String, System.String, System.String, Int32, System.String, Boolean, System.DateTime, Int32, Int32, System.String):Response"] = "Read116_QuickDefineTourLeaderResponse";
				hashtable["Candela.HOWebService.Service:Int32 QuickDefineTourLeader(Int32, Int32, System.String, System.String, System.String, System.String, Int32, System.String, Boolean, System.DateTime, Int32, Int32, System.String):OutHeaders"] = "Read117_Item";
				hashtable["Candela.HOWebService.Service:System.String HelloWorld():Response"] = "Read118_HelloWorldResponse";
				hashtable["Candela.HOWebService.Service:System.String HelloWorld():OutHeaders"] = "Read119_HelloWorldResponseOutHeaders";
				hashtable["Candela.HOWebService.Service:Int64 GetMaxTransferedID(Int32):Response"] = "Read120_GetMaxTransferedIDResponse";
				hashtable["Candela.HOWebService.Service:Int64 GetMaxTransferedID(Int32):OutHeaders"] = "Read121_Item";
				hashtable["Candela.HOWebService.Service:Double IsValidForReturn(Int32, Int32, Int32, Int32):Response"] = "Read122_IsValidForReturnResponse";
				hashtable["Candela.HOWebService.Service:Double IsValidForReturn(Int32, Int32, Int32, Int32):OutHeaders"] = "Read123_Item";
				hashtable["Candela.HOWebService.Service:System.Data.DataTable isValidPaymentMode(Int32, Int32):Response"] = "Read124_isValidPaymentModeResponse";
				hashtable["Candela.HOWebService.Service:System.Data.DataTable isValidPaymentMode(Int32, Int32):OutHeaders"] = "Read125_Item";
				hashtable["Candela.HOWebService.Service:System.Data.DataTable IsValidCustOnReturn(Int32, Int32):Response"] = "Read126_IsValidCustOnReturnResponse";
				hashtable["Candela.HOWebService.Service:System.Data.DataTable IsValidCustOnReturn(Int32, Int32):OutHeaders"] = "Read127_Item";
				hashtable["Candela.HOWebService.Service:Boolean IsValidInvoiceForReturn(Int32, Int32):Response"] = "Read128_Item";
				hashtable["Candela.HOWebService.Service:Boolean IsValidInvoiceForReturn(Int32, Int32):OutHeaders"] = "Read129_Item";
				hashtable["Candela.HOWebService.Service:System.String getCustomerAgainstInvoice(Int32, Int32):Response"] = "Read130_Item";
				hashtable["Candela.HOWebService.Service:System.String getCustomerAgainstInvoice(Int32, Int32):OutHeaders"] = "Read131_Item";
				hashtable["Candela.HOWebService.Service:System.Data.DataTable IsValidForReturn_WithDiscount(Int32, Int32, Int32, Int32):Response"] = "Read132_Item";
				hashtable["Candela.HOWebService.Service:System.Data.DataTable IsValidForReturn_WithDiscount(Int32, Int32, Int32, Int32):OutHeaders"] = "Read133_Item";
				hashtable["Candela.HOWebService.Service:System.Data.DataTable GetSaleItems_ItemLevel(Int32, Int32, Boolean, Boolean, Int32):Response"] = "Read134_GetSaleItems_ItemLevelResponse";
				hashtable["Candela.HOWebService.Service:System.Data.DataTable GetSaleItems_ItemLevel(Int32, Int32, Boolean, Boolean, Int32):OutHeaders"] = "Read135_Item";
				hashtable["Candela.HOWebService.Service:System.String GetServiceVersionHO():Response"] = "Read136_GetServiceVersionHOResponse";
				hashtable["Candela.HOWebService.Service:System.String GetServiceVersionHO():OutHeaders"] = "Read137_Item";
				hashtable["Candela.HOWebService.Service:Boolean TransferDataLog(Candela.HOWebService.DataLog[]):Response"] = "Read138_TransferDataLogResponse";
				hashtable["Candela.HOWebService.Service:Boolean TransferDataLog(Candela.HOWebService.DataLog[]):OutHeaders"] = "Read139_Item";
				hashtable["Candela.HOWebService.Service:Candela.HOWebService.DataLog[] FetchDataLog(Int32, Int64):Response"] = "Read140_FetchDataLogResponse";
				hashtable["Candela.HOWebService.Service:Candela.HOWebService.DataLog[] FetchDataLog(Int32, Int64):OutHeaders"] = "Read141_FetchDataLogResponseOutHeaders";
				hashtable["Candela.HOWebService.Service:Candela.HOWebService.DataLog[] FetchDataLog(Int32, Int64, Int32):Response"] = "Read142_WithBatchSizeResponse";
				hashtable["Candela.HOWebService.Service:Candela.HOWebService.DataLog[] FetchDataLog(Int32, Int64, Int32):OutHeaders"] = "Read143_Item";
				hashtable["Candela.HOWebService.Service:System.Data.DataTable SearchProducts(Int64, System.String):Response"] = "Read144_SearchSKUWiseResponse";
				hashtable["Candela.HOWebService.Service:System.Data.DataTable SearchProducts(Int64, System.String):OutHeaders"] = "Read145_Item";
				hashtable["Candela.HOWebService.Service:System.Data.DataTable SearchProducts(Int64, System.String, Int32):Response"] = "Read146_SearchByProductResponse";
				hashtable["Candela.HOWebService.Service:System.Data.DataTable SearchProducts(Int64, System.String, Int32):OutHeaders"] = "Read147_Item";
				hashtable["Candela.HOWebService.Service:System.Data.DataTable GetCustomerPoints(System.String):Response"] = "Read148_GetCustomerPointsResponse";
				hashtable["Candela.HOWebService.Service:System.Data.DataTable GetCustomerPoints(System.String):OutHeaders"] = "Read149_Item";
				hashtable["Candela.HOWebService.Service:System.Data.DataTable GetCustomerPoints(Int32, Int32):Response"] = "Read150_WithPointValueResponse";
				hashtable["Candela.HOWebService.Service:System.Data.DataTable GetCustomerPoints(Int32, Int32):OutHeaders"] = "Read151_Item";
				hashtable["Candela.OLoad.oneloadpartnterServiceWse:Candela.OLoad.MESSAGE_RESPONSE getDenomination(Candela.OLoad.MESSAGE_REQUEST):Response"] = "Read152_getDenominationResponse";
				hashtable["Candela.OLoad.oneloadpartnterServiceWse:Candela.OLoad.MESSAGE_RESPONSE getDenomination(Candela.OLoad.MESSAGE_REQUEST):OutHeaders"] = "Read153_Item";
				hashtable["Candela.OLoad.oneloadpartnterServiceWse:Candela.OLoad.MESSAGE_RESPONSE2 getServiceProvider(Candela.OLoad.MESSAGE_REQUEST1):Response"] = "Read154_getServiceProviderResponse";
				hashtable["Candela.OLoad.oneloadpartnterServiceWse:Candela.OLoad.MESSAGE_RESPONSE2 getServiceProvider(Candela.OLoad.MESSAGE_REQUEST1):OutHeaders"] = "Read155_Item";
				hashtable["Candela.OLoad.oneloadpartnterServiceWse:Candela.OLoad.MESSAGE_RESPONSE4 buyVoucher(Candela.OLoad.MESSAGE_REQUEST2):Response"] = "Read156_buyVoucherResponse";
				hashtable["Candela.OLoad.oneloadpartnterServiceWse:Candela.OLoad.MESSAGE_RESPONSE4 buyVoucher(Candela.OLoad.MESSAGE_REQUEST2):OutHeaders"] = "Read157_buyVoucherResponseOutHeaders";
				hashtable["Candela.OLoad.oneloadpartnterServiceWse:Candela.OLoad.MESSAGE_RESPONSE5 authenticate(Candela.OLoad.MESSAGE_REQUEST3):Response"] = "Read158_authenticateResponse";
				hashtable["Candela.OLoad.oneloadpartnterServiceWse:Candela.OLoad.MESSAGE_RESPONSE5 authenticate(Candela.OLoad.MESSAGE_REQUEST3):OutHeaders"] = "Read159_authenticateResponseOutHeaders";
				hashtable["Candela.OLoad.oneloadpartnterServiceWse:Candela.OLoad.MESSAGE_RESPONSE6 getBalance(Candela.OLoad.MESSAGE_REQUEST4):Response"] = "Read160_getBalanceResponse";
				hashtable["Candela.OLoad.oneloadpartnterServiceWse:Candela.OLoad.MESSAGE_RESPONSE6 getBalance(Candela.OLoad.MESSAGE_REQUEST4):OutHeaders"] = "Read161_getBalanceResponseOutHeaders";
				hashtable["Candela.OLoad.oneloadpartnterService:Candela.OLoad.MESSAGE_RESPONSE getDenomination(Candela.OLoad.MESSAGE_REQUEST):Response"] = "Read162_getDenominationResponse";
				hashtable["Candela.OLoad.oneloadpartnterService:Candela.OLoad.MESSAGE_RESPONSE getDenomination(Candela.OLoad.MESSAGE_REQUEST):OutHeaders"] = "Read163_Item";
				hashtable["Candela.OLoad.oneloadpartnterService:Candela.OLoad.MESSAGE_RESPONSE2 getServiceProvider(Candela.OLoad.MESSAGE_REQUEST1):Response"] = "Read164_getServiceProviderResponse";
				hashtable["Candela.OLoad.oneloadpartnterService:Candela.OLoad.MESSAGE_RESPONSE2 getServiceProvider(Candela.OLoad.MESSAGE_REQUEST1):OutHeaders"] = "Read165_Item";
				hashtable["Candela.OLoad.oneloadpartnterService:Candela.OLoad.MESSAGE_RESPONSE4 buyVoucher(Candela.OLoad.MESSAGE_REQUEST2):Response"] = "Read166_buyVoucherResponse";
				hashtable["Candela.OLoad.oneloadpartnterService:Candela.OLoad.MESSAGE_RESPONSE4 buyVoucher(Candela.OLoad.MESSAGE_REQUEST2):OutHeaders"] = "Read167_buyVoucherResponseOutHeaders";
				hashtable["Candela.OLoad.oneloadpartnterService:Candela.OLoad.MESSAGE_RESPONSE5 authenticate(Candela.OLoad.MESSAGE_REQUEST3):Response"] = "Read168_authenticateResponse";
				hashtable["Candela.OLoad.oneloadpartnterService:Candela.OLoad.MESSAGE_RESPONSE5 authenticate(Candela.OLoad.MESSAGE_REQUEST3):OutHeaders"] = "Read169_authenticateResponseOutHeaders";
				hashtable["Candela.OLoad.oneloadpartnterService:Candela.OLoad.MESSAGE_RESPONSE6 getBalance(Candela.OLoad.MESSAGE_REQUEST4):Response"] = "Read170_getBalanceResponse";
				hashtable["Candela.OLoad.oneloadpartnterService:Candela.OLoad.MESSAGE_RESPONSE6 getBalance(Candela.OLoad.MESSAGE_REQUEST4):OutHeaders"] = "Read171_getBalanceResponseOutHeaders";
				hashtable["Candela.Online_Activation.Testing_Service:System.String CandelaReleaseInfo(System.String):Response"] = "Read172_CandelaReleaseInfoResponse";
				hashtable["Candela.Online_Activation.Testing_Service:System.String CandelaReleaseInfo(System.String):OutHeaders"] = "Read173_Item";
				hashtable["Candela.Online_Activation.Testing_Service:System.String getCompanyName(System.String):Response"] = "Read174_getCompanyNameResponse";
				hashtable["Candela.Online_Activation.Testing_Service:System.String getCompanyName(System.String):OutHeaders"] = "Read175_Item";
				hashtable["Candela.Online_Activation.Testing_Service:System.String GetData(Int32, Boolean):Response"] = "Read176_GetDataResponse";
				hashtable["Candela.Online_Activation.Testing_Service:System.String GetData(Int32, Boolean):OutHeaders"] = "Read177_GetDataResponseOutHeaders";
				hashtable["Candela.Online_Activation.Testing_Service:Candela.Online_Activation.CompositeType GetDataUsingDataContract(Candela.Online_Activation.CompositeType):Response"] = "Read178_Item";
				hashtable["Candela.Online_Activation.Testing_Service:Candela.Online_Activation.CompositeType GetDataUsingDataContract(Candela.Online_Activation.CompositeType):OutHeaders"] = "Read179_Item";
				hashtable["Candela.Online_Activation.Testing_Service:Candela.Online_Activation.MySqlConnection EstablishDBConnection():Response"] = "Read180_EstablishDBConnectionResponse";
				hashtable["Candela.Online_Activation.Testing_Service:Candela.Online_Activation.MySqlConnection EstablishDBConnection():OutHeaders"] = "Read181_Item";
				hashtable["Candela.Online_Activation.Testing_Service:System.String getKeyData_old(System.String):Response"] = "Read182_getKeyData_oldResponse";
				hashtable["Candela.Online_Activation.Testing_Service:System.String getKeyData_old(System.String):OutHeaders"] = "Read183_Item";
				hashtable["Candela.Online_Activation.Testing_Service:System.Data.DataTable getKeyData(System.String):Response"] = "Read184_getKeyDataResponse";
				hashtable["Candela.Online_Activation.Testing_Service:System.Data.DataTable getKeyData(System.String):OutHeaders"] = "Read185_getKeyDataResponseOutHeaders";
				hashtable["Candela.Online_Activation.Testing_Service:System.String getKeyData_List(System.String):Response"] = "Read186_getKeyData_ListResponse";
				hashtable["Candela.Online_Activation.Testing_Service:System.String getKeyData_List(System.String):OutHeaders"] = "Read187_Item";
				hashtable["Candela.Online_Activation.Testing_Service:Boolean ActivateAndRegisterKey(System.String, System.String, System.String):Response"] = "Read188_ActivateAndRegisterKeyResponse";
				hashtable["Candela.Online_Activation.Testing_Service:Boolean ActivateAndRegisterKey(System.String, System.String, System.String):OutHeaders"] = "Read189_Item";
				hashtable["Candela.Online_Activation.Testing_Service:Boolean RegisterKey(System.String, System.String):Response"] = "Read190_RegisterKeyResponse";
				hashtable["Candela.Online_Activation.Testing_Service:Boolean RegisterKey(System.String, System.String):OutHeaders"] = "Read191_RegisterKeyResponseOutHeaders";
				hashtable["Candela.Online_Activation.Testing_Service:Boolean ActivateKey(System.String):Response"] = "Read192_ActivateKeyResponse";
				hashtable["Candela.Online_Activation.Testing_Service:Boolean ActivateKey(System.String):OutHeaders"] = "Read193_ActivateKeyResponseOutHeaders";
				hashtable["Candela.Online_Activation.Testing_Service:System.String ExpiryDateUpdation(System.String):Response"] = "Read194_ExpiryDateUpdationResponse";
				hashtable["Candela.Online_Activation.Testing_Service:System.String ExpiryDateUpdation(System.String):OutHeaders"] = "Read195_Item";
				hashtable["Candela.Online_Activation.Testing_Service:Boolean ReleaseUpdate(System.String, System.String, System.String, System.String, System.String, System.String):Response"] = "Read196_ReleaseUpdateResponse";
				hashtable["Candela.Online_Activation.Testing_Service:Boolean ReleaseUpdate(System.String, System.String, System.String, System.String, System.String, System.String):OutHeaders"] = "Read197_Item";
				hashtable["Candela.Online_Activation.Testing_Service:System.String UpdateLicenseInfoInCandela(System.String, System.String, System.String):Response"] = "Read198_Item";
				hashtable["Candela.Online_Activation.Testing_Service:System.String UpdateLicenseInfoInCandela(System.String, System.String, System.String):OutHeaders"] = "Read199_Item";
				hashtable["Candela.Online_Activation.Testing_Service:System.String CandelaReleases(System.String):Response"] = "Read200_CandelaReleasesResponse";
				hashtable["Candela.Online_Activation.Testing_Service:System.String CandelaReleases(System.String):OutHeaders"] = "Read201_Item";
				if (readMethods == null)
				{
					readMethods = hashtable;
				}
			}
			return readMethods;
		}
	}

	public override Hashtable WriteMethods
	{
		get
		{
			if (writeMethods == null)
			{
				Hashtable hashtable = new Hashtable();
				hashtable["Candela.HOWebService.Service:Int32 QuickDefineTourGuide(Int32, Int32, System.String, System.String, System.String, System.String, Int32, System.String, Boolean, System.DateTime, Int32, Int32, System.String)"] = "Write54_QuickDefineTourGuide";
				hashtable["Candela.HOWebService.Service:Int32 QuickDefineTourGuide(Int32, Int32, System.String, System.String, System.String, System.String, Int32, System.String, Boolean, System.DateTime, Int32, Int32, System.String):InHeaders"] = "Write55_QuickDefineTourGuideInHeaders";
				hashtable["Candela.HOWebService.Service:Int32 QuickDefineTourBusDriver(Int32, Int32, System.String, System.String, System.String, System.String, Int32, System.String, Boolean, System.DateTime, Int32, Int32, System.String)"] = "Write56_QuickDefineTourBusDriver";
				hashtable["Candela.HOWebService.Service:Int32 QuickDefineTourBusDriver(Int32, Int32, System.String, System.String, System.String, System.String, Int32, System.String, Boolean, System.DateTime, Int32, Int32, System.String):InHeaders"] = "Write57_Item";
				hashtable["Candela.HOWebService.Service:Int32 QuickDefineTourTransport(Int32, Int32, System.String, System.String, Int32, System.DateTime, Int32, System.String)"] = "Write58_QuickDefineTourTransport";
				hashtable["Candela.HOWebService.Service:Int32 QuickDefineTourTransport(Int32, Int32, System.String, System.String, Int32, System.DateTime, Int32, System.String):InHeaders"] = "Write59_Item";
				hashtable["Candela.HOWebService.Service:System.String getDBName()"] = "Write60_getDBName";
				hashtable["Candela.HOWebService.Service:System.String getDBName():InHeaders"] = "Write61_getDBNameInHeaders";
				hashtable["Candela.HOWebService.Service:Int64 getCustomerCreditLimit(Int32, Int32)"] = "Write62_getCustomerCreditLimit";
				hashtable["Candela.HOWebService.Service:Int64 getCustomerCreditLimit(Int32, Int32):InHeaders"] = "Write63_Item";
				hashtable["Candela.HOWebService.Service:Boolean IsValidateForSaveTags(Candela.HOWebService.RFIDMappingDetail[])"] = "Write64_IsValidateForSaveTags";
				hashtable["Candela.HOWebService.Service:Boolean IsValidateForSaveTags(Candela.HOWebService.RFIDMappingDetail[]):InHeaders"] = "Write65_IsValidateForSaveTagsInHeaders";
				hashtable["Candela.HOWebService.Service:Boolean SaveMappedTags(Candela.HOWebService.RFIDMappingDetail[], System.String, Int32, Int32, System.String)"] = "Write66_SaveMappedTags";
				hashtable["Candela.HOWebService.Service:Boolean SaveMappedTags(Candela.HOWebService.RFIDMappingDetail[], System.String, Int32, Int32, System.String):InHeaders"] = "Write67_SaveMappedTagsInHeaders";
				hashtable["Candela.HOWebService.Service:Int32 AddCoupanDiscountByLoyaltyPoint(Candela.HOWebService.DiscountCouponsByPoints)"] = "Write68_Item";
				hashtable["Candela.HOWebService.Service:Int32 AddCoupanDiscountByLoyaltyPoint(Candela.HOWebService.DiscountCouponsByPoints):InHeaders"] = "Write69_Item";
				hashtable["Candela.HOWebService.Service:System.String GenerateGiftCardByLoyaltyPoint(Candela.HOWebService.GiftCardGenerationService[])"] = "Write70_GenerateGiftCardByLoyaltyPoint";
				hashtable["Candela.HOWebService.Service:System.String GenerateGiftCardByLoyaltyPoint(Candela.HOWebService.GiftCardGenerationService[]):InHeaders"] = "Write71_Item";
				hashtable["Candela.HOWebService.Service:System.String SaleGiftCard(Int32, Int32, System.Decimal, System.Decimal, System.Decimal, Int32, System.String, System.Data.DataTable, System.String, Int32)"] = "Write72_SaleGiftCard";
				hashtable["Candela.HOWebService.Service:System.String SaleGiftCard(Int32, Int32, System.Decimal, System.Decimal, System.Decimal, Int32, System.String, System.Data.DataTable, System.String, Int32):InHeaders"] = "Write73_SaleGiftCardInHeaders";
				hashtable["Candela.HOWebService.Service:Int32 NextGiftCardNo(Int32)"] = "Write74_NextGiftCardNo";
				hashtable["Candela.HOWebService.Service:Int32 NextGiftCardNo(Int32):InHeaders"] = "Write75_NextGiftCardNoInHeaders";
				hashtable["Candela.HOWebService.Service:Boolean CheckCouponStatus(System.String, Int32)"] = "Write76_CheckCouponStatus";
				hashtable["Candela.HOWebService.Service:Boolean CheckCouponStatus(System.String, Int32):InHeaders"] = "Write77_CheckCouponStatusInHeaders";
				hashtable["Candela.HOWebService.Service:Boolean InsertPointsRedemption(Candela.HOWebService.PointsRedemption)"] = "Write78_InsertPointsRedemption";
				hashtable["Candela.HOWebService.Service:Boolean InsertPointsRedemption(Candela.HOWebService.PointsRedemption):InHeaders"] = "Write79_Item";
				hashtable["Candela.HOWebService.Service:System.String GetDataLogCount(Int32, Int64, Int32)"] = "Write80_GetDataLogCount";
				hashtable["Candela.HOWebService.Service:System.String GetDataLogCount(Int32, Int64, Int32):InHeaders"] = "Write81_GetDataLogCountInHeaders";
				hashtable["Candela.HOWebService.Service:Int64 GetTableRecordCount(System.String, Int32)"] = "Write82_GetTableRecordCount";
				hashtable["Candela.HOWebService.Service:Int64 GetTableRecordCount(System.String, Int32):InHeaders"] = "Write83_GetTableRecordCountInHeaders";
				hashtable["Candela.HOWebService.Service:System.String GetCommaSepratedIds(Int32, System.String, System.String, Int32, Int32)"] = "Write84_GetCommaSepratedIds";
				hashtable["Candela.HOWebService.Service:System.String GetCommaSepratedIds(Int32, System.String, System.String, Int32, Int32):InHeaders"] = "Write85_GetCommaSepratedIdsInHeaders";
				hashtable["Candela.HOWebService.Service:System.Data.DataTable GetMissingRecords(System.String, System.String, System.String)"] = "Write86_GetMissingRecords";
				hashtable["Candela.HOWebService.Service:System.Data.DataTable GetMissingRecords(System.String, System.String, System.String):InHeaders"] = "Write87_GetMissingRecordsInHeaders";
				hashtable["Candela.HOWebService.Service:Boolean IsValidateForMissingRecords(Int32, System.String)"] = "Write88_IsValidateForMissingRecords";
				hashtable["Candela.HOWebService.Service:Boolean IsValidateForMissingRecords(Int32, System.String):InHeaders"] = "Write89_Item";
				hashtable["Candela.HOWebService.Service:System.String GetLicenseKey()"] = "Write90_GetLicenseKey";
				hashtable["Candela.HOWebService.Service:System.String GetLicenseKey():InHeaders"] = "Write91_GetLicenseKeyInHeaders";
				hashtable["Candela.HOWebService.Service:System.String GetCompanyInfo()"] = "Write92_GetCompanyInfo";
				hashtable["Candela.HOWebService.Service:System.String GetCompanyInfo():InHeaders"] = "Write93_GetCompanyInfoInHeaders";
				hashtable["Candela.HOWebService.Service:System.String GetMaintenanceDate()"] = "Write94_GetMaintenanceDate";
				hashtable["Candela.HOWebService.Service:System.String GetMaintenanceDate():InHeaders"] = "Write95_GetMaintenanceDateInHeaders";
				hashtable["Candela.HOWebService.Service:System.String GetSubscriptionDate()"] = "Write96_GetSubscriptionDate";
				hashtable["Candela.HOWebService.Service:System.String GetSubscriptionDate():InHeaders"] = "Write97_GetSubscriptionDateInHeaders";
				hashtable["Candela.HOWebService.Service:Double GetGiftCardBlnc(Int32)"] = "Write98_GetGiftCardBlnc";
				hashtable["Candela.HOWebService.Service:Double GetGiftCardBlnc(Int32):InHeaders"] = "Write99_GetGiftCardBlncInHeaders";
				hashtable["Candela.HOWebService.Service:Boolean InsertGiftCardData(Int32, Int32, Int32, System.String, System.DateTime, System.Decimal, Int32)"] = "Write100_InsertGiftCardData";
				hashtable["Candela.HOWebService.Service:Boolean InsertGiftCardData(Int32, Int32, Int32, System.String, System.DateTime, System.Decimal, Int32):InHeaders"] = "Write101_InsertGiftCardDataInHeaders";
				hashtable["Candela.HOWebService.Service:System.String ConfirmWebOrder(System.String)"] = "Write102_ConfirmWebOrder";
				hashtable["Candela.HOWebService.Service:System.String ConfirmWebOrder(System.String):InHeaders"] = "Write103_ConfirmWebOrderInHeaders";
				hashtable["Candela.HOWebService.Service:Boolean InsertGiftCardDataForRedemption(Candela.HOWebService.GftCardList[], Int32, System.String, System.DateTime, Int32)"] = "Write104_Item";
				hashtable["Candela.HOWebService.Service:Boolean InsertGiftCardDataForRedemption(Candela.HOWebService.GftCardList[], Int32, System.String, System.DateTime, Int32):InHeaders"] = "Write105_Item";
				hashtable["Candela.HOWebService.Service:System.Data.DataTable GetCustomerPointsandPin(System.String, System.String)"] = "Write106_GetCustomerPointsandPin";
				hashtable["Candela.HOWebService.Service:System.Data.DataTable GetCustomerPointsandPin(System.String, System.String):InHeaders"] = "Write107_Item";
				hashtable["Candela.HOWebService.Service:System.String UpdatePinCode(Int32, Int32, System.String, System.String, System.String, System.String, System.String, Boolean)"] = "Write108_UpdatePinCode";
				hashtable["Candela.HOWebService.Service:System.String UpdatePinCode(Int32, Int32, System.String, System.String, System.String, System.String, System.String, Boolean):InHeaders"] = "Write109_UpdatePinCodeInHeaders";
				hashtable["Candela.HOWebService.Service:System.String GetPinCode(Int32, Int32)"] = "Write110_GetPinCode";
				hashtable["Candela.HOWebService.Service:System.String GetPinCode(Int32, Int32):InHeaders"] = "Write111_GetPinCodeInHeaders";
				hashtable["Candela.HOWebService.Service:Boolean UpdateComment(Int32, Int32, System.String)"] = "Write112_UpdateComment";
				hashtable["Candela.HOWebService.Service:Boolean UpdateComment(Int32, Int32, System.String):InHeaders"] = "Write113_UpdateCommentInHeaders";
				hashtable["Candela.HOWebService.Service:Int32 QuickDefineTourCompany(Int32, Int32, System.String, System.String, System.String, System.String, System.String, System.String, System.String, Int32, System.String, Boolean, System.DateTime, Int32)"] = "Write114_QuickDefineTourCompany";
				hashtable["Candela.HOWebService.Service:Int32 QuickDefineTourCompany(Int32, Int32, System.String, System.String, System.String, System.String, System.String, System.String, System.String, Int32, System.String, Boolean, System.DateTime, Int32):InHeaders"] = "Write115_Item";
				hashtable["Candela.HOWebService.Service:Int32 QuickDefineTourLeader(Int32, Int32, System.String, System.String, System.String, System.String, Int32, System.String, Boolean, System.DateTime, Int32, Int32, System.String)"] = "Write116_QuickDefineTourLeader";
				hashtable["Candela.HOWebService.Service:Int32 QuickDefineTourLeader(Int32, Int32, System.String, System.String, System.String, System.String, Int32, System.String, Boolean, System.DateTime, Int32, Int32, System.String):InHeaders"] = "Write117_QuickDefineTourLeaderInHeaders";
				hashtable["Candela.HOWebService.Service:System.String HelloWorld()"] = "Write118_HelloWorld";
				hashtable["Candela.HOWebService.Service:System.String HelloWorld():InHeaders"] = "Write119_HelloWorldInHeaders";
				hashtable["Candela.HOWebService.Service:Int64 GetMaxTransferedID(Int32)"] = "Write120_GetMaxTransferedID";
				hashtable["Candela.HOWebService.Service:Int64 GetMaxTransferedID(Int32):InHeaders"] = "Write121_GetMaxTransferedIDInHeaders";
				hashtable["Candela.HOWebService.Service:Double IsValidForReturn(Int32, Int32, Int32, Int32)"] = "Write122_IsValidForReturn";
				hashtable["Candela.HOWebService.Service:Double IsValidForReturn(Int32, Int32, Int32, Int32):InHeaders"] = "Write123_IsValidForReturnInHeaders";
				hashtable["Candela.HOWebService.Service:System.Data.DataTable isValidPaymentMode(Int32, Int32)"] = "Write124_isValidPaymentMode";
				hashtable["Candela.HOWebService.Service:System.Data.DataTable isValidPaymentMode(Int32, Int32):InHeaders"] = "Write125_isValidPaymentModeInHeaders";
				hashtable["Candela.HOWebService.Service:System.Data.DataTable IsValidCustOnReturn(Int32, Int32)"] = "Write126_IsValidCustOnReturn";
				hashtable["Candela.HOWebService.Service:System.Data.DataTable IsValidCustOnReturn(Int32, Int32):InHeaders"] = "Write127_IsValidCustOnReturnInHeaders";
				hashtable["Candela.HOWebService.Service:Boolean IsValidInvoiceForReturn(Int32, Int32)"] = "Write128_IsValidInvoiceForReturn";
				hashtable["Candela.HOWebService.Service:Boolean IsValidInvoiceForReturn(Int32, Int32):InHeaders"] = "Write129_Item";
				hashtable["Candela.HOWebService.Service:System.String getCustomerAgainstInvoice(Int32, Int32)"] = "Write130_getCustomerAgainstInvoice";
				hashtable["Candela.HOWebService.Service:System.String getCustomerAgainstInvoice(Int32, Int32):InHeaders"] = "Write131_Item";
				hashtable["Candela.HOWebService.Service:System.Data.DataTable IsValidForReturn_WithDiscount(Int32, Int32, Int32, Int32)"] = "Write132_IsValidForReturn_WithDiscount";
				hashtable["Candela.HOWebService.Service:System.Data.DataTable IsValidForReturn_WithDiscount(Int32, Int32, Int32, Int32):InHeaders"] = "Write133_Item";
				hashtable["Candela.HOWebService.Service:System.Data.DataTable GetSaleItems_ItemLevel(Int32, Int32, Boolean, Boolean, Int32)"] = "Write134_GetSaleItems_ItemLevel";
				hashtable["Candela.HOWebService.Service:System.Data.DataTable GetSaleItems_ItemLevel(Int32, Int32, Boolean, Boolean, Int32):InHeaders"] = "Write135_Item";
				hashtable["Candela.HOWebService.Service:System.String GetServiceVersionHO()"] = "Write136_GetServiceVersionHO";
				hashtable["Candela.HOWebService.Service:System.String GetServiceVersionHO():InHeaders"] = "Write137_GetServiceVersionHOInHeaders";
				hashtable["Candela.HOWebService.Service:Boolean TransferDataLog(Candela.HOWebService.DataLog[])"] = "Write138_TransferDataLog";
				hashtable["Candela.HOWebService.Service:Boolean TransferDataLog(Candela.HOWebService.DataLog[]):InHeaders"] = "Write139_TransferDataLogInHeaders";
				hashtable["Candela.HOWebService.Service:Candela.HOWebService.DataLog[] FetchDataLog(Int32, Int64)"] = "Write140_FetchDataLog";
				hashtable["Candela.HOWebService.Service:Candela.HOWebService.DataLog[] FetchDataLog(Int32, Int64):InHeaders"] = "Write141_FetchDataLogInHeaders";
				hashtable["Candela.HOWebService.Service:Candela.HOWebService.DataLog[] FetchDataLog(Int32, Int64, Int32)"] = "Write142_WithBatchSize";
				hashtable["Candela.HOWebService.Service:Candela.HOWebService.DataLog[] FetchDataLog(Int32, Int64, Int32):InHeaders"] = "Write143_WithBatchSizeInHeaders";
				hashtable["Candela.HOWebService.Service:System.Data.DataTable SearchProducts(Int64, System.String)"] = "Write144_SearchSKUWise";
				hashtable["Candela.HOWebService.Service:System.Data.DataTable SearchProducts(Int64, System.String):InHeaders"] = "Write145_SearchSKUWiseInHeaders";
				hashtable["Candela.HOWebService.Service:System.Data.DataTable SearchProducts(Int64, System.String, Int32)"] = "Write146_SearchByProduct";
				hashtable["Candela.HOWebService.Service:System.Data.DataTable SearchProducts(Int64, System.String, Int32):InHeaders"] = "Write147_SearchByProductInHeaders";
				hashtable["Candela.HOWebService.Service:System.Data.DataTable GetCustomerPoints(System.String)"] = "Write148_GetCustomerPoints";
				hashtable["Candela.HOWebService.Service:System.Data.DataTable GetCustomerPoints(System.String):InHeaders"] = "Write149_GetCustomerPointsInHeaders";
				hashtable["Candela.HOWebService.Service:System.Data.DataTable GetCustomerPoints(Int32, Int32)"] = "Write150_WithPointValue";
				hashtable["Candela.HOWebService.Service:System.Data.DataTable GetCustomerPoints(Int32, Int32):InHeaders"] = "Write151_WithPointValueInHeaders";
				hashtable["Candela.OLoad.oneloadpartnterServiceWse:Candela.OLoad.MESSAGE_RESPONSE getDenomination(Candela.OLoad.MESSAGE_REQUEST)"] = "Write152_getDenomination";
				hashtable["Candela.OLoad.oneloadpartnterServiceWse:Candela.OLoad.MESSAGE_RESPONSE getDenomination(Candela.OLoad.MESSAGE_REQUEST):InHeaders"] = "Write153_getDenominationInHeaders";
				hashtable["Candela.OLoad.oneloadpartnterServiceWse:Candela.OLoad.MESSAGE_RESPONSE2 getServiceProvider(Candela.OLoad.MESSAGE_REQUEST1)"] = "Write154_getServiceProvider";
				hashtable["Candela.OLoad.oneloadpartnterServiceWse:Candela.OLoad.MESSAGE_RESPONSE2 getServiceProvider(Candela.OLoad.MESSAGE_REQUEST1):InHeaders"] = "Write155_getServiceProviderInHeaders";
				hashtable["Candela.OLoad.oneloadpartnterServiceWse:Candela.OLoad.MESSAGE_RESPONSE4 buyVoucher(Candela.OLoad.MESSAGE_REQUEST2)"] = "Write156_buyVoucher";
				hashtable["Candela.OLoad.oneloadpartnterServiceWse:Candela.OLoad.MESSAGE_RESPONSE4 buyVoucher(Candela.OLoad.MESSAGE_REQUEST2):InHeaders"] = "Write157_buyVoucherInHeaders";
				hashtable["Candela.OLoad.oneloadpartnterServiceWse:Candela.OLoad.MESSAGE_RESPONSE5 authenticate(Candela.OLoad.MESSAGE_REQUEST3)"] = "Write158_authenticate";
				hashtable["Candela.OLoad.oneloadpartnterServiceWse:Candela.OLoad.MESSAGE_RESPONSE5 authenticate(Candela.OLoad.MESSAGE_REQUEST3):InHeaders"] = "Write159_authenticateInHeaders";
				hashtable["Candela.OLoad.oneloadpartnterServiceWse:Candela.OLoad.MESSAGE_RESPONSE6 getBalance(Candela.OLoad.MESSAGE_REQUEST4)"] = "Write160_getBalance";
				hashtable["Candela.OLoad.oneloadpartnterServiceWse:Candela.OLoad.MESSAGE_RESPONSE6 getBalance(Candela.OLoad.MESSAGE_REQUEST4):InHeaders"] = "Write161_getBalanceInHeaders";
				hashtable["Candela.OLoad.oneloadpartnterService:Candela.OLoad.MESSAGE_RESPONSE getDenomination(Candela.OLoad.MESSAGE_REQUEST)"] = "Write162_getDenomination";
				hashtable["Candela.OLoad.oneloadpartnterService:Candela.OLoad.MESSAGE_RESPONSE getDenomination(Candela.OLoad.MESSAGE_REQUEST):InHeaders"] = "Write163_getDenominationInHeaders";
				hashtable["Candela.OLoad.oneloadpartnterService:Candela.OLoad.MESSAGE_RESPONSE2 getServiceProvider(Candela.OLoad.MESSAGE_REQUEST1)"] = "Write164_getServiceProvider";
				hashtable["Candela.OLoad.oneloadpartnterService:Candela.OLoad.MESSAGE_RESPONSE2 getServiceProvider(Candela.OLoad.MESSAGE_REQUEST1):InHeaders"] = "Write165_getServiceProviderInHeaders";
				hashtable["Candela.OLoad.oneloadpartnterService:Candela.OLoad.MESSAGE_RESPONSE4 buyVoucher(Candela.OLoad.MESSAGE_REQUEST2)"] = "Write166_buyVoucher";
				hashtable["Candela.OLoad.oneloadpartnterService:Candela.OLoad.MESSAGE_RESPONSE4 buyVoucher(Candela.OLoad.MESSAGE_REQUEST2):InHeaders"] = "Write167_buyVoucherInHeaders";
				hashtable["Candela.OLoad.oneloadpartnterService:Candela.OLoad.MESSAGE_RESPONSE5 authenticate(Candela.OLoad.MESSAGE_REQUEST3)"] = "Write168_authenticate";
				hashtable["Candela.OLoad.oneloadpartnterService:Candela.OLoad.MESSAGE_RESPONSE5 authenticate(Candela.OLoad.MESSAGE_REQUEST3):InHeaders"] = "Write169_authenticateInHeaders";
				hashtable["Candela.OLoad.oneloadpartnterService:Candela.OLoad.MESSAGE_RESPONSE6 getBalance(Candela.OLoad.MESSAGE_REQUEST4)"] = "Write170_getBalance";
				hashtable["Candela.OLoad.oneloadpartnterService:Candela.OLoad.MESSAGE_RESPONSE6 getBalance(Candela.OLoad.MESSAGE_REQUEST4):InHeaders"] = "Write171_getBalanceInHeaders";
				hashtable["Candela.Online_Activation.Testing_Service:System.String CandelaReleaseInfo(System.String)"] = "Write172_CandelaReleaseInfo";
				hashtable["Candela.Online_Activation.Testing_Service:System.String CandelaReleaseInfo(System.String):InHeaders"] = "Write173_CandelaReleaseInfoInHeaders";
				hashtable["Candela.Online_Activation.Testing_Service:System.String getCompanyName(System.String)"] = "Write174_getCompanyName";
				hashtable["Candela.Online_Activation.Testing_Service:System.String getCompanyName(System.String):InHeaders"] = "Write175_getCompanyNameInHeaders";
				hashtable["Candela.Online_Activation.Testing_Service:System.String GetData(Int32, Boolean)"] = "Write176_GetData";
				hashtable["Candela.Online_Activation.Testing_Service:System.String GetData(Int32, Boolean):InHeaders"] = "Write177_GetDataInHeaders";
				hashtable["Candela.Online_Activation.Testing_Service:Candela.Online_Activation.CompositeType GetDataUsingDataContract(Candela.Online_Activation.CompositeType)"] = "Write178_GetDataUsingDataContract";
				hashtable["Candela.Online_Activation.Testing_Service:Candela.Online_Activation.CompositeType GetDataUsingDataContract(Candela.Online_Activation.CompositeType):InHeaders"] = "Write179_Item";
				hashtable["Candela.Online_Activation.Testing_Service:Candela.Online_Activation.MySqlConnection EstablishDBConnection()"] = "Write180_EstablishDBConnection";
				hashtable["Candela.Online_Activation.Testing_Service:Candela.Online_Activation.MySqlConnection EstablishDBConnection():InHeaders"] = "Write181_EstablishDBConnectionInHeaders";
				hashtable["Candela.Online_Activation.Testing_Service:System.String getKeyData_old(System.String)"] = "Write182_getKeyData_old";
				hashtable["Candela.Online_Activation.Testing_Service:System.String getKeyData_old(System.String):InHeaders"] = "Write183_getKeyData_oldInHeaders";
				hashtable["Candela.Online_Activation.Testing_Service:System.Data.DataTable getKeyData(System.String)"] = "Write184_getKeyData";
				hashtable["Candela.Online_Activation.Testing_Service:System.Data.DataTable getKeyData(System.String):InHeaders"] = "Write185_getKeyDataInHeaders";
				hashtable["Candela.Online_Activation.Testing_Service:System.String getKeyData_List(System.String)"] = "Write186_getKeyData_List";
				hashtable["Candela.Online_Activation.Testing_Service:System.String getKeyData_List(System.String):InHeaders"] = "Write187_getKeyData_ListInHeaders";
				hashtable["Candela.Online_Activation.Testing_Service:Boolean ActivateAndRegisterKey(System.String, System.String, System.String)"] = "Write188_ActivateAndRegisterKey";
				hashtable["Candela.Online_Activation.Testing_Service:Boolean ActivateAndRegisterKey(System.String, System.String, System.String):InHeaders"] = "Write189_Item";
				hashtable["Candela.Online_Activation.Testing_Service:Boolean RegisterKey(System.String, System.String)"] = "Write190_RegisterKey";
				hashtable["Candela.Online_Activation.Testing_Service:Boolean RegisterKey(System.String, System.String):InHeaders"] = "Write191_RegisterKeyInHeaders";
				hashtable["Candela.Online_Activation.Testing_Service:Boolean ActivateKey(System.String)"] = "Write192_ActivateKey";
				hashtable["Candela.Online_Activation.Testing_Service:Boolean ActivateKey(System.String):InHeaders"] = "Write193_ActivateKeyInHeaders";
				hashtable["Candela.Online_Activation.Testing_Service:System.String ExpiryDateUpdation(System.String)"] = "Write194_ExpiryDateUpdation";
				hashtable["Candela.Online_Activation.Testing_Service:System.String ExpiryDateUpdation(System.String):InHeaders"] = "Write195_ExpiryDateUpdationInHeaders";
				hashtable["Candela.Online_Activation.Testing_Service:Boolean ReleaseUpdate(System.String, System.String, System.String, System.String, System.String, System.String)"] = "Write196_ReleaseUpdate";
				hashtable["Candela.Online_Activation.Testing_Service:Boolean ReleaseUpdate(System.String, System.String, System.String, System.String, System.String, System.String):InHeaders"] = "Write197_ReleaseUpdateInHeaders";
				hashtable["Candela.Online_Activation.Testing_Service:System.String UpdateLicenseInfoInCandela(System.String, System.String, System.String)"] = "Write198_UpdateLicenseInfoInCandela";
				hashtable["Candela.Online_Activation.Testing_Service:System.String UpdateLicenseInfoInCandela(System.String, System.String, System.String):InHeaders"] = "Write199_Item";
				hashtable["Candela.Online_Activation.Testing_Service:System.String CandelaReleases(System.String)"] = "Write200_CandelaReleases";
				hashtable["Candela.Online_Activation.Testing_Service:System.String CandelaReleases(System.String):InHeaders"] = "Write201_CandelaReleasesInHeaders";
				if (writeMethods == null)
				{
					writeMethods = hashtable;
				}
			}
			return writeMethods;
		}
	}

	public override Hashtable TypedSerializers
	{
		get
		{
			if (typedSerializers == null)
			{
				Hashtable hashtable = new Hashtable();
				hashtable.Add("Candela.HOWebService.Service:System.String getDBName():InHeaders", new ArrayOfObjectSerializer14());
				hashtable.Add("Candela.HOWebService.Service:System.String GetCommaSepratedIds(Int32, System.String, System.String, Int32, Int32):OutHeaders", new ArrayOfObjectSerializer63());
				hashtable.Add("Candela.OLoad.oneloadpartnterServiceWse:Candela.OLoad.MESSAGE_RESPONSE5 authenticate(Candela.OLoad.MESSAGE_REQUEST3):InHeaders", new ArrayOfObjectSerializer210());
				hashtable.Add("Candela.HOWebService.Service:Boolean SaveMappedTags(Candela.HOWebService.RFIDMappingDetail[], System.String, Int32, Int32, System.String)", new ArrayOfObjectSerializer24());
				hashtable.Add("Candela.OLoad.oneloadpartnterService:Candela.OLoad.MESSAGE_RESPONSE5 authenticate(Candela.OLoad.MESSAGE_REQUEST3)", new ArrayOfObjectSerializer228());
				hashtable.Add("Candela.OLoad.oneloadpartnterService:Candela.OLoad.MESSAGE_RESPONSE4 buyVoucher(Candela.OLoad.MESSAGE_REQUEST2)", new ArrayOfObjectSerializer224());
				hashtable.Add("Candela.HOWebService.Service:Boolean UpdateComment(Int32, Int32, System.String):OutHeaders", new ArrayOfObjectSerializer119());
				hashtable.Add("Candela.HOWebService.Service:Int32 QuickDefineTourLeader(Int32, Int32, System.String, System.String, System.String, System.String, Int32, System.String, Boolean, System.DateTime, Int32, Int32, System.String):OutHeaders", new ArrayOfObjectSerializer127());
				hashtable.Add("Candela.HOWebService.Service:Boolean IsValidateForMissingRecords(Int32, System.String):InHeaders", new ArrayOfObjectSerializer70());
				hashtable.Add("Candela.HOWebService.Service:System.Data.DataTable SearchProducts(Int64, System.String, Int32):InHeaders", new ArrayOfObjectSerializer186());
				hashtable.Add("Candela.HOWebService.Service:Int32 QuickDefineTourTransport(Int32, Int32, System.String, System.String, Int32, System.DateTime, Int32, System.String)", new ArrayOfObjectSerializer8());
				hashtable.Add("Candela.HOWebService.Service:System.String GetSubscriptionDate()", new ArrayOfObjectSerializer84());
				hashtable.Add("Candela.Online_Activation.Testing_Service:Candela.Online_Activation.MySqlConnection EstablishDBConnection():OutHeaders", new ArrayOfObjectSerializer255());
				hashtable.Add("Candela.HOWebService.Service:Boolean UpdateComment(Int32, Int32, System.String)", new ArrayOfObjectSerializer116());
				hashtable.Add("Candela.HOWebService.Service:Double IsValidForReturn(Int32, Int32, Int32, Int32):InHeaders", new ArrayOfObjectSerializer138());
				hashtable.Add("Candela.HOWebService.Service:Int32 QuickDefineTourGuide(Int32, Int32, System.String, System.String, System.String, System.String, Int32, System.String, Boolean, System.DateTime, Int32, Int32, System.String):InHeaders", new ArrayOfObjectSerializer2());
				hashtable.Add("Candela.HOWebService.Service:Int64 GetTableRecordCount(System.String, Int32)", new ArrayOfObjectSerializer56());
				hashtable.Add("Candela.HOWebService.Service:System.String GetSubscriptionDate():OutHeaders", new ArrayOfObjectSerializer87());
				hashtable.Add("Candela.HOWebService.Service:System.String UpdatePinCode(Int32, Int32, System.String, System.String, System.String, System.String, System.String, Boolean)", new ArrayOfObjectSerializer108());
				hashtable.Add("Candela.HOWebService.Service:System.Data.DataTable SearchProducts(Int64, System.String, Int32):Response", new ArrayOfObjectSerializer185());
				hashtable.Add("Candela.HOWebService.Service:Boolean InsertPointsRedemption(Candela.HOWebService.PointsRedemption):OutHeaders", new ArrayOfObjectSerializer51());
				hashtable.Add("Candela.OLoad.oneloadpartnterServiceWse:Candela.OLoad.MESSAGE_RESPONSE5 authenticate(Candela.OLoad.MESSAGE_REQUEST3):Response", new ArrayOfObjectSerializer209());
				hashtable.Add("Candela.Online_Activation.Testing_Service:System.Data.DataTable getKeyData(System.String):Response", new ArrayOfObjectSerializer261());
				hashtable.Add("Candela.HOWebService.Service:System.String GetLicenseKey():InHeaders", new ArrayOfObjectSerializer74());
				hashtable.Add("Candela.Online_Activation.Testing_Service:System.String getKeyData_old(System.String):OutHeaders", new ArrayOfObjectSerializer259());
				hashtable.Add("Candela.HOWebService.Service:Boolean IsValidateForMissingRecords(Int32, System.String):Response", new ArrayOfObjectSerializer69());
				hashtable.Add("Candela.Online_Activation.Testing_Service:Boolean ReleaseUpdate(System.String, System.String, System.String, System.String, System.String, System.String):InHeaders", new ArrayOfObjectSerializer286());
				hashtable.Add("Candela.HOWebService.Service:System.Data.DataTable SearchProducts(Int64, System.String):InHeaders", new ArrayOfObjectSerializer182());
				hashtable.Add("Candela.HOWebService.Service:System.Data.DataTable IsValidForReturn_WithDiscount(Int32, Int32, Int32, Int32):InHeaders", new ArrayOfObjectSerializer158());
				hashtable.Add("Candela.HOWebService.Service:System.String UpdatePinCode(Int32, Int32, System.String, System.String, System.String, System.String, System.String, Boolean):Response", new ArrayOfObjectSerializer109());
				hashtable.Add("Candela.HOWebService.Service:System.String GetMaintenanceDate():OutHeaders", new ArrayOfObjectSerializer83());
				hashtable.Add("Candela.HOWebService.Service:Boolean InsertPointsRedemption(Candela.HOWebService.PointsRedemption):Response", new ArrayOfObjectSerializer49());
				hashtable.Add("Candela.HOWebService.Service:System.String GetPinCode(Int32, Int32)", new ArrayOfObjectSerializer112());
				hashtable.Add("Candela.HOWebService.Service:Boolean IsValidateForSaveTags(Candela.HOWebService.RFIDMappingDetail[])", new ArrayOfObjectSerializer20());
				hashtable.Add("Candela.HOWebService.Service:Boolean InsertGiftCardData(Int32, Int32, Int32, System.String, System.DateTime, System.Decimal, Int32):InHeaders", new ArrayOfObjectSerializer94());
				hashtable.Add("Candela.HOWebService.Service:Int32 QuickDefineTourBusDriver(Int32, Int32, System.String, System.String, System.String, System.String, Int32, System.String, Boolean, System.DateTime, Int32, Int32, System.String)", new ArrayOfObjectSerializer4());
				hashtable.Add("Candela.OLoad.oneloadpartnterService:Candela.OLoad.MESSAGE_RESPONSE2 getServiceProvider(Candela.OLoad.MESSAGE_REQUEST1):Response", new ArrayOfObjectSerializer221());
				hashtable.Add("Candela.Online_Activation.Testing_Service:System.String ExpiryDateUpdation(System.String):InHeaders", new ArrayOfObjectSerializer282());
				hashtable.Add("Candela.HOWebService.Service:Int64 GetMaxTransferedID(Int32):OutHeaders", new ArrayOfObjectSerializer135());
				hashtable.Add("Candela.Online_Activation.Testing_Service:System.String getCompanyName(System.String)", new ArrayOfObjectSerializer240());
				hashtable.Add("Candela.HOWebService.Service:Int32 QuickDefineTourGuide(Int32, Int32, System.String, System.String, System.String, System.String, Int32, System.String, Boolean, System.DateTime, Int32, Int32, System.String)", new ArrayOfObjectSerializer());
				hashtable.Add("Candela.OLoad.oneloadpartnterServiceWse:Candela.OLoad.MESSAGE_RESPONSE6 getBalance(Candela.OLoad.MESSAGE_REQUEST4):Response", new ArrayOfObjectSerializer213());
				hashtable.Add("Candela.OLoad.oneloadpartnterServiceWse:Candela.OLoad.MESSAGE_RESPONSE2 getServiceProvider(Candela.OLoad.MESSAGE_REQUEST1)", new ArrayOfObjectSerializer200());
				hashtable.Add("Candela.OLoad.oneloadpartnterServiceWse:Candela.OLoad.MESSAGE_RESPONSE2 getServiceProvider(Candela.OLoad.MESSAGE_REQUEST1):OutHeaders", new ArrayOfObjectSerializer203());
				hashtable.Add("Candela.HOWebService.Service:Boolean IsValidInvoiceForReturn(Int32, Int32)", new ArrayOfObjectSerializer148());
				hashtable.Add("Candela.HOWebService.Service:System.Data.DataTable GetCustomerPointsandPin(System.String, System.String):Response", new ArrayOfObjectSerializer105());
				hashtable.Add("Candela.Online_Activation.Testing_Service:System.String CandelaReleases(System.String):InHeaders", new ArrayOfObjectSerializer294());
				hashtable.Add("Candela.HOWebService.Service:System.String SaleGiftCard(Int32, Int32, System.Decimal, System.Decimal, System.Decimal, Int32, System.String, System.Data.DataTable, System.String, Int32):OutHeaders", new ArrayOfObjectSerializer39());
				hashtable.Add("Candela.Online_Activation.Testing_Service:Candela.Online_Activation.CompositeType GetDataUsingDataContract(Candela.Online_Activation.CompositeType)", new ArrayOfObjectSerializer248());
				hashtable.Add("Candela.Online_Activation.Testing_Service:System.String CandelaReleaseInfo(System.String):OutHeaders", new ArrayOfObjectSerializer239());
				hashtable.Add("Candela.Online_Activation.Testing_Service:System.String getCompanyName(System.String):InHeaders", new ArrayOfObjectSerializer242());
				hashtable.Add("Candela.HOWebService.Service:System.String GetCompanyInfo():InHeaders", new ArrayOfObjectSerializer78());
				hashtable.Add("Candela.HOWebService.Service:System.String getDBName():Response", new ArrayOfObjectSerializer13());
				hashtable.Add("Candela.HOWebService.Service:Boolean IsValidInvoiceForReturn(Int32, Int32):OutHeaders", new ArrayOfObjectSerializer151());
				hashtable.Add("Candela.Online_Activation.Testing_Service:Candela.Online_Activation.CompositeType GetDataUsingDataContract(Candela.Online_Activation.CompositeType):InHeaders", new ArrayOfObjectSerializer250());
				hashtable.Add("Candela.OLoad.oneloadpartnterService:Candela.OLoad.MESSAGE_RESPONSE2 getServiceProvider(Candela.OLoad.MESSAGE_REQUEST1):OutHeaders", new ArrayOfObjectSerializer223());
				hashtable.Add("Candela.HOWebService.Service:Candela.HOWebService.DataLog[] FetchDataLog(Int32, Int64)", new ArrayOfObjectSerializer172());
				hashtable.Add("Candela.Online_Activation.Testing_Service:System.String CandelaReleases(System.String)", new ArrayOfObjectSerializer292());
				hashtable.Add("Candela.Online_Activation.Testing_Service:System.Data.DataTable getKeyData(System.String):InHeaders", new ArrayOfObjectSerializer262());
				hashtable.Add("Candela.Online_Activation.Testing_Service:Boolean ReleaseUpdate(System.String, System.String, System.String, System.String, System.String, System.String):Response", new ArrayOfObjectSerializer285());
				hashtable.Add("Candela.Online_Activation.Testing_Service:Boolean RegisterKey(System.String, System.String)", new ArrayOfObjectSerializer272());
				hashtable.Add("Candela.HOWebService.Service:Boolean InsertGiftCardData(Int32, Int32, Int32, System.String, System.DateTime, System.Decimal, Int32)", new ArrayOfObjectSerializer92());
				hashtable.Add("Candela.HOWebService.Service:System.String GetPinCode(Int32, Int32):Response", new ArrayOfObjectSerializer113());
				hashtable.Add("Candela.HOWebService.Service:Int64 GetTableRecordCount(System.String, Int32):OutHeaders", new ArrayOfObjectSerializer59());
				hashtable.Add("Candela.HOWebService.Service:System.Data.DataTable IsValidCustOnReturn(Int32, Int32):InHeaders", new ArrayOfObjectSerializer146());
				hashtable.Add("Candela.Online_Activation.Testing_Service:System.String getKeyData_List(System.String):InHeaders", new ArrayOfObjectSerializer266());
				hashtable.Add("Candela.HOWebService.Service:System.String getDBName()", new ArrayOfObjectSerializer12());
				hashtable.Add("Candela.Online_Activation.Testing_Service:System.String UpdateLicenseInfoInCandela(System.String, System.String, System.String):InHeaders", new ArrayOfObjectSerializer290());
				hashtable.Add("Candela.HOWebService.Service:Int32 AddCoupanDiscountByLoyaltyPoint(Candela.HOWebService.DiscountCouponsByPoints):InHeaders", new ArrayOfObjectSerializer30());
				hashtable.Add("Candela.HOWebService.Service:System.String getDBName():OutHeaders", new ArrayOfObjectSerializer15());
				hashtable.Add("Candela.OLoad.oneloadpartnterServiceWse:Candela.OLoad.MESSAGE_RESPONSE getDenomination(Candela.OLoad.MESSAGE_REQUEST):OutHeaders", new ArrayOfObjectSerializer199());
				hashtable.Add("Candela.HOWebService.Service:System.Data.DataTable IsValidCustOnReturn(Int32, Int32):OutHeaders", new ArrayOfObjectSerializer147());
				hashtable.Add("Candela.HOWebService.Service:System.String GetDataLogCount(Int32, Int64, Int32):Response", new ArrayOfObjectSerializer53());
				hashtable.Add("Candela.HOWebService.Service:System.Data.DataTable SearchProducts(Int64, System.String):OutHeaders", new ArrayOfObjectSerializer183());
				hashtable.Add("Candela.HOWebService.Service:System.String getCustomerAgainstInvoice(Int32, Int32):OutHeaders", new ArrayOfObjectSerializer155());
				hashtable.Add("Candela.OLoad.oneloadpartnterServiceWse:Candela.OLoad.MESSAGE_RESPONSE2 getServiceProvider(Candela.OLoad.MESSAGE_REQUEST1):Response", new ArrayOfObjectSerializer201());
				hashtable.Add("Candela.HOWebService.Service:Boolean InsertGiftCardDataForRedemption(Candela.HOWebService.GftCardList[], Int32, System.String, System.DateTime, Int32):InHeaders", new ArrayOfObjectSerializer102());
				hashtable.Add("Candela.HOWebService.Service:System.String GetSubscriptionDate():Response", new ArrayOfObjectSerializer85());
				hashtable.Add("Candela.HOWebService.Service:System.String GetPinCode(Int32, Int32):InHeaders", new ArrayOfObjectSerializer114());
				hashtable.Add("Candela.OLoad.oneloadpartnterServiceWse:Candela.OLoad.MESSAGE_RESPONSE5 authenticate(Candela.OLoad.MESSAGE_REQUEST3):OutHeaders", new ArrayOfObjectSerializer211());
				hashtable.Add("Candela.HOWebService.Service:System.String SaleGiftCard(Int32, Int32, System.Decimal, System.Decimal, System.Decimal, Int32, System.String, System.Data.DataTable, System.String, Int32)", new ArrayOfObjectSerializer36());
				hashtable.Add("Candela.HOWebService.Service:Boolean TransferDataLog(Candela.HOWebService.DataLog[]):Response", new ArrayOfObjectSerializer169());
				hashtable.Add("Candela.HOWebService.Service:Int64 GetMaxTransferedID(Int32)", new ArrayOfObjectSerializer132());
				hashtable.Add("Candela.HOWebService.Service:Boolean CheckCouponStatus(System.String, Int32)", new ArrayOfObjectSerializer44());
				hashtable.Add("Candela.HOWebService.Service:System.String ConfirmWebOrder(System.String):OutHeaders", new ArrayOfObjectSerializer99());
				hashtable.Add("Candela.OLoad.oneloadpartnterServiceWse:Candela.OLoad.MESSAGE_RESPONSE5 authenticate(Candela.OLoad.MESSAGE_REQUEST3)", new ArrayOfObjectSerializer208());
				hashtable.Add("Candela.HOWebService.Service:Double GetGiftCardBlnc(Int32)", new ArrayOfObjectSerializer88());
				hashtable.Add("Candela.HOWebService.Service:System.String GetCommaSepratedIds(Int32, System.String, System.String, Int32, Int32):Response", new ArrayOfObjectSerializer61());
				hashtable.Add("Candela.OLoad.oneloadpartnterServiceWse:Candela.OLoad.MESSAGE_RESPONSE getDenomination(Candela.OLoad.MESSAGE_REQUEST):InHeaders", new ArrayOfObjectSerializer198());
				hashtable.Add("Candela.HOWebService.Service:System.Data.DataTable GetCustomerPoints(System.String):OutHeaders", new ArrayOfObjectSerializer191());
				hashtable.Add("Candela.Online_Activation.Testing_Service:System.String GetData(Int32, Boolean):InHeaders", new ArrayOfObjectSerializer246());
				hashtable.Add("Candela.Online_Activation.Testing_Service:Boolean ReleaseUpdate(System.String, System.String, System.String, System.String, System.String, System.String):OutHeaders", new ArrayOfObjectSerializer287());
				hashtable.Add("Candela.OLoad.oneloadpartnterService:Candela.OLoad.MESSAGE_RESPONSE2 getServiceProvider(Candela.OLoad.MESSAGE_REQUEST1):InHeaders", new ArrayOfObjectSerializer222());
				hashtable.Add("Candela.Online_Activation.Testing_Service:Boolean RegisterKey(System.String, System.String):InHeaders", new ArrayOfObjectSerializer274());
				hashtable.Add("Candela.Online_Activation.Testing_Service:Boolean ActivateKey(System.String):OutHeaders", new ArrayOfObjectSerializer279());
				hashtable.Add("Candela.HOWebService.Service:Int32 QuickDefineTourTransport(Int32, Int32, System.String, System.String, Int32, System.DateTime, Int32, System.String):Response", new ArrayOfObjectSerializer9());
				hashtable.Add("Candela.HOWebService.Service:System.String HelloWorld():OutHeaders", new ArrayOfObjectSerializer131());
				hashtable.Add("Candela.HOWebService.Service:Boolean IsValidateForSaveTags(Candela.HOWebService.RFIDMappingDetail[]):Response", new ArrayOfObjectSerializer21());
				hashtable.Add("Candela.Online_Activation.Testing_Service:System.String getKeyData_old(System.String)", new ArrayOfObjectSerializer256());
				hashtable.Add("Candela.Online_Activation.Testing_Service:System.String UpdateLicenseInfoInCandela(System.String, System.String, System.String):Response", new ArrayOfObjectSerializer289());
				hashtable.Add("Candela.HOWebService.Service:Double GetGiftCardBlnc(Int32):OutHeaders", new ArrayOfObjectSerializer91());
				hashtable.Add("Candela.HOWebService.Service:Boolean CheckCouponStatus(System.String, Int32):OutHeaders", new ArrayOfObjectSerializer47());
				hashtable.Add("Candela.HOWebService.Service:Int64 GetMaxTransferedID(Int32):InHeaders", new ArrayOfObjectSerializer134());
				hashtable.Add("Candela.Online_Activation.Testing_Service:System.Data.DataTable getKeyData(System.String):OutHeaders", new ArrayOfObjectSerializer263());
				hashtable.Add("Candela.HOWebService.Service:System.String getCustomerAgainstInvoice(Int32, Int32):InHeaders", new ArrayOfObjectSerializer154());
				hashtable.Add("Candela.OLoad.oneloadpartnterService:Candela.OLoad.MESSAGE_RESPONSE5 authenticate(Candela.OLoad.MESSAGE_REQUEST3):OutHeaders", new ArrayOfObjectSerializer231());
				hashtable.Add("Candela.HOWebService.Service:System.String UpdatePinCode(Int32, Int32, System.String, System.String, System.String, System.String, System.String, Boolean):OutHeaders", new ArrayOfObjectSerializer111());
				hashtable.Add("Candela.HOWebService.Service:System.Data.DataTable GetCustomerPointsandPin(System.String, System.String):OutHeaders", new ArrayOfObjectSerializer107());
				hashtable.Add("Candela.HOWebService.Service:System.String SaleGiftCard(Int32, Int32, System.Decimal, System.Decimal, System.Decimal, Int32, System.String, System.Data.DataTable, System.String, Int32):InHeaders", new ArrayOfObjectSerializer38());
				hashtable.Add("Candela.HOWebService.Service:System.Data.DataTable IsValidForReturn_WithDiscount(Int32, Int32, Int32, Int32):Response", new ArrayOfObjectSerializer157());
				hashtable.Add("Candela.HOWebService.Service:Int32 QuickDefineTourTransport(Int32, Int32, System.String, System.String, Int32, System.DateTime, Int32, System.String):InHeaders", new ArrayOfObjectSerializer10());
				hashtable.Add("Candela.Online_Activation.Testing_Service:Candela.Online_Activation.CompositeType GetDataUsingDataContract(Candela.Online_Activation.CompositeType):Response", new ArrayOfObjectSerializer249());
				hashtable.Add("Candela.HOWebService.Service:Int32 NextGiftCardNo(Int32)", new ArrayOfObjectSerializer40());
				hashtable.Add("Candela.HOWebService.Service:System.Data.DataTable isValidPaymentMode(Int32, Int32):Response", new ArrayOfObjectSerializer141());
				hashtable.Add("Candela.HOWebService.Service:Int32 QuickDefineTourLeader(Int32, Int32, System.String, System.String, System.String, System.String, Int32, System.String, Boolean, System.DateTime, Int32, Int32, System.String):Response", new ArrayOfObjectSerializer125());
				hashtable.Add("Candela.HOWebService.Service:Boolean SaveMappedTags(Candela.HOWebService.RFIDMappingDetail[], System.String, Int32, Int32, System.String):OutHeaders", new ArrayOfObjectSerializer27());
				hashtable.Add("Candela.OLoad.oneloadpartnterService:Candela.OLoad.MESSAGE_RESPONSE6 getBalance(Candela.OLoad.MESSAGE_REQUEST4):InHeaders", new ArrayOfObjectSerializer234());
				hashtable.Add("Candela.Online_Activation.Testing_Service:System.String getCompanyName(System.String):OutHeaders", new ArrayOfObjectSerializer243());
				hashtable.Add("Candela.Online_Activation.Testing_Service:System.String ExpiryDateUpdation(System.String)", new ArrayOfObjectSerializer280());
				hashtable.Add("Candela.HOWebService.Service:Int32 QuickDefineTourTransport(Int32, Int32, System.String, System.String, Int32, System.DateTime, Int32, System.String):OutHeaders", new ArrayOfObjectSerializer11());
				hashtable.Add("Candela.OLoad.oneloadpartnterService:Candela.OLoad.MESSAGE_RESPONSE4 buyVoucher(Candela.OLoad.MESSAGE_REQUEST2):OutHeaders", new ArrayOfObjectSerializer227());
				hashtable.Add("Candela.OLoad.oneloadpartnterService:Candela.OLoad.MESSAGE_RESPONSE getDenomination(Candela.OLoad.MESSAGE_REQUEST):Response", new ArrayOfObjectSerializer217());
				hashtable.Add("Candela.HOWebService.Service:Boolean IsValidInvoiceForReturn(Int32, Int32):Response", new ArrayOfObjectSerializer149());
				hashtable.Add("Candela.Online_Activation.Testing_Service:Boolean ActivateKey(System.String)", new ArrayOfObjectSerializer276());
				hashtable.Add("Candela.HOWebService.Service:System.String GetCommaSepratedIds(Int32, System.String, System.String, Int32, Int32):InHeaders", new ArrayOfObjectSerializer62());
				hashtable.Add("Candela.OLoad.oneloadpartnterService:Candela.OLoad.MESSAGE_RESPONSE6 getBalance(Candela.OLoad.MESSAGE_REQUEST4):Response", new ArrayOfObjectSerializer233());
				hashtable.Add("Candela.HOWebService.Service:Boolean SaveMappedTags(Candela.HOWebService.RFIDMappingDetail[], System.String, Int32, Int32, System.String):Response", new ArrayOfObjectSerializer25());
				hashtable.Add("Candela.HOWebService.Service:Int32 QuickDefineTourGuide(Int32, Int32, System.String, System.String, System.String, System.String, Int32, System.String, Boolean, System.DateTime, Int32, Int32, System.String):OutHeaders", new ArrayOfObjectSerializer3());
				hashtable.Add("Candela.Online_Activation.Testing_Service:System.String CandelaReleaseInfo(System.String):Response", new ArrayOfObjectSerializer237());
				hashtable.Add("Candela.HOWebService.Service:Int32 NextGiftCardNo(Int32):InHeaders", new ArrayOfObjectSerializer42());
				hashtable.Add("Candela.HOWebService.Service:Boolean InsertGiftCardDataForRedemption(Candela.HOWebService.GftCardList[], Int32, System.String, System.DateTime, Int32):Response", new ArrayOfObjectSerializer101());
				hashtable.Add("Candela.HOWebService.Service:System.String GetCompanyInfo()", new ArrayOfObjectSerializer76());
				hashtable.Add("Candela.HOWebService.Service:System.String GetLicenseKey():OutHeaders", new ArrayOfObjectSerializer75());
				hashtable.Add("Candela.HOWebService.Service:System.String GenerateGiftCardByLoyaltyPoint(Candela.HOWebService.GiftCardGenerationService[])", new ArrayOfObjectSerializer32());
				hashtable.Add("Candela.HOWebService.Service:System.Data.DataTable GetSaleItems_ItemLevel(Int32, Int32, Boolean, Boolean, Int32):InHeaders", new ArrayOfObjectSerializer162());
				hashtable.Add("Candela.OLoad.oneloadpartnterService:Candela.OLoad.MESSAGE_RESPONSE4 buyVoucher(Candela.OLoad.MESSAGE_REQUEST2):InHeaders", new ArrayOfObjectSerializer226());
				hashtable.Add("Candela.OLoad.oneloadpartnterServiceWse:Candela.OLoad.MESSAGE_RESPONSE6 getBalance(Candela.OLoad.MESSAGE_REQUEST4):OutHeaders", new ArrayOfObjectSerializer215());
				hashtable.Add("Candela.OLoad.oneloadpartnterService:Candela.OLoad.MESSAGE_RESPONSE5 authenticate(Candela.OLoad.MESSAGE_REQUEST3):InHeaders", new ArrayOfObjectSerializer230());
				hashtable.Add("Candela.HOWebService.Service:System.String GenerateGiftCardByLoyaltyPoint(Candela.HOWebService.GiftCardGenerationService[]):OutHeaders", new ArrayOfObjectSerializer35());
				hashtable.Add("Candela.HOWebService.Service:Boolean IsValidateForSaveTags(Candela.HOWebService.RFIDMappingDetail[]):OutHeaders", new ArrayOfObjectSerializer23());
				hashtable.Add("Candela.Online_Activation.Testing_Service:System.String GetData(Int32, Boolean)", new ArrayOfObjectSerializer244());
				hashtable.Add("Candela.HOWebService.Service:Int32 QuickDefineTourCompany(Int32, Int32, System.String, System.String, System.String, System.String, System.String, System.String, System.String, Int32, System.String, Boolean, System.DateTime, Int32):InHeaders", new ArrayOfObjectSerializer122());
				hashtable.Add("Candela.OLoad.oneloadpartnterServiceWse:Candela.OLoad.MESSAGE_RESPONSE6 getBalance(Candela.OLoad.MESSAGE_REQUEST4)", new ArrayOfObjectSerializer212());
				hashtable.Add("Candela.HOWebService.Service:System.String GetDataLogCount(Int32, Int64, Int32):OutHeaders", new ArrayOfObjectSerializer55());
				hashtable.Add("Candela.HOWebService.Service:Candela.HOWebService.DataLog[] FetchDataLog(Int32, Int64):OutHeaders", new ArrayOfObjectSerializer175());
				hashtable.Add("Candela.Online_Activation.Testing_Service:Candela.Online_Activation.MySqlConnection EstablishDBConnection():Response", new ArrayOfObjectSerializer253());
				hashtable.Add("Candela.HOWebService.Service:System.String GenerateGiftCardByLoyaltyPoint(Candela.HOWebService.GiftCardGenerationService[]):Response", new ArrayOfObjectSerializer33());
				hashtable.Add("Candela.HOWebService.Service:System.Data.DataTable IsValidCustOnReturn(Int32, Int32)", new ArrayOfObjectSerializer144());
				hashtable.Add("Candela.HOWebService.Service:System.Data.DataTable GetMissingRecords(System.String, System.String, System.String):InHeaders", new ArrayOfObjectSerializer66());
				hashtable.Add("Candela.OLoad.oneloadpartnterService:Candela.OLoad.MESSAGE_RESPONSE getDenomination(Candela.OLoad.MESSAGE_REQUEST):InHeaders", new ArrayOfObjectSerializer218());
				hashtable.Add("Candela.HOWebService.Service:Int32 QuickDefineTourLeader(Int32, Int32, System.String, System.String, System.String, System.String, Int32, System.String, Boolean, System.DateTime, Int32, Int32, System.String):InHeaders", new ArrayOfObjectSerializer126());
				hashtable.Add("Candela.Online_Activation.Testing_Service:System.String GetData(Int32, Boolean):OutHeaders", new ArrayOfObjectSerializer247());
				hashtable.Add("Candela.HOWebService.Service:System.String GetLicenseKey()", new ArrayOfObjectSerializer72());
				hashtable.Add("Candela.Online_Activation.Testing_Service:Boolean RegisterKey(System.String, System.String):Response", new ArrayOfObjectSerializer273());
				hashtable.Add("Candela.HOWebService.Service:Int64 getCustomerCreditLimit(Int32, Int32):OutHeaders", new ArrayOfObjectSerializer19());
				hashtable.Add("Candela.HOWebService.Service:System.Data.DataTable GetCustomerPoints(Int32, Int32)", new ArrayOfObjectSerializer192());
				hashtable.Add("Candela.OLoad.oneloadpartnterServiceWse:Candela.OLoad.MESSAGE_RESPONSE getDenomination(Candela.OLoad.MESSAGE_REQUEST):Response", new ArrayOfObjectSerializer197());
				hashtable.Add("Candela.HOWebService.Service:Boolean InsertPointsRedemption(Candela.HOWebService.PointsRedemption)", new ArrayOfObjectSerializer48());
				hashtable.Add("Candela.HOWebService.Service:Candela.HOWebService.DataLog[] FetchDataLog(Int32, Int64, Int32):Response", new ArrayOfObjectSerializer177());
				hashtable.Add("Candela.HOWebService.Service:System.String ConfirmWebOrder(System.String):InHeaders", new ArrayOfObjectSerializer98());
				hashtable.Add("Candela.HOWebService.Service:System.Data.DataTable GetCustomerPoints(System.String):InHeaders", new ArrayOfObjectSerializer190());
				hashtable.Add("Candela.HOWebService.Service:System.Data.DataTable GetSaleItems_ItemLevel(Int32, Int32, Boolean, Boolean, Int32):OutHeaders", new ArrayOfObjectSerializer163());
				hashtable.Add("Candela.Online_Activation.Testing_Service:Candela.Online_Activation.MySqlConnection EstablishDBConnection()", new ArrayOfObjectSerializer252());
				hashtable.Add("Candela.OLoad.oneloadpartnterServiceWse:Candela.OLoad.MESSAGE_RESPONSE2 getServiceProvider(Candela.OLoad.MESSAGE_REQUEST1):InHeaders", new ArrayOfObjectSerializer202());
				hashtable.Add("Candela.HOWebService.Service:System.String UpdatePinCode(Int32, Int32, System.String, System.String, System.String, System.String, System.String, Boolean):InHeaders", new ArrayOfObjectSerializer110());
				hashtable.Add("Candela.HOWebService.Service:System.String GetLicenseKey():Response", new ArrayOfObjectSerializer73());
				hashtable.Add("Candela.Online_Activation.Testing_Service:Boolean ActivateKey(System.String):InHeaders", new ArrayOfObjectSerializer278());
				hashtable.Add("Candela.HOWebService.Service:Int32 QuickDefineTourBusDriver(Int32, Int32, System.String, System.String, System.String, System.String, Int32, System.String, Boolean, System.DateTime, Int32, Int32, System.String):OutHeaders", new ArrayOfObjectSerializer7());
				hashtable.Add("Candela.HOWebService.Service:System.String GetCompanyInfo():Response", new ArrayOfObjectSerializer77());
				hashtable.Add("Candela.HOWebService.Service:System.String GetServiceVersionHO():InHeaders", new ArrayOfObjectSerializer166());
				hashtable.Add("Candela.HOWebService.Service:System.Data.DataTable GetMissingRecords(System.String, System.String, System.String):Response", new ArrayOfObjectSerializer65());
				hashtable.Add("Candela.HOWebService.Service:System.Data.DataTable SearchProducts(Int64, System.String)", new ArrayOfObjectSerializer180());
				hashtable.Add("Candela.HOWebService.Service:System.String GetServiceVersionHO():OutHeaders", new ArrayOfObjectSerializer167());
				hashtable.Add("Candela.Online_Activation.Testing_Service:System.Data.DataTable getKeyData(System.String)", new ArrayOfObjectSerializer260());
				hashtable.Add("Candela.HOWebService.Service:Int32 QuickDefineTourGuide(Int32, Int32, System.String, System.String, System.String, System.String, Int32, System.String, Boolean, System.DateTime, Int32, Int32, System.String):Response", new ArrayOfObjectSerializer1());
				hashtable.Add("Candela.HOWebService.Service:System.Data.DataTable GetCustomerPoints(Int32, Int32):OutHeaders", new ArrayOfObjectSerializer195());
				hashtable.Add("Candela.HOWebService.Service:System.String getCustomerAgainstInvoice(Int32, Int32):Response", new ArrayOfObjectSerializer153());
				hashtable.Add("Candela.HOWebService.Service:System.Data.DataTable isValidPaymentMode(Int32, Int32)", new ArrayOfObjectSerializer140());
				hashtable.Add("Candela.HOWebService.Service:System.String getCustomerAgainstInvoice(Int32, Int32)", new ArrayOfObjectSerializer152());
				hashtable.Add("Candela.Online_Activation.Testing_Service:Boolean ReleaseUpdate(System.String, System.String, System.String, System.String, System.String, System.String)", new ArrayOfObjectSerializer284());
				hashtable.Add("Candela.Online_Activation.Testing_Service:System.String ExpiryDateUpdation(System.String):OutHeaders", new ArrayOfObjectSerializer283());
				hashtable.Add("Candela.Online_Activation.Testing_Service:System.String getKeyData_old(System.String):Response", new ArrayOfObjectSerializer257());
				hashtable.Add("Candela.Online_Activation.Testing_Service:Boolean ActivateAndRegisterKey(System.String, System.String, System.String):Response", new ArrayOfObjectSerializer269());
				hashtable.Add("Candela.HOWebService.Service:Boolean InsertGiftCardData(Int32, Int32, Int32, System.String, System.DateTime, System.Decimal, Int32):OutHeaders", new ArrayOfObjectSerializer95());
				hashtable.Add("Candela.HOWebService.Service:Double IsValidForReturn(Int32, Int32, Int32, Int32):Response", new ArrayOfObjectSerializer137());
				hashtable.Add("Candela.HOWebService.Service:System.Data.DataTable GetCustomerPoints(System.String)", new ArrayOfObjectSerializer188());
				hashtable.Add("Candela.Online_Activation.Testing_Service:Boolean RegisterKey(System.String, System.String):OutHeaders", new ArrayOfObjectSerializer275());
				hashtable.Add("Candela.Online_Activation.Testing_Service:System.String getKeyData_old(System.String):InHeaders", new ArrayOfObjectSerializer258());
				hashtable.Add("Candela.HOWebService.Service:System.String HelloWorld()", new ArrayOfObjectSerializer128());
				hashtable.Add("Candela.OLoad.oneloadpartnterServiceWse:Candela.OLoad.MESSAGE_RESPONSE6 getBalance(Candela.OLoad.MESSAGE_REQUEST4):InHeaders", new ArrayOfObjectSerializer214());
				hashtable.Add("Candela.HOWebService.Service:Int32 AddCoupanDiscountByLoyaltyPoint(Candela.HOWebService.DiscountCouponsByPoints):Response", new ArrayOfObjectSerializer29());
				hashtable.Add("Candela.Online_Activation.Testing_Service:System.String UpdateLicenseInfoInCandela(System.String, System.String, System.String):OutHeaders", new ArrayOfObjectSerializer291());
				hashtable.Add("Candela.HOWebService.Service:System.Data.DataTable GetMissingRecords(System.String, System.String, System.String)", new ArrayOfObjectSerializer64());
				hashtable.Add("Candela.HOWebService.Service:System.Data.DataTable GetMissingRecords(System.String, System.String, System.String):OutHeaders", new ArrayOfObjectSerializer67());
				hashtable.Add("Candela.HOWebService.Service:System.String SaleGiftCard(Int32, Int32, System.Decimal, System.Decimal, System.Decimal, Int32, System.String, System.Data.DataTable, System.String, Int32):Response", new ArrayOfObjectSerializer37());
				hashtable.Add("Candela.HOWebService.Service:Int32 QuickDefineTourBusDriver(Int32, Int32, System.String, System.String, System.String, System.String, Int32, System.String, Boolean, System.DateTime, Int32, Int32, System.String):Response", new ArrayOfObjectSerializer5());
				hashtable.Add("Candela.OLoad.oneloadpartnterServiceWse:Candela.OLoad.MESSAGE_RESPONSE4 buyVoucher(Candela.OLoad.MESSAGE_REQUEST2)", new ArrayOfObjectSerializer204());
				hashtable.Add("Candela.HOWebService.Service:Int32 QuickDefineTourBusDriver(Int32, Int32, System.String, System.String, System.String, System.String, Int32, System.String, Boolean, System.DateTime, Int32, Int32, System.String):InHeaders", new ArrayOfObjectSerializer6());
				hashtable.Add("Candela.HOWebService.Service:Int64 GetTableRecordCount(System.String, Int32):InHeaders", new ArrayOfObjectSerializer58());
				hashtable.Add("Candela.HOWebService.Service:System.String GetServiceVersionHO()", new ArrayOfObjectSerializer164());
				hashtable.Add("Candela.HOWebService.Service:System.Data.DataTable SearchProducts(Int64, System.String, Int32):OutHeaders", new ArrayOfObjectSerializer187());
				hashtable.Add("Candela.HOWebService.Service:Double GetGiftCardBlnc(Int32):InHeaders", new ArrayOfObjectSerializer90());
				hashtable.Add("Candela.HOWebService.Service:System.String GetDataLogCount(Int32, Int64, Int32)", new ArrayOfObjectSerializer52());
				hashtable.Add("Candela.HOWebService.Service:System.Data.DataTable IsValidForReturn_WithDiscount(Int32, Int32, Int32, Int32)", new ArrayOfObjectSerializer156());
				hashtable.Add("Candela.HOWebService.Service:System.Data.DataTable isValidPaymentMode(Int32, Int32):InHeaders", new ArrayOfObjectSerializer142());
				hashtable.Add("Candela.HOWebService.Service:Boolean IsValidateForMissingRecords(Int32, System.String):OutHeaders", new ArrayOfObjectSerializer71());
				hashtable.Add("Candela.HOWebService.Service:Int32 QuickDefineTourCompany(Int32, Int32, System.String, System.String, System.String, System.String, System.String, System.String, System.String, Int32, System.String, Boolean, System.DateTime, Int32):OutHeaders", new ArrayOfObjectSerializer123());
				hashtable.Add("Candela.OLoad.oneloadpartnterService:Candela.OLoad.MESSAGE_RESPONSE6 getBalance(Candela.OLoad.MESSAGE_REQUEST4)", new ArrayOfObjectSerializer232());
				hashtable.Add("Candela.HOWebService.Service:Candela.HOWebService.DataLog[] FetchDataLog(Int32, Int64):Response", new ArrayOfObjectSerializer173());
				hashtable.Add("Candela.HOWebService.Service:Boolean InsertGiftCardDataForRedemption(Candela.HOWebService.GftCardList[], Int32, System.String, System.DateTime, Int32)", new ArrayOfObjectSerializer100());
				hashtable.Add("Candela.HOWebService.Service:Boolean InsertGiftCardData(Int32, Int32, Int32, System.String, System.DateTime, System.Decimal, Int32):Response", new ArrayOfObjectSerializer93());
				hashtable.Add("Candela.Online_Activation.Testing_Service:System.String GetData(Int32, Boolean):Response", new ArrayOfObjectSerializer245());
				hashtable.Add("Candela.HOWebService.Service:Int64 getCustomerCreditLimit(Int32, Int32)", new ArrayOfObjectSerializer16());
				hashtable.Add("Candela.HOWebService.Service:Candela.HOWebService.DataLog[] FetchDataLog(Int32, Int64, Int32):OutHeaders", new ArrayOfObjectSerializer179());
				hashtable.Add("Candela.Online_Activation.Testing_Service:System.String CandelaReleaseInfo(System.String)", new ArrayOfObjectSerializer236());
				hashtable.Add("Candela.Online_Activation.Testing_Service:System.String getKeyData_List(System.String):Response", new ArrayOfObjectSerializer265());
				hashtable.Add("Candela.HOWebService.Service:Boolean InsertGiftCardDataForRedemption(Candela.HOWebService.GftCardList[], Int32, System.String, System.DateTime, Int32):OutHeaders", new ArrayOfObjectSerializer103());
				hashtable.Add("Candela.OLoad.oneloadpartnterService:Candela.OLoad.MESSAGE_RESPONSE getDenomination(Candela.OLoad.MESSAGE_REQUEST)", new ArrayOfObjectSerializer216());
				hashtable.Add("Candela.Online_Activation.Testing_Service:Boolean ActivateAndRegisterKey(System.String, System.String, System.String):InHeaders", new ArrayOfObjectSerializer270());
				hashtable.Add("Candela.HOWebService.Service:System.Data.DataTable GetCustomerPoints(Int32, Int32):Response", new ArrayOfObjectSerializer193());
				hashtable.Add("Candela.HOWebService.Service:Boolean CheckCouponStatus(System.String, Int32):Response", new ArrayOfObjectSerializer45());
				hashtable.Add("Candela.HOWebService.Service:System.String ConfirmWebOrder(System.String)", new ArrayOfObjectSerializer96());
				hashtable.Add("Candela.HOWebService.Service:Boolean TransferDataLog(Candela.HOWebService.DataLog[]):InHeaders", new ArrayOfObjectSerializer170());
				hashtable.Add("Candela.HOWebService.Service:Boolean TransferDataLog(Candela.HOWebService.DataLog[])", new ArrayOfObjectSerializer168());
				hashtable.Add("Candela.HOWebService.Service:Int64 getCustomerCreditLimit(Int32, Int32):InHeaders", new ArrayOfObjectSerializer18());
				hashtable.Add("Candela.HOWebService.Service:System.String GetMaintenanceDate():InHeaders", new ArrayOfObjectSerializer82());
				hashtable.Add("Candela.Online_Activation.Testing_Service:Boolean ActivateKey(System.String):Response", new ArrayOfObjectSerializer277());
				hashtable.Add("Candela.HOWebService.Service:Boolean IsValidateForSaveTags(Candela.HOWebService.RFIDMappingDetail[]):InHeaders", new ArrayOfObjectSerializer22());
				hashtable.Add("Candela.HOWebService.Service:System.String GetPinCode(Int32, Int32):OutHeaders", new ArrayOfObjectSerializer115());
				hashtable.Add("Candela.HOWebService.Service:System.String GetSubscriptionDate():InHeaders", new ArrayOfObjectSerializer86());
				hashtable.Add("Candela.HOWebService.Service:System.Data.DataTable SearchProducts(Int64, System.String):Response", new ArrayOfObjectSerializer181());
				hashtable.Add("Candela.HOWebService.Service:System.String GetDataLogCount(Int32, Int64, Int32):InHeaders", new ArrayOfObjectSerializer54());
				hashtable.Add("Candela.HOWebService.Service:System.Data.DataTable GetSaleItems_ItemLevel(Int32, Int32, Boolean, Boolean, Int32):Response", new ArrayOfObjectSerializer161());
				hashtable.Add("Candela.Online_Activation.Testing_Service:System.String UpdateLicenseInfoInCandela(System.String, System.String, System.String)", new ArrayOfObjectSerializer288());
				hashtable.Add("Candela.HOWebService.Service:Int64 GetTableRecordCount(System.String, Int32):Response", new ArrayOfObjectSerializer57());
				hashtable.Add("Candela.Online_Activation.Testing_Service:System.String getCompanyName(System.String):Response", new ArrayOfObjectSerializer241());
				hashtable.Add("Candela.HOWebService.Service:System.String HelloWorld():Response", new ArrayOfObjectSerializer129());
				hashtable.Add("Candela.HOWebService.Service:System.String GetMaintenanceDate()", new ArrayOfObjectSerializer80());
				hashtable.Add("Candela.HOWebService.Service:Int32 QuickDefineTourCompany(Int32, Int32, System.String, System.String, System.String, System.String, System.String, System.String, System.String, Int32, System.String, Boolean, System.DateTime, Int32)", new ArrayOfObjectSerializer120());
				hashtable.Add("Candela.HOWebService.Service:System.Data.DataTable GetCustomerPointsandPin(System.String, System.String):InHeaders", new ArrayOfObjectSerializer106());
				hashtable.Add("Candela.HOWebService.Service:System.Data.DataTable GetCustomerPointsandPin(System.String, System.String)", new ArrayOfObjectSerializer104());
				hashtable.Add("Candela.HOWebService.Service:Double IsValidForReturn(Int32, Int32, Int32, Int32):OutHeaders", new ArrayOfObjectSerializer139());
				hashtable.Add("Candela.HOWebService.Service:Int32 QuickDefineTourLeader(Int32, Int32, System.String, System.String, System.String, System.String, Int32, System.String, Boolean, System.DateTime, Int32, Int32, System.String)", new ArrayOfObjectSerializer124());
				hashtable.Add("Candela.Online_Activation.Testing_Service:System.String ExpiryDateUpdation(System.String):Response", new ArrayOfObjectSerializer281());
				hashtable.Add("Candela.HOWebService.Service:Boolean IsValidInvoiceForReturn(Int32, Int32):InHeaders", new ArrayOfObjectSerializer150());
				hashtable.Add("Candela.HOWebService.Service:Double IsValidForReturn(Int32, Int32, Int32, Int32)", new ArrayOfObjectSerializer136());
				hashtable.Add("Candela.HOWebService.Service:System.String GenerateGiftCardByLoyaltyPoint(Candela.HOWebService.GiftCardGenerationService[]):InHeaders", new ArrayOfObjectSerializer34());
				hashtable.Add("Candela.HOWebService.Service:Boolean SaveMappedTags(Candela.HOWebService.RFIDMappingDetail[], System.String, Int32, Int32, System.String):InHeaders", new ArrayOfObjectSerializer26());
				hashtable.Add("Candela.OLoad.oneloadpartnterService:Candela.OLoad.MESSAGE_RESPONSE6 getBalance(Candela.OLoad.MESSAGE_REQUEST4):OutHeaders", new ArrayOfObjectSerializer235());
				hashtable.Add("Candela.OLoad.oneloadpartnterServiceWse:Candela.OLoad.MESSAGE_RESPONSE4 buyVoucher(Candela.OLoad.MESSAGE_REQUEST2):Response", new ArrayOfObjectSerializer205());
				hashtable.Add("Candela.HOWebService.Service:Int32 QuickDefineTourCompany(Int32, Int32, System.String, System.String, System.String, System.String, System.String, System.String, System.String, Int32, System.String, Boolean, System.DateTime, Int32):Response", new ArrayOfObjectSerializer121());
				hashtable.Add("Candela.OLoad.oneloadpartnterServiceWse:Candela.OLoad.MESSAGE_RESPONSE4 buyVoucher(Candela.OLoad.MESSAGE_REQUEST2):InHeaders", new ArrayOfObjectSerializer206());
				hashtable.Add("Candela.HOWebService.Service:Boolean CheckCouponStatus(System.String, Int32):InHeaders", new ArrayOfObjectSerializer46());
				hashtable.Add("Candela.Online_Activation.Testing_Service:System.String CandelaReleaseInfo(System.String):InHeaders", new ArrayOfObjectSerializer238());
				hashtable.Add("Candela.HOWebService.Service:Boolean UpdateComment(Int32, Int32, System.String):InHeaders", new ArrayOfObjectSerializer118());
				hashtable.Add("Candela.Online_Activation.Testing_Service:System.String CandelaReleases(System.String):OutHeaders", new ArrayOfObjectSerializer295());
				hashtable.Add("Candela.HOWebService.Service:Candela.HOWebService.DataLog[] FetchDataLog(Int32, Int64, Int32):InHeaders", new ArrayOfObjectSerializer178());
				hashtable.Add("Candela.HOWebService.Service:Boolean UpdateComment(Int32, Int32, System.String):Response", new ArrayOfObjectSerializer117());
				hashtable.Add("Candela.HOWebService.Service:Int32 NextGiftCardNo(Int32):OutHeaders", new ArrayOfObjectSerializer43());
				hashtable.Add("Candela.Online_Activation.Testing_Service:Candela.Online_Activation.CompositeType GetDataUsingDataContract(Candela.Online_Activation.CompositeType):OutHeaders", new ArrayOfObjectSerializer251());
				hashtable.Add("Candela.HOWebService.Service:System.String GetCommaSepratedIds(Int32, System.String, System.String, Int32, Int32)", new ArrayOfObjectSerializer60());
				hashtable.Add("Candela.HOWebService.Service:Boolean InsertPointsRedemption(Candela.HOWebService.PointsRedemption):InHeaders", new ArrayOfObjectSerializer50());
				hashtable.Add("Candela.HOWebService.Service:System.Data.DataTable SearchProducts(Int64, System.String, Int32)", new ArrayOfObjectSerializer184());
				hashtable.Add("Candela.HOWebService.Service:System.String GetMaintenanceDate():Response", new ArrayOfObjectSerializer81());
				hashtable.Add("Candela.Online_Activation.Testing_Service:Boolean ActivateAndRegisterKey(System.String, System.String, System.String):OutHeaders", new ArrayOfObjectSerializer271());
				hashtable.Add("Candela.Online_Activation.Testing_Service:System.String getKeyData_List(System.String)", new ArrayOfObjectSerializer264());
				hashtable.Add("Candela.HOWebService.Service:Int32 AddCoupanDiscountByLoyaltyPoint(Candela.HOWebService.DiscountCouponsByPoints)", new ArrayOfObjectSerializer28());
				hashtable.Add("Candela.HOWebService.Service:System.Data.DataTable IsValidForReturn_WithDiscount(Int32, Int32, Int32, Int32):OutHeaders", new ArrayOfObjectSerializer159());
				hashtable.Add("Candela.HOWebService.Service:System.Data.DataTable GetCustomerPoints(System.String):Response", new ArrayOfObjectSerializer189());
				hashtable.Add("Candela.Online_Activation.Testing_Service:Boolean ActivateAndRegisterKey(System.String, System.String, System.String)", new ArrayOfObjectSerializer268());
				hashtable.Add("Candela.HOWebService.Service:System.Data.DataTable IsValidCustOnReturn(Int32, Int32):Response", new ArrayOfObjectSerializer145());
				hashtable.Add("Candela.HOWebService.Service:System.String ConfirmWebOrder(System.String):Response", new ArrayOfObjectSerializer97());
				hashtable.Add("Candela.HOWebService.Service:System.Data.DataTable GetSaleItems_ItemLevel(Int32, Int32, Boolean, Boolean, Int32)", new ArrayOfObjectSerializer160());
				hashtable.Add("Candela.HOWebService.Service:Int64 getCustomerCreditLimit(Int32, Int32):Response", new ArrayOfObjectSerializer17());
				hashtable.Add("Candela.HOWebService.Service:System.String GetCompanyInfo():OutHeaders", new ArrayOfObjectSerializer79());
				hashtable.Add("Candela.HOWebService.Service:System.Data.DataTable isValidPaymentMode(Int32, Int32):OutHeaders", new ArrayOfObjectSerializer143());
				hashtable.Add("Candela.HOWebService.Service:Int32 NextGiftCardNo(Int32):Response", new ArrayOfObjectSerializer41());
				hashtable.Add("Candela.Online_Activation.Testing_Service:System.String CandelaReleases(System.String):Response", new ArrayOfObjectSerializer293());
				hashtable.Add("Candela.HOWebService.Service:Int64 GetMaxTransferedID(Int32):Response", new ArrayOfObjectSerializer133());
				hashtable.Add("Candela.Online_Activation.Testing_Service:Candela.Online_Activation.MySqlConnection EstablishDBConnection():InHeaders", new ArrayOfObjectSerializer254());
				hashtable.Add("Candela.Online_Activation.Testing_Service:System.String getKeyData_List(System.String):OutHeaders", new ArrayOfObjectSerializer267());
				hashtable.Add("Candela.HOWebService.Service:Boolean TransferDataLog(Candela.HOWebService.DataLog[]):OutHeaders", new ArrayOfObjectSerializer171());
				hashtable.Add("Candela.HOWebService.Service:Boolean IsValidateForMissingRecords(Int32, System.String)", new ArrayOfObjectSerializer68());
				hashtable.Add("Candela.OLoad.oneloadpartnterServiceWse:Candela.OLoad.MESSAGE_RESPONSE getDenomination(Candela.OLoad.MESSAGE_REQUEST)", new ArrayOfObjectSerializer196());
				hashtable.Add("Candela.HOWebService.Service:System.String HelloWorld():InHeaders", new ArrayOfObjectSerializer130());
				hashtable.Add("Candela.HOWebService.Service:Candela.HOWebService.DataLog[] FetchDataLog(Int32, Int64, Int32)", new ArrayOfObjectSerializer176());
				hashtable.Add("Candela.OLoad.oneloadpartnterService:Candela.OLoad.MESSAGE_RESPONSE5 authenticate(Candela.OLoad.MESSAGE_REQUEST3):Response", new ArrayOfObjectSerializer229());
				hashtable.Add("Candela.OLoad.oneloadpartnterServiceWse:Candela.OLoad.MESSAGE_RESPONSE4 buyVoucher(Candela.OLoad.MESSAGE_REQUEST2):OutHeaders", new ArrayOfObjectSerializer207());
				hashtable.Add("Candela.OLoad.oneloadpartnterService:Candela.OLoad.MESSAGE_RESPONSE getDenomination(Candela.OLoad.MESSAGE_REQUEST):OutHeaders", new ArrayOfObjectSerializer219());
				hashtable.Add("Candela.HOWebService.Service:System.Data.DataTable GetCustomerPoints(Int32, Int32):InHeaders", new ArrayOfObjectSerializer194());
				hashtable.Add("Candela.OLoad.oneloadpartnterService:Candela.OLoad.MESSAGE_RESPONSE4 buyVoucher(Candela.OLoad.MESSAGE_REQUEST2):Response", new ArrayOfObjectSerializer225());
				hashtable.Add("Candela.OLoad.oneloadpartnterService:Candela.OLoad.MESSAGE_RESPONSE2 getServiceProvider(Candela.OLoad.MESSAGE_REQUEST1)", new ArrayOfObjectSerializer220());
				hashtable.Add("Candela.HOWebService.Service:System.String GetServiceVersionHO():Response", new ArrayOfObjectSerializer165());
				hashtable.Add("Candela.HOWebService.Service:Int32 AddCoupanDiscountByLoyaltyPoint(Candela.HOWebService.DiscountCouponsByPoints):OutHeaders", new ArrayOfObjectSerializer31());
				hashtable.Add("Candela.HOWebService.Service:Double GetGiftCardBlnc(Int32):Response", new ArrayOfObjectSerializer89());
				hashtable.Add("Candela.HOWebService.Service:Candela.HOWebService.DataLog[] FetchDataLog(Int32, Int64):InHeaders", new ArrayOfObjectSerializer174());
				if (typedSerializers == null)
				{
					typedSerializers = hashtable;
				}
			}
			return typedSerializers;
		}
	}

	public override bool CanSerialize(Type type)
	{
		if (type == typeof(Service))
		{
			return true;
		}
		if (type == typeof(oneloadpartnterServiceWse))
		{
			return true;
		}
		if (type == typeof(oneloadpartnterService))
		{
			return true;
		}
		if (type == typeof(Testing_Service))
		{
			return true;
		}
		return false;
	}

	public override XmlSerializer GetSerializer(Type type)
	{
		return null;
	}
}
