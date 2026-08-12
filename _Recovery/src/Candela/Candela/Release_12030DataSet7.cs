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
[DesignerCategory("code")]
[XmlSchemaProvider("GetTypedDataSetSchema")]
[HelpKeyword("vs.data.DataSet")]
[XmlRoot("Release_12030DataSet7")]
[ToolboxItem(true)]
public class Release_12030DataSet7 : DataSet
{
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void spPOSSaleDetailsRowChangeEventHandler(object sender, spPOSSaleDetailsRowChangeEvent e);

	/// <summary>
	/// Represents the strongly named DataTable class.
	/// </summary>
	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class spPOSSaleDetailsDataTable : TypedTableBase<spPOSSaleDetailsRow>
	{
		private static List<WeakReference> __ENCList = new List<WeakReference>();

		private DataColumn columnCash_Sales;

		private DataColumn columnCash_Sale_Return;

		private DataColumn columnCash_Net_Discount;

		private DataColumn columnCashCount;

		private DataColumn columnCard_Sales;

		private DataColumn columnCard_Sale_Return;

		private DataColumn columnCard_Net_Discount;

		private DataColumn columnCardCount;

		private DataColumn columnCredit_Sales;

		private DataColumn columnCredit_Sale_Return;

		private DataColumn columnCredit_Net_Discount;

		private DataColumn columnCreditCount;

		private DataColumn columnGftCardCashAmt;

		private DataColumn columnGftCardCardAmt;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn Cash_SalesColumn => columnCash_Sales;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn Cash_Sale_ReturnColumn => columnCash_Sale_Return;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn Cash_Net_DiscountColumn => columnCash_Net_Discount;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn CashCountColumn => columnCashCount;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn Card_SalesColumn => columnCard_Sales;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn Card_Sale_ReturnColumn => columnCard_Sale_Return;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn Card_Net_DiscountColumn => columnCard_Net_Discount;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn CardCountColumn => columnCardCount;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn Credit_SalesColumn => columnCredit_Sales;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn Credit_Sale_ReturnColumn => columnCredit_Sale_Return;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn Credit_Net_DiscountColumn => columnCredit_Net_Discount;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn CreditCountColumn => columnCreditCount;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn GftCardCashAmtColumn => columnGftCardCashAmt;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn GftCardCardAmtColumn => columnGftCardCardAmt;

		[Browsable(false)]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public int Count => Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public spPOSSaleDetailsRow this[int index] => (spPOSSaleDetailsRow)Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[method: DebuggerNonUserCode]
		public event spPOSSaleDetailsRowChangeEventHandler spPOSSaleDetailsRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[method: DebuggerNonUserCode]
		public event spPOSSaleDetailsRowChangeEventHandler spPOSSaleDetailsRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[method: DebuggerNonUserCode]
		public event spPOSSaleDetailsRowChangeEventHandler spPOSSaleDetailsRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[method: DebuggerNonUserCode]
		public event spPOSSaleDetailsRowChangeEventHandler spPOSSaleDetailsRowDeleted;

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
		public spPOSSaleDetailsDataTable()
		{
			__ENCAddToList(this);
			TableName = "spPOSSaleDetails";
			BeginInit();
			InitClass();
			EndInit();
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		internal spPOSSaleDetailsDataTable(DataTable table)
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
		protected spPOSSaleDetailsDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			__ENCAddToList(this);
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddspPOSSaleDetailsRow(spPOSSaleDetailsRow row)
		{
			Rows.Add(row);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public spPOSSaleDetailsRow AddspPOSSaleDetailsRow(decimal Cash_Sales, decimal Cash_Sale_Return, decimal Cash_Net_Discount, int CashCount, decimal Card_Sales, decimal Card_Sale_Return, decimal Card_Net_Discount, int CardCount, decimal Credit_Sales, decimal Credit_Sale_Return, decimal Credit_Net_Discount, int CreditCount, decimal GftCardCashAmt, decimal GftCardCardAmt)
		{
			spPOSSaleDetailsRow spPOSSaleDetailsRow2 = (spPOSSaleDetailsRow)NewRow();
			object[] itemArray = new object[14]
			{
				Cash_Sales, Cash_Sale_Return, Cash_Net_Discount, CashCount, Card_Sales, Card_Sale_Return, Card_Net_Discount, CardCount, Credit_Sales, Credit_Sale_Return,
				Credit_Net_Discount, CreditCount, GftCardCashAmt, GftCardCardAmt
			};
			spPOSSaleDetailsRow2.ItemArray = itemArray;
			Rows.Add(spPOSSaleDetailsRow2);
			return spPOSSaleDetailsRow2;
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public override DataTable Clone()
		{
			spPOSSaleDetailsDataTable spPOSSaleDetailsDataTable2 = (spPOSSaleDetailsDataTable)base.Clone();
			spPOSSaleDetailsDataTable2.InitVars();
			return spPOSSaleDetailsDataTable2;
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		protected override DataTable CreateInstance()
		{
			return new spPOSSaleDetailsDataTable();
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		internal void InitVars()
		{
			columnCash_Sales = base.Columns["Cash_Sales"];
			columnCash_Sale_Return = base.Columns["Cash_Sale_Return"];
			columnCash_Net_Discount = base.Columns["Cash_Net_Discount"];
			columnCashCount = base.Columns["CashCount"];
			columnCard_Sales = base.Columns["Card_Sales"];
			columnCard_Sale_Return = base.Columns["Card_Sale_Return"];
			columnCard_Net_Discount = base.Columns["Card_Net_Discount"];
			columnCardCount = base.Columns["CardCount"];
			columnCredit_Sales = base.Columns["Credit_Sales"];
			columnCredit_Sale_Return = base.Columns["Credit_Sale_Return"];
			columnCredit_Net_Discount = base.Columns["Credit_Net_Discount"];
			columnCreditCount = base.Columns["CreditCount"];
			columnGftCardCashAmt = base.Columns["GftCardCashAmt"];
			columnGftCardCardAmt = base.Columns["GftCardCardAmt"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnCash_Sales = new DataColumn("Cash_Sales", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnCash_Sales);
			columnCash_Sale_Return = new DataColumn("Cash_Sale_Return", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnCash_Sale_Return);
			columnCash_Net_Discount = new DataColumn("Cash_Net_Discount", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnCash_Net_Discount);
			columnCashCount = new DataColumn("CashCount", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnCashCount);
			columnCard_Sales = new DataColumn("Card_Sales", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnCard_Sales);
			columnCard_Sale_Return = new DataColumn("Card_Sale_Return", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnCard_Sale_Return);
			columnCard_Net_Discount = new DataColumn("Card_Net_Discount", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnCard_Net_Discount);
			columnCardCount = new DataColumn("CardCount", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnCardCount);
			columnCredit_Sales = new DataColumn("Credit_Sales", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnCredit_Sales);
			columnCredit_Sale_Return = new DataColumn("Credit_Sale_Return", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnCredit_Sale_Return);
			columnCredit_Net_Discount = new DataColumn("Credit_Net_Discount", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnCredit_Net_Discount);
			columnCreditCount = new DataColumn("CreditCount", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnCreditCount);
			columnGftCardCashAmt = new DataColumn("GftCardCashAmt", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnGftCardCashAmt);
			columnGftCardCardAmt = new DataColumn("GftCardCardAmt", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnGftCardCardAmt);
			columnCash_Sales.ReadOnly = true;
			columnCash_Sale_Return.ReadOnly = true;
			columnCash_Net_Discount.ReadOnly = true;
			columnCashCount.ReadOnly = true;
			columnCard_Sales.ReadOnly = true;
			columnCard_Sale_Return.ReadOnly = true;
			columnCard_Net_Discount.ReadOnly = true;
			columnCardCount.ReadOnly = true;
			columnCredit_Sales.ReadOnly = true;
			columnCredit_Sale_Return.ReadOnly = true;
			columnCredit_Net_Discount.ReadOnly = true;
			columnCreditCount.ReadOnly = true;
			columnGftCardCashAmt.ReadOnly = true;
			columnGftCardCardAmt.ReadOnly = true;
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public spPOSSaleDetailsRow NewspPOSSaleDetailsRow()
		{
			return (spPOSSaleDetailsRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new spPOSSaleDetailsRow(builder);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		protected override Type GetRowType()
		{
			return typeof(spPOSSaleDetailsRow);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (spPOSSaleDetailsRowChanged != null)
			{
				spPOSSaleDetailsRowChanged?.Invoke(this, new spPOSSaleDetailsRowChangeEvent((spPOSSaleDetailsRow)e.Row, e.Action));
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (spPOSSaleDetailsRowChanging != null)
			{
				spPOSSaleDetailsRowChanging?.Invoke(this, new spPOSSaleDetailsRowChangeEvent((spPOSSaleDetailsRow)e.Row, e.Action));
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (spPOSSaleDetailsRowDeleted != null)
			{
				spPOSSaleDetailsRowDeleted?.Invoke(this, new spPOSSaleDetailsRowChangeEvent((spPOSSaleDetailsRow)e.Row, e.Action));
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (spPOSSaleDetailsRowDeleting != null)
			{
				spPOSSaleDetailsRowDeleting?.Invoke(this, new spPOSSaleDetailsRowChangeEvent((spPOSSaleDetailsRow)e.Row, e.Action));
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void RemovespPOSSaleDetailsRow(spPOSSaleDetailsRow row)
		{
			Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			Release_12030DataSet7 release_12030DataSet = new Release_12030DataSet7();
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
			xmlSchemaAttribute2.FixedValue = "spPOSSaleDetailsDataTable";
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

	public class spPOSSaleDetailsRow : DataRow
	{
		private spPOSSaleDetailsDataTable tablespPOSSaleDetails;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal Cash_Sales
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablespPOSSaleDetails.Cash_SalesColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Cash_Sales' in table 'spPOSSaleDetails' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespPOSSaleDetails.Cash_SalesColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public decimal Cash_Sale_Return
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablespPOSSaleDetails.Cash_Sale_ReturnColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Cash_Sale_Return' in table 'spPOSSaleDetails' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespPOSSaleDetails.Cash_Sale_ReturnColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal Cash_Net_Discount
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablespPOSSaleDetails.Cash_Net_DiscountColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Cash_Net_Discount' in table 'spPOSSaleDetails' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespPOSSaleDetails.Cash_Net_DiscountColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public int CashCount
		{
			get
			{
				try
				{
					return Conversions.ToInteger(this[tablespPOSSaleDetails.CashCountColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'CashCount' in table 'spPOSSaleDetails' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespPOSSaleDetails.CashCountColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public decimal Card_Sales
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablespPOSSaleDetails.Card_SalesColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Card_Sales' in table 'spPOSSaleDetails' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespPOSSaleDetails.Card_SalesColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public decimal Card_Sale_Return
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablespPOSSaleDetails.Card_Sale_ReturnColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Card_Sale_Return' in table 'spPOSSaleDetails' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespPOSSaleDetails.Card_Sale_ReturnColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal Card_Net_Discount
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablespPOSSaleDetails.Card_Net_DiscountColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Card_Net_Discount' in table 'spPOSSaleDetails' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespPOSSaleDetails.Card_Net_DiscountColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public int CardCount
		{
			get
			{
				try
				{
					return Conversions.ToInteger(this[tablespPOSSaleDetails.CardCountColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'CardCount' in table 'spPOSSaleDetails' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespPOSSaleDetails.CardCountColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public decimal Credit_Sales
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablespPOSSaleDetails.Credit_SalesColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Credit_Sales' in table 'spPOSSaleDetails' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespPOSSaleDetails.Credit_SalesColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public decimal Credit_Sale_Return
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablespPOSSaleDetails.Credit_Sale_ReturnColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Credit_Sale_Return' in table 'spPOSSaleDetails' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespPOSSaleDetails.Credit_Sale_ReturnColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal Credit_Net_Discount
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablespPOSSaleDetails.Credit_Net_DiscountColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Credit_Net_Discount' in table 'spPOSSaleDetails' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespPOSSaleDetails.Credit_Net_DiscountColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int CreditCount
		{
			get
			{
				try
				{
					return Conversions.ToInteger(this[tablespPOSSaleDetails.CreditCountColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'CreditCount' in table 'spPOSSaleDetails' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespPOSSaleDetails.CreditCountColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal GftCardCashAmt
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablespPOSSaleDetails.GftCardCashAmtColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'GftCardCashAmt' in table 'spPOSSaleDetails' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespPOSSaleDetails.GftCardCashAmtColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal GftCardCardAmt
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablespPOSSaleDetails.GftCardCardAmtColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'GftCardCardAmt' in table 'spPOSSaleDetails' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespPOSSaleDetails.GftCardCardAmtColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		internal spPOSSaleDetailsRow(DataRowBuilder rb)
			: base(rb)
		{
			tablespPOSSaleDetails = (spPOSSaleDetailsDataTable)Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCash_SalesNull()
		{
			return IsNull(tablespPOSSaleDetails.Cash_SalesColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetCash_SalesNull()
		{
			this[tablespPOSSaleDetails.Cash_SalesColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsCash_Sale_ReturnNull()
		{
			return IsNull(tablespPOSSaleDetails.Cash_Sale_ReturnColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetCash_Sale_ReturnNull()
		{
			this[tablespPOSSaleDetails.Cash_Sale_ReturnColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCash_Net_DiscountNull()
		{
			return IsNull(tablespPOSSaleDetails.Cash_Net_DiscountColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetCash_Net_DiscountNull()
		{
			this[tablespPOSSaleDetails.Cash_Net_DiscountColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCashCountNull()
		{
			return IsNull(tablespPOSSaleDetails.CashCountColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetCashCountNull()
		{
			this[tablespPOSSaleDetails.CashCountColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsCard_SalesNull()
		{
			return IsNull(tablespPOSSaleDetails.Card_SalesColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetCard_SalesNull()
		{
			this[tablespPOSSaleDetails.Card_SalesColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCard_Sale_ReturnNull()
		{
			return IsNull(tablespPOSSaleDetails.Card_Sale_ReturnColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetCard_Sale_ReturnNull()
		{
			this[tablespPOSSaleDetails.Card_Sale_ReturnColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCard_Net_DiscountNull()
		{
			return IsNull(tablespPOSSaleDetails.Card_Net_DiscountColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetCard_Net_DiscountNull()
		{
			this[tablespPOSSaleDetails.Card_Net_DiscountColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCardCountNull()
		{
			return IsNull(tablespPOSSaleDetails.CardCountColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetCardCountNull()
		{
			this[tablespPOSSaleDetails.CardCountColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCredit_SalesNull()
		{
			return IsNull(tablespPOSSaleDetails.Credit_SalesColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetCredit_SalesNull()
		{
			this[tablespPOSSaleDetails.Credit_SalesColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsCredit_Sale_ReturnNull()
		{
			return IsNull(tablespPOSSaleDetails.Credit_Sale_ReturnColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetCredit_Sale_ReturnNull()
		{
			this[tablespPOSSaleDetails.Credit_Sale_ReturnColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsCredit_Net_DiscountNull()
		{
			return IsNull(tablespPOSSaleDetails.Credit_Net_DiscountColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetCredit_Net_DiscountNull()
		{
			this[tablespPOSSaleDetails.Credit_Net_DiscountColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCreditCountNull()
		{
			return IsNull(tablespPOSSaleDetails.CreditCountColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetCreditCountNull()
		{
			this[tablespPOSSaleDetails.CreditCountColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsGftCardCashAmtNull()
		{
			return IsNull(tablespPOSSaleDetails.GftCardCashAmtColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetGftCardCashAmtNull()
		{
			this[tablespPOSSaleDetails.GftCardCashAmtColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsGftCardCardAmtNull()
		{
			return IsNull(tablespPOSSaleDetails.GftCardCardAmtColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetGftCardCardAmtNull()
		{
			this[tablespPOSSaleDetails.GftCardCardAmtColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}
	}

	/// <summary>
	/// Row event argument class
	/// </summary>
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class spPOSSaleDetailsRowChangeEvent : EventArgs
	{
		private spPOSSaleDetailsRow eventRow;

		private DataRowAction eventAction;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public spPOSSaleDetailsRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public spPOSSaleDetailsRowChangeEvent(spPOSSaleDetailsRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private spPOSSaleDetailsDataTable tablespPOSSaleDetails;

	private SchemaSerializationMode _schemaSerializationMode;

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	[DebuggerNonUserCode]
	[Browsable(false)]
	public spPOSSaleDetailsDataTable spPOSSaleDetails => tablespPOSSaleDetails;

	[DebuggerNonUserCode]
	[Browsable(true)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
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

	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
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
	public Release_12030DataSet7()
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
	protected Release_12030DataSet7(SerializationInfo info, StreamingContext context)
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
			if (dataSet.Tables["spPOSSaleDetails"] != null)
			{
				base.Tables.Add(new spPOSSaleDetailsDataTable(dataSet.Tables["spPOSSaleDetails"]));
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

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public override DataSet Clone()
	{
		Release_12030DataSet7 release_12030DataSet = (Release_12030DataSet7)base.Clone();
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

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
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
			if (dataSet.Tables["spPOSSaleDetails"] != null)
			{
				base.Tables.Add(new spPOSSaleDetailsDataTable(dataSet.Tables["spPOSSaleDetails"]));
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
		tablespPOSSaleDetails = (spPOSSaleDetailsDataTable)base.Tables["spPOSSaleDetails"];
		if (initTable && tablespPOSSaleDetails != null)
		{
			tablespPOSSaleDetails.InitVars();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private void InitClass()
	{
		DataSetName = "Release_12030DataSet7";
		Prefix = "";
		Namespace = "http://tempuri.org/Release_12030DataSet7.xsd";
		EnforceConstraints = true;
		SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
		tablespPOSSaleDetails = new spPOSSaleDetailsDataTable();
		base.Tables.Add(tablespPOSSaleDetails);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializespPOSSaleDetails()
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
		Release_12030DataSet7 release_12030DataSet = new Release_12030DataSet7();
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
