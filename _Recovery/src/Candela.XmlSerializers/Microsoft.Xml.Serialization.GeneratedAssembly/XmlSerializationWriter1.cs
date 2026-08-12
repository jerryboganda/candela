using System;
using System.Data;
using System.Xml;
using System.Xml.Serialization;
using Candela.HOWebService;
using Candela.OLoad;
using Candela.Online_Activation;

namespace Microsoft.Xml.Serialization.GeneratedAssembly;

public class XmlSerializationWriter1 : XmlSerializationWriter
{
	public void Write54_QuickDefineTourGuide(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
		int num = p.Length;
		WriteStartElement("QuickDefineTourGuide", "http://www.lumensoft.biz/", null, writePrefixed: false);
		if (num > 0)
		{
			WriteElementStringRaw("ID", "http://www.lumensoft.biz/", XmlConvert.ToString((int)p[0]));
		}
		if (num > 1)
		{
			WriteElementStringRaw("ParentCompany", "http://www.lumensoft.biz/", XmlConvert.ToString((int)p[1]));
		}
		if (num > 2)
		{
			WriteElementString("Code", "http://www.lumensoft.biz/", (string)p[2]);
		}
		if (num > 3)
		{
			WriteElementString("Name", "http://www.lumensoft.biz/", (string)p[3]);
		}
		if (num > 4)
		{
			WriteElementString("License", "http://www.lumensoft.biz/", (string)p[4]);
		}
		if (num > 5)
		{
			WriteElementString("Address", "http://www.lumensoft.biz/", (string)p[5]);
		}
		if (num > 6)
		{
			WriteElementStringRaw("Commission", "http://www.lumensoft.biz/", XmlConvert.ToString((int)p[6]));
		}
		if (num > 7)
		{
			WriteElementString("Phone", "http://www.lumensoft.biz/", (string)p[7]);
		}
		if (num > 8)
		{
			WriteElementStringRaw("IsFreelance", "http://www.lumensoft.biz/", XmlConvert.ToString((bool)p[8]));
		}
		if (num > 9)
		{
			WriteElementStringRaw("EnteredDate", "http://www.lumensoft.biz/", XmlSerializationWriter.FromDateTime((DateTime)p[9]));
		}
		if (num > 10)
		{
			WriteElementStringRaw("EnteredBy", "http://www.lumensoft.biz/", XmlConvert.ToString((int)p[10]));
		}
		if (num > 11)
		{
			WriteElementStringRaw("FreelanceCommission", "http://www.lumensoft.biz/", XmlConvert.ToString((int)p[11]));
		}
		if (num > 12)
		{
			WriteElementString("IDNumber", "http://www.lumensoft.biz/", (string)p[12]);
		}
		WriteEndElement();
	}

	public void Write55_QuickDefineTourGuideInHeaders(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
	}

	public void Write56_QuickDefineTourBusDriver(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
		int num = p.Length;
		WriteStartElement("QuickDefineTourBusDriver", "http://www.lumensoft.biz/", null, writePrefixed: false);
		if (num > 0)
		{
			WriteElementStringRaw("ID", "http://www.lumensoft.biz/", XmlConvert.ToString((int)p[0]));
		}
		if (num > 1)
		{
			WriteElementStringRaw("ParentCompany", "http://www.lumensoft.biz/", XmlConvert.ToString((int)p[1]));
		}
		if (num > 2)
		{
			WriteElementString("Code", "http://www.lumensoft.biz/", (string)p[2]);
		}
		if (num > 3)
		{
			WriteElementString("Name", "http://www.lumensoft.biz/", (string)p[3]);
		}
		if (num > 4)
		{
			WriteElementString("License", "http://www.lumensoft.biz/", (string)p[4]);
		}
		if (num > 5)
		{
			WriteElementString("Address", "http://www.lumensoft.biz/", (string)p[5]);
		}
		if (num > 6)
		{
			WriteElementStringRaw("Commission", "http://www.lumensoft.biz/", XmlConvert.ToString((int)p[6]));
		}
		if (num > 7)
		{
			WriteElementString("Phone", "http://www.lumensoft.biz/", (string)p[7]);
		}
		if (num > 8)
		{
			WriteElementStringRaw("IsFreelance", "http://www.lumensoft.biz/", XmlConvert.ToString((bool)p[8]));
		}
		if (num > 9)
		{
			WriteElementStringRaw("EnteredDate", "http://www.lumensoft.biz/", XmlSerializationWriter.FromDateTime((DateTime)p[9]));
		}
		if (num > 10)
		{
			WriteElementStringRaw("EnteredBy", "http://www.lumensoft.biz/", XmlConvert.ToString((int)p[10]));
		}
		if (num > 11)
		{
			WriteElementStringRaw("FreelanceCommission", "http://www.lumensoft.biz/", XmlConvert.ToString((int)p[11]));
		}
		if (num > 12)
		{
			WriteElementString("IDNumber", "http://www.lumensoft.biz/", (string)p[12]);
		}
		WriteEndElement();
	}

	public void Write57_Item(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
	}

	public void Write58_QuickDefineTourTransport(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
		int num = p.Length;
		WriteStartElement("QuickDefineTourTransport", "http://www.lumensoft.biz/", null, writePrefixed: false);
		if (num > 0)
		{
			WriteElementStringRaw("ID", "http://www.lumensoft.biz/", XmlConvert.ToString((int)p[0]));
		}
		if (num > 1)
		{
			WriteElementStringRaw("Mode", "http://www.lumensoft.biz/", XmlConvert.ToString((int)p[1]));
		}
		if (num > 2)
		{
			WriteElementString("Name", "http://www.lumensoft.biz/", (string)p[2]);
		}
		if (num > 3)
		{
			WriteElementString("VehiceNumber", "http://www.lumensoft.biz/", (string)p[3]);
		}
		if (num > 4)
		{
			WriteElementStringRaw("Commission", "http://www.lumensoft.biz/", XmlConvert.ToString((int)p[4]));
		}
		if (num > 5)
		{
			WriteElementStringRaw("EnteredDate", "http://www.lumensoft.biz/", XmlSerializationWriter.FromDateTime((DateTime)p[5]));
		}
		if (num > 6)
		{
			WriteElementStringRaw("EnteredBy", "http://www.lumensoft.biz/", XmlConvert.ToString((int)p[6]));
		}
		if (num > 7)
		{
			WriteElementString("IDNumber", "http://www.lumensoft.biz/", (string)p[7]);
		}
		WriteEndElement();
	}

	public void Write59_Item(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
	}

	public void Write60_getDBName(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
		WriteStartElement("getDBName", "http://www.lumensoft.biz/", null, writePrefixed: false);
		WriteEndElement();
	}

	public void Write61_getDBNameInHeaders(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
	}

	public void Write62_getCustomerCreditLimit(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
		int num = p.Length;
		WriteStartElement("getCustomerCreditLimit", "http://www.lumensoft.biz/", null, writePrefixed: false);
		if (num > 0)
		{
			WriteElementStringRaw("MemberID", "http://www.lumensoft.biz/", XmlConvert.ToString((int)p[0]));
		}
		if (num > 1)
		{
			WriteElementStringRaw("ShopID", "http://www.lumensoft.biz/", XmlConvert.ToString((int)p[1]));
		}
		WriteEndElement();
	}

	public void Write63_Item(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
	}

	public void Write64_IsValidateForSaveTags(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
		int num = p.Length;
		WriteStartElement("IsValidateForSaveTags", "http://www.lumensoft.biz/", null, writePrefixed: false);
		if (num > 0)
		{
			RFIDMappingDetail[] array = (RFIDMappingDetail[])p[0];
			if (array != null)
			{
				WriteStartElement("RFIDMappingDetails", "http://www.lumensoft.biz/", null, writePrefixed: false);
				for (int i = 0; i < array.Length; i++)
				{
					Write8_RFIDMappingDetail("RFIDMappingDetail", "http://www.lumensoft.biz/", array[i], isNullable: true, needType: false);
				}
				WriteEndElement();
			}
		}
		WriteEndElement();
	}

	public void Write65_IsValidateForSaveTagsInHeaders(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
	}

	public void Write66_SaveMappedTags(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
		int num = p.Length;
		WriteStartElement("SaveMappedTags", "http://www.lumensoft.biz/", null, writePrefixed: false);
		if (num > 0)
		{
			RFIDMappingDetail[] array = (RFIDMappingDetail[])p[0];
			if (array != null)
			{
				WriteStartElement("RFIDMappingDetails", "http://www.lumensoft.biz/", null, writePrefixed: false);
				for (int i = 0; i < array.Length; i++)
				{
					Write8_RFIDMappingDetail("RFIDMappingDetail", "http://www.lumensoft.biz/", array[i], isNullable: true, needType: false);
				}
				WriteEndElement();
			}
		}
		if (num > 1)
		{
			WriteElementString("shopids", "http://www.lumensoft.biz/", (string)p[1]);
		}
		if (num > 2)
		{
			WriteElementStringRaw("ProductItemId", "http://www.lumensoft.biz/", XmlConvert.ToString((int)p[2]));
		}
		if (num > 3)
		{
			WriteElementStringRaw("ShopID", "http://www.lumensoft.biz/", XmlConvert.ToString((int)p[3]));
		}
		if (num > 4)
		{
			WriteElementString("ProductCode", "http://www.lumensoft.biz/", (string)p[4]);
		}
		WriteEndElement();
	}

	public void Write67_SaveMappedTagsInHeaders(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
	}

	public void Write68_Item(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
		int num = p.Length;
		WriteStartElement("AddCoupanDiscountByLoyaltyPoint", "http://www.lumensoft.biz/", null, writePrefixed: false);
		if (num > 0)
		{
			Write12_DiscountCouponsByPoints("objDiscountCoupons", "http://www.lumensoft.biz/", (DiscountCouponsByPoints)p[0], isNullable: false, needType: false);
		}
		WriteEndElement();
	}

	public void Write69_Item(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
	}

	public void Write70_GenerateGiftCardByLoyaltyPoint(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
		int num = p.Length;
		WriteStartElement("GenerateGiftCardByLoyaltyPoint", "http://www.lumensoft.biz/", null, writePrefixed: false);
		if (num > 0)
		{
			GiftCardGenerationService[] array = (GiftCardGenerationService[])p[0];
			if (array != null)
			{
				WriteStartElement("objCards", "http://www.lumensoft.biz/", null, writePrefixed: false);
				for (int i = 0; i < array.Length; i++)
				{
					Write13_GiftCardGenerationService("GiftCardGenerationService", "http://www.lumensoft.biz/", array[i], isNullable: true, needType: false);
				}
				WriteEndElement();
			}
		}
		WriteEndElement();
	}

	public void Write71_Item(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
	}

	public void Write72_SaleGiftCard(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
		int num = p.Length;
		WriteStartElement("SaleGiftCard", "http://www.lumensoft.biz/", null, writePrefixed: false);
		if (num > 0)
		{
			WriteElementStringRaw("CardID", "http://www.lumensoft.biz/", XmlConvert.ToString((int)p[0]));
		}
		if (num > 1)
		{
			WriteElementStringRaw("cardNo", "http://www.lumensoft.biz/", XmlConvert.ToString((int)p[1]));
		}
		if (num > 2)
		{
			WriteElementStringRaw("TopupAmt", "http://www.lumensoft.biz/", XmlConvert.ToString((decimal)p[2]));
		}
		if (num > 3)
		{
			WriteElementStringRaw("cash_amt", "http://www.lumensoft.biz/", XmlConvert.ToString((decimal)p[3]));
		}
		if (num > 4)
		{
			WriteElementStringRaw("Card_amt", "http://www.lumensoft.biz/", XmlConvert.ToString((decimal)p[4]));
		}
		if (num > 5)
		{
			WriteElementStringRaw("shopID", "http://www.lumensoft.biz/", XmlConvert.ToString((int)p[5]));
		}
		if (num > 6)
		{
			WriteElementString("POS_code", "http://www.lumensoft.biz/", (string)p[6]);
		}
		if (num > 7)
		{
			WriteSerializable((DataTable)p[7], "tenderDtl", "http://www.lumensoft.biz/", isNullable: false, wrapped: true);
		}
		if (num > 8)
		{
			WriteElementString("POSCode", "http://www.lumensoft.biz/", (string)p[8]);
		}
		if (num > 9)
		{
			WriteElementStringRaw("ExpDays", "http://www.lumensoft.biz/", XmlConvert.ToString((int)p[9]));
		}
		WriteEndElement();
	}

	public void Write73_SaleGiftCardInHeaders(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
	}

	public void Write74_NextGiftCardNo(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
		int num = p.Length;
		WriteStartElement("NextGiftCardNo", "http://www.lumensoft.biz/", null, writePrefixed: false);
		if (num > 0)
		{
			WriteElementStringRaw("ShopId", "http://www.lumensoft.biz/", XmlConvert.ToString((int)p[0]));
		}
		WriteEndElement();
	}

	public void Write75_NextGiftCardNoInHeaders(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
	}

	public void Write76_CheckCouponStatus(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
		int num = p.Length;
		WriteStartElement("CheckCouponStatus", "http://www.lumensoft.biz/", null, writePrefixed: false);
		if (num > 0)
		{
			WriteElementString("CouponNO", "http://www.lumensoft.biz/", (string)p[0]);
		}
		if (num > 1)
		{
			WriteElementStringRaw("ShopId", "http://www.lumensoft.biz/", XmlConvert.ToString((int)p[1]));
		}
		WriteEndElement();
	}

	public void Write77_CheckCouponStatusInHeaders(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
	}

	public void Write78_InsertPointsRedemption(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
		int num = p.Length;
		WriteStartElement("InsertPointsRedemption", "http://www.lumensoft.biz/", null, writePrefixed: false);
		if (num > 0)
		{
			Write9_PointsRedemption("objPointsRedeemed", "http://www.lumensoft.biz/", (PointsRedemption)p[0], isNullable: false, needType: false);
		}
		WriteEndElement();
	}

	public void Write79_Item(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
	}

	public void Write80_GetDataLogCount(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
		int num = p.Length;
		WriteStartElement("GetDataLogCount", "http://www.lumensoft.biz/", null, writePrefixed: false);
		if (num > 0)
		{
			WriteElementStringRaw("ShopID", "http://www.lumensoft.biz/", XmlConvert.ToString((int)p[0]));
		}
		if (num > 1)
		{
			WriteElementStringRaw("MaxTransferedID", "http://www.lumensoft.biz/", XmlConvert.ToString((long)p[1]));
		}
		if (num > 2)
		{
			WriteElementStringRaw("BatchSize", "http://www.lumensoft.biz/", XmlConvert.ToString((int)p[2]));
		}
		WriteEndElement();
	}

	public void Write81_GetDataLogCountInHeaders(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
	}

	public void Write82_GetTableRecordCount(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
		int num = p.Length;
		WriteStartElement("GetTableRecordCount", "http://www.lumensoft.biz/", null, writePrefixed: false);
		if (num > 0)
		{
			WriteElementString("tableName", "http://www.lumensoft.biz/", (string)p[0]);
		}
		if (num > 1)
		{
			WriteElementStringRaw("ShopID", "http://www.lumensoft.biz/", XmlConvert.ToString((int)p[1]));
		}
		WriteEndElement();
	}

	public void Write83_GetTableRecordCountInHeaders(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
	}

	public void Write84_GetCommaSepratedIds(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
		int num = p.Length;
		WriteStartElement("GetCommaSepratedIds", "http://www.lumensoft.biz/", null, writePrefixed: false);
		if (num > 0)
		{
			WriteElementStringRaw("IMinimumId", "http://www.lumensoft.biz/", XmlConvert.ToString((int)p[0]));
		}
		if (num > 1)
		{
			WriteElementString("TableName", "http://www.lumensoft.biz/", (string)p[1]);
		}
		if (num > 2)
		{
			WriteElementString("ColoumnNAme", "http://www.lumensoft.biz/", (string)p[2]);
		}
		if (num > 3)
		{
			WriteElementStringRaw("INumberOfrecords", "http://www.lumensoft.biz/", XmlConvert.ToString((int)p[3]));
		}
		if (num > 4)
		{
			WriteElementStringRaw("shopID", "http://www.lumensoft.biz/", XmlConvert.ToString((int)p[4]));
		}
		WriteEndElement();
	}

	public void Write85_GetCommaSepratedIdsInHeaders(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
	}

	public void Write86_GetMissingRecords(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
		int num = p.Length;
		WriteStartElement("GetMissingRecords", "http://www.lumensoft.biz/", null, writePrefixed: false);
		if (num > 0)
		{
			WriteElementString("TableName", "http://www.lumensoft.biz/", (string)p[0]);
		}
		if (num > 1)
		{
			WriteElementString("ColoumnNAme", "http://www.lumensoft.biz/", (string)p[1]);
		}
		if (num > 2)
		{
			WriteElementString("Ids", "http://www.lumensoft.biz/", (string)p[2]);
		}
		WriteEndElement();
	}

	public void Write87_GetMissingRecordsInHeaders(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
	}

	public void Write88_IsValidateForMissingRecords(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
		int num = p.Length;
		WriteStartElement("IsValidateForMissingRecords", "http://www.lumensoft.biz/", null, writePrefixed: false);
		if (num > 0)
		{
			WriteElementStringRaw("ShopID", "http://www.lumensoft.biz/", XmlConvert.ToString((int)p[0]));
		}
		if (num > 1)
		{
			WriteElementString("TableNames", "http://www.lumensoft.biz/", (string)p[1]);
		}
		WriteEndElement();
	}

	public void Write89_Item(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
	}

	public void Write90_GetLicenseKey(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
		WriteStartElement("GetLicenseKey", "http://www.lumensoft.biz/", null, writePrefixed: false);
		WriteEndElement();
	}

	public void Write91_GetLicenseKeyInHeaders(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
	}

	public void Write92_GetCompanyInfo(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
		WriteStartElement("GetCompanyInfo", "http://www.lumensoft.biz/", null, writePrefixed: false);
		WriteEndElement();
	}

	public void Write93_GetCompanyInfoInHeaders(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
	}

	public void Write94_GetMaintenanceDate(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
		WriteStartElement("GetMaintenanceDate", "http://www.lumensoft.biz/", null, writePrefixed: false);
		WriteEndElement();
	}

	public void Write95_GetMaintenanceDateInHeaders(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
	}

	public void Write96_GetSubscriptionDate(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
		WriteStartElement("GetSubscriptionDate", "http://www.lumensoft.biz/", null, writePrefixed: false);
		WriteEndElement();
	}

	public void Write97_GetSubscriptionDateInHeaders(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
	}

	public void Write98_GetGiftCardBlnc(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
		int num = p.Length;
		WriteStartElement("GetGiftCardBlnc", "http://www.lumensoft.biz/", null, writePrefixed: false);
		if (num > 0)
		{
			WriteElementStringRaw("GiftCardID", "http://www.lumensoft.biz/", XmlConvert.ToString((int)p[0]));
		}
		WriteEndElement();
	}

	public void Write99_GetGiftCardBlncInHeaders(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
	}

	public void Write100_InsertGiftCardData(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
		int num = p.Length;
		WriteStartElement("InsertGiftCardData", "http://www.lumensoft.biz/", null, writePrefixed: false);
		if (num > 0)
		{
			WriteElementStringRaw("CardID", "http://www.lumensoft.biz/", XmlConvert.ToString((int)p[0]));
		}
		if (num > 1)
		{
			WriteElementStringRaw("CardNo", "http://www.lumensoft.biz/", XmlConvert.ToString((int)p[1]));
		}
		if (num > 2)
		{
			WriteElementStringRaw("Sale_Shop_id", "http://www.lumensoft.biz/", XmlConvert.ToString((int)p[2]));
		}
		if (num > 3)
		{
			WriteElementString("POS_Code", "http://www.lumensoft.biz/", (string)p[3]);
		}
		if (num > 4)
		{
			WriteElementStringRaw("sale_date", "http://www.lumensoft.biz/", XmlSerializationWriter.FromDateTime((DateTime)p[4]));
		}
		if (num > 5)
		{
			WriteElementStringRaw("Topup_amt", "http://www.lumensoft.biz/", XmlConvert.ToString((decimal)p[5]));
		}
		if (num > 6)
		{
			WriteElementStringRaw("Sale_id", "http://www.lumensoft.biz/", XmlConvert.ToString((int)p[6]));
		}
		WriteEndElement();
	}

	public void Write101_InsertGiftCardDataInHeaders(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
	}

	public void Write102_ConfirmWebOrder(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
		int num = p.Length;
		WriteStartElement("ConfirmWebOrder", "http://www.lumensoft.biz/", null, writePrefixed: false);
		if (num > 0)
		{
			WriteElementString("OrderId", "http://www.lumensoft.biz/", (string)p[0]);
		}
		WriteEndElement();
	}

	public void Write103_ConfirmWebOrderInHeaders(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
	}

	public void Write104_Item(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
		int num = p.Length;
		WriteStartElement("InsertGiftCardDataForRedemption", "http://www.lumensoft.biz/", null, writePrefixed: false);
		if (num > 0)
		{
			GftCardList[] array = (GftCardList[])p[0];
			if (array != null)
			{
				WriteStartElement("gftCard", "http://www.lumensoft.biz/", null, writePrefixed: false);
				for (int i = 0; i < array.Length; i++)
				{
					Write14_GftCardList("GftCardList", "http://www.lumensoft.biz/", array[i], isNullable: true, needType: false);
				}
				WriteEndElement();
			}
		}
		if (num > 1)
		{
			WriteElementStringRaw("Sale_Shop_id", "http://www.lumensoft.biz/", XmlConvert.ToString((int)p[1]));
		}
		if (num > 2)
		{
			WriteElementString("POS_Code", "http://www.lumensoft.biz/", (string)p[2]);
		}
		if (num > 3)
		{
			WriteElementStringRaw("sale_date", "http://www.lumensoft.biz/", XmlSerializationWriter.FromDateTime((DateTime)p[3]));
		}
		if (num > 4)
		{
			WriteElementStringRaw("Sale_id", "http://www.lumensoft.biz/", XmlConvert.ToString((int)p[4]));
		}
		WriteEndElement();
	}

	public void Write105_Item(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
	}

	public void Write106_GetCustomerPointsandPin(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
		int num = p.Length;
		WriteStartElement("GetCustomerPointsandPin", "http://www.lumensoft.biz/", null, writePrefixed: false);
		if (num > 0)
		{
			WriteElementString("Mobile", "http://www.lumensoft.biz/", (string)p[0]);
		}
		if (num > 1)
		{
			WriteElementString("Email", "http://www.lumensoft.biz/", (string)p[1]);
		}
		WriteEndElement();
	}

	public void Write107_Item(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
	}

	public void Write108_UpdatePinCode(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
		int num = p.Length;
		WriteStartElement("UpdatePinCode", "http://www.lumensoft.biz/", null, writePrefixed: false);
		if (num > 0)
		{
			WriteElementStringRaw("MemberID", "http://www.lumensoft.biz/", XmlConvert.ToString((int)p[0]));
		}
		if (num > 1)
		{
			WriteElementStringRaw("ShopID", "http://www.lumensoft.biz/", XmlConvert.ToString((int)p[1]));
		}
		if (num > 2)
		{
			WriteElementString("MemberName", "http://www.lumensoft.biz/", (string)p[2]);
		}
		if (num > 3)
		{
			WriteElementString("CustomerCode", "http://www.lumensoft.biz/", (string)p[3]);
		}
		if (num > 4)
		{
			WriteElementString("PinCode", "http://www.lumensoft.biz/", (string)p[4]);
		}
		if (num > 5)
		{
			WriteElementString("ShopName", "http://www.lumensoft.biz/", (string)p[5]);
		}
		if (num > 6)
		{
			WriteElementString("CustomerNumber", "http://www.lumensoft.biz/", (string)p[6]);
		}
		if (num > 7)
		{
			WriteElementStringRaw("IsCallFromChangePinCode", "http://www.lumensoft.biz/", XmlConvert.ToString((bool)p[7]));
		}
		WriteEndElement();
	}

	public void Write109_UpdatePinCodeInHeaders(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
	}

	public void Write110_GetPinCode(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
		int num = p.Length;
		WriteStartElement("GetPinCode", "http://www.lumensoft.biz/", null, writePrefixed: false);
		if (num > 0)
		{
			WriteElementStringRaw("MemberID", "http://www.lumensoft.biz/", XmlConvert.ToString((int)p[0]));
		}
		if (num > 1)
		{
			WriteElementStringRaw("ShopID", "http://www.lumensoft.biz/", XmlConvert.ToString((int)p[1]));
		}
		WriteEndElement();
	}

	public void Write111_GetPinCodeInHeaders(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
	}

	public void Write112_UpdateComment(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
		int num = p.Length;
		WriteStartElement("UpdateComment", "http://www.lumensoft.biz/", null, writePrefixed: false);
		if (num > 0)
		{
			WriteElementStringRaw("MemberID", "http://www.lumensoft.biz/", XmlConvert.ToString((int)p[0]));
		}
		if (num > 1)
		{
			WriteElementStringRaw("ShopID", "http://www.lumensoft.biz/", XmlConvert.ToString((int)p[1]));
		}
		if (num > 2)
		{
			WriteElementString("Comments", "http://www.lumensoft.biz/", (string)p[2]);
		}
		WriteEndElement();
	}

	public void Write113_UpdateCommentInHeaders(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
	}

	public void Write114_QuickDefineTourCompany(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
		int num = p.Length;
		WriteStartElement("QuickDefineTourCompany", "http://www.lumensoft.biz/", null, writePrefixed: false);
		if (num > 0)
		{
			WriteElementStringRaw("ID", "http://www.lumensoft.biz/", XmlConvert.ToString((int)p[0]));
		}
		if (num > 1)
		{
			WriteElementStringRaw("ParentCompany", "http://www.lumensoft.biz/", XmlConvert.ToString((int)p[1]));
		}
		if (num > 2)
		{
			WriteElementString("Code", "http://www.lumensoft.biz/", (string)p[2]);
		}
		if (num > 3)
		{
			WriteElementString("Name", "http://www.lumensoft.biz/", (string)p[3]);
		}
		if (num > 4)
		{
			WriteElementString("ContactPerson", "http://www.lumensoft.biz/", (string)p[4]);
		}
		if (num > 5)
		{
			WriteElementString("License", "http://www.lumensoft.biz/", (string)p[5]);
		}
		if (num > 6)
		{
			WriteElementString("Address", "http://www.lumensoft.biz/", (string)p[6]);
		}
		if (num > 7)
		{
			WriteElementString("BranchCode", "http://www.lumensoft.biz/", (string)p[7]);
		}
		if (num > 8)
		{
			WriteElementString("Email", "http://www.lumensoft.biz/", (string)p[8]);
		}
		if (num > 9)
		{
			WriteElementStringRaw("Commission", "http://www.lumensoft.biz/", XmlConvert.ToString((int)p[9]));
		}
		if (num > 10)
		{
			WriteElementString("Phone", "http://www.lumensoft.biz/", (string)p[10]);
		}
		if (num > 11)
		{
			WriteElementStringRaw("IsHotel", "http://www.lumensoft.biz/", XmlConvert.ToString((bool)p[11]));
		}
		if (num > 12)
		{
			WriteElementStringRaw("EnteredDate", "http://www.lumensoft.biz/", XmlSerializationWriter.FromDateTime((DateTime)p[12]));
		}
		if (num > 13)
		{
			WriteElementStringRaw("EnteredBy", "http://www.lumensoft.biz/", XmlConvert.ToString((int)p[13]));
		}
		WriteEndElement();
	}

	public void Write115_Item(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
	}

	public void Write116_QuickDefineTourLeader(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
		int num = p.Length;
		WriteStartElement("QuickDefineTourLeader", "http://www.lumensoft.biz/", null, writePrefixed: false);
		if (num > 0)
		{
			WriteElementStringRaw("ID", "http://www.lumensoft.biz/", XmlConvert.ToString((int)p[0]));
		}
		if (num > 1)
		{
			WriteElementStringRaw("ParentCompany", "http://www.lumensoft.biz/", XmlConvert.ToString((int)p[1]));
		}
		if (num > 2)
		{
			WriteElementString("Code", "http://www.lumensoft.biz/", (string)p[2]);
		}
		if (num > 3)
		{
			WriteElementString("Name", "http://www.lumensoft.biz/", (string)p[3]);
		}
		if (num > 4)
		{
			WriteElementString("License", "http://www.lumensoft.biz/", (string)p[4]);
		}
		if (num > 5)
		{
			WriteElementString("Address", "http://www.lumensoft.biz/", (string)p[5]);
		}
		if (num > 6)
		{
			WriteElementStringRaw("Commissionid", "http://www.lumensoft.biz/", XmlConvert.ToString((int)p[6]));
		}
		if (num > 7)
		{
			WriteElementString("Phone", "http://www.lumensoft.biz/", (string)p[7]);
		}
		if (num > 8)
		{
			WriteElementStringRaw("IsFreelance", "http://www.lumensoft.biz/", XmlConvert.ToString((bool)p[8]));
		}
		if (num > 9)
		{
			WriteElementStringRaw("EnteredDate", "http://www.lumensoft.biz/", XmlSerializationWriter.FromDateTime((DateTime)p[9]));
		}
		if (num > 10)
		{
			WriteElementStringRaw("EnteredBy", "http://www.lumensoft.biz/", XmlConvert.ToString((int)p[10]));
		}
		if (num > 11)
		{
			WriteElementStringRaw("FreelanceCommissionid", "http://www.lumensoft.biz/", XmlConvert.ToString((int)p[11]));
		}
		if (num > 12)
		{
			WriteElementString("IDNumber", "http://www.lumensoft.biz/", (string)p[12]);
		}
		WriteEndElement();
	}

	public void Write117_QuickDefineTourLeaderInHeaders(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
	}

	public void Write118_HelloWorld(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
		WriteStartElement("HelloWorld", "http://www.lumensoft.biz/", null, writePrefixed: false);
		WriteEndElement();
	}

	public void Write119_HelloWorldInHeaders(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
	}

	public void Write120_GetMaxTransferedID(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
		int num = p.Length;
		WriteStartElement("GetMaxTransferedID", "http://www.lumensoft.biz/", null, writePrefixed: false);
		if (num > 0)
		{
			WriteElementStringRaw("ShopID", "http://www.lumensoft.biz/", XmlConvert.ToString((int)p[0]));
		}
		WriteEndElement();
	}

	public void Write121_GetMaxTransferedIDInHeaders(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
	}

	public void Write122_IsValidForReturn(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
		int num = p.Length;
		WriteStartElement("IsValidForReturn", "http://www.lumensoft.biz/", null, writePrefixed: false);
		if (num > 0)
		{
			WriteElementStringRaw("ProductItemId", "http://www.lumensoft.biz/", XmlConvert.ToString((int)p[0]));
		}
		if (num > 1)
		{
			WriteElementStringRaw("ShopId", "http://www.lumensoft.biz/", XmlConvert.ToString((int)p[1]));
		}
		if (num > 2)
		{
			WriteElementStringRaw("InvoiceForReturn", "http://www.lumensoft.biz/", XmlConvert.ToString((int)p[2]));
		}
		if (num > 3)
		{
			WriteElementStringRaw("InvoiceForUpdate", "http://www.lumensoft.biz/", XmlConvert.ToString((int)p[3]));
		}
		WriteEndElement();
	}

	public void Write123_IsValidForReturnInHeaders(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
	}

	public void Write124_isValidPaymentMode(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
		int num = p.Length;
		WriteStartElement("isValidPaymentMode", "http://www.lumensoft.biz/", null, writePrefixed: false);
		if (num > 0)
		{
			WriteElementStringRaw("invNo", "http://www.lumensoft.biz/", XmlConvert.ToString((int)p[0]));
		}
		if (num > 1)
		{
			WriteElementStringRaw("shop_id", "http://www.lumensoft.biz/", XmlConvert.ToString((int)p[1]));
		}
		WriteEndElement();
	}

	public void Write125_isValidPaymentModeInHeaders(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
	}

	public void Write126_IsValidCustOnReturn(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
		int num = p.Length;
		WriteStartElement("IsValidCustOnReturn", "http://www.lumensoft.biz/", null, writePrefixed: false);
		if (num > 0)
		{
			WriteElementStringRaw("invNo", "http://www.lumensoft.biz/", XmlConvert.ToString((int)p[0]));
		}
		if (num > 1)
		{
			WriteElementStringRaw("Shop_id", "http://www.lumensoft.biz/", XmlConvert.ToString((int)p[1]));
		}
		WriteEndElement();
	}

	public void Write127_IsValidCustOnReturnInHeaders(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
	}

	public void Write128_IsValidInvoiceForReturn(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
		int num = p.Length;
		WriteStartElement("IsValidInvoiceForReturn", "http://www.lumensoft.biz/", null, writePrefixed: false);
		if (num > 0)
		{
			WriteElementStringRaw("ShopId", "http://www.lumensoft.biz/", XmlConvert.ToString((int)p[0]));
		}
		if (num > 1)
		{
			WriteElementStringRaw("InvoiceForReturn", "http://www.lumensoft.biz/", XmlConvert.ToString((int)p[1]));
		}
		WriteEndElement();
	}

	public void Write129_Item(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
	}

	public void Write130_getCustomerAgainstInvoice(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
		int num = p.Length;
		WriteStartElement("getCustomerAgainstInvoice", "http://www.lumensoft.biz/", null, writePrefixed: false);
		if (num > 0)
		{
			WriteElementStringRaw("ShopId", "http://www.lumensoft.biz/", XmlConvert.ToString((int)p[0]));
		}
		if (num > 1)
		{
			WriteElementStringRaw("InvoiceForReturn", "http://www.lumensoft.biz/", XmlConvert.ToString((int)p[1]));
		}
		WriteEndElement();
	}

	public void Write131_Item(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
	}

	public void Write132_IsValidForReturn_WithDiscount(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
		int num = p.Length;
		WriteStartElement("IsValidForReturn_WithDiscount", "http://www.lumensoft.biz/", null, writePrefixed: false);
		if (num > 0)
		{
			WriteElementStringRaw("ProductItemId", "http://www.lumensoft.biz/", XmlConvert.ToString((int)p[0]));
		}
		if (num > 1)
		{
			WriteElementStringRaw("ShopId", "http://www.lumensoft.biz/", XmlConvert.ToString((int)p[1]));
		}
		if (num > 2)
		{
			WriteElementStringRaw("InvoiceForReturn", "http://www.lumensoft.biz/", XmlConvert.ToString((int)p[2]));
		}
		if (num > 3)
		{
			WriteElementStringRaw("InvoiceForUpdate", "http://www.lumensoft.biz/", XmlConvert.ToString((int)p[3]));
		}
		WriteEndElement();
	}

	public void Write133_Item(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
	}

	public void Write134_GetSaleItems_ItemLevel(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
		int num = p.Length;
		WriteStartElement("GetSaleItems_ItemLevel", "http://www.lumensoft.biz/", null, writePrefixed: false);
		if (num > 0)
		{
			WriteElementStringRaw("intShopID", "http://www.lumensoft.biz/", XmlConvert.ToString((int)p[0]));
		}
		if (num > 1)
		{
			WriteElementStringRaw("intSaleID", "http://www.lumensoft.biz/", XmlConvert.ToString((int)p[1]));
		}
		if (num > 2)
		{
			WriteElementStringRaw("PriceIncludeVat", "http://www.lumensoft.biz/", XmlConvert.ToString((bool)p[2]));
		}
		if (num > 3)
		{
			WriteElementStringRaw("TagedPrice", "http://www.lumensoft.biz/", XmlConvert.ToString((bool)p[3]));
		}
		if (num > 4)
		{
			WriteElementStringRaw("ProductItemID", "http://www.lumensoft.biz/", XmlConvert.ToString((int)p[4]));
		}
		WriteEndElement();
	}

	public void Write135_Item(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
	}

	public void Write136_GetServiceVersionHO(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
		WriteStartElement("GetServiceVersionHO", "http://www.lumensoft.biz/", null, writePrefixed: false);
		WriteEndElement();
	}

	public void Write137_GetServiceVersionHOInHeaders(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
	}

	public void Write138_TransferDataLog(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
		int num = p.Length;
		WriteStartElement("TransferDataLog", "http://www.lumensoft.biz/", null, writePrefixed: false);
		if (num > 0)
		{
			DataLog[] array = (DataLog[])p[0];
			if (array != null)
			{
				WriteStartElement("DataLogList", "http://www.lumensoft.biz/", null, writePrefixed: false);
				for (int i = 0; i < array.Length; i++)
				{
					Write15_DataLog("DataLog", "http://www.lumensoft.biz/", array[i], isNullable: true, needType: false);
				}
				WriteEndElement();
			}
		}
		WriteEndElement();
	}

	public void Write139_TransferDataLogInHeaders(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
	}

	public void Write140_FetchDataLog(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
		int num = p.Length;
		WriteStartElement("FetchDataLog", "http://www.lumensoft.biz/", null, writePrefixed: false);
		if (num > 0)
		{
			WriteElementStringRaw("ShopID", "http://www.lumensoft.biz/", XmlConvert.ToString((int)p[0]));
		}
		if (num > 1)
		{
			WriteElementStringRaw("MaxTransferedID", "http://www.lumensoft.biz/", XmlConvert.ToString((long)p[1]));
		}
		WriteEndElement();
	}

	public void Write141_FetchDataLogInHeaders(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
	}

	public void Write142_WithBatchSize(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
		int num = p.Length;
		WriteStartElement("WithBatchSize", "http://www.lumensoft.biz/", null, writePrefixed: false);
		if (num > 0)
		{
			WriteElementStringRaw("ShopID", "http://www.lumensoft.biz/", XmlConvert.ToString((int)p[0]));
		}
		if (num > 1)
		{
			WriteElementStringRaw("MaxTransferedID", "http://www.lumensoft.biz/", XmlConvert.ToString((long)p[1]));
		}
		if (num > 2)
		{
			WriteElementStringRaw("BatchSize", "http://www.lumensoft.biz/", XmlConvert.ToString((int)p[2]));
		}
		WriteEndElement();
	}

	public void Write143_WithBatchSizeInHeaders(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
	}

	public void Write144_SearchSKUWise(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
		int num = p.Length;
		WriteStartElement("SearchSKUWise", "http://www.lumensoft.biz/", null, writePrefixed: false);
		if (num > 0)
		{
			WriteElementStringRaw("lngProductItemId", "http://www.lumensoft.biz/", XmlConvert.ToString((long)p[0]));
		}
		if (num > 1)
		{
			WriteElementString("strAllowedShopIds", "http://www.lumensoft.biz/", (string)p[1]);
		}
		WriteEndElement();
	}

	public void Write145_SearchSKUWiseInHeaders(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
	}

	public void Write146_SearchByProduct(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
		int num = p.Length;
		WriteStartElement("SearchByProduct", "http://www.lumensoft.biz/", null, writePrefixed: false);
		if (num > 0)
		{
			WriteElementStringRaw("lngProductItemId", "http://www.lumensoft.biz/", XmlConvert.ToString((long)p[0]));
		}
		if (num > 1)
		{
			WriteElementString("strAllowedShopIds", "http://www.lumensoft.biz/", (string)p[1]);
		}
		if (num > 2)
		{
			WriteElementStringRaw("ProductId", "http://www.lumensoft.biz/", XmlConvert.ToString((int)p[2]));
		}
		WriteEndElement();
	}

	public void Write147_SearchByProductInHeaders(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
	}

	public void Write148_GetCustomerPoints(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
		int num = p.Length;
		WriteStartElement("GetCustomerPoints", "http://www.lumensoft.biz/", null, writePrefixed: false);
		if (num > 0)
		{
			WriteElementString("strQuery", "http://www.lumensoft.biz/", (string)p[0]);
		}
		WriteEndElement();
	}

	public void Write149_GetCustomerPointsInHeaders(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
	}

	public void Write150_WithPointValue(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
		int num = p.Length;
		WriteStartElement("WithPointValue", "http://www.lumensoft.biz/", null, writePrefixed: false);
		if (num > 0)
		{
			WriteElementStringRaw("MemberId", "http://www.lumensoft.biz/", XmlConvert.ToString((int)p[0]));
		}
		if (num > 1)
		{
			WriteElementStringRaw("MemberShopId", "http://www.lumensoft.biz/", XmlConvert.ToString((int)p[1]));
		}
		WriteEndElement();
	}

	public void Write151_WithPointValueInHeaders(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
	}

	public void Write152_getDenomination(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
		int num = p.Length;
		if (num > 0)
		{
			Write17_MESSAGE_REQUEST("MESSAGE_REQUEST", "http://xml.netbeans.org/schema/DenominationRequest", (MESSAGE_REQUEST)p[0], isNullable: false, needType: false);
		}
	}

	public void Write153_getDenominationInHeaders(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
	}

	public void Write154_getServiceProvider(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
		int num = p.Length;
		if (num > 0)
		{
			Write21_MESSAGE_REQUEST1("MESSAGE_REQUEST", "http://xml.netbeans.org/schema/ServiceProviderRequest", (MESSAGE_REQUEST1)p[0], isNullable: false, needType: false);
		}
	}

	public void Write155_getServiceProviderInHeaders(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
	}

	public void Write156_buyVoucher(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
		int num = p.Length;
		if (num > 0)
		{
			Write25_MESSAGE_REQUEST2("MESSAGE_REQUEST", "http://xml.netbeans.org/schema/BuyRequest", (MESSAGE_REQUEST2)p[0], isNullable: false, needType: false);
		}
	}

	public void Write157_buyVoucherInHeaders(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
	}

	public void Write158_authenticate(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
		int num = p.Length;
		if (num > 0)
		{
			Write29_MESSAGE_REQUEST3("MESSAGE_REQUEST", "http://api.oneloadpk.com/schema/AuthenticationRequest", (MESSAGE_REQUEST3)p[0], isNullable: false, needType: false);
		}
	}

	public void Write159_authenticateInHeaders(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
	}

	public void Write160_getBalance(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
		int num = p.Length;
		if (num > 0)
		{
			Write31_MESSAGE_REQUEST4("MESSAGE_REQUEST", "http://api.oneloadpk.com/schema/BalanceRequest", (MESSAGE_REQUEST4)p[0], isNullable: false, needType: false);
		}
	}

	public void Write161_getBalanceInHeaders(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
	}

	public void Write162_getDenomination(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
		int num = p.Length;
		if (num > 0)
		{
			Write36_MESSAGE_REQUEST("MESSAGE_REQUEST", "http://xml.netbeans.org/schema/DenominationRequest", (MESSAGE_REQUEST)p[0], isNullable: false, needType: false);
		}
	}

	public void Write163_getDenominationInHeaders(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
	}

	public void Write164_getServiceProvider(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
		int num = p.Length;
		if (num > 0)
		{
			Write40_MESSAGE_REQUEST1("MESSAGE_REQUEST", "http://xml.netbeans.org/schema/ServiceProviderRequest", (MESSAGE_REQUEST1)p[0], isNullable: false, needType: false);
		}
	}

	public void Write165_getServiceProviderInHeaders(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
	}

	public void Write166_buyVoucher(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
		int num = p.Length;
		if (num > 0)
		{
			Write44_MESSAGE_REQUEST2("MESSAGE_REQUEST", "http://xml.netbeans.org/schema/BuyRequest", (MESSAGE_REQUEST2)p[0], isNullable: false, needType: false);
		}
	}

	public void Write167_buyVoucherInHeaders(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
	}

	public void Write168_authenticate(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
		int num = p.Length;
		if (num > 0)
		{
			Write48_MESSAGE_REQUEST3("MESSAGE_REQUEST", "http://api.oneloadpk.com/schema/AuthenticationRequest", (MESSAGE_REQUEST3)p[0], isNullable: false, needType: false);
		}
	}

	public void Write169_authenticateInHeaders(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
	}

	public void Write170_getBalance(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
		int num = p.Length;
		if (num > 0)
		{
			Write50_MESSAGE_REQUEST4("MESSAGE_REQUEST", "http://api.oneloadpk.com/schema/BalanceRequest", (MESSAGE_REQUEST4)p[0], isNullable: false, needType: false);
		}
	}

	public void Write171_getBalanceInHeaders(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
	}

	public void Write172_CandelaReleaseInfo(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
		int num = p.Length;
		WriteStartElement("CandelaReleaseInfo", "http://tempuri.org/", null, writePrefixed: false);
		if (num > 0)
		{
			WriteNullableStringLiteral("ReleaseNo", "http://tempuri.org/", (string)p[0]);
		}
		WriteEndElement();
	}

	public void Write173_CandelaReleaseInfoInHeaders(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
	}

	public void Write174_getCompanyName(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
		int num = p.Length;
		WriteStartElement("getCompanyName", "http://tempuri.org/", null, writePrefixed: false);
		if (num > 0)
		{
			WriteNullableStringLiteral("CompanyName", "http://tempuri.org/", (string)p[0]);
		}
		WriteEndElement();
	}

	public void Write175_getCompanyNameInHeaders(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
	}

	public void Write176_GetData(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
		int num = p.Length;
		WriteStartElement("GetData", "http://tempuri.org/", null, writePrefixed: false);
		if (num > 0 && (num <= 1 || (bool)p[1]))
		{
			WriteElementStringRaw("value", "http://tempuri.org/", XmlConvert.ToString((int)p[0]));
		}
		WriteEndElement();
	}

	public void Write177_GetDataInHeaders(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
	}

	public void Write178_GetDataUsingDataContract(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
		int num = p.Length;
		WriteStartElement("GetDataUsingDataContract", "http://tempuri.org/", null, writePrefixed: false);
		if (num > 0)
		{
			Write6_CompositeType("composite", "http://tempuri.org/", (CompositeType)p[0], isNullable: true, needType: false);
		}
		WriteEndElement();
	}

	public void Write179_Item(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
	}

	public void Write180_EstablishDBConnection(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
		WriteStartElement("EstablishDBConnection", "http://tempuri.org/", null, writePrefixed: false);
		WriteEndElement();
	}

	public void Write181_EstablishDBConnectionInHeaders(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
	}

	public void Write182_getKeyData_old(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
		int num = p.Length;
		WriteStartElement("getKeyData_old", "http://tempuri.org/", null, writePrefixed: false);
		if (num > 0)
		{
			WriteNullableStringLiteral("ProductKey", "http://tempuri.org/", (string)p[0]);
		}
		WriteEndElement();
	}

	public void Write183_getKeyData_oldInHeaders(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
	}

	public void Write184_getKeyData(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
		int num = p.Length;
		WriteStartElement("getKeyData", "http://tempuri.org/", null, writePrefixed: false);
		if (num > 0)
		{
			WriteNullableStringLiteral("ProductKey", "http://tempuri.org/", (string)p[0]);
		}
		WriteEndElement();
	}

	public void Write185_getKeyDataInHeaders(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
	}

	public void Write186_getKeyData_List(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
		int num = p.Length;
		WriteStartElement("getKeyData_List", "http://tempuri.org/", null, writePrefixed: false);
		if (num > 0)
		{
			WriteNullableStringLiteral("ProductKey", "http://tempuri.org/", (string)p[0]);
		}
		WriteEndElement();
	}

	public void Write187_getKeyData_ListInHeaders(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
	}

	public void Write188_ActivateAndRegisterKey(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
		int num = p.Length;
		WriteStartElement("ActivateAndRegisterKey", "http://tempuri.org/", null, writePrefixed: false);
		if (num > 0)
		{
			WriteElementString("ProductKey", "http://tempuri.org/", (string)p[0]);
		}
		if (num > 1)
		{
			WriteElementString("FingerPrints", "http://tempuri.org/", (string)p[1]);
		}
		if (num > 2)
		{
			WriteElementString("FingerPrintsSent", "http://tempuri.org/", (string)p[2]);
		}
		WriteEndElement();
	}

	public void Write189_Item(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
	}

	public void Write190_RegisterKey(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
		int num = p.Length;
		WriteStartElement("RegisterKey", "http://tempuri.org/", null, writePrefixed: false);
		if (num > 0)
		{
			WriteElementString("ProductKey", "http://tempuri.org/", (string)p[0]);
		}
		if (num > 1)
		{
			WriteElementString("FingerPrints", "http://tempuri.org/", (string)p[1]);
		}
		WriteEndElement();
	}

	public void Write191_RegisterKeyInHeaders(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
	}

	public void Write192_ActivateKey(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
		int num = p.Length;
		WriteStartElement("ActivateKey", "http://tempuri.org/", null, writePrefixed: false);
		if (num > 0)
		{
			WriteElementString("ProductKey", "http://tempuri.org/", (string)p[0]);
		}
		WriteEndElement();
	}

	public void Write193_ActivateKeyInHeaders(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
	}

	public void Write194_ExpiryDateUpdation(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
		int num = p.Length;
		WriteStartElement("ExpiryDateUpdation", "http://tempuri.org/", null, writePrefixed: false);
		if (num > 0)
		{
			WriteNullableStringLiteral("ProductKey", "http://tempuri.org/", (string)p[0]);
		}
		WriteEndElement();
	}

	public void Write195_ExpiryDateUpdationInHeaders(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
	}

	public void Write196_ReleaseUpdate(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
		int num = p.Length;
		WriteStartElement("ReleaseUpdate", "http://tempuri.org/", null, writePrefixed: false);
		if (num > 0)
		{
			WriteElementString("releaseUpdate", "http://tempuri.org/", (string)p[0]);
		}
		if (num > 1)
		{
			WriteElementString("releaseDate", "http://tempuri.org/", (string)p[1]);
		}
		if (num > 2)
		{
			WriteElementString("productKey", "http://tempuri.org/", (string)p[2]);
		}
		if (num > 3)
		{
			WriteElementString("TotalPOS", "http://tempuri.org/", (string)p[3]);
		}
		if (num > 4)
		{
			WriteElementString("TotalShops", "http://tempuri.org/", (string)p[4]);
		}
		if (num > 5)
		{
			WriteElementString("TotalReplshops", "http://tempuri.org/", (string)p[5]);
		}
		WriteEndElement();
	}

	public void Write197_ReleaseUpdateInHeaders(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
	}

	public void Write198_UpdateLicenseInfoInCandela(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
		int num = p.Length;
		WriteStartElement("UpdateLicenseInfoInCandela", "http://tempuri.org/", null, writePrefixed: false);
		if (num > 0)
		{
			WriteNullableStringLiteral("productKey", "http://tempuri.org/", (string)p[0]);
		}
		if (num > 1)
		{
			WriteNullableStringLiteral("fingerPrints", "http://tempuri.org/", (string)p[1]);
		}
		if (num > 2)
		{
			WriteNullableStringLiteral("fingerprintsent", "http://tempuri.org/", (string)p[2]);
		}
		WriteEndElement();
	}

	public void Write199_Item(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
	}

	public void Write200_CandelaReleases(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
		int num = p.Length;
		WriteStartElement("CandelaReleases", "http://tempuri.org/", null, writePrefixed: false);
		if (num > 0)
		{
			WriteNullableStringLiteral("str", "http://tempuri.org/", (string)p[0]);
		}
		WriteEndElement();
	}

	public void Write201_CandelaReleasesInHeaders(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
	}

	private void Write6_CompositeType(string n, string ns, CompositeType o, bool isNullable, bool needType)
	{
		if (o == null)
		{
			if (isNullable)
			{
				WriteNullTagLiteral(n, ns);
			}
			return;
		}
		if (!needType)
		{
			Type type = o.GetType();
			if (!(type == typeof(CompositeType)))
			{
				throw CreateUnknownTypeException(o);
			}
		}
		WriteStartElement(n, ns, o, writePrefixed: false, null);
		if (needType)
		{
			WriteXsiType("CompositeType", "http://schemas.datacontract.org/2004/07/ActivationWebService");
		}
		if (o.BoolValueSpecified)
		{
			WriteElementStringRaw("BoolValue", "http://schemas.datacontract.org/2004/07/ActivationWebService", XmlConvert.ToString(o.BoolValue));
		}
		WriteNullableStringLiteral("StringValue", "http://schemas.datacontract.org/2004/07/ActivationWebService", o.StringValue);
		WriteEndElement(o);
	}

	private void Write50_MESSAGE_REQUEST4(string n, string ns, MESSAGE_REQUEST4 o, bool isNullable, bool needType)
	{
		if (o == null)
		{
			if (isNullable)
			{
				WriteNullTagLiteral(n, ns);
			}
			return;
		}
		if (!needType)
		{
			Type type = o.GetType();
			if (!(type == typeof(MESSAGE_REQUEST4)))
			{
				throw CreateUnknownTypeException(o);
			}
		}
		WriteStartElement(n, ns, o, writePrefixed: false, null);
		if (needType)
		{
			WriteXsiType(null, "http://api.oneloadpk.com/schema/BalanceRequest");
		}
		WriteElementString("USER_NAME", "http://api.oneloadpk.com/schema/BalanceRequest", o.USER_NAME);
		WriteElementString("PASSWORD", "http://api.oneloadpk.com/schema/BalanceRequest", o.PASSWORD);
		WriteElementString("SOURCE_ID", "http://api.oneloadpk.com/schema/BalanceRequest", o.SOURCE_ID);
		WriteEndElement(o);
	}

	private void Write48_MESSAGE_REQUEST3(string n, string ns, MESSAGE_REQUEST3 o, bool isNullable, bool needType)
	{
		if (o == null)
		{
			if (isNullable)
			{
				WriteNullTagLiteral(n, ns);
			}
			return;
		}
		if (!needType)
		{
			Type type = o.GetType();
			if (!(type == typeof(MESSAGE_REQUEST3)))
			{
				throw CreateUnknownTypeException(o);
			}
		}
		WriteStartElement(n, ns, o, writePrefixed: false, null);
		if (needType)
		{
			WriteXsiType(null, "http://api.oneloadpk.com/schema/AuthenticationRequest");
		}
		WriteElementString("USER_NAME", "http://api.oneloadpk.com/schema/AuthenticationRequest", o.USER_NAME);
		WriteElementString("PASSWORD", "http://api.oneloadpk.com/schema/AuthenticationRequest", o.PASSWORD);
		WriteElementString("SOURCE_ID", "http://api.oneloadpk.com/schema/AuthenticationRequest", o.SOURCE_ID);
		WriteEndElement(o);
	}

	private void Write44_MESSAGE_REQUEST2(string n, string ns, MESSAGE_REQUEST2 o, bool isNullable, bool needType)
	{
		if (o == null)
		{
			if (isNullable)
			{
				WriteNullTagLiteral(n, ns);
			}
			return;
		}
		if (!needType)
		{
			Type type = o.GetType();
			if (!(type == typeof(MESSAGE_REQUEST2)))
			{
				throw CreateUnknownTypeException(o);
			}
		}
		WriteStartElement(n, ns, o, writePrefixed: false, null);
		if (needType)
		{
			WriteXsiType(null, "http://xml.netbeans.org/schema/BuyRequest");
		}
		WriteElementString("USER_NAME", "http://xml.netbeans.org/schema/BuyRequest", o.USER_NAME);
		WriteElementString("PASSWORD", "http://xml.netbeans.org/schema/BuyRequest", o.PASSWORD);
		WriteElementString("SOURCE_ID", "http://xml.netbeans.org/schema/BuyRequest", o.SOURCE_ID);
		WriteElementString("COMPANY_SHORT_NAME", "http://xml.netbeans.org/schema/BuyRequest", o.COMPANY_SHORT_NAME);
		WriteElementStringRaw("AMOUNT", "http://xml.netbeans.org/schema/BuyRequest", XmlConvert.ToString(o.AMOUNT));
		WriteElementString("BRANCH_ID", "http://xml.netbeans.org/schema/BuyRequest", o.BRANCH_ID);
		WriteElementString("TRANSACTION_REF", "http://xml.netbeans.org/schema/BuyRequest", o.TRANSACTION_REF);
		WriteElementStringRaw("TRANSACTION_DATE", "http://xml.netbeans.org/schema/BuyRequest", XmlSerializationWriter.FromDateTime(o.TRANSACTION_DATE));
		WriteEndElement(o);
	}

	private void Write40_MESSAGE_REQUEST1(string n, string ns, MESSAGE_REQUEST1 o, bool isNullable, bool needType)
	{
		if (o == null)
		{
			if (isNullable)
			{
				WriteNullTagLiteral(n, ns);
			}
			return;
		}
		if (!needType)
		{
			Type type = o.GetType();
			if (!(type == typeof(MESSAGE_REQUEST1)))
			{
				throw CreateUnknownTypeException(o);
			}
		}
		WriteStartElement(n, ns, o, writePrefixed: false, null);
		if (needType)
		{
			WriteXsiType(null, "http://xml.netbeans.org/schema/ServiceProviderRequest");
		}
		WriteElementString("SOURCE_ID", "http://xml.netbeans.org/schema/ServiceProviderRequest", o.SOURCE_ID);
		WriteEndElement(o);
	}

	private void Write36_MESSAGE_REQUEST(string n, string ns, MESSAGE_REQUEST o, bool isNullable, bool needType)
	{
		if (o == null)
		{
			if (isNullable)
			{
				WriteNullTagLiteral(n, ns);
			}
			return;
		}
		if (!needType)
		{
			Type type = o.GetType();
			if (!(type == typeof(MESSAGE_REQUEST)))
			{
				throw CreateUnknownTypeException(o);
			}
		}
		WriteStartElement(n, ns, o, writePrefixed: false, null);
		if (needType)
		{
			WriteXsiType(null, "http://xml.netbeans.org/schema/DenominationRequest");
		}
		WriteElementString("SOURCE_ID", "http://xml.netbeans.org/schema/DenominationRequest", o.SOURCE_ID);
		WriteElementString("COMPANY_SHORT_NAME", "http://xml.netbeans.org/schema/DenominationRequest", o.COMPANY_SHORT_NAME);
		WriteEndElement(o);
	}

	private void Write31_MESSAGE_REQUEST4(string n, string ns, MESSAGE_REQUEST4 o, bool isNullable, bool needType)
	{
		if (o == null)
		{
			if (isNullable)
			{
				WriteNullTagLiteral(n, ns);
			}
			return;
		}
		if (!needType)
		{
			Type type = o.GetType();
			if (!(type == typeof(MESSAGE_REQUEST4)))
			{
				throw CreateUnknownTypeException(o);
			}
		}
		WriteStartElement(n, ns, o, writePrefixed: false, null);
		if (needType)
		{
			WriteXsiType(null, "http://api.oneloadpk.com/schema/BalanceRequest");
		}
		WriteElementString("USER_NAME", "http://api.oneloadpk.com/schema/BalanceRequest", o.USER_NAME);
		WriteElementString("PASSWORD", "http://api.oneloadpk.com/schema/BalanceRequest", o.PASSWORD);
		WriteElementString("SOURCE_ID", "http://api.oneloadpk.com/schema/BalanceRequest", o.SOURCE_ID);
		WriteEndElement(o);
	}

	private void Write29_MESSAGE_REQUEST3(string n, string ns, MESSAGE_REQUEST3 o, bool isNullable, bool needType)
	{
		if (o == null)
		{
			if (isNullable)
			{
				WriteNullTagLiteral(n, ns);
			}
			return;
		}
		if (!needType)
		{
			Type type = o.GetType();
			if (!(type == typeof(MESSAGE_REQUEST3)))
			{
				throw CreateUnknownTypeException(o);
			}
		}
		WriteStartElement(n, ns, o, writePrefixed: false, null);
		if (needType)
		{
			WriteXsiType(null, "http://api.oneloadpk.com/schema/AuthenticationRequest");
		}
		WriteElementString("USER_NAME", "http://api.oneloadpk.com/schema/AuthenticationRequest", o.USER_NAME);
		WriteElementString("PASSWORD", "http://api.oneloadpk.com/schema/AuthenticationRequest", o.PASSWORD);
		WriteElementString("SOURCE_ID", "http://api.oneloadpk.com/schema/AuthenticationRequest", o.SOURCE_ID);
		WriteEndElement(o);
	}

	private void Write25_MESSAGE_REQUEST2(string n, string ns, MESSAGE_REQUEST2 o, bool isNullable, bool needType)
	{
		if (o == null)
		{
			if (isNullable)
			{
				WriteNullTagLiteral(n, ns);
			}
			return;
		}
		if (!needType)
		{
			Type type = o.GetType();
			if (!(type == typeof(MESSAGE_REQUEST2)))
			{
				throw CreateUnknownTypeException(o);
			}
		}
		WriteStartElement(n, ns, o, writePrefixed: false, null);
		if (needType)
		{
			WriteXsiType(null, "http://xml.netbeans.org/schema/BuyRequest");
		}
		WriteElementString("USER_NAME", "http://xml.netbeans.org/schema/BuyRequest", o.USER_NAME);
		WriteElementString("PASSWORD", "http://xml.netbeans.org/schema/BuyRequest", o.PASSWORD);
		WriteElementString("SOURCE_ID", "http://xml.netbeans.org/schema/BuyRequest", o.SOURCE_ID);
		WriteElementString("COMPANY_SHORT_NAME", "http://xml.netbeans.org/schema/BuyRequest", o.COMPANY_SHORT_NAME);
		WriteElementStringRaw("AMOUNT", "http://xml.netbeans.org/schema/BuyRequest", XmlConvert.ToString(o.AMOUNT));
		WriteElementString("BRANCH_ID", "http://xml.netbeans.org/schema/BuyRequest", o.BRANCH_ID);
		WriteElementString("TRANSACTION_REF", "http://xml.netbeans.org/schema/BuyRequest", o.TRANSACTION_REF);
		WriteElementStringRaw("TRANSACTION_DATE", "http://xml.netbeans.org/schema/BuyRequest", XmlSerializationWriter.FromDateTime(o.TRANSACTION_DATE));
		WriteEndElement(o);
	}

	private void Write21_MESSAGE_REQUEST1(string n, string ns, MESSAGE_REQUEST1 o, bool isNullable, bool needType)
	{
		if (o == null)
		{
			if (isNullable)
			{
				WriteNullTagLiteral(n, ns);
			}
			return;
		}
		if (!needType)
		{
			Type type = o.GetType();
			if (!(type == typeof(MESSAGE_REQUEST1)))
			{
				throw CreateUnknownTypeException(o);
			}
		}
		WriteStartElement(n, ns, o, writePrefixed: false, null);
		if (needType)
		{
			WriteXsiType(null, "http://xml.netbeans.org/schema/ServiceProviderRequest");
		}
		WriteElementString("SOURCE_ID", "http://xml.netbeans.org/schema/ServiceProviderRequest", o.SOURCE_ID);
		WriteEndElement(o);
	}

	private void Write17_MESSAGE_REQUEST(string n, string ns, MESSAGE_REQUEST o, bool isNullable, bool needType)
	{
		if (o == null)
		{
			if (isNullable)
			{
				WriteNullTagLiteral(n, ns);
			}
			return;
		}
		if (!needType)
		{
			Type type = o.GetType();
			if (!(type == typeof(MESSAGE_REQUEST)))
			{
				throw CreateUnknownTypeException(o);
			}
		}
		WriteStartElement(n, ns, o, writePrefixed: false, null);
		if (needType)
		{
			WriteXsiType(null, "http://xml.netbeans.org/schema/DenominationRequest");
		}
		WriteElementString("SOURCE_ID", "http://xml.netbeans.org/schema/DenominationRequest", o.SOURCE_ID);
		WriteElementString("COMPANY_SHORT_NAME", "http://xml.netbeans.org/schema/DenominationRequest", o.COMPANY_SHORT_NAME);
		WriteEndElement(o);
	}

	private void Write15_DataLog(string n, string ns, DataLog o, bool isNullable, bool needType)
	{
		if (o == null)
		{
			if (isNullable)
			{
				WriteNullTagLiteral(n, ns);
			}
			return;
		}
		if (!needType)
		{
			Type type = o.GetType();
			if (!(type == typeof(DataLog)))
			{
				throw CreateUnknownTypeException(o);
			}
		}
		WriteStartElement(n, ns, o, writePrefixed: false, null);
		if (needType)
		{
			WriteXsiType("DataLog", "http://www.lumensoft.biz/");
		}
		WriteElementStringRaw("TotalToReceive", "http://www.lumensoft.biz/", XmlConvert.ToString(o.TotalToReceive));
		WriteElementStringRaw("ShopID", "http://www.lumensoft.biz/", XmlConvert.ToString(o.ShopID));
		WriteElementStringRaw("Status", "http://www.lumensoft.biz/", XmlConvert.ToString(o.Status));
		WriteElementStringRaw("UserID", "http://www.lumensoft.biz/", XmlConvert.ToString(o.UserID));
		WriteElementString("ShopIDs", "http://www.lumensoft.biz/", o.ShopIDs);
		WriteElementString("SqlStatement", "http://www.lumensoft.biz/", o.SqlStatement);
		WriteElementString("TableName", "http://www.lumensoft.biz/", o.TableName);
		WriteElementString("SqlType", "http://www.lumensoft.biz/", o.SqlType);
		WriteElementStringRaw("TimeStamp", "http://www.lumensoft.biz/", XmlSerializationWriter.FromDateTime(o.TimeStamp));
		WriteElementStringRaw("ExecutionSequence", "http://www.lumensoft.biz/", XmlConvert.ToString(o.ExecutionSequence));
		WriteElementStringRaw("ID", "http://www.lumensoft.biz/", XmlConvert.ToString(o.ID));
		WriteEndElement(o);
	}

	private void Write14_GftCardList(string n, string ns, GftCardList o, bool isNullable, bool needType)
	{
		if (o == null)
		{
			if (isNullable)
			{
				WriteNullTagLiteral(n, ns);
			}
			return;
		}
		if (!needType)
		{
			Type type = o.GetType();
			if (!(type == typeof(GftCardList)))
			{
				throw CreateUnknownTypeException(o);
			}
		}
		WriteStartElement(n, ns, o, writePrefixed: false, null);
		if (needType)
		{
			WriteXsiType("GftCardList", "http://www.lumensoft.biz/");
		}
		WriteElementStringRaw("gftCardAmt", "http://www.lumensoft.biz/", XmlConvert.ToString(o.gftCardAmt));
		WriteElementStringRaw("gftCardID", "http://www.lumensoft.biz/", XmlConvert.ToString(o.gftCardID));
		WriteElementStringRaw("GftCardNo", "http://www.lumensoft.biz/", XmlConvert.ToString(o.GftCardNo));
		WriteEndElement(o);
	}

	private void Write9_PointsRedemption(string n, string ns, PointsRedemption o, bool isNullable, bool needType)
	{
		if (o == null)
		{
			if (isNullable)
			{
				WriteNullTagLiteral(n, ns);
			}
			return;
		}
		if (!needType)
		{
			Type type = o.GetType();
			if (!(type == typeof(PointsRedemption)))
			{
				throw CreateUnknownTypeException(o);
			}
		}
		WriteStartElement(n, ns, o, writePrefixed: false, null);
		if (needType)
		{
			WriteXsiType("PointsRedemption", "http://www.lumensoft.biz/");
		}
		WriteElementStringRaw("_RedemptionDateTime", "http://www.lumensoft.biz/", XmlSerializationWriter.FromDateTime(o._RedemptionDateTime));
		WriteElementStringRaw("AvailablePoints", "http://www.lumensoft.biz/", XmlConvert.ToString(o.AvailablePoints));
		WriteElementStringRaw("AvailableValue", "http://www.lumensoft.biz/", XmlConvert.ToString(o.AvailableValue));
		WriteElementStringRaw("RedeemedPoints", "http://www.lumensoft.biz/", XmlConvert.ToString(o.RedeemedPoints));
		WriteElementStringRaw("RedeemedValue", "http://www.lumensoft.biz/", XmlConvert.ToString(o.RedeemedValue));
		WriteElementStringRaw("Member_Id", "http://www.lumensoft.biz/", XmlConvert.ToString(o.Member_Id));
		WriteElementStringRaw("Shop_Id", "http://www.lumensoft.biz/", XmlConvert.ToString(o.Shop_Id));
		WriteElementStringRaw("Member_Shop_Id", "http://www.lumensoft.biz/", XmlConvert.ToString(o.Member_Shop_Id));
		WriteElementStringRaw("One_Point_Value", "http://www.lumensoft.biz/", XmlConvert.ToString(o.One_Point_Value));
		WriteElementStringRaw("Sale_Id", "http://www.lumensoft.biz/", XmlConvert.ToString(o.Sale_Id));
		WriteElementStringRaw("RedemptionDateTime", "http://www.lumensoft.biz/", XmlSerializationWriter.FromDateTime(o.RedemptionDateTime));
		WriteElementString("OrderId", "http://www.lumensoft.biz/", o.OrderId);
		WriteElementStringRaw("IsFinjaCustomer", "http://www.lumensoft.biz/", XmlConvert.ToString(o.IsFinjaCustomer));
		WriteEndElement(o);
	}

	private void Write13_GiftCardGenerationService(string n, string ns, GiftCardGenerationService o, bool isNullable, bool needType)
	{
		if (o == null)
		{
			if (isNullable)
			{
				WriteNullTagLiteral(n, ns);
			}
			return;
		}
		if (!needType)
		{
			Type type = o.GetType();
			if (!(type == typeof(GiftCardGenerationService)))
			{
				throw CreateUnknownTypeException(o);
			}
		}
		WriteStartElement(n, ns, o, writePrefixed: false, null);
		if (needType)
		{
			WriteXsiType("GiftCardGenerationService", "http://www.lumensoft.biz/");
		}
		Write10_ActivityLog("ActivityLog", "http://www.lumensoft.biz/", o.ActivityLog, isNullable: false, needType: false);
		WriteElementString("MemberName", "http://www.lumensoft.biz/", o.MemberName);
		WriteElementString("PhoneMobile", "http://www.lumensoft.biz/", o.PhoneMobile);
		WriteElementStringRaw("CardNo", "http://www.lumensoft.biz/", XmlConvert.ToString(o.CardNo));
		WriteElementString("Alternate_Card_No", "http://www.lumensoft.biz/", o.Alternate_Card_No);
		WriteElementStringRaw("Batch_No", "http://www.lumensoft.biz/", XmlConvert.ToString(o.Batch_No));
		WriteElementString("Shop_Id", "http://www.lumensoft.biz/", o.Shop_Id);
		WriteElementString("Curr_Loc", "http://www.lumensoft.biz/", o.Curr_Loc);
		WriteElementStringRaw("Card_Type_id", "http://www.lumensoft.biz/", XmlConvert.ToString(o.Card_Type_id));
		WriteElementStringRaw("No_of_gift_card", "http://www.lumensoft.biz/", XmlConvert.ToString(o.No_of_gift_card));
		WriteElementStringRaw("is_Fixed_den", "http://www.lumensoft.biz/", XmlConvert.ToString(o.is_Fixed_den));
		WriteElementStringRaw("Amount", "http://www.lumensoft.biz/", XmlConvert.ToString(o.Amount));
		WriteElementString("Ref_no", "http://www.lumensoft.biz/", o.Ref_no);
		WriteElementStringRaw("Card_Gen_Date", "http://www.lumensoft.biz/", XmlSerializationWriter.FromDateTime(o.Card_Gen_Date));
		WriteElementString("Card_Status", "http://www.lumensoft.biz/", o.Card_Status);
		WriteElementStringRaw("created_by", "http://www.lumensoft.biz/", XmlConvert.ToString(o.created_by));
		WriteElementStringRaw("creation_date", "http://www.lumensoft.biz/", XmlSerializationWriter.FromDateTime(o.creation_date));
		WriteElementStringRaw("modified_by", "http://www.lumensoft.biz/", XmlConvert.ToString(o.modified_by));
		WriteElementStringRaw("modified_date", "http://www.lumensoft.biz/", XmlSerializationWriter.FromDateTime(o.modified_date));
		WriteEndElement(o);
	}

	private void Write10_ActivityLog(string n, string ns, ActivityLog o, bool isNullable, bool needType)
	{
		if (o == null)
		{
			if (isNullable)
			{
				WriteNullTagLiteral(n, ns);
			}
			return;
		}
		if (!needType)
		{
			Type type = o.GetType();
			if (!(type == typeof(ActivityLog)))
			{
				throw CreateUnknownTypeException(o);
			}
		}
		WriteStartElement(n, ns, o, writePrefixed: false, null);
		if (needType)
		{
			WriteXsiType("ActivityLog", "http://www.lumensoft.biz/");
		}
		WriteElementStringRaw("LogID", "http://www.lumensoft.biz/", XmlConvert.ToString(o.LogID));
		WriteElementStringRaw("ShopID", "http://www.lumensoft.biz/", XmlConvert.ToString(o.ShopID));
		WriteElementString("ShopIDList", "http://www.lumensoft.biz/", o.ShopIDList);
		WriteElementString("ScreenTitle", "http://www.lumensoft.biz/", o.ScreenTitle);
		WriteElementString("FormAction", "http://www.lumensoft.biz/", o.FormAction);
		WriteElementStringRaw("UserID", "http://www.lumensoft.biz/", XmlConvert.ToString(o.UserID));
		WriteElementStringRaw("LogDate", "http://www.lumensoft.biz/", XmlSerializationWriter.FromDateTime(o.LogDate));
		WriteElementString("LogRef", "http://www.lumensoft.biz/", o.LogRef);
		WriteElementString("RefType", "http://www.lumensoft.biz/", o.RefType);
		WriteElementString("LogGroup", "http://www.lumensoft.biz/", o.LogGroup);
		WriteElementString("SQL", "http://www.lumensoft.biz/", o.SQL);
		WriteElementString("SQLType", "http://www.lumensoft.biz/", o.SQLType);
		WriteElementString("TableName", "http://www.lumensoft.biz/", o.TableName);
		WriteEndElement(o);
	}

	private void Write12_DiscountCouponsByPoints(string n, string ns, DiscountCouponsByPoints o, bool isNullable, bool needType)
	{
		if (o == null)
		{
			if (isNullable)
			{
				WriteNullTagLiteral(n, ns);
			}
			return;
		}
		if (!needType)
		{
			Type type = o.GetType();
			if (!(type == typeof(DiscountCouponsByPoints)))
			{
				throw CreateUnknownTypeException(o);
			}
		}
		WriteStartElement(n, ns, o, writePrefixed: false, null);
		if (needType)
		{
			WriteXsiType("DiscountCouponsByPoints", "http://www.lumensoft.biz/");
		}
		Write9_PointsRedemption("MemberPointsRedeemed", "http://www.lumensoft.biz/", o.MemberPointsRedeemed, isNullable: false, needType: false);
		WriteSerializable(o.dtLineItems, "dtLineItems", "http://www.lumensoft.biz/", isNullable: false, wrapped: true);
		Write10_ActivityLog("ActivityLog", "http://www.lumensoft.biz/", o.ActivityLog, isNullable: false, needType: false);
		WriteElementStringRaw("LineItemId", "http://www.lumensoft.biz/", XmlConvert.ToString(o.LineItemId));
		WriteElementStringRaw("CouponID", "http://www.lumensoft.biz/", XmlConvert.ToString(o.CouponID));
		WriteElementString("CouponCode", "http://www.lumensoft.biz/", o.CouponCode);
		WriteElementStringRaw("Disc_Amt_Limit", "http://www.lumensoft.biz/", XmlConvert.ToString(o.Disc_Amt_Limit));
		WriteElementStringRaw("ValidFrom", "http://www.lumensoft.biz/", XmlSerializationWriter.FromDateTime(o.ValidFrom));
		WriteElementStringRaw("ValidTo", "http://www.lumensoft.biz/", XmlSerializationWriter.FromDateTime(o.ValidTo));
		WriteElementStringRaw("shopid", "http://www.lumensoft.biz/", XmlConvert.ToString(o.shopid));
		WriteElementString("couponNoSingle", "http://www.lumensoft.biz/", o.couponNoSingle);
		WriteElementStringRaw("Disc_Perc", "http://www.lumensoft.biz/", XmlConvert.ToString(o.Disc_Perc));
		WriteElementString("Status", "http://www.lumensoft.biz/", o.Status);
		CouponNoDetail[] couponNo = o.CouponNo;
		if (couponNo != null)
		{
			WriteStartElement("CouponNo", "http://www.lumensoft.biz/", null, writePrefixed: false);
			for (int i = 0; i < couponNo.Length; i++)
			{
				Write11_CouponNoDetail("CouponNoDetail", "http://www.lumensoft.biz/", couponNo[i], isNullable: true, needType: false);
			}
			WriteEndElement();
		}
		WriteElementStringRaw("EnterdByID", "http://www.lumensoft.biz/", XmlConvert.ToString(o.EnterdByID));
		WriteEndElement(o);
	}

	private void Write11_CouponNoDetail(string n, string ns, CouponNoDetail o, bool isNullable, bool needType)
	{
		if (o == null)
		{
			if (isNullable)
			{
				WriteNullTagLiteral(n, ns);
			}
			return;
		}
		if (!needType)
		{
			Type type = o.GetType();
			if (!(type == typeof(CouponNoDetail)))
			{
				throw CreateUnknownTypeException(o);
			}
		}
		WriteStartElement(n, ns, o, writePrefixed: false, null);
		if (needType)
		{
			WriteXsiType("CouponNoDetail", "http://www.lumensoft.biz/");
		}
		WriteElementString("CouponNo", "http://www.lumensoft.biz/", o.CouponNo);
		WriteEndElement(o);
	}

	private void Write8_RFIDMappingDetail(string n, string ns, RFIDMappingDetail o, bool isNullable, bool needType)
	{
		if (o == null)
		{
			if (isNullable)
			{
				WriteNullTagLiteral(n, ns);
			}
			return;
		}
		if (!needType)
		{
			Type type = o.GetType();
			if (!(type == typeof(RFIDMappingDetail)))
			{
				throw CreateUnknownTypeException(o);
			}
		}
		WriteStartElement(n, ns, o, writePrefixed: false, null);
		if (needType)
		{
			WriteXsiType("RFIDMappingDetail", "http://www.lumensoft.biz/");
		}
		WriteElementString("RFID", "http://www.lumensoft.biz/", o.RFID);
		WriteElementString("BatchNo", "http://www.lumensoft.biz/", o.BatchNo);
		WriteElementStringRaw("ExpiryDate", "http://www.lumensoft.biz/", XmlSerializationWriter.FromDateTime(o.ExpiryDate));
		WriteEndElement(o);
	}

	protected override void InitCallbacks()
	{
	}
}
