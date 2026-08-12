using System.Data;
using System.Xml;
using System.Xml.Serialization;
using Candela.HOWebService;
using Candela.OLoad;
using Candela.Online_Activation;

namespace Microsoft.Xml.Serialization.GeneratedAssembly;

public class XmlSerializationReader1 : XmlSerializationReader
{
	private string id76_Item;

	private string id181_gftCardID;

	private string id219_RESPONSE_DATA;

	private string id134_Item;

	private string id74_IsValidCustOnReturnResponse;

	private string id36_Item;

	private string id22_NextGiftCardNoResponse;

	private string id99_WithPointValueResponse;

	private string id224_SERIAL_NUMBER;

	private string id112_GetDataResponse;

	private string id14_SaveMappedTagsResponse;

	private string id127_RegisterKeyResult;

	private string id67_HelloWorldResult;

	private string id107_CandelaReleaseInfoResponse;

	private string id159_ArrayOfDataLog;

	private string id110_getCompanyNameResponse;

	private string id94_SearchSKUWiseResult;

	private string id201_modified_date;

	private string id216_BoolValue;

	private string id21_SaleGiftCardResult;

	private string id220_BALANCE;

	private string id183_ActivityLog;

	private string id39_GetLicenseKeyResult;

	private string id196_Card_Gen_Date;

	private string id211_SQLType;

	private string id207_LogRef;

	private string id43_GetMaintenanceDateResult;

	private string id118_getKeyData_oldResponse;

	private string id63_QuickDefineTourCompanyResult;

	private string id175_TableName;

	private string id85_GetServiceVersionHOResult;

	private string id56_UpdatePinCodeResponse;

	private string id141_Item;

	private string id214_BatchNo;

	private string id75_IsValidCustOnReturnResult;

	private string id186_CardNo;

	private string id20_SaleGiftCardResponse;

	private string id203_ShopIDList;

	private string id104_Item;

	private string id88_FetchDataLogResponse;

	private string id190_Curr_Loc;

	private string id136_CandelaReleasesResponse;

	private string id51_ConfirmWebOrderResult;

	private string id100_WithPointValueResult;

	private string id212_CouponNo;

	private string id50_ConfirmWebOrderResponse;

	private string id24_CheckCouponStatusResponse;

	private string id147_Item;

	private string id120_getKeyDataResponse;

	private string id16_Item;

	private string id199_creation_date;

	private string id103_Item;

	private string id197_Card_Status;

	private string id105_Item;

	private string id155_Item;

	private string id151_ArrayOfRFIDMappingDetail;

	private string id158_GftCardList;

	private string id97_GetCustomerPointsResponse;

	private string id162_Item;

	private string id29_GetDataLogCountResult;

	private string id169_TotalToReceive;

	private string id222_DESCRIPTION;

	private string id38_GetLicenseKeyResponse;

	private string id121_getKeyDataResult;

	private string id144_ConnectionString;

	private string id90_DataLog;

	private string id142_Site;

	private string id139_Item;

	private string id114_Item;

	private string id125_ActivateAndRegisterKeyResult;

	private string id208_RefType;

	private string id174_SqlStatement;

	private string id198_created_by;

	private string id171_Status;

	private string id168_AMOUNT;

	private string id26_InsertPointsRedemptionResponse;

	private string id40_GetCompanyInfoResponse;

	private string id152_RFIDMappingDetail;

	private string id117_EstablishDBConnectionResult;

	private string id9_getDBNameResult;

	private string id146_CompositeType;

	private string id30_GetTableRecordCountResponse;

	private string id130_ExpiryDateUpdationResponse;

	private string id12_IsValidateForSaveTagsResponse;

	private string id27_InsertPointsRedemptionResult;

	private string id96_SearchByProductResult;

	private string id71_IsValidForReturnResult;

	private string id80_Item;

	private string id111_getCompanyNameResult;

	private string id70_IsValidForReturnResponse;

	private string id54_Item;

	private string id192_No_of_gift_card;

	private string id6_Item;

	private string id160_Item;

	private string id101_MESSAGE_RESPONSE;

	private string id205_FormAction;

	private string id83_GetSaleItems_ItemLevelResult;

	private string id119_getKeyData_oldResult;

	private string id109_CandelaReleaseInfoResult;

	private string id193_is_Fixed_den;

	private string id87_TransferDataLogResult;

	private string id177_TimeStamp;

	private string id115_GetDataUsingDataContractResult;

	private string id1_QuickDefineTourGuideResponse;

	private string id92_WithBatchSizeResult;

	private string id13_IsValidateForSaveTagsResult;

	private string id55_GetCustomerPointsandPinResult;

	private string id122_getKeyData_ListResponse;

	private string id178_ExecutionSequence;

	private string id210_SQL;

	private string id223_VOUCHER_NUMBER;

	private string id89_FetchDataLogResult;

	private string id225_TRANSACTION_ID;

	private string id195_Ref_no;

	private string id19_Item;

	private string id7_QuickDefineTourTransportResult;

	private string id140___identity;

	private string id163_COMPANIES_LIST;

	private string id113_GetDataResult;

	private string id143_Item;

	private string id226_TRANSACTION_DATE;

	private string id73_isValidPaymentModeResult;

	private string id57_UpdatePinCodeResult;

	private string id77_IsValidInvoiceForReturnResult;

	private string id84_GetServiceVersionHOResponse;

	private string id28_GetDataLogCountResponse;

	private string id167_COMPANY_TYPE;

	private string id82_GetSaleItems_ItemLevelResponse;

	private string id137_CandelaReleasesResult;

	private string id128_ActivateKeyResponse;

	private string id182_GftCardNo;

	private string id106_Item;

	private string id2_httpwwwlumensoftbiz;

	private string id172_UserID;

	private string id11_getCustomerCreditLimitResult;

	private string id32_GetCommaSepratedIdsResponse;

	private string id64_QuickDefineTourLeaderResponse;

	private string id49_InsertGiftCardDataResult;

	private string id133_ReleaseUpdateResult;

	private string id60_UpdateCommentResponse;

	private string id161_DENOMINATIONS;

	private string id91_WithBatchSizeResponse;

	private string id184_MemberName;

	private string id59_GetPinCodeResult;

	private string id173_ShopIDs;

	private string id191_Card_Type_id;

	private string id47_GetGiftCardBlncResult;

	private string id164_Item;

	private string id79_Item;

	private string id58_GetPinCodeResponse;

	private string id66_HelloWorldResponse;

	private string id37_Item;

	private string id34_GetMissingRecordsResponse;

	private string id179_ID;

	private string id204_ScreenTitle;

	private string id4_Item;

	private string id149_Component;

	private string id218_HEADER;

	private string id126_RegisterKeyResponse;

	private string id188_Batch_No;

	private string id170_ShopID;

	private string id10_getCustomerCreditLimitResponse;

	private string id41_GetCompanyInfoResult;

	private string id154_CouponNoDetail;

	private string id185_PhoneMobile;

	private string id221_RESPONSE_CODE;

	private string id44_GetSubscriptionDateResponse;

	private string id148_MarshalByRefObject;

	private string id86_TransferDataLogResponse;

	private string id189_Shop_Id;

	private string id48_InsertGiftCardDataResponse;

	private string id33_GetCommaSepratedIdsResult;

	private string id217_StringValue;

	private string id213_RFID;

	private string id180_gftCardAmt;

	private string id166_COMPANY_SHORT_NAME;

	private string id8_getDBNameResponse;

	private string id153_ArrayOfCouponNoDetail;

	private string id215_ExpiryDate;

	private string id187_Alternate_Card_No;

	private string id42_GetMaintenanceDateResponse;

	private string id17_Item;

	private string id108_httptempuriorg;

	private string id131_ExpiryDateUpdationResult;

	private string id25_CheckCouponStatusResult;

	private string id132_ReleaseUpdateResponse;

	private string id202_LogID;

	private string id46_GetGiftCardBlncResponse;

	private string id5_QuickDefineTourBusDriverResult;

	private string id145_Item;

	private string id129_ActivateKeyResult;

	private string id165_COMPANY_NAME;

	private string id176_SqlType;

	private string id150_DbConnection;

	private string id156_GiftCardGenerationService;

	private string id69_GetMaxTransferedIDResult;

	private string id35_GetMissingRecordsResult;

	private string id45_GetSubscriptionDateResult;

	private string id72_isValidPaymentModeResponse;

	private string id209_LogGroup;

	private string id53_Item;

	private string id200_modified_by;

	private string id93_SearchSKUWiseResponse;

	private string id138_MySqlConnection;

	private string id194_Amount;

	private string id61_UpdateCommentResult;

	private string id68_GetMaxTransferedIDResponse;

	private string id116_EstablishDBConnectionResponse;

	private string id78_Item;

	private string id3_QuickDefineTourGuideResult;

	private string id65_QuickDefineTourLeaderResult;

	private string id157_ArrayOfGftCardList;

	private string id15_SaveMappedTagsResult;

	private string id123_getKeyData_ListResult;

	private string id124_ActivateAndRegisterKeyResponse;

	private string id98_GetCustomerPointsResult;

	private string id95_SearchByProductResponse;

	private string id31_GetTableRecordCountResult;

	private string id52_Item;

	private string id23_NextGiftCardNoResult;

	private string id206_LogDate;

	private string id62_QuickDefineTourCompanyResponse;

	private string id18_Item;

	private string id81_Item;

	private string id135_Item;

	private string id102_Item;

	public object[] Read54_QuickDefineTourGuideResponse()
	{
		base.Reader.MoveToContent();
		object[] array = new object[1] { 0 };
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.IsStartElement(id1_QuickDefineTourGuideResponse, id2_httpwwwlumensoftbiz))
			{
				bool[] array2 = new bool[1];
				if (base.Reader.IsEmptyElement)
				{
					base.Reader.Skip();
					base.Reader.MoveToContent();
					continue;
				}
				base.Reader.ReadStartElement();
				base.Reader.MoveToContent();
				int whileIterations2 = 0;
				int readerCount2 = base.ReaderCount;
				while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
				{
					if (base.Reader.NodeType == XmlNodeType.Element)
					{
						if (!array2[0] && (object)base.Reader.LocalName == id3_QuickDefineTourGuideResult && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
						{
							array[0] = XmlConvert.ToInt32(base.Reader.ReadElementString());
							array2[0] = true;
						}
						else
						{
							UnknownNode(array, "http://www.lumensoft.biz/:QuickDefineTourGuideResult");
						}
					}
					else
					{
						UnknownNode(array, "http://www.lumensoft.biz/:QuickDefineTourGuideResult");
					}
					base.Reader.MoveToContent();
					CheckReaderCount(ref whileIterations2, ref readerCount2);
				}
				ReadEndElement();
			}
			else
			{
				UnknownNode(null, "http://www.lumensoft.biz/:QuickDefineTourGuideResponse");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read55_Item()
	{
		base.Reader.MoveToContent();
		object[] array = new object[0];
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				UnknownNode(array, "");
			}
			else
			{
				UnknownNode(array, "");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read56_Item()
	{
		base.Reader.MoveToContent();
		object[] array = new object[1] { 0 };
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.IsStartElement(id4_Item, id2_httpwwwlumensoftbiz))
			{
				bool[] array2 = new bool[1];
				if (base.Reader.IsEmptyElement)
				{
					base.Reader.Skip();
					base.Reader.MoveToContent();
					continue;
				}
				base.Reader.ReadStartElement();
				base.Reader.MoveToContent();
				int whileIterations2 = 0;
				int readerCount2 = base.ReaderCount;
				while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
				{
					if (base.Reader.NodeType == XmlNodeType.Element)
					{
						if (!array2[0] && (object)base.Reader.LocalName == id5_QuickDefineTourBusDriverResult && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
						{
							array[0] = XmlConvert.ToInt32(base.Reader.ReadElementString());
							array2[0] = true;
						}
						else
						{
							UnknownNode(array, "http://www.lumensoft.biz/:QuickDefineTourBusDriverResult");
						}
					}
					else
					{
						UnknownNode(array, "http://www.lumensoft.biz/:QuickDefineTourBusDriverResult");
					}
					base.Reader.MoveToContent();
					CheckReaderCount(ref whileIterations2, ref readerCount2);
				}
				ReadEndElement();
			}
			else
			{
				UnknownNode(null, "http://www.lumensoft.biz/:QuickDefineTourBusDriverResponse");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read57_Item()
	{
		base.Reader.MoveToContent();
		object[] array = new object[0];
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				UnknownNode(array, "");
			}
			else
			{
				UnknownNode(array, "");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read58_Item()
	{
		base.Reader.MoveToContent();
		object[] array = new object[1] { 0 };
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.IsStartElement(id6_Item, id2_httpwwwlumensoftbiz))
			{
				bool[] array2 = new bool[1];
				if (base.Reader.IsEmptyElement)
				{
					base.Reader.Skip();
					base.Reader.MoveToContent();
					continue;
				}
				base.Reader.ReadStartElement();
				base.Reader.MoveToContent();
				int whileIterations2 = 0;
				int readerCount2 = base.ReaderCount;
				while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
				{
					if (base.Reader.NodeType == XmlNodeType.Element)
					{
						if (!array2[0] && (object)base.Reader.LocalName == id7_QuickDefineTourTransportResult && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
						{
							array[0] = XmlConvert.ToInt32(base.Reader.ReadElementString());
							array2[0] = true;
						}
						else
						{
							UnknownNode(array, "http://www.lumensoft.biz/:QuickDefineTourTransportResult");
						}
					}
					else
					{
						UnknownNode(array, "http://www.lumensoft.biz/:QuickDefineTourTransportResult");
					}
					base.Reader.MoveToContent();
					CheckReaderCount(ref whileIterations2, ref readerCount2);
				}
				ReadEndElement();
			}
			else
			{
				UnknownNode(null, "http://www.lumensoft.biz/:QuickDefineTourTransportResponse");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read59_Item()
	{
		base.Reader.MoveToContent();
		object[] array = new object[0];
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				UnknownNode(array, "");
			}
			else
			{
				UnknownNode(array, "");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read60_getDBNameResponse()
	{
		base.Reader.MoveToContent();
		object[] array = new object[1];
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.IsStartElement(id8_getDBNameResponse, id2_httpwwwlumensoftbiz))
			{
				bool[] array2 = new bool[1];
				if (base.Reader.IsEmptyElement)
				{
					base.Reader.Skip();
					base.Reader.MoveToContent();
					continue;
				}
				base.Reader.ReadStartElement();
				base.Reader.MoveToContent();
				int whileIterations2 = 0;
				int readerCount2 = base.ReaderCount;
				while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
				{
					if (base.Reader.NodeType == XmlNodeType.Element)
					{
						if (!array2[0] && (object)base.Reader.LocalName == id9_getDBNameResult && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
						{
							array[0] = base.Reader.ReadElementString();
							array2[0] = true;
						}
						else
						{
							UnknownNode(array, "http://www.lumensoft.biz/:getDBNameResult");
						}
					}
					else
					{
						UnknownNode(array, "http://www.lumensoft.biz/:getDBNameResult");
					}
					base.Reader.MoveToContent();
					CheckReaderCount(ref whileIterations2, ref readerCount2);
				}
				ReadEndElement();
			}
			else
			{
				UnknownNode(null, "http://www.lumensoft.biz/:getDBNameResponse");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read61_getDBNameResponseOutHeaders()
	{
		base.Reader.MoveToContent();
		object[] array = new object[0];
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				UnknownNode(array, "");
			}
			else
			{
				UnknownNode(array, "");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read62_getCustomerCreditLimitResponse()
	{
		base.Reader.MoveToContent();
		object[] array = new object[1] { 0L };
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.IsStartElement(id10_getCustomerCreditLimitResponse, id2_httpwwwlumensoftbiz))
			{
				bool[] array2 = new bool[1];
				if (base.Reader.IsEmptyElement)
				{
					base.Reader.Skip();
					base.Reader.MoveToContent();
					continue;
				}
				base.Reader.ReadStartElement();
				base.Reader.MoveToContent();
				int whileIterations2 = 0;
				int readerCount2 = base.ReaderCount;
				while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
				{
					if (base.Reader.NodeType == XmlNodeType.Element)
					{
						if (!array2[0] && (object)base.Reader.LocalName == id11_getCustomerCreditLimitResult && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
						{
							array[0] = XmlConvert.ToInt64(base.Reader.ReadElementString());
							array2[0] = true;
						}
						else
						{
							UnknownNode(array, "http://www.lumensoft.biz/:getCustomerCreditLimitResult");
						}
					}
					else
					{
						UnknownNode(array, "http://www.lumensoft.biz/:getCustomerCreditLimitResult");
					}
					base.Reader.MoveToContent();
					CheckReaderCount(ref whileIterations2, ref readerCount2);
				}
				ReadEndElement();
			}
			else
			{
				UnknownNode(null, "http://www.lumensoft.biz/:getCustomerCreditLimitResponse");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read63_Item()
	{
		base.Reader.MoveToContent();
		object[] array = new object[0];
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				UnknownNode(array, "");
			}
			else
			{
				UnknownNode(array, "");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read64_IsValidateForSaveTagsResponse()
	{
		base.Reader.MoveToContent();
		object[] array = new object[1] { false };
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.IsStartElement(id12_IsValidateForSaveTagsResponse, id2_httpwwwlumensoftbiz))
			{
				bool[] array2 = new bool[1];
				if (base.Reader.IsEmptyElement)
				{
					base.Reader.Skip();
					base.Reader.MoveToContent();
					continue;
				}
				base.Reader.ReadStartElement();
				base.Reader.MoveToContent();
				int whileIterations2 = 0;
				int readerCount2 = base.ReaderCount;
				while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
				{
					if (base.Reader.NodeType == XmlNodeType.Element)
					{
						if (!array2[0] && (object)base.Reader.LocalName == id13_IsValidateForSaveTagsResult && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
						{
							array[0] = XmlConvert.ToBoolean(base.Reader.ReadElementString());
							array2[0] = true;
						}
						else
						{
							UnknownNode(array, "http://www.lumensoft.biz/:IsValidateForSaveTagsResult");
						}
					}
					else
					{
						UnknownNode(array, "http://www.lumensoft.biz/:IsValidateForSaveTagsResult");
					}
					base.Reader.MoveToContent();
					CheckReaderCount(ref whileIterations2, ref readerCount2);
				}
				ReadEndElement();
			}
			else
			{
				UnknownNode(null, "http://www.lumensoft.biz/:IsValidateForSaveTagsResponse");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read65_Item()
	{
		base.Reader.MoveToContent();
		object[] array = new object[0];
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				UnknownNode(array, "");
			}
			else
			{
				UnknownNode(array, "");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read66_SaveMappedTagsResponse()
	{
		base.Reader.MoveToContent();
		object[] array = new object[1] { false };
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.IsStartElement(id14_SaveMappedTagsResponse, id2_httpwwwlumensoftbiz))
			{
				bool[] array2 = new bool[1];
				if (base.Reader.IsEmptyElement)
				{
					base.Reader.Skip();
					base.Reader.MoveToContent();
					continue;
				}
				base.Reader.ReadStartElement();
				base.Reader.MoveToContent();
				int whileIterations2 = 0;
				int readerCount2 = base.ReaderCount;
				while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
				{
					if (base.Reader.NodeType == XmlNodeType.Element)
					{
						if (!array2[0] && (object)base.Reader.LocalName == id15_SaveMappedTagsResult && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
						{
							array[0] = XmlConvert.ToBoolean(base.Reader.ReadElementString());
							array2[0] = true;
						}
						else
						{
							UnknownNode(array, "http://www.lumensoft.biz/:SaveMappedTagsResult");
						}
					}
					else
					{
						UnknownNode(array, "http://www.lumensoft.biz/:SaveMappedTagsResult");
					}
					base.Reader.MoveToContent();
					CheckReaderCount(ref whileIterations2, ref readerCount2);
				}
				ReadEndElement();
			}
			else
			{
				UnknownNode(null, "http://www.lumensoft.biz/:SaveMappedTagsResponse");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read67_Item()
	{
		base.Reader.MoveToContent();
		object[] array = new object[0];
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				UnknownNode(array, "");
			}
			else
			{
				UnknownNode(array, "");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read68_Item()
	{
		base.Reader.MoveToContent();
		object[] array = new object[1] { 0 };
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.IsStartElement(id16_Item, id2_httpwwwlumensoftbiz))
			{
				bool[] array2 = new bool[1];
				if (base.Reader.IsEmptyElement)
				{
					base.Reader.Skip();
					base.Reader.MoveToContent();
					continue;
				}
				base.Reader.ReadStartElement();
				base.Reader.MoveToContent();
				int whileIterations2 = 0;
				int readerCount2 = base.ReaderCount;
				while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
				{
					if (base.Reader.NodeType == XmlNodeType.Element)
					{
						if (!array2[0] && (object)base.Reader.LocalName == id17_Item && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
						{
							array[0] = XmlConvert.ToInt32(base.Reader.ReadElementString());
							array2[0] = true;
						}
						else
						{
							UnknownNode(array, "http://www.lumensoft.biz/:AddCoupanDiscountByLoyaltyPointResult");
						}
					}
					else
					{
						UnknownNode(array, "http://www.lumensoft.biz/:AddCoupanDiscountByLoyaltyPointResult");
					}
					base.Reader.MoveToContent();
					CheckReaderCount(ref whileIterations2, ref readerCount2);
				}
				ReadEndElement();
			}
			else
			{
				UnknownNode(null, "http://www.lumensoft.biz/:AddCoupanDiscountByLoyaltyPointResponse");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read69_Item()
	{
		base.Reader.MoveToContent();
		object[] array = new object[0];
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				UnknownNode(array, "");
			}
			else
			{
				UnknownNode(array, "");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read70_Item()
	{
		base.Reader.MoveToContent();
		object[] array = new object[1];
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.IsStartElement(id18_Item, id2_httpwwwlumensoftbiz))
			{
				bool[] array2 = new bool[1];
				if (base.Reader.IsEmptyElement)
				{
					base.Reader.Skip();
					base.Reader.MoveToContent();
					continue;
				}
				base.Reader.ReadStartElement();
				base.Reader.MoveToContent();
				int whileIterations2 = 0;
				int readerCount2 = base.ReaderCount;
				while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
				{
					if (base.Reader.NodeType == XmlNodeType.Element)
					{
						if (!array2[0] && (object)base.Reader.LocalName == id19_Item && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
						{
							array[0] = base.Reader.ReadElementString();
							array2[0] = true;
						}
						else
						{
							UnknownNode(array, "http://www.lumensoft.biz/:GenerateGiftCardByLoyaltyPointResult");
						}
					}
					else
					{
						UnknownNode(array, "http://www.lumensoft.biz/:GenerateGiftCardByLoyaltyPointResult");
					}
					base.Reader.MoveToContent();
					CheckReaderCount(ref whileIterations2, ref readerCount2);
				}
				ReadEndElement();
			}
			else
			{
				UnknownNode(null, "http://www.lumensoft.biz/:GenerateGiftCardByLoyaltyPointResponse");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read71_Item()
	{
		base.Reader.MoveToContent();
		object[] array = new object[0];
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				UnknownNode(array, "");
			}
			else
			{
				UnknownNode(array, "");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read72_SaleGiftCardResponse()
	{
		base.Reader.MoveToContent();
		object[] array = new object[1];
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.IsStartElement(id20_SaleGiftCardResponse, id2_httpwwwlumensoftbiz))
			{
				bool[] array2 = new bool[1];
				if (base.Reader.IsEmptyElement)
				{
					base.Reader.Skip();
					base.Reader.MoveToContent();
					continue;
				}
				base.Reader.ReadStartElement();
				base.Reader.MoveToContent();
				int whileIterations2 = 0;
				int readerCount2 = base.ReaderCount;
				while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
				{
					if (base.Reader.NodeType == XmlNodeType.Element)
					{
						if (!array2[0] && (object)base.Reader.LocalName == id21_SaleGiftCardResult && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
						{
							array[0] = base.Reader.ReadElementString();
							array2[0] = true;
						}
						else
						{
							UnknownNode(array, "http://www.lumensoft.biz/:SaleGiftCardResult");
						}
					}
					else
					{
						UnknownNode(array, "http://www.lumensoft.biz/:SaleGiftCardResult");
					}
					base.Reader.MoveToContent();
					CheckReaderCount(ref whileIterations2, ref readerCount2);
				}
				ReadEndElement();
			}
			else
			{
				UnknownNode(null, "http://www.lumensoft.biz/:SaleGiftCardResponse");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read73_SaleGiftCardResponseOutHeaders()
	{
		base.Reader.MoveToContent();
		object[] array = new object[0];
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				UnknownNode(array, "");
			}
			else
			{
				UnknownNode(array, "");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read74_NextGiftCardNoResponse()
	{
		base.Reader.MoveToContent();
		object[] array = new object[1] { 0 };
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.IsStartElement(id22_NextGiftCardNoResponse, id2_httpwwwlumensoftbiz))
			{
				bool[] array2 = new bool[1];
				if (base.Reader.IsEmptyElement)
				{
					base.Reader.Skip();
					base.Reader.MoveToContent();
					continue;
				}
				base.Reader.ReadStartElement();
				base.Reader.MoveToContent();
				int whileIterations2 = 0;
				int readerCount2 = base.ReaderCount;
				while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
				{
					if (base.Reader.NodeType == XmlNodeType.Element)
					{
						if (!array2[0] && (object)base.Reader.LocalName == id23_NextGiftCardNoResult && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
						{
							array[0] = XmlConvert.ToInt32(base.Reader.ReadElementString());
							array2[0] = true;
						}
						else
						{
							UnknownNode(array, "http://www.lumensoft.biz/:NextGiftCardNoResult");
						}
					}
					else
					{
						UnknownNode(array, "http://www.lumensoft.biz/:NextGiftCardNoResult");
					}
					base.Reader.MoveToContent();
					CheckReaderCount(ref whileIterations2, ref readerCount2);
				}
				ReadEndElement();
			}
			else
			{
				UnknownNode(null, "http://www.lumensoft.biz/:NextGiftCardNoResponse");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read75_Item()
	{
		base.Reader.MoveToContent();
		object[] array = new object[0];
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				UnknownNode(array, "");
			}
			else
			{
				UnknownNode(array, "");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read76_CheckCouponStatusResponse()
	{
		base.Reader.MoveToContent();
		object[] array = new object[1] { false };
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.IsStartElement(id24_CheckCouponStatusResponse, id2_httpwwwlumensoftbiz))
			{
				bool[] array2 = new bool[1];
				if (base.Reader.IsEmptyElement)
				{
					base.Reader.Skip();
					base.Reader.MoveToContent();
					continue;
				}
				base.Reader.ReadStartElement();
				base.Reader.MoveToContent();
				int whileIterations2 = 0;
				int readerCount2 = base.ReaderCount;
				while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
				{
					if (base.Reader.NodeType == XmlNodeType.Element)
					{
						if (!array2[0] && (object)base.Reader.LocalName == id25_CheckCouponStatusResult && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
						{
							array[0] = XmlConvert.ToBoolean(base.Reader.ReadElementString());
							array2[0] = true;
						}
						else
						{
							UnknownNode(array, "http://www.lumensoft.biz/:CheckCouponStatusResult");
						}
					}
					else
					{
						UnknownNode(array, "http://www.lumensoft.biz/:CheckCouponStatusResult");
					}
					base.Reader.MoveToContent();
					CheckReaderCount(ref whileIterations2, ref readerCount2);
				}
				ReadEndElement();
			}
			else
			{
				UnknownNode(null, "http://www.lumensoft.biz/:CheckCouponStatusResponse");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read77_Item()
	{
		base.Reader.MoveToContent();
		object[] array = new object[0];
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				UnknownNode(array, "");
			}
			else
			{
				UnknownNode(array, "");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read78_InsertPointsRedemptionResponse()
	{
		base.Reader.MoveToContent();
		object[] array = new object[1] { false };
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.IsStartElement(id26_InsertPointsRedemptionResponse, id2_httpwwwlumensoftbiz))
			{
				bool[] array2 = new bool[1];
				if (base.Reader.IsEmptyElement)
				{
					base.Reader.Skip();
					base.Reader.MoveToContent();
					continue;
				}
				base.Reader.ReadStartElement();
				base.Reader.MoveToContent();
				int whileIterations2 = 0;
				int readerCount2 = base.ReaderCount;
				while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
				{
					if (base.Reader.NodeType == XmlNodeType.Element)
					{
						if (!array2[0] && (object)base.Reader.LocalName == id27_InsertPointsRedemptionResult && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
						{
							array[0] = XmlConvert.ToBoolean(base.Reader.ReadElementString());
							array2[0] = true;
						}
						else
						{
							UnknownNode(array, "http://www.lumensoft.biz/:InsertPointsRedemptionResult");
						}
					}
					else
					{
						UnknownNode(array, "http://www.lumensoft.biz/:InsertPointsRedemptionResult");
					}
					base.Reader.MoveToContent();
					CheckReaderCount(ref whileIterations2, ref readerCount2);
				}
				ReadEndElement();
			}
			else
			{
				UnknownNode(null, "http://www.lumensoft.biz/:InsertPointsRedemptionResponse");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read79_Item()
	{
		base.Reader.MoveToContent();
		object[] array = new object[0];
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				UnknownNode(array, "");
			}
			else
			{
				UnknownNode(array, "");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read80_GetDataLogCountResponse()
	{
		base.Reader.MoveToContent();
		object[] array = new object[1];
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.IsStartElement(id28_GetDataLogCountResponse, id2_httpwwwlumensoftbiz))
			{
				bool[] array2 = new bool[1];
				if (base.Reader.IsEmptyElement)
				{
					base.Reader.Skip();
					base.Reader.MoveToContent();
					continue;
				}
				base.Reader.ReadStartElement();
				base.Reader.MoveToContent();
				int whileIterations2 = 0;
				int readerCount2 = base.ReaderCount;
				while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
				{
					if (base.Reader.NodeType == XmlNodeType.Element)
					{
						if (!array2[0] && (object)base.Reader.LocalName == id29_GetDataLogCountResult && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
						{
							array[0] = base.Reader.ReadElementString();
							array2[0] = true;
						}
						else
						{
							UnknownNode(array, "http://www.lumensoft.biz/:GetDataLogCountResult");
						}
					}
					else
					{
						UnknownNode(array, "http://www.lumensoft.biz/:GetDataLogCountResult");
					}
					base.Reader.MoveToContent();
					CheckReaderCount(ref whileIterations2, ref readerCount2);
				}
				ReadEndElement();
			}
			else
			{
				UnknownNode(null, "http://www.lumensoft.biz/:GetDataLogCountResponse");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read81_Item()
	{
		base.Reader.MoveToContent();
		object[] array = new object[0];
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				UnknownNode(array, "");
			}
			else
			{
				UnknownNode(array, "");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read82_GetTableRecordCountResponse()
	{
		base.Reader.MoveToContent();
		object[] array = new object[1] { 0L };
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.IsStartElement(id30_GetTableRecordCountResponse, id2_httpwwwlumensoftbiz))
			{
				bool[] array2 = new bool[1];
				if (base.Reader.IsEmptyElement)
				{
					base.Reader.Skip();
					base.Reader.MoveToContent();
					continue;
				}
				base.Reader.ReadStartElement();
				base.Reader.MoveToContent();
				int whileIterations2 = 0;
				int readerCount2 = base.ReaderCount;
				while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
				{
					if (base.Reader.NodeType == XmlNodeType.Element)
					{
						if (!array2[0] && (object)base.Reader.LocalName == id31_GetTableRecordCountResult && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
						{
							array[0] = XmlConvert.ToInt64(base.Reader.ReadElementString());
							array2[0] = true;
						}
						else
						{
							UnknownNode(array, "http://www.lumensoft.biz/:GetTableRecordCountResult");
						}
					}
					else
					{
						UnknownNode(array, "http://www.lumensoft.biz/:GetTableRecordCountResult");
					}
					base.Reader.MoveToContent();
					CheckReaderCount(ref whileIterations2, ref readerCount2);
				}
				ReadEndElement();
			}
			else
			{
				UnknownNode(null, "http://www.lumensoft.biz/:GetTableRecordCountResponse");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read83_Item()
	{
		base.Reader.MoveToContent();
		object[] array = new object[0];
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				UnknownNode(array, "");
			}
			else
			{
				UnknownNode(array, "");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read84_GetCommaSepratedIdsResponse()
	{
		base.Reader.MoveToContent();
		object[] array = new object[1];
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.IsStartElement(id32_GetCommaSepratedIdsResponse, id2_httpwwwlumensoftbiz))
			{
				bool[] array2 = new bool[1];
				if (base.Reader.IsEmptyElement)
				{
					base.Reader.Skip();
					base.Reader.MoveToContent();
					continue;
				}
				base.Reader.ReadStartElement();
				base.Reader.MoveToContent();
				int whileIterations2 = 0;
				int readerCount2 = base.ReaderCount;
				while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
				{
					if (base.Reader.NodeType == XmlNodeType.Element)
					{
						if (!array2[0] && (object)base.Reader.LocalName == id33_GetCommaSepratedIdsResult && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
						{
							array[0] = base.Reader.ReadElementString();
							array2[0] = true;
						}
						else
						{
							UnknownNode(array, "http://www.lumensoft.biz/:GetCommaSepratedIdsResult");
						}
					}
					else
					{
						UnknownNode(array, "http://www.lumensoft.biz/:GetCommaSepratedIdsResult");
					}
					base.Reader.MoveToContent();
					CheckReaderCount(ref whileIterations2, ref readerCount2);
				}
				ReadEndElement();
			}
			else
			{
				UnknownNode(null, "http://www.lumensoft.biz/:GetCommaSepratedIdsResponse");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read85_Item()
	{
		base.Reader.MoveToContent();
		object[] array = new object[0];
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				UnknownNode(array, "");
			}
			else
			{
				UnknownNode(array, "");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read86_GetMissingRecordsResponse()
	{
		base.Reader.MoveToContent();
		object[] array = new object[1];
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.IsStartElement(id34_GetMissingRecordsResponse, id2_httpwwwlumensoftbiz))
			{
				bool[] array2 = new bool[1];
				if (base.Reader.IsEmptyElement)
				{
					base.Reader.Skip();
					base.Reader.MoveToContent();
					continue;
				}
				base.Reader.ReadStartElement();
				base.Reader.MoveToContent();
				int whileIterations2 = 0;
				int readerCount2 = base.ReaderCount;
				while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
				{
					if (base.Reader.NodeType == XmlNodeType.Element)
					{
						if (!array2[0] && (object)base.Reader.LocalName == id35_GetMissingRecordsResult && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
						{
							array[0] = (DataTable)ReadSerializable(new DataTable());
							array2[0] = true;
						}
						else
						{
							UnknownNode(array, "http://www.lumensoft.biz/:GetMissingRecordsResult");
						}
					}
					else
					{
						UnknownNode(array, "http://www.lumensoft.biz/:GetMissingRecordsResult");
					}
					base.Reader.MoveToContent();
					CheckReaderCount(ref whileIterations2, ref readerCount2);
				}
				ReadEndElement();
			}
			else
			{
				UnknownNode(null, "http://www.lumensoft.biz/:GetMissingRecordsResponse");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read87_Item()
	{
		base.Reader.MoveToContent();
		object[] array = new object[0];
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				UnknownNode(array, "");
			}
			else
			{
				UnknownNode(array, "");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read88_Item()
	{
		base.Reader.MoveToContent();
		object[] array = new object[1] { false };
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.IsStartElement(id36_Item, id2_httpwwwlumensoftbiz))
			{
				bool[] array2 = new bool[1];
				if (base.Reader.IsEmptyElement)
				{
					base.Reader.Skip();
					base.Reader.MoveToContent();
					continue;
				}
				base.Reader.ReadStartElement();
				base.Reader.MoveToContent();
				int whileIterations2 = 0;
				int readerCount2 = base.ReaderCount;
				while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
				{
					if (base.Reader.NodeType == XmlNodeType.Element)
					{
						if (!array2[0] && (object)base.Reader.LocalName == id37_Item && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
						{
							array[0] = XmlConvert.ToBoolean(base.Reader.ReadElementString());
							array2[0] = true;
						}
						else
						{
							UnknownNode(array, "http://www.lumensoft.biz/:IsValidateForMissingRecordsResult");
						}
					}
					else
					{
						UnknownNode(array, "http://www.lumensoft.biz/:IsValidateForMissingRecordsResult");
					}
					base.Reader.MoveToContent();
					CheckReaderCount(ref whileIterations2, ref readerCount2);
				}
				ReadEndElement();
			}
			else
			{
				UnknownNode(null, "http://www.lumensoft.biz/:IsValidateForMissingRecordsResponse");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read89_Item()
	{
		base.Reader.MoveToContent();
		object[] array = new object[0];
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				UnknownNode(array, "");
			}
			else
			{
				UnknownNode(array, "");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read90_GetLicenseKeyResponse()
	{
		base.Reader.MoveToContent();
		object[] array = new object[1];
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.IsStartElement(id38_GetLicenseKeyResponse, id2_httpwwwlumensoftbiz))
			{
				bool[] array2 = new bool[1];
				if (base.Reader.IsEmptyElement)
				{
					base.Reader.Skip();
					base.Reader.MoveToContent();
					continue;
				}
				base.Reader.ReadStartElement();
				base.Reader.MoveToContent();
				int whileIterations2 = 0;
				int readerCount2 = base.ReaderCount;
				while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
				{
					if (base.Reader.NodeType == XmlNodeType.Element)
					{
						if (!array2[0] && (object)base.Reader.LocalName == id39_GetLicenseKeyResult && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
						{
							array[0] = base.Reader.ReadElementString();
							array2[0] = true;
						}
						else
						{
							UnknownNode(array, "http://www.lumensoft.biz/:GetLicenseKeyResult");
						}
					}
					else
					{
						UnknownNode(array, "http://www.lumensoft.biz/:GetLicenseKeyResult");
					}
					base.Reader.MoveToContent();
					CheckReaderCount(ref whileIterations2, ref readerCount2);
				}
				ReadEndElement();
			}
			else
			{
				UnknownNode(null, "http://www.lumensoft.biz/:GetLicenseKeyResponse");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read91_Item()
	{
		base.Reader.MoveToContent();
		object[] array = new object[0];
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				UnknownNode(array, "");
			}
			else
			{
				UnknownNode(array, "");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read92_GetCompanyInfoResponse()
	{
		base.Reader.MoveToContent();
		object[] array = new object[1];
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.IsStartElement(id40_GetCompanyInfoResponse, id2_httpwwwlumensoftbiz))
			{
				bool[] array2 = new bool[1];
				if (base.Reader.IsEmptyElement)
				{
					base.Reader.Skip();
					base.Reader.MoveToContent();
					continue;
				}
				base.Reader.ReadStartElement();
				base.Reader.MoveToContent();
				int whileIterations2 = 0;
				int readerCount2 = base.ReaderCount;
				while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
				{
					if (base.Reader.NodeType == XmlNodeType.Element)
					{
						if (!array2[0] && (object)base.Reader.LocalName == id41_GetCompanyInfoResult && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
						{
							array[0] = base.Reader.ReadElementString();
							array2[0] = true;
						}
						else
						{
							UnknownNode(array, "http://www.lumensoft.biz/:GetCompanyInfoResult");
						}
					}
					else
					{
						UnknownNode(array, "http://www.lumensoft.biz/:GetCompanyInfoResult");
					}
					base.Reader.MoveToContent();
					CheckReaderCount(ref whileIterations2, ref readerCount2);
				}
				ReadEndElement();
			}
			else
			{
				UnknownNode(null, "http://www.lumensoft.biz/:GetCompanyInfoResponse");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read93_Item()
	{
		base.Reader.MoveToContent();
		object[] array = new object[0];
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				UnknownNode(array, "");
			}
			else
			{
				UnknownNode(array, "");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read94_GetMaintenanceDateResponse()
	{
		base.Reader.MoveToContent();
		object[] array = new object[1];
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.IsStartElement(id42_GetMaintenanceDateResponse, id2_httpwwwlumensoftbiz))
			{
				bool[] array2 = new bool[1];
				if (base.Reader.IsEmptyElement)
				{
					base.Reader.Skip();
					base.Reader.MoveToContent();
					continue;
				}
				base.Reader.ReadStartElement();
				base.Reader.MoveToContent();
				int whileIterations2 = 0;
				int readerCount2 = base.ReaderCount;
				while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
				{
					if (base.Reader.NodeType == XmlNodeType.Element)
					{
						if (!array2[0] && (object)base.Reader.LocalName == id43_GetMaintenanceDateResult && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
						{
							array[0] = base.Reader.ReadElementString();
							array2[0] = true;
						}
						else
						{
							UnknownNode(array, "http://www.lumensoft.biz/:GetMaintenanceDateResult");
						}
					}
					else
					{
						UnknownNode(array, "http://www.lumensoft.biz/:GetMaintenanceDateResult");
					}
					base.Reader.MoveToContent();
					CheckReaderCount(ref whileIterations2, ref readerCount2);
				}
				ReadEndElement();
			}
			else
			{
				UnknownNode(null, "http://www.lumensoft.biz/:GetMaintenanceDateResponse");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read95_Item()
	{
		base.Reader.MoveToContent();
		object[] array = new object[0];
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				UnknownNode(array, "");
			}
			else
			{
				UnknownNode(array, "");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read96_GetSubscriptionDateResponse()
	{
		base.Reader.MoveToContent();
		object[] array = new object[1];
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.IsStartElement(id44_GetSubscriptionDateResponse, id2_httpwwwlumensoftbiz))
			{
				bool[] array2 = new bool[1];
				if (base.Reader.IsEmptyElement)
				{
					base.Reader.Skip();
					base.Reader.MoveToContent();
					continue;
				}
				base.Reader.ReadStartElement();
				base.Reader.MoveToContent();
				int whileIterations2 = 0;
				int readerCount2 = base.ReaderCount;
				while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
				{
					if (base.Reader.NodeType == XmlNodeType.Element)
					{
						if (!array2[0] && (object)base.Reader.LocalName == id45_GetSubscriptionDateResult && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
						{
							array[0] = base.Reader.ReadElementString();
							array2[0] = true;
						}
						else
						{
							UnknownNode(array, "http://www.lumensoft.biz/:GetSubscriptionDateResult");
						}
					}
					else
					{
						UnknownNode(array, "http://www.lumensoft.biz/:GetSubscriptionDateResult");
					}
					base.Reader.MoveToContent();
					CheckReaderCount(ref whileIterations2, ref readerCount2);
				}
				ReadEndElement();
			}
			else
			{
				UnknownNode(null, "http://www.lumensoft.biz/:GetSubscriptionDateResponse");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read97_Item()
	{
		base.Reader.MoveToContent();
		object[] array = new object[0];
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				UnknownNode(array, "");
			}
			else
			{
				UnknownNode(array, "");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read98_GetGiftCardBlncResponse()
	{
		base.Reader.MoveToContent();
		object[] array = new object[1] { 0.0 };
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.IsStartElement(id46_GetGiftCardBlncResponse, id2_httpwwwlumensoftbiz))
			{
				bool[] array2 = new bool[1];
				if (base.Reader.IsEmptyElement)
				{
					base.Reader.Skip();
					base.Reader.MoveToContent();
					continue;
				}
				base.Reader.ReadStartElement();
				base.Reader.MoveToContent();
				int whileIterations2 = 0;
				int readerCount2 = base.ReaderCount;
				while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
				{
					if (base.Reader.NodeType == XmlNodeType.Element)
					{
						if (!array2[0] && (object)base.Reader.LocalName == id47_GetGiftCardBlncResult && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
						{
							array[0] = XmlConvert.ToDouble(base.Reader.ReadElementString());
							array2[0] = true;
						}
						else
						{
							UnknownNode(array, "http://www.lumensoft.biz/:GetGiftCardBlncResult");
						}
					}
					else
					{
						UnknownNode(array, "http://www.lumensoft.biz/:GetGiftCardBlncResult");
					}
					base.Reader.MoveToContent();
					CheckReaderCount(ref whileIterations2, ref readerCount2);
				}
				ReadEndElement();
			}
			else
			{
				UnknownNode(null, "http://www.lumensoft.biz/:GetGiftCardBlncResponse");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read99_Item()
	{
		base.Reader.MoveToContent();
		object[] array = new object[0];
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				UnknownNode(array, "");
			}
			else
			{
				UnknownNode(array, "");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read100_InsertGiftCardDataResponse()
	{
		base.Reader.MoveToContent();
		object[] array = new object[1] { false };
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.IsStartElement(id48_InsertGiftCardDataResponse, id2_httpwwwlumensoftbiz))
			{
				bool[] array2 = new bool[1];
				if (base.Reader.IsEmptyElement)
				{
					base.Reader.Skip();
					base.Reader.MoveToContent();
					continue;
				}
				base.Reader.ReadStartElement();
				base.Reader.MoveToContent();
				int whileIterations2 = 0;
				int readerCount2 = base.ReaderCount;
				while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
				{
					if (base.Reader.NodeType == XmlNodeType.Element)
					{
						if (!array2[0] && (object)base.Reader.LocalName == id49_InsertGiftCardDataResult && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
						{
							array[0] = XmlConvert.ToBoolean(base.Reader.ReadElementString());
							array2[0] = true;
						}
						else
						{
							UnknownNode(array, "http://www.lumensoft.biz/:InsertGiftCardDataResult");
						}
					}
					else
					{
						UnknownNode(array, "http://www.lumensoft.biz/:InsertGiftCardDataResult");
					}
					base.Reader.MoveToContent();
					CheckReaderCount(ref whileIterations2, ref readerCount2);
				}
				ReadEndElement();
			}
			else
			{
				UnknownNode(null, "http://www.lumensoft.biz/:InsertGiftCardDataResponse");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read101_Item()
	{
		base.Reader.MoveToContent();
		object[] array = new object[0];
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				UnknownNode(array, "");
			}
			else
			{
				UnknownNode(array, "");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read102_ConfirmWebOrderResponse()
	{
		base.Reader.MoveToContent();
		object[] array = new object[1];
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.IsStartElement(id50_ConfirmWebOrderResponse, id2_httpwwwlumensoftbiz))
			{
				bool[] array2 = new bool[1];
				if (base.Reader.IsEmptyElement)
				{
					base.Reader.Skip();
					base.Reader.MoveToContent();
					continue;
				}
				base.Reader.ReadStartElement();
				base.Reader.MoveToContent();
				int whileIterations2 = 0;
				int readerCount2 = base.ReaderCount;
				while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
				{
					if (base.Reader.NodeType == XmlNodeType.Element)
					{
						if (!array2[0] && (object)base.Reader.LocalName == id51_ConfirmWebOrderResult && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
						{
							array[0] = base.Reader.ReadElementString();
							array2[0] = true;
						}
						else
						{
							UnknownNode(array, "http://www.lumensoft.biz/:ConfirmWebOrderResult");
						}
					}
					else
					{
						UnknownNode(array, "http://www.lumensoft.biz/:ConfirmWebOrderResult");
					}
					base.Reader.MoveToContent();
					CheckReaderCount(ref whileIterations2, ref readerCount2);
				}
				ReadEndElement();
			}
			else
			{
				UnknownNode(null, "http://www.lumensoft.biz/:ConfirmWebOrderResponse");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read103_Item()
	{
		base.Reader.MoveToContent();
		object[] array = new object[0];
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				UnknownNode(array, "");
			}
			else
			{
				UnknownNode(array, "");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read104_Item()
	{
		base.Reader.MoveToContent();
		object[] array = new object[1] { false };
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.IsStartElement(id52_Item, id2_httpwwwlumensoftbiz))
			{
				bool[] array2 = new bool[1];
				if (base.Reader.IsEmptyElement)
				{
					base.Reader.Skip();
					base.Reader.MoveToContent();
					continue;
				}
				base.Reader.ReadStartElement();
				base.Reader.MoveToContent();
				int whileIterations2 = 0;
				int readerCount2 = base.ReaderCount;
				while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
				{
					if (base.Reader.NodeType == XmlNodeType.Element)
					{
						if (!array2[0] && (object)base.Reader.LocalName == id53_Item && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
						{
							array[0] = XmlConvert.ToBoolean(base.Reader.ReadElementString());
							array2[0] = true;
						}
						else
						{
							UnknownNode(array, "http://www.lumensoft.biz/:InsertGiftCardDataForRedemptionResult");
						}
					}
					else
					{
						UnknownNode(array, "http://www.lumensoft.biz/:InsertGiftCardDataForRedemptionResult");
					}
					base.Reader.MoveToContent();
					CheckReaderCount(ref whileIterations2, ref readerCount2);
				}
				ReadEndElement();
			}
			else
			{
				UnknownNode(null, "http://www.lumensoft.biz/:InsertGiftCardDataForRedemptionResponse");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read105_Item()
	{
		base.Reader.MoveToContent();
		object[] array = new object[0];
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				UnknownNode(array, "");
			}
			else
			{
				UnknownNode(array, "");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read106_Item()
	{
		base.Reader.MoveToContent();
		object[] array = new object[1];
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.IsStartElement(id54_Item, id2_httpwwwlumensoftbiz))
			{
				bool[] array2 = new bool[1];
				if (base.Reader.IsEmptyElement)
				{
					base.Reader.Skip();
					base.Reader.MoveToContent();
					continue;
				}
				base.Reader.ReadStartElement();
				base.Reader.MoveToContent();
				int whileIterations2 = 0;
				int readerCount2 = base.ReaderCount;
				while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
				{
					if (base.Reader.NodeType == XmlNodeType.Element)
					{
						if (!array2[0] && (object)base.Reader.LocalName == id55_GetCustomerPointsandPinResult && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
						{
							array[0] = (DataTable)ReadSerializable(new DataTable());
							array2[0] = true;
						}
						else
						{
							UnknownNode(array, "http://www.lumensoft.biz/:GetCustomerPointsandPinResult");
						}
					}
					else
					{
						UnknownNode(array, "http://www.lumensoft.biz/:GetCustomerPointsandPinResult");
					}
					base.Reader.MoveToContent();
					CheckReaderCount(ref whileIterations2, ref readerCount2);
				}
				ReadEndElement();
			}
			else
			{
				UnknownNode(null, "http://www.lumensoft.biz/:GetCustomerPointsandPinResponse");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read107_Item()
	{
		base.Reader.MoveToContent();
		object[] array = new object[0];
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				UnknownNode(array, "");
			}
			else
			{
				UnknownNode(array, "");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read108_UpdatePinCodeResponse()
	{
		base.Reader.MoveToContent();
		object[] array = new object[1];
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.IsStartElement(id56_UpdatePinCodeResponse, id2_httpwwwlumensoftbiz))
			{
				bool[] array2 = new bool[1];
				if (base.Reader.IsEmptyElement)
				{
					base.Reader.Skip();
					base.Reader.MoveToContent();
					continue;
				}
				base.Reader.ReadStartElement();
				base.Reader.MoveToContent();
				int whileIterations2 = 0;
				int readerCount2 = base.ReaderCount;
				while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
				{
					if (base.Reader.NodeType == XmlNodeType.Element)
					{
						if (!array2[0] && (object)base.Reader.LocalName == id57_UpdatePinCodeResult && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
						{
							array[0] = base.Reader.ReadElementString();
							array2[0] = true;
						}
						else
						{
							UnknownNode(array, "http://www.lumensoft.biz/:UpdatePinCodeResult");
						}
					}
					else
					{
						UnknownNode(array, "http://www.lumensoft.biz/:UpdatePinCodeResult");
					}
					base.Reader.MoveToContent();
					CheckReaderCount(ref whileIterations2, ref readerCount2);
				}
				ReadEndElement();
			}
			else
			{
				UnknownNode(null, "http://www.lumensoft.biz/:UpdatePinCodeResponse");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read109_Item()
	{
		base.Reader.MoveToContent();
		object[] array = new object[0];
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				UnknownNode(array, "");
			}
			else
			{
				UnknownNode(array, "");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read110_GetPinCodeResponse()
	{
		base.Reader.MoveToContent();
		object[] array = new object[1];
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.IsStartElement(id58_GetPinCodeResponse, id2_httpwwwlumensoftbiz))
			{
				bool[] array2 = new bool[1];
				if (base.Reader.IsEmptyElement)
				{
					base.Reader.Skip();
					base.Reader.MoveToContent();
					continue;
				}
				base.Reader.ReadStartElement();
				base.Reader.MoveToContent();
				int whileIterations2 = 0;
				int readerCount2 = base.ReaderCount;
				while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
				{
					if (base.Reader.NodeType == XmlNodeType.Element)
					{
						if (!array2[0] && (object)base.Reader.LocalName == id59_GetPinCodeResult && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
						{
							array[0] = base.Reader.ReadElementString();
							array2[0] = true;
						}
						else
						{
							UnknownNode(array, "http://www.lumensoft.biz/:GetPinCodeResult");
						}
					}
					else
					{
						UnknownNode(array, "http://www.lumensoft.biz/:GetPinCodeResult");
					}
					base.Reader.MoveToContent();
					CheckReaderCount(ref whileIterations2, ref readerCount2);
				}
				ReadEndElement();
			}
			else
			{
				UnknownNode(null, "http://www.lumensoft.biz/:GetPinCodeResponse");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read111_GetPinCodeResponseOutHeaders()
	{
		base.Reader.MoveToContent();
		object[] array = new object[0];
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				UnknownNode(array, "");
			}
			else
			{
				UnknownNode(array, "");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read112_UpdateCommentResponse()
	{
		base.Reader.MoveToContent();
		object[] array = new object[1] { false };
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.IsStartElement(id60_UpdateCommentResponse, id2_httpwwwlumensoftbiz))
			{
				bool[] array2 = new bool[1];
				if (base.Reader.IsEmptyElement)
				{
					base.Reader.Skip();
					base.Reader.MoveToContent();
					continue;
				}
				base.Reader.ReadStartElement();
				base.Reader.MoveToContent();
				int whileIterations2 = 0;
				int readerCount2 = base.ReaderCount;
				while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
				{
					if (base.Reader.NodeType == XmlNodeType.Element)
					{
						if (!array2[0] && (object)base.Reader.LocalName == id61_UpdateCommentResult && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
						{
							array[0] = XmlConvert.ToBoolean(base.Reader.ReadElementString());
							array2[0] = true;
						}
						else
						{
							UnknownNode(array, "http://www.lumensoft.biz/:UpdateCommentResult");
						}
					}
					else
					{
						UnknownNode(array, "http://www.lumensoft.biz/:UpdateCommentResult");
					}
					base.Reader.MoveToContent();
					CheckReaderCount(ref whileIterations2, ref readerCount2);
				}
				ReadEndElement();
			}
			else
			{
				UnknownNode(null, "http://www.lumensoft.biz/:UpdateCommentResponse");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read113_Item()
	{
		base.Reader.MoveToContent();
		object[] array = new object[0];
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				UnknownNode(array, "");
			}
			else
			{
				UnknownNode(array, "");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read114_QuickDefineTourCompanyResponse()
	{
		base.Reader.MoveToContent();
		object[] array = new object[1] { 0 };
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.IsStartElement(id62_QuickDefineTourCompanyResponse, id2_httpwwwlumensoftbiz))
			{
				bool[] array2 = new bool[1];
				if (base.Reader.IsEmptyElement)
				{
					base.Reader.Skip();
					base.Reader.MoveToContent();
					continue;
				}
				base.Reader.ReadStartElement();
				base.Reader.MoveToContent();
				int whileIterations2 = 0;
				int readerCount2 = base.ReaderCount;
				while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
				{
					if (base.Reader.NodeType == XmlNodeType.Element)
					{
						if (!array2[0] && (object)base.Reader.LocalName == id63_QuickDefineTourCompanyResult && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
						{
							array[0] = XmlConvert.ToInt32(base.Reader.ReadElementString());
							array2[0] = true;
						}
						else
						{
							UnknownNode(array, "http://www.lumensoft.biz/:QuickDefineTourCompanyResult");
						}
					}
					else
					{
						UnknownNode(array, "http://www.lumensoft.biz/:QuickDefineTourCompanyResult");
					}
					base.Reader.MoveToContent();
					CheckReaderCount(ref whileIterations2, ref readerCount2);
				}
				ReadEndElement();
			}
			else
			{
				UnknownNode(null, "http://www.lumensoft.biz/:QuickDefineTourCompanyResponse");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read115_Item()
	{
		base.Reader.MoveToContent();
		object[] array = new object[0];
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				UnknownNode(array, "");
			}
			else
			{
				UnknownNode(array, "");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read116_QuickDefineTourLeaderResponse()
	{
		base.Reader.MoveToContent();
		object[] array = new object[1] { 0 };
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.IsStartElement(id64_QuickDefineTourLeaderResponse, id2_httpwwwlumensoftbiz))
			{
				bool[] array2 = new bool[1];
				if (base.Reader.IsEmptyElement)
				{
					base.Reader.Skip();
					base.Reader.MoveToContent();
					continue;
				}
				base.Reader.ReadStartElement();
				base.Reader.MoveToContent();
				int whileIterations2 = 0;
				int readerCount2 = base.ReaderCount;
				while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
				{
					if (base.Reader.NodeType == XmlNodeType.Element)
					{
						if (!array2[0] && (object)base.Reader.LocalName == id65_QuickDefineTourLeaderResult && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
						{
							array[0] = XmlConvert.ToInt32(base.Reader.ReadElementString());
							array2[0] = true;
						}
						else
						{
							UnknownNode(array, "http://www.lumensoft.biz/:QuickDefineTourLeaderResult");
						}
					}
					else
					{
						UnknownNode(array, "http://www.lumensoft.biz/:QuickDefineTourLeaderResult");
					}
					base.Reader.MoveToContent();
					CheckReaderCount(ref whileIterations2, ref readerCount2);
				}
				ReadEndElement();
			}
			else
			{
				UnknownNode(null, "http://www.lumensoft.biz/:QuickDefineTourLeaderResponse");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read117_Item()
	{
		base.Reader.MoveToContent();
		object[] array = new object[0];
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				UnknownNode(array, "");
			}
			else
			{
				UnknownNode(array, "");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read118_HelloWorldResponse()
	{
		base.Reader.MoveToContent();
		object[] array = new object[1];
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.IsStartElement(id66_HelloWorldResponse, id2_httpwwwlumensoftbiz))
			{
				bool[] array2 = new bool[1];
				if (base.Reader.IsEmptyElement)
				{
					base.Reader.Skip();
					base.Reader.MoveToContent();
					continue;
				}
				base.Reader.ReadStartElement();
				base.Reader.MoveToContent();
				int whileIterations2 = 0;
				int readerCount2 = base.ReaderCount;
				while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
				{
					if (base.Reader.NodeType == XmlNodeType.Element)
					{
						if (!array2[0] && (object)base.Reader.LocalName == id67_HelloWorldResult && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
						{
							array[0] = base.Reader.ReadElementString();
							array2[0] = true;
						}
						else
						{
							UnknownNode(array, "http://www.lumensoft.biz/:HelloWorldResult");
						}
					}
					else
					{
						UnknownNode(array, "http://www.lumensoft.biz/:HelloWorldResult");
					}
					base.Reader.MoveToContent();
					CheckReaderCount(ref whileIterations2, ref readerCount2);
				}
				ReadEndElement();
			}
			else
			{
				UnknownNode(null, "http://www.lumensoft.biz/:HelloWorldResponse");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read119_HelloWorldResponseOutHeaders()
	{
		base.Reader.MoveToContent();
		object[] array = new object[0];
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				UnknownNode(array, "");
			}
			else
			{
				UnknownNode(array, "");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read120_GetMaxTransferedIDResponse()
	{
		base.Reader.MoveToContent();
		object[] array = new object[1] { 0L };
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.IsStartElement(id68_GetMaxTransferedIDResponse, id2_httpwwwlumensoftbiz))
			{
				bool[] array2 = new bool[1];
				if (base.Reader.IsEmptyElement)
				{
					base.Reader.Skip();
					base.Reader.MoveToContent();
					continue;
				}
				base.Reader.ReadStartElement();
				base.Reader.MoveToContent();
				int whileIterations2 = 0;
				int readerCount2 = base.ReaderCount;
				while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
				{
					if (base.Reader.NodeType == XmlNodeType.Element)
					{
						if (!array2[0] && (object)base.Reader.LocalName == id69_GetMaxTransferedIDResult && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
						{
							array[0] = XmlConvert.ToInt64(base.Reader.ReadElementString());
							array2[0] = true;
						}
						else
						{
							UnknownNode(array, "http://www.lumensoft.biz/:GetMaxTransferedIDResult");
						}
					}
					else
					{
						UnknownNode(array, "http://www.lumensoft.biz/:GetMaxTransferedIDResult");
					}
					base.Reader.MoveToContent();
					CheckReaderCount(ref whileIterations2, ref readerCount2);
				}
				ReadEndElement();
			}
			else
			{
				UnknownNode(null, "http://www.lumensoft.biz/:GetMaxTransferedIDResponse");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read121_Item()
	{
		base.Reader.MoveToContent();
		object[] array = new object[0];
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				UnknownNode(array, "");
			}
			else
			{
				UnknownNode(array, "");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read122_IsValidForReturnResponse()
	{
		base.Reader.MoveToContent();
		object[] array = new object[1] { 0.0 };
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.IsStartElement(id70_IsValidForReturnResponse, id2_httpwwwlumensoftbiz))
			{
				bool[] array2 = new bool[1];
				if (base.Reader.IsEmptyElement)
				{
					base.Reader.Skip();
					base.Reader.MoveToContent();
					continue;
				}
				base.Reader.ReadStartElement();
				base.Reader.MoveToContent();
				int whileIterations2 = 0;
				int readerCount2 = base.ReaderCount;
				while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
				{
					if (base.Reader.NodeType == XmlNodeType.Element)
					{
						if (!array2[0] && (object)base.Reader.LocalName == id71_IsValidForReturnResult && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
						{
							array[0] = XmlConvert.ToDouble(base.Reader.ReadElementString());
							array2[0] = true;
						}
						else
						{
							UnknownNode(array, "http://www.lumensoft.biz/:IsValidForReturnResult");
						}
					}
					else
					{
						UnknownNode(array, "http://www.lumensoft.biz/:IsValidForReturnResult");
					}
					base.Reader.MoveToContent();
					CheckReaderCount(ref whileIterations2, ref readerCount2);
				}
				ReadEndElement();
			}
			else
			{
				UnknownNode(null, "http://www.lumensoft.biz/:IsValidForReturnResponse");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read123_Item()
	{
		base.Reader.MoveToContent();
		object[] array = new object[0];
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				UnknownNode(array, "");
			}
			else
			{
				UnknownNode(array, "");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read124_isValidPaymentModeResponse()
	{
		base.Reader.MoveToContent();
		object[] array = new object[1];
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.IsStartElement(id72_isValidPaymentModeResponse, id2_httpwwwlumensoftbiz))
			{
				bool[] array2 = new bool[1];
				if (base.Reader.IsEmptyElement)
				{
					base.Reader.Skip();
					base.Reader.MoveToContent();
					continue;
				}
				base.Reader.ReadStartElement();
				base.Reader.MoveToContent();
				int whileIterations2 = 0;
				int readerCount2 = base.ReaderCount;
				while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
				{
					if (base.Reader.NodeType == XmlNodeType.Element)
					{
						if (!array2[0] && (object)base.Reader.LocalName == id73_isValidPaymentModeResult && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
						{
							array[0] = (DataTable)ReadSerializable(new DataTable());
							array2[0] = true;
						}
						else
						{
							UnknownNode(array, "http://www.lumensoft.biz/:isValidPaymentModeResult");
						}
					}
					else
					{
						UnknownNode(array, "http://www.lumensoft.biz/:isValidPaymentModeResult");
					}
					base.Reader.MoveToContent();
					CheckReaderCount(ref whileIterations2, ref readerCount2);
				}
				ReadEndElement();
			}
			else
			{
				UnknownNode(null, "http://www.lumensoft.biz/:isValidPaymentModeResponse");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read125_Item()
	{
		base.Reader.MoveToContent();
		object[] array = new object[0];
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				UnknownNode(array, "");
			}
			else
			{
				UnknownNode(array, "");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read126_IsValidCustOnReturnResponse()
	{
		base.Reader.MoveToContent();
		object[] array = new object[1];
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.IsStartElement(id74_IsValidCustOnReturnResponse, id2_httpwwwlumensoftbiz))
			{
				bool[] array2 = new bool[1];
				if (base.Reader.IsEmptyElement)
				{
					base.Reader.Skip();
					base.Reader.MoveToContent();
					continue;
				}
				base.Reader.ReadStartElement();
				base.Reader.MoveToContent();
				int whileIterations2 = 0;
				int readerCount2 = base.ReaderCount;
				while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
				{
					if (base.Reader.NodeType == XmlNodeType.Element)
					{
						if (!array2[0] && (object)base.Reader.LocalName == id75_IsValidCustOnReturnResult && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
						{
							array[0] = (DataTable)ReadSerializable(new DataTable());
							array2[0] = true;
						}
						else
						{
							UnknownNode(array, "http://www.lumensoft.biz/:IsValidCustOnReturnResult");
						}
					}
					else
					{
						UnknownNode(array, "http://www.lumensoft.biz/:IsValidCustOnReturnResult");
					}
					base.Reader.MoveToContent();
					CheckReaderCount(ref whileIterations2, ref readerCount2);
				}
				ReadEndElement();
			}
			else
			{
				UnknownNode(null, "http://www.lumensoft.biz/:IsValidCustOnReturnResponse");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read127_Item()
	{
		base.Reader.MoveToContent();
		object[] array = new object[0];
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				UnknownNode(array, "");
			}
			else
			{
				UnknownNode(array, "");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read128_Item()
	{
		base.Reader.MoveToContent();
		object[] array = new object[1] { false };
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.IsStartElement(id76_Item, id2_httpwwwlumensoftbiz))
			{
				bool[] array2 = new bool[1];
				if (base.Reader.IsEmptyElement)
				{
					base.Reader.Skip();
					base.Reader.MoveToContent();
					continue;
				}
				base.Reader.ReadStartElement();
				base.Reader.MoveToContent();
				int whileIterations2 = 0;
				int readerCount2 = base.ReaderCount;
				while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
				{
					if (base.Reader.NodeType == XmlNodeType.Element)
					{
						if (!array2[0] && (object)base.Reader.LocalName == id77_IsValidInvoiceForReturnResult && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
						{
							array[0] = XmlConvert.ToBoolean(base.Reader.ReadElementString());
							array2[0] = true;
						}
						else
						{
							UnknownNode(array, "http://www.lumensoft.biz/:IsValidInvoiceForReturnResult");
						}
					}
					else
					{
						UnknownNode(array, "http://www.lumensoft.biz/:IsValidInvoiceForReturnResult");
					}
					base.Reader.MoveToContent();
					CheckReaderCount(ref whileIterations2, ref readerCount2);
				}
				ReadEndElement();
			}
			else
			{
				UnknownNode(null, "http://www.lumensoft.biz/:IsValidInvoiceForReturnResponse");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read129_Item()
	{
		base.Reader.MoveToContent();
		object[] array = new object[0];
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				UnknownNode(array, "");
			}
			else
			{
				UnknownNode(array, "");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read130_Item()
	{
		base.Reader.MoveToContent();
		object[] array = new object[1];
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.IsStartElement(id78_Item, id2_httpwwwlumensoftbiz))
			{
				bool[] array2 = new bool[1];
				if (base.Reader.IsEmptyElement)
				{
					base.Reader.Skip();
					base.Reader.MoveToContent();
					continue;
				}
				base.Reader.ReadStartElement();
				base.Reader.MoveToContent();
				int whileIterations2 = 0;
				int readerCount2 = base.ReaderCount;
				while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
				{
					if (base.Reader.NodeType == XmlNodeType.Element)
					{
						if (!array2[0] && (object)base.Reader.LocalName == id79_Item && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
						{
							array[0] = base.Reader.ReadElementString();
							array2[0] = true;
						}
						else
						{
							UnknownNode(array, "http://www.lumensoft.biz/:getCustomerAgainstInvoiceResult");
						}
					}
					else
					{
						UnknownNode(array, "http://www.lumensoft.biz/:getCustomerAgainstInvoiceResult");
					}
					base.Reader.MoveToContent();
					CheckReaderCount(ref whileIterations2, ref readerCount2);
				}
				ReadEndElement();
			}
			else
			{
				UnknownNode(null, "http://www.lumensoft.biz/:getCustomerAgainstInvoiceResponse");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read131_Item()
	{
		base.Reader.MoveToContent();
		object[] array = new object[0];
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				UnknownNode(array, "");
			}
			else
			{
				UnknownNode(array, "");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read132_Item()
	{
		base.Reader.MoveToContent();
		object[] array = new object[1];
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.IsStartElement(id80_Item, id2_httpwwwlumensoftbiz))
			{
				bool[] array2 = new bool[1];
				if (base.Reader.IsEmptyElement)
				{
					base.Reader.Skip();
					base.Reader.MoveToContent();
					continue;
				}
				base.Reader.ReadStartElement();
				base.Reader.MoveToContent();
				int whileIterations2 = 0;
				int readerCount2 = base.ReaderCount;
				while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
				{
					if (base.Reader.NodeType == XmlNodeType.Element)
					{
						if (!array2[0] && (object)base.Reader.LocalName == id81_Item && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
						{
							array[0] = (DataTable)ReadSerializable(new DataTable());
							array2[0] = true;
						}
						else
						{
							UnknownNode(array, "http://www.lumensoft.biz/:IsValidForReturn_WithDiscountResult");
						}
					}
					else
					{
						UnknownNode(array, "http://www.lumensoft.biz/:IsValidForReturn_WithDiscountResult");
					}
					base.Reader.MoveToContent();
					CheckReaderCount(ref whileIterations2, ref readerCount2);
				}
				ReadEndElement();
			}
			else
			{
				UnknownNode(null, "http://www.lumensoft.biz/:IsValidForReturn_WithDiscountResponse");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read133_Item()
	{
		base.Reader.MoveToContent();
		object[] array = new object[0];
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				UnknownNode(array, "");
			}
			else
			{
				UnknownNode(array, "");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read134_GetSaleItems_ItemLevelResponse()
	{
		base.Reader.MoveToContent();
		object[] array = new object[1];
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.IsStartElement(id82_GetSaleItems_ItemLevelResponse, id2_httpwwwlumensoftbiz))
			{
				bool[] array2 = new bool[1];
				if (base.Reader.IsEmptyElement)
				{
					base.Reader.Skip();
					base.Reader.MoveToContent();
					continue;
				}
				base.Reader.ReadStartElement();
				base.Reader.MoveToContent();
				int whileIterations2 = 0;
				int readerCount2 = base.ReaderCount;
				while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
				{
					if (base.Reader.NodeType == XmlNodeType.Element)
					{
						if (!array2[0] && (object)base.Reader.LocalName == id83_GetSaleItems_ItemLevelResult && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
						{
							array[0] = (DataTable)ReadSerializable(new DataTable());
							array2[0] = true;
						}
						else
						{
							UnknownNode(array, "http://www.lumensoft.biz/:GetSaleItems_ItemLevelResult");
						}
					}
					else
					{
						UnknownNode(array, "http://www.lumensoft.biz/:GetSaleItems_ItemLevelResult");
					}
					base.Reader.MoveToContent();
					CheckReaderCount(ref whileIterations2, ref readerCount2);
				}
				ReadEndElement();
			}
			else
			{
				UnknownNode(null, "http://www.lumensoft.biz/:GetSaleItems_ItemLevelResponse");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read135_Item()
	{
		base.Reader.MoveToContent();
		object[] array = new object[0];
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				UnknownNode(array, "");
			}
			else
			{
				UnknownNode(array, "");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read136_GetServiceVersionHOResponse()
	{
		base.Reader.MoveToContent();
		object[] array = new object[1];
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.IsStartElement(id84_GetServiceVersionHOResponse, id2_httpwwwlumensoftbiz))
			{
				bool[] array2 = new bool[1];
				if (base.Reader.IsEmptyElement)
				{
					base.Reader.Skip();
					base.Reader.MoveToContent();
					continue;
				}
				base.Reader.ReadStartElement();
				base.Reader.MoveToContent();
				int whileIterations2 = 0;
				int readerCount2 = base.ReaderCount;
				while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
				{
					if (base.Reader.NodeType == XmlNodeType.Element)
					{
						if (!array2[0] && (object)base.Reader.LocalName == id85_GetServiceVersionHOResult && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
						{
							array[0] = base.Reader.ReadElementString();
							array2[0] = true;
						}
						else
						{
							UnknownNode(array, "http://www.lumensoft.biz/:GetServiceVersionHOResult");
						}
					}
					else
					{
						UnknownNode(array, "http://www.lumensoft.biz/:GetServiceVersionHOResult");
					}
					base.Reader.MoveToContent();
					CheckReaderCount(ref whileIterations2, ref readerCount2);
				}
				ReadEndElement();
			}
			else
			{
				UnknownNode(null, "http://www.lumensoft.biz/:GetServiceVersionHOResponse");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read137_Item()
	{
		base.Reader.MoveToContent();
		object[] array = new object[0];
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				UnknownNode(array, "");
			}
			else
			{
				UnknownNode(array, "");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read138_TransferDataLogResponse()
	{
		base.Reader.MoveToContent();
		object[] array = new object[1] { false };
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.IsStartElement(id86_TransferDataLogResponse, id2_httpwwwlumensoftbiz))
			{
				bool[] array2 = new bool[1];
				if (base.Reader.IsEmptyElement)
				{
					base.Reader.Skip();
					base.Reader.MoveToContent();
					continue;
				}
				base.Reader.ReadStartElement();
				base.Reader.MoveToContent();
				int whileIterations2 = 0;
				int readerCount2 = base.ReaderCount;
				while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
				{
					if (base.Reader.NodeType == XmlNodeType.Element)
					{
						if (!array2[0] && (object)base.Reader.LocalName == id87_TransferDataLogResult && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
						{
							array[0] = XmlConvert.ToBoolean(base.Reader.ReadElementString());
							array2[0] = true;
						}
						else
						{
							UnknownNode(array, "http://www.lumensoft.biz/:TransferDataLogResult");
						}
					}
					else
					{
						UnknownNode(array, "http://www.lumensoft.biz/:TransferDataLogResult");
					}
					base.Reader.MoveToContent();
					CheckReaderCount(ref whileIterations2, ref readerCount2);
				}
				ReadEndElement();
			}
			else
			{
				UnknownNode(null, "http://www.lumensoft.biz/:TransferDataLogResponse");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read139_Item()
	{
		base.Reader.MoveToContent();
		object[] array = new object[0];
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				UnknownNode(array, "");
			}
			else
			{
				UnknownNode(array, "");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read140_FetchDataLogResponse()
	{
		base.Reader.MoveToContent();
		object[] array = new object[1];
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.IsStartElement(id88_FetchDataLogResponse, id2_httpwwwlumensoftbiz))
			{
				bool[] array2 = new bool[1];
				if (base.Reader.IsEmptyElement)
				{
					base.Reader.Skip();
					base.Reader.MoveToContent();
					continue;
				}
				base.Reader.ReadStartElement();
				base.Reader.MoveToContent();
				int whileIterations2 = 0;
				int readerCount2 = base.ReaderCount;
				while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
				{
					if (base.Reader.NodeType == XmlNodeType.Element)
					{
						if (!array2[0] && (object)base.Reader.LocalName == id89_FetchDataLogResult && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
						{
							if (!ReadNull())
							{
								DataLog[] array3 = null;
								int num = 0;
								if (base.Reader.IsEmptyElement)
								{
									base.Reader.Skip();
								}
								else
								{
									base.Reader.ReadStartElement();
									base.Reader.MoveToContent();
									int whileIterations3 = 0;
									int readerCount3 = base.ReaderCount;
									while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
									{
										if (base.Reader.NodeType == XmlNodeType.Element)
										{
											if ((object)base.Reader.LocalName == id90_DataLog && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
											{
												array3 = (DataLog[])EnsureArrayIndex(array3, num, typeof(DataLog));
												array3[num++] = Read15_DataLog(isNullable: true, checkType: true);
											}
											else
											{
												UnknownNode(null, "http://www.lumensoft.biz/:DataLog");
											}
										}
										else
										{
											UnknownNode(null, "http://www.lumensoft.biz/:DataLog");
										}
										base.Reader.MoveToContent();
										CheckReaderCount(ref whileIterations3, ref readerCount3);
									}
									ReadEndElement();
								}
								array[0] = (DataLog[])ShrinkArray(array3, num, typeof(DataLog), isNullable: false);
							}
							array2[0] = true;
						}
						else
						{
							UnknownNode(array, "http://www.lumensoft.biz/:FetchDataLogResult");
						}
					}
					else
					{
						UnknownNode(array, "http://www.lumensoft.biz/:FetchDataLogResult");
					}
					base.Reader.MoveToContent();
					CheckReaderCount(ref whileIterations2, ref readerCount2);
				}
				ReadEndElement();
			}
			else
			{
				UnknownNode(null, "http://www.lumensoft.biz/:FetchDataLogResponse");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read141_FetchDataLogResponseOutHeaders()
	{
		base.Reader.MoveToContent();
		object[] array = new object[0];
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				UnknownNode(array, "");
			}
			else
			{
				UnknownNode(array, "");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read142_WithBatchSizeResponse()
	{
		base.Reader.MoveToContent();
		object[] array = new object[1];
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.IsStartElement(id91_WithBatchSizeResponse, id2_httpwwwlumensoftbiz))
			{
				bool[] array2 = new bool[1];
				if (base.Reader.IsEmptyElement)
				{
					base.Reader.Skip();
					base.Reader.MoveToContent();
					continue;
				}
				base.Reader.ReadStartElement();
				base.Reader.MoveToContent();
				int whileIterations2 = 0;
				int readerCount2 = base.ReaderCount;
				while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
				{
					if (base.Reader.NodeType == XmlNodeType.Element)
					{
						if (!array2[0] && (object)base.Reader.LocalName == id92_WithBatchSizeResult && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
						{
							if (!ReadNull())
							{
								DataLog[] array3 = null;
								int num = 0;
								if (base.Reader.IsEmptyElement)
								{
									base.Reader.Skip();
								}
								else
								{
									base.Reader.ReadStartElement();
									base.Reader.MoveToContent();
									int whileIterations3 = 0;
									int readerCount3 = base.ReaderCount;
									while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
									{
										if (base.Reader.NodeType == XmlNodeType.Element)
										{
											if ((object)base.Reader.LocalName == id90_DataLog && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
											{
												array3 = (DataLog[])EnsureArrayIndex(array3, num, typeof(DataLog));
												array3[num++] = Read15_DataLog(isNullable: true, checkType: true);
											}
											else
											{
												UnknownNode(null, "http://www.lumensoft.biz/:DataLog");
											}
										}
										else
										{
											UnknownNode(null, "http://www.lumensoft.biz/:DataLog");
										}
										base.Reader.MoveToContent();
										CheckReaderCount(ref whileIterations3, ref readerCount3);
									}
									ReadEndElement();
								}
								array[0] = (DataLog[])ShrinkArray(array3, num, typeof(DataLog), isNullable: false);
							}
							array2[0] = true;
						}
						else
						{
							UnknownNode(array, "http://www.lumensoft.biz/:WithBatchSizeResult");
						}
					}
					else
					{
						UnknownNode(array, "http://www.lumensoft.biz/:WithBatchSizeResult");
					}
					base.Reader.MoveToContent();
					CheckReaderCount(ref whileIterations2, ref readerCount2);
				}
				ReadEndElement();
			}
			else
			{
				UnknownNode(null, "http://www.lumensoft.biz/:WithBatchSizeResponse");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read143_Item()
	{
		base.Reader.MoveToContent();
		object[] array = new object[0];
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				UnknownNode(array, "");
			}
			else
			{
				UnknownNode(array, "");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read144_SearchSKUWiseResponse()
	{
		base.Reader.MoveToContent();
		object[] array = new object[1];
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.IsStartElement(id93_SearchSKUWiseResponse, id2_httpwwwlumensoftbiz))
			{
				bool[] array2 = new bool[1];
				if (base.Reader.IsEmptyElement)
				{
					base.Reader.Skip();
					base.Reader.MoveToContent();
					continue;
				}
				base.Reader.ReadStartElement();
				base.Reader.MoveToContent();
				int whileIterations2 = 0;
				int readerCount2 = base.ReaderCount;
				while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
				{
					if (base.Reader.NodeType == XmlNodeType.Element)
					{
						if (!array2[0] && (object)base.Reader.LocalName == id94_SearchSKUWiseResult && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
						{
							array[0] = (DataTable)ReadSerializable(new DataTable());
							array2[0] = true;
						}
						else
						{
							UnknownNode(array, "http://www.lumensoft.biz/:SearchSKUWiseResult");
						}
					}
					else
					{
						UnknownNode(array, "http://www.lumensoft.biz/:SearchSKUWiseResult");
					}
					base.Reader.MoveToContent();
					CheckReaderCount(ref whileIterations2, ref readerCount2);
				}
				ReadEndElement();
			}
			else
			{
				UnknownNode(null, "http://www.lumensoft.biz/:SearchSKUWiseResponse");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read145_Item()
	{
		base.Reader.MoveToContent();
		object[] array = new object[0];
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				UnknownNode(array, "");
			}
			else
			{
				UnknownNode(array, "");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read146_SearchByProductResponse()
	{
		base.Reader.MoveToContent();
		object[] array = new object[1];
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.IsStartElement(id95_SearchByProductResponse, id2_httpwwwlumensoftbiz))
			{
				bool[] array2 = new bool[1];
				if (base.Reader.IsEmptyElement)
				{
					base.Reader.Skip();
					base.Reader.MoveToContent();
					continue;
				}
				base.Reader.ReadStartElement();
				base.Reader.MoveToContent();
				int whileIterations2 = 0;
				int readerCount2 = base.ReaderCount;
				while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
				{
					if (base.Reader.NodeType == XmlNodeType.Element)
					{
						if (!array2[0] && (object)base.Reader.LocalName == id96_SearchByProductResult && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
						{
							array[0] = (DataTable)ReadSerializable(new DataTable());
							array2[0] = true;
						}
						else
						{
							UnknownNode(array, "http://www.lumensoft.biz/:SearchByProductResult");
						}
					}
					else
					{
						UnknownNode(array, "http://www.lumensoft.biz/:SearchByProductResult");
					}
					base.Reader.MoveToContent();
					CheckReaderCount(ref whileIterations2, ref readerCount2);
				}
				ReadEndElement();
			}
			else
			{
				UnknownNode(null, "http://www.lumensoft.biz/:SearchByProductResponse");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read147_Item()
	{
		base.Reader.MoveToContent();
		object[] array = new object[0];
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				UnknownNode(array, "");
			}
			else
			{
				UnknownNode(array, "");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read148_GetCustomerPointsResponse()
	{
		base.Reader.MoveToContent();
		object[] array = new object[1];
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.IsStartElement(id97_GetCustomerPointsResponse, id2_httpwwwlumensoftbiz))
			{
				bool[] array2 = new bool[1];
				if (base.Reader.IsEmptyElement)
				{
					base.Reader.Skip();
					base.Reader.MoveToContent();
					continue;
				}
				base.Reader.ReadStartElement();
				base.Reader.MoveToContent();
				int whileIterations2 = 0;
				int readerCount2 = base.ReaderCount;
				while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
				{
					if (base.Reader.NodeType == XmlNodeType.Element)
					{
						if (!array2[0] && (object)base.Reader.LocalName == id98_GetCustomerPointsResult && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
						{
							array[0] = (DataTable)ReadSerializable(new DataTable());
							array2[0] = true;
						}
						else
						{
							UnknownNode(array, "http://www.lumensoft.biz/:GetCustomerPointsResult");
						}
					}
					else
					{
						UnknownNode(array, "http://www.lumensoft.biz/:GetCustomerPointsResult");
					}
					base.Reader.MoveToContent();
					CheckReaderCount(ref whileIterations2, ref readerCount2);
				}
				ReadEndElement();
			}
			else
			{
				UnknownNode(null, "http://www.lumensoft.biz/:GetCustomerPointsResponse");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read149_Item()
	{
		base.Reader.MoveToContent();
		object[] array = new object[0];
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				UnknownNode(array, "");
			}
			else
			{
				UnknownNode(array, "");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read150_WithPointValueResponse()
	{
		base.Reader.MoveToContent();
		object[] array = new object[1];
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.IsStartElement(id99_WithPointValueResponse, id2_httpwwwlumensoftbiz))
			{
				bool[] array2 = new bool[1];
				if (base.Reader.IsEmptyElement)
				{
					base.Reader.Skip();
					base.Reader.MoveToContent();
					continue;
				}
				base.Reader.ReadStartElement();
				base.Reader.MoveToContent();
				int whileIterations2 = 0;
				int readerCount2 = base.ReaderCount;
				while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
				{
					if (base.Reader.NodeType == XmlNodeType.Element)
					{
						if (!array2[0] && (object)base.Reader.LocalName == id100_WithPointValueResult && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
						{
							array[0] = (DataTable)ReadSerializable(new DataTable());
							array2[0] = true;
						}
						else
						{
							UnknownNode(array, "http://www.lumensoft.biz/:WithPointValueResult");
						}
					}
					else
					{
						UnknownNode(array, "http://www.lumensoft.biz/:WithPointValueResult");
					}
					base.Reader.MoveToContent();
					CheckReaderCount(ref whileIterations2, ref readerCount2);
				}
				ReadEndElement();
			}
			else
			{
				UnknownNode(null, "http://www.lumensoft.biz/:WithPointValueResponse");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read151_Item()
	{
		base.Reader.MoveToContent();
		object[] array = new object[0];
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				UnknownNode(array, "");
			}
			else
			{
				UnknownNode(array, "");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read152_getDenominationResponse()
	{
		base.Reader.MoveToContent();
		object[] array = new object[1];
		bool[] array2 = new bool[1];
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				if (!array2[0] && (object)base.Reader.LocalName == id101_MESSAGE_RESPONSE && (object)base.Reader.NamespaceURI == id102_Item)
				{
					array[0] = Read20_MESSAGE_RESPONSE(isNullable: false, checkType: true);
					array2[0] = true;
				}
				else
				{
					UnknownNode(array, "http://xml.netbeans.org/schema/GetDenominationsResponse:MESSAGE_RESPONSE");
				}
			}
			else
			{
				UnknownNode(array, "http://xml.netbeans.org/schema/GetDenominationsResponse:MESSAGE_RESPONSE");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read153_Item()
	{
		base.Reader.MoveToContent();
		object[] array = new object[0];
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				UnknownNode(array, "");
			}
			else
			{
				UnknownNode(array, "");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read154_getServiceProviderResponse()
	{
		base.Reader.MoveToContent();
		object[] array = new object[1];
		bool[] array2 = new bool[1];
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				if (!array2[0] && (object)base.Reader.LocalName == id101_MESSAGE_RESPONSE && (object)base.Reader.NamespaceURI == id103_Item)
				{
					array[0] = Read24_MESSAGE_RESPONSE2(isNullable: false, checkType: true);
					array2[0] = true;
				}
				else
				{
					UnknownNode(array, "http://xml.netbeans.org/schema/GetServiceProvidersResponse:MESSAGE_RESPONSE");
				}
			}
			else
			{
				UnknownNode(array, "http://xml.netbeans.org/schema/GetServiceProvidersResponse:MESSAGE_RESPONSE");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read155_Item()
	{
		base.Reader.MoveToContent();
		object[] array = new object[0];
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				UnknownNode(array, "");
			}
			else
			{
				UnknownNode(array, "");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read156_buyVoucherResponse()
	{
		base.Reader.MoveToContent();
		object[] array = new object[1];
		bool[] array2 = new bool[1];
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				if (!array2[0] && (object)base.Reader.LocalName == id101_MESSAGE_RESPONSE && (object)base.Reader.NamespaceURI == id104_Item)
				{
					array[0] = Read28_MESSAGE_RESPONSE4(isNullable: false, checkType: true);
					array2[0] = true;
				}
				else
				{
					UnknownNode(array, "http://xml.netbeans.org/schema/BuyResponse:MESSAGE_RESPONSE");
				}
			}
			else
			{
				UnknownNode(array, "http://xml.netbeans.org/schema/BuyResponse:MESSAGE_RESPONSE");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read157_buyVoucherResponseOutHeaders()
	{
		base.Reader.MoveToContent();
		object[] array = new object[0];
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				UnknownNode(array, "");
			}
			else
			{
				UnknownNode(array, "");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read158_authenticateResponse()
	{
		base.Reader.MoveToContent();
		object[] array = new object[1];
		bool[] array2 = new bool[1];
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				if (!array2[0] && (object)base.Reader.LocalName == id101_MESSAGE_RESPONSE && (object)base.Reader.NamespaceURI == id105_Item)
				{
					array[0] = Read30_MESSAGE_RESPONSE5(isNullable: false, checkType: true);
					array2[0] = true;
				}
				else
				{
					UnknownNode(array, "http://api.oneloadpk.com/schema/AuthenticationResponse:MESSAGE_RESPONSE");
				}
			}
			else
			{
				UnknownNode(array, "http://api.oneloadpk.com/schema/AuthenticationResponse:MESSAGE_RESPONSE");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read159_authenticateResponseOutHeaders()
	{
		base.Reader.MoveToContent();
		object[] array = new object[0];
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				UnknownNode(array, "");
			}
			else
			{
				UnknownNode(array, "");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read160_getBalanceResponse()
	{
		base.Reader.MoveToContent();
		object[] array = new object[1];
		bool[] array2 = new bool[1];
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				if (!array2[0] && (object)base.Reader.LocalName == id101_MESSAGE_RESPONSE && (object)base.Reader.NamespaceURI == id106_Item)
				{
					array[0] = Read34_MESSAGE_RESPONSE6(isNullable: false, checkType: true);
					array2[0] = true;
				}
				else
				{
					UnknownNode(array, "http://api.oneloadpk.com/schema/BalanceResponse:MESSAGE_RESPONSE");
				}
			}
			else
			{
				UnknownNode(array, "http://api.oneloadpk.com/schema/BalanceResponse:MESSAGE_RESPONSE");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read161_getBalanceResponseOutHeaders()
	{
		base.Reader.MoveToContent();
		object[] array = new object[0];
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				UnknownNode(array, "");
			}
			else
			{
				UnknownNode(array, "");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read162_getDenominationResponse()
	{
		base.Reader.MoveToContent();
		object[] array = new object[1];
		bool[] array2 = new bool[1];
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				if (!array2[0] && (object)base.Reader.LocalName == id101_MESSAGE_RESPONSE && (object)base.Reader.NamespaceURI == id102_Item)
				{
					array[0] = Read39_MESSAGE_RESPONSE(isNullable: false, checkType: true);
					array2[0] = true;
				}
				else
				{
					UnknownNode(array, "http://xml.netbeans.org/schema/GetDenominationsResponse:MESSAGE_RESPONSE");
				}
			}
			else
			{
				UnknownNode(array, "http://xml.netbeans.org/schema/GetDenominationsResponse:MESSAGE_RESPONSE");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read163_Item()
	{
		base.Reader.MoveToContent();
		object[] array = new object[0];
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				UnknownNode(array, "");
			}
			else
			{
				UnknownNode(array, "");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read164_getServiceProviderResponse()
	{
		base.Reader.MoveToContent();
		object[] array = new object[1];
		bool[] array2 = new bool[1];
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				if (!array2[0] && (object)base.Reader.LocalName == id101_MESSAGE_RESPONSE && (object)base.Reader.NamespaceURI == id103_Item)
				{
					array[0] = Read43_MESSAGE_RESPONSE2(isNullable: false, checkType: true);
					array2[0] = true;
				}
				else
				{
					UnknownNode(array, "http://xml.netbeans.org/schema/GetServiceProvidersResponse:MESSAGE_RESPONSE");
				}
			}
			else
			{
				UnknownNode(array, "http://xml.netbeans.org/schema/GetServiceProvidersResponse:MESSAGE_RESPONSE");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read165_Item()
	{
		base.Reader.MoveToContent();
		object[] array = new object[0];
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				UnknownNode(array, "");
			}
			else
			{
				UnknownNode(array, "");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read166_buyVoucherResponse()
	{
		base.Reader.MoveToContent();
		object[] array = new object[1];
		bool[] array2 = new bool[1];
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				if (!array2[0] && (object)base.Reader.LocalName == id101_MESSAGE_RESPONSE && (object)base.Reader.NamespaceURI == id104_Item)
				{
					array[0] = Read47_MESSAGE_RESPONSE4(isNullable: false, checkType: true);
					array2[0] = true;
				}
				else
				{
					UnknownNode(array, "http://xml.netbeans.org/schema/BuyResponse:MESSAGE_RESPONSE");
				}
			}
			else
			{
				UnknownNode(array, "http://xml.netbeans.org/schema/BuyResponse:MESSAGE_RESPONSE");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read167_buyVoucherResponseOutHeaders()
	{
		base.Reader.MoveToContent();
		object[] array = new object[0];
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				UnknownNode(array, "");
			}
			else
			{
				UnknownNode(array, "");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read168_authenticateResponse()
	{
		base.Reader.MoveToContent();
		object[] array = new object[1];
		bool[] array2 = new bool[1];
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				if (!array2[0] && (object)base.Reader.LocalName == id101_MESSAGE_RESPONSE && (object)base.Reader.NamespaceURI == id105_Item)
				{
					array[0] = Read49_MESSAGE_RESPONSE5(isNullable: false, checkType: true);
					array2[0] = true;
				}
				else
				{
					UnknownNode(array, "http://api.oneloadpk.com/schema/AuthenticationResponse:MESSAGE_RESPONSE");
				}
			}
			else
			{
				UnknownNode(array, "http://api.oneloadpk.com/schema/AuthenticationResponse:MESSAGE_RESPONSE");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read169_authenticateResponseOutHeaders()
	{
		base.Reader.MoveToContent();
		object[] array = new object[0];
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				UnknownNode(array, "");
			}
			else
			{
				UnknownNode(array, "");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read170_getBalanceResponse()
	{
		base.Reader.MoveToContent();
		object[] array = new object[1];
		bool[] array2 = new bool[1];
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				if (!array2[0] && (object)base.Reader.LocalName == id101_MESSAGE_RESPONSE && (object)base.Reader.NamespaceURI == id106_Item)
				{
					array[0] = Read53_MESSAGE_RESPONSE6(isNullable: false, checkType: true);
					array2[0] = true;
				}
				else
				{
					UnknownNode(array, "http://api.oneloadpk.com/schema/BalanceResponse:MESSAGE_RESPONSE");
				}
			}
			else
			{
				UnknownNode(array, "http://api.oneloadpk.com/schema/BalanceResponse:MESSAGE_RESPONSE");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read171_getBalanceResponseOutHeaders()
	{
		base.Reader.MoveToContent();
		object[] array = new object[0];
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				UnknownNode(array, "");
			}
			else
			{
				UnknownNode(array, "");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read172_CandelaReleaseInfoResponse()
	{
		base.Reader.MoveToContent();
		object[] array = new object[1];
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.IsStartElement(id107_CandelaReleaseInfoResponse, id108_httptempuriorg))
			{
				bool[] array2 = new bool[1];
				if (base.Reader.IsEmptyElement)
				{
					base.Reader.Skip();
					base.Reader.MoveToContent();
					continue;
				}
				base.Reader.ReadStartElement();
				base.Reader.MoveToContent();
				int whileIterations2 = 0;
				int readerCount2 = base.ReaderCount;
				while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
				{
					if (base.Reader.NodeType == XmlNodeType.Element)
					{
						if (!array2[0] && (object)base.Reader.LocalName == id109_CandelaReleaseInfoResult && (object)base.Reader.NamespaceURI == id108_httptempuriorg)
						{
							if (ReadNull())
							{
								array[0] = null;
							}
							else
							{
								array[0] = base.Reader.ReadElementString();
							}
							array2[0] = true;
						}
						else
						{
							UnknownNode(array, "http://tempuri.org/:CandelaReleaseInfoResult");
						}
					}
					else
					{
						UnknownNode(array, "http://tempuri.org/:CandelaReleaseInfoResult");
					}
					base.Reader.MoveToContent();
					CheckReaderCount(ref whileIterations2, ref readerCount2);
				}
				ReadEndElement();
			}
			else
			{
				UnknownNode(null, "http://tempuri.org/:CandelaReleaseInfoResponse");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read173_Item()
	{
		base.Reader.MoveToContent();
		object[] array = new object[0];
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				UnknownNode(array, "");
			}
			else
			{
				UnknownNode(array, "");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read174_getCompanyNameResponse()
	{
		base.Reader.MoveToContent();
		object[] array = new object[1];
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.IsStartElement(id110_getCompanyNameResponse, id108_httptempuriorg))
			{
				bool[] array2 = new bool[1];
				if (base.Reader.IsEmptyElement)
				{
					base.Reader.Skip();
					base.Reader.MoveToContent();
					continue;
				}
				base.Reader.ReadStartElement();
				base.Reader.MoveToContent();
				int whileIterations2 = 0;
				int readerCount2 = base.ReaderCount;
				while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
				{
					if (base.Reader.NodeType == XmlNodeType.Element)
					{
						if (!array2[0] && (object)base.Reader.LocalName == id111_getCompanyNameResult && (object)base.Reader.NamespaceURI == id108_httptempuriorg)
						{
							if (ReadNull())
							{
								array[0] = null;
							}
							else
							{
								array[0] = base.Reader.ReadElementString();
							}
							array2[0] = true;
						}
						else
						{
							UnknownNode(array, "http://tempuri.org/:getCompanyNameResult");
						}
					}
					else
					{
						UnknownNode(array, "http://tempuri.org/:getCompanyNameResult");
					}
					base.Reader.MoveToContent();
					CheckReaderCount(ref whileIterations2, ref readerCount2);
				}
				ReadEndElement();
			}
			else
			{
				UnknownNode(null, "http://tempuri.org/:getCompanyNameResponse");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read175_Item()
	{
		base.Reader.MoveToContent();
		object[] array = new object[0];
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				UnknownNode(array, "");
			}
			else
			{
				UnknownNode(array, "");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read176_GetDataResponse()
	{
		base.Reader.MoveToContent();
		object[] array = new object[1];
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.IsStartElement(id112_GetDataResponse, id108_httptempuriorg))
			{
				bool[] array2 = new bool[1];
				if (base.Reader.IsEmptyElement)
				{
					base.Reader.Skip();
					base.Reader.MoveToContent();
					continue;
				}
				base.Reader.ReadStartElement();
				base.Reader.MoveToContent();
				int whileIterations2 = 0;
				int readerCount2 = base.ReaderCount;
				while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
				{
					if (base.Reader.NodeType == XmlNodeType.Element)
					{
						if (!array2[0] && (object)base.Reader.LocalName == id113_GetDataResult && (object)base.Reader.NamespaceURI == id108_httptempuriorg)
						{
							if (ReadNull())
							{
								array[0] = null;
							}
							else
							{
								array[0] = base.Reader.ReadElementString();
							}
							array2[0] = true;
						}
						else
						{
							UnknownNode(array, "http://tempuri.org/:GetDataResult");
						}
					}
					else
					{
						UnknownNode(array, "http://tempuri.org/:GetDataResult");
					}
					base.Reader.MoveToContent();
					CheckReaderCount(ref whileIterations2, ref readerCount2);
				}
				ReadEndElement();
			}
			else
			{
				UnknownNode(null, "http://tempuri.org/:GetDataResponse");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read177_GetDataResponseOutHeaders()
	{
		base.Reader.MoveToContent();
		object[] array = new object[0];
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				UnknownNode(array, "");
			}
			else
			{
				UnknownNode(array, "");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read178_Item()
	{
		base.Reader.MoveToContent();
		object[] array = new object[1];
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.IsStartElement(id114_Item, id108_httptempuriorg))
			{
				bool[] array2 = new bool[1];
				if (base.Reader.IsEmptyElement)
				{
					base.Reader.Skip();
					base.Reader.MoveToContent();
					continue;
				}
				base.Reader.ReadStartElement();
				base.Reader.MoveToContent();
				int whileIterations2 = 0;
				int readerCount2 = base.ReaderCount;
				while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
				{
					if (base.Reader.NodeType == XmlNodeType.Element)
					{
						if (!array2[0] && (object)base.Reader.LocalName == id115_GetDataUsingDataContractResult && (object)base.Reader.NamespaceURI == id108_httptempuriorg)
						{
							array[0] = Read6_CompositeType(isNullable: true, checkType: true);
							array2[0] = true;
						}
						else
						{
							UnknownNode(array, "http://tempuri.org/:GetDataUsingDataContractResult");
						}
					}
					else
					{
						UnknownNode(array, "http://tempuri.org/:GetDataUsingDataContractResult");
					}
					base.Reader.MoveToContent();
					CheckReaderCount(ref whileIterations2, ref readerCount2);
				}
				ReadEndElement();
			}
			else
			{
				UnknownNode(null, "http://tempuri.org/:GetDataUsingDataContractResponse");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read179_Item()
	{
		base.Reader.MoveToContent();
		object[] array = new object[0];
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				UnknownNode(array, "");
			}
			else
			{
				UnknownNode(array, "");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read180_EstablishDBConnectionResponse()
	{
		base.Reader.MoveToContent();
		object[] array = new object[1];
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.IsStartElement(id116_EstablishDBConnectionResponse, id108_httptempuriorg))
			{
				bool[] array2 = new bool[1];
				if (base.Reader.IsEmptyElement)
				{
					base.Reader.Skip();
					base.Reader.MoveToContent();
					continue;
				}
				base.Reader.ReadStartElement();
				base.Reader.MoveToContent();
				int whileIterations2 = 0;
				int readerCount2 = base.ReaderCount;
				while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
				{
					if (base.Reader.NodeType == XmlNodeType.Element)
					{
						if (!array2[0] && (object)base.Reader.LocalName == id117_EstablishDBConnectionResult && (object)base.Reader.NamespaceURI == id108_httptempuriorg)
						{
							array[0] = Read3_MySqlConnection(isNullable: true, checkType: true);
							array2[0] = true;
						}
						else
						{
							UnknownNode(array, "http://tempuri.org/:EstablishDBConnectionResult");
						}
					}
					else
					{
						UnknownNode(array, "http://tempuri.org/:EstablishDBConnectionResult");
					}
					base.Reader.MoveToContent();
					CheckReaderCount(ref whileIterations2, ref readerCount2);
				}
				ReadEndElement();
			}
			else
			{
				UnknownNode(null, "http://tempuri.org/:EstablishDBConnectionResponse");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read181_Item()
	{
		base.Reader.MoveToContent();
		object[] array = new object[0];
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				UnknownNode(array, "");
			}
			else
			{
				UnknownNode(array, "");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read182_getKeyData_oldResponse()
	{
		base.Reader.MoveToContent();
		object[] array = new object[1];
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.IsStartElement(id118_getKeyData_oldResponse, id108_httptempuriorg))
			{
				bool[] array2 = new bool[1];
				if (base.Reader.IsEmptyElement)
				{
					base.Reader.Skip();
					base.Reader.MoveToContent();
					continue;
				}
				base.Reader.ReadStartElement();
				base.Reader.MoveToContent();
				int whileIterations2 = 0;
				int readerCount2 = base.ReaderCount;
				while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
				{
					if (base.Reader.NodeType == XmlNodeType.Element)
					{
						if (!array2[0] && (object)base.Reader.LocalName == id119_getKeyData_oldResult && (object)base.Reader.NamespaceURI == id108_httptempuriorg)
						{
							if (ReadNull())
							{
								array[0] = null;
							}
							else
							{
								array[0] = base.Reader.ReadElementString();
							}
							array2[0] = true;
						}
						else
						{
							UnknownNode(array, "http://tempuri.org/:getKeyData_oldResult");
						}
					}
					else
					{
						UnknownNode(array, "http://tempuri.org/:getKeyData_oldResult");
					}
					base.Reader.MoveToContent();
					CheckReaderCount(ref whileIterations2, ref readerCount2);
				}
				ReadEndElement();
			}
			else
			{
				UnknownNode(null, "http://tempuri.org/:getKeyData_oldResponse");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read183_Item()
	{
		base.Reader.MoveToContent();
		object[] array = new object[0];
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				UnknownNode(array, "");
			}
			else
			{
				UnknownNode(array, "");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read184_getKeyDataResponse()
	{
		base.Reader.MoveToContent();
		object[] array = new object[1];
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.IsStartElement(id120_getKeyDataResponse, id108_httptempuriorg))
			{
				bool[] array2 = new bool[1];
				if (base.Reader.IsEmptyElement)
				{
					base.Reader.Skip();
					base.Reader.MoveToContent();
					continue;
				}
				base.Reader.ReadStartElement();
				base.Reader.MoveToContent();
				int whileIterations2 = 0;
				int readerCount2 = base.ReaderCount;
				while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
				{
					if (base.Reader.NodeType == XmlNodeType.Element)
					{
						if (!array2[0] && (object)base.Reader.LocalName == id121_getKeyDataResult && (object)base.Reader.NamespaceURI == id108_httptempuriorg)
						{
							array[0] = (DataTable)ReadSerializable(new DataTable());
							array2[0] = true;
						}
						else
						{
							UnknownNode(array, "http://tempuri.org/:getKeyDataResult");
						}
					}
					else
					{
						UnknownNode(array, "http://tempuri.org/:getKeyDataResult");
					}
					base.Reader.MoveToContent();
					CheckReaderCount(ref whileIterations2, ref readerCount2);
				}
				ReadEndElement();
			}
			else
			{
				UnknownNode(null, "http://tempuri.org/:getKeyDataResponse");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read185_getKeyDataResponseOutHeaders()
	{
		base.Reader.MoveToContent();
		object[] array = new object[0];
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				UnknownNode(array, "");
			}
			else
			{
				UnknownNode(array, "");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read186_getKeyData_ListResponse()
	{
		base.Reader.MoveToContent();
		object[] array = new object[1];
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.IsStartElement(id122_getKeyData_ListResponse, id108_httptempuriorg))
			{
				bool[] array2 = new bool[1];
				if (base.Reader.IsEmptyElement)
				{
					base.Reader.Skip();
					base.Reader.MoveToContent();
					continue;
				}
				base.Reader.ReadStartElement();
				base.Reader.MoveToContent();
				int whileIterations2 = 0;
				int readerCount2 = base.ReaderCount;
				while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
				{
					if (base.Reader.NodeType == XmlNodeType.Element)
					{
						if (!array2[0] && (object)base.Reader.LocalName == id123_getKeyData_ListResult && (object)base.Reader.NamespaceURI == id108_httptempuriorg)
						{
							if (ReadNull())
							{
								array[0] = null;
							}
							else
							{
								array[0] = base.Reader.ReadElementString();
							}
							array2[0] = true;
						}
						else
						{
							UnknownNode(array, "http://tempuri.org/:getKeyData_ListResult");
						}
					}
					else
					{
						UnknownNode(array, "http://tempuri.org/:getKeyData_ListResult");
					}
					base.Reader.MoveToContent();
					CheckReaderCount(ref whileIterations2, ref readerCount2);
				}
				ReadEndElement();
			}
			else
			{
				UnknownNode(null, "http://tempuri.org/:getKeyData_ListResponse");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read187_Item()
	{
		base.Reader.MoveToContent();
		object[] array = new object[0];
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				UnknownNode(array, "");
			}
			else
			{
				UnknownNode(array, "");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read188_ActivateAndRegisterKeyResponse()
	{
		base.Reader.MoveToContent();
		object[] array = new object[1] { false };
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.IsStartElement(id124_ActivateAndRegisterKeyResponse, id108_httptempuriorg))
			{
				bool[] array2 = new bool[1];
				if (base.Reader.IsEmptyElement)
				{
					base.Reader.Skip();
					base.Reader.MoveToContent();
					continue;
				}
				base.Reader.ReadStartElement();
				base.Reader.MoveToContent();
				int whileIterations2 = 0;
				int readerCount2 = base.ReaderCount;
				while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
				{
					if (base.Reader.NodeType == XmlNodeType.Element)
					{
						if (!array2[0] && (object)base.Reader.LocalName == id125_ActivateAndRegisterKeyResult && (object)base.Reader.NamespaceURI == id108_httptempuriorg)
						{
							array[0] = XmlConvert.ToBoolean(base.Reader.ReadElementString());
							array2[0] = true;
						}
						else
						{
							UnknownNode(array, "http://tempuri.org/:ActivateAndRegisterKeyResult");
						}
					}
					else
					{
						UnknownNode(array, "http://tempuri.org/:ActivateAndRegisterKeyResult");
					}
					base.Reader.MoveToContent();
					CheckReaderCount(ref whileIterations2, ref readerCount2);
				}
				ReadEndElement();
			}
			else
			{
				UnknownNode(null, "http://tempuri.org/:ActivateAndRegisterKeyResponse");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read189_Item()
	{
		base.Reader.MoveToContent();
		object[] array = new object[0];
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				UnknownNode(array, "");
			}
			else
			{
				UnknownNode(array, "");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read190_RegisterKeyResponse()
	{
		base.Reader.MoveToContent();
		object[] array = new object[1] { false };
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.IsStartElement(id126_RegisterKeyResponse, id108_httptempuriorg))
			{
				bool[] array2 = new bool[1];
				if (base.Reader.IsEmptyElement)
				{
					base.Reader.Skip();
					base.Reader.MoveToContent();
					continue;
				}
				base.Reader.ReadStartElement();
				base.Reader.MoveToContent();
				int whileIterations2 = 0;
				int readerCount2 = base.ReaderCount;
				while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
				{
					if (base.Reader.NodeType == XmlNodeType.Element)
					{
						if (!array2[0] && (object)base.Reader.LocalName == id127_RegisterKeyResult && (object)base.Reader.NamespaceURI == id108_httptempuriorg)
						{
							array[0] = XmlConvert.ToBoolean(base.Reader.ReadElementString());
							array2[0] = true;
						}
						else
						{
							UnknownNode(array, "http://tempuri.org/:RegisterKeyResult");
						}
					}
					else
					{
						UnknownNode(array, "http://tempuri.org/:RegisterKeyResult");
					}
					base.Reader.MoveToContent();
					CheckReaderCount(ref whileIterations2, ref readerCount2);
				}
				ReadEndElement();
			}
			else
			{
				UnknownNode(null, "http://tempuri.org/:RegisterKeyResponse");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read191_RegisterKeyResponseOutHeaders()
	{
		base.Reader.MoveToContent();
		object[] array = new object[0];
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				UnknownNode(array, "");
			}
			else
			{
				UnknownNode(array, "");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read192_ActivateKeyResponse()
	{
		base.Reader.MoveToContent();
		object[] array = new object[1] { false };
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.IsStartElement(id128_ActivateKeyResponse, id108_httptempuriorg))
			{
				bool[] array2 = new bool[1];
				if (base.Reader.IsEmptyElement)
				{
					base.Reader.Skip();
					base.Reader.MoveToContent();
					continue;
				}
				base.Reader.ReadStartElement();
				base.Reader.MoveToContent();
				int whileIterations2 = 0;
				int readerCount2 = base.ReaderCount;
				while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
				{
					if (base.Reader.NodeType == XmlNodeType.Element)
					{
						if (!array2[0] && (object)base.Reader.LocalName == id129_ActivateKeyResult && (object)base.Reader.NamespaceURI == id108_httptempuriorg)
						{
							array[0] = XmlConvert.ToBoolean(base.Reader.ReadElementString());
							array2[0] = true;
						}
						else
						{
							UnknownNode(array, "http://tempuri.org/:ActivateKeyResult");
						}
					}
					else
					{
						UnknownNode(array, "http://tempuri.org/:ActivateKeyResult");
					}
					base.Reader.MoveToContent();
					CheckReaderCount(ref whileIterations2, ref readerCount2);
				}
				ReadEndElement();
			}
			else
			{
				UnknownNode(null, "http://tempuri.org/:ActivateKeyResponse");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read193_ActivateKeyResponseOutHeaders()
	{
		base.Reader.MoveToContent();
		object[] array = new object[0];
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				UnknownNode(array, "");
			}
			else
			{
				UnknownNode(array, "");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read194_ExpiryDateUpdationResponse()
	{
		base.Reader.MoveToContent();
		object[] array = new object[1];
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.IsStartElement(id130_ExpiryDateUpdationResponse, id108_httptempuriorg))
			{
				bool[] array2 = new bool[1];
				if (base.Reader.IsEmptyElement)
				{
					base.Reader.Skip();
					base.Reader.MoveToContent();
					continue;
				}
				base.Reader.ReadStartElement();
				base.Reader.MoveToContent();
				int whileIterations2 = 0;
				int readerCount2 = base.ReaderCount;
				while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
				{
					if (base.Reader.NodeType == XmlNodeType.Element)
					{
						if (!array2[0] && (object)base.Reader.LocalName == id131_ExpiryDateUpdationResult && (object)base.Reader.NamespaceURI == id108_httptempuriorg)
						{
							if (ReadNull())
							{
								array[0] = null;
							}
							else
							{
								array[0] = base.Reader.ReadElementString();
							}
							array2[0] = true;
						}
						else
						{
							UnknownNode(array, "http://tempuri.org/:ExpiryDateUpdationResult");
						}
					}
					else
					{
						UnknownNode(array, "http://tempuri.org/:ExpiryDateUpdationResult");
					}
					base.Reader.MoveToContent();
					CheckReaderCount(ref whileIterations2, ref readerCount2);
				}
				ReadEndElement();
			}
			else
			{
				UnknownNode(null, "http://tempuri.org/:ExpiryDateUpdationResponse");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read195_Item()
	{
		base.Reader.MoveToContent();
		object[] array = new object[0];
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				UnknownNode(array, "");
			}
			else
			{
				UnknownNode(array, "");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read196_ReleaseUpdateResponse()
	{
		base.Reader.MoveToContent();
		object[] array = new object[1] { false };
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.IsStartElement(id132_ReleaseUpdateResponse, id108_httptempuriorg))
			{
				bool[] array2 = new bool[1];
				if (base.Reader.IsEmptyElement)
				{
					base.Reader.Skip();
					base.Reader.MoveToContent();
					continue;
				}
				base.Reader.ReadStartElement();
				base.Reader.MoveToContent();
				int whileIterations2 = 0;
				int readerCount2 = base.ReaderCount;
				while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
				{
					if (base.Reader.NodeType == XmlNodeType.Element)
					{
						if (!array2[0] && (object)base.Reader.LocalName == id133_ReleaseUpdateResult && (object)base.Reader.NamespaceURI == id108_httptempuriorg)
						{
							array[0] = XmlConvert.ToBoolean(base.Reader.ReadElementString());
							array2[0] = true;
						}
						else
						{
							UnknownNode(array, "http://tempuri.org/:ReleaseUpdateResult");
						}
					}
					else
					{
						UnknownNode(array, "http://tempuri.org/:ReleaseUpdateResult");
					}
					base.Reader.MoveToContent();
					CheckReaderCount(ref whileIterations2, ref readerCount2);
				}
				ReadEndElement();
			}
			else
			{
				UnknownNode(null, "http://tempuri.org/:ReleaseUpdateResponse");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read197_Item()
	{
		base.Reader.MoveToContent();
		object[] array = new object[0];
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				UnknownNode(array, "");
			}
			else
			{
				UnknownNode(array, "");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read198_Item()
	{
		base.Reader.MoveToContent();
		object[] array = new object[1];
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.IsStartElement(id134_Item, id108_httptempuriorg))
			{
				bool[] array2 = new bool[1];
				if (base.Reader.IsEmptyElement)
				{
					base.Reader.Skip();
					base.Reader.MoveToContent();
					continue;
				}
				base.Reader.ReadStartElement();
				base.Reader.MoveToContent();
				int whileIterations2 = 0;
				int readerCount2 = base.ReaderCount;
				while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
				{
					if (base.Reader.NodeType == XmlNodeType.Element)
					{
						if (!array2[0] && (object)base.Reader.LocalName == id135_Item && (object)base.Reader.NamespaceURI == id108_httptempuriorg)
						{
							if (ReadNull())
							{
								array[0] = null;
							}
							else
							{
								array[0] = base.Reader.ReadElementString();
							}
							array2[0] = true;
						}
						else
						{
							UnknownNode(array, "http://tempuri.org/:UpdateLicenseInfoInCandelaResult");
						}
					}
					else
					{
						UnknownNode(array, "http://tempuri.org/:UpdateLicenseInfoInCandelaResult");
					}
					base.Reader.MoveToContent();
					CheckReaderCount(ref whileIterations2, ref readerCount2);
				}
				ReadEndElement();
			}
			else
			{
				UnknownNode(null, "http://tempuri.org/:UpdateLicenseInfoInCandelaResponse");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read199_Item()
	{
		base.Reader.MoveToContent();
		object[] array = new object[0];
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				UnknownNode(array, "");
			}
			else
			{
				UnknownNode(array, "");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read200_CandelaReleasesResponse()
	{
		base.Reader.MoveToContent();
		object[] array = new object[1];
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.IsStartElement(id136_CandelaReleasesResponse, id108_httptempuriorg))
			{
				bool[] array2 = new bool[1];
				if (base.Reader.IsEmptyElement)
				{
					base.Reader.Skip();
					base.Reader.MoveToContent();
					continue;
				}
				base.Reader.ReadStartElement();
				base.Reader.MoveToContent();
				int whileIterations2 = 0;
				int readerCount2 = base.ReaderCount;
				while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
				{
					if (base.Reader.NodeType == XmlNodeType.Element)
					{
						if (!array2[0] && (object)base.Reader.LocalName == id137_CandelaReleasesResult && (object)base.Reader.NamespaceURI == id108_httptempuriorg)
						{
							if (ReadNull())
							{
								array[0] = null;
							}
							else
							{
								array[0] = base.Reader.ReadElementString();
							}
							array2[0] = true;
						}
						else
						{
							UnknownNode(array, "http://tempuri.org/:CandelaReleasesResult");
						}
					}
					else
					{
						UnknownNode(array, "http://tempuri.org/:CandelaReleasesResult");
					}
					base.Reader.MoveToContent();
					CheckReaderCount(ref whileIterations2, ref readerCount2);
				}
				ReadEndElement();
			}
			else
			{
				UnknownNode(null, "http://tempuri.org/:CandelaReleasesResponse");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read201_Item()
	{
		base.Reader.MoveToContent();
		object[] array = new object[0];
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				UnknownNode(array, "");
			}
			else
			{
				UnknownNode(array, "");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	private MySqlConnection Read3_MySqlConnection(bool isNullable, bool checkType)
	{
		XmlQualifiedName xmlQualifiedName = (checkType ? GetXsiType() : null);
		bool flag = false;
		if (isNullable)
		{
			flag = ReadNull();
		}
		if (checkType && !(xmlQualifiedName == null) && ((object)xmlQualifiedName.Name != id138_MySqlConnection || (object)xmlQualifiedName.Namespace != id139_Item))
		{
			throw CreateUnknownTypeException(xmlQualifiedName);
		}
		if (flag)
		{
			return null;
		}
		MySqlConnection mySqlConnection = new MySqlConnection();
		bool[] array = new bool[3];
		while (base.Reader.MoveToNextAttribute())
		{
			if (!IsXmlnsAttribute(base.Reader.Name))
			{
				UnknownNode(mySqlConnection);
			}
		}
		base.Reader.MoveToElement();
		if (base.Reader.IsEmptyElement)
		{
			base.Reader.Skip();
			return mySqlConnection;
		}
		base.Reader.ReadStartElement();
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				if (!array[0] && (object)base.Reader.LocalName == id140___identity && (object)base.Reader.NamespaceURI == id141_Item)
				{
					mySqlConnection.__identity = Read1_Object(isNullable: true, checkType: true);
					array[0] = true;
				}
				else if (!array[1] && (object)base.Reader.LocalName == id142_Site && (object)base.Reader.NamespaceURI == id143_Item)
				{
					mySqlConnection.Site = Read1_Object(isNullable: true, checkType: true);
					array[1] = true;
				}
				else if (!array[2] && (object)base.Reader.LocalName == id144_ConnectionString && (object)base.Reader.NamespaceURI == id145_Item)
				{
					if (ReadNull())
					{
						mySqlConnection.ConnectionString = null;
					}
					else
					{
						mySqlConnection.ConnectionString = base.Reader.ReadElementString();
					}
					array[2] = true;
				}
				else
				{
					UnknownNode(mySqlConnection, "http://schemas.datacontract.org/2004/07/System:__identity, http://schemas.datacontract.org/2004/07/System.ComponentModel:Site, http://schemas.datacontract.org/2004/07/System.Data.Common:ConnectionString");
				}
			}
			else
			{
				UnknownNode(mySqlConnection, "http://schemas.datacontract.org/2004/07/System:__identity, http://schemas.datacontract.org/2004/07/System.ComponentModel:Site, http://schemas.datacontract.org/2004/07/System.Data.Common:ConnectionString");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		ReadEndElement();
		return mySqlConnection;
	}

	private object Read1_Object(bool isNullable, bool checkType)
	{
		XmlQualifiedName xmlQualifiedName = (checkType ? GetXsiType() : null);
		bool flag = false;
		if (isNullable)
		{
			flag = ReadNull();
		}
		if (checkType)
		{
			if (flag)
			{
				if (xmlQualifiedName != null)
				{
					return ReadTypedNull(xmlQualifiedName);
				}
				return null;
			}
			if (xmlQualifiedName == null)
			{
				return ReadTypedPrimitive(new XmlQualifiedName("anyType", "http://www.w3.org/2001/XMLSchema"));
			}
			if ((object)xmlQualifiedName.Name == id146_CompositeType && (object)xmlQualifiedName.Namespace == id147_Item)
			{
				return Read6_CompositeType(isNullable, checkType: false);
			}
			if ((object)xmlQualifiedName.Name == id148_MarshalByRefObject && (object)xmlQualifiedName.Namespace == id141_Item)
			{
				return Read5_MarshalByRefObject(isNullable, checkType: false);
			}
			if ((object)xmlQualifiedName.Name == id149_Component && (object)xmlQualifiedName.Namespace == id143_Item)
			{
				return Read4_Component(isNullable, checkType: false);
			}
			if ((object)xmlQualifiedName.Name == id150_DbConnection && (object)xmlQualifiedName.Namespace == id145_Item)
			{
				return Read2_DbConnection(isNullable, checkType: false);
			}
			if ((object)xmlQualifiedName.Name == id138_MySqlConnection && (object)xmlQualifiedName.Namespace == id139_Item)
			{
				return Read3_MySqlConnection(isNullable, checkType: false);
			}
			if ((object)xmlQualifiedName.Name == id151_ArrayOfRFIDMappingDetail && (object)xmlQualifiedName.Namespace == id2_httpwwwlumensoftbiz)
			{
				RFIDMappingDetail[] result = null;
				if (!ReadNull())
				{
					RFIDMappingDetail[] array = null;
					int num = 0;
					if (base.Reader.IsEmptyElement)
					{
						base.Reader.Skip();
					}
					else
					{
						base.Reader.ReadStartElement();
						base.Reader.MoveToContent();
						int whileIterations = 0;
						int readerCount = base.ReaderCount;
						while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
						{
							if (base.Reader.NodeType == XmlNodeType.Element)
							{
								if ((object)base.Reader.LocalName == id152_RFIDMappingDetail && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
								{
									array = (RFIDMappingDetail[])EnsureArrayIndex(array, num, typeof(RFIDMappingDetail));
									array[num++] = Read8_RFIDMappingDetail(isNullable: true, checkType: true);
								}
								else
								{
									UnknownNode(null, "http://www.lumensoft.biz/:RFIDMappingDetail");
								}
							}
							else
							{
								UnknownNode(null, "http://www.lumensoft.biz/:RFIDMappingDetail");
							}
							base.Reader.MoveToContent();
							CheckReaderCount(ref whileIterations, ref readerCount);
						}
						ReadEndElement();
					}
					result = (RFIDMappingDetail[])ShrinkArray(array, num, typeof(RFIDMappingDetail), isNullable: false);
				}
				return result;
			}
			if ((object)xmlQualifiedName.Name == id153_ArrayOfCouponNoDetail && (object)xmlQualifiedName.Namespace == id2_httpwwwlumensoftbiz)
			{
				CouponNoDetail[] result2 = null;
				if (!ReadNull())
				{
					CouponNoDetail[] array2 = null;
					int num2 = 0;
					if (base.Reader.IsEmptyElement)
					{
						base.Reader.Skip();
					}
					else
					{
						base.Reader.ReadStartElement();
						base.Reader.MoveToContent();
						int whileIterations2 = 0;
						int readerCount2 = base.ReaderCount;
						while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
						{
							if (base.Reader.NodeType == XmlNodeType.Element)
							{
								if ((object)base.Reader.LocalName == id154_CouponNoDetail && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
								{
									array2 = (CouponNoDetail[])EnsureArrayIndex(array2, num2, typeof(CouponNoDetail));
									array2[num2++] = Read11_CouponNoDetail(isNullable: true, checkType: true);
								}
								else
								{
									UnknownNode(null, "http://www.lumensoft.biz/:CouponNoDetail");
								}
							}
							else
							{
								UnknownNode(null, "http://www.lumensoft.biz/:CouponNoDetail");
							}
							base.Reader.MoveToContent();
							CheckReaderCount(ref whileIterations2, ref readerCount2);
						}
						ReadEndElement();
					}
					result2 = (CouponNoDetail[])ShrinkArray(array2, num2, typeof(CouponNoDetail), isNullable: false);
				}
				return result2;
			}
			if ((object)xmlQualifiedName.Name == id155_Item && (object)xmlQualifiedName.Namespace == id2_httpwwwlumensoftbiz)
			{
				GiftCardGenerationService[] result3 = null;
				if (!ReadNull())
				{
					GiftCardGenerationService[] array3 = null;
					int num3 = 0;
					if (base.Reader.IsEmptyElement)
					{
						base.Reader.Skip();
					}
					else
					{
						base.Reader.ReadStartElement();
						base.Reader.MoveToContent();
						int whileIterations3 = 0;
						int readerCount3 = base.ReaderCount;
						while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
						{
							if (base.Reader.NodeType == XmlNodeType.Element)
							{
								if ((object)base.Reader.LocalName == id156_GiftCardGenerationService && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
								{
									array3 = (GiftCardGenerationService[])EnsureArrayIndex(array3, num3, typeof(GiftCardGenerationService));
									array3[num3++] = Read13_GiftCardGenerationService(isNullable: true, checkType: true);
								}
								else
								{
									UnknownNode(null, "http://www.lumensoft.biz/:GiftCardGenerationService");
								}
							}
							else
							{
								UnknownNode(null, "http://www.lumensoft.biz/:GiftCardGenerationService");
							}
							base.Reader.MoveToContent();
							CheckReaderCount(ref whileIterations3, ref readerCount3);
						}
						ReadEndElement();
					}
					result3 = (GiftCardGenerationService[])ShrinkArray(array3, num3, typeof(GiftCardGenerationService), isNullable: false);
				}
				return result3;
			}
			if ((object)xmlQualifiedName.Name == id157_ArrayOfGftCardList && (object)xmlQualifiedName.Namespace == id2_httpwwwlumensoftbiz)
			{
				GftCardList[] result4 = null;
				if (!ReadNull())
				{
					GftCardList[] array4 = null;
					int num4 = 0;
					if (base.Reader.IsEmptyElement)
					{
						base.Reader.Skip();
					}
					else
					{
						base.Reader.ReadStartElement();
						base.Reader.MoveToContent();
						int whileIterations4 = 0;
						int readerCount4 = base.ReaderCount;
						while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
						{
							if (base.Reader.NodeType == XmlNodeType.Element)
							{
								if ((object)base.Reader.LocalName == id158_GftCardList && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
								{
									array4 = (GftCardList[])EnsureArrayIndex(array4, num4, typeof(GftCardList));
									array4[num4++] = Read14_GftCardList(isNullable: true, checkType: true);
								}
								else
								{
									UnknownNode(null, "http://www.lumensoft.biz/:GftCardList");
								}
							}
							else
							{
								UnknownNode(null, "http://www.lumensoft.biz/:GftCardList");
							}
							base.Reader.MoveToContent();
							CheckReaderCount(ref whileIterations4, ref readerCount4);
						}
						ReadEndElement();
					}
					result4 = (GftCardList[])ShrinkArray(array4, num4, typeof(GftCardList), isNullable: false);
				}
				return result4;
			}
			if ((object)xmlQualifiedName.Name == id159_ArrayOfDataLog && (object)xmlQualifiedName.Namespace == id2_httpwwwlumensoftbiz)
			{
				DataLog[] result5 = null;
				if (!ReadNull())
				{
					DataLog[] array5 = null;
					int num5 = 0;
					if (base.Reader.IsEmptyElement)
					{
						base.Reader.Skip();
					}
					else
					{
						base.Reader.ReadStartElement();
						base.Reader.MoveToContent();
						int whileIterations5 = 0;
						int readerCount5 = base.ReaderCount;
						while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
						{
							if (base.Reader.NodeType == XmlNodeType.Element)
							{
								if ((object)base.Reader.LocalName == id90_DataLog && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
								{
									array5 = (DataLog[])EnsureArrayIndex(array5, num5, typeof(DataLog));
									array5[num5++] = Read15_DataLog(isNullable: true, checkType: true);
								}
								else
								{
									UnknownNode(null, "http://www.lumensoft.biz/:DataLog");
								}
							}
							else
							{
								UnknownNode(null, "http://www.lumensoft.biz/:DataLog");
							}
							base.Reader.MoveToContent();
							CheckReaderCount(ref whileIterations5, ref readerCount5);
						}
						ReadEndElement();
					}
					result5 = (DataLog[])ShrinkArray(array5, num5, typeof(DataLog), isNullable: false);
				}
				return result5;
			}
			if ((object)xmlQualifiedName.Name == id160_Item && (object)xmlQualifiedName.Namespace == id102_Item)
			{
				MESSAGE_RESPONSEDENOMINATIONS[] result6 = null;
				if (!ReadNull())
				{
					MESSAGE_RESPONSEDENOMINATIONS[] array6 = null;
					int num6 = 0;
					if (base.Reader.IsEmptyElement)
					{
						base.Reader.Skip();
					}
					else
					{
						base.Reader.ReadStartElement();
						base.Reader.MoveToContent();
						int whileIterations6 = 0;
						int readerCount6 = base.ReaderCount;
						while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
						{
							if (base.Reader.NodeType == XmlNodeType.Element)
							{
								if ((object)base.Reader.LocalName == id161_DENOMINATIONS && (object)base.Reader.NamespaceURI == id102_Item)
								{
									array6 = (MESSAGE_RESPONSEDENOMINATIONS[])EnsureArrayIndex(array6, num6, typeof(MESSAGE_RESPONSEDENOMINATIONS));
									array6[num6++] = Read19_MESSAGE_RESPONSEDENOMINATIONS(isNullable: false, checkType: true);
								}
								else
								{
									UnknownNode(null, "http://xml.netbeans.org/schema/GetDenominationsResponse:DENOMINATIONS");
								}
							}
							else
							{
								UnknownNode(null, "http://xml.netbeans.org/schema/GetDenominationsResponse:DENOMINATIONS");
							}
							base.Reader.MoveToContent();
							CheckReaderCount(ref whileIterations6, ref readerCount6);
						}
						ReadEndElement();
					}
					result6 = (MESSAGE_RESPONSEDENOMINATIONS[])ShrinkArray(array6, num6, typeof(MESSAGE_RESPONSEDENOMINATIONS), isNullable: false);
				}
				return result6;
			}
			if ((object)xmlQualifiedName.Name == id162_Item && (object)xmlQualifiedName.Namespace == id103_Item)
			{
				MESSAGE_RESPONSECOMPANIES_LIST[] result7 = null;
				if (!ReadNull())
				{
					MESSAGE_RESPONSECOMPANIES_LIST[] array7 = null;
					int num7 = 0;
					if (base.Reader.IsEmptyElement)
					{
						base.Reader.Skip();
					}
					else
					{
						base.Reader.ReadStartElement();
						base.Reader.MoveToContent();
						int whileIterations7 = 0;
						int readerCount7 = base.ReaderCount;
						while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
						{
							if (base.Reader.NodeType == XmlNodeType.Element)
							{
								if ((object)base.Reader.LocalName == id163_COMPANIES_LIST && (object)base.Reader.NamespaceURI == id103_Item)
								{
									array7 = (MESSAGE_RESPONSECOMPANIES_LIST[])EnsureArrayIndex(array7, num7, typeof(MESSAGE_RESPONSECOMPANIES_LIST));
									array7[num7++] = Read23_MESSAGE_RESPONSECOMPANIES_LIST(isNullable: false, checkType: true);
								}
								else
								{
									UnknownNode(null, "http://xml.netbeans.org/schema/GetServiceProvidersResponse:COMPANIES_LIST");
								}
							}
							else
							{
								UnknownNode(null, "http://xml.netbeans.org/schema/GetServiceProvidersResponse:COMPANIES_LIST");
							}
							base.Reader.MoveToContent();
							CheckReaderCount(ref whileIterations7, ref readerCount7);
						}
						ReadEndElement();
					}
					result7 = (MESSAGE_RESPONSECOMPANIES_LIST[])ShrinkArray(array7, num7, typeof(MESSAGE_RESPONSECOMPANIES_LIST), isNullable: false);
				}
				return result7;
			}
			if ((object)xmlQualifiedName.Name == id160_Item && (object)xmlQualifiedName.Namespace == id102_Item)
			{
				MESSAGE_RESPONSEDENOMINATIONS[] result8 = null;
				if (!ReadNull())
				{
					MESSAGE_RESPONSEDENOMINATIONS[] array8 = null;
					int num8 = 0;
					if (base.Reader.IsEmptyElement)
					{
						base.Reader.Skip();
					}
					else
					{
						base.Reader.ReadStartElement();
						base.Reader.MoveToContent();
						int whileIterations8 = 0;
						int readerCount8 = base.ReaderCount;
						while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
						{
							if (base.Reader.NodeType == XmlNodeType.Element)
							{
								if ((object)base.Reader.LocalName == id161_DENOMINATIONS && (object)base.Reader.NamespaceURI == id102_Item)
								{
									array8 = (MESSAGE_RESPONSEDENOMINATIONS[])EnsureArrayIndex(array8, num8, typeof(MESSAGE_RESPONSEDENOMINATIONS));
									array8[num8++] = Read38_MESSAGE_RESPONSEDENOMINATIONS(isNullable: false, checkType: true);
								}
								else
								{
									UnknownNode(null, "http://xml.netbeans.org/schema/GetDenominationsResponse:DENOMINATIONS");
								}
							}
							else
							{
								UnknownNode(null, "http://xml.netbeans.org/schema/GetDenominationsResponse:DENOMINATIONS");
							}
							base.Reader.MoveToContent();
							CheckReaderCount(ref whileIterations8, ref readerCount8);
						}
						ReadEndElement();
					}
					result8 = (MESSAGE_RESPONSEDENOMINATIONS[])ShrinkArray(array8, num8, typeof(MESSAGE_RESPONSEDENOMINATIONS), isNullable: false);
				}
				return result8;
			}
			if ((object)xmlQualifiedName.Name == id162_Item && (object)xmlQualifiedName.Namespace == id103_Item)
			{
				MESSAGE_RESPONSECOMPANIES_LIST[] result9 = null;
				if (!ReadNull())
				{
					MESSAGE_RESPONSECOMPANIES_LIST[] array9 = null;
					int num9 = 0;
					if (base.Reader.IsEmptyElement)
					{
						base.Reader.Skip();
					}
					else
					{
						base.Reader.ReadStartElement();
						base.Reader.MoveToContent();
						int whileIterations9 = 0;
						int readerCount9 = base.ReaderCount;
						while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
						{
							if (base.Reader.NodeType == XmlNodeType.Element)
							{
								if ((object)base.Reader.LocalName == id163_COMPANIES_LIST && (object)base.Reader.NamespaceURI == id103_Item)
								{
									array9 = (MESSAGE_RESPONSECOMPANIES_LIST[])EnsureArrayIndex(array9, num9, typeof(MESSAGE_RESPONSECOMPANIES_LIST));
									array9[num9++] = Read42_MESSAGE_RESPONSECOMPANIES_LIST(isNullable: false, checkType: true);
								}
								else
								{
									UnknownNode(null, "http://xml.netbeans.org/schema/GetServiceProvidersResponse:COMPANIES_LIST");
								}
							}
							else
							{
								UnknownNode(null, "http://xml.netbeans.org/schema/GetServiceProvidersResponse:COMPANIES_LIST");
							}
							base.Reader.MoveToContent();
							CheckReaderCount(ref whileIterations9, ref readerCount9);
						}
						ReadEndElement();
					}
					result9 = (MESSAGE_RESPONSECOMPANIES_LIST[])ShrinkArray(array9, num9, typeof(MESSAGE_RESPONSECOMPANIES_LIST), isNullable: false);
				}
				return result9;
			}
			return ReadTypedPrimitive(xmlQualifiedName);
		}
		if (flag)
		{
			return null;
		}
		object obj = new object();
		while (base.Reader.MoveToNextAttribute())
		{
			if (!IsXmlnsAttribute(base.Reader.Name))
			{
				UnknownNode(obj);
			}
		}
		base.Reader.MoveToElement();
		if (base.Reader.IsEmptyElement)
		{
			base.Reader.Skip();
			return obj;
		}
		base.Reader.ReadStartElement();
		base.Reader.MoveToContent();
		int whileIterations10 = 0;
		int readerCount10 = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				UnknownNode(obj, "");
			}
			else
			{
				UnknownNode(obj, "");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations10, ref readerCount10);
		}
		ReadEndElement();
		return obj;
	}

	private MESSAGE_RESPONSECOMPANIES_LIST Read42_MESSAGE_RESPONSECOMPANIES_LIST(bool isNullable, bool checkType)
	{
		XmlQualifiedName xmlQualifiedName = (checkType ? GetXsiType() : null);
		bool flag = false;
		if (isNullable)
		{
			flag = ReadNull();
		}
		if (checkType && !(xmlQualifiedName == null) && ((object)xmlQualifiedName.Name != id164_Item || (object)xmlQualifiedName.Namespace != id103_Item))
		{
			throw CreateUnknownTypeException(xmlQualifiedName);
		}
		if (flag)
		{
			return null;
		}
		MESSAGE_RESPONSECOMPANIES_LIST mESSAGE_RESPONSECOMPANIES_LIST = new MESSAGE_RESPONSECOMPANIES_LIST();
		bool[] array = new bool[3];
		while (base.Reader.MoveToNextAttribute())
		{
			if (!IsXmlnsAttribute(base.Reader.Name))
			{
				UnknownNode(mESSAGE_RESPONSECOMPANIES_LIST);
			}
		}
		base.Reader.MoveToElement();
		if (base.Reader.IsEmptyElement)
		{
			base.Reader.Skip();
			return mESSAGE_RESPONSECOMPANIES_LIST;
		}
		base.Reader.ReadStartElement();
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				if (!array[0] && (object)base.Reader.LocalName == id165_COMPANY_NAME && (object)base.Reader.NamespaceURI == id103_Item)
				{
					mESSAGE_RESPONSECOMPANIES_LIST.COMPANY_NAME = base.Reader.ReadElementString();
					array[0] = true;
				}
				else if (!array[1] && (object)base.Reader.LocalName == id166_COMPANY_SHORT_NAME && (object)base.Reader.NamespaceURI == id103_Item)
				{
					mESSAGE_RESPONSECOMPANIES_LIST.COMPANY_SHORT_NAME = base.Reader.ReadElementString();
					array[1] = true;
				}
				else if (!array[2] && (object)base.Reader.LocalName == id167_COMPANY_TYPE && (object)base.Reader.NamespaceURI == id103_Item)
				{
					mESSAGE_RESPONSECOMPANIES_LIST.COMPANY_TYPE = base.Reader.ReadElementString();
					array[2] = true;
				}
				else
				{
					UnknownNode(mESSAGE_RESPONSECOMPANIES_LIST, "http://xml.netbeans.org/schema/GetServiceProvidersResponse:COMPANY_NAME, http://xml.netbeans.org/schema/GetServiceProvidersResponse:COMPANY_SHORT_NAME, http://xml.netbeans.org/schema/GetServiceProvidersResponse:COMPANY_TYPE");
				}
			}
			else
			{
				UnknownNode(mESSAGE_RESPONSECOMPANIES_LIST, "http://xml.netbeans.org/schema/GetServiceProvidersResponse:COMPANY_NAME, http://xml.netbeans.org/schema/GetServiceProvidersResponse:COMPANY_SHORT_NAME, http://xml.netbeans.org/schema/GetServiceProvidersResponse:COMPANY_TYPE");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		ReadEndElement();
		return mESSAGE_RESPONSECOMPANIES_LIST;
	}

	private MESSAGE_RESPONSEDENOMINATIONS Read38_MESSAGE_RESPONSEDENOMINATIONS(bool isNullable, bool checkType)
	{
		XmlQualifiedName xmlQualifiedName = (checkType ? GetXsiType() : null);
		bool flag = false;
		if (isNullable)
		{
			flag = ReadNull();
		}
		if (checkType && !(xmlQualifiedName == null) && ((object)xmlQualifiedName.Name != id164_Item || (object)xmlQualifiedName.Namespace != id102_Item))
		{
			throw CreateUnknownTypeException(xmlQualifiedName);
		}
		if (flag)
		{
			return null;
		}
		MESSAGE_RESPONSEDENOMINATIONS mESSAGE_RESPONSEDENOMINATIONS = new MESSAGE_RESPONSEDENOMINATIONS();
		bool[] array = new bool[2];
		while (base.Reader.MoveToNextAttribute())
		{
			if (!IsXmlnsAttribute(base.Reader.Name))
			{
				UnknownNode(mESSAGE_RESPONSEDENOMINATIONS);
			}
		}
		base.Reader.MoveToElement();
		if (base.Reader.IsEmptyElement)
		{
			base.Reader.Skip();
			return mESSAGE_RESPONSEDENOMINATIONS;
		}
		base.Reader.ReadStartElement();
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				if (!array[0] && (object)base.Reader.LocalName == id166_COMPANY_SHORT_NAME && (object)base.Reader.NamespaceURI == id102_Item)
				{
					mESSAGE_RESPONSEDENOMINATIONS.COMPANY_SHORT_NAME = base.Reader.ReadElementString();
					array[0] = true;
				}
				else if (!array[1] && (object)base.Reader.LocalName == id168_AMOUNT && (object)base.Reader.NamespaceURI == id102_Item)
				{
					mESSAGE_RESPONSEDENOMINATIONS.AMOUNT = XmlConvert.ToDouble(base.Reader.ReadElementString());
					array[1] = true;
				}
				else
				{
					UnknownNode(mESSAGE_RESPONSEDENOMINATIONS, "http://xml.netbeans.org/schema/GetDenominationsResponse:COMPANY_SHORT_NAME, http://xml.netbeans.org/schema/GetDenominationsResponse:AMOUNT");
				}
			}
			else
			{
				UnknownNode(mESSAGE_RESPONSEDENOMINATIONS, "http://xml.netbeans.org/schema/GetDenominationsResponse:COMPANY_SHORT_NAME, http://xml.netbeans.org/schema/GetDenominationsResponse:AMOUNT");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		ReadEndElement();
		return mESSAGE_RESPONSEDENOMINATIONS;
	}

	private MESSAGE_RESPONSECOMPANIES_LIST Read23_MESSAGE_RESPONSECOMPANIES_LIST(bool isNullable, bool checkType)
	{
		XmlQualifiedName xmlQualifiedName = (checkType ? GetXsiType() : null);
		bool flag = false;
		if (isNullable)
		{
			flag = ReadNull();
		}
		if (checkType && !(xmlQualifiedName == null) && ((object)xmlQualifiedName.Name != id164_Item || (object)xmlQualifiedName.Namespace != id103_Item))
		{
			throw CreateUnknownTypeException(xmlQualifiedName);
		}
		if (flag)
		{
			return null;
		}
		MESSAGE_RESPONSECOMPANIES_LIST mESSAGE_RESPONSECOMPANIES_LIST = new MESSAGE_RESPONSECOMPANIES_LIST();
		bool[] array = new bool[3];
		while (base.Reader.MoveToNextAttribute())
		{
			if (!IsXmlnsAttribute(base.Reader.Name))
			{
				UnknownNode(mESSAGE_RESPONSECOMPANIES_LIST);
			}
		}
		base.Reader.MoveToElement();
		if (base.Reader.IsEmptyElement)
		{
			base.Reader.Skip();
			return mESSAGE_RESPONSECOMPANIES_LIST;
		}
		base.Reader.ReadStartElement();
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				if (!array[0] && (object)base.Reader.LocalName == id165_COMPANY_NAME && (object)base.Reader.NamespaceURI == id103_Item)
				{
					mESSAGE_RESPONSECOMPANIES_LIST.COMPANY_NAME = base.Reader.ReadElementString();
					array[0] = true;
				}
				else if (!array[1] && (object)base.Reader.LocalName == id166_COMPANY_SHORT_NAME && (object)base.Reader.NamespaceURI == id103_Item)
				{
					mESSAGE_RESPONSECOMPANIES_LIST.COMPANY_SHORT_NAME = base.Reader.ReadElementString();
					array[1] = true;
				}
				else if (!array[2] && (object)base.Reader.LocalName == id167_COMPANY_TYPE && (object)base.Reader.NamespaceURI == id103_Item)
				{
					mESSAGE_RESPONSECOMPANIES_LIST.COMPANY_TYPE = base.Reader.ReadElementString();
					array[2] = true;
				}
				else
				{
					UnknownNode(mESSAGE_RESPONSECOMPANIES_LIST, "http://xml.netbeans.org/schema/GetServiceProvidersResponse:COMPANY_NAME, http://xml.netbeans.org/schema/GetServiceProvidersResponse:COMPANY_SHORT_NAME, http://xml.netbeans.org/schema/GetServiceProvidersResponse:COMPANY_TYPE");
				}
			}
			else
			{
				UnknownNode(mESSAGE_RESPONSECOMPANIES_LIST, "http://xml.netbeans.org/schema/GetServiceProvidersResponse:COMPANY_NAME, http://xml.netbeans.org/schema/GetServiceProvidersResponse:COMPANY_SHORT_NAME, http://xml.netbeans.org/schema/GetServiceProvidersResponse:COMPANY_TYPE");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		ReadEndElement();
		return mESSAGE_RESPONSECOMPANIES_LIST;
	}

	private MESSAGE_RESPONSEDENOMINATIONS Read19_MESSAGE_RESPONSEDENOMINATIONS(bool isNullable, bool checkType)
	{
		XmlQualifiedName xmlQualifiedName = (checkType ? GetXsiType() : null);
		bool flag = false;
		if (isNullable)
		{
			flag = ReadNull();
		}
		if (checkType && !(xmlQualifiedName == null) && ((object)xmlQualifiedName.Name != id164_Item || (object)xmlQualifiedName.Namespace != id102_Item))
		{
			throw CreateUnknownTypeException(xmlQualifiedName);
		}
		if (flag)
		{
			return null;
		}
		MESSAGE_RESPONSEDENOMINATIONS mESSAGE_RESPONSEDENOMINATIONS = new MESSAGE_RESPONSEDENOMINATIONS();
		bool[] array = new bool[2];
		while (base.Reader.MoveToNextAttribute())
		{
			if (!IsXmlnsAttribute(base.Reader.Name))
			{
				UnknownNode(mESSAGE_RESPONSEDENOMINATIONS);
			}
		}
		base.Reader.MoveToElement();
		if (base.Reader.IsEmptyElement)
		{
			base.Reader.Skip();
			return mESSAGE_RESPONSEDENOMINATIONS;
		}
		base.Reader.ReadStartElement();
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				if (!array[0] && (object)base.Reader.LocalName == id166_COMPANY_SHORT_NAME && (object)base.Reader.NamespaceURI == id102_Item)
				{
					mESSAGE_RESPONSEDENOMINATIONS.COMPANY_SHORT_NAME = base.Reader.ReadElementString();
					array[0] = true;
				}
				else if (!array[1] && (object)base.Reader.LocalName == id168_AMOUNT && (object)base.Reader.NamespaceURI == id102_Item)
				{
					mESSAGE_RESPONSEDENOMINATIONS.AMOUNT = XmlConvert.ToDouble(base.Reader.ReadElementString());
					array[1] = true;
				}
				else
				{
					UnknownNode(mESSAGE_RESPONSEDENOMINATIONS, "http://xml.netbeans.org/schema/GetDenominationsResponse:COMPANY_SHORT_NAME, http://xml.netbeans.org/schema/GetDenominationsResponse:AMOUNT");
				}
			}
			else
			{
				UnknownNode(mESSAGE_RESPONSEDENOMINATIONS, "http://xml.netbeans.org/schema/GetDenominationsResponse:COMPANY_SHORT_NAME, http://xml.netbeans.org/schema/GetDenominationsResponse:AMOUNT");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		ReadEndElement();
		return mESSAGE_RESPONSEDENOMINATIONS;
	}

	private DataLog Read15_DataLog(bool isNullable, bool checkType)
	{
		XmlQualifiedName xmlQualifiedName = (checkType ? GetXsiType() : null);
		bool flag = false;
		if (isNullable)
		{
			flag = ReadNull();
		}
		if (checkType && !(xmlQualifiedName == null) && ((object)xmlQualifiedName.Name != id90_DataLog || (object)xmlQualifiedName.Namespace != id2_httpwwwlumensoftbiz))
		{
			throw CreateUnknownTypeException(xmlQualifiedName);
		}
		if (flag)
		{
			return null;
		}
		DataLog dataLog = new DataLog();
		bool[] array = new bool[11];
		while (base.Reader.MoveToNextAttribute())
		{
			if (!IsXmlnsAttribute(base.Reader.Name))
			{
				UnknownNode(dataLog);
			}
		}
		base.Reader.MoveToElement();
		if (base.Reader.IsEmptyElement)
		{
			base.Reader.Skip();
			return dataLog;
		}
		base.Reader.ReadStartElement();
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				if (!array[0] && (object)base.Reader.LocalName == id169_TotalToReceive && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
				{
					dataLog.TotalToReceive = XmlConvert.ToInt64(base.Reader.ReadElementString());
					array[0] = true;
				}
				else if (!array[1] && (object)base.Reader.LocalName == id170_ShopID && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
				{
					dataLog.ShopID = XmlConvert.ToInt32(base.Reader.ReadElementString());
					array[1] = true;
				}
				else if (!array[2] && (object)base.Reader.LocalName == id171_Status && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
				{
					dataLog.Status = XmlConvert.ToBoolean(base.Reader.ReadElementString());
					array[2] = true;
				}
				else if (!array[3] && (object)base.Reader.LocalName == id172_UserID && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
				{
					dataLog.UserID = XmlConvert.ToInt32(base.Reader.ReadElementString());
					array[3] = true;
				}
				else if (!array[4] && (object)base.Reader.LocalName == id173_ShopIDs && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
				{
					dataLog.ShopIDs = base.Reader.ReadElementString();
					array[4] = true;
				}
				else if (!array[5] && (object)base.Reader.LocalName == id174_SqlStatement && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
				{
					dataLog.SqlStatement = base.Reader.ReadElementString();
					array[5] = true;
				}
				else if (!array[6] && (object)base.Reader.LocalName == id175_TableName && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
				{
					dataLog.TableName = base.Reader.ReadElementString();
					array[6] = true;
				}
				else if (!array[7] && (object)base.Reader.LocalName == id176_SqlType && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
				{
					dataLog.SqlType = base.Reader.ReadElementString();
					array[7] = true;
				}
				else if (!array[8] && (object)base.Reader.LocalName == id177_TimeStamp && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
				{
					dataLog.TimeStamp = XmlSerializationReader.ToDateTime(base.Reader.ReadElementString());
					array[8] = true;
				}
				else if (!array[9] && (object)base.Reader.LocalName == id178_ExecutionSequence && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
				{
					dataLog.ExecutionSequence = XmlConvert.ToInt64(base.Reader.ReadElementString());
					array[9] = true;
				}
				else if (!array[10] && (object)base.Reader.LocalName == id179_ID && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
				{
					dataLog.ID = XmlConvert.ToInt64(base.Reader.ReadElementString());
					array[10] = true;
				}
				else
				{
					UnknownNode(dataLog, "http://www.lumensoft.biz/:TotalToReceive, http://www.lumensoft.biz/:ShopID, http://www.lumensoft.biz/:Status, http://www.lumensoft.biz/:UserID, http://www.lumensoft.biz/:ShopIDs, http://www.lumensoft.biz/:SqlStatement, http://www.lumensoft.biz/:TableName, http://www.lumensoft.biz/:SqlType, http://www.lumensoft.biz/:TimeStamp, http://www.lumensoft.biz/:ExecutionSequence, http://www.lumensoft.biz/:ID");
				}
			}
			else
			{
				UnknownNode(dataLog, "http://www.lumensoft.biz/:TotalToReceive, http://www.lumensoft.biz/:ShopID, http://www.lumensoft.biz/:Status, http://www.lumensoft.biz/:UserID, http://www.lumensoft.biz/:ShopIDs, http://www.lumensoft.biz/:SqlStatement, http://www.lumensoft.biz/:TableName, http://www.lumensoft.biz/:SqlType, http://www.lumensoft.biz/:TimeStamp, http://www.lumensoft.biz/:ExecutionSequence, http://www.lumensoft.biz/:ID");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		ReadEndElement();
		return dataLog;
	}

	private GftCardList Read14_GftCardList(bool isNullable, bool checkType)
	{
		XmlQualifiedName xmlQualifiedName = (checkType ? GetXsiType() : null);
		bool flag = false;
		if (isNullable)
		{
			flag = ReadNull();
		}
		if (checkType && !(xmlQualifiedName == null) && ((object)xmlQualifiedName.Name != id158_GftCardList || (object)xmlQualifiedName.Namespace != id2_httpwwwlumensoftbiz))
		{
			throw CreateUnknownTypeException(xmlQualifiedName);
		}
		if (flag)
		{
			return null;
		}
		GftCardList gftCardList = new GftCardList();
		bool[] array = new bool[3];
		while (base.Reader.MoveToNextAttribute())
		{
			if (!IsXmlnsAttribute(base.Reader.Name))
			{
				UnknownNode(gftCardList);
			}
		}
		base.Reader.MoveToElement();
		if (base.Reader.IsEmptyElement)
		{
			base.Reader.Skip();
			return gftCardList;
		}
		base.Reader.ReadStartElement();
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				if (!array[0] && (object)base.Reader.LocalName == id180_gftCardAmt && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
				{
					gftCardList.gftCardAmt = XmlConvert.ToDecimal(base.Reader.ReadElementString());
					array[0] = true;
				}
				else if (!array[1] && (object)base.Reader.LocalName == id181_gftCardID && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
				{
					gftCardList.gftCardID = XmlConvert.ToInt32(base.Reader.ReadElementString());
					array[1] = true;
				}
				else if (!array[2] && (object)base.Reader.LocalName == id182_GftCardNo && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
				{
					gftCardList.GftCardNo = XmlConvert.ToInt32(base.Reader.ReadElementString());
					array[2] = true;
				}
				else
				{
					UnknownNode(gftCardList, "http://www.lumensoft.biz/:gftCardAmt, http://www.lumensoft.biz/:gftCardID, http://www.lumensoft.biz/:GftCardNo");
				}
			}
			else
			{
				UnknownNode(gftCardList, "http://www.lumensoft.biz/:gftCardAmt, http://www.lumensoft.biz/:gftCardID, http://www.lumensoft.biz/:GftCardNo");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		ReadEndElement();
		return gftCardList;
	}

	private GiftCardGenerationService Read13_GiftCardGenerationService(bool isNullable, bool checkType)
	{
		XmlQualifiedName xmlQualifiedName = (checkType ? GetXsiType() : null);
		bool flag = false;
		if (isNullable)
		{
			flag = ReadNull();
		}
		if (checkType && !(xmlQualifiedName == null) && ((object)xmlQualifiedName.Name != id156_GiftCardGenerationService || (object)xmlQualifiedName.Namespace != id2_httpwwwlumensoftbiz))
		{
			throw CreateUnknownTypeException(xmlQualifiedName);
		}
		if (flag)
		{
			return null;
		}
		GiftCardGenerationService giftCardGenerationService = new GiftCardGenerationService();
		bool[] array = new bool[19];
		while (base.Reader.MoveToNextAttribute())
		{
			if (!IsXmlnsAttribute(base.Reader.Name))
			{
				UnknownNode(giftCardGenerationService);
			}
		}
		base.Reader.MoveToElement();
		if (base.Reader.IsEmptyElement)
		{
			base.Reader.Skip();
			return giftCardGenerationService;
		}
		base.Reader.ReadStartElement();
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				if (!array[0] && (object)base.Reader.LocalName == id183_ActivityLog && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
				{
					giftCardGenerationService.ActivityLog = Read10_ActivityLog(isNullable: false, checkType: true);
					array[0] = true;
				}
				else if (!array[1] && (object)base.Reader.LocalName == id184_MemberName && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
				{
					giftCardGenerationService.MemberName = base.Reader.ReadElementString();
					array[1] = true;
				}
				else if (!array[2] && (object)base.Reader.LocalName == id185_PhoneMobile && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
				{
					giftCardGenerationService.PhoneMobile = base.Reader.ReadElementString();
					array[2] = true;
				}
				else if (!array[3] && (object)base.Reader.LocalName == id186_CardNo && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
				{
					giftCardGenerationService.CardNo = XmlConvert.ToInt32(base.Reader.ReadElementString());
					array[3] = true;
				}
				else if (!array[4] && (object)base.Reader.LocalName == id187_Alternate_Card_No && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
				{
					giftCardGenerationService.Alternate_Card_No = base.Reader.ReadElementString();
					array[4] = true;
				}
				else if (!array[5] && (object)base.Reader.LocalName == id188_Batch_No && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
				{
					giftCardGenerationService.Batch_No = XmlConvert.ToInt32(base.Reader.ReadElementString());
					array[5] = true;
				}
				else if (!array[6] && (object)base.Reader.LocalName == id189_Shop_Id && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
				{
					giftCardGenerationService.Shop_Id = base.Reader.ReadElementString();
					array[6] = true;
				}
				else if (!array[7] && (object)base.Reader.LocalName == id190_Curr_Loc && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
				{
					giftCardGenerationService.Curr_Loc = base.Reader.ReadElementString();
					array[7] = true;
				}
				else if (!array[8] && (object)base.Reader.LocalName == id191_Card_Type_id && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
				{
					giftCardGenerationService.Card_Type_id = XmlConvert.ToInt32(base.Reader.ReadElementString());
					array[8] = true;
				}
				else if (!array[9] && (object)base.Reader.LocalName == id192_No_of_gift_card && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
				{
					giftCardGenerationService.No_of_gift_card = XmlConvert.ToInt32(base.Reader.ReadElementString());
					array[9] = true;
				}
				else if (!array[10] && (object)base.Reader.LocalName == id193_is_Fixed_den && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
				{
					giftCardGenerationService.is_Fixed_den = XmlConvert.ToBoolean(base.Reader.ReadElementString());
					array[10] = true;
				}
				else if (!array[11] && (object)base.Reader.LocalName == id194_Amount && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
				{
					giftCardGenerationService.Amount = XmlConvert.ToDecimal(base.Reader.ReadElementString());
					array[11] = true;
				}
				else if (!array[12] && (object)base.Reader.LocalName == id195_Ref_no && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
				{
					giftCardGenerationService.Ref_no = base.Reader.ReadElementString();
					array[12] = true;
				}
				else if (!array[13] && (object)base.Reader.LocalName == id196_Card_Gen_Date && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
				{
					giftCardGenerationService.Card_Gen_Date = XmlSerializationReader.ToDateTime(base.Reader.ReadElementString());
					array[13] = true;
				}
				else if (!array[14] && (object)base.Reader.LocalName == id197_Card_Status && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
				{
					giftCardGenerationService.Card_Status = base.Reader.ReadElementString();
					array[14] = true;
				}
				else if (!array[15] && (object)base.Reader.LocalName == id198_created_by && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
				{
					giftCardGenerationService.created_by = XmlConvert.ToInt32(base.Reader.ReadElementString());
					array[15] = true;
				}
				else if (!array[16] && (object)base.Reader.LocalName == id199_creation_date && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
				{
					giftCardGenerationService.creation_date = XmlSerializationReader.ToDateTime(base.Reader.ReadElementString());
					array[16] = true;
				}
				else if (!array[17] && (object)base.Reader.LocalName == id200_modified_by && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
				{
					giftCardGenerationService.modified_by = XmlConvert.ToInt32(base.Reader.ReadElementString());
					array[17] = true;
				}
				else if (!array[18] && (object)base.Reader.LocalName == id201_modified_date && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
				{
					giftCardGenerationService.modified_date = XmlSerializationReader.ToDateTime(base.Reader.ReadElementString());
					array[18] = true;
				}
				else
				{
					UnknownNode(giftCardGenerationService, "http://www.lumensoft.biz/:ActivityLog, http://www.lumensoft.biz/:MemberName, http://www.lumensoft.biz/:PhoneMobile, http://www.lumensoft.biz/:CardNo, http://www.lumensoft.biz/:Alternate_Card_No, http://www.lumensoft.biz/:Batch_No, http://www.lumensoft.biz/:Shop_Id, http://www.lumensoft.biz/:Curr_Loc, http://www.lumensoft.biz/:Card_Type_id, http://www.lumensoft.biz/:No_of_gift_card, http://www.lumensoft.biz/:is_Fixed_den, http://www.lumensoft.biz/:Amount, http://www.lumensoft.biz/:Ref_no, http://www.lumensoft.biz/:Card_Gen_Date, http://www.lumensoft.biz/:Card_Status, http://www.lumensoft.biz/:created_by, http://www.lumensoft.biz/:creation_date, http://www.lumensoft.biz/:modified_by, http://www.lumensoft.biz/:modified_date");
				}
			}
			else
			{
				UnknownNode(giftCardGenerationService, "http://www.lumensoft.biz/:ActivityLog, http://www.lumensoft.biz/:MemberName, http://www.lumensoft.biz/:PhoneMobile, http://www.lumensoft.biz/:CardNo, http://www.lumensoft.biz/:Alternate_Card_No, http://www.lumensoft.biz/:Batch_No, http://www.lumensoft.biz/:Shop_Id, http://www.lumensoft.biz/:Curr_Loc, http://www.lumensoft.biz/:Card_Type_id, http://www.lumensoft.biz/:No_of_gift_card, http://www.lumensoft.biz/:is_Fixed_den, http://www.lumensoft.biz/:Amount, http://www.lumensoft.biz/:Ref_no, http://www.lumensoft.biz/:Card_Gen_Date, http://www.lumensoft.biz/:Card_Status, http://www.lumensoft.biz/:created_by, http://www.lumensoft.biz/:creation_date, http://www.lumensoft.biz/:modified_by, http://www.lumensoft.biz/:modified_date");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		ReadEndElement();
		return giftCardGenerationService;
	}

	private ActivityLog Read10_ActivityLog(bool isNullable, bool checkType)
	{
		XmlQualifiedName xmlQualifiedName = (checkType ? GetXsiType() : null);
		bool flag = false;
		if (isNullable)
		{
			flag = ReadNull();
		}
		if (checkType && !(xmlQualifiedName == null) && ((object)xmlQualifiedName.Name != id183_ActivityLog || (object)xmlQualifiedName.Namespace != id2_httpwwwlumensoftbiz))
		{
			throw CreateUnknownTypeException(xmlQualifiedName);
		}
		if (flag)
		{
			return null;
		}
		ActivityLog activityLog = new ActivityLog();
		bool[] array = new bool[13];
		while (base.Reader.MoveToNextAttribute())
		{
			if (!IsXmlnsAttribute(base.Reader.Name))
			{
				UnknownNode(activityLog);
			}
		}
		base.Reader.MoveToElement();
		if (base.Reader.IsEmptyElement)
		{
			base.Reader.Skip();
			return activityLog;
		}
		base.Reader.ReadStartElement();
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				if (!array[0] && (object)base.Reader.LocalName == id202_LogID && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
				{
					activityLog.LogID = XmlConvert.ToInt32(base.Reader.ReadElementString());
					array[0] = true;
				}
				else if (!array[1] && (object)base.Reader.LocalName == id170_ShopID && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
				{
					activityLog.ShopID = XmlConvert.ToInt32(base.Reader.ReadElementString());
					array[1] = true;
				}
				else if (!array[2] && (object)base.Reader.LocalName == id203_ShopIDList && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
				{
					activityLog.ShopIDList = base.Reader.ReadElementString();
					array[2] = true;
				}
				else if (!array[3] && (object)base.Reader.LocalName == id204_ScreenTitle && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
				{
					activityLog.ScreenTitle = base.Reader.ReadElementString();
					array[3] = true;
				}
				else if (!array[4] && (object)base.Reader.LocalName == id205_FormAction && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
				{
					activityLog.FormAction = base.Reader.ReadElementString();
					array[4] = true;
				}
				else if (!array[5] && (object)base.Reader.LocalName == id172_UserID && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
				{
					activityLog.UserID = XmlConvert.ToInt32(base.Reader.ReadElementString());
					array[5] = true;
				}
				else if (!array[6] && (object)base.Reader.LocalName == id206_LogDate && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
				{
					activityLog.LogDate = XmlSerializationReader.ToDateTime(base.Reader.ReadElementString());
					array[6] = true;
				}
				else if (!array[7] && (object)base.Reader.LocalName == id207_LogRef && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
				{
					activityLog.LogRef = base.Reader.ReadElementString();
					array[7] = true;
				}
				else if (!array[8] && (object)base.Reader.LocalName == id208_RefType && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
				{
					activityLog.RefType = base.Reader.ReadElementString();
					array[8] = true;
				}
				else if (!array[9] && (object)base.Reader.LocalName == id209_LogGroup && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
				{
					activityLog.LogGroup = base.Reader.ReadElementString();
					array[9] = true;
				}
				else if (!array[10] && (object)base.Reader.LocalName == id210_SQL && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
				{
					activityLog.SQL = base.Reader.ReadElementString();
					array[10] = true;
				}
				else if (!array[11] && (object)base.Reader.LocalName == id211_SQLType && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
				{
					activityLog.SQLType = base.Reader.ReadElementString();
					array[11] = true;
				}
				else if (!array[12] && (object)base.Reader.LocalName == id175_TableName && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
				{
					activityLog.TableName = base.Reader.ReadElementString();
					array[12] = true;
				}
				else
				{
					UnknownNode(activityLog, "http://www.lumensoft.biz/:LogID, http://www.lumensoft.biz/:ShopID, http://www.lumensoft.biz/:ShopIDList, http://www.lumensoft.biz/:ScreenTitle, http://www.lumensoft.biz/:FormAction, http://www.lumensoft.biz/:UserID, http://www.lumensoft.biz/:LogDate, http://www.lumensoft.biz/:LogRef, http://www.lumensoft.biz/:RefType, http://www.lumensoft.biz/:LogGroup, http://www.lumensoft.biz/:SQL, http://www.lumensoft.biz/:SQLType, http://www.lumensoft.biz/:TableName");
				}
			}
			else
			{
				UnknownNode(activityLog, "http://www.lumensoft.biz/:LogID, http://www.lumensoft.biz/:ShopID, http://www.lumensoft.biz/:ShopIDList, http://www.lumensoft.biz/:ScreenTitle, http://www.lumensoft.biz/:FormAction, http://www.lumensoft.biz/:UserID, http://www.lumensoft.biz/:LogDate, http://www.lumensoft.biz/:LogRef, http://www.lumensoft.biz/:RefType, http://www.lumensoft.biz/:LogGroup, http://www.lumensoft.biz/:SQL, http://www.lumensoft.biz/:SQLType, http://www.lumensoft.biz/:TableName");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		ReadEndElement();
		return activityLog;
	}

	private CouponNoDetail Read11_CouponNoDetail(bool isNullable, bool checkType)
	{
		XmlQualifiedName xmlQualifiedName = (checkType ? GetXsiType() : null);
		bool flag = false;
		if (isNullable)
		{
			flag = ReadNull();
		}
		if (checkType && !(xmlQualifiedName == null) && ((object)xmlQualifiedName.Name != id154_CouponNoDetail || (object)xmlQualifiedName.Namespace != id2_httpwwwlumensoftbiz))
		{
			throw CreateUnknownTypeException(xmlQualifiedName);
		}
		if (flag)
		{
			return null;
		}
		CouponNoDetail couponNoDetail = new CouponNoDetail();
		bool[] array = new bool[1];
		while (base.Reader.MoveToNextAttribute())
		{
			if (!IsXmlnsAttribute(base.Reader.Name))
			{
				UnknownNode(couponNoDetail);
			}
		}
		base.Reader.MoveToElement();
		if (base.Reader.IsEmptyElement)
		{
			base.Reader.Skip();
			return couponNoDetail;
		}
		base.Reader.ReadStartElement();
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				if (!array[0] && (object)base.Reader.LocalName == id212_CouponNo && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
				{
					couponNoDetail.CouponNo = base.Reader.ReadElementString();
					array[0] = true;
				}
				else
				{
					UnknownNode(couponNoDetail, "http://www.lumensoft.biz/:CouponNo");
				}
			}
			else
			{
				UnknownNode(couponNoDetail, "http://www.lumensoft.biz/:CouponNo");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		ReadEndElement();
		return couponNoDetail;
	}

	private RFIDMappingDetail Read8_RFIDMappingDetail(bool isNullable, bool checkType)
	{
		XmlQualifiedName xmlQualifiedName = (checkType ? GetXsiType() : null);
		bool flag = false;
		if (isNullable)
		{
			flag = ReadNull();
		}
		if (checkType && !(xmlQualifiedName == null) && ((object)xmlQualifiedName.Name != id152_RFIDMappingDetail || (object)xmlQualifiedName.Namespace != id2_httpwwwlumensoftbiz))
		{
			throw CreateUnknownTypeException(xmlQualifiedName);
		}
		if (flag)
		{
			return null;
		}
		RFIDMappingDetail rFIDMappingDetail = new RFIDMappingDetail();
		bool[] array = new bool[3];
		while (base.Reader.MoveToNextAttribute())
		{
			if (!IsXmlnsAttribute(base.Reader.Name))
			{
				UnknownNode(rFIDMappingDetail);
			}
		}
		base.Reader.MoveToElement();
		if (base.Reader.IsEmptyElement)
		{
			base.Reader.Skip();
			return rFIDMappingDetail;
		}
		base.Reader.ReadStartElement();
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				if (!array[0] && (object)base.Reader.LocalName == id213_RFID && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
				{
					rFIDMappingDetail.RFID = base.Reader.ReadElementString();
					array[0] = true;
				}
				else if (!array[1] && (object)base.Reader.LocalName == id214_BatchNo && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
				{
					rFIDMappingDetail.BatchNo = base.Reader.ReadElementString();
					array[1] = true;
				}
				else if (!array[2] && (object)base.Reader.LocalName == id215_ExpiryDate && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
				{
					rFIDMappingDetail.ExpiryDate = XmlSerializationReader.ToDateTime(base.Reader.ReadElementString());
					array[2] = true;
				}
				else
				{
					UnknownNode(rFIDMappingDetail, "http://www.lumensoft.biz/:RFID, http://www.lumensoft.biz/:BatchNo, http://www.lumensoft.biz/:ExpiryDate");
				}
			}
			else
			{
				UnknownNode(rFIDMappingDetail, "http://www.lumensoft.biz/:RFID, http://www.lumensoft.biz/:BatchNo, http://www.lumensoft.biz/:ExpiryDate");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		ReadEndElement();
		return rFIDMappingDetail;
	}

	private DbConnection Read2_DbConnection(bool isNullable, bool checkType)
	{
		XmlQualifiedName xmlQualifiedName = (checkType ? GetXsiType() : null);
		bool flag = false;
		if (isNullable)
		{
			flag = ReadNull();
		}
		if (checkType && !(xmlQualifiedName == null) && ((object)xmlQualifiedName.Name != id150_DbConnection || (object)xmlQualifiedName.Namespace != id145_Item))
		{
			if ((object)xmlQualifiedName.Name == id138_MySqlConnection && (object)xmlQualifiedName.Namespace == id139_Item)
			{
				return Read3_MySqlConnection(isNullable, checkType: false);
			}
			throw CreateUnknownTypeException(xmlQualifiedName);
		}
		if (flag)
		{
			return null;
		}
		DbConnection dbConnection = new DbConnection();
		bool[] array = new bool[3];
		while (base.Reader.MoveToNextAttribute())
		{
			if (!IsXmlnsAttribute(base.Reader.Name))
			{
				UnknownNode(dbConnection);
			}
		}
		base.Reader.MoveToElement();
		if (base.Reader.IsEmptyElement)
		{
			base.Reader.Skip();
			return dbConnection;
		}
		base.Reader.ReadStartElement();
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				if (!array[0] && (object)base.Reader.LocalName == id140___identity && (object)base.Reader.NamespaceURI == id141_Item)
				{
					dbConnection.__identity = Read1_Object(isNullable: true, checkType: true);
					array[0] = true;
				}
				else if (!array[1] && (object)base.Reader.LocalName == id142_Site && (object)base.Reader.NamespaceURI == id143_Item)
				{
					dbConnection.Site = Read1_Object(isNullable: true, checkType: true);
					array[1] = true;
				}
				else if (!array[2] && (object)base.Reader.LocalName == id144_ConnectionString && (object)base.Reader.NamespaceURI == id145_Item)
				{
					if (ReadNull())
					{
						dbConnection.ConnectionString = null;
					}
					else
					{
						dbConnection.ConnectionString = base.Reader.ReadElementString();
					}
					array[2] = true;
				}
				else
				{
					UnknownNode(dbConnection, "http://schemas.datacontract.org/2004/07/System:__identity, http://schemas.datacontract.org/2004/07/System.ComponentModel:Site, http://schemas.datacontract.org/2004/07/System.Data.Common:ConnectionString");
				}
			}
			else
			{
				UnknownNode(dbConnection, "http://schemas.datacontract.org/2004/07/System:__identity, http://schemas.datacontract.org/2004/07/System.ComponentModel:Site, http://schemas.datacontract.org/2004/07/System.Data.Common:ConnectionString");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		ReadEndElement();
		return dbConnection;
	}

	private Component Read4_Component(bool isNullable, bool checkType)
	{
		XmlQualifiedName xmlQualifiedName = (checkType ? GetXsiType() : null);
		bool flag = false;
		if (isNullable)
		{
			flag = ReadNull();
		}
		if (checkType && !(xmlQualifiedName == null) && ((object)xmlQualifiedName.Name != id149_Component || (object)xmlQualifiedName.Namespace != id143_Item))
		{
			if ((object)xmlQualifiedName.Name == id150_DbConnection && (object)xmlQualifiedName.Namespace == id145_Item)
			{
				return Read2_DbConnection(isNullable, checkType: false);
			}
			if ((object)xmlQualifiedName.Name == id138_MySqlConnection && (object)xmlQualifiedName.Namespace == id139_Item)
			{
				return Read3_MySqlConnection(isNullable, checkType: false);
			}
			throw CreateUnknownTypeException(xmlQualifiedName);
		}
		if (flag)
		{
			return null;
		}
		Component component = new Component();
		bool[] array = new bool[2];
		while (base.Reader.MoveToNextAttribute())
		{
			if (!IsXmlnsAttribute(base.Reader.Name))
			{
				UnknownNode(component);
			}
		}
		base.Reader.MoveToElement();
		if (base.Reader.IsEmptyElement)
		{
			base.Reader.Skip();
			return component;
		}
		base.Reader.ReadStartElement();
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				if (!array[0] && (object)base.Reader.LocalName == id140___identity && (object)base.Reader.NamespaceURI == id141_Item)
				{
					component.__identity = Read1_Object(isNullable: true, checkType: true);
					array[0] = true;
				}
				else if (!array[1] && (object)base.Reader.LocalName == id142_Site && (object)base.Reader.NamespaceURI == id143_Item)
				{
					component.Site = Read1_Object(isNullable: true, checkType: true);
					array[1] = true;
				}
				else
				{
					UnknownNode(component, "http://schemas.datacontract.org/2004/07/System:__identity, http://schemas.datacontract.org/2004/07/System.ComponentModel:Site");
				}
			}
			else
			{
				UnknownNode(component, "http://schemas.datacontract.org/2004/07/System:__identity, http://schemas.datacontract.org/2004/07/System.ComponentModel:Site");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		ReadEndElement();
		return component;
	}

	private MarshalByRefObject Read5_MarshalByRefObject(bool isNullable, bool checkType)
	{
		XmlQualifiedName xmlQualifiedName = (checkType ? GetXsiType() : null);
		bool flag = false;
		if (isNullable)
		{
			flag = ReadNull();
		}
		if (checkType && !(xmlQualifiedName == null) && ((object)xmlQualifiedName.Name != id148_MarshalByRefObject || (object)xmlQualifiedName.Namespace != id141_Item))
		{
			if ((object)xmlQualifiedName.Name == id149_Component && (object)xmlQualifiedName.Namespace == id143_Item)
			{
				return Read4_Component(isNullable, checkType: false);
			}
			if ((object)xmlQualifiedName.Name == id150_DbConnection && (object)xmlQualifiedName.Namespace == id145_Item)
			{
				return Read2_DbConnection(isNullable, checkType: false);
			}
			if ((object)xmlQualifiedName.Name == id138_MySqlConnection && (object)xmlQualifiedName.Namespace == id139_Item)
			{
				return Read3_MySqlConnection(isNullable, checkType: false);
			}
			throw CreateUnknownTypeException(xmlQualifiedName);
		}
		if (flag)
		{
			return null;
		}
		MarshalByRefObject marshalByRefObject = new MarshalByRefObject();
		bool[] array = new bool[1];
		while (base.Reader.MoveToNextAttribute())
		{
			if (!IsXmlnsAttribute(base.Reader.Name))
			{
				UnknownNode(marshalByRefObject);
			}
		}
		base.Reader.MoveToElement();
		if (base.Reader.IsEmptyElement)
		{
			base.Reader.Skip();
			return marshalByRefObject;
		}
		base.Reader.ReadStartElement();
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				if (!array[0] && (object)base.Reader.LocalName == id140___identity && (object)base.Reader.NamespaceURI == id141_Item)
				{
					marshalByRefObject.__identity = Read1_Object(isNullable: true, checkType: true);
					array[0] = true;
				}
				else
				{
					UnknownNode(marshalByRefObject, "http://schemas.datacontract.org/2004/07/System:__identity");
				}
			}
			else
			{
				UnknownNode(marshalByRefObject, "http://schemas.datacontract.org/2004/07/System:__identity");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		ReadEndElement();
		return marshalByRefObject;
	}

	private CompositeType Read6_CompositeType(bool isNullable, bool checkType)
	{
		XmlQualifiedName xmlQualifiedName = (checkType ? GetXsiType() : null);
		bool flag = false;
		if (isNullable)
		{
			flag = ReadNull();
		}
		if (checkType && !(xmlQualifiedName == null) && ((object)xmlQualifiedName.Name != id146_CompositeType || (object)xmlQualifiedName.Namespace != id147_Item))
		{
			throw CreateUnknownTypeException(xmlQualifiedName);
		}
		if (flag)
		{
			return null;
		}
		CompositeType compositeType = new CompositeType();
		bool[] array = new bool[2];
		while (base.Reader.MoveToNextAttribute())
		{
			if (!IsXmlnsAttribute(base.Reader.Name))
			{
				UnknownNode(compositeType);
			}
		}
		base.Reader.MoveToElement();
		if (base.Reader.IsEmptyElement)
		{
			base.Reader.Skip();
			return compositeType;
		}
		base.Reader.ReadStartElement();
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				if (!array[0] && (object)base.Reader.LocalName == id216_BoolValue && (object)base.Reader.NamespaceURI == id147_Item)
				{
					compositeType.BoolValueSpecified = true;
					compositeType.BoolValue = XmlConvert.ToBoolean(base.Reader.ReadElementString());
					array[0] = true;
				}
				else if (!array[1] && (object)base.Reader.LocalName == id217_StringValue && (object)base.Reader.NamespaceURI == id147_Item)
				{
					if (ReadNull())
					{
						compositeType.StringValue = null;
					}
					else
					{
						compositeType.StringValue = base.Reader.ReadElementString();
					}
					array[1] = true;
				}
				else
				{
					UnknownNode(compositeType, "http://schemas.datacontract.org/2004/07/ActivationWebService:BoolValue, http://schemas.datacontract.org/2004/07/ActivationWebService:StringValue");
				}
			}
			else
			{
				UnknownNode(compositeType, "http://schemas.datacontract.org/2004/07/ActivationWebService:BoolValue, http://schemas.datacontract.org/2004/07/ActivationWebService:StringValue");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		ReadEndElement();
		return compositeType;
	}

	private MESSAGE_RESPONSE6 Read53_MESSAGE_RESPONSE6(bool isNullable, bool checkType)
	{
		XmlQualifiedName xmlQualifiedName = (checkType ? GetXsiType() : null);
		bool flag = false;
		if (isNullable)
		{
			flag = ReadNull();
		}
		if (checkType && !(xmlQualifiedName == null) && ((object)xmlQualifiedName.Name != id164_Item || (object)xmlQualifiedName.Namespace != id106_Item))
		{
			throw CreateUnknownTypeException(xmlQualifiedName);
		}
		if (flag)
		{
			return null;
		}
		MESSAGE_RESPONSE6 mESSAGE_RESPONSE = new MESSAGE_RESPONSE6();
		bool[] array = new bool[2];
		while (base.Reader.MoveToNextAttribute())
		{
			if (!IsXmlnsAttribute(base.Reader.Name))
			{
				UnknownNode(mESSAGE_RESPONSE);
			}
		}
		base.Reader.MoveToElement();
		if (base.Reader.IsEmptyElement)
		{
			base.Reader.Skip();
			return mESSAGE_RESPONSE;
		}
		base.Reader.ReadStartElement();
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				if (!array[0] && (object)base.Reader.LocalName == id218_HEADER && (object)base.Reader.NamespaceURI == id106_Item)
				{
					mESSAGE_RESPONSE.HEADER = Read51_MESSAGE_RESPONSEHEADER3(isNullable: false, checkType: true);
					array[0] = true;
				}
				else if (!array[1] && (object)base.Reader.LocalName == id219_RESPONSE_DATA && (object)base.Reader.NamespaceURI == id106_Item)
				{
					mESSAGE_RESPONSE.RESPONSE_DATA = Read52_MESSAGE_RESPONSERESPONSE_DATA1(isNullable: false, checkType: true);
					array[1] = true;
				}
				else
				{
					UnknownNode(mESSAGE_RESPONSE, "http://api.oneloadpk.com/schema/BalanceResponse:HEADER, http://api.oneloadpk.com/schema/BalanceResponse:RESPONSE_DATA");
				}
			}
			else
			{
				UnknownNode(mESSAGE_RESPONSE, "http://api.oneloadpk.com/schema/BalanceResponse:HEADER, http://api.oneloadpk.com/schema/BalanceResponse:RESPONSE_DATA");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		ReadEndElement();
		return mESSAGE_RESPONSE;
	}

	private MESSAGE_RESPONSERESPONSE_DATA1 Read52_MESSAGE_RESPONSERESPONSE_DATA1(bool isNullable, bool checkType)
	{
		XmlQualifiedName xmlQualifiedName = (checkType ? GetXsiType() : null);
		bool flag = false;
		if (isNullable)
		{
			flag = ReadNull();
		}
		if (checkType && !(xmlQualifiedName == null) && ((object)xmlQualifiedName.Name != id164_Item || (object)xmlQualifiedName.Namespace != id106_Item))
		{
			throw CreateUnknownTypeException(xmlQualifiedName);
		}
		if (flag)
		{
			return null;
		}
		MESSAGE_RESPONSERESPONSE_DATA1 mESSAGE_RESPONSERESPONSE_DATA = new MESSAGE_RESPONSERESPONSE_DATA1();
		bool[] array = new bool[1];
		while (base.Reader.MoveToNextAttribute())
		{
			if (!IsXmlnsAttribute(base.Reader.Name))
			{
				UnknownNode(mESSAGE_RESPONSERESPONSE_DATA);
			}
		}
		base.Reader.MoveToElement();
		if (base.Reader.IsEmptyElement)
		{
			base.Reader.Skip();
			return mESSAGE_RESPONSERESPONSE_DATA;
		}
		base.Reader.ReadStartElement();
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				if (!array[0] && (object)base.Reader.LocalName == id220_BALANCE && (object)base.Reader.NamespaceURI == id106_Item)
				{
					mESSAGE_RESPONSERESPONSE_DATA.BALANCE = base.Reader.ReadElementString();
					array[0] = true;
				}
				else
				{
					UnknownNode(mESSAGE_RESPONSERESPONSE_DATA, "http://api.oneloadpk.com/schema/BalanceResponse:BALANCE");
				}
			}
			else
			{
				UnknownNode(mESSAGE_RESPONSERESPONSE_DATA, "http://api.oneloadpk.com/schema/BalanceResponse:BALANCE");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		ReadEndElement();
		return mESSAGE_RESPONSERESPONSE_DATA;
	}

	private MESSAGE_RESPONSEHEADER3 Read51_MESSAGE_RESPONSEHEADER3(bool isNullable, bool checkType)
	{
		XmlQualifiedName xmlQualifiedName = (checkType ? GetXsiType() : null);
		bool flag = false;
		if (isNullable)
		{
			flag = ReadNull();
		}
		if (checkType && !(xmlQualifiedName == null) && ((object)xmlQualifiedName.Name != id164_Item || (object)xmlQualifiedName.Namespace != id106_Item))
		{
			throw CreateUnknownTypeException(xmlQualifiedName);
		}
		if (flag)
		{
			return null;
		}
		MESSAGE_RESPONSEHEADER3 mESSAGE_RESPONSEHEADER = new MESSAGE_RESPONSEHEADER3();
		bool[] array = new bool[2];
		while (base.Reader.MoveToNextAttribute())
		{
			if (!IsXmlnsAttribute(base.Reader.Name))
			{
				UnknownNode(mESSAGE_RESPONSEHEADER);
			}
		}
		base.Reader.MoveToElement();
		if (base.Reader.IsEmptyElement)
		{
			base.Reader.Skip();
			return mESSAGE_RESPONSEHEADER;
		}
		base.Reader.ReadStartElement();
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				if (!array[0] && (object)base.Reader.LocalName == id221_RESPONSE_CODE && (object)base.Reader.NamespaceURI == id106_Item)
				{
					mESSAGE_RESPONSEHEADER.RESPONSE_CODE = base.Reader.ReadElementString();
					array[0] = true;
				}
				else if (!array[1] && (object)base.Reader.LocalName == id222_DESCRIPTION && (object)base.Reader.NamespaceURI == id106_Item)
				{
					mESSAGE_RESPONSEHEADER.DESCRIPTION = base.Reader.ReadElementString();
					array[1] = true;
				}
				else
				{
					UnknownNode(mESSAGE_RESPONSEHEADER, "http://api.oneloadpk.com/schema/BalanceResponse:RESPONSE_CODE, http://api.oneloadpk.com/schema/BalanceResponse:DESCRIPTION");
				}
			}
			else
			{
				UnknownNode(mESSAGE_RESPONSEHEADER, "http://api.oneloadpk.com/schema/BalanceResponse:RESPONSE_CODE, http://api.oneloadpk.com/schema/BalanceResponse:DESCRIPTION");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		ReadEndElement();
		return mESSAGE_RESPONSEHEADER;
	}

	private MESSAGE_RESPONSE5 Read49_MESSAGE_RESPONSE5(bool isNullable, bool checkType)
	{
		XmlQualifiedName xmlQualifiedName = (checkType ? GetXsiType() : null);
		bool flag = false;
		if (isNullable)
		{
			flag = ReadNull();
		}
		if (checkType && !(xmlQualifiedName == null) && ((object)xmlQualifiedName.Name != id164_Item || (object)xmlQualifiedName.Namespace != id105_Item))
		{
			throw CreateUnknownTypeException(xmlQualifiedName);
		}
		if (flag)
		{
			return null;
		}
		MESSAGE_RESPONSE5 mESSAGE_RESPONSE = new MESSAGE_RESPONSE5();
		bool[] array = new bool[2];
		while (base.Reader.MoveToNextAttribute())
		{
			if (!IsXmlnsAttribute(base.Reader.Name))
			{
				UnknownNode(mESSAGE_RESPONSE);
			}
		}
		base.Reader.MoveToElement();
		if (base.Reader.IsEmptyElement)
		{
			base.Reader.Skip();
			return mESSAGE_RESPONSE;
		}
		base.Reader.ReadStartElement();
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				if (!array[0] && (object)base.Reader.LocalName == id221_RESPONSE_CODE && (object)base.Reader.NamespaceURI == id105_Item)
				{
					mESSAGE_RESPONSE.RESPONSE_CODE = base.Reader.ReadElementString();
					array[0] = true;
				}
				else if (!array[1] && (object)base.Reader.LocalName == id222_DESCRIPTION && (object)base.Reader.NamespaceURI == id105_Item)
				{
					mESSAGE_RESPONSE.DESCRIPTION = base.Reader.ReadElementString();
					array[1] = true;
				}
				else
				{
					UnknownNode(mESSAGE_RESPONSE, "http://api.oneloadpk.com/schema/AuthenticationResponse:RESPONSE_CODE, http://api.oneloadpk.com/schema/AuthenticationResponse:DESCRIPTION");
				}
			}
			else
			{
				UnknownNode(mESSAGE_RESPONSE, "http://api.oneloadpk.com/schema/AuthenticationResponse:RESPONSE_CODE, http://api.oneloadpk.com/schema/AuthenticationResponse:DESCRIPTION");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		ReadEndElement();
		return mESSAGE_RESPONSE;
	}

	private MESSAGE_RESPONSE4 Read47_MESSAGE_RESPONSE4(bool isNullable, bool checkType)
	{
		XmlQualifiedName xmlQualifiedName = (checkType ? GetXsiType() : null);
		bool flag = false;
		if (isNullable)
		{
			flag = ReadNull();
		}
		if (checkType && !(xmlQualifiedName == null) && ((object)xmlQualifiedName.Name != id164_Item || (object)xmlQualifiedName.Namespace != id104_Item))
		{
			throw CreateUnknownTypeException(xmlQualifiedName);
		}
		if (flag)
		{
			return null;
		}
		MESSAGE_RESPONSE4 mESSAGE_RESPONSE = new MESSAGE_RESPONSE4();
		bool[] array = new bool[2];
		while (base.Reader.MoveToNextAttribute())
		{
			if (!IsXmlnsAttribute(base.Reader.Name))
			{
				UnknownNode(mESSAGE_RESPONSE);
			}
		}
		base.Reader.MoveToElement();
		if (base.Reader.IsEmptyElement)
		{
			base.Reader.Skip();
			return mESSAGE_RESPONSE;
		}
		base.Reader.ReadStartElement();
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				if (!array[0] && (object)base.Reader.LocalName == id218_HEADER && (object)base.Reader.NamespaceURI == id104_Item)
				{
					mESSAGE_RESPONSE.HEADER = Read45_MESSAGE_RESPONSEHEADER2(isNullable: false, checkType: true);
					array[0] = true;
				}
				else if (!array[1] && (object)base.Reader.LocalName == id219_RESPONSE_DATA && (object)base.Reader.NamespaceURI == id104_Item)
				{
					mESSAGE_RESPONSE.RESPONSE_DATA = Read46_MESSAGE_RESPONSERESPONSE_DATA(isNullable: false, checkType: true);
					array[1] = true;
				}
				else
				{
					UnknownNode(mESSAGE_RESPONSE, "http://xml.netbeans.org/schema/BuyResponse:HEADER, http://xml.netbeans.org/schema/BuyResponse:RESPONSE_DATA");
				}
			}
			else
			{
				UnknownNode(mESSAGE_RESPONSE, "http://xml.netbeans.org/schema/BuyResponse:HEADER, http://xml.netbeans.org/schema/BuyResponse:RESPONSE_DATA");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		ReadEndElement();
		return mESSAGE_RESPONSE;
	}

	private MESSAGE_RESPONSERESPONSE_DATA Read46_MESSAGE_RESPONSERESPONSE_DATA(bool isNullable, bool checkType)
	{
		XmlQualifiedName xmlQualifiedName = (checkType ? GetXsiType() : null);
		bool flag = false;
		if (isNullable)
		{
			flag = ReadNull();
		}
		if (checkType && !(xmlQualifiedName == null) && ((object)xmlQualifiedName.Name != id164_Item || (object)xmlQualifiedName.Namespace != id104_Item))
		{
			throw CreateUnknownTypeException(xmlQualifiedName);
		}
		if (flag)
		{
			return null;
		}
		MESSAGE_RESPONSERESPONSE_DATA mESSAGE_RESPONSERESPONSE_DATA = new MESSAGE_RESPONSERESPONSE_DATA();
		bool[] array = new bool[4];
		while (base.Reader.MoveToNextAttribute())
		{
			if (!IsXmlnsAttribute(base.Reader.Name))
			{
				UnknownNode(mESSAGE_RESPONSERESPONSE_DATA);
			}
		}
		base.Reader.MoveToElement();
		if (base.Reader.IsEmptyElement)
		{
			base.Reader.Skip();
			return mESSAGE_RESPONSERESPONSE_DATA;
		}
		base.Reader.ReadStartElement();
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				if (!array[0] && (object)base.Reader.LocalName == id223_VOUCHER_NUMBER && (object)base.Reader.NamespaceURI == id104_Item)
				{
					mESSAGE_RESPONSERESPONSE_DATA.VOUCHER_NUMBER = base.Reader.ReadElementString();
					array[0] = true;
				}
				else if (!array[1] && (object)base.Reader.LocalName == id224_SERIAL_NUMBER && (object)base.Reader.NamespaceURI == id104_Item)
				{
					mESSAGE_RESPONSERESPONSE_DATA.SERIAL_NUMBER = base.Reader.ReadElementString();
					array[1] = true;
				}
				else if (!array[2] && (object)base.Reader.LocalName == id225_TRANSACTION_ID && (object)base.Reader.NamespaceURI == id104_Item)
				{
					mESSAGE_RESPONSERESPONSE_DATA.TRANSACTION_ID = base.Reader.ReadElementString();
					array[2] = true;
				}
				else if (!array[3] && (object)base.Reader.LocalName == id226_TRANSACTION_DATE && (object)base.Reader.NamespaceURI == id104_Item)
				{
					mESSAGE_RESPONSERESPONSE_DATA.TRANSACTION_DATE = XmlSerializationReader.ToDateTime(base.Reader.ReadElementString());
					array[3] = true;
				}
				else
				{
					UnknownNode(mESSAGE_RESPONSERESPONSE_DATA, "http://xml.netbeans.org/schema/BuyResponse:VOUCHER_NUMBER, http://xml.netbeans.org/schema/BuyResponse:SERIAL_NUMBER, http://xml.netbeans.org/schema/BuyResponse:TRANSACTION_ID, http://xml.netbeans.org/schema/BuyResponse:TRANSACTION_DATE");
				}
			}
			else
			{
				UnknownNode(mESSAGE_RESPONSERESPONSE_DATA, "http://xml.netbeans.org/schema/BuyResponse:VOUCHER_NUMBER, http://xml.netbeans.org/schema/BuyResponse:SERIAL_NUMBER, http://xml.netbeans.org/schema/BuyResponse:TRANSACTION_ID, http://xml.netbeans.org/schema/BuyResponse:TRANSACTION_DATE");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		ReadEndElement();
		return mESSAGE_RESPONSERESPONSE_DATA;
	}

	private MESSAGE_RESPONSEHEADER2 Read45_MESSAGE_RESPONSEHEADER2(bool isNullable, bool checkType)
	{
		XmlQualifiedName xmlQualifiedName = (checkType ? GetXsiType() : null);
		bool flag = false;
		if (isNullable)
		{
			flag = ReadNull();
		}
		if (checkType && !(xmlQualifiedName == null) && ((object)xmlQualifiedName.Name != id164_Item || (object)xmlQualifiedName.Namespace != id104_Item))
		{
			throw CreateUnknownTypeException(xmlQualifiedName);
		}
		if (flag)
		{
			return null;
		}
		MESSAGE_RESPONSEHEADER2 mESSAGE_RESPONSEHEADER = new MESSAGE_RESPONSEHEADER2();
		bool[] array = new bool[2];
		while (base.Reader.MoveToNextAttribute())
		{
			if (!IsXmlnsAttribute(base.Reader.Name))
			{
				UnknownNode(mESSAGE_RESPONSEHEADER);
			}
		}
		base.Reader.MoveToElement();
		if (base.Reader.IsEmptyElement)
		{
			base.Reader.Skip();
			return mESSAGE_RESPONSEHEADER;
		}
		base.Reader.ReadStartElement();
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				if (!array[0] && (object)base.Reader.LocalName == id221_RESPONSE_CODE && (object)base.Reader.NamespaceURI == id104_Item)
				{
					mESSAGE_RESPONSEHEADER.RESPONSE_CODE = base.Reader.ReadElementString();
					array[0] = true;
				}
				else if (!array[1] && (object)base.Reader.LocalName == id222_DESCRIPTION && (object)base.Reader.NamespaceURI == id104_Item)
				{
					mESSAGE_RESPONSEHEADER.DESCRIPTION = base.Reader.ReadElementString();
					array[1] = true;
				}
				else
				{
					UnknownNode(mESSAGE_RESPONSEHEADER, "http://xml.netbeans.org/schema/BuyResponse:RESPONSE_CODE, http://xml.netbeans.org/schema/BuyResponse:DESCRIPTION");
				}
			}
			else
			{
				UnknownNode(mESSAGE_RESPONSEHEADER, "http://xml.netbeans.org/schema/BuyResponse:RESPONSE_CODE, http://xml.netbeans.org/schema/BuyResponse:DESCRIPTION");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		ReadEndElement();
		return mESSAGE_RESPONSEHEADER;
	}

	private MESSAGE_RESPONSE2 Read43_MESSAGE_RESPONSE2(bool isNullable, bool checkType)
	{
		XmlQualifiedName xmlQualifiedName = (checkType ? GetXsiType() : null);
		bool flag = false;
		if (isNullable)
		{
			flag = ReadNull();
		}
		if (checkType && !(xmlQualifiedName == null) && ((object)xmlQualifiedName.Name != id164_Item || (object)xmlQualifiedName.Namespace != id103_Item))
		{
			throw CreateUnknownTypeException(xmlQualifiedName);
		}
		if (flag)
		{
			return null;
		}
		MESSAGE_RESPONSE2 mESSAGE_RESPONSE = new MESSAGE_RESPONSE2();
		bool[] array = new bool[2];
		while (base.Reader.MoveToNextAttribute())
		{
			if (!IsXmlnsAttribute(base.Reader.Name))
			{
				UnknownNode(mESSAGE_RESPONSE);
			}
		}
		base.Reader.MoveToElement();
		if (base.Reader.IsEmptyElement)
		{
			base.Reader.Skip();
			return mESSAGE_RESPONSE;
		}
		base.Reader.ReadStartElement();
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				if (!array[0] && (object)base.Reader.LocalName == id218_HEADER && (object)base.Reader.NamespaceURI == id103_Item)
				{
					mESSAGE_RESPONSE.HEADER = Read41_MESSAGE_RESPONSEHEADER1(isNullable: false, checkType: true);
					array[0] = true;
				}
				else if ((object)base.Reader.LocalName == id219_RESPONSE_DATA && (object)base.Reader.NamespaceURI == id103_Item)
				{
					if (!ReadNull())
					{
						MESSAGE_RESPONSECOMPANIES_LIST[] array2 = null;
						int num = 0;
						if (base.Reader.IsEmptyElement)
						{
							base.Reader.Skip();
						}
						else
						{
							base.Reader.ReadStartElement();
							base.Reader.MoveToContent();
							int whileIterations2 = 0;
							int readerCount2 = base.ReaderCount;
							while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
							{
								if (base.Reader.NodeType == XmlNodeType.Element)
								{
									if ((object)base.Reader.LocalName == id163_COMPANIES_LIST && (object)base.Reader.NamespaceURI == id103_Item)
									{
										array2 = (MESSAGE_RESPONSECOMPANIES_LIST[])EnsureArrayIndex(array2, num, typeof(MESSAGE_RESPONSECOMPANIES_LIST));
										array2[num++] = Read42_MESSAGE_RESPONSECOMPANIES_LIST(isNullable: false, checkType: true);
									}
									else
									{
										UnknownNode(null, "http://xml.netbeans.org/schema/GetServiceProvidersResponse:COMPANIES_LIST");
									}
								}
								else
								{
									UnknownNode(null, "http://xml.netbeans.org/schema/GetServiceProvidersResponse:COMPANIES_LIST");
								}
								base.Reader.MoveToContent();
								CheckReaderCount(ref whileIterations2, ref readerCount2);
							}
							ReadEndElement();
						}
						mESSAGE_RESPONSE.RESPONSE_DATA = (MESSAGE_RESPONSECOMPANIES_LIST[])ShrinkArray(array2, num, typeof(MESSAGE_RESPONSECOMPANIES_LIST), isNullable: false);
					}
				}
				else
				{
					UnknownNode(mESSAGE_RESPONSE, "http://xml.netbeans.org/schema/GetServiceProvidersResponse:HEADER, http://xml.netbeans.org/schema/GetServiceProvidersResponse:RESPONSE_DATA");
				}
			}
			else
			{
				UnknownNode(mESSAGE_RESPONSE, "http://xml.netbeans.org/schema/GetServiceProvidersResponse:HEADER, http://xml.netbeans.org/schema/GetServiceProvidersResponse:RESPONSE_DATA");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		ReadEndElement();
		return mESSAGE_RESPONSE;
	}

	private MESSAGE_RESPONSEHEADER1 Read41_MESSAGE_RESPONSEHEADER1(bool isNullable, bool checkType)
	{
		XmlQualifiedName xmlQualifiedName = (checkType ? GetXsiType() : null);
		bool flag = false;
		if (isNullable)
		{
			flag = ReadNull();
		}
		if (checkType && !(xmlQualifiedName == null) && ((object)xmlQualifiedName.Name != id164_Item || (object)xmlQualifiedName.Namespace != id103_Item))
		{
			throw CreateUnknownTypeException(xmlQualifiedName);
		}
		if (flag)
		{
			return null;
		}
		MESSAGE_RESPONSEHEADER1 mESSAGE_RESPONSEHEADER = new MESSAGE_RESPONSEHEADER1();
		bool[] array = new bool[2];
		while (base.Reader.MoveToNextAttribute())
		{
			if (!IsXmlnsAttribute(base.Reader.Name))
			{
				UnknownNode(mESSAGE_RESPONSEHEADER);
			}
		}
		base.Reader.MoveToElement();
		if (base.Reader.IsEmptyElement)
		{
			base.Reader.Skip();
			return mESSAGE_RESPONSEHEADER;
		}
		base.Reader.ReadStartElement();
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				if (!array[0] && (object)base.Reader.LocalName == id221_RESPONSE_CODE && (object)base.Reader.NamespaceURI == id103_Item)
				{
					mESSAGE_RESPONSEHEADER.RESPONSE_CODE = base.Reader.ReadElementString();
					array[0] = true;
				}
				else if (!array[1] && (object)base.Reader.LocalName == id222_DESCRIPTION && (object)base.Reader.NamespaceURI == id103_Item)
				{
					mESSAGE_RESPONSEHEADER.DESCRIPTION = base.Reader.ReadElementString();
					array[1] = true;
				}
				else
				{
					UnknownNode(mESSAGE_RESPONSEHEADER, "http://xml.netbeans.org/schema/GetServiceProvidersResponse:RESPONSE_CODE, http://xml.netbeans.org/schema/GetServiceProvidersResponse:DESCRIPTION");
				}
			}
			else
			{
				UnknownNode(mESSAGE_RESPONSEHEADER, "http://xml.netbeans.org/schema/GetServiceProvidersResponse:RESPONSE_CODE, http://xml.netbeans.org/schema/GetServiceProvidersResponse:DESCRIPTION");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		ReadEndElement();
		return mESSAGE_RESPONSEHEADER;
	}

	private MESSAGE_RESPONSE Read39_MESSAGE_RESPONSE(bool isNullable, bool checkType)
	{
		XmlQualifiedName xmlQualifiedName = (checkType ? GetXsiType() : null);
		bool flag = false;
		if (isNullable)
		{
			flag = ReadNull();
		}
		if (checkType && !(xmlQualifiedName == null) && ((object)xmlQualifiedName.Name != id164_Item || (object)xmlQualifiedName.Namespace != id102_Item))
		{
			throw CreateUnknownTypeException(xmlQualifiedName);
		}
		if (flag)
		{
			return null;
		}
		MESSAGE_RESPONSE mESSAGE_RESPONSE = new MESSAGE_RESPONSE();
		bool[] array = new bool[2];
		while (base.Reader.MoveToNextAttribute())
		{
			if (!IsXmlnsAttribute(base.Reader.Name))
			{
				UnknownNode(mESSAGE_RESPONSE);
			}
		}
		base.Reader.MoveToElement();
		if (base.Reader.IsEmptyElement)
		{
			base.Reader.Skip();
			return mESSAGE_RESPONSE;
		}
		base.Reader.ReadStartElement();
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				if (!array[0] && (object)base.Reader.LocalName == id218_HEADER && (object)base.Reader.NamespaceURI == id102_Item)
				{
					mESSAGE_RESPONSE.HEADER = Read37_MESSAGE_RESPONSEHEADER(isNullable: false, checkType: true);
					array[0] = true;
				}
				else if ((object)base.Reader.LocalName == id219_RESPONSE_DATA && (object)base.Reader.NamespaceURI == id102_Item)
				{
					if (!ReadNull())
					{
						MESSAGE_RESPONSEDENOMINATIONS[] array2 = null;
						int num = 0;
						if (base.Reader.IsEmptyElement)
						{
							base.Reader.Skip();
						}
						else
						{
							base.Reader.ReadStartElement();
							base.Reader.MoveToContent();
							int whileIterations2 = 0;
							int readerCount2 = base.ReaderCount;
							while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
							{
								if (base.Reader.NodeType == XmlNodeType.Element)
								{
									if ((object)base.Reader.LocalName == id161_DENOMINATIONS && (object)base.Reader.NamespaceURI == id102_Item)
									{
										array2 = (MESSAGE_RESPONSEDENOMINATIONS[])EnsureArrayIndex(array2, num, typeof(MESSAGE_RESPONSEDENOMINATIONS));
										array2[num++] = Read38_MESSAGE_RESPONSEDENOMINATIONS(isNullable: false, checkType: true);
									}
									else
									{
										UnknownNode(null, "http://xml.netbeans.org/schema/GetDenominationsResponse:DENOMINATIONS");
									}
								}
								else
								{
									UnknownNode(null, "http://xml.netbeans.org/schema/GetDenominationsResponse:DENOMINATIONS");
								}
								base.Reader.MoveToContent();
								CheckReaderCount(ref whileIterations2, ref readerCount2);
							}
							ReadEndElement();
						}
						mESSAGE_RESPONSE.RESPONSE_DATA = (MESSAGE_RESPONSEDENOMINATIONS[])ShrinkArray(array2, num, typeof(MESSAGE_RESPONSEDENOMINATIONS), isNullable: false);
					}
				}
				else
				{
					UnknownNode(mESSAGE_RESPONSE, "http://xml.netbeans.org/schema/GetDenominationsResponse:HEADER, http://xml.netbeans.org/schema/GetDenominationsResponse:RESPONSE_DATA");
				}
			}
			else
			{
				UnknownNode(mESSAGE_RESPONSE, "http://xml.netbeans.org/schema/GetDenominationsResponse:HEADER, http://xml.netbeans.org/schema/GetDenominationsResponse:RESPONSE_DATA");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		ReadEndElement();
		return mESSAGE_RESPONSE;
	}

	private MESSAGE_RESPONSEHEADER Read37_MESSAGE_RESPONSEHEADER(bool isNullable, bool checkType)
	{
		XmlQualifiedName xmlQualifiedName = (checkType ? GetXsiType() : null);
		bool flag = false;
		if (isNullable)
		{
			flag = ReadNull();
		}
		if (checkType && !(xmlQualifiedName == null) && ((object)xmlQualifiedName.Name != id164_Item || (object)xmlQualifiedName.Namespace != id102_Item))
		{
			throw CreateUnknownTypeException(xmlQualifiedName);
		}
		if (flag)
		{
			return null;
		}
		MESSAGE_RESPONSEHEADER mESSAGE_RESPONSEHEADER = new MESSAGE_RESPONSEHEADER();
		bool[] array = new bool[2];
		while (base.Reader.MoveToNextAttribute())
		{
			if (!IsXmlnsAttribute(base.Reader.Name))
			{
				UnknownNode(mESSAGE_RESPONSEHEADER);
			}
		}
		base.Reader.MoveToElement();
		if (base.Reader.IsEmptyElement)
		{
			base.Reader.Skip();
			return mESSAGE_RESPONSEHEADER;
		}
		base.Reader.ReadStartElement();
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				if (!array[0] && (object)base.Reader.LocalName == id221_RESPONSE_CODE && (object)base.Reader.NamespaceURI == id102_Item)
				{
					mESSAGE_RESPONSEHEADER.RESPONSE_CODE = base.Reader.ReadElementString();
					array[0] = true;
				}
				else if (!array[1] && (object)base.Reader.LocalName == id222_DESCRIPTION && (object)base.Reader.NamespaceURI == id102_Item)
				{
					mESSAGE_RESPONSEHEADER.DESCRIPTION = base.Reader.ReadElementString();
					array[1] = true;
				}
				else
				{
					UnknownNode(mESSAGE_RESPONSEHEADER, "http://xml.netbeans.org/schema/GetDenominationsResponse:RESPONSE_CODE, http://xml.netbeans.org/schema/GetDenominationsResponse:DESCRIPTION");
				}
			}
			else
			{
				UnknownNode(mESSAGE_RESPONSEHEADER, "http://xml.netbeans.org/schema/GetDenominationsResponse:RESPONSE_CODE, http://xml.netbeans.org/schema/GetDenominationsResponse:DESCRIPTION");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		ReadEndElement();
		return mESSAGE_RESPONSEHEADER;
	}

	private MESSAGE_RESPONSE6 Read34_MESSAGE_RESPONSE6(bool isNullable, bool checkType)
	{
		XmlQualifiedName xmlQualifiedName = (checkType ? GetXsiType() : null);
		bool flag = false;
		if (isNullable)
		{
			flag = ReadNull();
		}
		if (checkType && !(xmlQualifiedName == null) && ((object)xmlQualifiedName.Name != id164_Item || (object)xmlQualifiedName.Namespace != id106_Item))
		{
			throw CreateUnknownTypeException(xmlQualifiedName);
		}
		if (flag)
		{
			return null;
		}
		MESSAGE_RESPONSE6 mESSAGE_RESPONSE = new MESSAGE_RESPONSE6();
		bool[] array = new bool[2];
		while (base.Reader.MoveToNextAttribute())
		{
			if (!IsXmlnsAttribute(base.Reader.Name))
			{
				UnknownNode(mESSAGE_RESPONSE);
			}
		}
		base.Reader.MoveToElement();
		if (base.Reader.IsEmptyElement)
		{
			base.Reader.Skip();
			return mESSAGE_RESPONSE;
		}
		base.Reader.ReadStartElement();
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				if (!array[0] && (object)base.Reader.LocalName == id218_HEADER && (object)base.Reader.NamespaceURI == id106_Item)
				{
					mESSAGE_RESPONSE.HEADER = Read32_MESSAGE_RESPONSEHEADER3(isNullable: false, checkType: true);
					array[0] = true;
				}
				else if (!array[1] && (object)base.Reader.LocalName == id219_RESPONSE_DATA && (object)base.Reader.NamespaceURI == id106_Item)
				{
					mESSAGE_RESPONSE.RESPONSE_DATA = Read33_MESSAGE_RESPONSERESPONSE_DATA1(isNullable: false, checkType: true);
					array[1] = true;
				}
				else
				{
					UnknownNode(mESSAGE_RESPONSE, "http://api.oneloadpk.com/schema/BalanceResponse:HEADER, http://api.oneloadpk.com/schema/BalanceResponse:RESPONSE_DATA");
				}
			}
			else
			{
				UnknownNode(mESSAGE_RESPONSE, "http://api.oneloadpk.com/schema/BalanceResponse:HEADER, http://api.oneloadpk.com/schema/BalanceResponse:RESPONSE_DATA");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		ReadEndElement();
		return mESSAGE_RESPONSE;
	}

	private MESSAGE_RESPONSERESPONSE_DATA1 Read33_MESSAGE_RESPONSERESPONSE_DATA1(bool isNullable, bool checkType)
	{
		XmlQualifiedName xmlQualifiedName = (checkType ? GetXsiType() : null);
		bool flag = false;
		if (isNullable)
		{
			flag = ReadNull();
		}
		if (checkType && !(xmlQualifiedName == null) && ((object)xmlQualifiedName.Name != id164_Item || (object)xmlQualifiedName.Namespace != id106_Item))
		{
			throw CreateUnknownTypeException(xmlQualifiedName);
		}
		if (flag)
		{
			return null;
		}
		MESSAGE_RESPONSERESPONSE_DATA1 mESSAGE_RESPONSERESPONSE_DATA = new MESSAGE_RESPONSERESPONSE_DATA1();
		bool[] array = new bool[1];
		while (base.Reader.MoveToNextAttribute())
		{
			if (!IsXmlnsAttribute(base.Reader.Name))
			{
				UnknownNode(mESSAGE_RESPONSERESPONSE_DATA);
			}
		}
		base.Reader.MoveToElement();
		if (base.Reader.IsEmptyElement)
		{
			base.Reader.Skip();
			return mESSAGE_RESPONSERESPONSE_DATA;
		}
		base.Reader.ReadStartElement();
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				if (!array[0] && (object)base.Reader.LocalName == id220_BALANCE && (object)base.Reader.NamespaceURI == id106_Item)
				{
					mESSAGE_RESPONSERESPONSE_DATA.BALANCE = base.Reader.ReadElementString();
					array[0] = true;
				}
				else
				{
					UnknownNode(mESSAGE_RESPONSERESPONSE_DATA, "http://api.oneloadpk.com/schema/BalanceResponse:BALANCE");
				}
			}
			else
			{
				UnknownNode(mESSAGE_RESPONSERESPONSE_DATA, "http://api.oneloadpk.com/schema/BalanceResponse:BALANCE");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		ReadEndElement();
		return mESSAGE_RESPONSERESPONSE_DATA;
	}

	private MESSAGE_RESPONSEHEADER3 Read32_MESSAGE_RESPONSEHEADER3(bool isNullable, bool checkType)
	{
		XmlQualifiedName xmlQualifiedName = (checkType ? GetXsiType() : null);
		bool flag = false;
		if (isNullable)
		{
			flag = ReadNull();
		}
		if (checkType && !(xmlQualifiedName == null) && ((object)xmlQualifiedName.Name != id164_Item || (object)xmlQualifiedName.Namespace != id106_Item))
		{
			throw CreateUnknownTypeException(xmlQualifiedName);
		}
		if (flag)
		{
			return null;
		}
		MESSAGE_RESPONSEHEADER3 mESSAGE_RESPONSEHEADER = new MESSAGE_RESPONSEHEADER3();
		bool[] array = new bool[2];
		while (base.Reader.MoveToNextAttribute())
		{
			if (!IsXmlnsAttribute(base.Reader.Name))
			{
				UnknownNode(mESSAGE_RESPONSEHEADER);
			}
		}
		base.Reader.MoveToElement();
		if (base.Reader.IsEmptyElement)
		{
			base.Reader.Skip();
			return mESSAGE_RESPONSEHEADER;
		}
		base.Reader.ReadStartElement();
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				if (!array[0] && (object)base.Reader.LocalName == id221_RESPONSE_CODE && (object)base.Reader.NamespaceURI == id106_Item)
				{
					mESSAGE_RESPONSEHEADER.RESPONSE_CODE = base.Reader.ReadElementString();
					array[0] = true;
				}
				else if (!array[1] && (object)base.Reader.LocalName == id222_DESCRIPTION && (object)base.Reader.NamespaceURI == id106_Item)
				{
					mESSAGE_RESPONSEHEADER.DESCRIPTION = base.Reader.ReadElementString();
					array[1] = true;
				}
				else
				{
					UnknownNode(mESSAGE_RESPONSEHEADER, "http://api.oneloadpk.com/schema/BalanceResponse:RESPONSE_CODE, http://api.oneloadpk.com/schema/BalanceResponse:DESCRIPTION");
				}
			}
			else
			{
				UnknownNode(mESSAGE_RESPONSEHEADER, "http://api.oneloadpk.com/schema/BalanceResponse:RESPONSE_CODE, http://api.oneloadpk.com/schema/BalanceResponse:DESCRIPTION");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		ReadEndElement();
		return mESSAGE_RESPONSEHEADER;
	}

	private MESSAGE_RESPONSE5 Read30_MESSAGE_RESPONSE5(bool isNullable, bool checkType)
	{
		XmlQualifiedName xmlQualifiedName = (checkType ? GetXsiType() : null);
		bool flag = false;
		if (isNullable)
		{
			flag = ReadNull();
		}
		if (checkType && !(xmlQualifiedName == null) && ((object)xmlQualifiedName.Name != id164_Item || (object)xmlQualifiedName.Namespace != id105_Item))
		{
			throw CreateUnknownTypeException(xmlQualifiedName);
		}
		if (flag)
		{
			return null;
		}
		MESSAGE_RESPONSE5 mESSAGE_RESPONSE = new MESSAGE_RESPONSE5();
		bool[] array = new bool[2];
		while (base.Reader.MoveToNextAttribute())
		{
			if (!IsXmlnsAttribute(base.Reader.Name))
			{
				UnknownNode(mESSAGE_RESPONSE);
			}
		}
		base.Reader.MoveToElement();
		if (base.Reader.IsEmptyElement)
		{
			base.Reader.Skip();
			return mESSAGE_RESPONSE;
		}
		base.Reader.ReadStartElement();
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				if (!array[0] && (object)base.Reader.LocalName == id221_RESPONSE_CODE && (object)base.Reader.NamespaceURI == id105_Item)
				{
					mESSAGE_RESPONSE.RESPONSE_CODE = base.Reader.ReadElementString();
					array[0] = true;
				}
				else if (!array[1] && (object)base.Reader.LocalName == id222_DESCRIPTION && (object)base.Reader.NamespaceURI == id105_Item)
				{
					mESSAGE_RESPONSE.DESCRIPTION = base.Reader.ReadElementString();
					array[1] = true;
				}
				else
				{
					UnknownNode(mESSAGE_RESPONSE, "http://api.oneloadpk.com/schema/AuthenticationResponse:RESPONSE_CODE, http://api.oneloadpk.com/schema/AuthenticationResponse:DESCRIPTION");
				}
			}
			else
			{
				UnknownNode(mESSAGE_RESPONSE, "http://api.oneloadpk.com/schema/AuthenticationResponse:RESPONSE_CODE, http://api.oneloadpk.com/schema/AuthenticationResponse:DESCRIPTION");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		ReadEndElement();
		return mESSAGE_RESPONSE;
	}

	private MESSAGE_RESPONSE4 Read28_MESSAGE_RESPONSE4(bool isNullable, bool checkType)
	{
		XmlQualifiedName xmlQualifiedName = (checkType ? GetXsiType() : null);
		bool flag = false;
		if (isNullable)
		{
			flag = ReadNull();
		}
		if (checkType && !(xmlQualifiedName == null) && ((object)xmlQualifiedName.Name != id164_Item || (object)xmlQualifiedName.Namespace != id104_Item))
		{
			throw CreateUnknownTypeException(xmlQualifiedName);
		}
		if (flag)
		{
			return null;
		}
		MESSAGE_RESPONSE4 mESSAGE_RESPONSE = new MESSAGE_RESPONSE4();
		bool[] array = new bool[2];
		while (base.Reader.MoveToNextAttribute())
		{
			if (!IsXmlnsAttribute(base.Reader.Name))
			{
				UnknownNode(mESSAGE_RESPONSE);
			}
		}
		base.Reader.MoveToElement();
		if (base.Reader.IsEmptyElement)
		{
			base.Reader.Skip();
			return mESSAGE_RESPONSE;
		}
		base.Reader.ReadStartElement();
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				if (!array[0] && (object)base.Reader.LocalName == id218_HEADER && (object)base.Reader.NamespaceURI == id104_Item)
				{
					mESSAGE_RESPONSE.HEADER = Read26_MESSAGE_RESPONSEHEADER2(isNullable: false, checkType: true);
					array[0] = true;
				}
				else if (!array[1] && (object)base.Reader.LocalName == id219_RESPONSE_DATA && (object)base.Reader.NamespaceURI == id104_Item)
				{
					mESSAGE_RESPONSE.RESPONSE_DATA = Read27_MESSAGE_RESPONSERESPONSE_DATA(isNullable: false, checkType: true);
					array[1] = true;
				}
				else
				{
					UnknownNode(mESSAGE_RESPONSE, "http://xml.netbeans.org/schema/BuyResponse:HEADER, http://xml.netbeans.org/schema/BuyResponse:RESPONSE_DATA");
				}
			}
			else
			{
				UnknownNode(mESSAGE_RESPONSE, "http://xml.netbeans.org/schema/BuyResponse:HEADER, http://xml.netbeans.org/schema/BuyResponse:RESPONSE_DATA");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		ReadEndElement();
		return mESSAGE_RESPONSE;
	}

	private MESSAGE_RESPONSERESPONSE_DATA Read27_MESSAGE_RESPONSERESPONSE_DATA(bool isNullable, bool checkType)
	{
		XmlQualifiedName xmlQualifiedName = (checkType ? GetXsiType() : null);
		bool flag = false;
		if (isNullable)
		{
			flag = ReadNull();
		}
		if (checkType && !(xmlQualifiedName == null) && ((object)xmlQualifiedName.Name != id164_Item || (object)xmlQualifiedName.Namespace != id104_Item))
		{
			throw CreateUnknownTypeException(xmlQualifiedName);
		}
		if (flag)
		{
			return null;
		}
		MESSAGE_RESPONSERESPONSE_DATA mESSAGE_RESPONSERESPONSE_DATA = new MESSAGE_RESPONSERESPONSE_DATA();
		bool[] array = new bool[4];
		while (base.Reader.MoveToNextAttribute())
		{
			if (!IsXmlnsAttribute(base.Reader.Name))
			{
				UnknownNode(mESSAGE_RESPONSERESPONSE_DATA);
			}
		}
		base.Reader.MoveToElement();
		if (base.Reader.IsEmptyElement)
		{
			base.Reader.Skip();
			return mESSAGE_RESPONSERESPONSE_DATA;
		}
		base.Reader.ReadStartElement();
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				if (!array[0] && (object)base.Reader.LocalName == id223_VOUCHER_NUMBER && (object)base.Reader.NamespaceURI == id104_Item)
				{
					mESSAGE_RESPONSERESPONSE_DATA.VOUCHER_NUMBER = base.Reader.ReadElementString();
					array[0] = true;
				}
				else if (!array[1] && (object)base.Reader.LocalName == id224_SERIAL_NUMBER && (object)base.Reader.NamespaceURI == id104_Item)
				{
					mESSAGE_RESPONSERESPONSE_DATA.SERIAL_NUMBER = base.Reader.ReadElementString();
					array[1] = true;
				}
				else if (!array[2] && (object)base.Reader.LocalName == id225_TRANSACTION_ID && (object)base.Reader.NamespaceURI == id104_Item)
				{
					mESSAGE_RESPONSERESPONSE_DATA.TRANSACTION_ID = base.Reader.ReadElementString();
					array[2] = true;
				}
				else if (!array[3] && (object)base.Reader.LocalName == id226_TRANSACTION_DATE && (object)base.Reader.NamespaceURI == id104_Item)
				{
					mESSAGE_RESPONSERESPONSE_DATA.TRANSACTION_DATE = XmlSerializationReader.ToDateTime(base.Reader.ReadElementString());
					array[3] = true;
				}
				else
				{
					UnknownNode(mESSAGE_RESPONSERESPONSE_DATA, "http://xml.netbeans.org/schema/BuyResponse:VOUCHER_NUMBER, http://xml.netbeans.org/schema/BuyResponse:SERIAL_NUMBER, http://xml.netbeans.org/schema/BuyResponse:TRANSACTION_ID, http://xml.netbeans.org/schema/BuyResponse:TRANSACTION_DATE");
				}
			}
			else
			{
				UnknownNode(mESSAGE_RESPONSERESPONSE_DATA, "http://xml.netbeans.org/schema/BuyResponse:VOUCHER_NUMBER, http://xml.netbeans.org/schema/BuyResponse:SERIAL_NUMBER, http://xml.netbeans.org/schema/BuyResponse:TRANSACTION_ID, http://xml.netbeans.org/schema/BuyResponse:TRANSACTION_DATE");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		ReadEndElement();
		return mESSAGE_RESPONSERESPONSE_DATA;
	}

	private MESSAGE_RESPONSEHEADER2 Read26_MESSAGE_RESPONSEHEADER2(bool isNullable, bool checkType)
	{
		XmlQualifiedName xmlQualifiedName = (checkType ? GetXsiType() : null);
		bool flag = false;
		if (isNullable)
		{
			flag = ReadNull();
		}
		if (checkType && !(xmlQualifiedName == null) && ((object)xmlQualifiedName.Name != id164_Item || (object)xmlQualifiedName.Namespace != id104_Item))
		{
			throw CreateUnknownTypeException(xmlQualifiedName);
		}
		if (flag)
		{
			return null;
		}
		MESSAGE_RESPONSEHEADER2 mESSAGE_RESPONSEHEADER = new MESSAGE_RESPONSEHEADER2();
		bool[] array = new bool[2];
		while (base.Reader.MoveToNextAttribute())
		{
			if (!IsXmlnsAttribute(base.Reader.Name))
			{
				UnknownNode(mESSAGE_RESPONSEHEADER);
			}
		}
		base.Reader.MoveToElement();
		if (base.Reader.IsEmptyElement)
		{
			base.Reader.Skip();
			return mESSAGE_RESPONSEHEADER;
		}
		base.Reader.ReadStartElement();
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				if (!array[0] && (object)base.Reader.LocalName == id221_RESPONSE_CODE && (object)base.Reader.NamespaceURI == id104_Item)
				{
					mESSAGE_RESPONSEHEADER.RESPONSE_CODE = base.Reader.ReadElementString();
					array[0] = true;
				}
				else if (!array[1] && (object)base.Reader.LocalName == id222_DESCRIPTION && (object)base.Reader.NamespaceURI == id104_Item)
				{
					mESSAGE_RESPONSEHEADER.DESCRIPTION = base.Reader.ReadElementString();
					array[1] = true;
				}
				else
				{
					UnknownNode(mESSAGE_RESPONSEHEADER, "http://xml.netbeans.org/schema/BuyResponse:RESPONSE_CODE, http://xml.netbeans.org/schema/BuyResponse:DESCRIPTION");
				}
			}
			else
			{
				UnknownNode(mESSAGE_RESPONSEHEADER, "http://xml.netbeans.org/schema/BuyResponse:RESPONSE_CODE, http://xml.netbeans.org/schema/BuyResponse:DESCRIPTION");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		ReadEndElement();
		return mESSAGE_RESPONSEHEADER;
	}

	private MESSAGE_RESPONSE2 Read24_MESSAGE_RESPONSE2(bool isNullable, bool checkType)
	{
		XmlQualifiedName xmlQualifiedName = (checkType ? GetXsiType() : null);
		bool flag = false;
		if (isNullable)
		{
			flag = ReadNull();
		}
		if (checkType && !(xmlQualifiedName == null) && ((object)xmlQualifiedName.Name != id164_Item || (object)xmlQualifiedName.Namespace != id103_Item))
		{
			throw CreateUnknownTypeException(xmlQualifiedName);
		}
		if (flag)
		{
			return null;
		}
		MESSAGE_RESPONSE2 mESSAGE_RESPONSE = new MESSAGE_RESPONSE2();
		bool[] array = new bool[2];
		while (base.Reader.MoveToNextAttribute())
		{
			if (!IsXmlnsAttribute(base.Reader.Name))
			{
				UnknownNode(mESSAGE_RESPONSE);
			}
		}
		base.Reader.MoveToElement();
		if (base.Reader.IsEmptyElement)
		{
			base.Reader.Skip();
			return mESSAGE_RESPONSE;
		}
		base.Reader.ReadStartElement();
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				if (!array[0] && (object)base.Reader.LocalName == id218_HEADER && (object)base.Reader.NamespaceURI == id103_Item)
				{
					mESSAGE_RESPONSE.HEADER = Read22_MESSAGE_RESPONSEHEADER1(isNullable: false, checkType: true);
					array[0] = true;
				}
				else if ((object)base.Reader.LocalName == id219_RESPONSE_DATA && (object)base.Reader.NamespaceURI == id103_Item)
				{
					if (!ReadNull())
					{
						MESSAGE_RESPONSECOMPANIES_LIST[] array2 = null;
						int num = 0;
						if (base.Reader.IsEmptyElement)
						{
							base.Reader.Skip();
						}
						else
						{
							base.Reader.ReadStartElement();
							base.Reader.MoveToContent();
							int whileIterations2 = 0;
							int readerCount2 = base.ReaderCount;
							while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
							{
								if (base.Reader.NodeType == XmlNodeType.Element)
								{
									if ((object)base.Reader.LocalName == id163_COMPANIES_LIST && (object)base.Reader.NamespaceURI == id103_Item)
									{
										array2 = (MESSAGE_RESPONSECOMPANIES_LIST[])EnsureArrayIndex(array2, num, typeof(MESSAGE_RESPONSECOMPANIES_LIST));
										array2[num++] = Read23_MESSAGE_RESPONSECOMPANIES_LIST(isNullable: false, checkType: true);
									}
									else
									{
										UnknownNode(null, "http://xml.netbeans.org/schema/GetServiceProvidersResponse:COMPANIES_LIST");
									}
								}
								else
								{
									UnknownNode(null, "http://xml.netbeans.org/schema/GetServiceProvidersResponse:COMPANIES_LIST");
								}
								base.Reader.MoveToContent();
								CheckReaderCount(ref whileIterations2, ref readerCount2);
							}
							ReadEndElement();
						}
						mESSAGE_RESPONSE.RESPONSE_DATA = (MESSAGE_RESPONSECOMPANIES_LIST[])ShrinkArray(array2, num, typeof(MESSAGE_RESPONSECOMPANIES_LIST), isNullable: false);
					}
				}
				else
				{
					UnknownNode(mESSAGE_RESPONSE, "http://xml.netbeans.org/schema/GetServiceProvidersResponse:HEADER, http://xml.netbeans.org/schema/GetServiceProvidersResponse:RESPONSE_DATA");
				}
			}
			else
			{
				UnknownNode(mESSAGE_RESPONSE, "http://xml.netbeans.org/schema/GetServiceProvidersResponse:HEADER, http://xml.netbeans.org/schema/GetServiceProvidersResponse:RESPONSE_DATA");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		ReadEndElement();
		return mESSAGE_RESPONSE;
	}

	private MESSAGE_RESPONSEHEADER1 Read22_MESSAGE_RESPONSEHEADER1(bool isNullable, bool checkType)
	{
		XmlQualifiedName xmlQualifiedName = (checkType ? GetXsiType() : null);
		bool flag = false;
		if (isNullable)
		{
			flag = ReadNull();
		}
		if (checkType && !(xmlQualifiedName == null) && ((object)xmlQualifiedName.Name != id164_Item || (object)xmlQualifiedName.Namespace != id103_Item))
		{
			throw CreateUnknownTypeException(xmlQualifiedName);
		}
		if (flag)
		{
			return null;
		}
		MESSAGE_RESPONSEHEADER1 mESSAGE_RESPONSEHEADER = new MESSAGE_RESPONSEHEADER1();
		bool[] array = new bool[2];
		while (base.Reader.MoveToNextAttribute())
		{
			if (!IsXmlnsAttribute(base.Reader.Name))
			{
				UnknownNode(mESSAGE_RESPONSEHEADER);
			}
		}
		base.Reader.MoveToElement();
		if (base.Reader.IsEmptyElement)
		{
			base.Reader.Skip();
			return mESSAGE_RESPONSEHEADER;
		}
		base.Reader.ReadStartElement();
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				if (!array[0] && (object)base.Reader.LocalName == id221_RESPONSE_CODE && (object)base.Reader.NamespaceURI == id103_Item)
				{
					mESSAGE_RESPONSEHEADER.RESPONSE_CODE = base.Reader.ReadElementString();
					array[0] = true;
				}
				else if (!array[1] && (object)base.Reader.LocalName == id222_DESCRIPTION && (object)base.Reader.NamespaceURI == id103_Item)
				{
					mESSAGE_RESPONSEHEADER.DESCRIPTION = base.Reader.ReadElementString();
					array[1] = true;
				}
				else
				{
					UnknownNode(mESSAGE_RESPONSEHEADER, "http://xml.netbeans.org/schema/GetServiceProvidersResponse:RESPONSE_CODE, http://xml.netbeans.org/schema/GetServiceProvidersResponse:DESCRIPTION");
				}
			}
			else
			{
				UnknownNode(mESSAGE_RESPONSEHEADER, "http://xml.netbeans.org/schema/GetServiceProvidersResponse:RESPONSE_CODE, http://xml.netbeans.org/schema/GetServiceProvidersResponse:DESCRIPTION");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		ReadEndElement();
		return mESSAGE_RESPONSEHEADER;
	}

	private MESSAGE_RESPONSE Read20_MESSAGE_RESPONSE(bool isNullable, bool checkType)
	{
		XmlQualifiedName xmlQualifiedName = (checkType ? GetXsiType() : null);
		bool flag = false;
		if (isNullable)
		{
			flag = ReadNull();
		}
		if (checkType && !(xmlQualifiedName == null) && ((object)xmlQualifiedName.Name != id164_Item || (object)xmlQualifiedName.Namespace != id102_Item))
		{
			throw CreateUnknownTypeException(xmlQualifiedName);
		}
		if (flag)
		{
			return null;
		}
		MESSAGE_RESPONSE mESSAGE_RESPONSE = new MESSAGE_RESPONSE();
		bool[] array = new bool[2];
		while (base.Reader.MoveToNextAttribute())
		{
			if (!IsXmlnsAttribute(base.Reader.Name))
			{
				UnknownNode(mESSAGE_RESPONSE);
			}
		}
		base.Reader.MoveToElement();
		if (base.Reader.IsEmptyElement)
		{
			base.Reader.Skip();
			return mESSAGE_RESPONSE;
		}
		base.Reader.ReadStartElement();
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				if (!array[0] && (object)base.Reader.LocalName == id218_HEADER && (object)base.Reader.NamespaceURI == id102_Item)
				{
					mESSAGE_RESPONSE.HEADER = Read18_MESSAGE_RESPONSEHEADER(isNullable: false, checkType: true);
					array[0] = true;
				}
				else if ((object)base.Reader.LocalName == id219_RESPONSE_DATA && (object)base.Reader.NamespaceURI == id102_Item)
				{
					if (!ReadNull())
					{
						MESSAGE_RESPONSEDENOMINATIONS[] array2 = null;
						int num = 0;
						if (base.Reader.IsEmptyElement)
						{
							base.Reader.Skip();
						}
						else
						{
							base.Reader.ReadStartElement();
							base.Reader.MoveToContent();
							int whileIterations2 = 0;
							int readerCount2 = base.ReaderCount;
							while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
							{
								if (base.Reader.NodeType == XmlNodeType.Element)
								{
									if ((object)base.Reader.LocalName == id161_DENOMINATIONS && (object)base.Reader.NamespaceURI == id102_Item)
									{
										array2 = (MESSAGE_RESPONSEDENOMINATIONS[])EnsureArrayIndex(array2, num, typeof(MESSAGE_RESPONSEDENOMINATIONS));
										array2[num++] = Read19_MESSAGE_RESPONSEDENOMINATIONS(isNullable: false, checkType: true);
									}
									else
									{
										UnknownNode(null, "http://xml.netbeans.org/schema/GetDenominationsResponse:DENOMINATIONS");
									}
								}
								else
								{
									UnknownNode(null, "http://xml.netbeans.org/schema/GetDenominationsResponse:DENOMINATIONS");
								}
								base.Reader.MoveToContent();
								CheckReaderCount(ref whileIterations2, ref readerCount2);
							}
							ReadEndElement();
						}
						mESSAGE_RESPONSE.RESPONSE_DATA = (MESSAGE_RESPONSEDENOMINATIONS[])ShrinkArray(array2, num, typeof(MESSAGE_RESPONSEDENOMINATIONS), isNullable: false);
					}
				}
				else
				{
					UnknownNode(mESSAGE_RESPONSE, "http://xml.netbeans.org/schema/GetDenominationsResponse:HEADER, http://xml.netbeans.org/schema/GetDenominationsResponse:RESPONSE_DATA");
				}
			}
			else
			{
				UnknownNode(mESSAGE_RESPONSE, "http://xml.netbeans.org/schema/GetDenominationsResponse:HEADER, http://xml.netbeans.org/schema/GetDenominationsResponse:RESPONSE_DATA");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		ReadEndElement();
		return mESSAGE_RESPONSE;
	}

	private MESSAGE_RESPONSEHEADER Read18_MESSAGE_RESPONSEHEADER(bool isNullable, bool checkType)
	{
		XmlQualifiedName xmlQualifiedName = (checkType ? GetXsiType() : null);
		bool flag = false;
		if (isNullable)
		{
			flag = ReadNull();
		}
		if (checkType && !(xmlQualifiedName == null) && ((object)xmlQualifiedName.Name != id164_Item || (object)xmlQualifiedName.Namespace != id102_Item))
		{
			throw CreateUnknownTypeException(xmlQualifiedName);
		}
		if (flag)
		{
			return null;
		}
		MESSAGE_RESPONSEHEADER mESSAGE_RESPONSEHEADER = new MESSAGE_RESPONSEHEADER();
		bool[] array = new bool[2];
		while (base.Reader.MoveToNextAttribute())
		{
			if (!IsXmlnsAttribute(base.Reader.Name))
			{
				UnknownNode(mESSAGE_RESPONSEHEADER);
			}
		}
		base.Reader.MoveToElement();
		if (base.Reader.IsEmptyElement)
		{
			base.Reader.Skip();
			return mESSAGE_RESPONSEHEADER;
		}
		base.Reader.ReadStartElement();
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				if (!array[0] && (object)base.Reader.LocalName == id221_RESPONSE_CODE && (object)base.Reader.NamespaceURI == id102_Item)
				{
					mESSAGE_RESPONSEHEADER.RESPONSE_CODE = base.Reader.ReadElementString();
					array[0] = true;
				}
				else if (!array[1] && (object)base.Reader.LocalName == id222_DESCRIPTION && (object)base.Reader.NamespaceURI == id102_Item)
				{
					mESSAGE_RESPONSEHEADER.DESCRIPTION = base.Reader.ReadElementString();
					array[1] = true;
				}
				else
				{
					UnknownNode(mESSAGE_RESPONSEHEADER, "http://xml.netbeans.org/schema/GetDenominationsResponse:RESPONSE_CODE, http://xml.netbeans.org/schema/GetDenominationsResponse:DESCRIPTION");
				}
			}
			else
			{
				UnknownNode(mESSAGE_RESPONSEHEADER, "http://xml.netbeans.org/schema/GetDenominationsResponse:RESPONSE_CODE, http://xml.netbeans.org/schema/GetDenominationsResponse:DESCRIPTION");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		ReadEndElement();
		return mESSAGE_RESPONSEHEADER;
	}

	protected override void InitCallbacks()
	{
	}

	protected override void InitIDs()
	{
		id76_Item = base.Reader.NameTable.Add("IsValidInvoiceForReturnResponse");
		id181_gftCardID = base.Reader.NameTable.Add("gftCardID");
		id219_RESPONSE_DATA = base.Reader.NameTable.Add("RESPONSE_DATA");
		id134_Item = base.Reader.NameTable.Add("UpdateLicenseInfoInCandelaResponse");
		id74_IsValidCustOnReturnResponse = base.Reader.NameTable.Add("IsValidCustOnReturnResponse");
		id36_Item = base.Reader.NameTable.Add("IsValidateForMissingRecordsResponse");
		id22_NextGiftCardNoResponse = base.Reader.NameTable.Add("NextGiftCardNoResponse");
		id99_WithPointValueResponse = base.Reader.NameTable.Add("WithPointValueResponse");
		id224_SERIAL_NUMBER = base.Reader.NameTable.Add("SERIAL_NUMBER");
		id112_GetDataResponse = base.Reader.NameTable.Add("GetDataResponse");
		id14_SaveMappedTagsResponse = base.Reader.NameTable.Add("SaveMappedTagsResponse");
		id127_RegisterKeyResult = base.Reader.NameTable.Add("RegisterKeyResult");
		id67_HelloWorldResult = base.Reader.NameTable.Add("HelloWorldResult");
		id107_CandelaReleaseInfoResponse = base.Reader.NameTable.Add("CandelaReleaseInfoResponse");
		id159_ArrayOfDataLog = base.Reader.NameTable.Add("ArrayOfDataLog");
		id110_getCompanyNameResponse = base.Reader.NameTable.Add("getCompanyNameResponse");
		id94_SearchSKUWiseResult = base.Reader.NameTable.Add("SearchSKUWiseResult");
		id201_modified_date = base.Reader.NameTable.Add("modified_date");
		id216_BoolValue = base.Reader.NameTable.Add("BoolValue");
		id21_SaleGiftCardResult = base.Reader.NameTable.Add("SaleGiftCardResult");
		id220_BALANCE = base.Reader.NameTable.Add("BALANCE");
		id183_ActivityLog = base.Reader.NameTable.Add("ActivityLog");
		id39_GetLicenseKeyResult = base.Reader.NameTable.Add("GetLicenseKeyResult");
		id196_Card_Gen_Date = base.Reader.NameTable.Add("Card_Gen_Date");
		id211_SQLType = base.Reader.NameTable.Add("SQLType");
		id207_LogRef = base.Reader.NameTable.Add("LogRef");
		id43_GetMaintenanceDateResult = base.Reader.NameTable.Add("GetMaintenanceDateResult");
		id118_getKeyData_oldResponse = base.Reader.NameTable.Add("getKeyData_oldResponse");
		id63_QuickDefineTourCompanyResult = base.Reader.NameTable.Add("QuickDefineTourCompanyResult");
		id175_TableName = base.Reader.NameTable.Add("TableName");
		id85_GetServiceVersionHOResult = base.Reader.NameTable.Add("GetServiceVersionHOResult");
		id56_UpdatePinCodeResponse = base.Reader.NameTable.Add("UpdatePinCodeResponse");
		id141_Item = base.Reader.NameTable.Add("http://schemas.datacontract.org/2004/07/System");
		id214_BatchNo = base.Reader.NameTable.Add("BatchNo");
		id75_IsValidCustOnReturnResult = base.Reader.NameTable.Add("IsValidCustOnReturnResult");
		id186_CardNo = base.Reader.NameTable.Add("CardNo");
		id20_SaleGiftCardResponse = base.Reader.NameTable.Add("SaleGiftCardResponse");
		id203_ShopIDList = base.Reader.NameTable.Add("ShopIDList");
		id104_Item = base.Reader.NameTable.Add("http://xml.netbeans.org/schema/BuyResponse");
		id88_FetchDataLogResponse = base.Reader.NameTable.Add("FetchDataLogResponse");
		id190_Curr_Loc = base.Reader.NameTable.Add("Curr_Loc");
		id136_CandelaReleasesResponse = base.Reader.NameTable.Add("CandelaReleasesResponse");
		id51_ConfirmWebOrderResult = base.Reader.NameTable.Add("ConfirmWebOrderResult");
		id100_WithPointValueResult = base.Reader.NameTable.Add("WithPointValueResult");
		id212_CouponNo = base.Reader.NameTable.Add("CouponNo");
		id50_ConfirmWebOrderResponse = base.Reader.NameTable.Add("ConfirmWebOrderResponse");
		id24_CheckCouponStatusResponse = base.Reader.NameTable.Add("CheckCouponStatusResponse");
		id147_Item = base.Reader.NameTable.Add("http://schemas.datacontract.org/2004/07/ActivationWebService");
		id120_getKeyDataResponse = base.Reader.NameTable.Add("getKeyDataResponse");
		id16_Item = base.Reader.NameTable.Add("AddCoupanDiscountByLoyaltyPointResponse");
		id199_creation_date = base.Reader.NameTable.Add("creation_date");
		id103_Item = base.Reader.NameTable.Add("http://xml.netbeans.org/schema/GetServiceProvidersResponse");
		id197_Card_Status = base.Reader.NameTable.Add("Card_Status");
		id105_Item = base.Reader.NameTable.Add("http://api.oneloadpk.com/schema/AuthenticationResponse");
		id155_Item = base.Reader.NameTable.Add("ArrayOfGiftCardGenerationService");
		id151_ArrayOfRFIDMappingDetail = base.Reader.NameTable.Add("ArrayOfRFIDMappingDetail");
		id158_GftCardList = base.Reader.NameTable.Add("GftCardList");
		id97_GetCustomerPointsResponse = base.Reader.NameTable.Add("GetCustomerPointsResponse");
		id162_Item = base.Reader.NameTable.Add("ArrayOfMESSAGE_RESPONSECOMPANIES_LIST");
		id29_GetDataLogCountResult = base.Reader.NameTable.Add("GetDataLogCountResult");
		id169_TotalToReceive = base.Reader.NameTable.Add("TotalToReceive");
		id222_DESCRIPTION = base.Reader.NameTable.Add("DESCRIPTION");
		id38_GetLicenseKeyResponse = base.Reader.NameTable.Add("GetLicenseKeyResponse");
		id121_getKeyDataResult = base.Reader.NameTable.Add("getKeyDataResult");
		id144_ConnectionString = base.Reader.NameTable.Add("ConnectionString");
		id90_DataLog = base.Reader.NameTable.Add("DataLog");
		id142_Site = base.Reader.NameTable.Add("Site");
		id139_Item = base.Reader.NameTable.Add("http://schemas.datacontract.org/2004/07/MySql.Data.MySqlClient");
		id114_Item = base.Reader.NameTable.Add("GetDataUsingDataContractResponse");
		id125_ActivateAndRegisterKeyResult = base.Reader.NameTable.Add("ActivateAndRegisterKeyResult");
		id208_RefType = base.Reader.NameTable.Add("RefType");
		id174_SqlStatement = base.Reader.NameTable.Add("SqlStatement");
		id198_created_by = base.Reader.NameTable.Add("created_by");
		id171_Status = base.Reader.NameTable.Add("Status");
		id168_AMOUNT = base.Reader.NameTable.Add("AMOUNT");
		id26_InsertPointsRedemptionResponse = base.Reader.NameTable.Add("InsertPointsRedemptionResponse");
		id40_GetCompanyInfoResponse = base.Reader.NameTable.Add("GetCompanyInfoResponse");
		id152_RFIDMappingDetail = base.Reader.NameTable.Add("RFIDMappingDetail");
		id117_EstablishDBConnectionResult = base.Reader.NameTable.Add("EstablishDBConnectionResult");
		id9_getDBNameResult = base.Reader.NameTable.Add("getDBNameResult");
		id146_CompositeType = base.Reader.NameTable.Add("CompositeType");
		id30_GetTableRecordCountResponse = base.Reader.NameTable.Add("GetTableRecordCountResponse");
		id130_ExpiryDateUpdationResponse = base.Reader.NameTable.Add("ExpiryDateUpdationResponse");
		id12_IsValidateForSaveTagsResponse = base.Reader.NameTable.Add("IsValidateForSaveTagsResponse");
		id27_InsertPointsRedemptionResult = base.Reader.NameTable.Add("InsertPointsRedemptionResult");
		id96_SearchByProductResult = base.Reader.NameTable.Add("SearchByProductResult");
		id71_IsValidForReturnResult = base.Reader.NameTable.Add("IsValidForReturnResult");
		id80_Item = base.Reader.NameTable.Add("IsValidForReturn_WithDiscountResponse");
		id111_getCompanyNameResult = base.Reader.NameTable.Add("getCompanyNameResult");
		id70_IsValidForReturnResponse = base.Reader.NameTable.Add("IsValidForReturnResponse");
		id54_Item = base.Reader.NameTable.Add("GetCustomerPointsandPinResponse");
		id192_No_of_gift_card = base.Reader.NameTable.Add("No_of_gift_card");
		id6_Item = base.Reader.NameTable.Add("QuickDefineTourTransportResponse");
		id160_Item = base.Reader.NameTable.Add("ArrayOfMESSAGE_RESPONSEDENOMINATIONS");
		id101_MESSAGE_RESPONSE = base.Reader.NameTable.Add("MESSAGE_RESPONSE");
		id205_FormAction = base.Reader.NameTable.Add("FormAction");
		id83_GetSaleItems_ItemLevelResult = base.Reader.NameTable.Add("GetSaleItems_ItemLevelResult");
		id119_getKeyData_oldResult = base.Reader.NameTable.Add("getKeyData_oldResult");
		id109_CandelaReleaseInfoResult = base.Reader.NameTable.Add("CandelaReleaseInfoResult");
		id193_is_Fixed_den = base.Reader.NameTable.Add("is_Fixed_den");
		id87_TransferDataLogResult = base.Reader.NameTable.Add("TransferDataLogResult");
		id177_TimeStamp = base.Reader.NameTable.Add("TimeStamp");
		id115_GetDataUsingDataContractResult = base.Reader.NameTable.Add("GetDataUsingDataContractResult");
		id1_QuickDefineTourGuideResponse = base.Reader.NameTable.Add("QuickDefineTourGuideResponse");
		id92_WithBatchSizeResult = base.Reader.NameTable.Add("WithBatchSizeResult");
		id13_IsValidateForSaveTagsResult = base.Reader.NameTable.Add("IsValidateForSaveTagsResult");
		id55_GetCustomerPointsandPinResult = base.Reader.NameTable.Add("GetCustomerPointsandPinResult");
		id122_getKeyData_ListResponse = base.Reader.NameTable.Add("getKeyData_ListResponse");
		id178_ExecutionSequence = base.Reader.NameTable.Add("ExecutionSequence");
		id210_SQL = base.Reader.NameTable.Add("SQL");
		id223_VOUCHER_NUMBER = base.Reader.NameTable.Add("VOUCHER_NUMBER");
		id89_FetchDataLogResult = base.Reader.NameTable.Add("FetchDataLogResult");
		id225_TRANSACTION_ID = base.Reader.NameTable.Add("TRANSACTION_ID");
		id195_Ref_no = base.Reader.NameTable.Add("Ref_no");
		id19_Item = base.Reader.NameTable.Add("GenerateGiftCardByLoyaltyPointResult");
		id7_QuickDefineTourTransportResult = base.Reader.NameTable.Add("QuickDefineTourTransportResult");
		id140___identity = base.Reader.NameTable.Add("__identity");
		id163_COMPANIES_LIST = base.Reader.NameTable.Add("COMPANIES_LIST");
		id113_GetDataResult = base.Reader.NameTable.Add("GetDataResult");
		id143_Item = base.Reader.NameTable.Add("http://schemas.datacontract.org/2004/07/System.ComponentModel");
		id226_TRANSACTION_DATE = base.Reader.NameTable.Add("TRANSACTION_DATE");
		id73_isValidPaymentModeResult = base.Reader.NameTable.Add("isValidPaymentModeResult");
		id57_UpdatePinCodeResult = base.Reader.NameTable.Add("UpdatePinCodeResult");
		id77_IsValidInvoiceForReturnResult = base.Reader.NameTable.Add("IsValidInvoiceForReturnResult");
		id84_GetServiceVersionHOResponse = base.Reader.NameTable.Add("GetServiceVersionHOResponse");
		id28_GetDataLogCountResponse = base.Reader.NameTable.Add("GetDataLogCountResponse");
		id167_COMPANY_TYPE = base.Reader.NameTable.Add("COMPANY_TYPE");
		id82_GetSaleItems_ItemLevelResponse = base.Reader.NameTable.Add("GetSaleItems_ItemLevelResponse");
		id137_CandelaReleasesResult = base.Reader.NameTable.Add("CandelaReleasesResult");
		id128_ActivateKeyResponse = base.Reader.NameTable.Add("ActivateKeyResponse");
		id182_GftCardNo = base.Reader.NameTable.Add("GftCardNo");
		id106_Item = base.Reader.NameTable.Add("http://api.oneloadpk.com/schema/BalanceResponse");
		id2_httpwwwlumensoftbiz = base.Reader.NameTable.Add("http://www.lumensoft.biz/");
		id172_UserID = base.Reader.NameTable.Add("UserID");
		id11_getCustomerCreditLimitResult = base.Reader.NameTable.Add("getCustomerCreditLimitResult");
		id32_GetCommaSepratedIdsResponse = base.Reader.NameTable.Add("GetCommaSepratedIdsResponse");
		id64_QuickDefineTourLeaderResponse = base.Reader.NameTable.Add("QuickDefineTourLeaderResponse");
		id49_InsertGiftCardDataResult = base.Reader.NameTable.Add("InsertGiftCardDataResult");
		id133_ReleaseUpdateResult = base.Reader.NameTable.Add("ReleaseUpdateResult");
		id60_UpdateCommentResponse = base.Reader.NameTable.Add("UpdateCommentResponse");
		id161_DENOMINATIONS = base.Reader.NameTable.Add("DENOMINATIONS");
		id91_WithBatchSizeResponse = base.Reader.NameTable.Add("WithBatchSizeResponse");
		id184_MemberName = base.Reader.NameTable.Add("MemberName");
		id59_GetPinCodeResult = base.Reader.NameTable.Add("GetPinCodeResult");
		id173_ShopIDs = base.Reader.NameTable.Add("ShopIDs");
		id191_Card_Type_id = base.Reader.NameTable.Add("Card_Type_id");
		id47_GetGiftCardBlncResult = base.Reader.NameTable.Add("GetGiftCardBlncResult");
		id164_Item = base.Reader.NameTable.Add("");
		id79_Item = base.Reader.NameTable.Add("getCustomerAgainstInvoiceResult");
		id58_GetPinCodeResponse = base.Reader.NameTable.Add("GetPinCodeResponse");
		id66_HelloWorldResponse = base.Reader.NameTable.Add("HelloWorldResponse");
		id37_Item = base.Reader.NameTable.Add("IsValidateForMissingRecordsResult");
		id34_GetMissingRecordsResponse = base.Reader.NameTable.Add("GetMissingRecordsResponse");
		id179_ID = base.Reader.NameTable.Add("ID");
		id204_ScreenTitle = base.Reader.NameTable.Add("ScreenTitle");
		id4_Item = base.Reader.NameTable.Add("QuickDefineTourBusDriverResponse");
		id149_Component = base.Reader.NameTable.Add("Component");
		id218_HEADER = base.Reader.NameTable.Add("HEADER");
		id126_RegisterKeyResponse = base.Reader.NameTable.Add("RegisterKeyResponse");
		id188_Batch_No = base.Reader.NameTable.Add("Batch_No");
		id170_ShopID = base.Reader.NameTable.Add("ShopID");
		id10_getCustomerCreditLimitResponse = base.Reader.NameTable.Add("getCustomerCreditLimitResponse");
		id41_GetCompanyInfoResult = base.Reader.NameTable.Add("GetCompanyInfoResult");
		id154_CouponNoDetail = base.Reader.NameTable.Add("CouponNoDetail");
		id185_PhoneMobile = base.Reader.NameTable.Add("PhoneMobile");
		id221_RESPONSE_CODE = base.Reader.NameTable.Add("RESPONSE_CODE");
		id44_GetSubscriptionDateResponse = base.Reader.NameTable.Add("GetSubscriptionDateResponse");
		id148_MarshalByRefObject = base.Reader.NameTable.Add("MarshalByRefObject");
		id86_TransferDataLogResponse = base.Reader.NameTable.Add("TransferDataLogResponse");
		id189_Shop_Id = base.Reader.NameTable.Add("Shop_Id");
		id48_InsertGiftCardDataResponse = base.Reader.NameTable.Add("InsertGiftCardDataResponse");
		id33_GetCommaSepratedIdsResult = base.Reader.NameTable.Add("GetCommaSepratedIdsResult");
		id217_StringValue = base.Reader.NameTable.Add("StringValue");
		id213_RFID = base.Reader.NameTable.Add("RFID");
		id180_gftCardAmt = base.Reader.NameTable.Add("gftCardAmt");
		id166_COMPANY_SHORT_NAME = base.Reader.NameTable.Add("COMPANY_SHORT_NAME");
		id8_getDBNameResponse = base.Reader.NameTable.Add("getDBNameResponse");
		id153_ArrayOfCouponNoDetail = base.Reader.NameTable.Add("ArrayOfCouponNoDetail");
		id215_ExpiryDate = base.Reader.NameTable.Add("ExpiryDate");
		id187_Alternate_Card_No = base.Reader.NameTable.Add("Alternate_Card_No");
		id42_GetMaintenanceDateResponse = base.Reader.NameTable.Add("GetMaintenanceDateResponse");
		id17_Item = base.Reader.NameTable.Add("AddCoupanDiscountByLoyaltyPointResult");
		id108_httptempuriorg = base.Reader.NameTable.Add("http://tempuri.org/");
		id131_ExpiryDateUpdationResult = base.Reader.NameTable.Add("ExpiryDateUpdationResult");
		id25_CheckCouponStatusResult = base.Reader.NameTable.Add("CheckCouponStatusResult");
		id132_ReleaseUpdateResponse = base.Reader.NameTable.Add("ReleaseUpdateResponse");
		id202_LogID = base.Reader.NameTable.Add("LogID");
		id46_GetGiftCardBlncResponse = base.Reader.NameTable.Add("GetGiftCardBlncResponse");
		id5_QuickDefineTourBusDriverResult = base.Reader.NameTable.Add("QuickDefineTourBusDriverResult");
		id145_Item = base.Reader.NameTable.Add("http://schemas.datacontract.org/2004/07/System.Data.Common");
		id129_ActivateKeyResult = base.Reader.NameTable.Add("ActivateKeyResult");
		id165_COMPANY_NAME = base.Reader.NameTable.Add("COMPANY_NAME");
		id176_SqlType = base.Reader.NameTable.Add("SqlType");
		id150_DbConnection = base.Reader.NameTable.Add("DbConnection");
		id156_GiftCardGenerationService = base.Reader.NameTable.Add("GiftCardGenerationService");
		id69_GetMaxTransferedIDResult = base.Reader.NameTable.Add("GetMaxTransferedIDResult");
		id35_GetMissingRecordsResult = base.Reader.NameTable.Add("GetMissingRecordsResult");
		id45_GetSubscriptionDateResult = base.Reader.NameTable.Add("GetSubscriptionDateResult");
		id72_isValidPaymentModeResponse = base.Reader.NameTable.Add("isValidPaymentModeResponse");
		id209_LogGroup = base.Reader.NameTable.Add("LogGroup");
		id53_Item = base.Reader.NameTable.Add("InsertGiftCardDataForRedemptionResult");
		id200_modified_by = base.Reader.NameTable.Add("modified_by");
		id93_SearchSKUWiseResponse = base.Reader.NameTable.Add("SearchSKUWiseResponse");
		id138_MySqlConnection = base.Reader.NameTable.Add("MySqlConnection");
		id194_Amount = base.Reader.NameTable.Add("Amount");
		id61_UpdateCommentResult = base.Reader.NameTable.Add("UpdateCommentResult");
		id68_GetMaxTransferedIDResponse = base.Reader.NameTable.Add("GetMaxTransferedIDResponse");
		id116_EstablishDBConnectionResponse = base.Reader.NameTable.Add("EstablishDBConnectionResponse");
		id78_Item = base.Reader.NameTable.Add("getCustomerAgainstInvoiceResponse");
		id3_QuickDefineTourGuideResult = base.Reader.NameTable.Add("QuickDefineTourGuideResult");
		id65_QuickDefineTourLeaderResult = base.Reader.NameTable.Add("QuickDefineTourLeaderResult");
		id157_ArrayOfGftCardList = base.Reader.NameTable.Add("ArrayOfGftCardList");
		id15_SaveMappedTagsResult = base.Reader.NameTable.Add("SaveMappedTagsResult");
		id123_getKeyData_ListResult = base.Reader.NameTable.Add("getKeyData_ListResult");
		id124_ActivateAndRegisterKeyResponse = base.Reader.NameTable.Add("ActivateAndRegisterKeyResponse");
		id98_GetCustomerPointsResult = base.Reader.NameTable.Add("GetCustomerPointsResult");
		id95_SearchByProductResponse = base.Reader.NameTable.Add("SearchByProductResponse");
		id31_GetTableRecordCountResult = base.Reader.NameTable.Add("GetTableRecordCountResult");
		id52_Item = base.Reader.NameTable.Add("InsertGiftCardDataForRedemptionResponse");
		id23_NextGiftCardNoResult = base.Reader.NameTable.Add("NextGiftCardNoResult");
		id206_LogDate = base.Reader.NameTable.Add("LogDate");
		id62_QuickDefineTourCompanyResponse = base.Reader.NameTable.Add("QuickDefineTourCompanyResponse");
		id18_Item = base.Reader.NameTable.Add("GenerateGiftCardByLoyaltyPointResponse");
		id81_Item = base.Reader.NameTable.Add("IsValidForReturn_WithDiscountResult");
		id135_Item = base.Reader.NameTable.Add("UpdateLicenseInfoInCandelaResult");
		id102_Item = base.Reader.NameTable.Add("http://xml.netbeans.org/schema/GetDenominationsResponse");
	}
}
