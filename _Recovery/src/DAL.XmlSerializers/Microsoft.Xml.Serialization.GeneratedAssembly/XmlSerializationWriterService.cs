using System;
using System.Xml;
using System.Xml.Serialization;
using DAL.HOWebService;

namespace Microsoft.Xml.Serialization.GeneratedAssembly;

public class XmlSerializationWriterService : XmlSerializationWriter
{
	public void Write4_HelloWorld(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
		_ = p.Length;
		WriteStartElement("HelloWorld", "http://www.lumensoft.biz/", null, writePrefixed: false);
		WriteEndElement();
	}

	public void Write5_HelloWorldInHeaders(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
		_ = p.Length;
	}

	public void Write6_GetMaxTransferedID(object[] p)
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

	public void Write7_GetMaxTransferedIDInHeaders(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
		_ = p.Length;
	}

	public void Write8_TransferDataLog(object[] p)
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
					Write2_DataLog("DataLog", "http://www.lumensoft.biz/", array[i], isNullable: true, needType: false);
				}
				WriteEndElement();
			}
		}
		WriteEndElement();
	}

	public void Write9_TransferDataLogInHeaders(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
		_ = p.Length;
	}

	public void Write10_FetchDataLog(object[] p)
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

	public void Write11_FetchDataLogInHeaders(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
		_ = p.Length;
	}

	public void Write12_WithBatchSize(object[] p)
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

	public void Write13_WithBatchSizeInHeaders(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
		_ = p.Length;
	}

	public void Write14_SearchProducts(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
		int num = p.Length;
		WriteStartElement("SearchProducts", "http://www.lumensoft.biz/", null, writePrefixed: false);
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

	public void Write15_SearchProductsInHeaders(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
		_ = p.Length;
	}

	public void Write16_GetCustomerPoints(object[] p)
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

	public void Write17_GetCustomerPointsInHeaders(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
		_ = p.Length;
	}

	public void Write18_InsertPointsRedemption(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
		int num = p.Length;
		WriteStartElement("InsertPointsRedemption", "http://www.lumensoft.biz/", null, writePrefixed: false);
		if (num > 0)
		{
			Write3_PointsRedemption("objPointsRedeemed", "http://www.lumensoft.biz/", (PointsRedemption)p[0], isNullable: false, needType: false);
		}
		WriteEndElement();
	}

	public void Write19_Item(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
		_ = p.Length;
	}

	public void Write20_GetDataLogCount(object[] p)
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

	public void Write21_GetDataLogCountInHeaders(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
		_ = p.Length;
	}

	public void Write22_GetTableRecordCount(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
		int num = p.Length;
		WriteStartElement("GetTableRecordCount", "http://www.lumensoft.biz/", null, writePrefixed: false);
		if (num > 0)
		{
			WriteElementString("tableName", "http://www.lumensoft.biz/", (string)p[0]);
		}
		WriteEndElement();
	}

	public void Write23_GetTableRecordCountInHeaders(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
		_ = p.Length;
	}

	public void Write24_GetCommaSepratedIds(object[] p)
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
		WriteEndElement();
	}

	public void Write25_GetCommaSepratedIdsInHeaders(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
		_ = p.Length;
	}

	public void Write26_GetMissingRecords(object[] p)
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

	public void Write27_GetMissingRecordsInHeaders(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
		_ = p.Length;
	}

	public void Write28_IsValidateForMissingRecords(object[] p)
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

	public void Write29_Item(object[] p)
	{
		WriteStartDocument();
		TopLevelElement();
		_ = p.Length;
	}

	private void Write3_PointsRedemption(string n, string ns, PointsRedemption o, bool isNullable, bool needType)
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
			if ((object)type != typeof(PointsRedemption))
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
		WriteEndElement(o);
	}

	private void Write2_DataLog(string n, string ns, DataLog o, bool isNullable, bool needType)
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
			if ((object)type != typeof(DataLog))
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

	protected override void InitCallbacks()
	{
	}
}
