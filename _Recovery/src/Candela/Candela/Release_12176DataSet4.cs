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
[XmlRoot("Release_12176DataSet4")]
[XmlSchemaProvider("GetTypedDataSetSchema")]
[DesignerCategory("code")]
[HelpKeyword("vs.data.DataSet")]
[ToolboxItem(true)]
public class Release_12176DataSet4 : DataSet
{
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "17.0.0.0")]
	public delegate void SpStrRequestReportRowChangeEventHandler(object sender, SpStrRequestReportRowChangeEvent e);

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class SpStrRequestReportDataTable : TypedTableBase<SpStrRequestReportRow>
	{
		private static List<WeakReference> __ENCList = new List<WeakReference>();

		private DataColumn columnSTR_NO;

		private DataColumn columnproduct_code;

		private DataColumn columnProduct_Name;

		private DataColumn columnSTR_Qty;

		private DataColumn columnproduct_item_id;

		private DataColumn columnstr_date;

		private DataColumn columnisreceive;

		private DataColumn columnShop_STR_Status;

		private DataColumn columnSTR_req_comments;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "17.0.0.0")]
		public DataColumn STR_NOColumn => columnSTR_NO;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "17.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn product_codeColumn => columnproduct_code;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "17.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn Product_NameColumn => columnProduct_Name;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "17.0.0.0")]
		public DataColumn STR_QtyColumn => columnSTR_Qty;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "17.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn product_item_idColumn => columnproduct_item_id;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "17.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn str_dateColumn => columnstr_date;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "17.0.0.0")]
		public DataColumn isreceiveColumn => columnisreceive;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "17.0.0.0")]
		public DataColumn Shop_STR_StatusColumn => columnShop_STR_Status;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "17.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn STR_req_commentsColumn => columnSTR_req_comments;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "17.0.0.0")]
		[Browsable(false)]
		public int Count => Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "17.0.0.0")]
		public SpStrRequestReportRow this[int index] => (SpStrRequestReportRow)Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "17.0.0.0")]
		[method: DebuggerNonUserCode]
		public event SpStrRequestReportRowChangeEventHandler SpStrRequestReportRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "17.0.0.0")]
		[method: DebuggerNonUserCode]
		public event SpStrRequestReportRowChangeEventHandler SpStrRequestReportRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "17.0.0.0")]
		[method: DebuggerNonUserCode]
		public event SpStrRequestReportRowChangeEventHandler SpStrRequestReportRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "17.0.0.0")]
		[method: DebuggerNonUserCode]
		public event SpStrRequestReportRowChangeEventHandler SpStrRequestReportRowDeleted;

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

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "17.0.0.0")]
		[DebuggerNonUserCode]
		public SpStrRequestReportDataTable()
		{
			__ENCAddToList(this);
			TableName = "SpStrRequestReport";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "17.0.0.0")]
		internal SpStrRequestReportDataTable(DataTable table)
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

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "17.0.0.0")]
		[DebuggerNonUserCode]
		protected SpStrRequestReportDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			__ENCAddToList(this);
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "17.0.0.0")]
		public void AddSpStrRequestReportRow(SpStrRequestReportRow row)
		{
			Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "17.0.0.0")]
		public SpStrRequestReportRow AddSpStrRequestReportRow(int STR_NO, string product_code, string Product_Name, decimal STR_Qty, int product_item_id, DateTime str_date, bool isreceive, bool Shop_STR_Status, string STR_req_comments)
		{
			SpStrRequestReportRow spStrRequestReportRow = (SpStrRequestReportRow)NewRow();
			object[] itemArray = new object[9] { STR_NO, product_code, Product_Name, STR_Qty, product_item_id, str_date, isreceive, Shop_STR_Status, STR_req_comments };
			spStrRequestReportRow.ItemArray = itemArray;
			Rows.Add(spStrRequestReportRow);
			return spStrRequestReportRow;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "17.0.0.0")]
		public override DataTable Clone()
		{
			SpStrRequestReportDataTable spStrRequestReportDataTable = (SpStrRequestReportDataTable)base.Clone();
			spStrRequestReportDataTable.InitVars();
			return spStrRequestReportDataTable;
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "17.0.0.0")]
		[DebuggerNonUserCode]
		protected override DataTable CreateInstance()
		{
			return new SpStrRequestReportDataTable();
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "17.0.0.0")]
		[DebuggerNonUserCode]
		internal void InitVars()
		{
			columnSTR_NO = base.Columns["STR_NO"];
			columnproduct_code = base.Columns["product_code"];
			columnProduct_Name = base.Columns["Product_Name"];
			columnSTR_Qty = base.Columns["STR_Qty"];
			columnproduct_item_id = base.Columns["product_item_id"];
			columnstr_date = base.Columns["str_date"];
			columnisreceive = base.Columns["isreceive"];
			columnShop_STR_Status = base.Columns["Shop_STR_Status"];
			columnSTR_req_comments = base.Columns["STR_req_comments"];
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "17.0.0.0")]
		[DebuggerNonUserCode]
		private void InitClass()
		{
			columnSTR_NO = new DataColumn("STR_NO", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnSTR_NO);
			columnproduct_code = new DataColumn("product_code", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnproduct_code);
			columnProduct_Name = new DataColumn("Product_Name", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnProduct_Name);
			columnSTR_Qty = new DataColumn("STR_Qty", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnSTR_Qty);
			columnproduct_item_id = new DataColumn("product_item_id", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnproduct_item_id);
			columnstr_date = new DataColumn("str_date", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnstr_date);
			columnisreceive = new DataColumn("isreceive", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnisreceive);
			columnShop_STR_Status = new DataColumn("Shop_STR_Status", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnShop_STR_Status);
			columnSTR_req_comments = new DataColumn("STR_req_comments", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnSTR_req_comments);
			columnproduct_code.ReadOnly = true;
			columnproduct_code.MaxLength = 152;
			columnProduct_Name.MaxLength = 250;
			columnSTR_req_comments.MaxLength = 500;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "17.0.0.0")]
		public SpStrRequestReportRow NewSpStrRequestReportRow()
		{
			return (SpStrRequestReportRow)NewRow();
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "17.0.0.0")]
		[DebuggerNonUserCode]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new SpStrRequestReportRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "17.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(SpStrRequestReportRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "17.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (SpStrRequestReportRowChanged != null)
			{
				SpStrRequestReportRowChanged?.Invoke(this, new SpStrRequestReportRowChangeEvent((SpStrRequestReportRow)e.Row, e.Action));
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "17.0.0.0")]
		[DebuggerNonUserCode]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (SpStrRequestReportRowChanging != null)
			{
				SpStrRequestReportRowChanging?.Invoke(this, new SpStrRequestReportRowChangeEvent((SpStrRequestReportRow)e.Row, e.Action));
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "17.0.0.0")]
		[DebuggerNonUserCode]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (SpStrRequestReportRowDeleted != null)
			{
				SpStrRequestReportRowDeleted?.Invoke(this, new SpStrRequestReportRowChangeEvent((SpStrRequestReportRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "17.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (SpStrRequestReportRowDeleting != null)
			{
				SpStrRequestReportRowDeleting?.Invoke(this, new SpStrRequestReportRowChangeEvent((SpStrRequestReportRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "17.0.0.0")]
		public void RemoveSpStrRequestReportRow(SpStrRequestReportRow row)
		{
			Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "17.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			Release_12176DataSet4 release_12176DataSet = new Release_12176DataSet4();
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
			xmlSchemaAttribute.FixedValue = release_12176DataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "SpStrRequestReportDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = release_12176DataSet.GetSchemaSerializable();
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

	public class SpStrRequestReportRow : DataRow
	{
		private SpStrRequestReportDataTable tableSpStrRequestReport;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "17.0.0.0")]
		[DebuggerNonUserCode]
		public int STR_NO
		{
			get
			{
				try
				{
					return Conversions.ToInteger(this[tableSpStrRequestReport.STR_NOColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'STR_NO' in table 'SpStrRequestReport' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableSpStrRequestReport.STR_NOColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "17.0.0.0")]
		public string product_code
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableSpStrRequestReport.product_codeColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'product_code' in table 'SpStrRequestReport' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableSpStrRequestReport.product_codeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "17.0.0.0")]
		public string Product_Name
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableSpStrRequestReport.Product_NameColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Product_Name' in table 'SpStrRequestReport' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableSpStrRequestReport.Product_NameColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "17.0.0.0")]
		public decimal STR_Qty
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tableSpStrRequestReport.STR_QtyColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'STR_Qty' in table 'SpStrRequestReport' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableSpStrRequestReport.STR_QtyColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "17.0.0.0")]
		[DebuggerNonUserCode]
		public int product_item_id
		{
			get
			{
				try
				{
					return Conversions.ToInteger(this[tableSpStrRequestReport.product_item_idColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'product_item_id' in table 'SpStrRequestReport' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableSpStrRequestReport.product_item_idColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "17.0.0.0")]
		public DateTime str_date
		{
			get
			{
				try
				{
					return Conversions.ToDate(this[tableSpStrRequestReport.str_dateColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'str_date' in table 'SpStrRequestReport' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableSpStrRequestReport.str_dateColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "17.0.0.0")]
		[DebuggerNonUserCode]
		public bool isreceive
		{
			get
			{
				try
				{
					return Conversions.ToBoolean(this[tableSpStrRequestReport.isreceiveColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'isreceive' in table 'SpStrRequestReport' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableSpStrRequestReport.isreceiveColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "17.0.0.0")]
		public bool Shop_STR_Status
		{
			get
			{
				try
				{
					return Conversions.ToBoolean(this[tableSpStrRequestReport.Shop_STR_StatusColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Shop_STR_Status' in table 'SpStrRequestReport' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableSpStrRequestReport.Shop_STR_StatusColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "17.0.0.0")]
		public string STR_req_comments
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableSpStrRequestReport.STR_req_commentsColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'STR_req_comments' in table 'SpStrRequestReport' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableSpStrRequestReport.STR_req_commentsColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "17.0.0.0")]
		[DebuggerNonUserCode]
		internal SpStrRequestReportRow(DataRowBuilder rb)
			: base(rb)
		{
			tableSpStrRequestReport = (SpStrRequestReportDataTable)Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "17.0.0.0")]
		public bool IsSTR_NONull()
		{
			return IsNull(tableSpStrRequestReport.STR_NOColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "17.0.0.0")]
		[DebuggerNonUserCode]
		public void SetSTR_NONull()
		{
			this[tableSpStrRequestReport.STR_NOColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "17.0.0.0")]
		[DebuggerNonUserCode]
		public bool Isproduct_codeNull()
		{
			return IsNull(tableSpStrRequestReport.product_codeColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "17.0.0.0")]
		public void Setproduct_codeNull()
		{
			this[tableSpStrRequestReport.product_codeColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "17.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsProduct_NameNull()
		{
			return IsNull(tableSpStrRequestReport.Product_NameColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "17.0.0.0")]
		[DebuggerNonUserCode]
		public void SetProduct_NameNull()
		{
			this[tableSpStrRequestReport.Product_NameColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "17.0.0.0")]
		public bool IsSTR_QtyNull()
		{
			return IsNull(tableSpStrRequestReport.STR_QtyColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "17.0.0.0")]
		public void SetSTR_QtyNull()
		{
			this[tableSpStrRequestReport.STR_QtyColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "17.0.0.0")]
		[DebuggerNonUserCode]
		public bool Isproduct_item_idNull()
		{
			return IsNull(tableSpStrRequestReport.product_item_idColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "17.0.0.0")]
		public void Setproduct_item_idNull()
		{
			this[tableSpStrRequestReport.product_item_idColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "17.0.0.0")]
		[DebuggerNonUserCode]
		public bool Isstr_dateNull()
		{
			return IsNull(tableSpStrRequestReport.str_dateColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "17.0.0.0")]
		public void Setstr_dateNull()
		{
			this[tableSpStrRequestReport.str_dateColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "17.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsisreceiveNull()
		{
			return IsNull(tableSpStrRequestReport.isreceiveColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "17.0.0.0")]
		public void SetisreceiveNull()
		{
			this[tableSpStrRequestReport.isreceiveColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "17.0.0.0")]
		public bool IsShop_STR_StatusNull()
		{
			return IsNull(tableSpStrRequestReport.Shop_STR_StatusColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "17.0.0.0")]
		[DebuggerNonUserCode]
		public void SetShop_STR_StatusNull()
		{
			this[tableSpStrRequestReport.Shop_STR_StatusColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "17.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsSTR_req_commentsNull()
		{
			return IsNull(tableSpStrRequestReport.STR_req_commentsColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "17.0.0.0")]
		public void SetSTR_req_commentsNull()
		{
			this[tableSpStrRequestReport.STR_req_commentsColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "17.0.0.0")]
	public class SpStrRequestReportRowChangeEvent : EventArgs
	{
		private SpStrRequestReportRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "17.0.0.0")]
		public SpStrRequestReportRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "17.0.0.0")]
		public DataRowAction Action => eventAction;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "17.0.0.0")]
		[DebuggerNonUserCode]
		public SpStrRequestReportRowChangeEvent(SpStrRequestReportRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private SpStrRequestReportDataTable tableSpStrRequestReport;

	private SchemaSerializationMode _schemaSerializationMode;

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "17.0.0.0")]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[Browsable(false)]
	public SpStrRequestReportDataTable SpStrRequestReport => tableSpStrRequestReport;

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "17.0.0.0")]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
	[Browsable(true)]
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

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "17.0.0.0")]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public new DataTableCollection Tables => base.Tables;

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "17.0.0.0")]
	[DebuggerNonUserCode]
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

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "17.0.0.0")]
	[DebuggerNonUserCode]
	public Release_12176DataSet4()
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

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "17.0.0.0")]
	protected Release_12176DataSet4(SerializationInfo info, StreamingContext context)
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
			if (dataSet.Tables["SpStrRequestReport"] != null)
			{
				base.Tables.Add(new SpStrRequestReportDataTable(dataSet.Tables["SpStrRequestReport"]));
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

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "17.0.0.0")]
	[DebuggerNonUserCode]
	protected override void InitializeDerivedDataSet()
	{
		BeginInit();
		InitClass();
		EndInit();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "17.0.0.0")]
	public override DataSet Clone()
	{
		Release_12176DataSet4 release_12176DataSet = (Release_12176DataSet4)base.Clone();
		release_12176DataSet.InitVars();
		release_12176DataSet.SchemaSerializationMode = SchemaSerializationMode;
		return release_12176DataSet;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "17.0.0.0")]
	protected override bool ShouldSerializeTables()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "17.0.0.0")]
	protected override bool ShouldSerializeRelations()
	{
		return false;
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "17.0.0.0")]
	[DebuggerNonUserCode]
	protected override void ReadXmlSerializable(XmlReader reader)
	{
		if (DetermineSchemaSerializationMode(reader) == SchemaSerializationMode.IncludeSchema)
		{
			Reset();
			DataSet dataSet = new DataSet();
			dataSet.ReadXml(reader);
			if (dataSet.Tables["SpStrRequestReport"] != null)
			{
				base.Tables.Add(new SpStrRequestReportDataTable(dataSet.Tables["SpStrRequestReport"]));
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

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "17.0.0.0")]
	[DebuggerNonUserCode]
	protected override XmlSchema GetSchemaSerializable()
	{
		MemoryStream memoryStream = new MemoryStream();
		WriteXmlSchema(new XmlTextWriter(memoryStream, null));
		memoryStream.Position = 0L;
		return XmlSchema.Read(new XmlTextReader(memoryStream), null);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "17.0.0.0")]
	internal void InitVars()
	{
		InitVars(initTable: true);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "17.0.0.0")]
	internal void InitVars(bool initTable)
	{
		tableSpStrRequestReport = (SpStrRequestReportDataTable)base.Tables["SpStrRequestReport"];
		if (initTable && tableSpStrRequestReport != null)
		{
			tableSpStrRequestReport.InitVars();
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "17.0.0.0")]
	[DebuggerNonUserCode]
	private void InitClass()
	{
		DataSetName = "Release_12176DataSet4";
		Prefix = "";
		Namespace = "http://tempuri.org/Release_12176DataSet4.xsd";
		EnforceConstraints = true;
		SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
		tableSpStrRequestReport = new SpStrRequestReportDataTable();
		base.Tables.Add(tableSpStrRequestReport);
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "17.0.0.0")]
	[DebuggerNonUserCode]
	private bool ShouldSerializeSpStrRequestReport()
	{
		return false;
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "17.0.0.0")]
	[DebuggerNonUserCode]
	private void SchemaChanged(object sender, CollectionChangeEventArgs e)
	{
		if (e.Action == CollectionChangeAction.Remove)
		{
			InitVars();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "17.0.0.0")]
	public static XmlSchemaComplexType GetTypedDataSetSchema(XmlSchemaSet xs)
	{
		Release_12176DataSet4 release_12176DataSet = new Release_12176DataSet4();
		XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
		XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
		XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
		xmlSchemaAny.Namespace = release_12176DataSet.Namespace;
		xmlSchemaSequence.Items.Add(xmlSchemaAny);
		xmlSchemaComplexType.Particle = xmlSchemaSequence;
		XmlSchema schemaSerializable = release_12176DataSet.GetSchemaSerializable();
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
