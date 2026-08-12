using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using Microsoft.VisualBasic.CompilerServices;

namespace Candela;

[Serializable]
[HelpKeyword("vs.data.DataSet")]
[DesignerCategory("code")]
[ToolboxItem(true)]
[XmlSchemaProvider("GetTypedDataSetSchema")]
[XmlRoot("Release_12182DataSet1")]
public class Release_12182DataSet1 : DataSet
{
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	public delegate void uspSelectSTRReportGRNRowChangeEventHandler(object sender, uspSelectSTRReportGRNRowChangeEvent e);

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class uspSelectSTRReportGRNDataTable : TypedTableBase<uspSelectSTRReportGRNRow>
	{
		private static List<WeakReference> __ENCList = new List<WeakReference>();

		private DataColumn columnProductCode;

		private DataColumn columnProductName;

		private DataColumn columnOrderQty;

		private DataColumn columnBatchNo;

		private DataColumn columnExpiryDate;

		private DataColumn columnComments;

		private DataColumn columnBillNo;

		private DataColumn columnBillDate;

		private DataColumn columnUserName;

		private DataColumn columnInsertionDate;

		private DataColumn columnRoundingFactor;

		private DataColumn columnCompanyName;

		private DataColumn columnShopAddress;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public DataColumn ProductCodeColumn => columnProductCode;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public DataColumn ProductNameColumn => columnProductName;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn OrderQtyColumn => columnOrderQty;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public DataColumn BatchNoColumn => columnBatchNo;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn ExpiryDateColumn => columnExpiryDate;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn CommentsColumn => columnComments;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn BillNoColumn => columnBillNo;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn BillDateColumn => columnBillDate;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public DataColumn UserNameColumn => columnUserName;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn InsertionDateColumn => columnInsertionDate;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public DataColumn RoundingFactorColumn => columnRoundingFactor;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public DataColumn CompanyNameColumn => columnCompanyName;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn ShopAddressColumn => columnShopAddress;

		[DebuggerNonUserCode]
		[Browsable(false)]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public int Count => Rows.Count;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public uspSelectSTRReportGRNRow this[int index] => (uspSelectSTRReportGRNRow)Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[method: DebuggerNonUserCode]
		public event uspSelectSTRReportGRNRowChangeEventHandler uspSelectSTRReportGRNRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[method: DebuggerNonUserCode]
		public event uspSelectSTRReportGRNRowChangeEventHandler uspSelectSTRReportGRNRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[method: DebuggerNonUserCode]
		public event uspSelectSTRReportGRNRowChangeEventHandler uspSelectSTRReportGRNRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[method: DebuggerNonUserCode]
		public event uspSelectSTRReportGRNRowChangeEventHandler uspSelectSTRReportGRNRowDeleted;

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

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public uspSelectSTRReportGRNDataTable()
		{
			__ENCAddToList(this);
			TableName = "uspSelectSTRReportGRN";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		internal uspSelectSTRReportGRNDataTable(DataTable table)
		{
			__ENCAddToList(this);
			TableName = table.TableName;
			if (table.CaseSensitive != table.DataSet.CaseSensitive)
			{
				CaseSensitive = table.CaseSensitive;
			}
			if (Operators.CompareString(table.Locale.ToString(), table.DataSet.Locale.ToString(), TextCompare: false) != 0)
			{
				Locale = table.Locale;
			}
			if (Operators.CompareString(table.Namespace, table.DataSet.Namespace, TextCompare: false) != 0)
			{
				Namespace = table.Namespace;
			}
			Prefix = table.Prefix;
			MinimumCapacity = table.MinimumCapacity;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		protected uspSelectSTRReportGRNDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			__ENCAddToList(this);
			InitVars();
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public void AdduspSelectSTRReportGRNRow(uspSelectSTRReportGRNRow row)
		{
			Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public uspSelectSTRReportGRNRow AdduspSelectSTRReportGRNRow(string ProductCode, string ProductName, decimal OrderQty, string BatchNo, DateTime ExpiryDate, string Comments, string BillNo, DateTime BillDate, string UserName, DateTime InsertionDate, decimal RoundingFactor, string CompanyName, string ShopAddress)
		{
			uspSelectSTRReportGRNRow uspSelectSTRReportGRNRow2 = (uspSelectSTRReportGRNRow)NewRow();
			object[] itemArray = new object[13]
			{
				ProductCode, ProductName, OrderQty, BatchNo, ExpiryDate, Comments, BillNo, BillDate, UserName, InsertionDate,
				RoundingFactor, CompanyName, ShopAddress
			};
			uspSelectSTRReportGRNRow2.ItemArray = itemArray;
			Rows.Add(uspSelectSTRReportGRNRow2);
			return uspSelectSTRReportGRNRow2;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public override DataTable Clone()
		{
			uspSelectSTRReportGRNDataTable uspSelectSTRReportGRNDataTable2 = (uspSelectSTRReportGRNDataTable)base.Clone();
			uspSelectSTRReportGRNDataTable2.InitVars();
			return uspSelectSTRReportGRNDataTable2;
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		protected override DataTable CreateInstance()
		{
			return new uspSelectSTRReportGRNDataTable();
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		internal void InitVars()
		{
			columnProductCode = base.Columns["ProductCode"];
			columnProductName = base.Columns["ProductName"];
			columnOrderQty = base.Columns["OrderQty"];
			columnBatchNo = base.Columns["BatchNo"];
			columnExpiryDate = base.Columns["ExpiryDate"];
			columnComments = base.Columns["Comments"];
			columnBillNo = base.Columns["BillNo"];
			columnBillDate = base.Columns["BillDate"];
			columnUserName = base.Columns["UserName"];
			columnInsertionDate = base.Columns["InsertionDate"];
			columnRoundingFactor = base.Columns["RoundingFactor"];
			columnCompanyName = base.Columns["CompanyName"];
			columnShopAddress = base.Columns["ShopAddress"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		private void InitClass()
		{
			columnProductCode = new DataColumn("ProductCode", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnProductCode);
			columnProductName = new DataColumn("ProductName", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnProductName);
			columnOrderQty = new DataColumn("OrderQty", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnOrderQty);
			columnBatchNo = new DataColumn("BatchNo", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnBatchNo);
			columnExpiryDate = new DataColumn("ExpiryDate", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnExpiryDate);
			columnComments = new DataColumn("Comments", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnComments);
			columnBillNo = new DataColumn("BillNo", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnBillNo);
			columnBillDate = new DataColumn("BillDate", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnBillDate);
			columnUserName = new DataColumn("UserName", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnUserName);
			columnInsertionDate = new DataColumn("InsertionDate", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnInsertionDate);
			columnRoundingFactor = new DataColumn("RoundingFactor", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnRoundingFactor);
			columnCompanyName = new DataColumn("CompanyName", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnCompanyName);
			columnShopAddress = new DataColumn("ShopAddress", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnShopAddress);
			columnProductCode.ReadOnly = true;
			columnProductCode.MaxLength = 152;
			columnProductName.MaxLength = 250;
			columnBatchNo.ReadOnly = true;
			columnBatchNo.MaxLength = 30;
			columnComments.MaxLength = 250;
			columnBillNo.MaxLength = 25;
			columnUserName.MaxLength = 50;
			columnRoundingFactor.ReadOnly = true;
			columnCompanyName.ReadOnly = true;
			columnCompanyName.MaxLength = 255;
			columnShopAddress.ReadOnly = true;
			columnShopAddress.MaxLength = 255;
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public uspSelectSTRReportGRNRow NewuspSelectSTRReportGRNRow()
		{
			return (uspSelectSTRReportGRNRow)NewRow();
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new uspSelectSTRReportGRNRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(uspSelectSTRReportGRNRow);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (uspSelectSTRReportGRNRowChanged != null)
			{
				uspSelectSTRReportGRNRowChanged?.Invoke(this, new uspSelectSTRReportGRNRowChangeEvent((uspSelectSTRReportGRNRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (uspSelectSTRReportGRNRowChanging != null)
			{
				uspSelectSTRReportGRNRowChanging?.Invoke(this, new uspSelectSTRReportGRNRowChangeEvent((uspSelectSTRReportGRNRow)e.Row, e.Action));
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (uspSelectSTRReportGRNRowDeleted != null)
			{
				uspSelectSTRReportGRNRowDeleted?.Invoke(this, new uspSelectSTRReportGRNRowChangeEvent((uspSelectSTRReportGRNRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (uspSelectSTRReportGRNRowDeleting != null)
			{
				uspSelectSTRReportGRNRowDeleting?.Invoke(this, new uspSelectSTRReportGRNRowChangeEvent((uspSelectSTRReportGRNRow)e.Row, e.Action));
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public void RemoveuspSelectSTRReportGRNRow(uspSelectSTRReportGRNRow row)
		{
			Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			Release_12182DataSet1 release_12182DataSet = new Release_12182DataSet1();
			XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
			xmlSchemaAny.Namespace = "http://www.w3.org/2001/XMLSchema";
			decimal num = 0m;
			xmlSchemaAny.MinOccurs = num;
			xmlSchemaAny.MaxOccurs = decimal.MaxValue;
			xmlSchemaAny.ProcessContents = XmlSchemaContentProcessing.Lax;
			xmlSchemaSequence.Items.Add(xmlSchemaAny);
			XmlSchemaAny xmlSchemaAny2 = new XmlSchemaAny();
			xmlSchemaAny2.Namespace = "urn:schemas-microsoft-com:xml-diffgram-v1";
			num = 1m;
			xmlSchemaAny2.MinOccurs = num;
			xmlSchemaAny2.ProcessContents = XmlSchemaContentProcessing.Lax;
			xmlSchemaSequence.Items.Add(xmlSchemaAny2);
			XmlSchemaAttribute xmlSchemaAttribute = new XmlSchemaAttribute();
			xmlSchemaAttribute.Name = "namespace";
			xmlSchemaAttribute.FixedValue = release_12182DataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "uspSelectSTRReportGRNDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = release_12182DataSet.GetSchemaSerializable();
			if (xs.Contains(schemaSerializable.TargetNamespace))
			{
				MemoryStream memoryStream = new MemoryStream();
				MemoryStream memoryStream2 = new MemoryStream();
				try
				{
					XmlSchema xmlSchema = null;
					schemaSerializable.Write(memoryStream);
					IEnumerator enumerator = xs.Schemas(schemaSerializable.TargetNamespace).GetEnumerator();
					while (enumerator.MoveNext())
					{
						xmlSchema = (XmlSchema)enumerator.Current;
						memoryStream2.SetLength(0L);
						xmlSchema.Write(memoryStream2);
						if (memoryStream.Length == memoryStream2.Length)
						{
							memoryStream.Position = 0L;
							memoryStream2.Position = 0L;
							while ((memoryStream.Position != memoryStream.Length && memoryStream.ReadByte() == memoryStream2.ReadByte()) ? true : false)
							{
							}
							if (memoryStream.Position == memoryStream.Length)
							{
								return xmlSchemaComplexType;
							}
						}
					}
				}
				finally
				{
					memoryStream?.Close();
					memoryStream2?.Close();
				}
			}
			xs.Add(schemaSerializable);
			return xmlSchemaComplexType;
		}
	}

	public class uspSelectSTRReportGRNRow : DataRow
	{
		private uspSelectSTRReportGRNDataTable tableuspSelectSTRReportGRN;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public string ProductCode
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableuspSelectSTRReportGRN.ProductCodeColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'ProductCode' in table 'uspSelectSTRReportGRN' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableuspSelectSTRReportGRN.ProductCodeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public string ProductName
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableuspSelectSTRReportGRN.ProductNameColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'ProductName' in table 'uspSelectSTRReportGRN' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableuspSelectSTRReportGRN.ProductNameColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public decimal OrderQty
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tableuspSelectSTRReportGRN.OrderQtyColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'OrderQty' in table 'uspSelectSTRReportGRN' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableuspSelectSTRReportGRN.OrderQtyColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public string BatchNo
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableuspSelectSTRReportGRN.BatchNoColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'BatchNo' in table 'uspSelectSTRReportGRN' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableuspSelectSTRReportGRN.BatchNoColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public DateTime ExpiryDate
		{
			get
			{
				try
				{
					return Conversions.ToDate(this[tableuspSelectSTRReportGRN.ExpiryDateColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'ExpiryDate' in table 'uspSelectSTRReportGRN' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableuspSelectSTRReportGRN.ExpiryDateColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public string Comments
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableuspSelectSTRReportGRN.CommentsColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Comments' in table 'uspSelectSTRReportGRN' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableuspSelectSTRReportGRN.CommentsColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public string BillNo
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableuspSelectSTRReportGRN.BillNoColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'BillNo' in table 'uspSelectSTRReportGRN' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableuspSelectSTRReportGRN.BillNoColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public DateTime BillDate
		{
			get
			{
				try
				{
					return Conversions.ToDate(this[tableuspSelectSTRReportGRN.BillDateColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'BillDate' in table 'uspSelectSTRReportGRN' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableuspSelectSTRReportGRN.BillDateColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public string UserName
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableuspSelectSTRReportGRN.UserNameColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'UserName' in table 'uspSelectSTRReportGRN' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableuspSelectSTRReportGRN.UserNameColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public DateTime InsertionDate
		{
			get
			{
				try
				{
					return Conversions.ToDate(this[tableuspSelectSTRReportGRN.InsertionDateColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'InsertionDate' in table 'uspSelectSTRReportGRN' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableuspSelectSTRReportGRN.InsertionDateColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public decimal RoundingFactor
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tableuspSelectSTRReportGRN.RoundingFactorColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'RoundingFactor' in table 'uspSelectSTRReportGRN' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableuspSelectSTRReportGRN.RoundingFactorColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public string CompanyName
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableuspSelectSTRReportGRN.CompanyNameColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'CompanyName' in table 'uspSelectSTRReportGRN' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableuspSelectSTRReportGRN.CompanyNameColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public string ShopAddress
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableuspSelectSTRReportGRN.ShopAddressColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'ShopAddress' in table 'uspSelectSTRReportGRN' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableuspSelectSTRReportGRN.ShopAddressColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		internal uspSelectSTRReportGRNRow(DataRowBuilder rb)
			: base(rb)
		{
			tableuspSelectSTRReportGRN = (uspSelectSTRReportGRNDataTable)Table;
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsProductCodeNull()
		{
			return IsNull(tableuspSelectSTRReportGRN.ProductCodeColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public void SetProductCodeNull()
		{
			this[tableuspSelectSTRReportGRN.ProductCodeColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsProductNameNull()
		{
			return IsNull(tableuspSelectSTRReportGRN.ProductNameColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public void SetProductNameNull()
		{
			this[tableuspSelectSTRReportGRN.ProductNameColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public bool IsOrderQtyNull()
		{
			return IsNull(tableuspSelectSTRReportGRN.OrderQtyColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public void SetOrderQtyNull()
		{
			this[tableuspSelectSTRReportGRN.OrderQtyColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsBatchNoNull()
		{
			return IsNull(tableuspSelectSTRReportGRN.BatchNoColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public void SetBatchNoNull()
		{
			this[tableuspSelectSTRReportGRN.BatchNoColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public bool IsExpiryDateNull()
		{
			return IsNull(tableuspSelectSTRReportGRN.ExpiryDateColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public void SetExpiryDateNull()
		{
			this[tableuspSelectSTRReportGRN.ExpiryDateColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsCommentsNull()
		{
			return IsNull(tableuspSelectSTRReportGRN.CommentsColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public void SetCommentsNull()
		{
			this[tableuspSelectSTRReportGRN.CommentsColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsBillNoNull()
		{
			return IsNull(tableuspSelectSTRReportGRN.BillNoColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public void SetBillNoNull()
		{
			this[tableuspSelectSTRReportGRN.BillNoColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsBillDateNull()
		{
			return IsNull(tableuspSelectSTRReportGRN.BillDateColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public void SetBillDateNull()
		{
			this[tableuspSelectSTRReportGRN.BillDateColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public bool IsUserNameNull()
		{
			return IsNull(tableuspSelectSTRReportGRN.UserNameColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public void SetUserNameNull()
		{
			this[tableuspSelectSTRReportGRN.UserNameColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public bool IsInsertionDateNull()
		{
			return IsNull(tableuspSelectSTRReportGRN.InsertionDateColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public void SetInsertionDateNull()
		{
			this[tableuspSelectSTRReportGRN.InsertionDateColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public bool IsRoundingFactorNull()
		{
			return IsNull(tableuspSelectSTRReportGRN.RoundingFactorColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public void SetRoundingFactorNull()
		{
			this[tableuspSelectSTRReportGRN.RoundingFactorColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public bool IsCompanyNameNull()
		{
			return IsNull(tableuspSelectSTRReportGRN.CompanyNameColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public void SetCompanyNameNull()
		{
			this[tableuspSelectSTRReportGRN.CompanyNameColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsShopAddressNull()
		{
			return IsNull(tableuspSelectSTRReportGRN.ShopAddressColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public void SetShopAddressNull()
		{
			this[tableuspSelectSTRReportGRN.ShopAddressColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	public class uspSelectSTRReportGRNRowChangeEvent : EventArgs
	{
		private uspSelectSTRReportGRNRow eventRow;

		private DataRowAction eventAction;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public uspSelectSTRReportGRNRow Row => eventRow;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public uspSelectSTRReportGRNRowChangeEvent(uspSelectSTRReportGRNRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private uspSelectSTRReportGRNDataTable tableuspSelectSTRReportGRN;

	private SchemaSerializationMode _schemaSerializationMode;

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[Browsable(false)]
	public uspSelectSTRReportGRNDataTable uspSelectSTRReportGRN => tableuspSelectSTRReportGRN;

	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
	[Browsable(true)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	public override SchemaSerializationMode SchemaSerializationMode
	{
		get
		{
			return _schemaSerializationMode;
		}
		set
		{
			_schemaSerializationMode = value;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[DebuggerNonUserCode]
	public new DataTableCollection Tables => base.Tables;

	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	public new DataRelationCollection Relations => base.Relations;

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

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	public Release_12182DataSet1()
	{
		__ENCAddToList(this);
		_schemaSerializationMode = SchemaSerializationMode.IncludeSchema;
		BeginInit();
		InitClass();
		CollectionChangeEventHandler value = SchemaChanged;
		base.Tables.CollectionChanged += value;
		base.Relations.CollectionChanged += value;
		EndInit();
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	[DebuggerNonUserCode]
	protected Release_12182DataSet1(SerializationInfo info, StreamingContext context)
		: base(info, context, ConstructSchema: false)
	{
		__ENCAddToList(this);
		_schemaSerializationMode = SchemaSerializationMode.IncludeSchema;
		if (IsBinarySerialized(info, context))
		{
			InitVars(initTable: false);
			CollectionChangeEventHandler value = SchemaChanged;
			Tables.CollectionChanged += value;
			Relations.CollectionChanged += value;
			return;
		}
		string s = Conversions.ToString(info.GetValue("XmlSchema", typeof(string)));
		if (DetermineSchemaSerializationMode(info, context) == SchemaSerializationMode.IncludeSchema)
		{
			DataSet dataSet = new DataSet();
			dataSet.ReadXmlSchema(new XmlTextReader(new StringReader(s)));
			if (dataSet.Tables["uspSelectSTRReportGRN"] != null)
			{
				base.Tables.Add(new uspSelectSTRReportGRNDataTable(dataSet.Tables["uspSelectSTRReportGRN"]));
			}
			DataSetName = dataSet.DataSetName;
			Prefix = dataSet.Prefix;
			Namespace = dataSet.Namespace;
			Locale = dataSet.Locale;
			CaseSensitive = dataSet.CaseSensitive;
			EnforceConstraints = dataSet.EnforceConstraints;
			Merge(dataSet, preserveChanges: false, MissingSchemaAction.Add);
			InitVars();
		}
		else
		{
			ReadXmlSchema(new XmlTextReader(new StringReader(s)));
		}
		GetSerializationData(info, context);
		CollectionChangeEventHandler value2 = SchemaChanged;
		base.Tables.CollectionChanged += value2;
		Relations.CollectionChanged += value2;
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	[DebuggerNonUserCode]
	protected override void InitializeDerivedDataSet()
	{
		BeginInit();
		InitClass();
		EndInit();
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	[DebuggerNonUserCode]
	public override DataSet Clone()
	{
		Release_12182DataSet1 release_12182DataSet = (Release_12182DataSet1)base.Clone();
		release_12182DataSet.InitVars();
		release_12182DataSet.SchemaSerializationMode = SchemaSerializationMode;
		return release_12182DataSet;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	protected override bool ShouldSerializeTables()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	protected override bool ShouldSerializeRelations()
	{
		return false;
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	[DebuggerNonUserCode]
	protected override void ReadXmlSerializable(XmlReader reader)
	{
		if (DetermineSchemaSerializationMode(reader) == SchemaSerializationMode.IncludeSchema)
		{
			Reset();
			DataSet dataSet = new DataSet();
			dataSet.ReadXml(reader);
			if (dataSet.Tables["uspSelectSTRReportGRN"] != null)
			{
				base.Tables.Add(new uspSelectSTRReportGRNDataTable(dataSet.Tables["uspSelectSTRReportGRN"]));
			}
			DataSetName = dataSet.DataSetName;
			Prefix = dataSet.Prefix;
			Namespace = dataSet.Namespace;
			Locale = dataSet.Locale;
			CaseSensitive = dataSet.CaseSensitive;
			EnforceConstraints = dataSet.EnforceConstraints;
			Merge(dataSet, preserveChanges: false, MissingSchemaAction.Add);
			InitVars();
		}
		else
		{
			ReadXml(reader);
			InitVars();
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	[DebuggerNonUserCode]
	protected override XmlSchema GetSchemaSerializable()
	{
		MemoryStream memoryStream = new MemoryStream();
		WriteXmlSchema(new XmlTextWriter(memoryStream, null));
		memoryStream.Position = 0L;
		return XmlSchema.Read(new XmlTextReader(memoryStream), null);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	internal void InitVars()
	{
		InitVars(initTable: true);
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	[DebuggerNonUserCode]
	internal void InitVars(bool initTable)
	{
		tableuspSelectSTRReportGRN = (uspSelectSTRReportGRNDataTable)base.Tables["uspSelectSTRReportGRN"];
		if (initTable && tableuspSelectSTRReportGRN != null)
		{
			tableuspSelectSTRReportGRN.InitVars();
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	[DebuggerNonUserCode]
	private void InitClass()
	{
		DataSetName = "Release_12182DataSet1";
		Prefix = "";
		Namespace = "http://tempuri.org/Release_12182DataSet1.xsd";
		EnforceConstraints = true;
		SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
		tableuspSelectSTRReportGRN = new uspSelectSTRReportGRNDataTable();
		base.Tables.Add(tableuspSelectSTRReportGRN);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	private bool ShouldSerializeuspSelectSTRReportGRN()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	private void SchemaChanged(object sender, CollectionChangeEventArgs e)
	{
		if (e.Action == CollectionChangeAction.Remove)
		{
			InitVars();
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	[DebuggerNonUserCode]
	public static XmlSchemaComplexType GetTypedDataSetSchema(XmlSchemaSet xs)
	{
		Release_12182DataSet1 release_12182DataSet = new Release_12182DataSet1();
		XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
		XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
		XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
		xmlSchemaAny.Namespace = release_12182DataSet.Namespace;
		xmlSchemaSequence.Items.Add(xmlSchemaAny);
		xmlSchemaComplexType.Particle = xmlSchemaSequence;
		XmlSchema schemaSerializable = release_12182DataSet.GetSchemaSerializable();
		if (xs.Contains(schemaSerializable.TargetNamespace))
		{
			MemoryStream memoryStream = new MemoryStream();
			MemoryStream memoryStream2 = new MemoryStream();
			try
			{
				XmlSchema xmlSchema = null;
				schemaSerializable.Write(memoryStream);
				IEnumerator enumerator = xs.Schemas(schemaSerializable.TargetNamespace).GetEnumerator();
				while (enumerator.MoveNext())
				{
					xmlSchema = (XmlSchema)enumerator.Current;
					memoryStream2.SetLength(0L);
					xmlSchema.Write(memoryStream2);
					if (memoryStream.Length == memoryStream2.Length)
					{
						memoryStream.Position = 0L;
						memoryStream2.Position = 0L;
						while ((memoryStream.Position != memoryStream.Length && memoryStream.ReadByte() == memoryStream2.ReadByte()) ? true : false)
						{
						}
						if (memoryStream.Position == memoryStream.Length)
						{
							return xmlSchemaComplexType;
						}
					}
				}
			}
			finally
			{
				memoryStream?.Close();
				memoryStream2?.Close();
			}
		}
		xs.Add(schemaSerializable);
		return xmlSchemaComplexType;
	}
}
