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

/// <summary>
/// Represents a strongly typed in-memory cache of data.
/// </summary>
[Serializable]
[DesignerCategory("code")]
[ToolboxItem(true)]
[HelpKeyword("vs.data.DataSet")]
[XmlSchemaProvider("GetTypedDataSetSchema")]
[XmlRoot("Release_12030DataSet6")]
public class Release_12030DataSet6 : DataSet
{
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void spPOSCashDetailsRowChangeEventHandler(object sender, spPOSCashDetailsRowChangeEvent e);

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class spPOSCashDetailsDataTable : TypedTableBase<spPOSCashDetailsRow>
	{
		private static List<WeakReference> __ENCList = new List<WeakReference>();

		private DataColumn columnPOSCode;

		private DataColumn columnOpening;

		private DataColumn columnReceived;

		private DataColumn columnSales;

		private DataColumn columnSkimmed;

		private DataColumn columnSubmitted;

		private DataColumn columnSystemCash;

		private DataColumn columnPhysicalCash;

		private DataColumn columnDifference;

		private DataColumn columnNetCashSale;

		private DataColumn columnNetCardSale;

		private DataColumn columnCreditSale;

		private DataColumn columnCustomerFeeCash;

		private DataColumn columnCustomerFeeCard;

		private DataColumn _columnC_CCommission;

		private DataColumn columnOpeningBalance;

		private DataColumn _columnNetC_C_CustomerSales;

		private DataColumn _columnReceivedagainstC_C;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn POSCodeColumn => columnPOSCode;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn OpeningColumn => columnOpening;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn ReceivedColumn => columnReceived;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn SalesColumn => columnSales;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn SkimmedColumn => columnSkimmed;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn SubmittedColumn => columnSubmitted;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn SystemCashColumn => columnSystemCash;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn PhysicalCashColumn => columnPhysicalCash;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn DifferenceColumn => columnDifference;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn NetCashSaleColumn => columnNetCashSale;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn NetCardSaleColumn => columnNetCardSale;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn CreditSaleColumn => columnCreditSale;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn CustomerFeeCashColumn => columnCustomerFeeCash;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn CustomerFeeCardColumn => columnCustomerFeeCard;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn _C_CCommissionColumn => _columnC_CCommission;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn OpeningBalanceColumn => columnOpeningBalance;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn _NetC_C_CustomerSalesColumn => _columnNetC_C_CustomerSales;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn _ReceivedagainstC_CColumn => _columnReceivedagainstC_C;

		[Browsable(false)]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public int Count => Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public spPOSCashDetailsRow this[int index] => (spPOSCashDetailsRow)Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[method: DebuggerNonUserCode]
		public event spPOSCashDetailsRowChangeEventHandler spPOSCashDetailsRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[method: DebuggerNonUserCode]
		public event spPOSCashDetailsRowChangeEventHandler spPOSCashDetailsRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[method: DebuggerNonUserCode]
		public event spPOSCashDetailsRowChangeEventHandler spPOSCashDetailsRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[method: DebuggerNonUserCode]
		public event spPOSCashDetailsRowChangeEventHandler spPOSCashDetailsRowDeleted;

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

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public spPOSCashDetailsDataTable()
		{
			__ENCAddToList(this);
			TableName = "spPOSCashDetails";
			BeginInit();
			InitClass();
			EndInit();
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		internal spPOSCashDetailsDataTable(DataTable table)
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
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected spPOSCashDetailsDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			__ENCAddToList(this);
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddspPOSCashDetailsRow(spPOSCashDetailsRow row)
		{
			Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public spPOSCashDetailsRow AddspPOSCashDetailsRow(string POSCode, decimal Opening, decimal Received, decimal Sales, decimal Skimmed, decimal Submitted, decimal SystemCash, decimal PhysicalCash, decimal Difference, decimal NetCashSale, decimal NetCardSale, decimal CreditSale, decimal CustomerFeeCash, decimal CustomerFeeCard, decimal _C_CCommission, decimal OpeningBalance, decimal _NetC_C_CustomerSales, decimal _ReceivedagainstC_C)
		{
			spPOSCashDetailsRow spPOSCashDetailsRow2 = (spPOSCashDetailsRow)NewRow();
			object[] itemArray = new object[18]
			{
				POSCode, Opening, Received, Sales, Skimmed, Submitted, SystemCash, PhysicalCash, Difference, NetCashSale,
				NetCardSale, CreditSale, CustomerFeeCash, CustomerFeeCard, _C_CCommission, OpeningBalance, _NetC_C_CustomerSales, _ReceivedagainstC_C
			};
			spPOSCashDetailsRow2.ItemArray = itemArray;
			Rows.Add(spPOSCashDetailsRow2);
			return spPOSCashDetailsRow2;
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public override DataTable Clone()
		{
			spPOSCashDetailsDataTable spPOSCashDetailsDataTable2 = (spPOSCashDetailsDataTable)base.Clone();
			spPOSCashDetailsDataTable2.InitVars();
			return spPOSCashDetailsDataTable2;
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		protected override DataTable CreateInstance()
		{
			return new spPOSCashDetailsDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnPOSCode = base.Columns["POSCode"];
			columnOpening = base.Columns["Opening"];
			columnReceived = base.Columns["Received"];
			columnSales = base.Columns["Sales"];
			columnSkimmed = base.Columns["Skimmed"];
			columnSubmitted = base.Columns["Submitted"];
			columnSystemCash = base.Columns["SystemCash"];
			columnPhysicalCash = base.Columns["PhysicalCash"];
			columnDifference = base.Columns["Difference"];
			columnNetCashSale = base.Columns["NetCashSale"];
			columnNetCardSale = base.Columns["NetCardSale"];
			columnCreditSale = base.Columns["CreditSale"];
			columnCustomerFeeCash = base.Columns["CustomerFeeCash"];
			columnCustomerFeeCard = base.Columns["CustomerFeeCard"];
			_columnC_CCommission = base.Columns["C.CCommission"];
			columnOpeningBalance = base.Columns["OpeningBalance"];
			_columnNetC_C_CustomerSales = base.Columns["NetC.C.CustomerSales"];
			_columnReceivedagainstC_C = base.Columns["ReceivedagainstC.C"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnPOSCode = new DataColumn("POSCode", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPOSCode);
			columnOpening = new DataColumn("Opening", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnOpening);
			columnReceived = new DataColumn("Received", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnReceived);
			columnSales = new DataColumn("Sales", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnSales);
			columnSkimmed = new DataColumn("Skimmed", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnSkimmed);
			columnSubmitted = new DataColumn("Submitted", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnSubmitted);
			columnSystemCash = new DataColumn("SystemCash", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnSystemCash);
			columnPhysicalCash = new DataColumn("PhysicalCash", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnPhysicalCash);
			columnDifference = new DataColumn("Difference", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnDifference);
			columnNetCashSale = new DataColumn("NetCashSale", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnNetCashSale);
			columnNetCardSale = new DataColumn("NetCardSale", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnNetCardSale);
			columnCreditSale = new DataColumn("CreditSale", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnCreditSale);
			columnCustomerFeeCash = new DataColumn("CustomerFeeCash", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnCustomerFeeCash);
			columnCustomerFeeCard = new DataColumn("CustomerFeeCard", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnCustomerFeeCard);
			_columnC_CCommission = new DataColumn("C.CCommission", typeof(decimal), null, MappingType.Element);
			_columnC_CCommission.ExtendedProperties.Add("Generator_ColumnVarNameInTable", "_columnC_CCommission");
			_columnC_CCommission.ExtendedProperties.Add("Generator_UserColumnName", "C.CCommission");
			base.Columns.Add(_columnC_CCommission);
			columnOpeningBalance = new DataColumn("OpeningBalance", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnOpeningBalance);
			_columnNetC_C_CustomerSales = new DataColumn("NetC.C.CustomerSales", typeof(decimal), null, MappingType.Element);
			_columnNetC_C_CustomerSales.ExtendedProperties.Add("Generator_ColumnVarNameInTable", "_columnNetC_C_CustomerSales");
			_columnNetC_C_CustomerSales.ExtendedProperties.Add("Generator_UserColumnName", "NetC.C.CustomerSales");
			base.Columns.Add(_columnNetC_C_CustomerSales);
			_columnReceivedagainstC_C = new DataColumn("ReceivedagainstC.C", typeof(decimal), null, MappingType.Element);
			_columnReceivedagainstC_C.ExtendedProperties.Add("Generator_ColumnVarNameInTable", "_columnReceivedagainstC_C");
			_columnReceivedagainstC_C.ExtendedProperties.Add("Generator_UserColumnName", "ReceivedagainstC.C");
			base.Columns.Add(_columnReceivedagainstC_C);
			columnPOSCode.MaxLength = 50;
			columnSystemCash.ReadOnly = true;
			columnNetCashSale.ReadOnly = true;
			columnNetCardSale.ReadOnly = true;
			columnCreditSale.ReadOnly = true;
			columnCustomerFeeCash.ReadOnly = true;
			columnCustomerFeeCard.ReadOnly = true;
			_columnC_CCommission.ReadOnly = true;
			columnOpeningBalance.ReadOnly = true;
			_columnNetC_C_CustomerSales.ReadOnly = true;
			_columnReceivedagainstC_C.ReadOnly = true;
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public spPOSCashDetailsRow NewspPOSCashDetailsRow()
		{
			return (spPOSCashDetailsRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new spPOSCashDetailsRow(builder);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		protected override Type GetRowType()
		{
			return typeof(spPOSCashDetailsRow);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (spPOSCashDetailsRowChanged != null)
			{
				spPOSCashDetailsRowChanged?.Invoke(this, new spPOSCashDetailsRowChangeEvent((spPOSCashDetailsRow)e.Row, e.Action));
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (spPOSCashDetailsRowChanging != null)
			{
				spPOSCashDetailsRowChanging?.Invoke(this, new spPOSCashDetailsRowChangeEvent((spPOSCashDetailsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (spPOSCashDetailsRowDeleted != null)
			{
				spPOSCashDetailsRowDeleted?.Invoke(this, new spPOSCashDetailsRowChangeEvent((spPOSCashDetailsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (spPOSCashDetailsRowDeleting != null)
			{
				spPOSCashDetailsRowDeleting?.Invoke(this, new spPOSCashDetailsRowChangeEvent((spPOSCashDetailsRow)e.Row, e.Action));
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void RemovespPOSCashDetailsRow(spPOSCashDetailsRow row)
		{
			Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			Release_12030DataSet6 release_12030DataSet = new Release_12030DataSet6();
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
			xmlSchemaAttribute.FixedValue = release_12030DataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "spPOSCashDetailsDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = release_12030DataSet.GetSchemaSerializable();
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

	/// <summary>
	/// Represents strongly named DataRow class.
	/// </summary>
	public class spPOSCashDetailsRow : DataRow
	{
		private spPOSCashDetailsDataTable tablespPOSCashDetails;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string POSCode
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespPOSCashDetails.POSCodeColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'POSCode' in table 'spPOSCashDetails' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespPOSCashDetails.POSCodeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal Opening
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablespPOSCashDetails.OpeningColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Opening' in table 'spPOSCashDetails' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespPOSCashDetails.OpeningColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public decimal Received
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablespPOSCashDetails.ReceivedColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Received' in table 'spPOSCashDetails' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespPOSCashDetails.ReceivedColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public decimal Sales
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablespPOSCashDetails.SalesColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Sales' in table 'spPOSCashDetails' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespPOSCashDetails.SalesColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public decimal Skimmed
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablespPOSCashDetails.SkimmedColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Skimmed' in table 'spPOSCashDetails' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespPOSCashDetails.SkimmedColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public decimal Submitted
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablespPOSCashDetails.SubmittedColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Submitted' in table 'spPOSCashDetails' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespPOSCashDetails.SubmittedColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public decimal SystemCash
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablespPOSCashDetails.SystemCashColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'SystemCash' in table 'spPOSCashDetails' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespPOSCashDetails.SystemCashColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal PhysicalCash
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablespPOSCashDetails.PhysicalCashColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'PhysicalCash' in table 'spPOSCashDetails' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespPOSCashDetails.PhysicalCashColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public decimal Difference
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablespPOSCashDetails.DifferenceColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Difference' in table 'spPOSCashDetails' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespPOSCashDetails.DifferenceColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal NetCashSale
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablespPOSCashDetails.NetCashSaleColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'NetCashSale' in table 'spPOSCashDetails' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespPOSCashDetails.NetCashSaleColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal NetCardSale
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablespPOSCashDetails.NetCardSaleColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'NetCardSale' in table 'spPOSCashDetails' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespPOSCashDetails.NetCardSaleColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public decimal CreditSale
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablespPOSCashDetails.CreditSaleColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'CreditSale' in table 'spPOSCashDetails' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespPOSCashDetails.CreditSaleColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public decimal CustomerFeeCash
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablespPOSCashDetails.CustomerFeeCashColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'CustomerFeeCash' in table 'spPOSCashDetails' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespPOSCashDetails.CustomerFeeCashColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal CustomerFeeCard
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablespPOSCashDetails.CustomerFeeCardColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'CustomerFeeCard' in table 'spPOSCashDetails' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespPOSCashDetails.CustomerFeeCardColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal _C_CCommission
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablespPOSCashDetails._C_CCommissionColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'C.CCommission' in table 'spPOSCashDetails' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespPOSCashDetails._C_CCommissionColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public decimal OpeningBalance
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablespPOSCashDetails.OpeningBalanceColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'OpeningBalance' in table 'spPOSCashDetails' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespPOSCashDetails.OpeningBalanceColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public decimal _NetC_C_CustomerSales
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablespPOSCashDetails._NetC_C_CustomerSalesColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'NetC.C.CustomerSales' in table 'spPOSCashDetails' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespPOSCashDetails._NetC_C_CustomerSalesColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal _ReceivedagainstC_C
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablespPOSCashDetails._ReceivedagainstC_CColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'ReceivedagainstC.C' in table 'spPOSCashDetails' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespPOSCashDetails._ReceivedagainstC_CColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal spPOSCashDetailsRow(DataRowBuilder rb)
			: base(rb)
		{
			tablespPOSCashDetails = (spPOSCashDetailsDataTable)Table;
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsPOSCodeNull()
		{
			return IsNull(tablespPOSCashDetails.POSCodeColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPOSCodeNull()
		{
			this[tablespPOSCashDetails.POSCodeColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsOpeningNull()
		{
			return IsNull(tablespPOSCashDetails.OpeningColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetOpeningNull()
		{
			this[tablespPOSCashDetails.OpeningColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsReceivedNull()
		{
			return IsNull(tablespPOSCashDetails.ReceivedColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetReceivedNull()
		{
			this[tablespPOSCashDetails.ReceivedColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsSalesNull()
		{
			return IsNull(tablespPOSCashDetails.SalesColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetSalesNull()
		{
			this[tablespPOSCashDetails.SalesColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsSkimmedNull()
		{
			return IsNull(tablespPOSCashDetails.SkimmedColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetSkimmedNull()
		{
			this[tablespPOSCashDetails.SkimmedColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsSubmittedNull()
		{
			return IsNull(tablespPOSCashDetails.SubmittedColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetSubmittedNull()
		{
			this[tablespPOSCashDetails.SubmittedColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsSystemCashNull()
		{
			return IsNull(tablespPOSCashDetails.SystemCashColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetSystemCashNull()
		{
			this[tablespPOSCashDetails.SystemCashColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsPhysicalCashNull()
		{
			return IsNull(tablespPOSCashDetails.PhysicalCashColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPhysicalCashNull()
		{
			this[tablespPOSCashDetails.PhysicalCashColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsDifferenceNull()
		{
			return IsNull(tablespPOSCashDetails.DifferenceColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetDifferenceNull()
		{
			this[tablespPOSCashDetails.DifferenceColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsNetCashSaleNull()
		{
			return IsNull(tablespPOSCashDetails.NetCashSaleColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetNetCashSaleNull()
		{
			this[tablespPOSCashDetails.NetCashSaleColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsNetCardSaleNull()
		{
			return IsNull(tablespPOSCashDetails.NetCardSaleColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetNetCardSaleNull()
		{
			this[tablespPOSCashDetails.NetCardSaleColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsCreditSaleNull()
		{
			return IsNull(tablespPOSCashDetails.CreditSaleColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetCreditSaleNull()
		{
			this[tablespPOSCashDetails.CreditSaleColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCustomerFeeCashNull()
		{
			return IsNull(tablespPOSCashDetails.CustomerFeeCashColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetCustomerFeeCashNull()
		{
			this[tablespPOSCashDetails.CustomerFeeCashColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsCustomerFeeCardNull()
		{
			return IsNull(tablespPOSCashDetails.CustomerFeeCardColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetCustomerFeeCardNull()
		{
			this[tablespPOSCashDetails.CustomerFeeCardColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool Is_C_CCommissionNull()
		{
			return IsNull(tablespPOSCashDetails._C_CCommissionColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void Set_C_CCommissionNull()
		{
			this[tablespPOSCashDetails._C_CCommissionColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsOpeningBalanceNull()
		{
			return IsNull(tablespPOSCashDetails.OpeningBalanceColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetOpeningBalanceNull()
		{
			this[tablespPOSCashDetails.OpeningBalanceColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool Is_NetC_C_CustomerSalesNull()
		{
			return IsNull(tablespPOSCashDetails._NetC_C_CustomerSalesColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void Set_NetC_C_CustomerSalesNull()
		{
			this[tablespPOSCashDetails._NetC_C_CustomerSalesColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool Is_ReceivedagainstC_CNull()
		{
			return IsNull(tablespPOSCashDetails._ReceivedagainstC_CColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void Set_ReceivedagainstC_CNull()
		{
			this[tablespPOSCashDetails._ReceivedagainstC_CColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class spPOSCashDetailsRowChangeEvent : EventArgs
	{
		private spPOSCashDetailsRow eventRow;

		private DataRowAction eventAction;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public spPOSCashDetailsRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public spPOSCashDetailsRowChangeEvent(spPOSCashDetailsRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private spPOSCashDetailsDataTable tablespPOSCashDetails;

	private SchemaSerializationMode _schemaSerializationMode;

	[Browsable(false)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[DebuggerNonUserCode]
	public spPOSCashDetailsDataTable spPOSCashDetails => tablespPOSCashDetails;

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	[DebuggerNonUserCode]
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

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[DebuggerNonUserCode]
	public new DataTableCollection Tables => base.Tables;

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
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

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public Release_12030DataSet6()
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

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	[DebuggerNonUserCode]
	protected Release_12030DataSet6(SerializationInfo info, StreamingContext context)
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
			if (dataSet.Tables["spPOSCashDetails"] != null)
			{
				base.Tables.Add(new spPOSCashDetailsDataTable(dataSet.Tables["spPOSCashDetails"]));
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

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	[DebuggerNonUserCode]
	protected override void InitializeDerivedDataSet()
	{
		BeginInit();
		InitClass();
		EndInit();
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	[DebuggerNonUserCode]
	public override DataSet Clone()
	{
		Release_12030DataSet6 release_12030DataSet = (Release_12030DataSet6)base.Clone();
		release_12030DataSet.InitVars();
		release_12030DataSet.SchemaSerializationMode = SchemaSerializationMode;
		return release_12030DataSet;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	protected override bool ShouldSerializeTables()
	{
		return false;
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	[DebuggerNonUserCode]
	protected override bool ShouldSerializeRelations()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	protected override void ReadXmlSerializable(XmlReader reader)
	{
		if (DetermineSchemaSerializationMode(reader) == SchemaSerializationMode.IncludeSchema)
		{
			Reset();
			DataSet dataSet = new DataSet();
			dataSet.ReadXml(reader);
			if (dataSet.Tables["spPOSCashDetails"] != null)
			{
				base.Tables.Add(new spPOSCashDetailsDataTable(dataSet.Tables["spPOSCashDetails"]));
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

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	[DebuggerNonUserCode]
	protected override XmlSchema GetSchemaSerializable()
	{
		MemoryStream memoryStream = new MemoryStream();
		WriteXmlSchema(new XmlTextWriter(memoryStream, null));
		memoryStream.Position = 0L;
		return XmlSchema.Read(new XmlTextReader(memoryStream), null);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	internal void InitVars()
	{
		InitVars(initTable: true);
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	[DebuggerNonUserCode]
	internal void InitVars(bool initTable)
	{
		tablespPOSCashDetails = (spPOSCashDetailsDataTable)base.Tables["spPOSCashDetails"];
		if (initTable && tablespPOSCashDetails != null)
		{
			tablespPOSCashDetails.InitVars();
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	[DebuggerNonUserCode]
	private void InitClass()
	{
		DataSetName = "Release_12030DataSet6";
		Prefix = "";
		Namespace = "http://tempuri.org/Release_12030DataSet6.xsd";
		EnforceConstraints = true;
		SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
		tablespPOSCashDetails = new spPOSCashDetailsDataTable();
		base.Tables.Add(tablespPOSCashDetails);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializespPOSCashDetails()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private void SchemaChanged(object sender, CollectionChangeEventArgs e)
	{
		if (e.Action == CollectionChangeAction.Remove)
		{
			InitVars();
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	[DebuggerNonUserCode]
	public static XmlSchemaComplexType GetTypedDataSetSchema(XmlSchemaSet xs)
	{
		Release_12030DataSet6 release_12030DataSet = new Release_12030DataSet6();
		XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
		XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
		XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
		xmlSchemaAny.Namespace = release_12030DataSet.Namespace;
		xmlSchemaSequence.Items.Add(xmlSchemaAny);
		xmlSchemaComplexType.Particle = xmlSchemaSequence;
		XmlSchema schemaSerializable = release_12030DataSet.GetSchemaSerializable();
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
