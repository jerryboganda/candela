using System.Data;
using System.Xml;
using System.Xml.Serialization;
using DAL.HOWebService;

namespace Microsoft.Xml.Serialization.GeneratedAssembly;

public class XmlSerializationReaderService : XmlSerializationReader
{
	private string id39_ID;

	private string id32_UserID;

	private string id12_WithBatchSizeResult;

	private string id28_Item;

	private string id36_SqlType;

	private string id20_GetDataLogCountResult;

	private string id37_TimeStamp;

	private string id6_TransferDataLogResponse;

	private string id22_GetTableRecordCountResult;

	private string id18_InsertPointsRedemptionResult;

	private string id31_Status;

	private string id8_FetchDataLogResponse;

	private string id23_GetCommaSepratedIdsResponse;

	private string id19_GetDataLogCountResponse;

	private string id15_GetCustomerPointsResponse;

	private string id14_SearchProductsResult;

	private string id4_GetMaxTransferedIDResponse;

	private string id3_HelloWorldResult;

	private string id9_FetchDataLogResult;

	private string id34_SqlStatement;

	private string id13_SearchProductsResponse;

	private string id38_ExecutionSequence;

	private string id27_Item;

	private string id35_TableName;

	private string id1_HelloWorldResponse;

	private string id21_GetTableRecordCountResponse;

	private string id25_GetMissingRecordsResponse;

	private string id33_ShopIDs;

	private string id16_GetCustomerPointsResult;

	private string id30_ShopID;

	private string id24_GetCommaSepratedIdsResult;

	private string id29_TotalToReceive;

	private string id17_InsertPointsRedemptionResponse;

	private string id10_DataLog;

	private string id7_TransferDataLogResult;

	private string id5_GetMaxTransferedIDResult;

	private string id26_GetMissingRecordsResult;

	private string id2_httpwwwlumensoftbiz;

	private string id11_WithBatchSizeResponse;

	public object[] Read4_HelloWorldResponse()
	{
		base.Reader.MoveToContent();
		object[] array = new object[1];
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.IsStartElement(id1_HelloWorldResponse, id2_httpwwwlumensoftbiz))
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
						if (!array2[0] && (object)base.Reader.LocalName == id3_HelloWorldResult && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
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

	public object[] Read5_HelloWorldResponseOutHeaders()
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

	public object[] Read6_GetMaxTransferedIDResponse()
	{
		base.Reader.MoveToContent();
		object[] array = new object[1] { 0L };
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.IsStartElement(id4_GetMaxTransferedIDResponse, id2_httpwwwlumensoftbiz))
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
						if (!array2[0] && (object)base.Reader.LocalName == id5_GetMaxTransferedIDResult && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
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

	public object[] Read7_Item()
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

	public object[] Read8_TransferDataLogResponse()
	{
		base.Reader.MoveToContent();
		object[] array = new object[1] { false };
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.IsStartElement(id6_TransferDataLogResponse, id2_httpwwwlumensoftbiz))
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
						if (!array2[0] && (object)base.Reader.LocalName == id7_TransferDataLogResult && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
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

	public object[] Read9_Item()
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

	public object[] Read10_FetchDataLogResponse()
	{
		base.Reader.MoveToContent();
		object[] array = new object[1];
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.IsStartElement(id8_FetchDataLogResponse, id2_httpwwwlumensoftbiz))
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
						if (!array2[0] && (object)base.Reader.LocalName == id9_FetchDataLogResult && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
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
											if ((object)base.Reader.LocalName == id10_DataLog && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
											{
												array3 = (DataLog[])EnsureArrayIndex(array3, num, typeof(DataLog));
												array3[num++] = Read2_DataLog(isNullable: true, checkType: true);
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

	public object[] Read11_FetchDataLogResponseOutHeaders()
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

	public object[] Read12_WithBatchSizeResponse()
	{
		base.Reader.MoveToContent();
		object[] array = new object[1];
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.IsStartElement(id11_WithBatchSizeResponse, id2_httpwwwlumensoftbiz))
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
						if (!array2[0] && (object)base.Reader.LocalName == id12_WithBatchSizeResult && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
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
											if ((object)base.Reader.LocalName == id10_DataLog && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
											{
												array3 = (DataLog[])EnsureArrayIndex(array3, num, typeof(DataLog));
												array3[num++] = Read2_DataLog(isNullable: true, checkType: true);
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

	public object[] Read13_Item()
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

	public object[] Read14_SearchProductsResponse()
	{
		base.Reader.MoveToContent();
		object[] array = new object[1];
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.IsStartElement(id13_SearchProductsResponse, id2_httpwwwlumensoftbiz))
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
						if (!array2[0] && (object)base.Reader.LocalName == id14_SearchProductsResult && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
						{
							array[0] = (DataTable)ReadSerializable(new DataTable());
							array2[0] = true;
						}
						else
						{
							UnknownNode(array, "http://www.lumensoft.biz/:SearchProductsResult");
						}
					}
					else
					{
						UnknownNode(array, "http://www.lumensoft.biz/:SearchProductsResult");
					}
					base.Reader.MoveToContent();
					CheckReaderCount(ref whileIterations2, ref readerCount2);
				}
				ReadEndElement();
			}
			else
			{
				UnknownNode(null, "http://www.lumensoft.biz/:SearchProductsResponse");
			}
			base.Reader.MoveToContent();
			CheckReaderCount(ref whileIterations, ref readerCount);
		}
		return array;
	}

	public object[] Read15_Item()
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

	public object[] Read16_GetCustomerPointsResponse()
	{
		base.Reader.MoveToContent();
		object[] array = new object[1];
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.IsStartElement(id15_GetCustomerPointsResponse, id2_httpwwwlumensoftbiz))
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
						if (!array2[0] && (object)base.Reader.LocalName == id16_GetCustomerPointsResult && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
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

	public object[] Read17_Item()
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

	public object[] Read18_InsertPointsRedemptionResponse()
	{
		base.Reader.MoveToContent();
		object[] array = new object[1] { false };
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.IsStartElement(id17_InsertPointsRedemptionResponse, id2_httpwwwlumensoftbiz))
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
						if (!array2[0] && (object)base.Reader.LocalName == id18_InsertPointsRedemptionResult && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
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

	public object[] Read19_Item()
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

	public object[] Read20_GetDataLogCountResponse()
	{
		base.Reader.MoveToContent();
		object[] array = new object[1];
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.IsStartElement(id19_GetDataLogCountResponse, id2_httpwwwlumensoftbiz))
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
						if (!array2[0] && (object)base.Reader.LocalName == id20_GetDataLogCountResult && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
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

	public object[] Read21_Item()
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

	public object[] Read22_GetTableRecordCountResponse()
	{
		base.Reader.MoveToContent();
		object[] array = new object[1] { 0L };
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.IsStartElement(id21_GetTableRecordCountResponse, id2_httpwwwlumensoftbiz))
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
						if (!array2[0] && (object)base.Reader.LocalName == id22_GetTableRecordCountResult && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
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

	public object[] Read23_Item()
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

	public object[] Read24_GetCommaSepratedIdsResponse()
	{
		base.Reader.MoveToContent();
		object[] array = new object[1];
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.IsStartElement(id23_GetCommaSepratedIdsResponse, id2_httpwwwlumensoftbiz))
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
						if (!array2[0] && (object)base.Reader.LocalName == id24_GetCommaSepratedIdsResult && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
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

	public object[] Read25_Item()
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

	public object[] Read26_GetMissingRecordsResponse()
	{
		base.Reader.MoveToContent();
		object[] array = new object[1];
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.IsStartElement(id25_GetMissingRecordsResponse, id2_httpwwwlumensoftbiz))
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
						if (!array2[0] && (object)base.Reader.LocalName == id26_GetMissingRecordsResult && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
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

	public object[] Read27_Item()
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

	public object[] Read28_Item()
	{
		base.Reader.MoveToContent();
		object[] array = new object[1] { false };
		base.Reader.MoveToContent();
		int whileIterations = 0;
		int readerCount = base.ReaderCount;
		while (base.Reader.NodeType != XmlNodeType.EndElement && base.Reader.NodeType != XmlNodeType.None)
		{
			if (base.Reader.IsStartElement(id27_Item, id2_httpwwwlumensoftbiz))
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
						if (!array2[0] && (object)base.Reader.LocalName == id28_Item && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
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

	public object[] Read29_Item()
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

	private DataLog Read2_DataLog(bool isNullable, bool checkType)
	{
		XmlQualifiedName xmlQualifiedName = (checkType ? GetXsiType() : null);
		bool flag = false;
		if (isNullable)
		{
			flag = ReadNull();
		}
		if (checkType && !(xmlQualifiedName == null) && ((object)xmlQualifiedName.Name != id10_DataLog || (object)xmlQualifiedName.Namespace != id2_httpwwwlumensoftbiz))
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
				if (!array[0] && (object)base.Reader.LocalName == id29_TotalToReceive && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
				{
					dataLog.TotalToReceive = XmlConvert.ToInt64(base.Reader.ReadElementString());
					array[0] = true;
				}
				else if (!array[1] && (object)base.Reader.LocalName == id30_ShopID && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
				{
					dataLog.ShopID = XmlConvert.ToInt32(base.Reader.ReadElementString());
					array[1] = true;
				}
				else if (!array[2] && (object)base.Reader.LocalName == id31_Status && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
				{
					dataLog.Status = XmlConvert.ToBoolean(base.Reader.ReadElementString());
					array[2] = true;
				}
				else if (!array[3] && (object)base.Reader.LocalName == id32_UserID && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
				{
					dataLog.UserID = XmlConvert.ToInt32(base.Reader.ReadElementString());
					array[3] = true;
				}
				else if (!array[4] && (object)base.Reader.LocalName == id33_ShopIDs && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
				{
					dataLog.ShopIDs = base.Reader.ReadElementString();
					array[4] = true;
				}
				else if (!array[5] && (object)base.Reader.LocalName == id34_SqlStatement && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
				{
					dataLog.SqlStatement = base.Reader.ReadElementString();
					array[5] = true;
				}
				else if (!array[6] && (object)base.Reader.LocalName == id35_TableName && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
				{
					dataLog.TableName = base.Reader.ReadElementString();
					array[6] = true;
				}
				else if (!array[7] && (object)base.Reader.LocalName == id36_SqlType && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
				{
					dataLog.SqlType = base.Reader.ReadElementString();
					array[7] = true;
				}
				else if (!array[8] && (object)base.Reader.LocalName == id37_TimeStamp && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
				{
					dataLog.TimeStamp = XmlSerializationReader.ToDateTime(base.Reader.ReadElementString());
					array[8] = true;
				}
				else if (!array[9] && (object)base.Reader.LocalName == id38_ExecutionSequence && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
				{
					dataLog.ExecutionSequence = XmlConvert.ToInt64(base.Reader.ReadElementString());
					array[9] = true;
				}
				else if (!array[10] && (object)base.Reader.LocalName == id39_ID && (object)base.Reader.NamespaceURI == id2_httpwwwlumensoftbiz)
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

	protected override void InitCallbacks()
	{
	}

	protected override void InitIDs()
	{
		id39_ID = base.Reader.NameTable.Add("ID");
		id32_UserID = base.Reader.NameTable.Add("UserID");
		id12_WithBatchSizeResult = base.Reader.NameTable.Add("WithBatchSizeResult");
		id28_Item = base.Reader.NameTable.Add("IsValidateForMissingRecordsResult");
		id36_SqlType = base.Reader.NameTable.Add("SqlType");
		id20_GetDataLogCountResult = base.Reader.NameTable.Add("GetDataLogCountResult");
		id37_TimeStamp = base.Reader.NameTable.Add("TimeStamp");
		id6_TransferDataLogResponse = base.Reader.NameTable.Add("TransferDataLogResponse");
		id22_GetTableRecordCountResult = base.Reader.NameTable.Add("GetTableRecordCountResult");
		id18_InsertPointsRedemptionResult = base.Reader.NameTable.Add("InsertPointsRedemptionResult");
		id31_Status = base.Reader.NameTable.Add("Status");
		id8_FetchDataLogResponse = base.Reader.NameTable.Add("FetchDataLogResponse");
		id23_GetCommaSepratedIdsResponse = base.Reader.NameTable.Add("GetCommaSepratedIdsResponse");
		id19_GetDataLogCountResponse = base.Reader.NameTable.Add("GetDataLogCountResponse");
		id15_GetCustomerPointsResponse = base.Reader.NameTable.Add("GetCustomerPointsResponse");
		id14_SearchProductsResult = base.Reader.NameTable.Add("SearchProductsResult");
		id4_GetMaxTransferedIDResponse = base.Reader.NameTable.Add("GetMaxTransferedIDResponse");
		id3_HelloWorldResult = base.Reader.NameTable.Add("HelloWorldResult");
		id9_FetchDataLogResult = base.Reader.NameTable.Add("FetchDataLogResult");
		id34_SqlStatement = base.Reader.NameTable.Add("SqlStatement");
		id13_SearchProductsResponse = base.Reader.NameTable.Add("SearchProductsResponse");
		id38_ExecutionSequence = base.Reader.NameTable.Add("ExecutionSequence");
		id27_Item = base.Reader.NameTable.Add("IsValidateForMissingRecordsResponse");
		id35_TableName = base.Reader.NameTable.Add("TableName");
		id1_HelloWorldResponse = base.Reader.NameTable.Add("HelloWorldResponse");
		id21_GetTableRecordCountResponse = base.Reader.NameTable.Add("GetTableRecordCountResponse");
		id25_GetMissingRecordsResponse = base.Reader.NameTable.Add("GetMissingRecordsResponse");
		id33_ShopIDs = base.Reader.NameTable.Add("ShopIDs");
		id16_GetCustomerPointsResult = base.Reader.NameTable.Add("GetCustomerPointsResult");
		id30_ShopID = base.Reader.NameTable.Add("ShopID");
		id24_GetCommaSepratedIdsResult = base.Reader.NameTable.Add("GetCommaSepratedIdsResult");
		id29_TotalToReceive = base.Reader.NameTable.Add("TotalToReceive");
		id17_InsertPointsRedemptionResponse = base.Reader.NameTable.Add("InsertPointsRedemptionResponse");
		id10_DataLog = base.Reader.NameTable.Add("DataLog");
		id7_TransferDataLogResult = base.Reader.NameTable.Add("TransferDataLogResult");
		id5_GetMaxTransferedIDResult = base.Reader.NameTable.Add("GetMaxTransferedIDResult");
		id26_GetMissingRecordsResult = base.Reader.NameTable.Add("GetMissingRecordsResult");
		id2_httpwwwlumensoftbiz = base.Reader.NameTable.Add("http://www.lumensoft.biz/");
		id11_WithBatchSizeResponse = base.Reader.NameTable.Add("WithBatchSizeResponse");
	}
}
