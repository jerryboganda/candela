using System;
using System.Collections;
using System.Xml.Serialization;
using DAL.HOWebService;

namespace Microsoft.Xml.Serialization.GeneratedAssembly;

public class XmlSerializerContract : XmlSerializerImplementation
{
	private Hashtable readMethods;

	private Hashtable writeMethods;

	private Hashtable typedSerializers;

	public override XmlSerializationReader Reader => new XmlSerializationReaderService();

	public override XmlSerializationWriter Writer => new XmlSerializationWriterService();

	public override Hashtable ReadMethods
	{
		get
		{
			if (readMethods == null)
			{
				Hashtable hashtable = new Hashtable();
				hashtable["DAL.HOWebService.Service:System.String HelloWorld():Response"] = "Read4_HelloWorldResponse";
				hashtable["DAL.HOWebService.Service:System.String HelloWorld():OutHeaders"] = "Read5_HelloWorldResponseOutHeaders";
				hashtable["DAL.HOWebService.Service:Int64 GetMaxTransferedID(Int32):Response"] = "Read6_GetMaxTransferedIDResponse";
				hashtable["DAL.HOWebService.Service:Int64 GetMaxTransferedID(Int32):OutHeaders"] = "Read7_Item";
				hashtable["DAL.HOWebService.Service:Boolean TransferDataLog(DAL.HOWebService.DataLog[]):Response"] = "Read8_TransferDataLogResponse";
				hashtable["DAL.HOWebService.Service:Boolean TransferDataLog(DAL.HOWebService.DataLog[]):OutHeaders"] = "Read9_Item";
				hashtable["DAL.HOWebService.Service:DAL.HOWebService.DataLog[] FetchDataLog(Int32, Int64):Response"] = "Read10_FetchDataLogResponse";
				hashtable["DAL.HOWebService.Service:DAL.HOWebService.DataLog[] FetchDataLog(Int32, Int64):OutHeaders"] = "Read11_FetchDataLogResponseOutHeaders";
				hashtable["DAL.HOWebService.Service:DAL.HOWebService.DataLog[] FetchDataLog(Int32, Int64, Int32):Response"] = "Read12_WithBatchSizeResponse";
				hashtable["DAL.HOWebService.Service:DAL.HOWebService.DataLog[] FetchDataLog(Int32, Int64, Int32):OutHeaders"] = "Read13_Item";
				hashtable["DAL.HOWebService.Service:System.Data.DataTable SearchProducts(Int64, System.String):Response"] = "Read14_SearchProductsResponse";
				hashtable["DAL.HOWebService.Service:System.Data.DataTable SearchProducts(Int64, System.String):OutHeaders"] = "Read15_Item";
				hashtable["DAL.HOWebService.Service:System.Data.DataTable GetCustomerPoints(System.String):Response"] = "Read16_GetCustomerPointsResponse";
				hashtable["DAL.HOWebService.Service:System.Data.DataTable GetCustomerPoints(System.String):OutHeaders"] = "Read17_Item";
				hashtable["DAL.HOWebService.Service:Boolean InsertPointsRedemption(DAL.HOWebService.PointsRedemption):Response"] = "Read18_InsertPointsRedemptionResponse";
				hashtable["DAL.HOWebService.Service:Boolean InsertPointsRedemption(DAL.HOWebService.PointsRedemption):OutHeaders"] = "Read19_Item";
				hashtable["DAL.HOWebService.Service:System.String GetDataLogCount(Int32, Int64, Int32):Response"] = "Read20_GetDataLogCountResponse";
				hashtable["DAL.HOWebService.Service:System.String GetDataLogCount(Int32, Int64, Int32):OutHeaders"] = "Read21_Item";
				hashtable["DAL.HOWebService.Service:Int64 GetTableRecordCount(System.String):Response"] = "Read22_GetTableRecordCountResponse";
				hashtable["DAL.HOWebService.Service:Int64 GetTableRecordCount(System.String):OutHeaders"] = "Read23_Item";
				hashtable["DAL.HOWebService.Service:System.String GetCommaSepratedIds(Int32, System.String, System.String, Int32):Response"] = "Read24_GetCommaSepratedIdsResponse";
				hashtable["DAL.HOWebService.Service:System.String GetCommaSepratedIds(Int32, System.String, System.String, Int32):OutHeaders"] = "Read25_Item";
				hashtable["DAL.HOWebService.Service:System.Data.DataTable GetMissingRecords(System.String, System.String, System.String):Response"] = "Read26_GetMissingRecordsResponse";
				hashtable["DAL.HOWebService.Service:System.Data.DataTable GetMissingRecords(System.String, System.String, System.String):OutHeaders"] = "Read27_Item";
				hashtable["DAL.HOWebService.Service:Boolean IsValidateForMissingRecords(Int32, System.String):Response"] = "Read28_Item";
				hashtable["DAL.HOWebService.Service:Boolean IsValidateForMissingRecords(Int32, System.String):OutHeaders"] = "Read29_Item";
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
				hashtable["DAL.HOWebService.Service:System.String HelloWorld()"] = "Write4_HelloWorld";
				hashtable["DAL.HOWebService.Service:System.String HelloWorld():InHeaders"] = "Write5_HelloWorldInHeaders";
				hashtable["DAL.HOWebService.Service:Int64 GetMaxTransferedID(Int32)"] = "Write6_GetMaxTransferedID";
				hashtable["DAL.HOWebService.Service:Int64 GetMaxTransferedID(Int32):InHeaders"] = "Write7_GetMaxTransferedIDInHeaders";
				hashtable["DAL.HOWebService.Service:Boolean TransferDataLog(DAL.HOWebService.DataLog[])"] = "Write8_TransferDataLog";
				hashtable["DAL.HOWebService.Service:Boolean TransferDataLog(DAL.HOWebService.DataLog[]):InHeaders"] = "Write9_TransferDataLogInHeaders";
				hashtable["DAL.HOWebService.Service:DAL.HOWebService.DataLog[] FetchDataLog(Int32, Int64)"] = "Write10_FetchDataLog";
				hashtable["DAL.HOWebService.Service:DAL.HOWebService.DataLog[] FetchDataLog(Int32, Int64):InHeaders"] = "Write11_FetchDataLogInHeaders";
				hashtable["DAL.HOWebService.Service:DAL.HOWebService.DataLog[] FetchDataLog(Int32, Int64, Int32)"] = "Write12_WithBatchSize";
				hashtable["DAL.HOWebService.Service:DAL.HOWebService.DataLog[] FetchDataLog(Int32, Int64, Int32):InHeaders"] = "Write13_WithBatchSizeInHeaders";
				hashtable["DAL.HOWebService.Service:System.Data.DataTable SearchProducts(Int64, System.String)"] = "Write14_SearchProducts";
				hashtable["DAL.HOWebService.Service:System.Data.DataTable SearchProducts(Int64, System.String):InHeaders"] = "Write15_SearchProductsInHeaders";
				hashtable["DAL.HOWebService.Service:System.Data.DataTable GetCustomerPoints(System.String)"] = "Write16_GetCustomerPoints";
				hashtable["DAL.HOWebService.Service:System.Data.DataTable GetCustomerPoints(System.String):InHeaders"] = "Write17_GetCustomerPointsInHeaders";
				hashtable["DAL.HOWebService.Service:Boolean InsertPointsRedemption(DAL.HOWebService.PointsRedemption)"] = "Write18_InsertPointsRedemption";
				hashtable["DAL.HOWebService.Service:Boolean InsertPointsRedemption(DAL.HOWebService.PointsRedemption):InHeaders"] = "Write19_Item";
				hashtable["DAL.HOWebService.Service:System.String GetDataLogCount(Int32, Int64, Int32)"] = "Write20_GetDataLogCount";
				hashtable["DAL.HOWebService.Service:System.String GetDataLogCount(Int32, Int64, Int32):InHeaders"] = "Write21_GetDataLogCountInHeaders";
				hashtable["DAL.HOWebService.Service:Int64 GetTableRecordCount(System.String)"] = "Write22_GetTableRecordCount";
				hashtable["DAL.HOWebService.Service:Int64 GetTableRecordCount(System.String):InHeaders"] = "Write23_GetTableRecordCountInHeaders";
				hashtable["DAL.HOWebService.Service:System.String GetCommaSepratedIds(Int32, System.String, System.String, Int32)"] = "Write24_GetCommaSepratedIds";
				hashtable["DAL.HOWebService.Service:System.String GetCommaSepratedIds(Int32, System.String, System.String, Int32):InHeaders"] = "Write25_GetCommaSepratedIdsInHeaders";
				hashtable["DAL.HOWebService.Service:System.Data.DataTable GetMissingRecords(System.String, System.String, System.String)"] = "Write26_GetMissingRecords";
				hashtable["DAL.HOWebService.Service:System.Data.DataTable GetMissingRecords(System.String, System.String, System.String):InHeaders"] = "Write27_GetMissingRecordsInHeaders";
				hashtable["DAL.HOWebService.Service:Boolean IsValidateForMissingRecords(Int32, System.String)"] = "Write28_IsValidateForMissingRecords";
				hashtable["DAL.HOWebService.Service:Boolean IsValidateForMissingRecords(Int32, System.String):InHeaders"] = "Write29_Item";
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
				hashtable.Add("DAL.HOWebService.Service:DAL.HOWebService.DataLog[] FetchDataLog(Int32, Int64, Int32):InHeaders", new ArrayOfObjectSerializer18());
				hashtable.Add("DAL.HOWebService.Service:System.String HelloWorld()", new ArrayOfObjectSerializer());
				hashtable.Add("DAL.HOWebService.Service:System.Data.DataTable GetMissingRecords(System.String, System.String, System.String):InHeaders", new ArrayOfObjectSerializer46());
				hashtable.Add("DAL.HOWebService.Service:Boolean IsValidateForMissingRecords(Int32, System.String):Response", new ArrayOfObjectSerializer49());
				hashtable.Add("DAL.HOWebService.Service:System.Data.DataTable SearchProducts(Int64, System.String):Response", new ArrayOfObjectSerializer21());
				hashtable.Add("DAL.HOWebService.Service:Int64 GetTableRecordCount(System.String):InHeaders", new ArrayOfObjectSerializer38());
				hashtable.Add("DAL.HOWebService.Service:Boolean TransferDataLog(DAL.HOWebService.DataLog[]):Response", new ArrayOfObjectSerializer9());
				hashtable.Add("DAL.HOWebService.Service:Boolean TransferDataLog(DAL.HOWebService.DataLog[]):InHeaders", new ArrayOfObjectSerializer10());
				hashtable.Add("DAL.HOWebService.Service:System.Data.DataTable GetMissingRecords(System.String, System.String, System.String):OutHeaders", new ArrayOfObjectSerializer47());
				hashtable.Add("DAL.HOWebService.Service:System.String GetDataLogCount(Int32, Int64, Int32):InHeaders", new ArrayOfObjectSerializer34());
				hashtable.Add("DAL.HOWebService.Service:System.Data.DataTable SearchProducts(Int64, System.String)", new ArrayOfObjectSerializer20());
				hashtable.Add("DAL.HOWebService.Service:Boolean IsValidateForMissingRecords(Int32, System.String):OutHeaders", new ArrayOfObjectSerializer51());
				hashtable.Add("DAL.HOWebService.Service:System.Data.DataTable SearchProducts(Int64, System.String):InHeaders", new ArrayOfObjectSerializer22());
				hashtable.Add("DAL.HOWebService.Service:DAL.HOWebService.DataLog[] FetchDataLog(Int32, Int64):OutHeaders", new ArrayOfObjectSerializer15());
				hashtable.Add("DAL.HOWebService.Service:Boolean InsertPointsRedemption(DAL.HOWebService.PointsRedemption):OutHeaders", new ArrayOfObjectSerializer31());
				hashtable.Add("DAL.HOWebService.Service:DAL.HOWebService.DataLog[] FetchDataLog(Int32, Int64):Response", new ArrayOfObjectSerializer13());
				hashtable.Add("DAL.HOWebService.Service:System.String GetCommaSepratedIds(Int32, System.String, System.String, Int32):Response", new ArrayOfObjectSerializer41());
				hashtable.Add("DAL.HOWebService.Service:Int64 GetTableRecordCount(System.String):Response", new ArrayOfObjectSerializer37());
				hashtable.Add("DAL.HOWebService.Service:System.Data.DataTable GetMissingRecords(System.String, System.String, System.String)", new ArrayOfObjectSerializer44());
				hashtable.Add("DAL.HOWebService.Service:DAL.HOWebService.DataLog[] FetchDataLog(Int32, Int64)", new ArrayOfObjectSerializer12());
				hashtable.Add("DAL.HOWebService.Service:System.String HelloWorld():OutHeaders", new ArrayOfObjectSerializer3());
				hashtable.Add("DAL.HOWebService.Service:System.Data.DataTable SearchProducts(Int64, System.String):OutHeaders", new ArrayOfObjectSerializer23());
				hashtable.Add("DAL.HOWebService.Service:Int64 GetTableRecordCount(System.String):OutHeaders", new ArrayOfObjectSerializer39());
				hashtable.Add("DAL.HOWebService.Service:Boolean TransferDataLog(DAL.HOWebService.DataLog[])", new ArrayOfObjectSerializer8());
				hashtable.Add("DAL.HOWebService.Service:System.Data.DataTable GetMissingRecords(System.String, System.String, System.String):Response", new ArrayOfObjectSerializer45());
				hashtable.Add("DAL.HOWebService.Service:System.String GetCommaSepratedIds(Int32, System.String, System.String, Int32):InHeaders", new ArrayOfObjectSerializer42());
				hashtable.Add("DAL.HOWebService.Service:System.String HelloWorld():Response", new ArrayOfObjectSerializer1());
				hashtable.Add("DAL.HOWebService.Service:System.Data.DataTable GetCustomerPoints(System.String):InHeaders", new ArrayOfObjectSerializer26());
				hashtable.Add("DAL.HOWebService.Service:Boolean IsValidateForMissingRecords(Int32, System.String)", new ArrayOfObjectSerializer48());
				hashtable.Add("DAL.HOWebService.Service:Int64 GetMaxTransferedID(Int32):InHeaders", new ArrayOfObjectSerializer6());
				hashtable.Add("DAL.HOWebService.Service:System.Data.DataTable GetCustomerPoints(System.String):Response", new ArrayOfObjectSerializer25());
				hashtable.Add("DAL.HOWebService.Service:Int64 GetMaxTransferedID(Int32)", new ArrayOfObjectSerializer4());
				hashtable.Add("DAL.HOWebService.Service:Boolean TransferDataLog(DAL.HOWebService.DataLog[]):OutHeaders", new ArrayOfObjectSerializer11());
				hashtable.Add("DAL.HOWebService.Service:Boolean IsValidateForMissingRecords(Int32, System.String):InHeaders", new ArrayOfObjectSerializer50());
				hashtable.Add("DAL.HOWebService.Service:System.String GetDataLogCount(Int32, Int64, Int32)", new ArrayOfObjectSerializer32());
				hashtable.Add("DAL.HOWebService.Service:Int64 GetTableRecordCount(System.String)", new ArrayOfObjectSerializer36());
				hashtable.Add("DAL.HOWebService.Service:Boolean InsertPointsRedemption(DAL.HOWebService.PointsRedemption):Response", new ArrayOfObjectSerializer29());
				hashtable.Add("DAL.HOWebService.Service:Int64 GetMaxTransferedID(Int32):OutHeaders", new ArrayOfObjectSerializer7());
				hashtable.Add("DAL.HOWebService.Service:Boolean InsertPointsRedemption(DAL.HOWebService.PointsRedemption)", new ArrayOfObjectSerializer28());
				hashtable.Add("DAL.HOWebService.Service:System.String GetDataLogCount(Int32, Int64, Int32):Response", new ArrayOfObjectSerializer33());
				hashtable.Add("DAL.HOWebService.Service:Int64 GetMaxTransferedID(Int32):Response", new ArrayOfObjectSerializer5());
				hashtable.Add("DAL.HOWebService.Service:Boolean InsertPointsRedemption(DAL.HOWebService.PointsRedemption):InHeaders", new ArrayOfObjectSerializer30());
				hashtable.Add("DAL.HOWebService.Service:System.String GetDataLogCount(Int32, Int64, Int32):OutHeaders", new ArrayOfObjectSerializer35());
				hashtable.Add("DAL.HOWebService.Service:DAL.HOWebService.DataLog[] FetchDataLog(Int32, Int64, Int32):OutHeaders", new ArrayOfObjectSerializer19());
				hashtable.Add("DAL.HOWebService.Service:System.String GetCommaSepratedIds(Int32, System.String, System.String, Int32):OutHeaders", new ArrayOfObjectSerializer43());
				hashtable.Add("DAL.HOWebService.Service:System.Data.DataTable GetCustomerPoints(System.String):OutHeaders", new ArrayOfObjectSerializer27());
				hashtable.Add("DAL.HOWebService.Service:System.Data.DataTable GetCustomerPoints(System.String)", new ArrayOfObjectSerializer24());
				hashtable.Add("DAL.HOWebService.Service:DAL.HOWebService.DataLog[] FetchDataLog(Int32, Int64, Int32)", new ArrayOfObjectSerializer16());
				hashtable.Add("DAL.HOWebService.Service:System.String HelloWorld():InHeaders", new ArrayOfObjectSerializer2());
				hashtable.Add("DAL.HOWebService.Service:DAL.HOWebService.DataLog[] FetchDataLog(Int32, Int64, Int32):Response", new ArrayOfObjectSerializer17());
				hashtable.Add("DAL.HOWebService.Service:DAL.HOWebService.DataLog[] FetchDataLog(Int32, Int64):InHeaders", new ArrayOfObjectSerializer14());
				hashtable.Add("DAL.HOWebService.Service:System.String GetCommaSepratedIds(Int32, System.String, System.String, Int32)", new ArrayOfObjectSerializer40());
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
		if ((object)type == typeof(Service))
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
