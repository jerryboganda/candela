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
[XmlRoot("Release_12185DataSet")]
[XmlSchemaProvider("GetTypedDataSetSchema")]
[DesignerCategory("code")]
[ToolboxItem(true)]
[HelpKeyword("vs.data.DataSet")]
public class Release_12185DataSet : DataSet
{
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	public delegate void sp_shopCahManagmentRowChangeEventHandler(object sender, sp_shopCahManagmentRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	public delegate void spCreditCardSalesRowChangeEventHandler(object sender, spCreditCardSalesRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	public delegate void spExpensesRowChangeEventHandler(object sender, spExpensesRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	public delegate void spPOSCashDetailsRowChangeEventHandler(object sender, spPOSCashDetailsRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	public delegate void spPOSVatSummaryRowChangeEventHandler(object sender, spPOSVatSummaryRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	public delegate void spShopReceiptTendersRowChangeEventHandler(object sender, spShopReceiptTendersRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	public delegate void spMemeberTypeDiscountRowChangeEventHandler(object sender, spMemeberTypeDiscountRowChangeEvent e);

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class sp_shopCahManagmentDataTable : TypedTableBase<sp_shopCahManagmentRow>
	{
		private static List<WeakReference> __ENCList = new List<WeakReference>();

		private DataColumn columnShopcashid;

		private DataColumn columnStart_time;

		private DataColumn columnEnd_time;

		private DataColumn columnClose_status;

		private DataColumn columnOpening_cash;

		private DataColumn columnCustomer_receipt;

		private DataColumn columnFrom_Ho;

		private DataColumn columnFrom_bank;

		private DataColumn columnExpenses;

		private DataColumn columnSupplier_payment;

		private DataColumn columnCash_To_Ho;

		private DataColumn columnCash_To_bank;

		private DataColumn columnSkimmed_cash;

		private DataColumn columnCash_To_POS;

		private DataColumn columnSystem_cash;

		private DataColumn columnPhysical_cash;

		private DataColumn columnDifference;

		private DataColumn columnCash_submitted;

		private DataColumn columnClosing_cash_in_shop;

		private DataColumn columnClosing_cash_in_POS;

		private DataColumn columnCash_difference_at_POS;

		private DataColumn columnCash_difference_at_shop;

		private DataColumn columnCash_counted;

		private DataColumn columnCash_submitted_to_bank;

		private DataColumn columnCash_submitted_to_Ho;

		private DataColumn columnpos_submitted_cash;

		private DataColumn columnMisc_Income;

		private DataColumn columnOther_InFlow;

		private DataColumn columnOther_OutFlow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public DataColumn ShopcashidColumn => columnShopcashid;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn Start_timeColumn => columnStart_time;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public DataColumn End_timeColumn => columnEnd_time;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public DataColumn Close_statusColumn => columnClose_status;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public DataColumn Opening_cashColumn => columnOpening_cash;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn Customer_receiptColumn => columnCustomer_receipt;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public DataColumn From_HoColumn => columnFrom_Ho;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn From_bankColumn => columnFrom_bank;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn ExpensesColumn => columnExpenses;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn Supplier_paymentColumn => columnSupplier_payment;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public DataColumn Cash_To_HoColumn => columnCash_To_Ho;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn Cash_To_bankColumn => columnCash_To_bank;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public DataColumn Skimmed_cashColumn => columnSkimmed_cash;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public DataColumn Cash_To_POSColumn => columnCash_To_POS;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn System_cashColumn => columnSystem_cash;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public DataColumn Physical_cashColumn => columnPhysical_cash;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public DataColumn DifferenceColumn => columnDifference;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn Cash_submittedColumn => columnCash_submitted;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn Closing_cash_in_shopColumn => columnClosing_cash_in_shop;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public DataColumn Closing_cash_in_POSColumn => columnClosing_cash_in_POS;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public DataColumn Cash_difference_at_POSColumn => columnCash_difference_at_POS;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn Cash_difference_at_shopColumn => columnCash_difference_at_shop;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public DataColumn Cash_countedColumn => columnCash_counted;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn Cash_submitted_to_bankColumn => columnCash_submitted_to_bank;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public DataColumn Cash_submitted_to_HoColumn => columnCash_submitted_to_Ho;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn pos_submitted_cashColumn => columnpos_submitted_cash;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn Misc_IncomeColumn => columnMisc_Income;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public DataColumn Other_InFlowColumn => columnOther_InFlow;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn Other_OutFlowColumn => columnOther_OutFlow;

		[DebuggerNonUserCode]
		[Browsable(false)]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public int Count => Rows.Count;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public sp_shopCahManagmentRow this[int index] => (sp_shopCahManagmentRow)Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[method: DebuggerNonUserCode]
		public event sp_shopCahManagmentRowChangeEventHandler sp_shopCahManagmentRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[method: DebuggerNonUserCode]
		public event sp_shopCahManagmentRowChangeEventHandler sp_shopCahManagmentRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[method: DebuggerNonUserCode]
		public event sp_shopCahManagmentRowChangeEventHandler sp_shopCahManagmentRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[method: DebuggerNonUserCode]
		public event sp_shopCahManagmentRowChangeEventHandler sp_shopCahManagmentRowDeleted;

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
		public sp_shopCahManagmentDataTable()
		{
			__ENCAddToList(this);
			TableName = "sp_shopCahManagment";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		internal sp_shopCahManagmentDataTable(DataTable table)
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
		protected sp_shopCahManagmentDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			__ENCAddToList(this);
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public void Addsp_shopCahManagmentRow(sp_shopCahManagmentRow row)
		{
			Rows.Add(row);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public sp_shopCahManagmentRow Addsp_shopCahManagmentRow(int Shopcashid, DateTime Start_time, DateTime End_time, bool Close_status, decimal Opening_cash, decimal Customer_receipt, decimal From_Ho, decimal From_bank, decimal Expenses, decimal Supplier_payment, decimal Cash_To_Ho, decimal Cash_To_bank, decimal Skimmed_cash, decimal Cash_To_POS, decimal System_cash, decimal Physical_cash, decimal Difference, decimal Cash_submitted, decimal Closing_cash_in_shop, decimal Closing_cash_in_POS, decimal Cash_difference_at_POS, decimal Cash_difference_at_shop, decimal Cash_counted, decimal Cash_submitted_to_bank, decimal Cash_submitted_to_Ho, decimal pos_submitted_cash, decimal Misc_Income, decimal Other_InFlow, decimal Other_OutFlow)
		{
			sp_shopCahManagmentRow sp_shopCahManagmentRow2 = (sp_shopCahManagmentRow)NewRow();
			object[] itemArray = new object[29]
			{
				Shopcashid, Start_time, End_time, Close_status, Opening_cash, Customer_receipt, From_Ho, From_bank, Expenses, Supplier_payment,
				Cash_To_Ho, Cash_To_bank, Skimmed_cash, Cash_To_POS, System_cash, Physical_cash, Difference, Cash_submitted, Closing_cash_in_shop, Closing_cash_in_POS,
				Cash_difference_at_POS, Cash_difference_at_shop, Cash_counted, Cash_submitted_to_bank, Cash_submitted_to_Ho, pos_submitted_cash, Misc_Income, Other_InFlow, Other_OutFlow
			};
			sp_shopCahManagmentRow2.ItemArray = itemArray;
			Rows.Add(sp_shopCahManagmentRow2);
			return sp_shopCahManagmentRow2;
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public override DataTable Clone()
		{
			sp_shopCahManagmentDataTable sp_shopCahManagmentDataTable2 = (sp_shopCahManagmentDataTable)base.Clone();
			sp_shopCahManagmentDataTable2.InitVars();
			return sp_shopCahManagmentDataTable2;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new sp_shopCahManagmentDataTable();
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		internal void InitVars()
		{
			columnShopcashid = base.Columns["Shopcashid"];
			columnStart_time = base.Columns["Start_time"];
			columnEnd_time = base.Columns["End_time"];
			columnClose_status = base.Columns["Close_status"];
			columnOpening_cash = base.Columns["Opening_cash"];
			columnCustomer_receipt = base.Columns["Customer_receipt"];
			columnFrom_Ho = base.Columns["From_Ho"];
			columnFrom_bank = base.Columns["From_bank"];
			columnExpenses = base.Columns["Expenses"];
			columnSupplier_payment = base.Columns["Supplier_payment"];
			columnCash_To_Ho = base.Columns["Cash_To_Ho"];
			columnCash_To_bank = base.Columns["Cash_To_bank"];
			columnSkimmed_cash = base.Columns["Skimmed_cash"];
			columnCash_To_POS = base.Columns["Cash_To_POS"];
			columnSystem_cash = base.Columns["System_cash"];
			columnPhysical_cash = base.Columns["Physical_cash"];
			columnDifference = base.Columns["Difference"];
			columnCash_submitted = base.Columns["Cash_submitted"];
			columnClosing_cash_in_shop = base.Columns["Closing_cash_in_shop"];
			columnClosing_cash_in_POS = base.Columns["Closing_cash_in_POS"];
			columnCash_difference_at_POS = base.Columns["Cash_difference_at_POS"];
			columnCash_difference_at_shop = base.Columns["Cash_difference_at_shop"];
			columnCash_counted = base.Columns["Cash_counted"];
			columnCash_submitted_to_bank = base.Columns["Cash_submitted_to_bank"];
			columnCash_submitted_to_Ho = base.Columns["Cash_submitted_to_Ho"];
			columnpos_submitted_cash = base.Columns["pos_submitted_cash"];
			columnMisc_Income = base.Columns["Misc_Income"];
			columnOther_InFlow = base.Columns["Other_InFlow"];
			columnOther_OutFlow = base.Columns["Other_OutFlow"];
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		private void InitClass()
		{
			columnShopcashid = new DataColumn("Shopcashid", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnShopcashid);
			columnStart_time = new DataColumn("Start_time", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnStart_time);
			columnEnd_time = new DataColumn("End_time", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnEnd_time);
			columnClose_status = new DataColumn("Close_status", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnClose_status);
			columnOpening_cash = new DataColumn("Opening_cash", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnOpening_cash);
			columnCustomer_receipt = new DataColumn("Customer_receipt", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnCustomer_receipt);
			columnFrom_Ho = new DataColumn("From_Ho", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnFrom_Ho);
			columnFrom_bank = new DataColumn("From_bank", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnFrom_bank);
			columnExpenses = new DataColumn("Expenses", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnExpenses);
			columnSupplier_payment = new DataColumn("Supplier_payment", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnSupplier_payment);
			columnCash_To_Ho = new DataColumn("Cash_To_Ho", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnCash_To_Ho);
			columnCash_To_bank = new DataColumn("Cash_To_bank", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnCash_To_bank);
			columnSkimmed_cash = new DataColumn("Skimmed_cash", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnSkimmed_cash);
			columnCash_To_POS = new DataColumn("Cash_To_POS", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnCash_To_POS);
			columnSystem_cash = new DataColumn("System_cash", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnSystem_cash);
			columnPhysical_cash = new DataColumn("Physical_cash", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnPhysical_cash);
			columnDifference = new DataColumn("Difference", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnDifference);
			columnCash_submitted = new DataColumn("Cash_submitted", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnCash_submitted);
			columnClosing_cash_in_shop = new DataColumn("Closing_cash_in_shop", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnClosing_cash_in_shop);
			columnClosing_cash_in_POS = new DataColumn("Closing_cash_in_POS", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnClosing_cash_in_POS);
			columnCash_difference_at_POS = new DataColumn("Cash_difference_at_POS", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnCash_difference_at_POS);
			columnCash_difference_at_shop = new DataColumn("Cash_difference_at_shop", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnCash_difference_at_shop);
			columnCash_counted = new DataColumn("Cash_counted", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnCash_counted);
			columnCash_submitted_to_bank = new DataColumn("Cash_submitted_to_bank", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnCash_submitted_to_bank);
			columnCash_submitted_to_Ho = new DataColumn("Cash_submitted_to_Ho", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnCash_submitted_to_Ho);
			columnpos_submitted_cash = new DataColumn("pos_submitted_cash", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnpos_submitted_cash);
			columnMisc_Income = new DataColumn("Misc_Income", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnMisc_Income);
			columnOther_InFlow = new DataColumn("Other_InFlow", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnOther_InFlow);
			columnOther_OutFlow = new DataColumn("Other_OutFlow", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnOther_OutFlow);
			columnShopcashid.AllowDBNull = false;
			columnMisc_Income.ReadOnly = true;
			columnOther_InFlow.ReadOnly = true;
			columnOther_OutFlow.ReadOnly = true;
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public sp_shopCahManagmentRow Newsp_shopCahManagmentRow()
		{
			return (sp_shopCahManagmentRow)NewRow();
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new sp_shopCahManagmentRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(sp_shopCahManagmentRow);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (sp_shopCahManagmentRowChanged != null)
			{
				sp_shopCahManagmentRowChanged?.Invoke(this, new sp_shopCahManagmentRowChangeEvent((sp_shopCahManagmentRow)e.Row, e.Action));
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (sp_shopCahManagmentRowChanging != null)
			{
				sp_shopCahManagmentRowChanging?.Invoke(this, new sp_shopCahManagmentRowChangeEvent((sp_shopCahManagmentRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (sp_shopCahManagmentRowDeleted != null)
			{
				sp_shopCahManagmentRowDeleted?.Invoke(this, new sp_shopCahManagmentRowChangeEvent((sp_shopCahManagmentRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (sp_shopCahManagmentRowDeleting != null)
			{
				sp_shopCahManagmentRowDeleting?.Invoke(this, new sp_shopCahManagmentRowChangeEvent((sp_shopCahManagmentRow)e.Row, e.Action));
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public void Removesp_shopCahManagmentRow(sp_shopCahManagmentRow row)
		{
			Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			Release_12185DataSet release_12185DataSet = new Release_12185DataSet();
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
			xmlSchemaAttribute.FixedValue = release_12185DataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "sp_shopCahManagmentDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = release_12185DataSet.GetSchemaSerializable();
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

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class spCreditCardSalesDataTable : TypedTableBase<spCreditCardSalesRow>
	{
		private static List<WeakReference> __ENCList = new List<WeakReference>();

		private DataColumn columnfield_name;

		private DataColumn columnSale_id;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn field_nameColumn => columnfield_name;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public DataColumn Sale_idColumn => columnSale_id;

		[DebuggerNonUserCode]
		[Browsable(false)]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public int Count => Rows.Count;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public spCreditCardSalesRow this[int index] => (spCreditCardSalesRow)Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[method: DebuggerNonUserCode]
		public event spCreditCardSalesRowChangeEventHandler spCreditCardSalesRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[method: DebuggerNonUserCode]
		public event spCreditCardSalesRowChangeEventHandler spCreditCardSalesRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[method: DebuggerNonUserCode]
		public event spCreditCardSalesRowChangeEventHandler spCreditCardSalesRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[method: DebuggerNonUserCode]
		public event spCreditCardSalesRowChangeEventHandler spCreditCardSalesRowDeleted;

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
		public spCreditCardSalesDataTable()
		{
			__ENCAddToList(this);
			TableName = "spCreditCardSales";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		internal spCreditCardSalesDataTable(DataTable table)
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
		protected spCreditCardSalesDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			__ENCAddToList(this);
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public void AddspCreditCardSalesRow(spCreditCardSalesRow row)
		{
			Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public spCreditCardSalesRow AddspCreditCardSalesRow(string field_name, decimal Sale_id)
		{
			spCreditCardSalesRow spCreditCardSalesRow2 = (spCreditCardSalesRow)NewRow();
			object[] itemArray = new object[2] { field_name, Sale_id };
			spCreditCardSalesRow2.ItemArray = itemArray;
			Rows.Add(spCreditCardSalesRow2);
			return spCreditCardSalesRow2;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public override DataTable Clone()
		{
			spCreditCardSalesDataTable spCreditCardSalesDataTable2 = (spCreditCardSalesDataTable)base.Clone();
			spCreditCardSalesDataTable2.InitVars();
			return spCreditCardSalesDataTable2;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new spCreditCardSalesDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		internal void InitVars()
		{
			columnfield_name = base.Columns["field_name"];
			columnSale_id = base.Columns["Sale_id"];
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		private void InitClass()
		{
			columnfield_name = new DataColumn("field_name", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnfield_name);
			columnSale_id = new DataColumn("Sale_id", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnSale_id);
			columnfield_name.MaxLength = 50;
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public spCreditCardSalesRow NewspCreditCardSalesRow()
		{
			return (spCreditCardSalesRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new spCreditCardSalesRow(builder);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		protected override Type GetRowType()
		{
			return typeof(spCreditCardSalesRow);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (spCreditCardSalesRowChanged != null)
			{
				spCreditCardSalesRowChanged?.Invoke(this, new spCreditCardSalesRowChangeEvent((spCreditCardSalesRow)e.Row, e.Action));
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (spCreditCardSalesRowChanging != null)
			{
				spCreditCardSalesRowChanging?.Invoke(this, new spCreditCardSalesRowChangeEvent((spCreditCardSalesRow)e.Row, e.Action));
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (spCreditCardSalesRowDeleted != null)
			{
				spCreditCardSalesRowDeleted?.Invoke(this, new spCreditCardSalesRowChangeEvent((spCreditCardSalesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (spCreditCardSalesRowDeleting != null)
			{
				spCreditCardSalesRowDeleting?.Invoke(this, new spCreditCardSalesRowChangeEvent((spCreditCardSalesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public void RemovespCreditCardSalesRow(spCreditCardSalesRow row)
		{
			Rows.Remove(row);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			Release_12185DataSet release_12185DataSet = new Release_12185DataSet();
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
			xmlSchemaAttribute.FixedValue = release_12185DataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "spCreditCardSalesDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = release_12185DataSet.GetSchemaSerializable();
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

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class spExpensesDataTable : TypedTableBase<spExpensesRow>
	{
		private static List<WeakReference> __ENCList = new List<WeakReference>();

		private DataColumn columnfield_name;

		private DataColumn columnTotAmount;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn field_nameColumn => columnfield_name;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn TotAmountColumn => columnTotAmount;

		[DebuggerNonUserCode]
		[Browsable(false)]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public int Count => Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public spExpensesRow this[int index] => (spExpensesRow)Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[method: DebuggerNonUserCode]
		public event spExpensesRowChangeEventHandler spExpensesRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[method: DebuggerNonUserCode]
		public event spExpensesRowChangeEventHandler spExpensesRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[method: DebuggerNonUserCode]
		public event spExpensesRowChangeEventHandler spExpensesRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[method: DebuggerNonUserCode]
		public event spExpensesRowChangeEventHandler spExpensesRowDeleted;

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
		public spExpensesDataTable()
		{
			__ENCAddToList(this);
			TableName = "spExpenses";
			BeginInit();
			InitClass();
			EndInit();
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		internal spExpensesDataTable(DataTable table)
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
		protected spExpensesDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			__ENCAddToList(this);
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public void AddspExpensesRow(spExpensesRow row)
		{
			Rows.Add(row);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public spExpensesRow AddspExpensesRow(string field_name, decimal TotAmount)
		{
			spExpensesRow spExpensesRow2 = (spExpensesRow)NewRow();
			object[] itemArray = new object[2] { field_name, TotAmount };
			spExpensesRow2.ItemArray = itemArray;
			Rows.Add(spExpensesRow2);
			return spExpensesRow2;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public override DataTable Clone()
		{
			spExpensesDataTable spExpensesDataTable2 = (spExpensesDataTable)base.Clone();
			spExpensesDataTable2.InitVars();
			return spExpensesDataTable2;
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		protected override DataTable CreateInstance()
		{
			return new spExpensesDataTable();
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		internal void InitVars()
		{
			columnfield_name = base.Columns["field_name"];
			columnTotAmount = base.Columns["TotAmount"];
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		private void InitClass()
		{
			columnfield_name = new DataColumn("field_name", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnfield_name);
			columnTotAmount = new DataColumn("TotAmount", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTotAmount);
			columnfield_name.MaxLength = 50;
			columnTotAmount.ReadOnly = true;
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public spExpensesRow NewspExpensesRow()
		{
			return (spExpensesRow)NewRow();
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new spExpensesRow(builder);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		protected override Type GetRowType()
		{
			return typeof(spExpensesRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (spExpensesRowChanged != null)
			{
				spExpensesRowChanged?.Invoke(this, new spExpensesRowChangeEvent((spExpensesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (spExpensesRowChanging != null)
			{
				spExpensesRowChanging?.Invoke(this, new spExpensesRowChangeEvent((spExpensesRow)e.Row, e.Action));
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (spExpensesRowDeleted != null)
			{
				spExpensesRowDeleted?.Invoke(this, new spExpensesRowChangeEvent((spExpensesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (spExpensesRowDeleting != null)
			{
				spExpensesRowDeleting?.Invoke(this, new spExpensesRowChangeEvent((spExpensesRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public void RemovespExpensesRow(spExpensesRow row)
		{
			Rows.Remove(row);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			Release_12185DataSet release_12185DataSet = new Release_12185DataSet();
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
			xmlSchemaAttribute.FixedValue = release_12185DataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "spExpensesDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = release_12185DataSet.GetSchemaSerializable();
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

		private DataColumn columnC_CCommission;

		private DataColumn columnOpeningBalance;

		private DataColumn columnNetC_C_CustomerSales;

		private DataColumn columnreceivedagainstc_c;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public DataColumn POSCodeColumn => columnPOSCode;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn OpeningColumn => columnOpening;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public DataColumn ReceivedColumn => columnReceived;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public DataColumn SalesColumn => columnSales;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn SkimmedColumn => columnSkimmed;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn SubmittedColumn => columnSubmitted;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn SystemCashColumn => columnSystemCash;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public DataColumn PhysicalCashColumn => columnPhysicalCash;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn DifferenceColumn => columnDifference;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public DataColumn NetCashSaleColumn => columnNetCashSale;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn NetCardSaleColumn => columnNetCardSale;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn CreditSaleColumn => columnCreditSale;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public DataColumn CustomerFeeCashColumn => columnCustomerFeeCash;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public DataColumn CustomerFeeCardColumn => columnCustomerFeeCard;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn C_CCommissionColumn => columnC_CCommission;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public DataColumn OpeningBalanceColumn => columnOpeningBalance;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn NetC_C_CustomerSalesColumn => columnNetC_C_CustomerSales;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public DataColumn receivedagainstc_cColumn => columnreceivedagainstc_c;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public int Count => Rows.Count;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public spPOSCashDetailsRow this[int index] => (spPOSCashDetailsRow)Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[method: DebuggerNonUserCode]
		public event spPOSCashDetailsRowChangeEventHandler spPOSCashDetailsRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[method: DebuggerNonUserCode]
		public event spPOSCashDetailsRowChangeEventHandler spPOSCashDetailsRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[method: DebuggerNonUserCode]
		public event spPOSCashDetailsRowChangeEventHandler spPOSCashDetailsRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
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

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public spPOSCashDetailsDataTable()
		{
			__ENCAddToList(this);
			TableName = "spPOSCashDetails";
			BeginInit();
			InitClass();
			EndInit();
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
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

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		protected spPOSCashDetailsDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			__ENCAddToList(this);
			InitVars();
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public void AddspPOSCashDetailsRow(spPOSCashDetailsRow row)
		{
			Rows.Add(row);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public spPOSCashDetailsRow AddspPOSCashDetailsRow(string POSCode, decimal Opening, decimal Received, decimal Sales, decimal Skimmed, decimal Submitted, decimal SystemCash, decimal PhysicalCash, decimal Difference, decimal NetCashSale, decimal NetCardSale, decimal CreditSale, decimal CustomerFeeCash, decimal CustomerFeeCard, decimal C_CCommission, decimal OpeningBalance, decimal NetC_C_CustomerSales, decimal receivedagainstc_c)
		{
			spPOSCashDetailsRow spPOSCashDetailsRow2 = (spPOSCashDetailsRow)NewRow();
			object[] itemArray = new object[18]
			{
				POSCode, Opening, Received, Sales, Skimmed, Submitted, SystemCash, PhysicalCash, Difference, NetCashSale,
				NetCardSale, CreditSale, CustomerFeeCash, CustomerFeeCard, C_CCommission, OpeningBalance, NetC_C_CustomerSales, receivedagainstc_c
			};
			spPOSCashDetailsRow2.ItemArray = itemArray;
			Rows.Add(spPOSCashDetailsRow2);
			return spPOSCashDetailsRow2;
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public override DataTable Clone()
		{
			spPOSCashDetailsDataTable spPOSCashDetailsDataTable2 = (spPOSCashDetailsDataTable)base.Clone();
			spPOSCashDetailsDataTable2.InitVars();
			return spPOSCashDetailsDataTable2;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new spPOSCashDetailsDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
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
			columnC_CCommission = base.Columns["C_CCommission"];
			columnOpeningBalance = base.Columns["OpeningBalance"];
			columnNetC_C_CustomerSales = base.Columns["NetC_C_CustomerSales"];
			columnreceivedagainstc_c = base.Columns["receivedagainstc_c"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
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
			columnC_CCommission = new DataColumn("C_CCommission", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnC_CCommission);
			columnOpeningBalance = new DataColumn("OpeningBalance", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnOpeningBalance);
			columnNetC_C_CustomerSales = new DataColumn("NetC_C_CustomerSales", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnNetC_C_CustomerSales);
			columnreceivedagainstc_c = new DataColumn("receivedagainstc_c", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnreceivedagainstc_c);
			columnPOSCode.MaxLength = 50;
			columnSystemCash.ReadOnly = true;
			columnNetCashSale.ReadOnly = true;
			columnNetCardSale.ReadOnly = true;
			columnCreditSale.ReadOnly = true;
			columnCustomerFeeCash.ReadOnly = true;
			columnCustomerFeeCard.ReadOnly = true;
			columnC_CCommission.ReadOnly = true;
			columnOpeningBalance.ReadOnly = true;
			columnNetC_C_CustomerSales.ReadOnly = true;
			columnreceivedagainstc_c.ReadOnly = true;
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public spPOSCashDetailsRow NewspPOSCashDetailsRow()
		{
			return (spPOSCashDetailsRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new spPOSCashDetailsRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(spPOSCashDetailsRow);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (spPOSCashDetailsRowChanged != null)
			{
				spPOSCashDetailsRowChanged?.Invoke(this, new spPOSCashDetailsRowChangeEvent((spPOSCashDetailsRow)e.Row, e.Action));
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (spPOSCashDetailsRowChanging != null)
			{
				spPOSCashDetailsRowChanging?.Invoke(this, new spPOSCashDetailsRowChangeEvent((spPOSCashDetailsRow)e.Row, e.Action));
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (spPOSCashDetailsRowDeleted != null)
			{
				spPOSCashDetailsRowDeleted?.Invoke(this, new spPOSCashDetailsRowChangeEvent((spPOSCashDetailsRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (spPOSCashDetailsRowDeleting != null)
			{
				spPOSCashDetailsRowDeleting?.Invoke(this, new spPOSCashDetailsRowChangeEvent((spPOSCashDetailsRow)e.Row, e.Action));
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public void RemovespPOSCashDetailsRow(spPOSCashDetailsRow row)
		{
			Rows.Remove(row);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			Release_12185DataSet release_12185DataSet = new Release_12185DataSet();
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
			xmlSchemaAttribute.FixedValue = release_12185DataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "spPOSCashDetailsDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = release_12185DataSet.GetSchemaSerializable();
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

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class spPOSVatSummaryDataTable : TypedTableBase<spPOSVatSummaryRow>
	{
		private static List<WeakReference> __ENCList = new List<WeakReference>();

		private DataColumn columnTotalProVat;

		private DataColumn columnServiceCharges;

		private DataColumn columnSales;

		private DataColumn columnProductDiscAmount;

		private DataColumn columnProductAdjDisc;

		private DataColumn columnCustomerDiscount;

		private DataColumn columnMemberDiscount;

		private DataColumn columnInvoiceCount;

		private DataColumn columnMarketingDiscount;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn TotalProVatColumn => columnTotalProVat;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn ServiceChargesColumn => columnServiceCharges;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public DataColumn SalesColumn => columnSales;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public DataColumn ProductDiscAmountColumn => columnProductDiscAmount;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public DataColumn ProductAdjDiscColumn => columnProductAdjDisc;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public DataColumn CustomerDiscountColumn => columnCustomerDiscount;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public DataColumn MemberDiscountColumn => columnMemberDiscount;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public DataColumn InvoiceCountColumn => columnInvoiceCount;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn MarketingDiscountColumn => columnMarketingDiscount;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		[Browsable(false)]
		public int Count => Rows.Count;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public spPOSVatSummaryRow this[int index] => (spPOSVatSummaryRow)Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[method: DebuggerNonUserCode]
		public event spPOSVatSummaryRowChangeEventHandler spPOSVatSummaryRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[method: DebuggerNonUserCode]
		public event spPOSVatSummaryRowChangeEventHandler spPOSVatSummaryRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[method: DebuggerNonUserCode]
		public event spPOSVatSummaryRowChangeEventHandler spPOSVatSummaryRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[method: DebuggerNonUserCode]
		public event spPOSVatSummaryRowChangeEventHandler spPOSVatSummaryRowDeleted;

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
		public spPOSVatSummaryDataTable()
		{
			__ENCAddToList(this);
			TableName = "spPOSVatSummary";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		internal spPOSVatSummaryDataTable(DataTable table)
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
		protected spPOSVatSummaryDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			__ENCAddToList(this);
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public void AddspPOSVatSummaryRow(spPOSVatSummaryRow row)
		{
			Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public spPOSVatSummaryRow AddspPOSVatSummaryRow(decimal TotalProVat, decimal ServiceCharges, decimal Sales, decimal ProductDiscAmount, decimal ProductAdjDisc, decimal CustomerDiscount, decimal MemberDiscount, decimal InvoiceCount, decimal MarketingDiscount)
		{
			spPOSVatSummaryRow spPOSVatSummaryRow2 = (spPOSVatSummaryRow)NewRow();
			object[] itemArray = new object[9] { TotalProVat, ServiceCharges, Sales, ProductDiscAmount, ProductAdjDisc, CustomerDiscount, MemberDiscount, InvoiceCount, MarketingDiscount };
			spPOSVatSummaryRow2.ItemArray = itemArray;
			Rows.Add(spPOSVatSummaryRow2);
			return spPOSVatSummaryRow2;
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public override DataTable Clone()
		{
			spPOSVatSummaryDataTable spPOSVatSummaryDataTable2 = (spPOSVatSummaryDataTable)base.Clone();
			spPOSVatSummaryDataTable2.InitVars();
			return spPOSVatSummaryDataTable2;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new spPOSVatSummaryDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		internal void InitVars()
		{
			columnTotalProVat = base.Columns["TotalProVat"];
			columnServiceCharges = base.Columns["ServiceCharges"];
			columnSales = base.Columns["Sales"];
			columnProductDiscAmount = base.Columns["ProductDiscAmount"];
			columnProductAdjDisc = base.Columns["ProductAdjDisc"];
			columnCustomerDiscount = base.Columns["CustomerDiscount"];
			columnMemberDiscount = base.Columns["MemberDiscount"];
			columnInvoiceCount = base.Columns["InvoiceCount"];
			columnMarketingDiscount = base.Columns["MarketingDiscount"];
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		private void InitClass()
		{
			columnTotalProVat = new DataColumn("TotalProVat", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTotalProVat);
			columnServiceCharges = new DataColumn("ServiceCharges", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnServiceCharges);
			columnSales = new DataColumn("Sales", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnSales);
			columnProductDiscAmount = new DataColumn("ProductDiscAmount", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnProductDiscAmount);
			columnProductAdjDisc = new DataColumn("ProductAdjDisc", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnProductAdjDisc);
			columnCustomerDiscount = new DataColumn("CustomerDiscount", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnCustomerDiscount);
			columnMemberDiscount = new DataColumn("MemberDiscount", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnMemberDiscount);
			columnInvoiceCount = new DataColumn("InvoiceCount", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnInvoiceCount);
			columnMarketingDiscount = new DataColumn("MarketingDiscount", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnMarketingDiscount);
			columnTotalProVat.ReadOnly = true;
			columnServiceCharges.ReadOnly = true;
			columnSales.ReadOnly = true;
			columnProductDiscAmount.ReadOnly = true;
			columnProductAdjDisc.ReadOnly = true;
			columnCustomerDiscount.ReadOnly = true;
			columnMemberDiscount.ReadOnly = true;
			columnInvoiceCount.ReadOnly = true;
			columnMarketingDiscount.ReadOnly = true;
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public spPOSVatSummaryRow NewspPOSVatSummaryRow()
		{
			return (spPOSVatSummaryRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new spPOSVatSummaryRow(builder);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		protected override Type GetRowType()
		{
			return typeof(spPOSVatSummaryRow);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (spPOSVatSummaryRowChanged != null)
			{
				spPOSVatSummaryRowChanged?.Invoke(this, new spPOSVatSummaryRowChangeEvent((spPOSVatSummaryRow)e.Row, e.Action));
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (spPOSVatSummaryRowChanging != null)
			{
				spPOSVatSummaryRowChanging?.Invoke(this, new spPOSVatSummaryRowChangeEvent((spPOSVatSummaryRow)e.Row, e.Action));
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (spPOSVatSummaryRowDeleted != null)
			{
				spPOSVatSummaryRowDeleted?.Invoke(this, new spPOSVatSummaryRowChangeEvent((spPOSVatSummaryRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (spPOSVatSummaryRowDeleting != null)
			{
				spPOSVatSummaryRowDeleting?.Invoke(this, new spPOSVatSummaryRowChangeEvent((spPOSVatSummaryRow)e.Row, e.Action));
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public void RemovespPOSVatSummaryRow(spPOSVatSummaryRow row)
		{
			Rows.Remove(row);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			Release_12185DataSet release_12185DataSet = new Release_12185DataSet();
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
			xmlSchemaAttribute.FixedValue = release_12185DataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "spPOSVatSummaryDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = release_12185DataSet.GetSchemaSerializable();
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

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class spShopReceiptTendersDataTable : TypedTableBase<spShopReceiptTendersRow>
	{
		private static List<WeakReference> __ENCList = new List<WeakReference>();

		private DataColumn columnTenderName;

		private DataColumn columnTenderAmount;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public DataColumn TenderNameColumn => columnTenderName;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn TenderAmountColumn => columnTenderAmount;

		[Browsable(false)]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public int Count => Rows.Count;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public spShopReceiptTendersRow this[int index] => (spShopReceiptTendersRow)Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[method: DebuggerNonUserCode]
		public event spShopReceiptTendersRowChangeEventHandler spShopReceiptTendersRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[method: DebuggerNonUserCode]
		public event spShopReceiptTendersRowChangeEventHandler spShopReceiptTendersRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[method: DebuggerNonUserCode]
		public event spShopReceiptTendersRowChangeEventHandler spShopReceiptTendersRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[method: DebuggerNonUserCode]
		public event spShopReceiptTendersRowChangeEventHandler spShopReceiptTendersRowDeleted;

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
		public spShopReceiptTendersDataTable()
		{
			__ENCAddToList(this);
			TableName = "spShopReceiptTenders";
			BeginInit();
			InitClass();
			EndInit();
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		internal spShopReceiptTendersDataTable(DataTable table)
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
		protected spShopReceiptTendersDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			__ENCAddToList(this);
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public void AddspShopReceiptTendersRow(spShopReceiptTendersRow row)
		{
			Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public spShopReceiptTendersRow AddspShopReceiptTendersRow(string TenderName, decimal TenderAmount)
		{
			spShopReceiptTendersRow spShopReceiptTendersRow2 = (spShopReceiptTendersRow)NewRow();
			object[] itemArray = new object[2] { TenderName, TenderAmount };
			spShopReceiptTendersRow2.ItemArray = itemArray;
			Rows.Add(spShopReceiptTendersRow2);
			return spShopReceiptTendersRow2;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public override DataTable Clone()
		{
			spShopReceiptTendersDataTable spShopReceiptTendersDataTable2 = (spShopReceiptTendersDataTable)base.Clone();
			spShopReceiptTendersDataTable2.InitVars();
			return spShopReceiptTendersDataTable2;
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		protected override DataTable CreateInstance()
		{
			return new spShopReceiptTendersDataTable();
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		internal void InitVars()
		{
			columnTenderName = base.Columns["TenderName"];
			columnTenderAmount = base.Columns["TenderAmount"];
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		private void InitClass()
		{
			columnTenderName = new DataColumn("TenderName", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnTenderName);
			columnTenderAmount = new DataColumn("TenderAmount", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTenderAmount);
			columnTenderName.ReadOnly = true;
			columnTenderName.MaxLength = 50;
			columnTenderAmount.ReadOnly = true;
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public spShopReceiptTendersRow NewspShopReceiptTendersRow()
		{
			return (spShopReceiptTendersRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new spShopReceiptTendersRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(spShopReceiptTendersRow);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (spShopReceiptTendersRowChanged != null)
			{
				spShopReceiptTendersRowChanged?.Invoke(this, new spShopReceiptTendersRowChangeEvent((spShopReceiptTendersRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (spShopReceiptTendersRowChanging != null)
			{
				spShopReceiptTendersRowChanging?.Invoke(this, new spShopReceiptTendersRowChangeEvent((spShopReceiptTendersRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (spShopReceiptTendersRowDeleted != null)
			{
				spShopReceiptTendersRowDeleted?.Invoke(this, new spShopReceiptTendersRowChangeEvent((spShopReceiptTendersRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (spShopReceiptTendersRowDeleting != null)
			{
				spShopReceiptTendersRowDeleting?.Invoke(this, new spShopReceiptTendersRowChangeEvent((spShopReceiptTendersRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public void RemovespShopReceiptTendersRow(spShopReceiptTendersRow row)
		{
			Rows.Remove(row);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			Release_12185DataSet release_12185DataSet = new Release_12185DataSet();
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
			xmlSchemaAttribute.FixedValue = release_12185DataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "spShopReceiptTendersDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = release_12185DataSet.GetSchemaSerializable();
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

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class spMemeberTypeDiscountDataTable : TypedTableBase<spMemeberTypeDiscountRow>
	{
		private static List<WeakReference> __ENCList = new List<WeakReference>();

		private DataColumn columnFieldName;

		private DataColumn columnDiscountAmount;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn FieldNameColumn => columnFieldName;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn DiscountAmountColumn => columnDiscountAmount;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[Browsable(false)]
		[DebuggerNonUserCode]
		public int Count => Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public spMemeberTypeDiscountRow this[int index] => (spMemeberTypeDiscountRow)Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[method: DebuggerNonUserCode]
		public event spMemeberTypeDiscountRowChangeEventHandler spMemeberTypeDiscountRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[method: DebuggerNonUserCode]
		public event spMemeberTypeDiscountRowChangeEventHandler spMemeberTypeDiscountRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[method: DebuggerNonUserCode]
		public event spMemeberTypeDiscountRowChangeEventHandler spMemeberTypeDiscountRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[method: DebuggerNonUserCode]
		public event spMemeberTypeDiscountRowChangeEventHandler spMemeberTypeDiscountRowDeleted;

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
		public spMemeberTypeDiscountDataTable()
		{
			__ENCAddToList(this);
			TableName = "spMemeberTypeDiscount";
			BeginInit();
			InitClass();
			EndInit();
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		internal spMemeberTypeDiscountDataTable(DataTable table)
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
		protected spMemeberTypeDiscountDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			__ENCAddToList(this);
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public void AddspMemeberTypeDiscountRow(spMemeberTypeDiscountRow row)
		{
			Rows.Add(row);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public spMemeberTypeDiscountRow AddspMemeberTypeDiscountRow(string FieldName, decimal DiscountAmount)
		{
			spMemeberTypeDiscountRow spMemeberTypeDiscountRow2 = (spMemeberTypeDiscountRow)NewRow();
			object[] itemArray = new object[2] { FieldName, DiscountAmount };
			spMemeberTypeDiscountRow2.ItemArray = itemArray;
			Rows.Add(spMemeberTypeDiscountRow2);
			return spMemeberTypeDiscountRow2;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public override DataTable Clone()
		{
			spMemeberTypeDiscountDataTable spMemeberTypeDiscountDataTable2 = (spMemeberTypeDiscountDataTable)base.Clone();
			spMemeberTypeDiscountDataTable2.InitVars();
			return spMemeberTypeDiscountDataTable2;
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		protected override DataTable CreateInstance()
		{
			return new spMemeberTypeDiscountDataTable();
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		internal void InitVars()
		{
			columnFieldName = base.Columns["FieldName"];
			columnDiscountAmount = base.Columns["DiscountAmount"];
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		private void InitClass()
		{
			columnFieldName = new DataColumn("FieldName", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnFieldName);
			columnDiscountAmount = new DataColumn("DiscountAmount", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnDiscountAmount);
			columnFieldName.MaxLength = 50;
			columnDiscountAmount.ReadOnly = true;
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public spMemeberTypeDiscountRow NewspMemeberTypeDiscountRow()
		{
			return (spMemeberTypeDiscountRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new spMemeberTypeDiscountRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(spMemeberTypeDiscountRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (spMemeberTypeDiscountRowChanged != null)
			{
				spMemeberTypeDiscountRowChanged?.Invoke(this, new spMemeberTypeDiscountRowChangeEvent((spMemeberTypeDiscountRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (spMemeberTypeDiscountRowChanging != null)
			{
				spMemeberTypeDiscountRowChanging?.Invoke(this, new spMemeberTypeDiscountRowChangeEvent((spMemeberTypeDiscountRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (spMemeberTypeDiscountRowDeleted != null)
			{
				spMemeberTypeDiscountRowDeleted?.Invoke(this, new spMemeberTypeDiscountRowChangeEvent((spMemeberTypeDiscountRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (spMemeberTypeDiscountRowDeleting != null)
			{
				spMemeberTypeDiscountRowDeleting?.Invoke(this, new spMemeberTypeDiscountRowChangeEvent((spMemeberTypeDiscountRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public void RemovespMemeberTypeDiscountRow(spMemeberTypeDiscountRow row)
		{
			Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			Release_12185DataSet release_12185DataSet = new Release_12185DataSet();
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
			xmlSchemaAttribute.FixedValue = release_12185DataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "spMemeberTypeDiscountDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = release_12185DataSet.GetSchemaSerializable();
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

	public class sp_shopCahManagmentRow : DataRow
	{
		private sp_shopCahManagmentDataTable tablesp_shopCahManagment;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public int Shopcashid
		{
			get
			{
				return Conversions.ToInteger(this[tablesp_shopCahManagment.ShopcashidColumn]);
			}
			set
			{
				this[tablesp_shopCahManagment.ShopcashidColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public DateTime Start_time
		{
			get
			{
				try
				{
					return Conversions.ToDate(this[tablesp_shopCahManagment.Start_timeColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Start_time' in table 'sp_shopCahManagment' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablesp_shopCahManagment.Start_timeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public DateTime End_time
		{
			get
			{
				try
				{
					return Conversions.ToDate(this[tablesp_shopCahManagment.End_timeColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'End_time' in table 'sp_shopCahManagment' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablesp_shopCahManagment.End_timeColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public bool Close_status
		{
			get
			{
				try
				{
					return Conversions.ToBoolean(this[tablesp_shopCahManagment.Close_statusColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Close_status' in table 'sp_shopCahManagment' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablesp_shopCahManagment.Close_statusColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public decimal Opening_cash
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablesp_shopCahManagment.Opening_cashColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Opening_cash' in table 'sp_shopCahManagment' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablesp_shopCahManagment.Opening_cashColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public decimal Customer_receipt
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablesp_shopCahManagment.Customer_receiptColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Customer_receipt' in table 'sp_shopCahManagment' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablesp_shopCahManagment.Customer_receiptColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public decimal From_Ho
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablesp_shopCahManagment.From_HoColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'From_Ho' in table 'sp_shopCahManagment' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablesp_shopCahManagment.From_HoColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public decimal From_bank
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablesp_shopCahManagment.From_bankColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'From_bank' in table 'sp_shopCahManagment' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablesp_shopCahManagment.From_bankColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public decimal Expenses
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablesp_shopCahManagment.ExpensesColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Expenses' in table 'sp_shopCahManagment' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablesp_shopCahManagment.ExpensesColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public decimal Supplier_payment
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablesp_shopCahManagment.Supplier_paymentColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Supplier_payment' in table 'sp_shopCahManagment' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablesp_shopCahManagment.Supplier_paymentColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public decimal Cash_To_Ho
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablesp_shopCahManagment.Cash_To_HoColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Cash_To_Ho' in table 'sp_shopCahManagment' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablesp_shopCahManagment.Cash_To_HoColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public decimal Cash_To_bank
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablesp_shopCahManagment.Cash_To_bankColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Cash_To_bank' in table 'sp_shopCahManagment' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablesp_shopCahManagment.Cash_To_bankColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public decimal Skimmed_cash
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablesp_shopCahManagment.Skimmed_cashColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Skimmed_cash' in table 'sp_shopCahManagment' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablesp_shopCahManagment.Skimmed_cashColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public decimal Cash_To_POS
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablesp_shopCahManagment.Cash_To_POSColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Cash_To_POS' in table 'sp_shopCahManagment' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablesp_shopCahManagment.Cash_To_POSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public decimal System_cash
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablesp_shopCahManagment.System_cashColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'System_cash' in table 'sp_shopCahManagment' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablesp_shopCahManagment.System_cashColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public decimal Physical_cash
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablesp_shopCahManagment.Physical_cashColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Physical_cash' in table 'sp_shopCahManagment' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablesp_shopCahManagment.Physical_cashColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public decimal Difference
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablesp_shopCahManagment.DifferenceColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Difference' in table 'sp_shopCahManagment' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablesp_shopCahManagment.DifferenceColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public decimal Cash_submitted
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablesp_shopCahManagment.Cash_submittedColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Cash_submitted' in table 'sp_shopCahManagment' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablesp_shopCahManagment.Cash_submittedColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public decimal Closing_cash_in_shop
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablesp_shopCahManagment.Closing_cash_in_shopColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Closing_cash_in_shop' in table 'sp_shopCahManagment' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablesp_shopCahManagment.Closing_cash_in_shopColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public decimal Closing_cash_in_POS
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablesp_shopCahManagment.Closing_cash_in_POSColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Closing_cash_in_POS' in table 'sp_shopCahManagment' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablesp_shopCahManagment.Closing_cash_in_POSColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public decimal Cash_difference_at_POS
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablesp_shopCahManagment.Cash_difference_at_POSColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Cash_difference_at_POS' in table 'sp_shopCahManagment' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablesp_shopCahManagment.Cash_difference_at_POSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public decimal Cash_difference_at_shop
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablesp_shopCahManagment.Cash_difference_at_shopColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Cash_difference_at_shop' in table 'sp_shopCahManagment' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablesp_shopCahManagment.Cash_difference_at_shopColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public decimal Cash_counted
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablesp_shopCahManagment.Cash_countedColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Cash_counted' in table 'sp_shopCahManagment' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablesp_shopCahManagment.Cash_countedColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public decimal Cash_submitted_to_bank
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablesp_shopCahManagment.Cash_submitted_to_bankColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Cash_submitted_to_bank' in table 'sp_shopCahManagment' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablesp_shopCahManagment.Cash_submitted_to_bankColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public decimal Cash_submitted_to_Ho
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablesp_shopCahManagment.Cash_submitted_to_HoColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Cash_submitted_to_Ho' in table 'sp_shopCahManagment' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablesp_shopCahManagment.Cash_submitted_to_HoColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public decimal pos_submitted_cash
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablesp_shopCahManagment.pos_submitted_cashColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'pos_submitted_cash' in table 'sp_shopCahManagment' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablesp_shopCahManagment.pos_submitted_cashColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public decimal Misc_Income
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablesp_shopCahManagment.Misc_IncomeColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Misc_Income' in table 'sp_shopCahManagment' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablesp_shopCahManagment.Misc_IncomeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public decimal Other_InFlow
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablesp_shopCahManagment.Other_InFlowColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Other_InFlow' in table 'sp_shopCahManagment' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablesp_shopCahManagment.Other_InFlowColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public decimal Other_OutFlow
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablesp_shopCahManagment.Other_OutFlowColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Other_OutFlow' in table 'sp_shopCahManagment' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablesp_shopCahManagment.Other_OutFlowColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		internal sp_shopCahManagmentRow(DataRowBuilder rb)
			: base(rb)
		{
			tablesp_shopCahManagment = (sp_shopCahManagmentDataTable)Table;
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsStart_timeNull()
		{
			return IsNull(tablesp_shopCahManagment.Start_timeColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public void SetStart_timeNull()
		{
			this[tablesp_shopCahManagment.Start_timeColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public bool IsEnd_timeNull()
		{
			return IsNull(tablesp_shopCahManagment.End_timeColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public void SetEnd_timeNull()
		{
			this[tablesp_shopCahManagment.End_timeColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public bool IsClose_statusNull()
		{
			return IsNull(tablesp_shopCahManagment.Close_statusColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public void SetClose_statusNull()
		{
			this[tablesp_shopCahManagment.Close_statusColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public bool IsOpening_cashNull()
		{
			return IsNull(tablesp_shopCahManagment.Opening_cashColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public void SetOpening_cashNull()
		{
			this[tablesp_shopCahManagment.Opening_cashColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public bool IsCustomer_receiptNull()
		{
			return IsNull(tablesp_shopCahManagment.Customer_receiptColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public void SetCustomer_receiptNull()
		{
			this[tablesp_shopCahManagment.Customer_receiptColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public bool IsFrom_HoNull()
		{
			return IsNull(tablesp_shopCahManagment.From_HoColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public void SetFrom_HoNull()
		{
			this[tablesp_shopCahManagment.From_HoColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsFrom_bankNull()
		{
			return IsNull(tablesp_shopCahManagment.From_bankColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public void SetFrom_bankNull()
		{
			this[tablesp_shopCahManagment.From_bankColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsExpensesNull()
		{
			return IsNull(tablesp_shopCahManagment.ExpensesColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public void SetExpensesNull()
		{
			this[tablesp_shopCahManagment.ExpensesColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsSupplier_paymentNull()
		{
			return IsNull(tablesp_shopCahManagment.Supplier_paymentColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public void SetSupplier_paymentNull()
		{
			this[tablesp_shopCahManagment.Supplier_paymentColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsCash_To_HoNull()
		{
			return IsNull(tablesp_shopCahManagment.Cash_To_HoColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public void SetCash_To_HoNull()
		{
			this[tablesp_shopCahManagment.Cash_To_HoColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsCash_To_bankNull()
		{
			return IsNull(tablesp_shopCahManagment.Cash_To_bankColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public void SetCash_To_bankNull()
		{
			this[tablesp_shopCahManagment.Cash_To_bankColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public bool IsSkimmed_cashNull()
		{
			return IsNull(tablesp_shopCahManagment.Skimmed_cashColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public void SetSkimmed_cashNull()
		{
			this[tablesp_shopCahManagment.Skimmed_cashColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsCash_To_POSNull()
		{
			return IsNull(tablesp_shopCahManagment.Cash_To_POSColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public void SetCash_To_POSNull()
		{
			this[tablesp_shopCahManagment.Cash_To_POSColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public bool IsSystem_cashNull()
		{
			return IsNull(tablesp_shopCahManagment.System_cashColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public void SetSystem_cashNull()
		{
			this[tablesp_shopCahManagment.System_cashColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public bool IsPhysical_cashNull()
		{
			return IsNull(tablesp_shopCahManagment.Physical_cashColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public void SetPhysical_cashNull()
		{
			this[tablesp_shopCahManagment.Physical_cashColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsDifferenceNull()
		{
			return IsNull(tablesp_shopCahManagment.DifferenceColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public void SetDifferenceNull()
		{
			this[tablesp_shopCahManagment.DifferenceColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsCash_submittedNull()
		{
			return IsNull(tablesp_shopCahManagment.Cash_submittedColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public void SetCash_submittedNull()
		{
			this[tablesp_shopCahManagment.Cash_submittedColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsClosing_cash_in_shopNull()
		{
			return IsNull(tablesp_shopCahManagment.Closing_cash_in_shopColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public void SetClosing_cash_in_shopNull()
		{
			this[tablesp_shopCahManagment.Closing_cash_in_shopColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public bool IsClosing_cash_in_POSNull()
		{
			return IsNull(tablesp_shopCahManagment.Closing_cash_in_POSColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public void SetClosing_cash_in_POSNull()
		{
			this[tablesp_shopCahManagment.Closing_cash_in_POSColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public bool IsCash_difference_at_POSNull()
		{
			return IsNull(tablesp_shopCahManagment.Cash_difference_at_POSColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public void SetCash_difference_at_POSNull()
		{
			this[tablesp_shopCahManagment.Cash_difference_at_POSColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsCash_difference_at_shopNull()
		{
			return IsNull(tablesp_shopCahManagment.Cash_difference_at_shopColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public void SetCash_difference_at_shopNull()
		{
			this[tablesp_shopCahManagment.Cash_difference_at_shopColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public bool IsCash_countedNull()
		{
			return IsNull(tablesp_shopCahManagment.Cash_countedColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public void SetCash_countedNull()
		{
			this[tablesp_shopCahManagment.Cash_countedColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public bool IsCash_submitted_to_bankNull()
		{
			return IsNull(tablesp_shopCahManagment.Cash_submitted_to_bankColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public void SetCash_submitted_to_bankNull()
		{
			this[tablesp_shopCahManagment.Cash_submitted_to_bankColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public bool IsCash_submitted_to_HoNull()
		{
			return IsNull(tablesp_shopCahManagment.Cash_submitted_to_HoColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public void SetCash_submitted_to_HoNull()
		{
			this[tablesp_shopCahManagment.Cash_submitted_to_HoColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public bool Ispos_submitted_cashNull()
		{
			return IsNull(tablesp_shopCahManagment.pos_submitted_cashColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public void Setpos_submitted_cashNull()
		{
			this[tablesp_shopCahManagment.pos_submitted_cashColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public bool IsMisc_IncomeNull()
		{
			return IsNull(tablesp_shopCahManagment.Misc_IncomeColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public void SetMisc_IncomeNull()
		{
			this[tablesp_shopCahManagment.Misc_IncomeColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public bool IsOther_InFlowNull()
		{
			return IsNull(tablesp_shopCahManagment.Other_InFlowColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public void SetOther_InFlowNull()
		{
			this[tablesp_shopCahManagment.Other_InFlowColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public bool IsOther_OutFlowNull()
		{
			return IsNull(tablesp_shopCahManagment.Other_OutFlowColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public void SetOther_OutFlowNull()
		{
			this[tablesp_shopCahManagment.Other_OutFlowColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}
	}

	public class spCreditCardSalesRow : DataRow
	{
		private spCreditCardSalesDataTable tablespCreditCardSales;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public string field_name
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespCreditCardSales.field_nameColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'field_name' in table 'spCreditCardSales' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespCreditCardSales.field_nameColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public decimal Sale_id
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablespCreditCardSales.Sale_idColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Sale_id' in table 'spCreditCardSales' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespCreditCardSales.Sale_idColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		internal spCreditCardSalesRow(DataRowBuilder rb)
			: base(rb)
		{
			tablespCreditCardSales = (spCreditCardSalesDataTable)Table;
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public bool Isfield_nameNull()
		{
			return IsNull(tablespCreditCardSales.field_nameColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public void Setfield_nameNull()
		{
			this[tablespCreditCardSales.field_nameColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsSale_idNull()
		{
			return IsNull(tablespCreditCardSales.Sale_idColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public void SetSale_idNull()
		{
			this[tablespCreditCardSales.Sale_idColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}
	}

	public class spExpensesRow : DataRow
	{
		private spExpensesDataTable tablespExpenses;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public string field_name
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespExpenses.field_nameColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'field_name' in table 'spExpenses' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespExpenses.field_nameColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public decimal TotAmount
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablespExpenses.TotAmountColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'TotAmount' in table 'spExpenses' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespExpenses.TotAmountColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		internal spExpensesRow(DataRowBuilder rb)
			: base(rb)
		{
			tablespExpenses = (spExpensesDataTable)Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public bool Isfield_nameNull()
		{
			return IsNull(tablespExpenses.field_nameColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public void Setfield_nameNull()
		{
			this[tablespExpenses.field_nameColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public bool IsTotAmountNull()
		{
			return IsNull(tablespExpenses.TotAmountColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public void SetTotAmountNull()
		{
			this[tablespExpenses.TotAmountColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}
	}

	public class spPOSCashDetailsRow : DataRow
	{
		private spPOSCashDetailsDataTable tablespPOSCashDetails;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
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
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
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

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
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

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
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

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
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

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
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

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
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

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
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

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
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
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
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

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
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

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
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

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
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

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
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

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public decimal C_CCommission
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablespPOSCashDetails.C_CCommissionColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'C_CCommission' in table 'spPOSCashDetails' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespPOSCashDetails.C_CCommissionColumn] = value;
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

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public decimal NetC_C_CustomerSales
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablespPOSCashDetails.NetC_C_CustomerSalesColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'NetC_C_CustomerSales' in table 'spPOSCashDetails' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespPOSCashDetails.NetC_C_CustomerSalesColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public decimal receivedagainstc_c
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablespPOSCashDetails.receivedagainstc_cColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'receivedagainstc_c' in table 'spPOSCashDetails' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespPOSCashDetails.receivedagainstc_cColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		internal spPOSCashDetailsRow(DataRowBuilder rb)
			: base(rb)
		{
			tablespPOSCashDetails = (spPOSCashDetailsDataTable)Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public bool IsPOSCodeNull()
		{
			return IsNull(tablespPOSCashDetails.POSCodeColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public void SetPOSCodeNull()
		{
			this[tablespPOSCashDetails.POSCodeColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsOpeningNull()
		{
			return IsNull(tablespPOSCashDetails.OpeningColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public void SetOpeningNull()
		{
			this[tablespPOSCashDetails.OpeningColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public bool IsReceivedNull()
		{
			return IsNull(tablespPOSCashDetails.ReceivedColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public void SetReceivedNull()
		{
			this[tablespPOSCashDetails.ReceivedColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsSalesNull()
		{
			return IsNull(tablespPOSCashDetails.SalesColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public void SetSalesNull()
		{
			this[tablespPOSCashDetails.SalesColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public bool IsSkimmedNull()
		{
			return IsNull(tablespPOSCashDetails.SkimmedColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public void SetSkimmedNull()
		{
			this[tablespPOSCashDetails.SkimmedColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsSubmittedNull()
		{
			return IsNull(tablespPOSCashDetails.SubmittedColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public void SetSubmittedNull()
		{
			this[tablespPOSCashDetails.SubmittedColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsSystemCashNull()
		{
			return IsNull(tablespPOSCashDetails.SystemCashColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public void SetSystemCashNull()
		{
			this[tablespPOSCashDetails.SystemCashColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsPhysicalCashNull()
		{
			return IsNull(tablespPOSCashDetails.PhysicalCashColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public void SetPhysicalCashNull()
		{
			this[tablespPOSCashDetails.PhysicalCashColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public bool IsDifferenceNull()
		{
			return IsNull(tablespPOSCashDetails.DifferenceColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public void SetDifferenceNull()
		{
			this[tablespPOSCashDetails.DifferenceColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsNetCashSaleNull()
		{
			return IsNull(tablespPOSCashDetails.NetCashSaleColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public void SetNetCashSaleNull()
		{
			this[tablespPOSCashDetails.NetCashSaleColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsNetCardSaleNull()
		{
			return IsNull(tablespPOSCashDetails.NetCardSaleColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public void SetNetCardSaleNull()
		{
			this[tablespPOSCashDetails.NetCardSaleColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public bool IsCreditSaleNull()
		{
			return IsNull(tablespPOSCashDetails.CreditSaleColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public void SetCreditSaleNull()
		{
			this[tablespPOSCashDetails.CreditSaleColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsCustomerFeeCashNull()
		{
			return IsNull(tablespPOSCashDetails.CustomerFeeCashColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public void SetCustomerFeeCashNull()
		{
			this[tablespPOSCashDetails.CustomerFeeCashColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public bool IsCustomerFeeCardNull()
		{
			return IsNull(tablespPOSCashDetails.CustomerFeeCardColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public void SetCustomerFeeCardNull()
		{
			this[tablespPOSCashDetails.CustomerFeeCardColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public bool IsC_CCommissionNull()
		{
			return IsNull(tablespPOSCashDetails.C_CCommissionColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public void SetC_CCommissionNull()
		{
			this[tablespPOSCashDetails.C_CCommissionColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsOpeningBalanceNull()
		{
			return IsNull(tablespPOSCashDetails.OpeningBalanceColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public void SetOpeningBalanceNull()
		{
			this[tablespPOSCashDetails.OpeningBalanceColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public bool IsNetC_C_CustomerSalesNull()
		{
			return IsNull(tablespPOSCashDetails.NetC_C_CustomerSalesColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public void SetNetC_C_CustomerSalesNull()
		{
			this[tablespPOSCashDetails.NetC_C_CustomerSalesColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public bool Isreceivedagainstc_cNull()
		{
			return IsNull(tablespPOSCashDetails.receivedagainstc_cColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public void Setreceivedagainstc_cNull()
		{
			this[tablespPOSCashDetails.receivedagainstc_cColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}
	}

	public class spPOSVatSummaryRow : DataRow
	{
		private spPOSVatSummaryDataTable tablespPOSVatSummary;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public decimal TotalProVat
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablespPOSVatSummary.TotalProVatColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'TotalProVat' in table 'spPOSVatSummary' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespPOSVatSummary.TotalProVatColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public decimal ServiceCharges
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablespPOSVatSummary.ServiceChargesColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'ServiceCharges' in table 'spPOSVatSummary' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespPOSVatSummary.ServiceChargesColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public decimal Sales
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablespPOSVatSummary.SalesColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Sales' in table 'spPOSVatSummary' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespPOSVatSummary.SalesColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public decimal ProductDiscAmount
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablespPOSVatSummary.ProductDiscAmountColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'ProductDiscAmount' in table 'spPOSVatSummary' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespPOSVatSummary.ProductDiscAmountColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public decimal ProductAdjDisc
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablespPOSVatSummary.ProductAdjDiscColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'ProductAdjDisc' in table 'spPOSVatSummary' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespPOSVatSummary.ProductAdjDiscColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public decimal CustomerDiscount
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablespPOSVatSummary.CustomerDiscountColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'CustomerDiscount' in table 'spPOSVatSummary' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespPOSVatSummary.CustomerDiscountColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public decimal MemberDiscount
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablespPOSVatSummary.MemberDiscountColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'MemberDiscount' in table 'spPOSVatSummary' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespPOSVatSummary.MemberDiscountColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public decimal InvoiceCount
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablespPOSVatSummary.InvoiceCountColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'InvoiceCount' in table 'spPOSVatSummary' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespPOSVatSummary.InvoiceCountColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public decimal MarketingDiscount
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablespPOSVatSummary.MarketingDiscountColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'MarketingDiscount' in table 'spPOSVatSummary' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespPOSVatSummary.MarketingDiscountColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		internal spPOSVatSummaryRow(DataRowBuilder rb)
			: base(rb)
		{
			tablespPOSVatSummary = (spPOSVatSummaryDataTable)Table;
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsTotalProVatNull()
		{
			return IsNull(tablespPOSVatSummary.TotalProVatColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public void SetTotalProVatNull()
		{
			this[tablespPOSVatSummary.TotalProVatColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public bool IsServiceChargesNull()
		{
			return IsNull(tablespPOSVatSummary.ServiceChargesColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public void SetServiceChargesNull()
		{
			this[tablespPOSVatSummary.ServiceChargesColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsSalesNull()
		{
			return IsNull(tablespPOSVatSummary.SalesColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public void SetSalesNull()
		{
			this[tablespPOSVatSummary.SalesColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsProductDiscAmountNull()
		{
			return IsNull(tablespPOSVatSummary.ProductDiscAmountColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public void SetProductDiscAmountNull()
		{
			this[tablespPOSVatSummary.ProductDiscAmountColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsProductAdjDiscNull()
		{
			return IsNull(tablespPOSVatSummary.ProductAdjDiscColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public void SetProductAdjDiscNull()
		{
			this[tablespPOSVatSummary.ProductAdjDiscColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public bool IsCustomerDiscountNull()
		{
			return IsNull(tablespPOSVatSummary.CustomerDiscountColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public void SetCustomerDiscountNull()
		{
			this[tablespPOSVatSummary.CustomerDiscountColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsMemberDiscountNull()
		{
			return IsNull(tablespPOSVatSummary.MemberDiscountColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public void SetMemberDiscountNull()
		{
			this[tablespPOSVatSummary.MemberDiscountColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public bool IsInvoiceCountNull()
		{
			return IsNull(tablespPOSVatSummary.InvoiceCountColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public void SetInvoiceCountNull()
		{
			this[tablespPOSVatSummary.InvoiceCountColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public bool IsMarketingDiscountNull()
		{
			return IsNull(tablespPOSVatSummary.MarketingDiscountColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public void SetMarketingDiscountNull()
		{
			this[tablespPOSVatSummary.MarketingDiscountColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}
	}

	public class spShopReceiptTendersRow : DataRow
	{
		private spShopReceiptTendersDataTable tablespShopReceiptTenders;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public string TenderName
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespShopReceiptTenders.TenderNameColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'TenderName' in table 'spShopReceiptTenders' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespShopReceiptTenders.TenderNameColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public decimal TenderAmount
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablespShopReceiptTenders.TenderAmountColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'TenderAmount' in table 'spShopReceiptTenders' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespShopReceiptTenders.TenderAmountColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		internal spShopReceiptTendersRow(DataRowBuilder rb)
			: base(rb)
		{
			tablespShopReceiptTenders = (spShopReceiptTendersDataTable)Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public bool IsTenderNameNull()
		{
			return IsNull(tablespShopReceiptTenders.TenderNameColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public void SetTenderNameNull()
		{
			this[tablespShopReceiptTenders.TenderNameColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public bool IsTenderAmountNull()
		{
			return IsNull(tablespShopReceiptTenders.TenderAmountColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public void SetTenderAmountNull()
		{
			this[tablespShopReceiptTenders.TenderAmountColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}
	}

	public class spMemeberTypeDiscountRow : DataRow
	{
		private spMemeberTypeDiscountDataTable tablespMemeberTypeDiscount;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public string FieldName
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespMemeberTypeDiscount.FieldNameColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'FieldName' in table 'spMemeberTypeDiscount' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespMemeberTypeDiscount.FieldNameColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public decimal DiscountAmount
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablespMemeberTypeDiscount.DiscountAmountColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'DiscountAmount' in table 'spMemeberTypeDiscount' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespMemeberTypeDiscount.DiscountAmountColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		internal spMemeberTypeDiscountRow(DataRowBuilder rb)
			: base(rb)
		{
			tablespMemeberTypeDiscount = (spMemeberTypeDiscountDataTable)Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public bool IsFieldNameNull()
		{
			return IsNull(tablespMemeberTypeDiscount.FieldNameColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public void SetFieldNameNull()
		{
			this[tablespMemeberTypeDiscount.FieldNameColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public bool IsDiscountAmountNull()
		{
			return IsNull(tablespMemeberTypeDiscount.DiscountAmountColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public void SetDiscountAmountNull()
		{
			this[tablespMemeberTypeDiscount.DiscountAmountColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	public class sp_shopCahManagmentRowChangeEvent : EventArgs
	{
		private sp_shopCahManagmentRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public sp_shopCahManagmentRow Row => eventRow;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public sp_shopCahManagmentRowChangeEvent(sp_shopCahManagmentRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	public class spCreditCardSalesRowChangeEvent : EventArgs
	{
		private spCreditCardSalesRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public spCreditCardSalesRow Row => eventRow;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public spCreditCardSalesRowChangeEvent(spCreditCardSalesRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	public class spExpensesRowChangeEvent : EventArgs
	{
		private spExpensesRow eventRow;

		private DataRowAction eventAction;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public spExpensesRow Row => eventRow;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public spExpensesRowChangeEvent(spExpensesRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	public class spPOSCashDetailsRowChangeEvent : EventArgs
	{
		private spPOSCashDetailsRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public spPOSCashDetailsRow Row => eventRow;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public DataRowAction Action => eventAction;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public spPOSCashDetailsRowChangeEvent(spPOSCashDetailsRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	public class spPOSVatSummaryRowChangeEvent : EventArgs
	{
		private spPOSVatSummaryRow eventRow;

		private DataRowAction eventAction;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public spPOSVatSummaryRow Row => eventRow;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public DataRowAction Action => eventAction;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public spPOSVatSummaryRowChangeEvent(spPOSVatSummaryRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	public class spShopReceiptTendersRowChangeEvent : EventArgs
	{
		private spShopReceiptTendersRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public spShopReceiptTendersRow Row => eventRow;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		public spShopReceiptTendersRowChangeEvent(spShopReceiptTendersRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	public class spMemeberTypeDiscountRowChangeEvent : EventArgs
	{
		private spMemeberTypeDiscountRow eventRow;

		private DataRowAction eventAction;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public spMemeberTypeDiscountRow Row => eventRow;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public DataRowAction Action => eventAction;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
		[DebuggerNonUserCode]
		public spMemeberTypeDiscountRowChangeEvent(spMemeberTypeDiscountRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private sp_shopCahManagmentDataTable tablesp_shopCahManagment;

	private spCreditCardSalesDataTable tablespCreditCardSales;

	private spExpensesDataTable tablespExpenses;

	private spPOSCashDetailsDataTable tablespPOSCashDetails;

	private spPOSVatSummaryDataTable tablespPOSVatSummary;

	private spShopReceiptTendersDataTable tablespShopReceiptTenders;

	private spMemeberTypeDiscountDataTable tablespMemeberTypeDiscount;

	private SchemaSerializationMode _schemaSerializationMode;

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[DebuggerNonUserCode]
	[Browsable(false)]
	public sp_shopCahManagmentDataTable sp_shopCahManagment => tablesp_shopCahManagment;

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[Browsable(false)]
	public spCreditCardSalesDataTable spCreditCardSales => tablespCreditCardSales;

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	[DebuggerNonUserCode]
	[Browsable(false)]
	public spExpensesDataTable spExpenses => tablespExpenses;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	public spPOSCashDetailsDataTable spPOSCashDetails => tablespPOSCashDetails;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	public spPOSVatSummaryDataTable spPOSVatSummary => tablespPOSVatSummary;

	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[Browsable(false)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	public spShopReceiptTendersDataTable spShopReceiptTenders => tablespShopReceiptTenders;

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[Browsable(false)]
	[DebuggerNonUserCode]
	public spMemeberTypeDiscountDataTable spMemeberTypeDiscount => tablespMemeberTypeDiscount;

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
	[Browsable(true)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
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

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public new DataTableCollection Tables => base.Tables;

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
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
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	public Release_12185DataSet()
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
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	protected Release_12185DataSet(SerializationInfo info, StreamingContext context)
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
			if (dataSet.Tables["sp_shopCahManagment"] != null)
			{
				base.Tables.Add(new sp_shopCahManagmentDataTable(dataSet.Tables["sp_shopCahManagment"]));
			}
			if (dataSet.Tables["spCreditCardSales"] != null)
			{
				base.Tables.Add(new spCreditCardSalesDataTable(dataSet.Tables["spCreditCardSales"]));
			}
			if (dataSet.Tables["spExpenses"] != null)
			{
				base.Tables.Add(new spExpensesDataTable(dataSet.Tables["spExpenses"]));
			}
			if (dataSet.Tables["spPOSCashDetails"] != null)
			{
				base.Tables.Add(new spPOSCashDetailsDataTable(dataSet.Tables["spPOSCashDetails"]));
			}
			if (dataSet.Tables["spPOSVatSummary"] != null)
			{
				base.Tables.Add(new spPOSVatSummaryDataTable(dataSet.Tables["spPOSVatSummary"]));
			}
			if (dataSet.Tables["spShopReceiptTenders"] != null)
			{
				base.Tables.Add(new spShopReceiptTendersDataTable(dataSet.Tables["spShopReceiptTenders"]));
			}
			if (dataSet.Tables["spMemeberTypeDiscount"] != null)
			{
				base.Tables.Add(new spMemeberTypeDiscountDataTable(dataSet.Tables["spMemeberTypeDiscount"]));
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

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	[DebuggerNonUserCode]
	public override DataSet Clone()
	{
		Release_12185DataSet release_12185DataSet = (Release_12185DataSet)base.Clone();
		release_12185DataSet.InitVars();
		release_12185DataSet.SchemaSerializationMode = SchemaSerializationMode;
		return release_12185DataSet;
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

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	[DebuggerNonUserCode]
	protected override void ReadXmlSerializable(XmlReader reader)
	{
		if (DetermineSchemaSerializationMode(reader) == SchemaSerializationMode.IncludeSchema)
		{
			Reset();
			DataSet dataSet = new DataSet();
			dataSet.ReadXml(reader);
			if (dataSet.Tables["sp_shopCahManagment"] != null)
			{
				base.Tables.Add(new sp_shopCahManagmentDataTable(dataSet.Tables["sp_shopCahManagment"]));
			}
			if (dataSet.Tables["spCreditCardSales"] != null)
			{
				base.Tables.Add(new spCreditCardSalesDataTable(dataSet.Tables["spCreditCardSales"]));
			}
			if (dataSet.Tables["spExpenses"] != null)
			{
				base.Tables.Add(new spExpensesDataTable(dataSet.Tables["spExpenses"]));
			}
			if (dataSet.Tables["spPOSCashDetails"] != null)
			{
				base.Tables.Add(new spPOSCashDetailsDataTable(dataSet.Tables["spPOSCashDetails"]));
			}
			if (dataSet.Tables["spPOSVatSummary"] != null)
			{
				base.Tables.Add(new spPOSVatSummaryDataTable(dataSet.Tables["spPOSVatSummary"]));
			}
			if (dataSet.Tables["spShopReceiptTenders"] != null)
			{
				base.Tables.Add(new spShopReceiptTendersDataTable(dataSet.Tables["spShopReceiptTenders"]));
			}
			if (dataSet.Tables["spMemeberTypeDiscount"] != null)
			{
				base.Tables.Add(new spMemeberTypeDiscountDataTable(dataSet.Tables["spMemeberTypeDiscount"]));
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

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	[DebuggerNonUserCode]
	internal void InitVars()
	{
		InitVars(initTable: true);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	internal void InitVars(bool initTable)
	{
		tablesp_shopCahManagment = (sp_shopCahManagmentDataTable)base.Tables["sp_shopCahManagment"];
		if (initTable && tablesp_shopCahManagment != null)
		{
			tablesp_shopCahManagment.InitVars();
		}
		tablespCreditCardSales = (spCreditCardSalesDataTable)base.Tables["spCreditCardSales"];
		if (initTable && tablespCreditCardSales != null)
		{
			tablespCreditCardSales.InitVars();
		}
		tablespExpenses = (spExpensesDataTable)base.Tables["spExpenses"];
		if (initTable && tablespExpenses != null)
		{
			tablespExpenses.InitVars();
		}
		tablespPOSCashDetails = (spPOSCashDetailsDataTable)base.Tables["spPOSCashDetails"];
		if (initTable && tablespPOSCashDetails != null)
		{
			tablespPOSCashDetails.InitVars();
		}
		tablespPOSVatSummary = (spPOSVatSummaryDataTable)base.Tables["spPOSVatSummary"];
		if (initTable && tablespPOSVatSummary != null)
		{
			tablespPOSVatSummary.InitVars();
		}
		tablespShopReceiptTenders = (spShopReceiptTendersDataTable)base.Tables["spShopReceiptTenders"];
		if (initTable && tablespShopReceiptTenders != null)
		{
			tablespShopReceiptTenders.InitVars();
		}
		tablespMemeberTypeDiscount = (spMemeberTypeDiscountDataTable)base.Tables["spMemeberTypeDiscount"];
		if (initTable && tablespMemeberTypeDiscount != null)
		{
			tablespMemeberTypeDiscount.InitVars();
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	[DebuggerNonUserCode]
	private void InitClass()
	{
		DataSetName = "Release_12185DataSet";
		Prefix = "";
		Namespace = "http://tempuri.org/Release_12185DataSet.xsd";
		EnforceConstraints = true;
		SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
		tablesp_shopCahManagment = new sp_shopCahManagmentDataTable();
		base.Tables.Add(tablesp_shopCahManagment);
		tablespCreditCardSales = new spCreditCardSalesDataTable();
		base.Tables.Add(tablespCreditCardSales);
		tablespExpenses = new spExpensesDataTable();
		base.Tables.Add(tablespExpenses);
		tablespPOSCashDetails = new spPOSCashDetailsDataTable();
		base.Tables.Add(tablespPOSCashDetails);
		tablespPOSVatSummary = new spPOSVatSummaryDataTable();
		base.Tables.Add(tablespPOSVatSummary);
		tablespShopReceiptTenders = new spShopReceiptTendersDataTable();
		base.Tables.Add(tablespShopReceiptTenders);
		tablespMemeberTypeDiscount = new spMemeberTypeDiscountDataTable();
		base.Tables.Add(tablespMemeberTypeDiscount);
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	[DebuggerNonUserCode]
	private bool ShouldSerializesp_shopCahManagment()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	private bool ShouldSerializespCreditCardSales()
	{
		return false;
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	[DebuggerNonUserCode]
	private bool ShouldSerializespExpenses()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	private bool ShouldSerializespPOSCashDetails()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	private bool ShouldSerializespPOSVatSummary()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	private bool ShouldSerializespShopReceiptTenders()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	private bool ShouldSerializespMemeberTypeDiscount()
	{
		return false;
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	[DebuggerNonUserCode]
	private void SchemaChanged(object sender, CollectionChangeEventArgs e)
	{
		if (e.Action == CollectionChangeAction.Remove)
		{
			InitVars();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	public static XmlSchemaComplexType GetTypedDataSetSchema(XmlSchemaSet xs)
	{
		Release_12185DataSet release_12185DataSet = new Release_12185DataSet();
		XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
		XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
		XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
		xmlSchemaAny.Namespace = release_12185DataSet.Namespace;
		xmlSchemaSequence.Items.Add(xmlSchemaAny);
		xmlSchemaComplexType.Particle = xmlSchemaSequence;
		XmlSchema schemaSerializable = release_12185DataSet.GetSchemaSerializable();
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
