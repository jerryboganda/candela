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
[XmlRoot("Release_12184DataSet")]
[DesignerCategory("code")]
[HelpKeyword("vs.data.DataSet")]
[XmlSchemaProvider("GetTypedDataSetSchema")]
[ToolboxItem(true)]
public class Release_12184DataSet : DataSet
{
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	public delegate void uspCustomerLedgerReportRowChangeEventHandler(object sender, uspCustomerLedgerReportRowChangeEvent e);

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class uspCustomerLedgerReportDataTable : TypedTableBase<uspCustomerLedgerReportRow>
	{
		private static List<WeakReference> __ENCList = new List<WeakReference>();

		private DataColumn columnVoucherDate;

		private DataColumn columnVoucherType;

		private DataColumn columnReference;

		private DataColumn columnPaymentMode;

		private DataColumn columnCustomerName;

		private DataColumn columnDescription;

		private DataColumn columnOpeningBalance;

		private DataColumn columnNetAmount;

		private DataColumn columnBalanceAmount;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn VoucherDateColumn => columnVoucherDate;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public DataColumn VoucherTypeColumn => columnVoucherType;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public DataColumn ReferenceColumn => columnReference;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn PaymentModeColumn => columnPaymentMode;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public DataColumn CustomerNameColumn => columnCustomerName;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn DescriptionColumn => columnDescription;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public DataColumn OpeningBalanceColumn => columnOpeningBalance;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public DataColumn NetAmountColumn => columnNetAmount;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public DataColumn BalanceAmountColumn => columnBalanceAmount;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[Browsable(false)]
		[DebuggerNonUserCode]
		public int Count => Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public uspCustomerLedgerReportRow this[int index] => (uspCustomerLedgerReportRow)Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[method: DebuggerNonUserCode]
		public event uspCustomerLedgerReportRowChangeEventHandler uspCustomerLedgerReportRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[method: DebuggerNonUserCode]
		public event uspCustomerLedgerReportRowChangeEventHandler uspCustomerLedgerReportRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[method: DebuggerNonUserCode]
		public event uspCustomerLedgerReportRowChangeEventHandler uspCustomerLedgerReportRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[method: DebuggerNonUserCode]
		public event uspCustomerLedgerReportRowChangeEventHandler uspCustomerLedgerReportRowDeleted;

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
		public uspCustomerLedgerReportDataTable()
		{
			__ENCAddToList(this);
			TableName = "uspCustomerLedgerReport";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		internal uspCustomerLedgerReportDataTable(DataTable table)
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

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		protected uspCustomerLedgerReportDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			__ENCAddToList(this);
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public void AdduspCustomerLedgerReportRow(uspCustomerLedgerReportRow row)
		{
			Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public uspCustomerLedgerReportRow AdduspCustomerLedgerReportRow(DateTime VoucherDate, string VoucherType, string Reference, string PaymentMode, string CustomerName, string Description, decimal OpeningBalance, decimal NetAmount, decimal BalanceAmount)
		{
			uspCustomerLedgerReportRow uspCustomerLedgerReportRow2 = (uspCustomerLedgerReportRow)NewRow();
			object[] itemArray = new object[9] { VoucherDate, VoucherType, Reference, PaymentMode, CustomerName, Description, OpeningBalance, NetAmount, BalanceAmount };
			uspCustomerLedgerReportRow2.ItemArray = itemArray;
			Rows.Add(uspCustomerLedgerReportRow2);
			return uspCustomerLedgerReportRow2;
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public override DataTable Clone()
		{
			uspCustomerLedgerReportDataTable uspCustomerLedgerReportDataTable2 = (uspCustomerLedgerReportDataTable)base.Clone();
			uspCustomerLedgerReportDataTable2.InitVars();
			return uspCustomerLedgerReportDataTable2;
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		protected override DataTable CreateInstance()
		{
			return new uspCustomerLedgerReportDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		internal void InitVars()
		{
			columnVoucherDate = base.Columns["VoucherDate"];
			columnVoucherType = base.Columns["VoucherType"];
			columnReference = base.Columns["Reference"];
			columnPaymentMode = base.Columns["PaymentMode"];
			columnCustomerName = base.Columns["CustomerName"];
			columnDescription = base.Columns["Description"];
			columnOpeningBalance = base.Columns["OpeningBalance"];
			columnNetAmount = base.Columns["NetAmount"];
			columnBalanceAmount = base.Columns["BalanceAmount"];
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		private void InitClass()
		{
			columnVoucherDate = new DataColumn("VoucherDate", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnVoucherDate);
			columnVoucherType = new DataColumn("VoucherType", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnVoucherType);
			columnReference = new DataColumn("Reference", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnReference);
			columnPaymentMode = new DataColumn("PaymentMode", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPaymentMode);
			columnCustomerName = new DataColumn("CustomerName", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnCustomerName);
			columnDescription = new DataColumn("Description", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnDescription);
			columnOpeningBalance = new DataColumn("OpeningBalance", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnOpeningBalance);
			columnNetAmount = new DataColumn("NetAmount", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnNetAmount);
			columnBalanceAmount = new DataColumn("BalanceAmount", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnBalanceAmount);
			columnVoucherType.MaxLength = 8;
			columnReference.MaxLength = 30;
			columnPaymentMode.MaxLength = 25;
			columnCustomerName.MaxLength = 500;
			columnDescription.MaxLength = 250;
			columnOpeningBalance.ReadOnly = true;
			columnNetAmount.ReadOnly = true;
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public uspCustomerLedgerReportRow NewuspCustomerLedgerReportRow()
		{
			return (uspCustomerLedgerReportRow)NewRow();
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new uspCustomerLedgerReportRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(uspCustomerLedgerReportRow);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (uspCustomerLedgerReportRowChanged != null)
			{
				uspCustomerLedgerReportRowChanged?.Invoke(this, new uspCustomerLedgerReportRowChangeEvent((uspCustomerLedgerReportRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (uspCustomerLedgerReportRowChanging != null)
			{
				uspCustomerLedgerReportRowChanging?.Invoke(this, new uspCustomerLedgerReportRowChangeEvent((uspCustomerLedgerReportRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (uspCustomerLedgerReportRowDeleted != null)
			{
				uspCustomerLedgerReportRowDeleted?.Invoke(this, new uspCustomerLedgerReportRowChangeEvent((uspCustomerLedgerReportRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (uspCustomerLedgerReportRowDeleting != null)
			{
				uspCustomerLedgerReportRowDeleting?.Invoke(this, new uspCustomerLedgerReportRowChangeEvent((uspCustomerLedgerReportRow)e.Row, e.Action));
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public void RemoveuspCustomerLedgerReportRow(uspCustomerLedgerReportRow row)
		{
			Rows.Remove(row);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			Release_12184DataSet release_12184DataSet = new Release_12184DataSet();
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
			xmlSchemaAttribute.FixedValue = release_12184DataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "uspCustomerLedgerReportDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = release_12184DataSet.GetSchemaSerializable();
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

	public class uspCustomerLedgerReportRow : DataRow
	{
		private uspCustomerLedgerReportDataTable tableuspCustomerLedgerReport;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public DateTime VoucherDate
		{
			get
			{
				try
				{
					return Conversions.ToDate(this[tableuspCustomerLedgerReport.VoucherDateColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'VoucherDate' in table 'uspCustomerLedgerReport' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableuspCustomerLedgerReport.VoucherDateColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public string VoucherType
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableuspCustomerLedgerReport.VoucherTypeColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'VoucherType' in table 'uspCustomerLedgerReport' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableuspCustomerLedgerReport.VoucherTypeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public string Reference
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableuspCustomerLedgerReport.ReferenceColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Reference' in table 'uspCustomerLedgerReport' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableuspCustomerLedgerReport.ReferenceColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public string PaymentMode
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableuspCustomerLedgerReport.PaymentModeColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'PaymentMode' in table 'uspCustomerLedgerReport' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableuspCustomerLedgerReport.PaymentModeColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public string CustomerName
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableuspCustomerLedgerReport.CustomerNameColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'CustomerName' in table 'uspCustomerLedgerReport' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableuspCustomerLedgerReport.CustomerNameColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public string Description
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableuspCustomerLedgerReport.DescriptionColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Description' in table 'uspCustomerLedgerReport' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableuspCustomerLedgerReport.DescriptionColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public decimal OpeningBalance
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tableuspCustomerLedgerReport.OpeningBalanceColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'OpeningBalance' in table 'uspCustomerLedgerReport' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableuspCustomerLedgerReport.OpeningBalanceColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public decimal NetAmount
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tableuspCustomerLedgerReport.NetAmountColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'NetAmount' in table 'uspCustomerLedgerReport' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableuspCustomerLedgerReport.NetAmountColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public decimal BalanceAmount
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tableuspCustomerLedgerReport.BalanceAmountColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'BalanceAmount' in table 'uspCustomerLedgerReport' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableuspCustomerLedgerReport.BalanceAmountColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		internal uspCustomerLedgerReportRow(DataRowBuilder rb)
			: base(rb)
		{
			tableuspCustomerLedgerReport = (uspCustomerLedgerReportDataTable)Table;
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsVoucherDateNull()
		{
			return IsNull(tableuspCustomerLedgerReport.VoucherDateColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public void SetVoucherDateNull()
		{
			this[tableuspCustomerLedgerReport.VoucherDateColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public bool IsVoucherTypeNull()
		{
			return IsNull(tableuspCustomerLedgerReport.VoucherTypeColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public void SetVoucherTypeNull()
		{
			this[tableuspCustomerLedgerReport.VoucherTypeColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsReferenceNull()
		{
			return IsNull(tableuspCustomerLedgerReport.ReferenceColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public void SetReferenceNull()
		{
			this[tableuspCustomerLedgerReport.ReferenceColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsPaymentModeNull()
		{
			return IsNull(tableuspCustomerLedgerReport.PaymentModeColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public void SetPaymentModeNull()
		{
			this[tableuspCustomerLedgerReport.PaymentModeColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsCustomerNameNull()
		{
			return IsNull(tableuspCustomerLedgerReport.CustomerNameColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public void SetCustomerNameNull()
		{
			this[tableuspCustomerLedgerReport.CustomerNameColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public bool IsDescriptionNull()
		{
			return IsNull(tableuspCustomerLedgerReport.DescriptionColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public void SetDescriptionNull()
		{
			this[tableuspCustomerLedgerReport.DescriptionColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsOpeningBalanceNull()
		{
			return IsNull(tableuspCustomerLedgerReport.OpeningBalanceColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public void SetOpeningBalanceNull()
		{
			this[tableuspCustomerLedgerReport.OpeningBalanceColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsNetAmountNull()
		{
			return IsNull(tableuspCustomerLedgerReport.NetAmountColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public void SetNetAmountNull()
		{
			this[tableuspCustomerLedgerReport.NetAmountColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsBalanceAmountNull()
		{
			return IsNull(tableuspCustomerLedgerReport.BalanceAmountColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public void SetBalanceAmountNull()
		{
			this[tableuspCustomerLedgerReport.BalanceAmountColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	public class uspCustomerLedgerReportRowChangeEvent : EventArgs
	{
		private uspCustomerLedgerReportRow eventRow;

		private DataRowAction eventAction;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public uspCustomerLedgerReportRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public uspCustomerLedgerReportRowChangeEvent(uspCustomerLedgerReportRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private uspCustomerLedgerReportDataTable tableuspCustomerLedgerReport;

	private SchemaSerializationMode _schemaSerializationMode;

	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	[Browsable(false)]
	public uspCustomerLedgerReportDataTable uspCustomerLedgerReport => tableuspCustomerLedgerReport;

	[Browsable(true)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
	[DebuggerNonUserCode]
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
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	public new DataTableCollection Tables => base.Tables;

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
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

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	[DebuggerNonUserCode]
	public Release_12184DataSet()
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
	protected Release_12184DataSet(SerializationInfo info, StreamingContext context)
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
			if (dataSet.Tables["uspCustomerLedgerReport"] != null)
			{
				base.Tables.Add(new uspCustomerLedgerReportDataTable(dataSet.Tables["uspCustomerLedgerReport"]));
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

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	protected override void InitializeDerivedDataSet()
	{
		BeginInit();
		InitClass();
		EndInit();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	public override DataSet Clone()
	{
		Release_12184DataSet release_12184DataSet = (Release_12184DataSet)base.Clone();
		release_12184DataSet.InitVars();
		release_12184DataSet.SchemaSerializationMode = SchemaSerializationMode;
		return release_12184DataSet;
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	[DebuggerNonUserCode]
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

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	protected override void ReadXmlSerializable(XmlReader reader)
	{
		if (DetermineSchemaSerializationMode(reader) == SchemaSerializationMode.IncludeSchema)
		{
			Reset();
			DataSet dataSet = new DataSet();
			dataSet.ReadXml(reader);
			if (dataSet.Tables["uspCustomerLedgerReport"] != null)
			{
				base.Tables.Add(new uspCustomerLedgerReportDataTable(dataSet.Tables["uspCustomerLedgerReport"]));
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

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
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

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	internal void InitVars(bool initTable)
	{
		tableuspCustomerLedgerReport = (uspCustomerLedgerReportDataTable)base.Tables["uspCustomerLedgerReport"];
		if (initTable && tableuspCustomerLedgerReport != null)
		{
			tableuspCustomerLedgerReport.InitVars();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	private void InitClass()
	{
		DataSetName = "Release_12184DataSet";
		Prefix = "";
		Namespace = "http://tempuri.org/Release_12184DataSet.xsd";
		EnforceConstraints = true;
		SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
		tableuspCustomerLedgerReport = new uspCustomerLedgerReportDataTable();
		base.Tables.Add(tableuspCustomerLedgerReport);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	private bool ShouldSerializeuspCustomerLedgerReport()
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
		Release_12184DataSet release_12184DataSet = new Release_12184DataSet();
		XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
		XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
		XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
		xmlSchemaAny.Namespace = release_12184DataSet.Namespace;
		xmlSchemaSequence.Items.Add(xmlSchemaAny);
		xmlSchemaComplexType.Particle = xmlSchemaSequence;
		XmlSchema schemaSerializable = release_12184DataSet.GetSchemaSerializable();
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
