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
[ToolboxItem(true)]
[HelpKeyword("vs.data.DataSet")]
[XmlRoot("Release_12030DataSet5")]
[XmlSchemaProvider("GetTypedDataSetSchema")]
[DesignerCategory("code")]
public class Release_12030DataSet5 : DataSet
{
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void spPOSCashDetailsRowChangeEventHandler(object sender, spPOSCashDetailsRowChangeEvent e);

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class spPOSCashDetailsDataTable : TypedTableBase<spPOSCashDetailsRow>
	{
		private static List<WeakReference> __ENCList = new List<WeakReference>();

		private DataColumn columnPOS_Code;

		private DataColumn columnOpening;

		private DataColumn columnReceived;

		private DataColumn columnSales;

		private DataColumn columnSkimmed;

		private DataColumn columnSubmitted;

		private DataColumn columnSystem_Cash;

		private DataColumn columnPhysical_Cash;

		private DataColumn columnDifference;

		private DataColumn columnNet_Cash_Sale;

		private DataColumn columnNet_Card_Sale;

		private DataColumn columnCredit_Sale;

		private DataColumn columnCustomer_Fee_Cash;

		private DataColumn columnCustomer_Fee_Card;

		private DataColumn _columnC_C_Commission;

		private DataColumn columnOpening_Balance;

		private DataColumn _columnNet_C_C__Customer_Sales;

		private DataColumn _columnReceived_against_C_C;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn POS_CodeColumn => columnPOS_Code;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn OpeningColumn => columnOpening;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn ReceivedColumn => columnReceived;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn SalesColumn => columnSales;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn SkimmedColumn => columnSkimmed;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn SubmittedColumn => columnSubmitted;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn System_CashColumn => columnSystem_Cash;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn Physical_CashColumn => columnPhysical_Cash;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn DifferenceColumn => columnDifference;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn Net_Cash_SaleColumn => columnNet_Cash_Sale;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn Net_Card_SaleColumn => columnNet_Card_Sale;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn Credit_SaleColumn => columnCredit_Sale;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn Customer_Fee_CashColumn => columnCustomer_Fee_Cash;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn Customer_Fee_CardColumn => columnCustomer_Fee_Card;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn _C_C_CommissionColumn => _columnC_C_Commission;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn Opening_BalanceColumn => columnOpening_Balance;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn _Net_C_C__Customer_SalesColumn => _columnNet_C_C__Customer_Sales;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn _Received_against_C_CColumn => _columnReceived_against_C_C;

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

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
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
		public spPOSCashDetailsRow AddspPOSCashDetailsRow(string POS_Code, decimal Opening, decimal Received, decimal Sales, decimal Skimmed, decimal Submitted, decimal System_Cash, decimal Physical_Cash, decimal Difference, decimal Net_Cash_Sale, decimal Net_Card_Sale, decimal Credit_Sale, decimal Customer_Fee_Cash, decimal Customer_Fee_Card, decimal _C_C_Commission, decimal Opening_Balance, decimal _Net_C_C__Customer_Sales, decimal _Received_against_C_C)
		{
			spPOSCashDetailsRow spPOSCashDetailsRow2 = (spPOSCashDetailsRow)NewRow();
			object[] itemArray = new object[18]
			{
				POS_Code, Opening, Received, Sales, Skimmed, Submitted, System_Cash, Physical_Cash, Difference, Net_Cash_Sale,
				Net_Card_Sale, Credit_Sale, Customer_Fee_Cash, Customer_Fee_Card, _C_C_Commission, Opening_Balance, _Net_C_C__Customer_Sales, _Received_against_C_C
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

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		internal void InitVars()
		{
			columnPOS_Code = base.Columns["POS Code"];
			columnOpening = base.Columns["Opening"];
			columnReceived = base.Columns["Received"];
			columnSales = base.Columns["Sales"];
			columnSkimmed = base.Columns["Skimmed"];
			columnSubmitted = base.Columns["Submitted"];
			columnSystem_Cash = base.Columns["System Cash"];
			columnPhysical_Cash = base.Columns["Physical Cash"];
			columnDifference = base.Columns["Difference"];
			columnNet_Cash_Sale = base.Columns["Net Cash Sale"];
			columnNet_Card_Sale = base.Columns["Net Card Sale"];
			columnCredit_Sale = base.Columns["Credit Sale"];
			columnCustomer_Fee_Cash = base.Columns["Customer Fee Cash"];
			columnCustomer_Fee_Card = base.Columns["Customer Fee Card"];
			_columnC_C_Commission = base.Columns["C.C Commission"];
			columnOpening_Balance = base.Columns["Opening Balance"];
			_columnNet_C_C__Customer_Sales = base.Columns["Net C.C. Customer Sales"];
			_columnReceived_against_C_C = base.Columns["Received against C.C"];
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		private void InitClass()
		{
			columnPOS_Code = new DataColumn("POS Code", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPOS_Code);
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
			columnSystem_Cash = new DataColumn("System Cash", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnSystem_Cash);
			columnPhysical_Cash = new DataColumn("Physical Cash", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnPhysical_Cash);
			columnDifference = new DataColumn("Difference", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnDifference);
			columnNet_Cash_Sale = new DataColumn("Net Cash Sale", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnNet_Cash_Sale);
			columnNet_Card_Sale = new DataColumn("Net Card Sale", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnNet_Card_Sale);
			columnCredit_Sale = new DataColumn("Credit Sale", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnCredit_Sale);
			columnCustomer_Fee_Cash = new DataColumn("Customer Fee Cash", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnCustomer_Fee_Cash);
			columnCustomer_Fee_Card = new DataColumn("Customer Fee Card", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnCustomer_Fee_Card);
			_columnC_C_Commission = new DataColumn("C.C Commission", typeof(decimal), null, MappingType.Element);
			_columnC_C_Commission.ExtendedProperties.Add("Generator_ColumnVarNameInTable", "_columnC_C_Commission");
			_columnC_C_Commission.ExtendedProperties.Add("Generator_UserColumnName", "C.C Commission");
			base.Columns.Add(_columnC_C_Commission);
			columnOpening_Balance = new DataColumn("Opening Balance", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnOpening_Balance);
			_columnNet_C_C__Customer_Sales = new DataColumn("Net C.C. Customer Sales", typeof(decimal), null, MappingType.Element);
			_columnNet_C_C__Customer_Sales.ExtendedProperties.Add("Generator_ColumnVarNameInTable", "_columnNet_C_C__Customer_Sales");
			_columnNet_C_C__Customer_Sales.ExtendedProperties.Add("Generator_UserColumnName", "Net C.C. Customer Sales");
			base.Columns.Add(_columnNet_C_C__Customer_Sales);
			_columnReceived_against_C_C = new DataColumn("Received against C.C", typeof(decimal), null, MappingType.Element);
			_columnReceived_against_C_C.ExtendedProperties.Add("Generator_ColumnVarNameInTable", "_columnReceived_against_C_C");
			_columnReceived_against_C_C.ExtendedProperties.Add("Generator_UserColumnName", "Received against C.C");
			base.Columns.Add(_columnReceived_against_C_C);
			columnPOS_Code.MaxLength = 50;
			columnSystem_Cash.ReadOnly = true;
			columnNet_Cash_Sale.ReadOnly = true;
			columnNet_Card_Sale.ReadOnly = true;
			columnCredit_Sale.ReadOnly = true;
			columnCustomer_Fee_Cash.ReadOnly = true;
			columnCustomer_Fee_Card.ReadOnly = true;
			_columnC_C_Commission.ReadOnly = true;
			columnOpening_Balance.ReadOnly = true;
			_columnNet_C_C__Customer_Sales.ReadOnly = true;
			_columnReceived_against_C_C.ReadOnly = true;
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public spPOSCashDetailsRow NewspPOSCashDetailsRow()
		{
			return (spPOSCashDetailsRow)NewRow();
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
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

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			Release_12030DataSet5 release_12030DataSet = new Release_12030DataSet5();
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

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string POS_Code
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespPOSCashDetails.POS_CodeColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'POS Code' in table 'spPOSCashDetails' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespPOSCashDetails.POS_CodeColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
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

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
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

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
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

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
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
		public decimal System_Cash
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablespPOSCashDetails.System_CashColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'System Cash' in table 'spPOSCashDetails' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespPOSCashDetails.System_CashColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal Physical_Cash
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablespPOSCashDetails.Physical_CashColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Physical Cash' in table 'spPOSCashDetails' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespPOSCashDetails.Physical_CashColumn] = value;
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

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public decimal Net_Cash_Sale
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablespPOSCashDetails.Net_Cash_SaleColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Net Cash Sale' in table 'spPOSCashDetails' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespPOSCashDetails.Net_Cash_SaleColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public decimal Net_Card_Sale
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablespPOSCashDetails.Net_Card_SaleColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Net Card Sale' in table 'spPOSCashDetails' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespPOSCashDetails.Net_Card_SaleColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal Credit_Sale
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablespPOSCashDetails.Credit_SaleColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Credit Sale' in table 'spPOSCashDetails' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespPOSCashDetails.Credit_SaleColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public decimal Customer_Fee_Cash
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablespPOSCashDetails.Customer_Fee_CashColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Customer Fee Cash' in table 'spPOSCashDetails' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespPOSCashDetails.Customer_Fee_CashColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal Customer_Fee_Card
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablespPOSCashDetails.Customer_Fee_CardColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Customer Fee Card' in table 'spPOSCashDetails' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespPOSCashDetails.Customer_Fee_CardColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public decimal _C_C_Commission
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablespPOSCashDetails._C_C_CommissionColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'C.C Commission' in table 'spPOSCashDetails' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespPOSCashDetails._C_C_CommissionColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal Opening_Balance
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablespPOSCashDetails.Opening_BalanceColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Opening Balance' in table 'spPOSCashDetails' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespPOSCashDetails.Opening_BalanceColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public decimal _Net_C_C__Customer_Sales
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablespPOSCashDetails._Net_C_C__Customer_SalesColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Net C.C. Customer Sales' in table 'spPOSCashDetails' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespPOSCashDetails._Net_C_C__Customer_SalesColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal _Received_against_C_C
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablespPOSCashDetails._Received_against_C_CColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Received against C.C' in table 'spPOSCashDetails' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespPOSCashDetails._Received_against_C_CColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		internal spPOSCashDetailsRow(DataRowBuilder rb)
			: base(rb)
		{
			tablespPOSCashDetails = (spPOSCashDetailsDataTable)Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPOS_CodeNull()
		{
			return IsNull(tablespPOSCashDetails.POS_CodeColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPOS_CodeNull()
		{
			this[tablespPOSCashDetails.POS_CodeColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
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

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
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

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsSubmittedNull()
		{
			return IsNull(tablespPOSCashDetails.SubmittedColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetSubmittedNull()
		{
			this[tablespPOSCashDetails.SubmittedColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsSystem_CashNull()
		{
			return IsNull(tablespPOSCashDetails.System_CashColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetSystem_CashNull()
		{
			this[tablespPOSCashDetails.System_CashColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPhysical_CashNull()
		{
			return IsNull(tablespPOSCashDetails.Physical_CashColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPhysical_CashNull()
		{
			this[tablespPOSCashDetails.Physical_CashColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsDifferenceNull()
		{
			return IsNull(tablespPOSCashDetails.DifferenceColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetDifferenceNull()
		{
			this[tablespPOSCashDetails.DifferenceColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsNet_Cash_SaleNull()
		{
			return IsNull(tablespPOSCashDetails.Net_Cash_SaleColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetNet_Cash_SaleNull()
		{
			this[tablespPOSCashDetails.Net_Cash_SaleColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsNet_Card_SaleNull()
		{
			return IsNull(tablespPOSCashDetails.Net_Card_SaleColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetNet_Card_SaleNull()
		{
			this[tablespPOSCashDetails.Net_Card_SaleColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCredit_SaleNull()
		{
			return IsNull(tablespPOSCashDetails.Credit_SaleColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetCredit_SaleNull()
		{
			this[tablespPOSCashDetails.Credit_SaleColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsCustomer_Fee_CashNull()
		{
			return IsNull(tablespPOSCashDetails.Customer_Fee_CashColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetCustomer_Fee_CashNull()
		{
			this[tablespPOSCashDetails.Customer_Fee_CashColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsCustomer_Fee_CardNull()
		{
			return IsNull(tablespPOSCashDetails.Customer_Fee_CardColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetCustomer_Fee_CardNull()
		{
			this[tablespPOSCashDetails.Customer_Fee_CardColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool Is_C_C_CommissionNull()
		{
			return IsNull(tablespPOSCashDetails._C_C_CommissionColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void Set_C_C_CommissionNull()
		{
			this[tablespPOSCashDetails._C_C_CommissionColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsOpening_BalanceNull()
		{
			return IsNull(tablespPOSCashDetails.Opening_BalanceColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetOpening_BalanceNull()
		{
			this[tablespPOSCashDetails.Opening_BalanceColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool Is_Net_C_C__Customer_SalesNull()
		{
			return IsNull(tablespPOSCashDetails._Net_C_C__Customer_SalesColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void Set_Net_C_C__Customer_SalesNull()
		{
			this[tablespPOSCashDetails._Net_C_C__Customer_SalesColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool Is_Received_against_C_CNull()
		{
			return IsNull(tablespPOSCashDetails._Received_against_C_CColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void Set_Received_against_C_CNull()
		{
			this[tablespPOSCashDetails._Received_against_C_CColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class spPOSCashDetailsRowChangeEvent : EventArgs
	{
		private spPOSCashDetailsRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public spPOSCashDetailsRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public spPOSCashDetailsRowChangeEvent(spPOSCashDetailsRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private spPOSCashDetailsDataTable tablespPOSCashDetails;

	private SchemaSerializationMode _schemaSerializationMode;

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	[DebuggerNonUserCode]
	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	public spPOSCashDetailsDataTable spPOSCashDetails => tablespPOSCashDetails;

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	[Browsable(true)]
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

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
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

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	[DebuggerNonUserCode]
	public Release_12030DataSet5()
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
	protected Release_12030DataSet5(SerializationInfo info, StreamingContext context)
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
		Release_12030DataSet5 release_12030DataSet = (Release_12030DataSet5)base.Clone();
		release_12030DataSet.InitVars();
		release_12030DataSet.SchemaSerializationMode = SchemaSerializationMode;
		return release_12030DataSet;
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	[DebuggerNonUserCode]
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

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	[DebuggerNonUserCode]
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

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	protected override XmlSchema GetSchemaSerializable()
	{
		MemoryStream memoryStream = new MemoryStream();
		WriteXmlSchema(new XmlTextWriter(memoryStream, null));
		memoryStream.Position = 0L;
		return XmlSchema.Read(new XmlTextReader(memoryStream), null);
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	[DebuggerNonUserCode]
	internal void InitVars()
	{
		InitVars(initTable: true);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	internal void InitVars(bool initTable)
	{
		tablespPOSCashDetails = (spPOSCashDetailsDataTable)base.Tables["spPOSCashDetails"];
		if (initTable && tablespPOSCashDetails != null)
		{
			tablespPOSCashDetails.InitVars();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private void InitClass()
	{
		DataSetName = "Release_12030DataSet5";
		Prefix = "";
		Namespace = "http://tempuri.org/Release_12030DataSet5.xsd";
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
		Release_12030DataSet5 release_12030DataSet = new Release_12030DataSet5();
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
