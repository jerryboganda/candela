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
[XmlRoot("CandelaKELDataSet")]
[ToolboxItem(true)]
[DesignerCategory("code")]
[XmlSchemaProvider("GetTypedDataSetSchema")]
[HelpKeyword("vs.data.DataSet")]
public class CandelaKELDataSet : DataSet
{
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void spBillInvoiceNewRowChangeEventHandler(object sender, spBillInvoiceNewRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void spPOSLineItemDetailRowChangeEventHandler(object sender, spPOSLineItemDetailRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void spSalesInvoiceNewLCRowChangeEventHandler(object sender, spSalesInvoiceNewLCRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void spSalesInvoiceRestaurantRowChangeEventHandler(object sender, spSalesInvoiceRestaurantRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void sp_PrdItemKitchenWiseRowChangeEventHandler(object sender, sp_PrdItemKitchenWiseRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void spSalesInvoiceNewRowChangeEventHandler(object sender, spSalesInvoiceNewRowChangeEvent e);

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void ProductSalesPurchHistoryRowChangeEventHandler(object sender, ProductSalesPurchHistoryRowChangeEvent e);

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class spBillInvoiceNewDataTable : TypedTableBase<spBillInvoiceNewRow>
	{
		private static List<WeakReference> __ENCList = new List<WeakReference>();

		private DataColumn columnsale_id;

		private DataColumn columnGT_amount;

		private DataColumn columnMark_Discount;

		private DataColumn columnNT_amount;

		private DataColumn columnadjustment_amount;

		private DataColumn columnsale_date;

		private DataColumn columnitem_name;

		private DataColumn columnProduct_code;

		private DataColumn columnqty;

		private DataColumn columnproduct_discount_amount;

		private DataColumn columnmem_discount_amount;

		private DataColumn columnpos_code;

		private DataColumn columnAddress;

		private DataColumn columnphone1;

		private DataColumn columnmember_no;

		private DataColumn columnmember_name;

		private DataColumn columnInvoice_Caption;

		private DataColumn columnInvoice_Company_Name;

		private DataColumn columnInvoice_Product_Name;

		private DataColumn columnPrint_Inv_No;

		private DataColumn columnFooter_1;

		private DataColumn columnFooter_2;

		private DataColumn columnMOP;

		private DataColumn columnSTN_no;

		private DataColumn columnNTN_no;

		private DataColumn columnPrint_STN;

		private DataColumn columnprint_NTN;

		private DataColumn columnSalePerson;

		private DataColumn columncust_cash;

		private DataColumn columncust_bal;

		private DataColumn columnComments;

		private DataColumn columnCust_name;

		private DataColumn columnTechnicaldetails;

		private DataColumn columnDesigner;

		private DataColumn columnPrint_Invoice_Header;

		private DataColumn columnPrint_Product_Code;

		private DataColumn columnRound_Factor;

		private DataColumn columnEnable_Decimal;

		private DataColumn columnUnit_Price;

		private DataColumn columnpro_vat;

		private DataColumn columnAmount_rounding;

		private DataColumn columnBatch_No;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn sale_idColumn => columnsale_id;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn GT_amountColumn => columnGT_amount;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn Mark_DiscountColumn => columnMark_Discount;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn NT_amountColumn => columnNT_amount;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn adjustment_amountColumn => columnadjustment_amount;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn sale_dateColumn => columnsale_date;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn item_nameColumn => columnitem_name;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn Product_codeColumn => columnProduct_code;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn qtyColumn => columnqty;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn product_discount_amountColumn => columnproduct_discount_amount;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn mem_discount_amountColumn => columnmem_discount_amount;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn pos_codeColumn => columnpos_code;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn AddressColumn => columnAddress;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn phone1Column => columnphone1;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn member_noColumn => columnmember_no;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn member_nameColumn => columnmember_name;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn Invoice_CaptionColumn => columnInvoice_Caption;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn Invoice_Company_NameColumn => columnInvoice_Company_Name;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn Invoice_Product_NameColumn => columnInvoice_Product_Name;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn Print_Inv_NoColumn => columnPrint_Inv_No;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn Footer_1Column => columnFooter_1;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn Footer_2Column => columnFooter_2;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn MOPColumn => columnMOP;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn STN_noColumn => columnSTN_no;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn NTN_noColumn => columnNTN_no;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn Print_STNColumn => columnPrint_STN;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn print_NTNColumn => columnprint_NTN;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn SalePersonColumn => columnSalePerson;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn cust_cashColumn => columncust_cash;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn cust_balColumn => columncust_bal;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn CommentsColumn => columnComments;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn Cust_nameColumn => columnCust_name;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn TechnicaldetailsColumn => columnTechnicaldetails;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn DesignerColumn => columnDesigner;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn Print_Invoice_HeaderColumn => columnPrint_Invoice_Header;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn Print_Product_CodeColumn => columnPrint_Product_Code;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn Round_FactorColumn => columnRound_Factor;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn Enable_DecimalColumn => columnEnable_Decimal;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn Unit_PriceColumn => columnUnit_Price;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn pro_vatColumn => columnpro_vat;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn Amount_roundingColumn => columnAmount_rounding;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn Batch_NoColumn => columnBatch_No;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		[Browsable(false)]
		public int Count => Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public spBillInvoiceNewRow this[int index] => (spBillInvoiceNewRow)Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[method: DebuggerNonUserCode]
		public event spBillInvoiceNewRowChangeEventHandler spBillInvoiceNewRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[method: DebuggerNonUserCode]
		public event spBillInvoiceNewRowChangeEventHandler spBillInvoiceNewRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[method: DebuggerNonUserCode]
		public event spBillInvoiceNewRowChangeEventHandler spBillInvoiceNewRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[method: DebuggerNonUserCode]
		public event spBillInvoiceNewRowChangeEventHandler spBillInvoiceNewRowDeleted;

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
		public spBillInvoiceNewDataTable()
		{
			base.ColumnChanging += spBillInvoiceNewDataTable_ColumnChanging;
			spBillInvoiceNewRowChanging += spBillInvoiceNewDataTable_spBillInvoiceNewRowChanging;
			__ENCAddToList(this);
			TableName = "spBillInvoiceNew";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal spBillInvoiceNewDataTable(DataTable table)
		{
			base.ColumnChanging += spBillInvoiceNewDataTable_ColumnChanging;
			spBillInvoiceNewRowChanging += spBillInvoiceNewDataTable_spBillInvoiceNewRowChanging;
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
		protected spBillInvoiceNewDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			base.ColumnChanging += spBillInvoiceNewDataTable_ColumnChanging;
			spBillInvoiceNewRowChanging += spBillInvoiceNewDataTable_spBillInvoiceNewRowChanging;
			__ENCAddToList(this);
			InitVars();
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void AddspBillInvoiceNewRow(spBillInvoiceNewRow row)
		{
			Rows.Add(row);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public spBillInvoiceNewRow AddspBillInvoiceNewRow(string sale_id, decimal GT_amount, decimal Mark_Discount, decimal NT_amount, decimal adjustment_amount, DateTime sale_date, string item_name, string Product_code, decimal qty, decimal product_discount_amount, decimal mem_discount_amount, string pos_code, string Address, string phone1, string member_no, string member_name, string Invoice_Caption, string Invoice_Company_Name, string Invoice_Product_Name, string Print_Inv_No, string Footer_1, string Footer_2, string MOP, string STN_no, string NTN_no, bool Print_STN, bool print_NTN, string SalePerson, decimal cust_cash, decimal cust_bal, string Comments, string Cust_name, string Technicaldetails, string Designer, string Print_Invoice_Header, string Print_Product_Code, string Round_Factor, string Enable_Decimal, decimal Unit_Price, decimal pro_vat, string Amount_rounding, string Batch_No)
		{
			spBillInvoiceNewRow spBillInvoiceNewRow2 = (spBillInvoiceNewRow)NewRow();
			object[] itemArray = new object[42]
			{
				sale_id, GT_amount, Mark_Discount, NT_amount, adjustment_amount, sale_date, item_name, Product_code, qty, product_discount_amount,
				mem_discount_amount, pos_code, Address, phone1, member_no, member_name, Invoice_Caption, Invoice_Company_Name, Invoice_Product_Name, Print_Inv_No,
				Footer_1, Footer_2, MOP, STN_no, NTN_no, Print_STN, print_NTN, SalePerson, cust_cash, cust_bal,
				Comments, Cust_name, Technicaldetails, Designer, Print_Invoice_Header, Print_Product_Code, Round_Factor, Enable_Decimal, Unit_Price, pro_vat,
				Amount_rounding, Batch_No
			};
			spBillInvoiceNewRow2.ItemArray = itemArray;
			Rows.Add(spBillInvoiceNewRow2);
			return spBillInvoiceNewRow2;
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public override DataTable Clone()
		{
			spBillInvoiceNewDataTable spBillInvoiceNewDataTable2 = (spBillInvoiceNewDataTable)base.Clone();
			spBillInvoiceNewDataTable2.InitVars();
			return spBillInvoiceNewDataTable2;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new spBillInvoiceNewDataTable();
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		internal void InitVars()
		{
			columnsale_id = base.Columns["sale_id"];
			columnGT_amount = base.Columns["GT_amount"];
			columnMark_Discount = base.Columns["Mark_Discount"];
			columnNT_amount = base.Columns["NT_amount"];
			columnadjustment_amount = base.Columns["adjustment_amount"];
			columnsale_date = base.Columns["sale_date"];
			columnitem_name = base.Columns["item_name"];
			columnProduct_code = base.Columns["Product_code"];
			columnqty = base.Columns["qty"];
			columnproduct_discount_amount = base.Columns["product_discount_amount"];
			columnmem_discount_amount = base.Columns["mem_discount_amount"];
			columnpos_code = base.Columns["pos_code"];
			columnAddress = base.Columns["Address"];
			columnphone1 = base.Columns["phone1"];
			columnmember_no = base.Columns["member_no"];
			columnmember_name = base.Columns["member_name"];
			columnInvoice_Caption = base.Columns["Invoice_Caption"];
			columnInvoice_Company_Name = base.Columns["Invoice_Company_Name"];
			columnInvoice_Product_Name = base.Columns["Invoice_Product_Name"];
			columnPrint_Inv_No = base.Columns["Print_Inv_No"];
			columnFooter_1 = base.Columns["Footer_1"];
			columnFooter_2 = base.Columns["Footer_2"];
			columnMOP = base.Columns["MOP"];
			columnSTN_no = base.Columns["STN_no"];
			columnNTN_no = base.Columns["NTN_no"];
			columnPrint_STN = base.Columns["Print_STN"];
			columnprint_NTN = base.Columns["print_NTN"];
			columnSalePerson = base.Columns["SalePerson"];
			columncust_cash = base.Columns["cust_cash"];
			columncust_bal = base.Columns["cust_bal"];
			columnComments = base.Columns["Comments"];
			columnCust_name = base.Columns["Cust_name"];
			columnTechnicaldetails = base.Columns["Technicaldetails"];
			columnDesigner = base.Columns["Designer"];
			columnPrint_Invoice_Header = base.Columns["Print_Invoice_Header"];
			columnPrint_Product_Code = base.Columns["Print_Product_Code"];
			columnRound_Factor = base.Columns["Round_Factor"];
			columnEnable_Decimal = base.Columns["Enable_Decimal"];
			columnUnit_Price = base.Columns["Unit_Price"];
			columnpro_vat = base.Columns["pro_vat"];
			columnAmount_rounding = base.Columns["Amount_rounding"];
			columnBatch_No = base.Columns["Batch_No"];
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		private void InitClass()
		{
			columnsale_id = new DataColumn("sale_id", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnsale_id);
			columnGT_amount = new DataColumn("GT_amount", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnGT_amount);
			columnMark_Discount = new DataColumn("Mark_Discount", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnMark_Discount);
			columnNT_amount = new DataColumn("NT_amount", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnNT_amount);
			columnadjustment_amount = new DataColumn("adjustment_amount", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnadjustment_amount);
			columnsale_date = new DataColumn("sale_date", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnsale_date);
			columnitem_name = new DataColumn("item_name", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnitem_name);
			columnProduct_code = new DataColumn("Product_code", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnProduct_code);
			columnqty = new DataColumn("qty", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnqty);
			columnproduct_discount_amount = new DataColumn("product_discount_amount", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnproduct_discount_amount);
			columnmem_discount_amount = new DataColumn("mem_discount_amount", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnmem_discount_amount);
			columnpos_code = new DataColumn("pos_code", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnpos_code);
			columnAddress = new DataColumn("Address", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnAddress);
			columnphone1 = new DataColumn("phone1", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnphone1);
			columnmember_no = new DataColumn("member_no", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnmember_no);
			columnmember_name = new DataColumn("member_name", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnmember_name);
			columnInvoice_Caption = new DataColumn("Invoice_Caption", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnInvoice_Caption);
			columnInvoice_Company_Name = new DataColumn("Invoice_Company_Name", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnInvoice_Company_Name);
			columnInvoice_Product_Name = new DataColumn("Invoice_Product_Name", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnInvoice_Product_Name);
			columnPrint_Inv_No = new DataColumn("Print_Inv_No", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPrint_Inv_No);
			columnFooter_1 = new DataColumn("Footer_1", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnFooter_1);
			columnFooter_2 = new DataColumn("Footer_2", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnFooter_2);
			columnMOP = new DataColumn("MOP", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnMOP);
			columnSTN_no = new DataColumn("STN_no", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnSTN_no);
			columnNTN_no = new DataColumn("NTN_no", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnNTN_no);
			columnPrint_STN = new DataColumn("Print_STN", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnPrint_STN);
			columnprint_NTN = new DataColumn("print_NTN", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnprint_NTN);
			columnSalePerson = new DataColumn("SalePerson", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnSalePerson);
			columncust_cash = new DataColumn("cust_cash", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columncust_cash);
			columncust_bal = new DataColumn("cust_bal", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columncust_bal);
			columnComments = new DataColumn("Comments", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnComments);
			columnCust_name = new DataColumn("Cust_name", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnCust_name);
			columnTechnicaldetails = new DataColumn("Technicaldetails", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnTechnicaldetails);
			columnDesigner = new DataColumn("Designer", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnDesigner);
			columnPrint_Invoice_Header = new DataColumn("Print_Invoice_Header", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPrint_Invoice_Header);
			columnPrint_Product_Code = new DataColumn("Print_Product_Code", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPrint_Product_Code);
			columnRound_Factor = new DataColumn("Round_Factor", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnRound_Factor);
			columnEnable_Decimal = new DataColumn("Enable_Decimal", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnEnable_Decimal);
			columnUnit_Price = new DataColumn("Unit_Price", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnUnit_Price);
			columnpro_vat = new DataColumn("pro_vat", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnpro_vat);
			columnAmount_rounding = new DataColumn("Amount_rounding", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnAmount_rounding);
			columnBatch_No = new DataColumn("Batch_No", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnBatch_No);
			columnsale_id.ReadOnly = true;
			columnsale_id.MaxLength = 30;
			columnitem_name.MaxLength = 350;
			columnProduct_code.ReadOnly = true;
			columnProduct_code.MaxLength = 250;
			columnqty.AllowDBNull = false;
			columnproduct_discount_amount.ReadOnly = true;
			columnmem_discount_amount.ReadOnly = true;
			columnpos_code.MaxLength = 5;
			columnAddress.MaxLength = 500;
			columnphone1.MaxLength = 25;
			columnmember_no.ReadOnly = true;
			columnmember_no.MaxLength = 16;
			columnmember_name.MaxLength = 50;
			columnInvoice_Caption.ReadOnly = true;
			columnInvoice_Caption.MaxLength = 250;
			columnInvoice_Company_Name.ReadOnly = true;
			columnInvoice_Company_Name.MaxLength = 250;
			columnInvoice_Product_Name.ReadOnly = true;
			columnInvoice_Product_Name.MaxLength = 250;
			columnPrint_Inv_No.ReadOnly = true;
			columnPrint_Inv_No.MaxLength = 250;
			columnFooter_1.ReadOnly = true;
			columnFooter_1.MaxLength = 1000;
			columnFooter_2.ReadOnly = true;
			columnFooter_2.MaxLength = 250;
			columnMOP.ReadOnly = true;
			columnMOP.MaxLength = 12;
			columnSTN_no.MaxLength = 50;
			columnNTN_no.MaxLength = 50;
			columnSalePerson.MaxLength = 50;
			columnComments.MaxLength = 250;
			columnCust_name.MaxLength = 50;
			columnTechnicaldetails.MaxLength = 250;
			columnDesigner.MaxLength = 50;
			columnPrint_Invoice_Header.ReadOnly = true;
			columnPrint_Invoice_Header.MaxLength = 250;
			columnPrint_Product_Code.ReadOnly = true;
			columnPrint_Product_Code.MaxLength = 250;
			columnRound_Factor.ReadOnly = true;
			columnRound_Factor.MaxLength = 250;
			columnEnable_Decimal.ReadOnly = true;
			columnEnable_Decimal.MaxLength = 250;
			columnUnit_Price.ReadOnly = true;
			columnpro_vat.ReadOnly = true;
			columnAmount_rounding.ReadOnly = true;
			columnAmount_rounding.MaxLength = 250;
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public spBillInvoiceNewRow NewspBillInvoiceNewRow()
		{
			return (spBillInvoiceNewRow)NewRow();
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new spBillInvoiceNewRow(builder);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		protected override Type GetRowType()
		{
			return typeof(spBillInvoiceNewRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (spBillInvoiceNewRowChanged != null)
			{
				spBillInvoiceNewRowChanged?.Invoke(this, new spBillInvoiceNewRowChangeEvent((spBillInvoiceNewRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (spBillInvoiceNewRowChanging != null)
			{
				spBillInvoiceNewRowChanging?.Invoke(this, new spBillInvoiceNewRowChangeEvent((spBillInvoiceNewRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (spBillInvoiceNewRowDeleted != null)
			{
				spBillInvoiceNewRowDeleted?.Invoke(this, new spBillInvoiceNewRowChangeEvent((spBillInvoiceNewRow)e.Row, e.Action));
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (spBillInvoiceNewRowDeleting != null)
			{
				spBillInvoiceNewRowDeleting?.Invoke(this, new spBillInvoiceNewRowChangeEvent((spBillInvoiceNewRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemovespBillInvoiceNewRow(spBillInvoiceNewRow row)
		{
			Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			CandelaKELDataSet candelaKELDataSet = new CandelaKELDataSet();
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
			xmlSchemaAttribute.FixedValue = candelaKELDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "spBillInvoiceNewDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = candelaKELDataSet.GetSchemaSerializable();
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

		private void spBillInvoiceNewDataTable_ColumnChanging(object sender, DataColumnChangeEventArgs e)
		{
			if (Operators.CompareString(e.Column.ColumnName, sale_dateColumn.ColumnName, TextCompare: false) != 0)
			{
			}
		}

		private void spBillInvoiceNewDataTable_spBillInvoiceNewRowChanging(object sender, spBillInvoiceNewRowChangeEvent e)
		{
		}
	}

	/// <summary>
	/// Represents the strongly named DataTable class.
	/// </summary>
	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class spPOSLineItemDetailDataTable : TypedTableBase<spPOSLineItemDetailRow>
	{
		private static List<WeakReference> __ENCList = new List<WeakReference>();

		private DataColumn columnSUMS;

		private DataColumn columnfield_name;

		private DataColumn columnInvoices;

		private DataColumn columnType;

		private DataColumn columnCash;

		private DataColumn columnCredit;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn SUMSColumn => columnSUMS;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn field_nameColumn => columnfield_name;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn InvoicesColumn => columnInvoices;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn TypeColumn => columnType;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn CashColumn => columnCash;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn CreditColumn => columnCredit;

		[DebuggerNonUserCode]
		[Browsable(false)]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public spPOSLineItemDetailRow this[int index] => (spPOSLineItemDetailRow)Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[method: DebuggerNonUserCode]
		public event spPOSLineItemDetailRowChangeEventHandler spPOSLineItemDetailRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[method: DebuggerNonUserCode]
		public event spPOSLineItemDetailRowChangeEventHandler spPOSLineItemDetailRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[method: DebuggerNonUserCode]
		public event spPOSLineItemDetailRowChangeEventHandler spPOSLineItemDetailRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[method: DebuggerNonUserCode]
		public event spPOSLineItemDetailRowChangeEventHandler spPOSLineItemDetailRowDeleted;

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
		public spPOSLineItemDetailDataTable()
		{
			base.ColumnChanging += spPOSLineItemDetailDataTable_ColumnChanging;
			__ENCAddToList(this);
			TableName = "spPOSLineItemDetail";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal spPOSLineItemDetailDataTable(DataTable table)
		{
			base.ColumnChanging += spPOSLineItemDetailDataTable_ColumnChanging;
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
		protected spPOSLineItemDetailDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			base.ColumnChanging += spPOSLineItemDetailDataTable_ColumnChanging;
			__ENCAddToList(this);
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddspPOSLineItemDetailRow(spPOSLineItemDetailRow row)
		{
			Rows.Add(row);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public spPOSLineItemDetailRow AddspPOSLineItemDetailRow(decimal SUMS, string field_name, int Invoices, string Type, decimal Cash, decimal Credit)
		{
			spPOSLineItemDetailRow spPOSLineItemDetailRow2 = (spPOSLineItemDetailRow)NewRow();
			object[] itemArray = new object[6] { SUMS, field_name, Invoices, Type, Cash, Credit };
			spPOSLineItemDetailRow2.ItemArray = itemArray;
			Rows.Add(spPOSLineItemDetailRow2);
			return spPOSLineItemDetailRow2;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public override DataTable Clone()
		{
			spPOSLineItemDetailDataTable spPOSLineItemDetailDataTable2 = (spPOSLineItemDetailDataTable)base.Clone();
			spPOSLineItemDetailDataTable2.InitVars();
			return spPOSLineItemDetailDataTable2;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new spPOSLineItemDetailDataTable();
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		internal void InitVars()
		{
			columnSUMS = base.Columns["SUMS"];
			columnfield_name = base.Columns["field_name"];
			columnInvoices = base.Columns["Invoices"];
			columnType = base.Columns["Type"];
			columnCash = base.Columns["Cash"];
			columnCredit = base.Columns["Credit"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnSUMS = new DataColumn("SUMS", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnSUMS);
			columnfield_name = new DataColumn("field_name", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnfield_name);
			columnInvoices = new DataColumn("Invoices", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnInvoices);
			columnType = new DataColumn("Type", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnType);
			columnCash = new DataColumn("Cash", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnCash);
			columnCredit = new DataColumn("Credit", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnCredit);
			columnSUMS.ReadOnly = true;
			columnfield_name.MaxLength = 50;
			columnInvoices.ReadOnly = true;
			columnType.ReadOnly = true;
			columnType.MaxLength = 6;
			columnCash.ReadOnly = true;
			columnCredit.ReadOnly = true;
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public spPOSLineItemDetailRow NewspPOSLineItemDetailRow()
		{
			return (spPOSLineItemDetailRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new spPOSLineItemDetailRow(builder);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		protected override Type GetRowType()
		{
			return typeof(spPOSLineItemDetailRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (spPOSLineItemDetailRowChanged != null)
			{
				spPOSLineItemDetailRowChanged?.Invoke(this, new spPOSLineItemDetailRowChangeEvent((spPOSLineItemDetailRow)e.Row, e.Action));
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (spPOSLineItemDetailRowChanging != null)
			{
				spPOSLineItemDetailRowChanging?.Invoke(this, new spPOSLineItemDetailRowChangeEvent((spPOSLineItemDetailRow)e.Row, e.Action));
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (spPOSLineItemDetailRowDeleted != null)
			{
				spPOSLineItemDetailRowDeleted?.Invoke(this, new spPOSLineItemDetailRowChangeEvent((spPOSLineItemDetailRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (spPOSLineItemDetailRowDeleting != null)
			{
				spPOSLineItemDetailRowDeleting?.Invoke(this, new spPOSLineItemDetailRowChangeEvent((spPOSLineItemDetailRow)e.Row, e.Action));
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void RemovespPOSLineItemDetailRow(spPOSLineItemDetailRow row)
		{
			Rows.Remove(row);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			CandelaKELDataSet candelaKELDataSet = new CandelaKELDataSet();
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
			xmlSchemaAttribute.FixedValue = candelaKELDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "spPOSLineItemDetailDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = candelaKELDataSet.GetSchemaSerializable();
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

		private void spPOSLineItemDetailDataTable_ColumnChanging(object sender, DataColumnChangeEventArgs e)
		{
			if (Operators.CompareString(e.Column.ColumnName, field_nameColumn.ColumnName, TextCompare: false) != 0)
			{
			}
		}
	}

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class spSalesInvoiceNewLCDataTable : TypedTableBase<spSalesInvoiceNewLCRow>
	{
		private static List<WeakReference> __ENCList = new List<WeakReference>();

		private DataColumn columnsale_id;

		private DataColumn columnGT_amount;

		private DataColumn columnMark_Discount;

		private DataColumn columnNT_amount;

		private DataColumn columnadjustment_amount;

		private DataColumn columnsale_date;

		private DataColumn columnitem_name;

		private DataColumn columnProduct_code;

		private DataColumn columnUnit_Price;

		private DataColumn columnqty;

		private DataColumn columnpro_weight;

		private DataColumn columnproduct_discount_amount;

		private DataColumn columnmem_discount_amount;

		private DataColumn columnpos_code;

		private DataColumn columnAddress;

		private DataColumn columnphone1;

		private DataColumn columnmember_no;

		private DataColumn columnmember_name;

		private DataColumn columnInvoice_Caption;

		private DataColumn columnInvoice_Company_Name;

		private DataColumn columnInvoice_Product_Name;

		private DataColumn columnPrint_Inv_No;

		private DataColumn columnFooter_1;

		private DataColumn columnFooter_2;

		private DataColumn columnMOP;

		private DataColumn columnSTN_no;

		private DataColumn columnNTN_no;

		private DataColumn columnPrint_STN;

		private DataColumn columnprint_NTN;

		private DataColumn columnSalePerson;

		private DataColumn columncust_cash;

		private DataColumn columncust_bal;

		private DataColumn columnComments;

		private DataColumn columnCust_name;

		private DataColumn columnTechnicaldetails;

		private DataColumn columnDesigner;

		private DataColumn columnPrint_Invoice_Header;

		private DataColumn columnPrint_Product_Code;

		private DataColumn columnRound_Factor;

		private DataColumn columnEnable_Decimal;

		private DataColumn columnShowInvoiceLogo;

		private DataColumn columnpro_vat;

		private DataColumn columnAmount_rounding;

		private DataColumn columnBatch_No;

		private DataColumn columnadditional_tax;

		private DataColumn columnadditional_tax_percent;

		private DataColumn columnTotalForVatOnly;

		private DataColumn columnvat_type;

		private DataColumn columnTaged_Price;

		private DataColumn columnUnit_Measure;

		private DataColumn columnshop_id;

		private DataColumn columnEarned_Points;

		private DataColumn columnRedeemed_Points;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn sale_idColumn => columnsale_id;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn GT_amountColumn => columnGT_amount;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn Mark_DiscountColumn => columnMark_Discount;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn NT_amountColumn => columnNT_amount;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn adjustment_amountColumn => columnadjustment_amount;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn sale_dateColumn => columnsale_date;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn item_nameColumn => columnitem_name;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn Product_codeColumn => columnProduct_code;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn Unit_PriceColumn => columnUnit_Price;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn qtyColumn => columnqty;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn pro_weightColumn => columnpro_weight;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn product_discount_amountColumn => columnproduct_discount_amount;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn mem_discount_amountColumn => columnmem_discount_amount;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn pos_codeColumn => columnpos_code;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn AddressColumn => columnAddress;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn phone1Column => columnphone1;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn member_noColumn => columnmember_no;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn member_nameColumn => columnmember_name;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn Invoice_CaptionColumn => columnInvoice_Caption;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn Invoice_Company_NameColumn => columnInvoice_Company_Name;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn Invoice_Product_NameColumn => columnInvoice_Product_Name;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn Print_Inv_NoColumn => columnPrint_Inv_No;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn Footer_1Column => columnFooter_1;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn Footer_2Column => columnFooter_2;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn MOPColumn => columnMOP;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn STN_noColumn => columnSTN_no;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn NTN_noColumn => columnNTN_no;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn Print_STNColumn => columnPrint_STN;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn print_NTNColumn => columnprint_NTN;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn SalePersonColumn => columnSalePerson;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn cust_cashColumn => columncust_cash;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn cust_balColumn => columncust_bal;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn CommentsColumn => columnComments;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn Cust_nameColumn => columnCust_name;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TechnicaldetailsColumn => columnTechnicaldetails;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn DesignerColumn => columnDesigner;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn Print_Invoice_HeaderColumn => columnPrint_Invoice_Header;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn Print_Product_CodeColumn => columnPrint_Product_Code;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn Round_FactorColumn => columnRound_Factor;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn Enable_DecimalColumn => columnEnable_Decimal;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ShowInvoiceLogoColumn => columnShowInvoiceLogo;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn pro_vatColumn => columnpro_vat;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn Amount_roundingColumn => columnAmount_rounding;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn Batch_NoColumn => columnBatch_No;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn additional_taxColumn => columnadditional_tax;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn additional_tax_percentColumn => columnadditional_tax_percent;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn TotalForVatOnlyColumn => columnTotalForVatOnly;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn vat_typeColumn => columnvat_type;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn Taged_PriceColumn => columnTaged_Price;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn Unit_MeasureColumn => columnUnit_Measure;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn shop_idColumn => columnshop_id;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn Earned_PointsColumn => columnEarned_Points;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn Redeemed_PointsColumn => columnRedeemed_Points;

		[DebuggerNonUserCode]
		[Browsable(false)]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => Rows.Count;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public spSalesInvoiceNewLCRow this[int index] => (spSalesInvoiceNewLCRow)Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[method: DebuggerNonUserCode]
		public event spSalesInvoiceNewLCRowChangeEventHandler spSalesInvoiceNewLCRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[method: DebuggerNonUserCode]
		public event spSalesInvoiceNewLCRowChangeEventHandler spSalesInvoiceNewLCRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[method: DebuggerNonUserCode]
		public event spSalesInvoiceNewLCRowChangeEventHandler spSalesInvoiceNewLCRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[method: DebuggerNonUserCode]
		public event spSalesInvoiceNewLCRowChangeEventHandler spSalesInvoiceNewLCRowDeleted;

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
		public spSalesInvoiceNewLCDataTable()
		{
			__ENCAddToList(this);
			TableName = "spSalesInvoiceNewLC";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal spSalesInvoiceNewLCDataTable(DataTable table)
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
		protected spSalesInvoiceNewLCDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			__ENCAddToList(this);
			InitVars();
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void AddspSalesInvoiceNewLCRow(spSalesInvoiceNewLCRow row)
		{
			Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public spSalesInvoiceNewLCRow AddspSalesInvoiceNewLCRow(string sale_id, decimal GT_amount, decimal Mark_Discount, decimal NT_amount, decimal adjustment_amount, DateTime sale_date, string item_name, string Product_code, decimal Unit_Price, decimal qty, decimal pro_weight, decimal product_discount_amount, decimal mem_discount_amount, string pos_code, string Address, string phone1, string member_no, string member_name, string Invoice_Caption, string Invoice_Company_Name, string Invoice_Product_Name, string Print_Inv_No, string Footer_1, string Footer_2, string MOP, string STN_no, string NTN_no, bool Print_STN, bool print_NTN, string SalePerson, decimal cust_cash, decimal cust_bal, string Comments, string Cust_name, string Technicaldetails, string Designer, string Print_Invoice_Header, string Print_Product_Code, string Round_Factor, string Enable_Decimal, string ShowInvoiceLogo, decimal pro_vat, string Amount_rounding, string Batch_No, decimal additional_tax, decimal additional_tax_percent, decimal TotalForVatOnly, string vat_type, decimal Taged_Price, string Unit_Measure, decimal shop_id, decimal Earned_Points, decimal Redeemed_Points)
		{
			spSalesInvoiceNewLCRow spSalesInvoiceNewLCRow2 = (spSalesInvoiceNewLCRow)NewRow();
			object[] itemArray = new object[53]
			{
				sale_id, GT_amount, Mark_Discount, NT_amount, adjustment_amount, sale_date, item_name, Product_code, Unit_Price, qty,
				pro_weight, product_discount_amount, mem_discount_amount, pos_code, Address, phone1, member_no, member_name, Invoice_Caption, Invoice_Company_Name,
				Invoice_Product_Name, Print_Inv_No, Footer_1, Footer_2, MOP, STN_no, NTN_no, Print_STN, print_NTN, SalePerson,
				cust_cash, cust_bal, Comments, Cust_name, Technicaldetails, Designer, Print_Invoice_Header, Print_Product_Code, Round_Factor, Enable_Decimal,
				ShowInvoiceLogo, pro_vat, Amount_rounding, Batch_No, additional_tax, additional_tax_percent, TotalForVatOnly, vat_type, Taged_Price, Unit_Measure,
				shop_id, Earned_Points, Redeemed_Points
			};
			spSalesInvoiceNewLCRow2.ItemArray = itemArray;
			Rows.Add(spSalesInvoiceNewLCRow2);
			return spSalesInvoiceNewLCRow2;
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public override DataTable Clone()
		{
			spSalesInvoiceNewLCDataTable spSalesInvoiceNewLCDataTable2 = (spSalesInvoiceNewLCDataTable)base.Clone();
			spSalesInvoiceNewLCDataTable2.InitVars();
			return spSalesInvoiceNewLCDataTable2;
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		protected override DataTable CreateInstance()
		{
			return new spSalesInvoiceNewLCDataTable();
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		internal void InitVars()
		{
			columnsale_id = base.Columns["sale_id"];
			columnGT_amount = base.Columns["GT_amount"];
			columnMark_Discount = base.Columns["Mark_Discount"];
			columnNT_amount = base.Columns["NT_amount"];
			columnadjustment_amount = base.Columns["adjustment_amount"];
			columnsale_date = base.Columns["sale_date"];
			columnitem_name = base.Columns["item_name"];
			columnProduct_code = base.Columns["Product_code"];
			columnUnit_Price = base.Columns["Unit_Price"];
			columnqty = base.Columns["qty"];
			columnpro_weight = base.Columns["pro_weight"];
			columnproduct_discount_amount = base.Columns["product_discount_amount"];
			columnmem_discount_amount = base.Columns["mem_discount_amount"];
			columnpos_code = base.Columns["pos_code"];
			columnAddress = base.Columns["Address"];
			columnphone1 = base.Columns["phone1"];
			columnmember_no = base.Columns["member_no"];
			columnmember_name = base.Columns["member_name"];
			columnInvoice_Caption = base.Columns["Invoice_Caption"];
			columnInvoice_Company_Name = base.Columns["Invoice_Company_Name"];
			columnInvoice_Product_Name = base.Columns["Invoice_Product_Name"];
			columnPrint_Inv_No = base.Columns["Print_Inv_No"];
			columnFooter_1 = base.Columns["Footer_1"];
			columnFooter_2 = base.Columns["Footer_2"];
			columnMOP = base.Columns["MOP"];
			columnSTN_no = base.Columns["STN_no"];
			columnNTN_no = base.Columns["NTN_no"];
			columnPrint_STN = base.Columns["Print_STN"];
			columnprint_NTN = base.Columns["print_NTN"];
			columnSalePerson = base.Columns["SalePerson"];
			columncust_cash = base.Columns["cust_cash"];
			columncust_bal = base.Columns["cust_bal"];
			columnComments = base.Columns["Comments"];
			columnCust_name = base.Columns["Cust_name"];
			columnTechnicaldetails = base.Columns["Technicaldetails"];
			columnDesigner = base.Columns["Designer"];
			columnPrint_Invoice_Header = base.Columns["Print_Invoice_Header"];
			columnPrint_Product_Code = base.Columns["Print_Product_Code"];
			columnRound_Factor = base.Columns["Round_Factor"];
			columnEnable_Decimal = base.Columns["Enable_Decimal"];
			columnShowInvoiceLogo = base.Columns["ShowInvoiceLogo"];
			columnpro_vat = base.Columns["pro_vat"];
			columnAmount_rounding = base.Columns["Amount_rounding"];
			columnBatch_No = base.Columns["Batch_No"];
			columnadditional_tax = base.Columns["additional_tax"];
			columnadditional_tax_percent = base.Columns["additional_tax_percent"];
			columnTotalForVatOnly = base.Columns["TotalForVatOnly"];
			columnvat_type = base.Columns["vat_type"];
			columnTaged_Price = base.Columns["Taged_Price"];
			columnUnit_Measure = base.Columns["Unit_Measure"];
			columnshop_id = base.Columns["shop_id"];
			columnEarned_Points = base.Columns["Earned_Points"];
			columnRedeemed_Points = base.Columns["Redeemed_Points"];
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		private void InitClass()
		{
			columnsale_id = new DataColumn("sale_id", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnsale_id);
			columnGT_amount = new DataColumn("GT_amount", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnGT_amount);
			columnMark_Discount = new DataColumn("Mark_Discount", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnMark_Discount);
			columnNT_amount = new DataColumn("NT_amount", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnNT_amount);
			columnadjustment_amount = new DataColumn("adjustment_amount", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnadjustment_amount);
			columnsale_date = new DataColumn("sale_date", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnsale_date);
			columnitem_name = new DataColumn("item_name", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnitem_name);
			columnProduct_code = new DataColumn("Product_code", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnProduct_code);
			columnUnit_Price = new DataColumn("Unit_Price", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnUnit_Price);
			columnqty = new DataColumn("qty", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnqty);
			columnpro_weight = new DataColumn("pro_weight", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnpro_weight);
			columnproduct_discount_amount = new DataColumn("product_discount_amount", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnproduct_discount_amount);
			columnmem_discount_amount = new DataColumn("mem_discount_amount", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnmem_discount_amount);
			columnpos_code = new DataColumn("pos_code", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnpos_code);
			columnAddress = new DataColumn("Address", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnAddress);
			columnphone1 = new DataColumn("phone1", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnphone1);
			columnmember_no = new DataColumn("member_no", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnmember_no);
			columnmember_name = new DataColumn("member_name", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnmember_name);
			columnInvoice_Caption = new DataColumn("Invoice_Caption", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnInvoice_Caption);
			columnInvoice_Company_Name = new DataColumn("Invoice_Company_Name", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnInvoice_Company_Name);
			columnInvoice_Product_Name = new DataColumn("Invoice_Product_Name", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnInvoice_Product_Name);
			columnPrint_Inv_No = new DataColumn("Print_Inv_No", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPrint_Inv_No);
			columnFooter_1 = new DataColumn("Footer_1", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnFooter_1);
			columnFooter_2 = new DataColumn("Footer_2", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnFooter_2);
			columnMOP = new DataColumn("MOP", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnMOP);
			columnSTN_no = new DataColumn("STN_no", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnSTN_no);
			columnNTN_no = new DataColumn("NTN_no", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnNTN_no);
			columnPrint_STN = new DataColumn("Print_STN", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnPrint_STN);
			columnprint_NTN = new DataColumn("print_NTN", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnprint_NTN);
			columnSalePerson = new DataColumn("SalePerson", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnSalePerson);
			columncust_cash = new DataColumn("cust_cash", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columncust_cash);
			columncust_bal = new DataColumn("cust_bal", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columncust_bal);
			columnComments = new DataColumn("Comments", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnComments);
			columnCust_name = new DataColumn("Cust_name", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnCust_name);
			columnTechnicaldetails = new DataColumn("Technicaldetails", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnTechnicaldetails);
			columnDesigner = new DataColumn("Designer", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnDesigner);
			columnPrint_Invoice_Header = new DataColumn("Print_Invoice_Header", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPrint_Invoice_Header);
			columnPrint_Product_Code = new DataColumn("Print_Product_Code", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPrint_Product_Code);
			columnRound_Factor = new DataColumn("Round_Factor", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnRound_Factor);
			columnEnable_Decimal = new DataColumn("Enable_Decimal", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnEnable_Decimal);
			columnShowInvoiceLogo = new DataColumn("ShowInvoiceLogo", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnShowInvoiceLogo);
			columnpro_vat = new DataColumn("pro_vat", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnpro_vat);
			columnAmount_rounding = new DataColumn("Amount_rounding", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnAmount_rounding);
			columnBatch_No = new DataColumn("Batch_No", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnBatch_No);
			columnadditional_tax = new DataColumn("additional_tax", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnadditional_tax);
			columnadditional_tax_percent = new DataColumn("additional_tax_percent", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnadditional_tax_percent);
			columnTotalForVatOnly = new DataColumn("TotalForVatOnly", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTotalForVatOnly);
			columnvat_type = new DataColumn("vat_type", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnvat_type);
			columnTaged_Price = new DataColumn("Taged_Price", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTaged_Price);
			columnUnit_Measure = new DataColumn("Unit_Measure", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnUnit_Measure);
			columnshop_id = new DataColumn("shop_id", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnshop_id);
			columnEarned_Points = new DataColumn("Earned_Points", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnEarned_Points);
			columnRedeemed_Points = new DataColumn("Redeemed_Points", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnRedeemed_Points);
			columnsale_id.ReadOnly = true;
			columnsale_id.MaxLength = 30;
			columnitem_name.MaxLength = 250;
			columnProduct_code.ReadOnly = true;
			columnProduct_code.MaxLength = 250;
			columnUnit_Price.ReadOnly = true;
			columnqty.AllowDBNull = false;
			columnproduct_discount_amount.ReadOnly = true;
			columnmem_discount_amount.ReadOnly = true;
			columnpos_code.MaxLength = 5;
			columnAddress.MaxLength = 500;
			columnphone1.MaxLength = 25;
			columnmember_no.ReadOnly = true;
			columnmember_no.MaxLength = 16;
			columnmember_name.MaxLength = 50;
			columnInvoice_Caption.ReadOnly = true;
			columnInvoice_Caption.MaxLength = 250;
			columnInvoice_Company_Name.ReadOnly = true;
			columnInvoice_Company_Name.MaxLength = 250;
			columnInvoice_Product_Name.ReadOnly = true;
			columnInvoice_Product_Name.MaxLength = 250;
			columnPrint_Inv_No.ReadOnly = true;
			columnPrint_Inv_No.MaxLength = 250;
			columnFooter_1.ReadOnly = true;
			columnFooter_1.MaxLength = 1000;
			columnFooter_2.ReadOnly = true;
			columnFooter_2.MaxLength = 250;
			columnMOP.ReadOnly = true;
			columnMOP.MaxLength = 12;
			columnSTN_no.MaxLength = 50;
			columnNTN_no.MaxLength = 50;
			columnSalePerson.MaxLength = 50;
			columnComments.MaxLength = 250;
			columnCust_name.MaxLength = 50;
			columnTechnicaldetails.MaxLength = 1000;
			columnDesigner.MaxLength = 50;
			columnPrint_Invoice_Header.ReadOnly = true;
			columnPrint_Invoice_Header.MaxLength = 250;
			columnPrint_Product_Code.ReadOnly = true;
			columnPrint_Product_Code.MaxLength = 250;
			columnRound_Factor.ReadOnly = true;
			columnRound_Factor.MaxLength = 250;
			columnEnable_Decimal.ReadOnly = true;
			columnEnable_Decimal.MaxLength = 5;
			columnShowInvoiceLogo.ReadOnly = true;
			columnShowInvoiceLogo.MaxLength = 250;
			columnpro_vat.ReadOnly = true;
			columnAmount_rounding.ReadOnly = true;
			columnAmount_rounding.MaxLength = 250;
			columnBatch_No.MaxLength = 25;
			columnadditional_tax.ReadOnly = true;
			columnadditional_tax_percent.ReadOnly = true;
			columnTotalForVatOnly.ReadOnly = true;
			columnvat_type.MaxLength = 50;
			columnUnit_Measure.MaxLength = 50;
			columnshop_id.AllowDBNull = false;
			columnEarned_Points.ReadOnly = true;
			columnRedeemed_Points.ReadOnly = true;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public spSalesInvoiceNewLCRow NewspSalesInvoiceNewLCRow()
		{
			return (spSalesInvoiceNewLCRow)NewRow();
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new spSalesInvoiceNewLCRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(spSalesInvoiceNewLCRow);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (spSalesInvoiceNewLCRowChanged != null)
			{
				spSalesInvoiceNewLCRowChanged?.Invoke(this, new spSalesInvoiceNewLCRowChangeEvent((spSalesInvoiceNewLCRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (spSalesInvoiceNewLCRowChanging != null)
			{
				spSalesInvoiceNewLCRowChanging?.Invoke(this, new spSalesInvoiceNewLCRowChangeEvent((spSalesInvoiceNewLCRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (spSalesInvoiceNewLCRowDeleted != null)
			{
				spSalesInvoiceNewLCRowDeleted?.Invoke(this, new spSalesInvoiceNewLCRowChangeEvent((spSalesInvoiceNewLCRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (spSalesInvoiceNewLCRowDeleting != null)
			{
				spSalesInvoiceNewLCRowDeleting?.Invoke(this, new spSalesInvoiceNewLCRowChangeEvent((spSalesInvoiceNewLCRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemovespSalesInvoiceNewLCRow(spSalesInvoiceNewLCRow row)
		{
			Rows.Remove(row);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			CandelaKELDataSet candelaKELDataSet = new CandelaKELDataSet();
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
			xmlSchemaAttribute.FixedValue = candelaKELDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "spSalesInvoiceNewLCDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = candelaKELDataSet.GetSchemaSerializable();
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
	/// Represents the strongly named DataTable class.
	/// </summary>
	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class spSalesInvoiceRestaurantDataTable : TypedTableBase<spSalesInvoiceRestaurantRow>
	{
		private static List<WeakReference> __ENCList = new List<WeakReference>();

		private DataColumn columnMode;

		private DataColumn columnsale_id;

		private DataColumn columnshop_id;

		private DataColumn columnvat_type;

		private DataColumn columnunit_price;

		private DataColumn columnpro_weight;

		private DataColumn columnUnit_Measure;

		private DataColumn columnGT_amount;

		private DataColumn columnMark_Discount;

		private DataColumn columnNT_amount;

		private DataColumn columnadjustment_amount;

		private DataColumn columnsale_date;

		private DataColumn columnitem_name;

		private DataColumn columnProduct_code;

		private DataColumn columnDuplicate_Invoice;

		private DataColumn columnUnit_Price1;

		private DataColumn columnqty;

		private DataColumn columnproduct_discount_amount;

		private DataColumn columnmem_discount_amount;

		private DataColumn columnpos_code;

		private DataColumn columnAddress;

		private DataColumn columnphone1;

		private DataColumn columnmember_no;

		private DataColumn columnmember_name;

		private DataColumn columnCust_Address;

		private DataColumn columnPhone_off;

		private DataColumn columnInvoice_Caption;

		private DataColumn columnInvoice_Company_Name;

		private DataColumn columnInvoice_Product_Name;

		private DataColumn columnPrint_Inv_No;

		private DataColumn columnFooter_1;

		private DataColumn columnFooter_2;

		private DataColumn columnMOP;

		private DataColumn columnSTN_no;

		private DataColumn columnNTN_no;

		private DataColumn columnPrint_STN;

		private DataColumn columnprint_NTN;

		private DataColumn columnSalePerson;

		private DataColumn columncust_cash;

		private DataColumn columncust_bal;

		private DataColumn columnComments;

		private DataColumn columnCust_name;

		private DataColumn columnTechnicaldetails;

		private DataColumn columnDesigner;

		private DataColumn columnPrint_Invoice_Header;

		private DataColumn columnPrint_Product_Code;

		private DataColumn columnRound_Factor;

		private DataColumn columnEnable_Decimal;

		private DataColumn columnShowInvoiceLogo;

		private DataColumn columnpro_vat;

		private DataColumn columnAmount_rounding;

		private DataColumn columnBatch_No;

		private DataColumn columnadditional_tax;

		private DataColumn columnadditional_tax_percent;

		private DataColumn columnTotalForVatOnly;

		private DataColumn columnEmployeeRegNo;

		private DataColumn columnEmployeeName;

		private DataColumn columnDepartmentName;

		private DataColumn columnCustomerReceipt;

		private DataColumn columnCustomerPrevBalance;

		private DataColumn columntablename;

		private DataColumn columnGroupName;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn ModeColumn => columnMode;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn sale_idColumn => columnsale_id;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn shop_idColumn => columnshop_id;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn vat_typeColumn => columnvat_type;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn unit_priceColumn => columnunit_price;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn pro_weightColumn => columnpro_weight;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn Unit_MeasureColumn => columnUnit_Measure;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn GT_amountColumn => columnGT_amount;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn Mark_DiscountColumn => columnMark_Discount;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn NT_amountColumn => columnNT_amount;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn adjustment_amountColumn => columnadjustment_amount;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn sale_dateColumn => columnsale_date;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn item_nameColumn => columnitem_name;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn Product_codeColumn => columnProduct_code;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn Duplicate_InvoiceColumn => columnDuplicate_Invoice;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn Unit_Price1Column => columnUnit_Price1;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn qtyColumn => columnqty;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn product_discount_amountColumn => columnproduct_discount_amount;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn mem_discount_amountColumn => columnmem_discount_amount;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn pos_codeColumn => columnpos_code;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn AddressColumn => columnAddress;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn phone1Column => columnphone1;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn member_noColumn => columnmember_no;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn member_nameColumn => columnmember_name;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn Cust_AddressColumn => columnCust_Address;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn Phone_offColumn => columnPhone_off;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn Invoice_CaptionColumn => columnInvoice_Caption;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn Invoice_Company_NameColumn => columnInvoice_Company_Name;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn Invoice_Product_NameColumn => columnInvoice_Product_Name;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn Print_Inv_NoColumn => columnPrint_Inv_No;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn Footer_1Column => columnFooter_1;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn Footer_2Column => columnFooter_2;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn MOPColumn => columnMOP;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn STN_noColumn => columnSTN_no;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn NTN_noColumn => columnNTN_no;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn Print_STNColumn => columnPrint_STN;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn print_NTNColumn => columnprint_NTN;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn SalePersonColumn => columnSalePerson;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn cust_cashColumn => columncust_cash;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn cust_balColumn => columncust_bal;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn CommentsColumn => columnComments;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn Cust_nameColumn => columnCust_name;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TechnicaldetailsColumn => columnTechnicaldetails;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn DesignerColumn => columnDesigner;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn Print_Invoice_HeaderColumn => columnPrint_Invoice_Header;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn Print_Product_CodeColumn => columnPrint_Product_Code;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn Round_FactorColumn => columnRound_Factor;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn Enable_DecimalColumn => columnEnable_Decimal;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ShowInvoiceLogoColumn => columnShowInvoiceLogo;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn pro_vatColumn => columnpro_vat;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn Amount_roundingColumn => columnAmount_rounding;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn Batch_NoColumn => columnBatch_No;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn additional_taxColumn => columnadditional_tax;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn additional_tax_percentColumn => columnadditional_tax_percent;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TotalForVatOnlyColumn => columnTotalForVatOnly;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn EmployeeRegNoColumn => columnEmployeeRegNo;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn EmployeeNameColumn => columnEmployeeName;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn DepartmentNameColumn => columnDepartmentName;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn CustomerReceiptColumn => columnCustomerReceipt;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn CustomerPrevBalanceColumn => columnCustomerPrevBalance;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn tablenameColumn => columntablename;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn GroupNameColumn => columnGroupName;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[Browsable(false)]
		public int Count => Rows.Count;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public spSalesInvoiceRestaurantRow this[int index] => (spSalesInvoiceRestaurantRow)Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[method: DebuggerNonUserCode]
		public event spSalesInvoiceRestaurantRowChangeEventHandler spSalesInvoiceRestaurantRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[method: DebuggerNonUserCode]
		public event spSalesInvoiceRestaurantRowChangeEventHandler spSalesInvoiceRestaurantRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[method: DebuggerNonUserCode]
		public event spSalesInvoiceRestaurantRowChangeEventHandler spSalesInvoiceRestaurantRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[method: DebuggerNonUserCode]
		public event spSalesInvoiceRestaurantRowChangeEventHandler spSalesInvoiceRestaurantRowDeleted;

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
		public spSalesInvoiceRestaurantDataTable()
		{
			__ENCAddToList(this);
			TableName = "spSalesInvoiceRestaurant";
			BeginInit();
			InitClass();
			EndInit();
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		internal spSalesInvoiceRestaurantDataTable(DataTable table)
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
		protected spSalesInvoiceRestaurantDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			__ENCAddToList(this);
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddspSalesInvoiceRestaurantRow(spSalesInvoiceRestaurantRow row)
		{
			Rows.Add(row);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public spSalesInvoiceRestaurantRow AddspSalesInvoiceRestaurantRow(string Mode, string sale_id, decimal shop_id, string vat_type, decimal unit_price, decimal pro_weight, string Unit_Measure, decimal GT_amount, decimal Mark_Discount, decimal NT_amount, decimal adjustment_amount, DateTime sale_date, string item_name, string Product_code, string Duplicate_Invoice, decimal Unit_Price1, decimal qty, decimal product_discount_amount, decimal mem_discount_amount, string pos_code, string Address, string phone1, string member_no, string member_name, string Cust_Address, string Phone_off, string Invoice_Caption, string Invoice_Company_Name, string Invoice_Product_Name, string Print_Inv_No, string Footer_1, string Footer_2, string MOP, string STN_no, string NTN_no, bool Print_STN, bool print_NTN, string SalePerson, string cust_cash, string cust_bal, string Comments, string Cust_name, string Technicaldetails, string Designer, string Print_Invoice_Header, string Print_Product_Code, string Round_Factor, string Enable_Decimal, string ShowInvoiceLogo, decimal pro_vat, string Amount_rounding, string Batch_No, decimal additional_tax, decimal additional_tax_percent, decimal TotalForVatOnly, string EmployeeRegNo, string EmployeeName, string DepartmentName, string CustomerReceipt, string CustomerPrevBalance, string tablename, string GroupName)
		{
			spSalesInvoiceRestaurantRow spSalesInvoiceRestaurantRow2 = (spSalesInvoiceRestaurantRow)NewRow();
			object[] itemArray = new object[62]
			{
				Mode, sale_id, shop_id, vat_type, unit_price, pro_weight, Unit_Measure, GT_amount, Mark_Discount, NT_amount,
				adjustment_amount, sale_date, item_name, Product_code, Duplicate_Invoice, Unit_Price1, qty, product_discount_amount, mem_discount_amount, pos_code,
				Address, phone1, member_no, member_name, Cust_Address, Phone_off, Invoice_Caption, Invoice_Company_Name, Invoice_Product_Name, Print_Inv_No,
				Footer_1, Footer_2, MOP, STN_no, NTN_no, Print_STN, print_NTN, SalePerson, cust_cash, cust_bal,
				Comments, Cust_name, Technicaldetails, Designer, Print_Invoice_Header, Print_Product_Code, Round_Factor, Enable_Decimal, ShowInvoiceLogo, pro_vat,
				Amount_rounding, Batch_No, additional_tax, additional_tax_percent, TotalForVatOnly, EmployeeRegNo, EmployeeName, DepartmentName, CustomerReceipt, CustomerPrevBalance,
				tablename, GroupName
			};
			spSalesInvoiceRestaurantRow2.ItemArray = itemArray;
			Rows.Add(spSalesInvoiceRestaurantRow2);
			return spSalesInvoiceRestaurantRow2;
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public override DataTable Clone()
		{
			spSalesInvoiceRestaurantDataTable spSalesInvoiceRestaurantDataTable2 = (spSalesInvoiceRestaurantDataTable)base.Clone();
			spSalesInvoiceRestaurantDataTable2.InitVars();
			return spSalesInvoiceRestaurantDataTable2;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new spSalesInvoiceRestaurantDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnMode = base.Columns["Mode"];
			columnsale_id = base.Columns["sale_id"];
			columnshop_id = base.Columns["shop_id"];
			columnvat_type = base.Columns["vat_type"];
			columnunit_price = base.Columns["unit_price"];
			columnpro_weight = base.Columns["pro_weight"];
			columnUnit_Measure = base.Columns["Unit_Measure"];
			columnGT_amount = base.Columns["GT_amount"];
			columnMark_Discount = base.Columns["Mark_Discount"];
			columnNT_amount = base.Columns["NT_amount"];
			columnadjustment_amount = base.Columns["adjustment_amount"];
			columnsale_date = base.Columns["sale_date"];
			columnitem_name = base.Columns["item_name"];
			columnProduct_code = base.Columns["Product_code"];
			columnDuplicate_Invoice = base.Columns["Duplicate Invoice"];
			columnUnit_Price1 = base.Columns["Unit_Price1"];
			columnqty = base.Columns["qty"];
			columnproduct_discount_amount = base.Columns["product_discount_amount"];
			columnmem_discount_amount = base.Columns["mem_discount_amount"];
			columnpos_code = base.Columns["pos_code"];
			columnAddress = base.Columns["Address"];
			columnphone1 = base.Columns["phone1"];
			columnmember_no = base.Columns["member_no"];
			columnmember_name = base.Columns["member_name"];
			columnCust_Address = base.Columns["Cust_Address"];
			columnPhone_off = base.Columns["Phone_off"];
			columnInvoice_Caption = base.Columns["Invoice_Caption"];
			columnInvoice_Company_Name = base.Columns["Invoice_Company_Name"];
			columnInvoice_Product_Name = base.Columns["Invoice_Product_Name"];
			columnPrint_Inv_No = base.Columns["Print_Inv_No"];
			columnFooter_1 = base.Columns["Footer_1"];
			columnFooter_2 = base.Columns["Footer_2"];
			columnMOP = base.Columns["MOP"];
			columnSTN_no = base.Columns["STN_no"];
			columnNTN_no = base.Columns["NTN_no"];
			columnPrint_STN = base.Columns["Print_STN"];
			columnprint_NTN = base.Columns["print_NTN"];
			columnSalePerson = base.Columns["SalePerson"];
			columncust_cash = base.Columns["cust_cash"];
			columncust_bal = base.Columns["cust_bal"];
			columnComments = base.Columns["Comments"];
			columnCust_name = base.Columns["Cust_name"];
			columnTechnicaldetails = base.Columns["Technicaldetails"];
			columnDesigner = base.Columns["Designer"];
			columnPrint_Invoice_Header = base.Columns["Print_Invoice_Header"];
			columnPrint_Product_Code = base.Columns["Print_Product_Code"];
			columnRound_Factor = base.Columns["Round_Factor"];
			columnEnable_Decimal = base.Columns["Enable_Decimal"];
			columnShowInvoiceLogo = base.Columns["ShowInvoiceLogo"];
			columnpro_vat = base.Columns["pro_vat"];
			columnAmount_rounding = base.Columns["Amount_rounding"];
			columnBatch_No = base.Columns["Batch_No"];
			columnadditional_tax = base.Columns["additional_tax"];
			columnadditional_tax_percent = base.Columns["additional_tax_percent"];
			columnTotalForVatOnly = base.Columns["TotalForVatOnly"];
			columnEmployeeRegNo = base.Columns["EmployeeRegNo"];
			columnEmployeeName = base.Columns["EmployeeName"];
			columnDepartmentName = base.Columns["DepartmentName"];
			columnCustomerReceipt = base.Columns["CustomerReceipt"];
			columnCustomerPrevBalance = base.Columns["CustomerPrevBalance"];
			columntablename = base.Columns["tablename"];
			columnGroupName = base.Columns["GroupName"];
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		private void InitClass()
		{
			columnMode = new DataColumn("Mode", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnMode);
			columnsale_id = new DataColumn("sale_id", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnsale_id);
			columnshop_id = new DataColumn("shop_id", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnshop_id);
			columnvat_type = new DataColumn("vat_type", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnvat_type);
			columnunit_price = new DataColumn("unit_price", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnunit_price);
			columnpro_weight = new DataColumn("pro_weight", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnpro_weight);
			columnUnit_Measure = new DataColumn("Unit_Measure", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnUnit_Measure);
			columnGT_amount = new DataColumn("GT_amount", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnGT_amount);
			columnMark_Discount = new DataColumn("Mark_Discount", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnMark_Discount);
			columnNT_amount = new DataColumn("NT_amount", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnNT_amount);
			columnadjustment_amount = new DataColumn("adjustment_amount", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnadjustment_amount);
			columnsale_date = new DataColumn("sale_date", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnsale_date);
			columnitem_name = new DataColumn("item_name", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnitem_name);
			columnProduct_code = new DataColumn("Product_code", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnProduct_code);
			columnDuplicate_Invoice = new DataColumn("Duplicate Invoice", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnDuplicate_Invoice);
			columnUnit_Price1 = new DataColumn("Unit_Price1", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnUnit_Price1);
			columnqty = new DataColumn("qty", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnqty);
			columnproduct_discount_amount = new DataColumn("product_discount_amount", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnproduct_discount_amount);
			columnmem_discount_amount = new DataColumn("mem_discount_amount", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnmem_discount_amount);
			columnpos_code = new DataColumn("pos_code", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnpos_code);
			columnAddress = new DataColumn("Address", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnAddress);
			columnphone1 = new DataColumn("phone1", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnphone1);
			columnmember_no = new DataColumn("member_no", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnmember_no);
			columnmember_name = new DataColumn("member_name", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnmember_name);
			columnCust_Address = new DataColumn("Cust_Address", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnCust_Address);
			columnPhone_off = new DataColumn("Phone_off", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPhone_off);
			columnInvoice_Caption = new DataColumn("Invoice_Caption", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnInvoice_Caption);
			columnInvoice_Company_Name = new DataColumn("Invoice_Company_Name", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnInvoice_Company_Name);
			columnInvoice_Product_Name = new DataColumn("Invoice_Product_Name", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnInvoice_Product_Name);
			columnPrint_Inv_No = new DataColumn("Print_Inv_No", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPrint_Inv_No);
			columnFooter_1 = new DataColumn("Footer_1", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnFooter_1);
			columnFooter_2 = new DataColumn("Footer_2", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnFooter_2);
			columnMOP = new DataColumn("MOP", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnMOP);
			columnSTN_no = new DataColumn("STN_no", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnSTN_no);
			columnNTN_no = new DataColumn("NTN_no", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnNTN_no);
			columnPrint_STN = new DataColumn("Print_STN", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnPrint_STN);
			columnprint_NTN = new DataColumn("print_NTN", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnprint_NTN);
			columnSalePerson = new DataColumn("SalePerson", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnSalePerson);
			columncust_cash = new DataColumn("cust_cash", typeof(string), null, MappingType.Element);
			base.Columns.Add(columncust_cash);
			columncust_bal = new DataColumn("cust_bal", typeof(string), null, MappingType.Element);
			base.Columns.Add(columncust_bal);
			columnComments = new DataColumn("Comments", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnComments);
			columnCust_name = new DataColumn("Cust_name", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnCust_name);
			columnTechnicaldetails = new DataColumn("Technicaldetails", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnTechnicaldetails);
			columnDesigner = new DataColumn("Designer", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnDesigner);
			columnPrint_Invoice_Header = new DataColumn("Print_Invoice_Header", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPrint_Invoice_Header);
			columnPrint_Product_Code = new DataColumn("Print_Product_Code", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPrint_Product_Code);
			columnRound_Factor = new DataColumn("Round_Factor", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnRound_Factor);
			columnEnable_Decimal = new DataColumn("Enable_Decimal", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnEnable_Decimal);
			columnShowInvoiceLogo = new DataColumn("ShowInvoiceLogo", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnShowInvoiceLogo);
			columnpro_vat = new DataColumn("pro_vat", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnpro_vat);
			columnAmount_rounding = new DataColumn("Amount_rounding", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnAmount_rounding);
			columnBatch_No = new DataColumn("Batch_No", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnBatch_No);
			columnadditional_tax = new DataColumn("additional_tax", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnadditional_tax);
			columnadditional_tax_percent = new DataColumn("additional_tax_percent", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnadditional_tax_percent);
			columnTotalForVatOnly = new DataColumn("TotalForVatOnly", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTotalForVatOnly);
			columnEmployeeRegNo = new DataColumn("EmployeeRegNo", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnEmployeeRegNo);
			columnEmployeeName = new DataColumn("EmployeeName", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnEmployeeName);
			columnDepartmentName = new DataColumn("DepartmentName", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnDepartmentName);
			columnCustomerReceipt = new DataColumn("CustomerReceipt", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnCustomerReceipt);
			columnCustomerPrevBalance = new DataColumn("CustomerPrevBalance", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnCustomerPrevBalance);
			columntablename = new DataColumn("tablename", typeof(string), null, MappingType.Element);
			base.Columns.Add(columntablename);
			columnGroupName = new DataColumn("GroupName", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnGroupName);
			columnMode.ReadOnly = true;
			columnMode.MaxLength = 1;
			columnsale_id.ReadOnly = true;
			columnsale_id.MaxLength = 30;
			columnshop_id.AllowDBNull = false;
			columnvat_type.MaxLength = 50;
			columnUnit_Measure.MaxLength = 50;
			columnitem_name.MaxLength = 250;
			columnProduct_code.ReadOnly = true;
			columnProduct_code.MaxLength = 250;
			columnDuplicate_Invoice.ReadOnly = true;
			columnDuplicate_Invoice.MaxLength = 1000;
			columnUnit_Price1.ReadOnly = true;
			columnqty.AllowDBNull = false;
			columnproduct_discount_amount.ReadOnly = true;
			columnmem_discount_amount.ReadOnly = true;
			columnpos_code.MaxLength = 5;
			columnAddress.MaxLength = 500;
			columnphone1.MaxLength = 25;
			columnmember_no.ReadOnly = true;
			columnmember_no.MaxLength = 16;
			columnmember_name.MaxLength = 50;
			columnCust_Address.MaxLength = 250;
			columnPhone_off.MaxLength = 25;
			columnInvoice_Caption.ReadOnly = true;
			columnInvoice_Caption.MaxLength = 1000;
			columnInvoice_Company_Name.ReadOnly = true;
			columnInvoice_Company_Name.MaxLength = 1000;
			columnInvoice_Product_Name.ReadOnly = true;
			columnInvoice_Product_Name.MaxLength = 1000;
			columnPrint_Inv_No.ReadOnly = true;
			columnPrint_Inv_No.MaxLength = 1000;
			columnFooter_1.ReadOnly = true;
			columnFooter_1.MaxLength = 1000;
			columnFooter_2.ReadOnly = true;
			columnFooter_2.MaxLength = 1000;
			columnMOP.ReadOnly = true;
			columnMOP.MaxLength = 12;
			columnSTN_no.MaxLength = 50;
			columnNTN_no.MaxLength = 50;
			columnSalePerson.MaxLength = 50;
			columncust_cash.ReadOnly = true;
			columncust_cash.MaxLength = 1;
			columncust_bal.ReadOnly = true;
			columncust_bal.MaxLength = 1;
			columnComments.MaxLength = 250;
			columnCust_name.MaxLength = 250;
			columnTechnicaldetails.MaxLength = 1000;
			columnDesigner.MaxLength = 50;
			columnPrint_Invoice_Header.ReadOnly = true;
			columnPrint_Invoice_Header.MaxLength = 1000;
			columnPrint_Product_Code.ReadOnly = true;
			columnPrint_Product_Code.MaxLength = 1000;
			columnRound_Factor.ReadOnly = true;
			columnRound_Factor.MaxLength = 1000;
			columnEnable_Decimal.ReadOnly = true;
			columnEnable_Decimal.MaxLength = 5;
			columnShowInvoiceLogo.ReadOnly = true;
			columnShowInvoiceLogo.MaxLength = 1000;
			columnpro_vat.ReadOnly = true;
			columnAmount_rounding.ReadOnly = true;
			columnAmount_rounding.MaxLength = 1000;
			columnBatch_No.MaxLength = 25;
			columnadditional_tax.ReadOnly = true;
			columnadditional_tax_percent.ReadOnly = true;
			columnTotalForVatOnly.ReadOnly = true;
			columnEmployeeRegNo.MaxLength = 100;
			columnEmployeeName.MaxLength = 1000;
			columnDepartmentName.MaxLength = 250;
			columnCustomerReceipt.ReadOnly = true;
			columnCustomerReceipt.MaxLength = 1;
			columnCustomerPrevBalance.ReadOnly = true;
			columnCustomerPrevBalance.MaxLength = 1;
			columntablename.MaxLength = 500;
			columnGroupName.MaxLength = 500;
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public spSalesInvoiceRestaurantRow NewspSalesInvoiceRestaurantRow()
		{
			return (spSalesInvoiceRestaurantRow)NewRow();
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new spSalesInvoiceRestaurantRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(spSalesInvoiceRestaurantRow);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (spSalesInvoiceRestaurantRowChanged != null)
			{
				spSalesInvoiceRestaurantRowChanged?.Invoke(this, new spSalesInvoiceRestaurantRowChangeEvent((spSalesInvoiceRestaurantRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (spSalesInvoiceRestaurantRowChanging != null)
			{
				spSalesInvoiceRestaurantRowChanging?.Invoke(this, new spSalesInvoiceRestaurantRowChangeEvent((spSalesInvoiceRestaurantRow)e.Row, e.Action));
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (spSalesInvoiceRestaurantRowDeleted != null)
			{
				spSalesInvoiceRestaurantRowDeleted?.Invoke(this, new spSalesInvoiceRestaurantRowChangeEvent((spSalesInvoiceRestaurantRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (spSalesInvoiceRestaurantRowDeleting != null)
			{
				spSalesInvoiceRestaurantRowDeleting?.Invoke(this, new spSalesInvoiceRestaurantRowChangeEvent((spSalesInvoiceRestaurantRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemovespSalesInvoiceRestaurantRow(spSalesInvoiceRestaurantRow row)
		{
			Rows.Remove(row);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			CandelaKELDataSet candelaKELDataSet = new CandelaKELDataSet();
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
			xmlSchemaAttribute.FixedValue = candelaKELDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "spSalesInvoiceRestaurantDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = candelaKELDataSet.GetSchemaSerializable();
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
	public class sp_PrdItemKitchenWiseDataTable : TypedTableBase<sp_PrdItemKitchenWiseRow>
	{
		private static List<WeakReference> __ENCList = new List<WeakReference>();

		private DataColumn columnKitchenName;

		private DataColumn columnqty;

		private DataColumn columnitem_name;

		private DataColumn columnpos_code;

		private DataColumn columnsale_date;

		private DataColumn columnwaiter;

		private DataColumn columnTableName;

		private DataColumn columnGroupName;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn KitchenNameColumn => columnKitchenName;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn qtyColumn => columnqty;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn item_nameColumn => columnitem_name;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn pos_codeColumn => columnpos_code;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn sale_dateColumn => columnsale_date;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn waiterColumn => columnwaiter;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TableNameColumn => columnTableName;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn GroupNameColumn => columnGroupName;

		[DebuggerNonUserCode]
		[Browsable(false)]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => Rows.Count;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public sp_PrdItemKitchenWiseRow this[int index] => (sp_PrdItemKitchenWiseRow)Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[method: DebuggerNonUserCode]
		public event sp_PrdItemKitchenWiseRowChangeEventHandler sp_PrdItemKitchenWiseRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[method: DebuggerNonUserCode]
		public event sp_PrdItemKitchenWiseRowChangeEventHandler sp_PrdItemKitchenWiseRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[method: DebuggerNonUserCode]
		public event sp_PrdItemKitchenWiseRowChangeEventHandler sp_PrdItemKitchenWiseRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[method: DebuggerNonUserCode]
		public event sp_PrdItemKitchenWiseRowChangeEventHandler sp_PrdItemKitchenWiseRowDeleted;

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
		public sp_PrdItemKitchenWiseDataTable()
		{
			__ENCAddToList(this);
			TableName = "sp_PrdItemKitchenWise";
			BeginInit();
			InitClass();
			EndInit();
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		internal sp_PrdItemKitchenWiseDataTable(DataTable table)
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
		protected sp_PrdItemKitchenWiseDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			__ENCAddToList(this);
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void Addsp_PrdItemKitchenWiseRow(sp_PrdItemKitchenWiseRow row)
		{
			Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public sp_PrdItemKitchenWiseRow Addsp_PrdItemKitchenWiseRow(string KitchenName, decimal qty, string item_name, string pos_code, DateTime sale_date, string waiter, string TableName, string GroupName)
		{
			sp_PrdItemKitchenWiseRow sp_PrdItemKitchenWiseRow2 = (sp_PrdItemKitchenWiseRow)NewRow();
			object[] itemArray = new object[8] { KitchenName, qty, item_name, pos_code, sale_date, waiter, TableName, GroupName };
			sp_PrdItemKitchenWiseRow2.ItemArray = itemArray;
			Rows.Add(sp_PrdItemKitchenWiseRow2);
			return sp_PrdItemKitchenWiseRow2;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public override DataTable Clone()
		{
			sp_PrdItemKitchenWiseDataTable sp_PrdItemKitchenWiseDataTable2 = (sp_PrdItemKitchenWiseDataTable)base.Clone();
			sp_PrdItemKitchenWiseDataTable2.InitVars();
			return sp_PrdItemKitchenWiseDataTable2;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new sp_PrdItemKitchenWiseDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnKitchenName = base.Columns["KitchenName"];
			columnqty = base.Columns["qty"];
			columnitem_name = base.Columns["item_name"];
			columnpos_code = base.Columns["pos_code"];
			columnsale_date = base.Columns["sale_date"];
			columnwaiter = base.Columns["waiter"];
			columnTableName = base.Columns["TableName"];
			columnGroupName = base.Columns["GroupName"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnKitchenName = new DataColumn("KitchenName", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnKitchenName);
			columnqty = new DataColumn("qty", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnqty);
			columnitem_name = new DataColumn("item_name", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnitem_name);
			columnpos_code = new DataColumn("pos_code", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnpos_code);
			columnsale_date = new DataColumn("sale_date", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnsale_date);
			columnwaiter = new DataColumn("waiter", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnwaiter);
			columnTableName = new DataColumn("TableName", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnTableName);
			columnGroupName = new DataColumn("GroupName", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnGroupName);
			columnKitchenName.MaxLength = 500;
			columnqty.AllowDBNull = false;
			columnitem_name.MaxLength = 250;
			columnpos_code.MaxLength = 5;
			columnwaiter.MaxLength = 50;
			columnTableName.MaxLength = 500;
			columnGroupName.MaxLength = 500;
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public sp_PrdItemKitchenWiseRow Newsp_PrdItemKitchenWiseRow()
		{
			return (sp_PrdItemKitchenWiseRow)NewRow();
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new sp_PrdItemKitchenWiseRow(builder);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		protected override Type GetRowType()
		{
			return typeof(sp_PrdItemKitchenWiseRow);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (sp_PrdItemKitchenWiseRowChanged != null)
			{
				sp_PrdItemKitchenWiseRowChanged?.Invoke(this, new sp_PrdItemKitchenWiseRowChangeEvent((sp_PrdItemKitchenWiseRow)e.Row, e.Action));
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (sp_PrdItemKitchenWiseRowChanging != null)
			{
				sp_PrdItemKitchenWiseRowChanging?.Invoke(this, new sp_PrdItemKitchenWiseRowChangeEvent((sp_PrdItemKitchenWiseRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (sp_PrdItemKitchenWiseRowDeleted != null)
			{
				sp_PrdItemKitchenWiseRowDeleted?.Invoke(this, new sp_PrdItemKitchenWiseRowChangeEvent((sp_PrdItemKitchenWiseRow)e.Row, e.Action));
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (sp_PrdItemKitchenWiseRowDeleting != null)
			{
				sp_PrdItemKitchenWiseRowDeleting?.Invoke(this, new sp_PrdItemKitchenWiseRowChangeEvent((sp_PrdItemKitchenWiseRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void Removesp_PrdItemKitchenWiseRow(sp_PrdItemKitchenWiseRow row)
		{
			Rows.Remove(row);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			CandelaKELDataSet candelaKELDataSet = new CandelaKELDataSet();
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
			xmlSchemaAttribute.FixedValue = candelaKELDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "sp_PrdItemKitchenWiseDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = candelaKELDataSet.GetSchemaSerializable();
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
	/// Represents the strongly named DataTable class.
	/// </summary>
	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class spSalesInvoiceNewDataTable : TypedTableBase<spSalesInvoiceNewRow>
	{
		private static List<WeakReference> __ENCList = new List<WeakReference>();

		private DataColumn columnMode;

		private DataColumn columnsale_id;

		private DataColumn columnshop_id;

		private DataColumn columnvat_type;

		private DataColumn columnTaged_Price;

		private DataColumn columnpro_weight;

		private DataColumn columnUnit_Measure;

		private DataColumn columnGT_amount;

		private DataColumn columnMark_Discount;

		private DataColumn columnNT_amount;

		private DataColumn columnadjustment_amount;

		private DataColumn columnsale_date;

		private DataColumn columnitem_name;

		private DataColumn columnProduct_code;

		private DataColumn columnDuplicate_Invoice;

		private DataColumn columnUnit_price;

		private DataColumn columnqty;

		private DataColumn columnproduct_discount_amount;

		private DataColumn columnmem_discount_amount;

		private DataColumn columnpos_code;

		private DataColumn columnAddress;

		private DataColumn columnphone1;

		private DataColumn columnmember_no;

		private DataColumn columnmember_name;

		private DataColumn columnCust_Address;

		private DataColumn columnPhone_off;

		private DataColumn columnInvoice_Caption;

		private DataColumn columnInvoice_Company_Name;

		private DataColumn columnInvoice_Product_Name;

		private DataColumn columnPrint_Inv_No;

		private DataColumn columnFooter_1;

		private DataColumn columnFooter_2;

		private DataColumn columnMOP;

		private DataColumn columnSTN_no;

		private DataColumn columnNTN_no;

		private DataColumn columnPrint_STN;

		private DataColumn columnprint_NTN;

		private DataColumn columnSalePerson;

		private DataColumn columncust_cash;

		private DataColumn columncust_bal;

		private DataColumn columnComments;

		private DataColumn columnCust_name;

		private DataColumn columnTechnicaldetails;

		private DataColumn columnDesigner;

		private DataColumn columnPrint_Invoice_Header;

		private DataColumn columnPrint_Product_Code;

		private DataColumn columnRound_Factor;

		private DataColumn columnEnable_Decimal;

		private DataColumn columnShowInvoiceLogo;

		private DataColumn columnpro_vat;

		private DataColumn columnAmount_rounding;

		private DataColumn columnBatch_No;

		private DataColumn columnadditional_tax;

		private DataColumn columnadditional_tax_percent;

		private DataColumn columnTotalForVatOnly;

		private DataColumn columnEmployeeRegNo;

		private DataColumn columnEmployeeName;

		private DataColumn columnDepartmentName;

		private DataColumn columnCustomerReceipt;

		private DataColumn columnCustomerPrevBalance;

		private DataColumn columntablename;

		private DataColumn columnGroupName;

		private DataColumn columnphone_mobile;

		private DataColumn columnSizeCode;

		private DataColumn columnSub_Category;

		private DataColumn columnvatfactor;

		private DataColumn columnGift_Card_Amt;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn ModeColumn => columnMode;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn sale_idColumn => columnsale_id;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn shop_idColumn => columnshop_id;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn vat_typeColumn => columnvat_type;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn Taged_PriceColumn => columnTaged_Price;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn pro_weightColumn => columnpro_weight;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn Unit_MeasureColumn => columnUnit_Measure;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn GT_amountColumn => columnGT_amount;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn Mark_DiscountColumn => columnMark_Discount;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn NT_amountColumn => columnNT_amount;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn adjustment_amountColumn => columnadjustment_amount;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn sale_dateColumn => columnsale_date;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn item_nameColumn => columnitem_name;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn Product_codeColumn => columnProduct_code;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn Duplicate_InvoiceColumn => columnDuplicate_Invoice;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn Unit_priceColumn => columnUnit_price;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn qtyColumn => columnqty;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn product_discount_amountColumn => columnproduct_discount_amount;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn mem_discount_amountColumn => columnmem_discount_amount;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn pos_codeColumn => columnpos_code;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn AddressColumn => columnAddress;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn phone1Column => columnphone1;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn member_noColumn => columnmember_no;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn member_nameColumn => columnmember_name;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn Cust_AddressColumn => columnCust_Address;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn Phone_offColumn => columnPhone_off;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn Invoice_CaptionColumn => columnInvoice_Caption;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn Invoice_Company_NameColumn => columnInvoice_Company_Name;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn Invoice_Product_NameColumn => columnInvoice_Product_Name;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn Print_Inv_NoColumn => columnPrint_Inv_No;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn Footer_1Column => columnFooter_1;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn Footer_2Column => columnFooter_2;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn MOPColumn => columnMOP;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn STN_noColumn => columnSTN_no;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn NTN_noColumn => columnNTN_no;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn Print_STNColumn => columnPrint_STN;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn print_NTNColumn => columnprint_NTN;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn SalePersonColumn => columnSalePerson;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn cust_cashColumn => columncust_cash;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn cust_balColumn => columncust_bal;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn CommentsColumn => columnComments;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn Cust_nameColumn => columnCust_name;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn TechnicaldetailsColumn => columnTechnicaldetails;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn DesignerColumn => columnDesigner;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn Print_Invoice_HeaderColumn => columnPrint_Invoice_Header;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn Print_Product_CodeColumn => columnPrint_Product_Code;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn Round_FactorColumn => columnRound_Factor;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn Enable_DecimalColumn => columnEnable_Decimal;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ShowInvoiceLogoColumn => columnShowInvoiceLogo;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn pro_vatColumn => columnpro_vat;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn Amount_roundingColumn => columnAmount_rounding;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn Batch_NoColumn => columnBatch_No;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn additional_taxColumn => columnadditional_tax;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn additional_tax_percentColumn => columnadditional_tax_percent;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn TotalForVatOnlyColumn => columnTotalForVatOnly;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn EmployeeRegNoColumn => columnEmployeeRegNo;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn EmployeeNameColumn => columnEmployeeName;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn DepartmentNameColumn => columnDepartmentName;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn CustomerReceiptColumn => columnCustomerReceipt;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn CustomerPrevBalanceColumn => columnCustomerPrevBalance;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn tablenameColumn => columntablename;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn GroupNameColumn => columnGroupName;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn phone_mobileColumn => columnphone_mobile;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn SizeCodeColumn => columnSizeCode;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn Sub_CategoryColumn => columnSub_Category;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn vatfactorColumn => columnvatfactor;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn Gift_Card_AmtColumn => columnGift_Card_Amt;

		[DebuggerNonUserCode]
		[Browsable(false)]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => Rows.Count;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public spSalesInvoiceNewRow this[int index] => (spSalesInvoiceNewRow)Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[method: DebuggerNonUserCode]
		public event spSalesInvoiceNewRowChangeEventHandler spSalesInvoiceNewRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[method: DebuggerNonUserCode]
		public event spSalesInvoiceNewRowChangeEventHandler spSalesInvoiceNewRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[method: DebuggerNonUserCode]
		public event spSalesInvoiceNewRowChangeEventHandler spSalesInvoiceNewRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[method: DebuggerNonUserCode]
		public event spSalesInvoiceNewRowChangeEventHandler spSalesInvoiceNewRowDeleted;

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
		public spSalesInvoiceNewDataTable()
		{
			spSalesInvoiceNewRowChanging += spSalesInvoiceNewDataTable_spSalesInvoiceNewRowChanging;
			base.ColumnChanging += spSalesInvoiceNewDataTable_ColumnChanging;
			__ENCAddToList(this);
			TableName = "spSalesInvoiceNew";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal spSalesInvoiceNewDataTable(DataTable table)
		{
			spSalesInvoiceNewRowChanging += spSalesInvoiceNewDataTable_spSalesInvoiceNewRowChanging;
			base.ColumnChanging += spSalesInvoiceNewDataTable_ColumnChanging;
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
		protected spSalesInvoiceNewDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			spSalesInvoiceNewRowChanging += spSalesInvoiceNewDataTable_spSalesInvoiceNewRowChanging;
			base.ColumnChanging += spSalesInvoiceNewDataTable_ColumnChanging;
			__ENCAddToList(this);
			InitVars();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void AddspSalesInvoiceNewRow(spSalesInvoiceNewRow row)
		{
			Rows.Add(row);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public spSalesInvoiceNewRow AddspSalesInvoiceNewRow(int Mode, string sale_id, decimal shop_id, string vat_type, decimal Taged_Price, decimal pro_weight, string Unit_Measure, decimal GT_amount, decimal Mark_Discount, decimal NT_amount, decimal adjustment_amount, DateTime sale_date, string item_name, string Product_code, string Duplicate_Invoice, decimal Unit_price, decimal qty, decimal product_discount_amount, decimal mem_discount_amount, string pos_code, string Address, string phone1, string member_no, string member_name, string Cust_Address, string Phone_off, string Invoice_Caption, string Invoice_Company_Name, string Invoice_Product_Name, string Print_Inv_No, string Footer_1, string Footer_2, string MOP, string STN_no, string NTN_no, bool Print_STN, bool print_NTN, string SalePerson, decimal cust_cash, decimal cust_bal, string Comments, string Cust_name, string Technicaldetails, string Designer, string Print_Invoice_Header, string Print_Product_Code, string Round_Factor, string Enable_Decimal, string ShowInvoiceLogo, decimal pro_vat, string Amount_rounding, string Batch_No, decimal additional_tax, decimal additional_tax_percent, decimal TotalForVatOnly, string EmployeeRegNo, string EmployeeName, string DepartmentName, decimal CustomerReceipt, decimal CustomerPrevBalance, string tablename, string GroupName, string phone_mobile, string SizeCode, string Sub_Category, string vatfactor, string Gift_Card_Amt)
		{
			spSalesInvoiceNewRow spSalesInvoiceNewRow2 = (spSalesInvoiceNewRow)NewRow();
			object[] itemArray = new object[67]
			{
				Mode, sale_id, shop_id, vat_type, Taged_Price, pro_weight, Unit_Measure, GT_amount, Mark_Discount, NT_amount,
				adjustment_amount, sale_date, item_name, Product_code, Duplicate_Invoice, Unit_price, qty, product_discount_amount, mem_discount_amount, pos_code,
				Address, phone1, member_no, member_name, Cust_Address, Phone_off, Invoice_Caption, Invoice_Company_Name, Invoice_Product_Name, Print_Inv_No,
				Footer_1, Footer_2, MOP, STN_no, NTN_no, Print_STN, print_NTN, SalePerson, cust_cash, cust_bal,
				Comments, Cust_name, Technicaldetails, Designer, Print_Invoice_Header, Print_Product_Code, Round_Factor, Enable_Decimal, ShowInvoiceLogo, pro_vat,
				Amount_rounding, Batch_No, additional_tax, additional_tax_percent, TotalForVatOnly, EmployeeRegNo, EmployeeName, DepartmentName, CustomerReceipt, CustomerPrevBalance,
				tablename, GroupName, phone_mobile, SizeCode, Sub_Category, vatfactor, Gift_Card_Amt
			};
			spSalesInvoiceNewRow2.ItemArray = itemArray;
			Rows.Add(spSalesInvoiceNewRow2);
			return spSalesInvoiceNewRow2;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public override DataTable Clone()
		{
			spSalesInvoiceNewDataTable spSalesInvoiceNewDataTable2 = (spSalesInvoiceNewDataTable)base.Clone();
			spSalesInvoiceNewDataTable2.InitVars();
			return spSalesInvoiceNewDataTable2;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataTable CreateInstance()
		{
			return new spSalesInvoiceNewDataTable();
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		internal void InitVars()
		{
			columnMode = base.Columns["Mode"];
			columnsale_id = base.Columns["sale_id"];
			columnshop_id = base.Columns["shop_id"];
			columnvat_type = base.Columns["vat_type"];
			columnTaged_Price = base.Columns["Taged_Price"];
			columnpro_weight = base.Columns["pro_weight"];
			columnUnit_Measure = base.Columns["Unit_Measure"];
			columnGT_amount = base.Columns["GT_amount"];
			columnMark_Discount = base.Columns["Mark_Discount"];
			columnNT_amount = base.Columns["NT_amount"];
			columnadjustment_amount = base.Columns["adjustment_amount"];
			columnsale_date = base.Columns["sale_date"];
			columnitem_name = base.Columns["item_name"];
			columnProduct_code = base.Columns["Product_code"];
			columnDuplicate_Invoice = base.Columns["Duplicate Invoice"];
			columnUnit_price = base.Columns["Unit_price"];
			columnqty = base.Columns["qty"];
			columnproduct_discount_amount = base.Columns["product_discount_amount"];
			columnmem_discount_amount = base.Columns["mem_discount_amount"];
			columnpos_code = base.Columns["pos_code"];
			columnAddress = base.Columns["Address"];
			columnphone1 = base.Columns["phone1"];
			columnmember_no = base.Columns["member_no"];
			columnmember_name = base.Columns["member_name"];
			columnCust_Address = base.Columns["Cust_Address"];
			columnPhone_off = base.Columns["Phone_off"];
			columnInvoice_Caption = base.Columns["Invoice_Caption"];
			columnInvoice_Company_Name = base.Columns["Invoice_Company_Name"];
			columnInvoice_Product_Name = base.Columns["Invoice_Product_Name"];
			columnPrint_Inv_No = base.Columns["Print_Inv_No"];
			columnFooter_1 = base.Columns["Footer_1"];
			columnFooter_2 = base.Columns["Footer_2"];
			columnMOP = base.Columns["MOP"];
			columnSTN_no = base.Columns["STN_no"];
			columnNTN_no = base.Columns["NTN_no"];
			columnPrint_STN = base.Columns["Print_STN"];
			columnprint_NTN = base.Columns["print_NTN"];
			columnSalePerson = base.Columns["SalePerson"];
			columncust_cash = base.Columns["cust_cash"];
			columncust_bal = base.Columns["cust_bal"];
			columnComments = base.Columns["Comments"];
			columnCust_name = base.Columns["Cust_name"];
			columnTechnicaldetails = base.Columns["Technicaldetails"];
			columnDesigner = base.Columns["Designer"];
			columnPrint_Invoice_Header = base.Columns["Print_Invoice_Header"];
			columnPrint_Product_Code = base.Columns["Print_Product_Code"];
			columnRound_Factor = base.Columns["Round_Factor"];
			columnEnable_Decimal = base.Columns["Enable_Decimal"];
			columnShowInvoiceLogo = base.Columns["ShowInvoiceLogo"];
			columnpro_vat = base.Columns["pro_vat"];
			columnAmount_rounding = base.Columns["Amount_rounding"];
			columnBatch_No = base.Columns["Batch_No"];
			columnadditional_tax = base.Columns["additional_tax"];
			columnadditional_tax_percent = base.Columns["additional_tax_percent"];
			columnTotalForVatOnly = base.Columns["TotalForVatOnly"];
			columnEmployeeRegNo = base.Columns["EmployeeRegNo"];
			columnEmployeeName = base.Columns["EmployeeName"];
			columnDepartmentName = base.Columns["DepartmentName"];
			columnCustomerReceipt = base.Columns["CustomerReceipt"];
			columnCustomerPrevBalance = base.Columns["CustomerPrevBalance"];
			columntablename = base.Columns["tablename"];
			columnGroupName = base.Columns["GroupName"];
			columnphone_mobile = base.Columns["phone_mobile"];
			columnSizeCode = base.Columns["SizeCode"];
			columnSub_Category = base.Columns["Sub_Category"];
			columnvatfactor = base.Columns["vatfactor"];
			columnGift_Card_Amt = base.Columns["Gift_Card_Amt"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnMode = new DataColumn("Mode", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnMode);
			columnsale_id = new DataColumn("sale_id", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnsale_id);
			columnshop_id = new DataColumn("shop_id", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnshop_id);
			columnvat_type = new DataColumn("vat_type", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnvat_type);
			columnTaged_Price = new DataColumn("Taged_Price", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTaged_Price);
			columnpro_weight = new DataColumn("pro_weight", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnpro_weight);
			columnUnit_Measure = new DataColumn("Unit_Measure", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnUnit_Measure);
			columnGT_amount = new DataColumn("GT_amount", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnGT_amount);
			columnMark_Discount = new DataColumn("Mark_Discount", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnMark_Discount);
			columnNT_amount = new DataColumn("NT_amount", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnNT_amount);
			columnadjustment_amount = new DataColumn("adjustment_amount", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnadjustment_amount);
			columnsale_date = new DataColumn("sale_date", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnsale_date);
			columnitem_name = new DataColumn("item_name", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnitem_name);
			columnProduct_code = new DataColumn("Product_code", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnProduct_code);
			columnDuplicate_Invoice = new DataColumn("Duplicate Invoice", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnDuplicate_Invoice);
			columnUnit_price = new DataColumn("Unit_price", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnUnit_price);
			columnqty = new DataColumn("qty", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnqty);
			columnproduct_discount_amount = new DataColumn("product_discount_amount", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnproduct_discount_amount);
			columnmem_discount_amount = new DataColumn("mem_discount_amount", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnmem_discount_amount);
			columnpos_code = new DataColumn("pos_code", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnpos_code);
			columnAddress = new DataColumn("Address", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnAddress);
			columnphone1 = new DataColumn("phone1", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnphone1);
			columnmember_no = new DataColumn("member_no", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnmember_no);
			columnmember_name = new DataColumn("member_name", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnmember_name);
			columnCust_Address = new DataColumn("Cust_Address", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnCust_Address);
			columnPhone_off = new DataColumn("Phone_off", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPhone_off);
			columnInvoice_Caption = new DataColumn("Invoice_Caption", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnInvoice_Caption);
			columnInvoice_Company_Name = new DataColumn("Invoice_Company_Name", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnInvoice_Company_Name);
			columnInvoice_Product_Name = new DataColumn("Invoice_Product_Name", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnInvoice_Product_Name);
			columnPrint_Inv_No = new DataColumn("Print_Inv_No", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPrint_Inv_No);
			columnFooter_1 = new DataColumn("Footer_1", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnFooter_1);
			columnFooter_2 = new DataColumn("Footer_2", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnFooter_2);
			columnMOP = new DataColumn("MOP", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnMOP);
			columnSTN_no = new DataColumn("STN_no", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnSTN_no);
			columnNTN_no = new DataColumn("NTN_no", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnNTN_no);
			columnPrint_STN = new DataColumn("Print_STN", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnPrint_STN);
			columnprint_NTN = new DataColumn("print_NTN", typeof(bool), null, MappingType.Element);
			base.Columns.Add(columnprint_NTN);
			columnSalePerson = new DataColumn("SalePerson", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnSalePerson);
			columncust_cash = new DataColumn("cust_cash", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columncust_cash);
			columncust_bal = new DataColumn("cust_bal", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columncust_bal);
			columnComments = new DataColumn("Comments", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnComments);
			columnCust_name = new DataColumn("Cust_name", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnCust_name);
			columnTechnicaldetails = new DataColumn("Technicaldetails", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnTechnicaldetails);
			columnDesigner = new DataColumn("Designer", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnDesigner);
			columnPrint_Invoice_Header = new DataColumn("Print_Invoice_Header", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPrint_Invoice_Header);
			columnPrint_Product_Code = new DataColumn("Print_Product_Code", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPrint_Product_Code);
			columnRound_Factor = new DataColumn("Round_Factor", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnRound_Factor);
			columnEnable_Decimal = new DataColumn("Enable_Decimal", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnEnable_Decimal);
			columnShowInvoiceLogo = new DataColumn("ShowInvoiceLogo", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnShowInvoiceLogo);
			columnpro_vat = new DataColumn("pro_vat", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnpro_vat);
			columnAmount_rounding = new DataColumn("Amount_rounding", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnAmount_rounding);
			columnBatch_No = new DataColumn("Batch_No", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnBatch_No);
			columnadditional_tax = new DataColumn("additional_tax", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnadditional_tax);
			columnadditional_tax_percent = new DataColumn("additional_tax_percent", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnadditional_tax_percent);
			columnTotalForVatOnly = new DataColumn("TotalForVatOnly", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnTotalForVatOnly);
			columnEmployeeRegNo = new DataColumn("EmployeeRegNo", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnEmployeeRegNo);
			columnEmployeeName = new DataColumn("EmployeeName", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnEmployeeName);
			columnDepartmentName = new DataColumn("DepartmentName", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnDepartmentName);
			columnCustomerReceipt = new DataColumn("CustomerReceipt", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnCustomerReceipt);
			columnCustomerPrevBalance = new DataColumn("CustomerPrevBalance", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnCustomerPrevBalance);
			columntablename = new DataColumn("tablename", typeof(string), null, MappingType.Element);
			base.Columns.Add(columntablename);
			columnGroupName = new DataColumn("GroupName", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnGroupName);
			columnphone_mobile = new DataColumn("phone_mobile", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnphone_mobile);
			columnSizeCode = new DataColumn("SizeCode", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnSizeCode);
			columnSub_Category = new DataColumn("Sub_Category", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnSub_Category);
			columnvatfactor = new DataColumn("vatfactor", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnvatfactor);
			columnGift_Card_Amt = new DataColumn("Gift_Card_Amt", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnGift_Card_Amt);
			columnMode.ReadOnly = true;
			columnsale_id.ReadOnly = true;
			columnsale_id.MaxLength = 30;
			columnshop_id.AllowDBNull = false;
			columnvat_type.MaxLength = 50;
			columnUnit_Measure.MaxLength = 50;
			columnitem_name.MaxLength = 250;
			columnProduct_code.ReadOnly = true;
			columnProduct_code.MaxLength = 250;
			columnDuplicate_Invoice.ReadOnly = true;
			columnDuplicate_Invoice.MaxLength = 1000;
			columnproduct_discount_amount.ReadOnly = true;
			columnmem_discount_amount.ReadOnly = true;
			columnpos_code.MaxLength = 5;
			columnAddress.MaxLength = 500;
			columnphone1.MaxLength = 25;
			columnmember_no.ReadOnly = true;
			columnmember_no.MaxLength = 16;
			columnmember_name.MaxLength = 50;
			columnCust_Address.MaxLength = 250;
			columnPhone_off.MaxLength = 25;
			columnInvoice_Caption.ReadOnly = true;
			columnInvoice_Caption.MaxLength = 1000;
			columnInvoice_Company_Name.ReadOnly = true;
			columnInvoice_Company_Name.MaxLength = 1000;
			columnInvoice_Product_Name.ReadOnly = true;
			columnInvoice_Product_Name.MaxLength = 1000;
			columnPrint_Inv_No.ReadOnly = true;
			columnPrint_Inv_No.MaxLength = 1000;
			columnFooter_1.ReadOnly = true;
			columnFooter_1.MaxLength = 1000;
			columnFooter_2.ReadOnly = true;
			columnFooter_2.MaxLength = 1000;
			columnMOP.ReadOnly = true;
			columnMOP.MaxLength = 12;
			columnSTN_no.MaxLength = 50;
			columnNTN_no.MaxLength = 50;
			columnSalePerson.MaxLength = 50;
			columnComments.MaxLength = 250;
			columnCust_name.MaxLength = 50;
			columnTechnicaldetails.MaxLength = 1000;
			columnDesigner.MaxLength = 50;
			columnPrint_Invoice_Header.ReadOnly = true;
			columnPrint_Invoice_Header.MaxLength = 1000;
			columnPrint_Product_Code.ReadOnly = true;
			columnPrint_Product_Code.MaxLength = 1000;
			columnRound_Factor.ReadOnly = true;
			columnRound_Factor.MaxLength = 1000;
			columnEnable_Decimal.ReadOnly = true;
			columnEnable_Decimal.MaxLength = 5;
			columnShowInvoiceLogo.ReadOnly = true;
			columnShowInvoiceLogo.MaxLength = 1000;
			columnpro_vat.ReadOnly = true;
			columnAmount_rounding.ReadOnly = true;
			columnAmount_rounding.MaxLength = 1000;
			columnBatch_No.ReadOnly = true;
			columnBatch_No.MaxLength = 25;
			columnadditional_tax.ReadOnly = true;
			columnadditional_tax_percent.ReadOnly = true;
			columnTotalForVatOnly.ReadOnly = true;
			columnEmployeeRegNo.MaxLength = 100;
			columnEmployeeName.MaxLength = 1000;
			columnDepartmentName.MaxLength = 250;
			columnCustomerReceipt.ReadOnly = true;
			columnCustomerPrevBalance.ReadOnly = true;
			columntablename.MaxLength = 500;
			columnGroupName.MaxLength = 500;
			columnphone_mobile.MaxLength = 25;
			columnSizeCode.MaxLength = 50;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public spSalesInvoiceNewRow NewspSalesInvoiceNewRow()
		{
			return (spSalesInvoiceNewRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new spSalesInvoiceNewRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(spSalesInvoiceNewRow);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (spSalesInvoiceNewRowChanged != null)
			{
				spSalesInvoiceNewRowChanged?.Invoke(this, new spSalesInvoiceNewRowChangeEvent((spSalesInvoiceNewRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (spSalesInvoiceNewRowChanging != null)
			{
				spSalesInvoiceNewRowChanging?.Invoke(this, new spSalesInvoiceNewRowChangeEvent((spSalesInvoiceNewRow)e.Row, e.Action));
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (spSalesInvoiceNewRowDeleted != null)
			{
				spSalesInvoiceNewRowDeleted?.Invoke(this, new spSalesInvoiceNewRowChangeEvent((spSalesInvoiceNewRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (spSalesInvoiceNewRowDeleting != null)
			{
				spSalesInvoiceNewRowDeleting?.Invoke(this, new spSalesInvoiceNewRowChangeEvent((spSalesInvoiceNewRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemovespSalesInvoiceNewRow(spSalesInvoiceNewRow row)
		{
			Rows.Remove(row);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			CandelaKELDataSet candelaKELDataSet = new CandelaKELDataSet();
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
			xmlSchemaAttribute.FixedValue = candelaKELDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "spSalesInvoiceNewDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = candelaKELDataSet.GetSchemaSerializable();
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

		private void spSalesInvoiceNewDataTable_ColumnChanging(object sender, DataColumnChangeEventArgs e)
		{
			if (Operators.CompareString(e.Column.ColumnName, pro_vatColumn.ColumnName, TextCompare: false) != 0)
			{
			}
		}

		private void spSalesInvoiceNewDataTable_spSalesInvoiceNewRowChanging(object sender, spSalesInvoiceNewRowChangeEvent e)
		{
		}
	}

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class ProductSalesPurchHistoryDataTable : TypedTableBase<ProductSalesPurchHistoryRow>
	{
		private static List<WeakReference> __ENCList = new List<WeakReference>();

		private DataColumn columnLine_Item_Name;

		private DataColumn columnProduct_code;

		private DataColumn columnProductName;

		private DataColumn columnSupplierName;

		private DataColumn _columnDate_Of_Purchase_Sale;

		private DataColumn columncomments;

		private DataColumn columnQty;

		private DataColumn columnBatch_No;

		private DataColumn columnshop_name;

		private DataColumn columnRecognise;

		private DataColumn columnCurrentStock;

		private DataColumn columnBalance;

		private DataColumn columnProduct_Item_ID;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn Line_Item_NameColumn => columnLine_Item_Name;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn Product_codeColumn => columnProduct_code;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn ProductNameColumn => columnProductName;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn SupplierNameColumn => columnSupplierName;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn _Date_Of_Purchase_SaleColumn => _columnDate_Of_Purchase_Sale;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn commentsColumn => columncomments;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn QtyColumn => columnQty;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn Batch_NoColumn => columnBatch_No;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn shop_nameColumn => columnshop_name;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RecogniseColumn => columnRecognise;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn CurrentStockColumn => columnCurrentStock;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn BalanceColumn => columnBalance;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn Product_Item_IDColumn => columnProduct_Item_ID;

		[Browsable(false)]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public int Count => Rows.Count;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public ProductSalesPurchHistoryRow this[int index] => (ProductSalesPurchHistoryRow)Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[method: DebuggerNonUserCode]
		public event ProductSalesPurchHistoryRowChangeEventHandler ProductSalesPurchHistoryRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[method: DebuggerNonUserCode]
		public event ProductSalesPurchHistoryRowChangeEventHandler ProductSalesPurchHistoryRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[method: DebuggerNonUserCode]
		public event ProductSalesPurchHistoryRowChangeEventHandler ProductSalesPurchHistoryRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[method: DebuggerNonUserCode]
		public event ProductSalesPurchHistoryRowChangeEventHandler ProductSalesPurchHistoryRowDeleted;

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
		public ProductSalesPurchHistoryDataTable()
		{
			__ENCAddToList(this);
			TableName = "ProductSalesPurchHistory";
			BeginInit();
			InitClass();
			EndInit();
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		internal ProductSalesPurchHistoryDataTable(DataTable table)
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
		protected ProductSalesPurchHistoryDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			__ENCAddToList(this);
			InitVars();
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void AddProductSalesPurchHistoryRow(ProductSalesPurchHistoryRow row)
		{
			Rows.Add(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ProductSalesPurchHistoryRow AddProductSalesPurchHistoryRow(string Line_Item_Name, string Product_code, string ProductName, string SupplierName, DateTime _Date_Of_Purchase_Sale, string comments, decimal Qty, string Batch_No, string shop_name, string Recognise, decimal CurrentStock, decimal Balance, int Product_Item_ID)
		{
			ProductSalesPurchHistoryRow productSalesPurchHistoryRow = (ProductSalesPurchHistoryRow)NewRow();
			object[] itemArray = new object[13]
			{
				Line_Item_Name, Product_code, ProductName, SupplierName, _Date_Of_Purchase_Sale, comments, Qty, Batch_No, shop_name, Recognise,
				CurrentStock, Balance, Product_Item_ID
			};
			productSalesPurchHistoryRow.ItemArray = itemArray;
			Rows.Add(productSalesPurchHistoryRow);
			return productSalesPurchHistoryRow;
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public override DataTable Clone()
		{
			ProductSalesPurchHistoryDataTable productSalesPurchHistoryDataTable = (ProductSalesPurchHistoryDataTable)base.Clone();
			productSalesPurchHistoryDataTable.InitVars();
			return productSalesPurchHistoryDataTable;
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		protected override DataTable CreateInstance()
		{
			return new ProductSalesPurchHistoryDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnLine_Item_Name = base.Columns["Line Item Name"];
			columnProduct_code = base.Columns["Product_code"];
			columnProductName = base.Columns["ProductName"];
			columnSupplierName = base.Columns["SupplierName"];
			_columnDate_Of_Purchase_Sale = base.Columns["Date Of Purchase/Sale"];
			columncomments = base.Columns["comments"];
			columnQty = base.Columns["Qty"];
			columnBatch_No = base.Columns["Batch No"];
			columnshop_name = base.Columns["shop_name"];
			columnRecognise = base.Columns["Recognise"];
			columnCurrentStock = base.Columns["CurrentStock"];
			columnBalance = base.Columns["Balance"];
			columnProduct_Item_ID = base.Columns["Product_Item_ID"];
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		private void InitClass()
		{
			columnLine_Item_Name = new DataColumn("Line Item Name", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnLine_Item_Name);
			columnProduct_code = new DataColumn("Product_code", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnProduct_code);
			columnProductName = new DataColumn("ProductName", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnProductName);
			columnSupplierName = new DataColumn("SupplierName", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnSupplierName);
			_columnDate_Of_Purchase_Sale = new DataColumn("Date Of Purchase/Sale", typeof(DateTime), null, MappingType.Element);
			_columnDate_Of_Purchase_Sale.ExtendedProperties.Add("Generator_ColumnVarNameInTable", "_columnDate_Of_Purchase_Sale");
			_columnDate_Of_Purchase_Sale.ExtendedProperties.Add("Generator_UserColumnName", "Date Of Purchase/Sale");
			base.Columns.Add(_columnDate_Of_Purchase_Sale);
			columncomments = new DataColumn("comments", typeof(string), null, MappingType.Element);
			base.Columns.Add(columncomments);
			columnQty = new DataColumn("Qty", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnQty);
			columnBatch_No = new DataColumn("Batch No", typeof(string), null, MappingType.Element);
			columnBatch_No.ExtendedProperties.Add("Generator_ColumnPropNameInRow", "Batch_No");
			columnBatch_No.ExtendedProperties.Add("Generator_ColumnPropNameInTable", "Batch_NoColumn");
			columnBatch_No.ExtendedProperties.Add("Generator_ColumnVarNameInTable", "columnBatch_No");
			columnBatch_No.ExtendedProperties.Add("Generator_UserColumnName", "Batch No");
			base.Columns.Add(columnBatch_No);
			columnshop_name = new DataColumn("shop_name", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnshop_name);
			columnRecognise = new DataColumn("Recognise", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnRecognise);
			columnCurrentStock = new DataColumn("CurrentStock", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnCurrentStock);
			columnBalance = new DataColumn("Balance", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnBalance);
			columnProduct_Item_ID = new DataColumn("Product_Item_ID", typeof(int), null, MappingType.Element);
			base.Columns.Add(columnProduct_Item_ID);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public ProductSalesPurchHistoryRow NewProductSalesPurchHistoryRow()
		{
			return (ProductSalesPurchHistoryRow)NewRow();
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new ProductSalesPurchHistoryRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(ProductSalesPurchHistoryRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (ProductSalesPurchHistoryRowChanged != null)
			{
				ProductSalesPurchHistoryRowChanged?.Invoke(this, new ProductSalesPurchHistoryRowChangeEvent((ProductSalesPurchHistoryRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (ProductSalesPurchHistoryRowChanging != null)
			{
				ProductSalesPurchHistoryRowChanging?.Invoke(this, new ProductSalesPurchHistoryRowChangeEvent((ProductSalesPurchHistoryRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (ProductSalesPurchHistoryRowDeleted != null)
			{
				ProductSalesPurchHistoryRowDeleted?.Invoke(this, new ProductSalesPurchHistoryRowChangeEvent((ProductSalesPurchHistoryRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (ProductSalesPurchHistoryRowDeleting != null)
			{
				ProductSalesPurchHistoryRowDeleting?.Invoke(this, new ProductSalesPurchHistoryRowChangeEvent((ProductSalesPurchHistoryRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemoveProductSalesPurchHistoryRow(ProductSalesPurchHistoryRow row)
		{
			Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			CandelaKELDataSet candelaKELDataSet = new CandelaKELDataSet();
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
			xmlSchemaAttribute.FixedValue = candelaKELDataSet.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "ProductSalesPurchHistoryDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = candelaKELDataSet.GetSchemaSerializable();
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
	public class spBillInvoiceNewRow : DataRow
	{
		private spBillInvoiceNewDataTable tablespBillInvoiceNew;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string sale_id
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespBillInvoiceNew.sale_idColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'sale_id' in table 'spBillInvoiceNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespBillInvoiceNew.sale_idColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal GT_amount
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablespBillInvoiceNew.GT_amountColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'GT_amount' in table 'spBillInvoiceNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespBillInvoiceNew.GT_amountColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal Mark_Discount
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablespBillInvoiceNew.Mark_DiscountColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Mark_Discount' in table 'spBillInvoiceNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespBillInvoiceNew.Mark_DiscountColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal NT_amount
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablespBillInvoiceNew.NT_amountColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'NT_amount' in table 'spBillInvoiceNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespBillInvoiceNew.NT_amountColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal adjustment_amount
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablespBillInvoiceNew.adjustment_amountColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'adjustment_amount' in table 'spBillInvoiceNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespBillInvoiceNew.adjustment_amountColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime sale_date
		{
			get
			{
				try
				{
					return Conversions.ToDate(this[tablespBillInvoiceNew.sale_dateColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'sale_date' in table 'spBillInvoiceNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespBillInvoiceNew.sale_dateColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string item_name
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespBillInvoiceNew.item_nameColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'item_name' in table 'spBillInvoiceNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespBillInvoiceNew.item_nameColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string Product_code
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespBillInvoiceNew.Product_codeColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Product_code' in table 'spBillInvoiceNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespBillInvoiceNew.Product_codeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal qty
		{
			get
			{
				return Conversions.ToDecimal(this[tablespBillInvoiceNew.qtyColumn]);
			}
			set
			{
				this[tablespBillInvoiceNew.qtyColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public decimal product_discount_amount
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablespBillInvoiceNew.product_discount_amountColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'product_discount_amount' in table 'spBillInvoiceNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespBillInvoiceNew.product_discount_amountColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal mem_discount_amount
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablespBillInvoiceNew.mem_discount_amountColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'mem_discount_amount' in table 'spBillInvoiceNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespBillInvoiceNew.mem_discount_amountColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string pos_code
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespBillInvoiceNew.pos_codeColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'pos_code' in table 'spBillInvoiceNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespBillInvoiceNew.pos_codeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string Address
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespBillInvoiceNew.AddressColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Address' in table 'spBillInvoiceNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespBillInvoiceNew.AddressColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string phone1
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespBillInvoiceNew.phone1Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'phone1' in table 'spBillInvoiceNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespBillInvoiceNew.phone1Column] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string member_no
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespBillInvoiceNew.member_noColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'member_no' in table 'spBillInvoiceNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespBillInvoiceNew.member_noColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string member_name
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespBillInvoiceNew.member_nameColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'member_name' in table 'spBillInvoiceNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespBillInvoiceNew.member_nameColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string Invoice_Caption
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespBillInvoiceNew.Invoice_CaptionColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Invoice_Caption' in table 'spBillInvoiceNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespBillInvoiceNew.Invoice_CaptionColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string Invoice_Company_Name
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespBillInvoiceNew.Invoice_Company_NameColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Invoice_Company_Name' in table 'spBillInvoiceNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespBillInvoiceNew.Invoice_Company_NameColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string Invoice_Product_Name
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespBillInvoiceNew.Invoice_Product_NameColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Invoice_Product_Name' in table 'spBillInvoiceNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespBillInvoiceNew.Invoice_Product_NameColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string Print_Inv_No
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespBillInvoiceNew.Print_Inv_NoColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Print_Inv_No' in table 'spBillInvoiceNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespBillInvoiceNew.Print_Inv_NoColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string Footer_1
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespBillInvoiceNew.Footer_1Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Footer_1' in table 'spBillInvoiceNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespBillInvoiceNew.Footer_1Column] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string Footer_2
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespBillInvoiceNew.Footer_2Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Footer_2' in table 'spBillInvoiceNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespBillInvoiceNew.Footer_2Column] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string MOP
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespBillInvoiceNew.MOPColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'MOP' in table 'spBillInvoiceNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespBillInvoiceNew.MOPColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string STN_no
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespBillInvoiceNew.STN_noColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'STN_no' in table 'spBillInvoiceNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespBillInvoiceNew.STN_noColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string NTN_no
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespBillInvoiceNew.NTN_noColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'NTN_no' in table 'spBillInvoiceNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespBillInvoiceNew.NTN_noColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool Print_STN
		{
			get
			{
				try
				{
					return Conversions.ToBoolean(this[tablespBillInvoiceNew.Print_STNColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Print_STN' in table 'spBillInvoiceNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespBillInvoiceNew.Print_STNColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool print_NTN
		{
			get
			{
				try
				{
					return Conversions.ToBoolean(this[tablespBillInvoiceNew.print_NTNColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'print_NTN' in table 'spBillInvoiceNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespBillInvoiceNew.print_NTNColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string SalePerson
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespBillInvoiceNew.SalePersonColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'SalePerson' in table 'spBillInvoiceNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespBillInvoiceNew.SalePersonColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public decimal cust_cash
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablespBillInvoiceNew.cust_cashColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'cust_cash' in table 'spBillInvoiceNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespBillInvoiceNew.cust_cashColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal cust_bal
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablespBillInvoiceNew.cust_balColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'cust_bal' in table 'spBillInvoiceNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespBillInvoiceNew.cust_balColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string Comments
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespBillInvoiceNew.CommentsColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Comments' in table 'spBillInvoiceNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespBillInvoiceNew.CommentsColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string Cust_name
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespBillInvoiceNew.Cust_nameColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Cust_name' in table 'spBillInvoiceNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespBillInvoiceNew.Cust_nameColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string Technicaldetails
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespBillInvoiceNew.TechnicaldetailsColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Technicaldetails' in table 'spBillInvoiceNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespBillInvoiceNew.TechnicaldetailsColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string Designer
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespBillInvoiceNew.DesignerColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Designer' in table 'spBillInvoiceNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespBillInvoiceNew.DesignerColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string Print_Invoice_Header
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespBillInvoiceNew.Print_Invoice_HeaderColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Print_Invoice_Header' in table 'spBillInvoiceNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespBillInvoiceNew.Print_Invoice_HeaderColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string Print_Product_Code
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespBillInvoiceNew.Print_Product_CodeColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Print_Product_Code' in table 'spBillInvoiceNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespBillInvoiceNew.Print_Product_CodeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string Round_Factor
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespBillInvoiceNew.Round_FactorColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Round_Factor' in table 'spBillInvoiceNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespBillInvoiceNew.Round_FactorColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string Enable_Decimal
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespBillInvoiceNew.Enable_DecimalColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Enable_Decimal' in table 'spBillInvoiceNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespBillInvoiceNew.Enable_DecimalColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public decimal Unit_Price
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablespBillInvoiceNew.Unit_PriceColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Unit_Price' in table 'spBillInvoiceNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespBillInvoiceNew.Unit_PriceColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal pro_vat
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablespBillInvoiceNew.pro_vatColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'pro_vat' in table 'spBillInvoiceNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespBillInvoiceNew.pro_vatColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string Amount_rounding
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespBillInvoiceNew.Amount_roundingColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Amount_rounding' in table 'spBillInvoiceNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespBillInvoiceNew.Amount_roundingColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string Batch_No
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespBillInvoiceNew.Batch_NoColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Batch_No' in table 'spBillInvoiceNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespBillInvoiceNew.Batch_NoColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal spBillInvoiceNewRow(DataRowBuilder rb)
			: base(rb)
		{
			tablespBillInvoiceNew = (spBillInvoiceNewDataTable)Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool Issale_idNull()
		{
			return IsNull(tablespBillInvoiceNew.sale_idColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void Setsale_idNull()
		{
			this[tablespBillInvoiceNew.sale_idColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsGT_amountNull()
		{
			return IsNull(tablespBillInvoiceNew.GT_amountColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetGT_amountNull()
		{
			this[tablespBillInvoiceNew.GT_amountColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMark_DiscountNull()
		{
			return IsNull(tablespBillInvoiceNew.Mark_DiscountColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetMark_DiscountNull()
		{
			this[tablespBillInvoiceNew.Mark_DiscountColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsNT_amountNull()
		{
			return IsNull(tablespBillInvoiceNew.NT_amountColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetNT_amountNull()
		{
			this[tablespBillInvoiceNew.NT_amountColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool Isadjustment_amountNull()
		{
			return IsNull(tablespBillInvoiceNew.adjustment_amountColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void Setadjustment_amountNull()
		{
			this[tablespBillInvoiceNew.adjustment_amountColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool Issale_dateNull()
		{
			return IsNull(tablespBillInvoiceNew.sale_dateColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void Setsale_dateNull()
		{
			this[tablespBillInvoiceNew.sale_dateColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool Isitem_nameNull()
		{
			return IsNull(tablespBillInvoiceNew.item_nameColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void Setitem_nameNull()
		{
			this[tablespBillInvoiceNew.item_nameColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsProduct_codeNull()
		{
			return IsNull(tablespBillInvoiceNew.Product_codeColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetProduct_codeNull()
		{
			this[tablespBillInvoiceNew.Product_codeColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool Isproduct_discount_amountNull()
		{
			return IsNull(tablespBillInvoiceNew.product_discount_amountColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void Setproduct_discount_amountNull()
		{
			this[tablespBillInvoiceNew.product_discount_amountColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool Ismem_discount_amountNull()
		{
			return IsNull(tablespBillInvoiceNew.mem_discount_amountColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void Setmem_discount_amountNull()
		{
			this[tablespBillInvoiceNew.mem_discount_amountColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool Ispos_codeNull()
		{
			return IsNull(tablespBillInvoiceNew.pos_codeColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void Setpos_codeNull()
		{
			this[tablespBillInvoiceNew.pos_codeColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsAddressNull()
		{
			return IsNull(tablespBillInvoiceNew.AddressColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetAddressNull()
		{
			this[tablespBillInvoiceNew.AddressColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool Isphone1Null()
		{
			return IsNull(tablespBillInvoiceNew.phone1Column);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void Setphone1Null()
		{
			this[tablespBillInvoiceNew.phone1Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool Ismember_noNull()
		{
			return IsNull(tablespBillInvoiceNew.member_noColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void Setmember_noNull()
		{
			this[tablespBillInvoiceNew.member_noColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool Ismember_nameNull()
		{
			return IsNull(tablespBillInvoiceNew.member_nameColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void Setmember_nameNull()
		{
			this[tablespBillInvoiceNew.member_nameColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsInvoice_CaptionNull()
		{
			return IsNull(tablespBillInvoiceNew.Invoice_CaptionColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetInvoice_CaptionNull()
		{
			this[tablespBillInvoiceNew.Invoice_CaptionColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsInvoice_Company_NameNull()
		{
			return IsNull(tablespBillInvoiceNew.Invoice_Company_NameColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetInvoice_Company_NameNull()
		{
			this[tablespBillInvoiceNew.Invoice_Company_NameColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsInvoice_Product_NameNull()
		{
			return IsNull(tablespBillInvoiceNew.Invoice_Product_NameColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetInvoice_Product_NameNull()
		{
			this[tablespBillInvoiceNew.Invoice_Product_NameColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPrint_Inv_NoNull()
		{
			return IsNull(tablespBillInvoiceNew.Print_Inv_NoColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPrint_Inv_NoNull()
		{
			this[tablespBillInvoiceNew.Print_Inv_NoColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsFooter_1Null()
		{
			return IsNull(tablespBillInvoiceNew.Footer_1Column);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetFooter_1Null()
		{
			this[tablespBillInvoiceNew.Footer_1Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsFooter_2Null()
		{
			return IsNull(tablespBillInvoiceNew.Footer_2Column);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetFooter_2Null()
		{
			this[tablespBillInvoiceNew.Footer_2Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsMOPNull()
		{
			return IsNull(tablespBillInvoiceNew.MOPColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMOPNull()
		{
			this[tablespBillInvoiceNew.MOPColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsSTN_noNull()
		{
			return IsNull(tablespBillInvoiceNew.STN_noColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetSTN_noNull()
		{
			this[tablespBillInvoiceNew.STN_noColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsNTN_noNull()
		{
			return IsNull(tablespBillInvoiceNew.NTN_noColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetNTN_noNull()
		{
			this[tablespBillInvoiceNew.NTN_noColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPrint_STNNull()
		{
			return IsNull(tablespBillInvoiceNew.Print_STNColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPrint_STNNull()
		{
			this[tablespBillInvoiceNew.Print_STNColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool Isprint_NTNNull()
		{
			return IsNull(tablespBillInvoiceNew.print_NTNColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void Setprint_NTNNull()
		{
			this[tablespBillInvoiceNew.print_NTNColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsSalePersonNull()
		{
			return IsNull(tablespBillInvoiceNew.SalePersonColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetSalePersonNull()
		{
			this[tablespBillInvoiceNew.SalePersonColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool Iscust_cashNull()
		{
			return IsNull(tablespBillInvoiceNew.cust_cashColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void Setcust_cashNull()
		{
			this[tablespBillInvoiceNew.cust_cashColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool Iscust_balNull()
		{
			return IsNull(tablespBillInvoiceNew.cust_balColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void Setcust_balNull()
		{
			this[tablespBillInvoiceNew.cust_balColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsCommentsNull()
		{
			return IsNull(tablespBillInvoiceNew.CommentsColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetCommentsNull()
		{
			this[tablespBillInvoiceNew.CommentsColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCust_nameNull()
		{
			return IsNull(tablespBillInvoiceNew.Cust_nameColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetCust_nameNull()
		{
			this[tablespBillInvoiceNew.Cust_nameColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsTechnicaldetailsNull()
		{
			return IsNull(tablespBillInvoiceNew.TechnicaldetailsColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTechnicaldetailsNull()
		{
			this[tablespBillInvoiceNew.TechnicaldetailsColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsDesignerNull()
		{
			return IsNull(tablespBillInvoiceNew.DesignerColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetDesignerNull()
		{
			this[tablespBillInvoiceNew.DesignerColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsPrint_Invoice_HeaderNull()
		{
			return IsNull(tablespBillInvoiceNew.Print_Invoice_HeaderColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetPrint_Invoice_HeaderNull()
		{
			this[tablespBillInvoiceNew.Print_Invoice_HeaderColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPrint_Product_CodeNull()
		{
			return IsNull(tablespBillInvoiceNew.Print_Product_CodeColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetPrint_Product_CodeNull()
		{
			this[tablespBillInvoiceNew.Print_Product_CodeColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRound_FactorNull()
		{
			return IsNull(tablespBillInvoiceNew.Round_FactorColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetRound_FactorNull()
		{
			this[tablespBillInvoiceNew.Round_FactorColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsEnable_DecimalNull()
		{
			return IsNull(tablespBillInvoiceNew.Enable_DecimalColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetEnable_DecimalNull()
		{
			this[tablespBillInvoiceNew.Enable_DecimalColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsUnit_PriceNull()
		{
			return IsNull(tablespBillInvoiceNew.Unit_PriceColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetUnit_PriceNull()
		{
			this[tablespBillInvoiceNew.Unit_PriceColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool Ispro_vatNull()
		{
			return IsNull(tablespBillInvoiceNew.pro_vatColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void Setpro_vatNull()
		{
			this[tablespBillInvoiceNew.pro_vatColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsAmount_roundingNull()
		{
			return IsNull(tablespBillInvoiceNew.Amount_roundingColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetAmount_roundingNull()
		{
			this[tablespBillInvoiceNew.Amount_roundingColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsBatch_NoNull()
		{
			return IsNull(tablespBillInvoiceNew.Batch_NoColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetBatch_NoNull()
		{
			this[tablespBillInvoiceNew.Batch_NoColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}
	}

	public class spPOSLineItemDetailRow : DataRow
	{
		private spPOSLineItemDetailDataTable tablespPOSLineItemDetail;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public decimal SUMS
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablespPOSLineItemDetail.SUMSColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'SUMS' in table 'spPOSLineItemDetail' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespPOSLineItemDetail.SUMSColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string field_name
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespPOSLineItemDetail.field_nameColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'field_name' in table 'spPOSLineItemDetail' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespPOSLineItemDetail.field_nameColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public int Invoices
		{
			get
			{
				try
				{
					return Conversions.ToInteger(this[tablespPOSLineItemDetail.InvoicesColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Invoices' in table 'spPOSLineItemDetail' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespPOSLineItemDetail.InvoicesColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string Type
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespPOSLineItemDetail.TypeColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Type' in table 'spPOSLineItemDetail' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespPOSLineItemDetail.TypeColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public decimal Cash
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablespPOSLineItemDetail.CashColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Cash' in table 'spPOSLineItemDetail' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespPOSLineItemDetail.CashColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public decimal Credit
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablespPOSLineItemDetail.CreditColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Credit' in table 'spPOSLineItemDetail' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespPOSLineItemDetail.CreditColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal spPOSLineItemDetailRow(DataRowBuilder rb)
			: base(rb)
		{
			tablespPOSLineItemDetail = (spPOSLineItemDetailDataTable)Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsSUMSNull()
		{
			return IsNull(tablespPOSLineItemDetail.SUMSColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetSUMSNull()
		{
			this[tablespPOSLineItemDetail.SUMSColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool Isfield_nameNull()
		{
			return IsNull(tablespPOSLineItemDetail.field_nameColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void Setfield_nameNull()
		{
			this[tablespPOSLineItemDetail.field_nameColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsInvoicesNull()
		{
			return IsNull(tablespPOSLineItemDetail.InvoicesColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetInvoicesNull()
		{
			this[tablespPOSLineItemDetail.InvoicesColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsTypeNull()
		{
			return IsNull(tablespPOSLineItemDetail.TypeColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetTypeNull()
		{
			this[tablespPOSLineItemDetail.TypeColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCashNull()
		{
			return IsNull(tablespPOSLineItemDetail.CashColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetCashNull()
		{
			this[tablespPOSLineItemDetail.CashColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCreditNull()
		{
			return IsNull(tablespPOSLineItemDetail.CreditColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetCreditNull()
		{
			this[tablespPOSLineItemDetail.CreditColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}
	}

	/// <summary>
	/// Represents strongly named DataRow class.
	/// </summary>
	public class spSalesInvoiceNewLCRow : DataRow
	{
		private spSalesInvoiceNewLCDataTable tablespSalesInvoiceNewLC;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string sale_id
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespSalesInvoiceNewLC.sale_idColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'sale_id' in table 'spSalesInvoiceNewLC' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceNewLC.sale_idColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public decimal GT_amount
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablespSalesInvoiceNewLC.GT_amountColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'GT_amount' in table 'spSalesInvoiceNewLC' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceNewLC.GT_amountColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public decimal Mark_Discount
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablespSalesInvoiceNewLC.Mark_DiscountColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Mark_Discount' in table 'spSalesInvoiceNewLC' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceNewLC.Mark_DiscountColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public decimal NT_amount
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablespSalesInvoiceNewLC.NT_amountColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'NT_amount' in table 'spSalesInvoiceNewLC' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceNewLC.NT_amountColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public decimal adjustment_amount
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablespSalesInvoiceNewLC.adjustment_amountColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'adjustment_amount' in table 'spSalesInvoiceNewLC' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceNewLC.adjustment_amountColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DateTime sale_date
		{
			get
			{
				try
				{
					return Conversions.ToDate(this[tablespSalesInvoiceNewLC.sale_dateColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'sale_date' in table 'spSalesInvoiceNewLC' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceNewLC.sale_dateColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string item_name
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespSalesInvoiceNewLC.item_nameColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'item_name' in table 'spSalesInvoiceNewLC' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceNewLC.item_nameColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string Product_code
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespSalesInvoiceNewLC.Product_codeColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Product_code' in table 'spSalesInvoiceNewLC' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceNewLC.Product_codeColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public decimal Unit_Price
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablespSalesInvoiceNewLC.Unit_PriceColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Unit_Price' in table 'spSalesInvoiceNewLC' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceNewLC.Unit_PriceColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public decimal qty
		{
			get
			{
				return Conversions.ToDecimal(this[tablespSalesInvoiceNewLC.qtyColumn]);
			}
			set
			{
				this[tablespSalesInvoiceNewLC.qtyColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public decimal pro_weight
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablespSalesInvoiceNewLC.pro_weightColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'pro_weight' in table 'spSalesInvoiceNewLC' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceNewLC.pro_weightColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal product_discount_amount
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablespSalesInvoiceNewLC.product_discount_amountColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'product_discount_amount' in table 'spSalesInvoiceNewLC' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceNewLC.product_discount_amountColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public decimal mem_discount_amount
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablespSalesInvoiceNewLC.mem_discount_amountColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'mem_discount_amount' in table 'spSalesInvoiceNewLC' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceNewLC.mem_discount_amountColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string pos_code
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespSalesInvoiceNewLC.pos_codeColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'pos_code' in table 'spSalesInvoiceNewLC' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceNewLC.pos_codeColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string Address
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespSalesInvoiceNewLC.AddressColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Address' in table 'spSalesInvoiceNewLC' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceNewLC.AddressColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string phone1
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespSalesInvoiceNewLC.phone1Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'phone1' in table 'spSalesInvoiceNewLC' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceNewLC.phone1Column] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string member_no
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespSalesInvoiceNewLC.member_noColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'member_no' in table 'spSalesInvoiceNewLC' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceNewLC.member_noColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string member_name
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespSalesInvoiceNewLC.member_nameColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'member_name' in table 'spSalesInvoiceNewLC' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceNewLC.member_nameColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string Invoice_Caption
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespSalesInvoiceNewLC.Invoice_CaptionColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Invoice_Caption' in table 'spSalesInvoiceNewLC' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceNewLC.Invoice_CaptionColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string Invoice_Company_Name
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespSalesInvoiceNewLC.Invoice_Company_NameColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Invoice_Company_Name' in table 'spSalesInvoiceNewLC' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceNewLC.Invoice_Company_NameColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string Invoice_Product_Name
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespSalesInvoiceNewLC.Invoice_Product_NameColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Invoice_Product_Name' in table 'spSalesInvoiceNewLC' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceNewLC.Invoice_Product_NameColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string Print_Inv_No
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespSalesInvoiceNewLC.Print_Inv_NoColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Print_Inv_No' in table 'spSalesInvoiceNewLC' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceNewLC.Print_Inv_NoColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string Footer_1
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespSalesInvoiceNewLC.Footer_1Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Footer_1' in table 'spSalesInvoiceNewLC' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceNewLC.Footer_1Column] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string Footer_2
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespSalesInvoiceNewLC.Footer_2Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Footer_2' in table 'spSalesInvoiceNewLC' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceNewLC.Footer_2Column] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string MOP
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespSalesInvoiceNewLC.MOPColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'MOP' in table 'spSalesInvoiceNewLC' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceNewLC.MOPColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string STN_no
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespSalesInvoiceNewLC.STN_noColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'STN_no' in table 'spSalesInvoiceNewLC' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceNewLC.STN_noColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string NTN_no
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespSalesInvoiceNewLC.NTN_noColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'NTN_no' in table 'spSalesInvoiceNewLC' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceNewLC.NTN_noColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool Print_STN
		{
			get
			{
				try
				{
					return Conversions.ToBoolean(this[tablespSalesInvoiceNewLC.Print_STNColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Print_STN' in table 'spSalesInvoiceNewLC' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceNewLC.Print_STNColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool print_NTN
		{
			get
			{
				try
				{
					return Conversions.ToBoolean(this[tablespSalesInvoiceNewLC.print_NTNColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'print_NTN' in table 'spSalesInvoiceNewLC' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceNewLC.print_NTNColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string SalePerson
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespSalesInvoiceNewLC.SalePersonColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'SalePerson' in table 'spSalesInvoiceNewLC' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceNewLC.SalePersonColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal cust_cash
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablespSalesInvoiceNewLC.cust_cashColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'cust_cash' in table 'spSalesInvoiceNewLC' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceNewLC.cust_cashColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal cust_bal
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablespSalesInvoiceNewLC.cust_balColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'cust_bal' in table 'spSalesInvoiceNewLC' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceNewLC.cust_balColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string Comments
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespSalesInvoiceNewLC.CommentsColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Comments' in table 'spSalesInvoiceNewLC' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceNewLC.CommentsColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string Cust_name
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespSalesInvoiceNewLC.Cust_nameColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Cust_name' in table 'spSalesInvoiceNewLC' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceNewLC.Cust_nameColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string Technicaldetails
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespSalesInvoiceNewLC.TechnicaldetailsColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Technicaldetails' in table 'spSalesInvoiceNewLC' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceNewLC.TechnicaldetailsColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string Designer
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespSalesInvoiceNewLC.DesignerColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Designer' in table 'spSalesInvoiceNewLC' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceNewLC.DesignerColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string Print_Invoice_Header
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespSalesInvoiceNewLC.Print_Invoice_HeaderColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Print_Invoice_Header' in table 'spSalesInvoiceNewLC' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceNewLC.Print_Invoice_HeaderColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string Print_Product_Code
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespSalesInvoiceNewLC.Print_Product_CodeColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Print_Product_Code' in table 'spSalesInvoiceNewLC' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceNewLC.Print_Product_CodeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string Round_Factor
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespSalesInvoiceNewLC.Round_FactorColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Round_Factor' in table 'spSalesInvoiceNewLC' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceNewLC.Round_FactorColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string Enable_Decimal
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespSalesInvoiceNewLC.Enable_DecimalColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Enable_Decimal' in table 'spSalesInvoiceNewLC' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceNewLC.Enable_DecimalColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string ShowInvoiceLogo
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespSalesInvoiceNewLC.ShowInvoiceLogoColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'ShowInvoiceLogo' in table 'spSalesInvoiceNewLC' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceNewLC.ShowInvoiceLogoColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public decimal pro_vat
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablespSalesInvoiceNewLC.pro_vatColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'pro_vat' in table 'spSalesInvoiceNewLC' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceNewLC.pro_vatColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string Amount_rounding
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespSalesInvoiceNewLC.Amount_roundingColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Amount_rounding' in table 'spSalesInvoiceNewLC' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceNewLC.Amount_roundingColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string Batch_No
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespSalesInvoiceNewLC.Batch_NoColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Batch_No' in table 'spSalesInvoiceNewLC' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceNewLC.Batch_NoColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public decimal additional_tax
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablespSalesInvoiceNewLC.additional_taxColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'additional_tax' in table 'spSalesInvoiceNewLC' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceNewLC.additional_taxColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal additional_tax_percent
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablespSalesInvoiceNewLC.additional_tax_percentColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'additional_tax_percent' in table 'spSalesInvoiceNewLC' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceNewLC.additional_tax_percentColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal TotalForVatOnly
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablespSalesInvoiceNewLC.TotalForVatOnlyColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'TotalForVatOnly' in table 'spSalesInvoiceNewLC' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceNewLC.TotalForVatOnlyColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string vat_type
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespSalesInvoiceNewLC.vat_typeColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'vat_type' in table 'spSalesInvoiceNewLC' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceNewLC.vat_typeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal Taged_Price
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablespSalesInvoiceNewLC.Taged_PriceColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Taged_Price' in table 'spSalesInvoiceNewLC' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceNewLC.Taged_PriceColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string Unit_Measure
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespSalesInvoiceNewLC.Unit_MeasureColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Unit_Measure' in table 'spSalesInvoiceNewLC' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceNewLC.Unit_MeasureColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public decimal shop_id
		{
			get
			{
				return Conversions.ToDecimal(this[tablespSalesInvoiceNewLC.shop_idColumn]);
			}
			set
			{
				this[tablespSalesInvoiceNewLC.shop_idColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public decimal Earned_Points
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablespSalesInvoiceNewLC.Earned_PointsColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Earned_Points' in table 'spSalesInvoiceNewLC' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceNewLC.Earned_PointsColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public decimal Redeemed_Points
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablespSalesInvoiceNewLC.Redeemed_PointsColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Redeemed_Points' in table 'spSalesInvoiceNewLC' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceNewLC.Redeemed_PointsColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		internal spSalesInvoiceNewLCRow(DataRowBuilder rb)
			: base(rb)
		{
			tablespSalesInvoiceNewLC = (spSalesInvoiceNewLCDataTable)Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool Issale_idNull()
		{
			return IsNull(tablespSalesInvoiceNewLC.sale_idColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void Setsale_idNull()
		{
			this[tablespSalesInvoiceNewLC.sale_idColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsGT_amountNull()
		{
			return IsNull(tablespSalesInvoiceNewLC.GT_amountColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetGT_amountNull()
		{
			this[tablespSalesInvoiceNewLC.GT_amountColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMark_DiscountNull()
		{
			return IsNull(tablespSalesInvoiceNewLC.Mark_DiscountColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetMark_DiscountNull()
		{
			this[tablespSalesInvoiceNewLC.Mark_DiscountColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsNT_amountNull()
		{
			return IsNull(tablespSalesInvoiceNewLC.NT_amountColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetNT_amountNull()
		{
			this[tablespSalesInvoiceNewLC.NT_amountColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool Isadjustment_amountNull()
		{
			return IsNull(tablespSalesInvoiceNewLC.adjustment_amountColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void Setadjustment_amountNull()
		{
			this[tablespSalesInvoiceNewLC.adjustment_amountColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool Issale_dateNull()
		{
			return IsNull(tablespSalesInvoiceNewLC.sale_dateColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void Setsale_dateNull()
		{
			this[tablespSalesInvoiceNewLC.sale_dateColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool Isitem_nameNull()
		{
			return IsNull(tablespSalesInvoiceNewLC.item_nameColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void Setitem_nameNull()
		{
			this[tablespSalesInvoiceNewLC.item_nameColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsProduct_codeNull()
		{
			return IsNull(tablespSalesInvoiceNewLC.Product_codeColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetProduct_codeNull()
		{
			this[tablespSalesInvoiceNewLC.Product_codeColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsUnit_PriceNull()
		{
			return IsNull(tablespSalesInvoiceNewLC.Unit_PriceColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetUnit_PriceNull()
		{
			this[tablespSalesInvoiceNewLC.Unit_PriceColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool Ispro_weightNull()
		{
			return IsNull(tablespSalesInvoiceNewLC.pro_weightColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void Setpro_weightNull()
		{
			this[tablespSalesInvoiceNewLC.pro_weightColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool Isproduct_discount_amountNull()
		{
			return IsNull(tablespSalesInvoiceNewLC.product_discount_amountColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void Setproduct_discount_amountNull()
		{
			this[tablespSalesInvoiceNewLC.product_discount_amountColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool Ismem_discount_amountNull()
		{
			return IsNull(tablespSalesInvoiceNewLC.mem_discount_amountColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void Setmem_discount_amountNull()
		{
			this[tablespSalesInvoiceNewLC.mem_discount_amountColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool Ispos_codeNull()
		{
			return IsNull(tablespSalesInvoiceNewLC.pos_codeColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void Setpos_codeNull()
		{
			this[tablespSalesInvoiceNewLC.pos_codeColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsAddressNull()
		{
			return IsNull(tablespSalesInvoiceNewLC.AddressColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetAddressNull()
		{
			this[tablespSalesInvoiceNewLC.AddressColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool Isphone1Null()
		{
			return IsNull(tablespSalesInvoiceNewLC.phone1Column);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void Setphone1Null()
		{
			this[tablespSalesInvoiceNewLC.phone1Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool Ismember_noNull()
		{
			return IsNull(tablespSalesInvoiceNewLC.member_noColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void Setmember_noNull()
		{
			this[tablespSalesInvoiceNewLC.member_noColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool Ismember_nameNull()
		{
			return IsNull(tablespSalesInvoiceNewLC.member_nameColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void Setmember_nameNull()
		{
			this[tablespSalesInvoiceNewLC.member_nameColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsInvoice_CaptionNull()
		{
			return IsNull(tablespSalesInvoiceNewLC.Invoice_CaptionColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetInvoice_CaptionNull()
		{
			this[tablespSalesInvoiceNewLC.Invoice_CaptionColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsInvoice_Company_NameNull()
		{
			return IsNull(tablespSalesInvoiceNewLC.Invoice_Company_NameColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetInvoice_Company_NameNull()
		{
			this[tablespSalesInvoiceNewLC.Invoice_Company_NameColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsInvoice_Product_NameNull()
		{
			return IsNull(tablespSalesInvoiceNewLC.Invoice_Product_NameColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetInvoice_Product_NameNull()
		{
			this[tablespSalesInvoiceNewLC.Invoice_Product_NameColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPrint_Inv_NoNull()
		{
			return IsNull(tablespSalesInvoiceNewLC.Print_Inv_NoColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetPrint_Inv_NoNull()
		{
			this[tablespSalesInvoiceNewLC.Print_Inv_NoColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsFooter_1Null()
		{
			return IsNull(tablespSalesInvoiceNewLC.Footer_1Column);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetFooter_1Null()
		{
			this[tablespSalesInvoiceNewLC.Footer_1Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsFooter_2Null()
		{
			return IsNull(tablespSalesInvoiceNewLC.Footer_2Column);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetFooter_2Null()
		{
			this[tablespSalesInvoiceNewLC.Footer_2Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMOPNull()
		{
			return IsNull(tablespSalesInvoiceNewLC.MOPColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetMOPNull()
		{
			this[tablespSalesInvoiceNewLC.MOPColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsSTN_noNull()
		{
			return IsNull(tablespSalesInvoiceNewLC.STN_noColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetSTN_noNull()
		{
			this[tablespSalesInvoiceNewLC.STN_noColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsNTN_noNull()
		{
			return IsNull(tablespSalesInvoiceNewLC.NTN_noColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetNTN_noNull()
		{
			this[tablespSalesInvoiceNewLC.NTN_noColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPrint_STNNull()
		{
			return IsNull(tablespSalesInvoiceNewLC.Print_STNColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetPrint_STNNull()
		{
			this[tablespSalesInvoiceNewLC.Print_STNColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool Isprint_NTNNull()
		{
			return IsNull(tablespSalesInvoiceNewLC.print_NTNColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void Setprint_NTNNull()
		{
			this[tablespSalesInvoiceNewLC.print_NTNColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsSalePersonNull()
		{
			return IsNull(tablespSalesInvoiceNewLC.SalePersonColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetSalePersonNull()
		{
			this[tablespSalesInvoiceNewLC.SalePersonColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool Iscust_cashNull()
		{
			return IsNull(tablespSalesInvoiceNewLC.cust_cashColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void Setcust_cashNull()
		{
			this[tablespSalesInvoiceNewLC.cust_cashColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool Iscust_balNull()
		{
			return IsNull(tablespSalesInvoiceNewLC.cust_balColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void Setcust_balNull()
		{
			this[tablespSalesInvoiceNewLC.cust_balColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsCommentsNull()
		{
			return IsNull(tablespSalesInvoiceNewLC.CommentsColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetCommentsNull()
		{
			this[tablespSalesInvoiceNewLC.CommentsColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCust_nameNull()
		{
			return IsNull(tablespSalesInvoiceNewLC.Cust_nameColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetCust_nameNull()
		{
			this[tablespSalesInvoiceNewLC.Cust_nameColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTechnicaldetailsNull()
		{
			return IsNull(tablespSalesInvoiceNewLC.TechnicaldetailsColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTechnicaldetailsNull()
		{
			this[tablespSalesInvoiceNewLC.TechnicaldetailsColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsDesignerNull()
		{
			return IsNull(tablespSalesInvoiceNewLC.DesignerColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetDesignerNull()
		{
			this[tablespSalesInvoiceNewLC.DesignerColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsPrint_Invoice_HeaderNull()
		{
			return IsNull(tablespSalesInvoiceNewLC.Print_Invoice_HeaderColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPrint_Invoice_HeaderNull()
		{
			this[tablespSalesInvoiceNewLC.Print_Invoice_HeaderColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsPrint_Product_CodeNull()
		{
			return IsNull(tablespSalesInvoiceNewLC.Print_Product_CodeColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPrint_Product_CodeNull()
		{
			this[tablespSalesInvoiceNewLC.Print_Product_CodeColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRound_FactorNull()
		{
			return IsNull(tablespSalesInvoiceNewLC.Round_FactorColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRound_FactorNull()
		{
			this[tablespSalesInvoiceNewLC.Round_FactorColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsEnable_DecimalNull()
		{
			return IsNull(tablespSalesInvoiceNewLC.Enable_DecimalColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetEnable_DecimalNull()
		{
			this[tablespSalesInvoiceNewLC.Enable_DecimalColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsShowInvoiceLogoNull()
		{
			return IsNull(tablespSalesInvoiceNewLC.ShowInvoiceLogoColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetShowInvoiceLogoNull()
		{
			this[tablespSalesInvoiceNewLC.ShowInvoiceLogoColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool Ispro_vatNull()
		{
			return IsNull(tablespSalesInvoiceNewLC.pro_vatColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void Setpro_vatNull()
		{
			this[tablespSalesInvoiceNewLC.pro_vatColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsAmount_roundingNull()
		{
			return IsNull(tablespSalesInvoiceNewLC.Amount_roundingColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetAmount_roundingNull()
		{
			this[tablespSalesInvoiceNewLC.Amount_roundingColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsBatch_NoNull()
		{
			return IsNull(tablespSalesInvoiceNewLC.Batch_NoColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetBatch_NoNull()
		{
			this[tablespSalesInvoiceNewLC.Batch_NoColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool Isadditional_taxNull()
		{
			return IsNull(tablespSalesInvoiceNewLC.additional_taxColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void Setadditional_taxNull()
		{
			this[tablespSalesInvoiceNewLC.additional_taxColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool Isadditional_tax_percentNull()
		{
			return IsNull(tablespSalesInvoiceNewLC.additional_tax_percentColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void Setadditional_tax_percentNull()
		{
			this[tablespSalesInvoiceNewLC.additional_tax_percentColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsTotalForVatOnlyNull()
		{
			return IsNull(tablespSalesInvoiceNewLC.TotalForVatOnlyColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetTotalForVatOnlyNull()
		{
			this[tablespSalesInvoiceNewLC.TotalForVatOnlyColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool Isvat_typeNull()
		{
			return IsNull(tablespSalesInvoiceNewLC.vat_typeColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void Setvat_typeNull()
		{
			this[tablespSalesInvoiceNewLC.vat_typeColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTaged_PriceNull()
		{
			return IsNull(tablespSalesInvoiceNewLC.Taged_PriceColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTaged_PriceNull()
		{
			this[tablespSalesInvoiceNewLC.Taged_PriceColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsUnit_MeasureNull()
		{
			return IsNull(tablespSalesInvoiceNewLC.Unit_MeasureColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetUnit_MeasureNull()
		{
			this[tablespSalesInvoiceNewLC.Unit_MeasureColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsEarned_PointsNull()
		{
			return IsNull(tablespSalesInvoiceNewLC.Earned_PointsColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetEarned_PointsNull()
		{
			this[tablespSalesInvoiceNewLC.Earned_PointsColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRedeemed_PointsNull()
		{
			return IsNull(tablespSalesInvoiceNewLC.Redeemed_PointsColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRedeemed_PointsNull()
		{
			this[tablespSalesInvoiceNewLC.Redeemed_PointsColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}
	}

	public class spSalesInvoiceRestaurantRow : DataRow
	{
		private spSalesInvoiceRestaurantDataTable tablespSalesInvoiceRestaurant;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string Mode
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespSalesInvoiceRestaurant.ModeColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Mode' in table 'spSalesInvoiceRestaurant' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceRestaurant.ModeColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string sale_id
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespSalesInvoiceRestaurant.sale_idColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'sale_id' in table 'spSalesInvoiceRestaurant' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceRestaurant.sale_idColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal shop_id
		{
			get
			{
				return Conversions.ToDecimal(this[tablespSalesInvoiceRestaurant.shop_idColumn]);
			}
			set
			{
				this[tablespSalesInvoiceRestaurant.shop_idColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string vat_type
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespSalesInvoiceRestaurant.vat_typeColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'vat_type' in table 'spSalesInvoiceRestaurant' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceRestaurant.vat_typeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal unit_price
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablespSalesInvoiceRestaurant.unit_priceColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'unit_price' in table 'spSalesInvoiceRestaurant' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceRestaurant.unit_priceColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal pro_weight
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablespSalesInvoiceRestaurant.pro_weightColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'pro_weight' in table 'spSalesInvoiceRestaurant' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceRestaurant.pro_weightColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string Unit_Measure
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespSalesInvoiceRestaurant.Unit_MeasureColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Unit_Measure' in table 'spSalesInvoiceRestaurant' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceRestaurant.Unit_MeasureColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal GT_amount
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablespSalesInvoiceRestaurant.GT_amountColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'GT_amount' in table 'spSalesInvoiceRestaurant' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceRestaurant.GT_amountColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public decimal Mark_Discount
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablespSalesInvoiceRestaurant.Mark_DiscountColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Mark_Discount' in table 'spSalesInvoiceRestaurant' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceRestaurant.Mark_DiscountColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal NT_amount
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablespSalesInvoiceRestaurant.NT_amountColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'NT_amount' in table 'spSalesInvoiceRestaurant' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceRestaurant.NT_amountColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public decimal adjustment_amount
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablespSalesInvoiceRestaurant.adjustment_amountColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'adjustment_amount' in table 'spSalesInvoiceRestaurant' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceRestaurant.adjustment_amountColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DateTime sale_date
		{
			get
			{
				try
				{
					return Conversions.ToDate(this[tablespSalesInvoiceRestaurant.sale_dateColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'sale_date' in table 'spSalesInvoiceRestaurant' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceRestaurant.sale_dateColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string item_name
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespSalesInvoiceRestaurant.item_nameColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'item_name' in table 'spSalesInvoiceRestaurant' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceRestaurant.item_nameColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string Product_code
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespSalesInvoiceRestaurant.Product_codeColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Product_code' in table 'spSalesInvoiceRestaurant' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceRestaurant.Product_codeColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string Duplicate_Invoice
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespSalesInvoiceRestaurant.Duplicate_InvoiceColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Duplicate Invoice' in table 'spSalesInvoiceRestaurant' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceRestaurant.Duplicate_InvoiceColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public decimal Unit_Price1
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablespSalesInvoiceRestaurant.Unit_Price1Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Unit_Price1' in table 'spSalesInvoiceRestaurant' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceRestaurant.Unit_Price1Column] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal qty
		{
			get
			{
				return Conversions.ToDecimal(this[tablespSalesInvoiceRestaurant.qtyColumn]);
			}
			set
			{
				this[tablespSalesInvoiceRestaurant.qtyColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public decimal product_discount_amount
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablespSalesInvoiceRestaurant.product_discount_amountColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'product_discount_amount' in table 'spSalesInvoiceRestaurant' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceRestaurant.product_discount_amountColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public decimal mem_discount_amount
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablespSalesInvoiceRestaurant.mem_discount_amountColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'mem_discount_amount' in table 'spSalesInvoiceRestaurant' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceRestaurant.mem_discount_amountColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string pos_code
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespSalesInvoiceRestaurant.pos_codeColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'pos_code' in table 'spSalesInvoiceRestaurant' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceRestaurant.pos_codeColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string Address
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespSalesInvoiceRestaurant.AddressColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Address' in table 'spSalesInvoiceRestaurant' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceRestaurant.AddressColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string phone1
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespSalesInvoiceRestaurant.phone1Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'phone1' in table 'spSalesInvoiceRestaurant' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceRestaurant.phone1Column] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string member_no
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespSalesInvoiceRestaurant.member_noColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'member_no' in table 'spSalesInvoiceRestaurant' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceRestaurant.member_noColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string member_name
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespSalesInvoiceRestaurant.member_nameColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'member_name' in table 'spSalesInvoiceRestaurant' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceRestaurant.member_nameColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string Cust_Address
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespSalesInvoiceRestaurant.Cust_AddressColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Cust_Address' in table 'spSalesInvoiceRestaurant' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceRestaurant.Cust_AddressColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string Phone_off
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespSalesInvoiceRestaurant.Phone_offColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Phone_off' in table 'spSalesInvoiceRestaurant' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceRestaurant.Phone_offColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string Invoice_Caption
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespSalesInvoiceRestaurant.Invoice_CaptionColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Invoice_Caption' in table 'spSalesInvoiceRestaurant' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceRestaurant.Invoice_CaptionColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string Invoice_Company_Name
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespSalesInvoiceRestaurant.Invoice_Company_NameColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Invoice_Company_Name' in table 'spSalesInvoiceRestaurant' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceRestaurant.Invoice_Company_NameColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string Invoice_Product_Name
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespSalesInvoiceRestaurant.Invoice_Product_NameColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Invoice_Product_Name' in table 'spSalesInvoiceRestaurant' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceRestaurant.Invoice_Product_NameColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string Print_Inv_No
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespSalesInvoiceRestaurant.Print_Inv_NoColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Print_Inv_No' in table 'spSalesInvoiceRestaurant' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceRestaurant.Print_Inv_NoColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string Footer_1
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespSalesInvoiceRestaurant.Footer_1Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Footer_1' in table 'spSalesInvoiceRestaurant' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceRestaurant.Footer_1Column] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string Footer_2
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespSalesInvoiceRestaurant.Footer_2Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Footer_2' in table 'spSalesInvoiceRestaurant' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceRestaurant.Footer_2Column] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string MOP
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespSalesInvoiceRestaurant.MOPColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'MOP' in table 'spSalesInvoiceRestaurant' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceRestaurant.MOPColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string STN_no
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespSalesInvoiceRestaurant.STN_noColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'STN_no' in table 'spSalesInvoiceRestaurant' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceRestaurant.STN_noColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string NTN_no
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespSalesInvoiceRestaurant.NTN_noColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'NTN_no' in table 'spSalesInvoiceRestaurant' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceRestaurant.NTN_noColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool Print_STN
		{
			get
			{
				try
				{
					return Conversions.ToBoolean(this[tablespSalesInvoiceRestaurant.Print_STNColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Print_STN' in table 'spSalesInvoiceRestaurant' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceRestaurant.Print_STNColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool print_NTN
		{
			get
			{
				try
				{
					return Conversions.ToBoolean(this[tablespSalesInvoiceRestaurant.print_NTNColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'print_NTN' in table 'spSalesInvoiceRestaurant' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceRestaurant.print_NTNColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string SalePerson
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespSalesInvoiceRestaurant.SalePersonColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'SalePerson' in table 'spSalesInvoiceRestaurant' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceRestaurant.SalePersonColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string cust_cash
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespSalesInvoiceRestaurant.cust_cashColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'cust_cash' in table 'spSalesInvoiceRestaurant' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceRestaurant.cust_cashColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string cust_bal
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespSalesInvoiceRestaurant.cust_balColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'cust_bal' in table 'spSalesInvoiceRestaurant' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceRestaurant.cust_balColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string Comments
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespSalesInvoiceRestaurant.CommentsColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Comments' in table 'spSalesInvoiceRestaurant' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceRestaurant.CommentsColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string Cust_name
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespSalesInvoiceRestaurant.Cust_nameColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Cust_name' in table 'spSalesInvoiceRestaurant' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceRestaurant.Cust_nameColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string Technicaldetails
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespSalesInvoiceRestaurant.TechnicaldetailsColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Technicaldetails' in table 'spSalesInvoiceRestaurant' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceRestaurant.TechnicaldetailsColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string Designer
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespSalesInvoiceRestaurant.DesignerColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Designer' in table 'spSalesInvoiceRestaurant' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceRestaurant.DesignerColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string Print_Invoice_Header
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespSalesInvoiceRestaurant.Print_Invoice_HeaderColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Print_Invoice_Header' in table 'spSalesInvoiceRestaurant' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceRestaurant.Print_Invoice_HeaderColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string Print_Product_Code
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespSalesInvoiceRestaurant.Print_Product_CodeColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Print_Product_Code' in table 'spSalesInvoiceRestaurant' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceRestaurant.Print_Product_CodeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string Round_Factor
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespSalesInvoiceRestaurant.Round_FactorColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Round_Factor' in table 'spSalesInvoiceRestaurant' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceRestaurant.Round_FactorColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string Enable_Decimal
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespSalesInvoiceRestaurant.Enable_DecimalColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Enable_Decimal' in table 'spSalesInvoiceRestaurant' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceRestaurant.Enable_DecimalColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string ShowInvoiceLogo
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespSalesInvoiceRestaurant.ShowInvoiceLogoColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'ShowInvoiceLogo' in table 'spSalesInvoiceRestaurant' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceRestaurant.ShowInvoiceLogoColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public decimal pro_vat
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablespSalesInvoiceRestaurant.pro_vatColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'pro_vat' in table 'spSalesInvoiceRestaurant' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceRestaurant.pro_vatColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string Amount_rounding
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespSalesInvoiceRestaurant.Amount_roundingColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Amount_rounding' in table 'spSalesInvoiceRestaurant' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceRestaurant.Amount_roundingColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string Batch_No
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespSalesInvoiceRestaurant.Batch_NoColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Batch_No' in table 'spSalesInvoiceRestaurant' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceRestaurant.Batch_NoColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal additional_tax
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablespSalesInvoiceRestaurant.additional_taxColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'additional_tax' in table 'spSalesInvoiceRestaurant' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceRestaurant.additional_taxColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal additional_tax_percent
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablespSalesInvoiceRestaurant.additional_tax_percentColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'additional_tax_percent' in table 'spSalesInvoiceRestaurant' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceRestaurant.additional_tax_percentColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal TotalForVatOnly
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablespSalesInvoiceRestaurant.TotalForVatOnlyColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'TotalForVatOnly' in table 'spSalesInvoiceRestaurant' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceRestaurant.TotalForVatOnlyColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string EmployeeRegNo
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespSalesInvoiceRestaurant.EmployeeRegNoColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'EmployeeRegNo' in table 'spSalesInvoiceRestaurant' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceRestaurant.EmployeeRegNoColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string EmployeeName
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespSalesInvoiceRestaurant.EmployeeNameColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'EmployeeName' in table 'spSalesInvoiceRestaurant' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceRestaurant.EmployeeNameColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string DepartmentName
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespSalesInvoiceRestaurant.DepartmentNameColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'DepartmentName' in table 'spSalesInvoiceRestaurant' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceRestaurant.DepartmentNameColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string CustomerReceipt
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespSalesInvoiceRestaurant.CustomerReceiptColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'CustomerReceipt' in table 'spSalesInvoiceRestaurant' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceRestaurant.CustomerReceiptColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string CustomerPrevBalance
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespSalesInvoiceRestaurant.CustomerPrevBalanceColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'CustomerPrevBalance' in table 'spSalesInvoiceRestaurant' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceRestaurant.CustomerPrevBalanceColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string tablename
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespSalesInvoiceRestaurant.tablenameColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'tablename' in table 'spSalesInvoiceRestaurant' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceRestaurant.tablenameColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string GroupName
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespSalesInvoiceRestaurant.GroupNameColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'GroupName' in table 'spSalesInvoiceRestaurant' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceRestaurant.GroupNameColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		internal spSalesInvoiceRestaurantRow(DataRowBuilder rb)
			: base(rb)
		{
			tablespSalesInvoiceRestaurant = (spSalesInvoiceRestaurantDataTable)Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsModeNull()
		{
			return IsNull(tablespSalesInvoiceRestaurant.ModeColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetModeNull()
		{
			this[tablespSalesInvoiceRestaurant.ModeColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool Issale_idNull()
		{
			return IsNull(tablespSalesInvoiceRestaurant.sale_idColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void Setsale_idNull()
		{
			this[tablespSalesInvoiceRestaurant.sale_idColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool Isvat_typeNull()
		{
			return IsNull(tablespSalesInvoiceRestaurant.vat_typeColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void Setvat_typeNull()
		{
			this[tablespSalesInvoiceRestaurant.vat_typeColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool Isunit_priceNull()
		{
			return IsNull(tablespSalesInvoiceRestaurant.unit_priceColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void Setunit_priceNull()
		{
			this[tablespSalesInvoiceRestaurant.unit_priceColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool Ispro_weightNull()
		{
			return IsNull(tablespSalesInvoiceRestaurant.pro_weightColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void Setpro_weightNull()
		{
			this[tablespSalesInvoiceRestaurant.pro_weightColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsUnit_MeasureNull()
		{
			return IsNull(tablespSalesInvoiceRestaurant.Unit_MeasureColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetUnit_MeasureNull()
		{
			this[tablespSalesInvoiceRestaurant.Unit_MeasureColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsGT_amountNull()
		{
			return IsNull(tablespSalesInvoiceRestaurant.GT_amountColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetGT_amountNull()
		{
			this[tablespSalesInvoiceRestaurant.GT_amountColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMark_DiscountNull()
		{
			return IsNull(tablespSalesInvoiceRestaurant.Mark_DiscountColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMark_DiscountNull()
		{
			this[tablespSalesInvoiceRestaurant.Mark_DiscountColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsNT_amountNull()
		{
			return IsNull(tablespSalesInvoiceRestaurant.NT_amountColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetNT_amountNull()
		{
			this[tablespSalesInvoiceRestaurant.NT_amountColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool Isadjustment_amountNull()
		{
			return IsNull(tablespSalesInvoiceRestaurant.adjustment_amountColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void Setadjustment_amountNull()
		{
			this[tablespSalesInvoiceRestaurant.adjustment_amountColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool Issale_dateNull()
		{
			return IsNull(tablespSalesInvoiceRestaurant.sale_dateColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void Setsale_dateNull()
		{
			this[tablespSalesInvoiceRestaurant.sale_dateColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool Isitem_nameNull()
		{
			return IsNull(tablespSalesInvoiceRestaurant.item_nameColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void Setitem_nameNull()
		{
			this[tablespSalesInvoiceRestaurant.item_nameColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsProduct_codeNull()
		{
			return IsNull(tablespSalesInvoiceRestaurant.Product_codeColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetProduct_codeNull()
		{
			this[tablespSalesInvoiceRestaurant.Product_codeColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsDuplicate_InvoiceNull()
		{
			return IsNull(tablespSalesInvoiceRestaurant.Duplicate_InvoiceColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetDuplicate_InvoiceNull()
		{
			this[tablespSalesInvoiceRestaurant.Duplicate_InvoiceColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsUnit_Price1Null()
		{
			return IsNull(tablespSalesInvoiceRestaurant.Unit_Price1Column);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetUnit_Price1Null()
		{
			this[tablespSalesInvoiceRestaurant.Unit_Price1Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool Isproduct_discount_amountNull()
		{
			return IsNull(tablespSalesInvoiceRestaurant.product_discount_amountColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void Setproduct_discount_amountNull()
		{
			this[tablespSalesInvoiceRestaurant.product_discount_amountColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool Ismem_discount_amountNull()
		{
			return IsNull(tablespSalesInvoiceRestaurant.mem_discount_amountColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void Setmem_discount_amountNull()
		{
			this[tablespSalesInvoiceRestaurant.mem_discount_amountColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool Ispos_codeNull()
		{
			return IsNull(tablespSalesInvoiceRestaurant.pos_codeColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void Setpos_codeNull()
		{
			this[tablespSalesInvoiceRestaurant.pos_codeColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsAddressNull()
		{
			return IsNull(tablespSalesInvoiceRestaurant.AddressColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetAddressNull()
		{
			this[tablespSalesInvoiceRestaurant.AddressColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool Isphone1Null()
		{
			return IsNull(tablespSalesInvoiceRestaurant.phone1Column);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void Setphone1Null()
		{
			this[tablespSalesInvoiceRestaurant.phone1Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool Ismember_noNull()
		{
			return IsNull(tablespSalesInvoiceRestaurant.member_noColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void Setmember_noNull()
		{
			this[tablespSalesInvoiceRestaurant.member_noColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool Ismember_nameNull()
		{
			return IsNull(tablespSalesInvoiceRestaurant.member_nameColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void Setmember_nameNull()
		{
			this[tablespSalesInvoiceRestaurant.member_nameColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCust_AddressNull()
		{
			return IsNull(tablespSalesInvoiceRestaurant.Cust_AddressColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetCust_AddressNull()
		{
			this[tablespSalesInvoiceRestaurant.Cust_AddressColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsPhone_offNull()
		{
			return IsNull(tablespSalesInvoiceRestaurant.Phone_offColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPhone_offNull()
		{
			this[tablespSalesInvoiceRestaurant.Phone_offColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsInvoice_CaptionNull()
		{
			return IsNull(tablespSalesInvoiceRestaurant.Invoice_CaptionColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetInvoice_CaptionNull()
		{
			this[tablespSalesInvoiceRestaurant.Invoice_CaptionColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsInvoice_Company_NameNull()
		{
			return IsNull(tablespSalesInvoiceRestaurant.Invoice_Company_NameColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetInvoice_Company_NameNull()
		{
			this[tablespSalesInvoiceRestaurant.Invoice_Company_NameColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsInvoice_Product_NameNull()
		{
			return IsNull(tablespSalesInvoiceRestaurant.Invoice_Product_NameColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetInvoice_Product_NameNull()
		{
			this[tablespSalesInvoiceRestaurant.Invoice_Product_NameColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPrint_Inv_NoNull()
		{
			return IsNull(tablespSalesInvoiceRestaurant.Print_Inv_NoColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPrint_Inv_NoNull()
		{
			this[tablespSalesInvoiceRestaurant.Print_Inv_NoColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsFooter_1Null()
		{
			return IsNull(tablespSalesInvoiceRestaurant.Footer_1Column);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetFooter_1Null()
		{
			this[tablespSalesInvoiceRestaurant.Footer_1Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsFooter_2Null()
		{
			return IsNull(tablespSalesInvoiceRestaurant.Footer_2Column);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetFooter_2Null()
		{
			this[tablespSalesInvoiceRestaurant.Footer_2Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsMOPNull()
		{
			return IsNull(tablespSalesInvoiceRestaurant.MOPColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMOPNull()
		{
			this[tablespSalesInvoiceRestaurant.MOPColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsSTN_noNull()
		{
			return IsNull(tablespSalesInvoiceRestaurant.STN_noColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetSTN_noNull()
		{
			this[tablespSalesInvoiceRestaurant.STN_noColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsNTN_noNull()
		{
			return IsNull(tablespSalesInvoiceRestaurant.NTN_noColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetNTN_noNull()
		{
			this[tablespSalesInvoiceRestaurant.NTN_noColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsPrint_STNNull()
		{
			return IsNull(tablespSalesInvoiceRestaurant.Print_STNColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetPrint_STNNull()
		{
			this[tablespSalesInvoiceRestaurant.Print_STNColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool Isprint_NTNNull()
		{
			return IsNull(tablespSalesInvoiceRestaurant.print_NTNColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void Setprint_NTNNull()
		{
			this[tablespSalesInvoiceRestaurant.print_NTNColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsSalePersonNull()
		{
			return IsNull(tablespSalesInvoiceRestaurant.SalePersonColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetSalePersonNull()
		{
			this[tablespSalesInvoiceRestaurant.SalePersonColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool Iscust_cashNull()
		{
			return IsNull(tablespSalesInvoiceRestaurant.cust_cashColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void Setcust_cashNull()
		{
			this[tablespSalesInvoiceRestaurant.cust_cashColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool Iscust_balNull()
		{
			return IsNull(tablespSalesInvoiceRestaurant.cust_balColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void Setcust_balNull()
		{
			this[tablespSalesInvoiceRestaurant.cust_balColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCommentsNull()
		{
			return IsNull(tablespSalesInvoiceRestaurant.CommentsColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetCommentsNull()
		{
			this[tablespSalesInvoiceRestaurant.CommentsColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCust_nameNull()
		{
			return IsNull(tablespSalesInvoiceRestaurant.Cust_nameColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetCust_nameNull()
		{
			this[tablespSalesInvoiceRestaurant.Cust_nameColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTechnicaldetailsNull()
		{
			return IsNull(tablespSalesInvoiceRestaurant.TechnicaldetailsColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTechnicaldetailsNull()
		{
			this[tablespSalesInvoiceRestaurant.TechnicaldetailsColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsDesignerNull()
		{
			return IsNull(tablespSalesInvoiceRestaurant.DesignerColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetDesignerNull()
		{
			this[tablespSalesInvoiceRestaurant.DesignerColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPrint_Invoice_HeaderNull()
		{
			return IsNull(tablespSalesInvoiceRestaurant.Print_Invoice_HeaderColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetPrint_Invoice_HeaderNull()
		{
			this[tablespSalesInvoiceRestaurant.Print_Invoice_HeaderColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPrint_Product_CodeNull()
		{
			return IsNull(tablespSalesInvoiceRestaurant.Print_Product_CodeColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetPrint_Product_CodeNull()
		{
			this[tablespSalesInvoiceRestaurant.Print_Product_CodeColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsRound_FactorNull()
		{
			return IsNull(tablespSalesInvoiceRestaurant.Round_FactorColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRound_FactorNull()
		{
			this[tablespSalesInvoiceRestaurant.Round_FactorColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsEnable_DecimalNull()
		{
			return IsNull(tablespSalesInvoiceRestaurant.Enable_DecimalColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetEnable_DecimalNull()
		{
			this[tablespSalesInvoiceRestaurant.Enable_DecimalColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsShowInvoiceLogoNull()
		{
			return IsNull(tablespSalesInvoiceRestaurant.ShowInvoiceLogoColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetShowInvoiceLogoNull()
		{
			this[tablespSalesInvoiceRestaurant.ShowInvoiceLogoColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool Ispro_vatNull()
		{
			return IsNull(tablespSalesInvoiceRestaurant.pro_vatColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void Setpro_vatNull()
		{
			this[tablespSalesInvoiceRestaurant.pro_vatColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsAmount_roundingNull()
		{
			return IsNull(tablespSalesInvoiceRestaurant.Amount_roundingColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetAmount_roundingNull()
		{
			this[tablespSalesInvoiceRestaurant.Amount_roundingColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsBatch_NoNull()
		{
			return IsNull(tablespSalesInvoiceRestaurant.Batch_NoColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetBatch_NoNull()
		{
			this[tablespSalesInvoiceRestaurant.Batch_NoColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool Isadditional_taxNull()
		{
			return IsNull(tablespSalesInvoiceRestaurant.additional_taxColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void Setadditional_taxNull()
		{
			this[tablespSalesInvoiceRestaurant.additional_taxColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool Isadditional_tax_percentNull()
		{
			return IsNull(tablespSalesInvoiceRestaurant.additional_tax_percentColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void Setadditional_tax_percentNull()
		{
			this[tablespSalesInvoiceRestaurant.additional_tax_percentColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsTotalForVatOnlyNull()
		{
			return IsNull(tablespSalesInvoiceRestaurant.TotalForVatOnlyColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTotalForVatOnlyNull()
		{
			this[tablespSalesInvoiceRestaurant.TotalForVatOnlyColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsEmployeeRegNoNull()
		{
			return IsNull(tablespSalesInvoiceRestaurant.EmployeeRegNoColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetEmployeeRegNoNull()
		{
			this[tablespSalesInvoiceRestaurant.EmployeeRegNoColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsEmployeeNameNull()
		{
			return IsNull(tablespSalesInvoiceRestaurant.EmployeeNameColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetEmployeeNameNull()
		{
			this[tablespSalesInvoiceRestaurant.EmployeeNameColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsDepartmentNameNull()
		{
			return IsNull(tablespSalesInvoiceRestaurant.DepartmentNameColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetDepartmentNameNull()
		{
			this[tablespSalesInvoiceRestaurant.DepartmentNameColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCustomerReceiptNull()
		{
			return IsNull(tablespSalesInvoiceRestaurant.CustomerReceiptColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetCustomerReceiptNull()
		{
			this[tablespSalesInvoiceRestaurant.CustomerReceiptColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCustomerPrevBalanceNull()
		{
			return IsNull(tablespSalesInvoiceRestaurant.CustomerPrevBalanceColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetCustomerPrevBalanceNull()
		{
			this[tablespSalesInvoiceRestaurant.CustomerPrevBalanceColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IstablenameNull()
		{
			return IsNull(tablespSalesInvoiceRestaurant.tablenameColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SettablenameNull()
		{
			this[tablespSalesInvoiceRestaurant.tablenameColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsGroupNameNull()
		{
			return IsNull(tablespSalesInvoiceRestaurant.GroupNameColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetGroupNameNull()
		{
			this[tablespSalesInvoiceRestaurant.GroupNameColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}
	}

	/// <summary>
	/// Represents strongly named DataRow class.
	/// </summary>
	public class sp_PrdItemKitchenWiseRow : DataRow
	{
		private sp_PrdItemKitchenWiseDataTable tablesp_PrdItemKitchenWise;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string KitchenName
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablesp_PrdItemKitchenWise.KitchenNameColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'KitchenName' in table 'sp_PrdItemKitchenWise' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablesp_PrdItemKitchenWise.KitchenNameColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public decimal qty
		{
			get
			{
				return Conversions.ToDecimal(this[tablesp_PrdItemKitchenWise.qtyColumn]);
			}
			set
			{
				this[tablesp_PrdItemKitchenWise.qtyColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string item_name
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablesp_PrdItemKitchenWise.item_nameColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'item_name' in table 'sp_PrdItemKitchenWise' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablesp_PrdItemKitchenWise.item_nameColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string pos_code
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablesp_PrdItemKitchenWise.pos_codeColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'pos_code' in table 'sp_PrdItemKitchenWise' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablesp_PrdItemKitchenWise.pos_codeColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DateTime sale_date
		{
			get
			{
				try
				{
					return Conversions.ToDate(this[tablesp_PrdItemKitchenWise.sale_dateColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'sale_date' in table 'sp_PrdItemKitchenWise' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablesp_PrdItemKitchenWise.sale_dateColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string waiter
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablesp_PrdItemKitchenWise.waiterColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'waiter' in table 'sp_PrdItemKitchenWise' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablesp_PrdItemKitchenWise.waiterColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string TableName
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablesp_PrdItemKitchenWise.TableNameColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'TableName' in table 'sp_PrdItemKitchenWise' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablesp_PrdItemKitchenWise.TableNameColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string GroupName
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablesp_PrdItemKitchenWise.GroupNameColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'GroupName' in table 'sp_PrdItemKitchenWise' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablesp_PrdItemKitchenWise.GroupNameColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		internal sp_PrdItemKitchenWiseRow(DataRowBuilder rb)
			: base(rb)
		{
			tablesp_PrdItemKitchenWise = (sp_PrdItemKitchenWiseDataTable)Table;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsKitchenNameNull()
		{
			return IsNull(tablesp_PrdItemKitchenWise.KitchenNameColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetKitchenNameNull()
		{
			this[tablesp_PrdItemKitchenWise.KitchenNameColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool Isitem_nameNull()
		{
			return IsNull(tablesp_PrdItemKitchenWise.item_nameColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void Setitem_nameNull()
		{
			this[tablesp_PrdItemKitchenWise.item_nameColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool Ispos_codeNull()
		{
			return IsNull(tablesp_PrdItemKitchenWise.pos_codeColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void Setpos_codeNull()
		{
			this[tablesp_PrdItemKitchenWise.pos_codeColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool Issale_dateNull()
		{
			return IsNull(tablesp_PrdItemKitchenWise.sale_dateColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void Setsale_dateNull()
		{
			this[tablesp_PrdItemKitchenWise.sale_dateColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IswaiterNull()
		{
			return IsNull(tablesp_PrdItemKitchenWise.waiterColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetwaiterNull()
		{
			this[tablesp_PrdItemKitchenWise.waiterColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTableNameNull()
		{
			return IsNull(tablesp_PrdItemKitchenWise.TableNameColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTableNameNull()
		{
			this[tablesp_PrdItemKitchenWise.TableNameColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsGroupNameNull()
		{
			return IsNull(tablesp_PrdItemKitchenWise.GroupNameColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetGroupNameNull()
		{
			this[tablesp_PrdItemKitchenWise.GroupNameColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}
	}

	public class spSalesInvoiceNewRow : DataRow
	{
		private spSalesInvoiceNewDataTable tablespSalesInvoiceNew;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Mode
		{
			get
			{
				try
				{
					return Conversions.ToInteger(this[tablespSalesInvoiceNew.ModeColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Mode' in table 'spSalesInvoiceNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceNew.ModeColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string sale_id
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespSalesInvoiceNew.sale_idColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'sale_id' in table 'spSalesInvoiceNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceNew.sale_idColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal shop_id
		{
			get
			{
				return Conversions.ToDecimal(this[tablespSalesInvoiceNew.shop_idColumn]);
			}
			set
			{
				this[tablespSalesInvoiceNew.shop_idColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string vat_type
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespSalesInvoiceNew.vat_typeColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'vat_type' in table 'spSalesInvoiceNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceNew.vat_typeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal Taged_Price
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablespSalesInvoiceNew.Taged_PriceColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Taged_Price' in table 'spSalesInvoiceNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceNew.Taged_PriceColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal pro_weight
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablespSalesInvoiceNew.pro_weightColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'pro_weight' in table 'spSalesInvoiceNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceNew.pro_weightColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string Unit_Measure
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespSalesInvoiceNew.Unit_MeasureColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Unit_Measure' in table 'spSalesInvoiceNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceNew.Unit_MeasureColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public decimal GT_amount
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablespSalesInvoiceNew.GT_amountColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'GT_amount' in table 'spSalesInvoiceNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceNew.GT_amountColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal Mark_Discount
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablespSalesInvoiceNew.Mark_DiscountColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Mark_Discount' in table 'spSalesInvoiceNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceNew.Mark_DiscountColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal NT_amount
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablespSalesInvoiceNew.NT_amountColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'NT_amount' in table 'spSalesInvoiceNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceNew.NT_amountColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal adjustment_amount
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablespSalesInvoiceNew.adjustment_amountColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'adjustment_amount' in table 'spSalesInvoiceNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceNew.adjustment_amountColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DateTime sale_date
		{
			get
			{
				try
				{
					return Conversions.ToDate(this[tablespSalesInvoiceNew.sale_dateColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'sale_date' in table 'spSalesInvoiceNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceNew.sale_dateColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string item_name
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespSalesInvoiceNew.item_nameColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'item_name' in table 'spSalesInvoiceNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceNew.item_nameColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string Product_code
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespSalesInvoiceNew.Product_codeColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Product_code' in table 'spSalesInvoiceNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceNew.Product_codeColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string Duplicate_Invoice
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespSalesInvoiceNew.Duplicate_InvoiceColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Duplicate Invoice' in table 'spSalesInvoiceNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceNew.Duplicate_InvoiceColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public decimal Unit_price
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablespSalesInvoiceNew.Unit_priceColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Unit_price' in table 'spSalesInvoiceNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceNew.Unit_priceColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public decimal qty
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablespSalesInvoiceNew.qtyColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'qty' in table 'spSalesInvoiceNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceNew.qtyColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public decimal product_discount_amount
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablespSalesInvoiceNew.product_discount_amountColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'product_discount_amount' in table 'spSalesInvoiceNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceNew.product_discount_amountColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal mem_discount_amount
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablespSalesInvoiceNew.mem_discount_amountColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'mem_discount_amount' in table 'spSalesInvoiceNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceNew.mem_discount_amountColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string pos_code
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespSalesInvoiceNew.pos_codeColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'pos_code' in table 'spSalesInvoiceNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceNew.pos_codeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string Address
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespSalesInvoiceNew.AddressColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Address' in table 'spSalesInvoiceNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceNew.AddressColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string phone1
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespSalesInvoiceNew.phone1Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'phone1' in table 'spSalesInvoiceNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceNew.phone1Column] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string member_no
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespSalesInvoiceNew.member_noColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'member_no' in table 'spSalesInvoiceNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceNew.member_noColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string member_name
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespSalesInvoiceNew.member_nameColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'member_name' in table 'spSalesInvoiceNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceNew.member_nameColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string Cust_Address
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespSalesInvoiceNew.Cust_AddressColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Cust_Address' in table 'spSalesInvoiceNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceNew.Cust_AddressColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string Phone_off
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespSalesInvoiceNew.Phone_offColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Phone_off' in table 'spSalesInvoiceNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceNew.Phone_offColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string Invoice_Caption
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespSalesInvoiceNew.Invoice_CaptionColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Invoice_Caption' in table 'spSalesInvoiceNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceNew.Invoice_CaptionColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string Invoice_Company_Name
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespSalesInvoiceNew.Invoice_Company_NameColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Invoice_Company_Name' in table 'spSalesInvoiceNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceNew.Invoice_Company_NameColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string Invoice_Product_Name
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespSalesInvoiceNew.Invoice_Product_NameColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Invoice_Product_Name' in table 'spSalesInvoiceNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceNew.Invoice_Product_NameColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string Print_Inv_No
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespSalesInvoiceNew.Print_Inv_NoColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Print_Inv_No' in table 'spSalesInvoiceNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceNew.Print_Inv_NoColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string Footer_1
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespSalesInvoiceNew.Footer_1Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Footer_1' in table 'spSalesInvoiceNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceNew.Footer_1Column] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string Footer_2
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespSalesInvoiceNew.Footer_2Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Footer_2' in table 'spSalesInvoiceNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceNew.Footer_2Column] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string MOP
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespSalesInvoiceNew.MOPColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'MOP' in table 'spSalesInvoiceNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceNew.MOPColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string STN_no
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespSalesInvoiceNew.STN_noColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'STN_no' in table 'spSalesInvoiceNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceNew.STN_noColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string NTN_no
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespSalesInvoiceNew.NTN_noColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'NTN_no' in table 'spSalesInvoiceNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceNew.NTN_noColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool Print_STN
		{
			get
			{
				try
				{
					return Conversions.ToBoolean(this[tablespSalesInvoiceNew.Print_STNColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Print_STN' in table 'spSalesInvoiceNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceNew.Print_STNColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool print_NTN
		{
			get
			{
				try
				{
					return Conversions.ToBoolean(this[tablespSalesInvoiceNew.print_NTNColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'print_NTN' in table 'spSalesInvoiceNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceNew.print_NTNColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string SalePerson
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespSalesInvoiceNew.SalePersonColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'SalePerson' in table 'spSalesInvoiceNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceNew.SalePersonColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal cust_cash
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablespSalesInvoiceNew.cust_cashColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'cust_cash' in table 'spSalesInvoiceNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceNew.cust_cashColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal cust_bal
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablespSalesInvoiceNew.cust_balColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'cust_bal' in table 'spSalesInvoiceNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceNew.cust_balColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string Comments
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespSalesInvoiceNew.CommentsColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Comments' in table 'spSalesInvoiceNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceNew.CommentsColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string Cust_name
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespSalesInvoiceNew.Cust_nameColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Cust_name' in table 'spSalesInvoiceNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceNew.Cust_nameColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string Technicaldetails
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespSalesInvoiceNew.TechnicaldetailsColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Technicaldetails' in table 'spSalesInvoiceNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceNew.TechnicaldetailsColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string Designer
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespSalesInvoiceNew.DesignerColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Designer' in table 'spSalesInvoiceNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceNew.DesignerColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string Print_Invoice_Header
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespSalesInvoiceNew.Print_Invoice_HeaderColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Print_Invoice_Header' in table 'spSalesInvoiceNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceNew.Print_Invoice_HeaderColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string Print_Product_Code
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespSalesInvoiceNew.Print_Product_CodeColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Print_Product_Code' in table 'spSalesInvoiceNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceNew.Print_Product_CodeColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string Round_Factor
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespSalesInvoiceNew.Round_FactorColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Round_Factor' in table 'spSalesInvoiceNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceNew.Round_FactorColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string Enable_Decimal
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespSalesInvoiceNew.Enable_DecimalColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Enable_Decimal' in table 'spSalesInvoiceNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceNew.Enable_DecimalColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string ShowInvoiceLogo
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespSalesInvoiceNew.ShowInvoiceLogoColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'ShowInvoiceLogo' in table 'spSalesInvoiceNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceNew.ShowInvoiceLogoColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal pro_vat
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablespSalesInvoiceNew.pro_vatColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'pro_vat' in table 'spSalesInvoiceNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceNew.pro_vatColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string Amount_rounding
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespSalesInvoiceNew.Amount_roundingColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Amount_rounding' in table 'spSalesInvoiceNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceNew.Amount_roundingColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string Batch_No
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespSalesInvoiceNew.Batch_NoColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Batch_No' in table 'spSalesInvoiceNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceNew.Batch_NoColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal additional_tax
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablespSalesInvoiceNew.additional_taxColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'additional_tax' in table 'spSalesInvoiceNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceNew.additional_taxColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal additional_tax_percent
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablespSalesInvoiceNew.additional_tax_percentColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'additional_tax_percent' in table 'spSalesInvoiceNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceNew.additional_tax_percentColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public decimal TotalForVatOnly
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablespSalesInvoiceNew.TotalForVatOnlyColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'TotalForVatOnly' in table 'spSalesInvoiceNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceNew.TotalForVatOnlyColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string EmployeeRegNo
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespSalesInvoiceNew.EmployeeRegNoColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'EmployeeRegNo' in table 'spSalesInvoiceNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceNew.EmployeeRegNoColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string EmployeeName
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespSalesInvoiceNew.EmployeeNameColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'EmployeeName' in table 'spSalesInvoiceNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceNew.EmployeeNameColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string DepartmentName
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespSalesInvoiceNew.DepartmentNameColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'DepartmentName' in table 'spSalesInvoiceNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceNew.DepartmentNameColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public decimal CustomerReceipt
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablespSalesInvoiceNew.CustomerReceiptColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'CustomerReceipt' in table 'spSalesInvoiceNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceNew.CustomerReceiptColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal CustomerPrevBalance
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablespSalesInvoiceNew.CustomerPrevBalanceColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'CustomerPrevBalance' in table 'spSalesInvoiceNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceNew.CustomerPrevBalanceColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string tablename
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespSalesInvoiceNew.tablenameColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'tablename' in table 'spSalesInvoiceNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceNew.tablenameColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string GroupName
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespSalesInvoiceNew.GroupNameColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'GroupName' in table 'spSalesInvoiceNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceNew.GroupNameColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string phone_mobile
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespSalesInvoiceNew.phone_mobileColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'phone_mobile' in table 'spSalesInvoiceNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceNew.phone_mobileColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string SizeCode
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespSalesInvoiceNew.SizeCodeColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'SizeCode' in table 'spSalesInvoiceNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceNew.SizeCodeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string Sub_Category
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespSalesInvoiceNew.Sub_CategoryColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Sub_Category' in table 'spSalesInvoiceNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceNew.Sub_CategoryColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string vatfactor
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespSalesInvoiceNew.vatfactorColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'vatfactor' in table 'spSalesInvoiceNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceNew.vatfactorColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string Gift_Card_Amt
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespSalesInvoiceNew.Gift_Card_AmtColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Gift_Card_Amt' in table 'spSalesInvoiceNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespSalesInvoiceNew.Gift_Card_AmtColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal spSalesInvoiceNewRow(DataRowBuilder rb)
			: base(rb)
		{
			tablespSalesInvoiceNew = (spSalesInvoiceNewDataTable)Table;
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsModeNull()
		{
			return IsNull(tablespSalesInvoiceNew.ModeColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetModeNull()
		{
			this[tablespSalesInvoiceNew.ModeColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool Issale_idNull()
		{
			return IsNull(tablespSalesInvoiceNew.sale_idColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void Setsale_idNull()
		{
			this[tablespSalesInvoiceNew.sale_idColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool Isvat_typeNull()
		{
			return IsNull(tablespSalesInvoiceNew.vat_typeColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void Setvat_typeNull()
		{
			this[tablespSalesInvoiceNew.vat_typeColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsTaged_PriceNull()
		{
			return IsNull(tablespSalesInvoiceNew.Taged_PriceColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTaged_PriceNull()
		{
			this[tablespSalesInvoiceNew.Taged_PriceColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool Ispro_weightNull()
		{
			return IsNull(tablespSalesInvoiceNew.pro_weightColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void Setpro_weightNull()
		{
			this[tablespSalesInvoiceNew.pro_weightColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsUnit_MeasureNull()
		{
			return IsNull(tablespSalesInvoiceNew.Unit_MeasureColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetUnit_MeasureNull()
		{
			this[tablespSalesInvoiceNew.Unit_MeasureColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsGT_amountNull()
		{
			return IsNull(tablespSalesInvoiceNew.GT_amountColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetGT_amountNull()
		{
			this[tablespSalesInvoiceNew.GT_amountColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMark_DiscountNull()
		{
			return IsNull(tablespSalesInvoiceNew.Mark_DiscountColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMark_DiscountNull()
		{
			this[tablespSalesInvoiceNew.Mark_DiscountColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsNT_amountNull()
		{
			return IsNull(tablespSalesInvoiceNew.NT_amountColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetNT_amountNull()
		{
			this[tablespSalesInvoiceNew.NT_amountColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool Isadjustment_amountNull()
		{
			return IsNull(tablespSalesInvoiceNew.adjustment_amountColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void Setadjustment_amountNull()
		{
			this[tablespSalesInvoiceNew.adjustment_amountColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool Issale_dateNull()
		{
			return IsNull(tablespSalesInvoiceNew.sale_dateColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void Setsale_dateNull()
		{
			this[tablespSalesInvoiceNew.sale_dateColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool Isitem_nameNull()
		{
			return IsNull(tablespSalesInvoiceNew.item_nameColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void Setitem_nameNull()
		{
			this[tablespSalesInvoiceNew.item_nameColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsProduct_codeNull()
		{
			return IsNull(tablespSalesInvoiceNew.Product_codeColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetProduct_codeNull()
		{
			this[tablespSalesInvoiceNew.Product_codeColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsDuplicate_InvoiceNull()
		{
			return IsNull(tablespSalesInvoiceNew.Duplicate_InvoiceColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetDuplicate_InvoiceNull()
		{
			this[tablespSalesInvoiceNew.Duplicate_InvoiceColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsUnit_priceNull()
		{
			return IsNull(tablespSalesInvoiceNew.Unit_priceColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetUnit_priceNull()
		{
			this[tablespSalesInvoiceNew.Unit_priceColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsqtyNull()
		{
			return IsNull(tablespSalesInvoiceNew.qtyColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetqtyNull()
		{
			this[tablespSalesInvoiceNew.qtyColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool Isproduct_discount_amountNull()
		{
			return IsNull(tablespSalesInvoiceNew.product_discount_amountColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void Setproduct_discount_amountNull()
		{
			this[tablespSalesInvoiceNew.product_discount_amountColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool Ismem_discount_amountNull()
		{
			return IsNull(tablespSalesInvoiceNew.mem_discount_amountColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void Setmem_discount_amountNull()
		{
			this[tablespSalesInvoiceNew.mem_discount_amountColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool Ispos_codeNull()
		{
			return IsNull(tablespSalesInvoiceNew.pos_codeColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void Setpos_codeNull()
		{
			this[tablespSalesInvoiceNew.pos_codeColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsAddressNull()
		{
			return IsNull(tablespSalesInvoiceNew.AddressColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetAddressNull()
		{
			this[tablespSalesInvoiceNew.AddressColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool Isphone1Null()
		{
			return IsNull(tablespSalesInvoiceNew.phone1Column);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void Setphone1Null()
		{
			this[tablespSalesInvoiceNew.phone1Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool Ismember_noNull()
		{
			return IsNull(tablespSalesInvoiceNew.member_noColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void Setmember_noNull()
		{
			this[tablespSalesInvoiceNew.member_noColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool Ismember_nameNull()
		{
			return IsNull(tablespSalesInvoiceNew.member_nameColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void Setmember_nameNull()
		{
			this[tablespSalesInvoiceNew.member_nameColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsCust_AddressNull()
		{
			return IsNull(tablespSalesInvoiceNew.Cust_AddressColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetCust_AddressNull()
		{
			this[tablespSalesInvoiceNew.Cust_AddressColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsPhone_offNull()
		{
			return IsNull(tablespSalesInvoiceNew.Phone_offColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPhone_offNull()
		{
			this[tablespSalesInvoiceNew.Phone_offColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsInvoice_CaptionNull()
		{
			return IsNull(tablespSalesInvoiceNew.Invoice_CaptionColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetInvoice_CaptionNull()
		{
			this[tablespSalesInvoiceNew.Invoice_CaptionColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsInvoice_Company_NameNull()
		{
			return IsNull(tablespSalesInvoiceNew.Invoice_Company_NameColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetInvoice_Company_NameNull()
		{
			this[tablespSalesInvoiceNew.Invoice_Company_NameColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsInvoice_Product_NameNull()
		{
			return IsNull(tablespSalesInvoiceNew.Invoice_Product_NameColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetInvoice_Product_NameNull()
		{
			this[tablespSalesInvoiceNew.Invoice_Product_NameColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPrint_Inv_NoNull()
		{
			return IsNull(tablespSalesInvoiceNew.Print_Inv_NoColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPrint_Inv_NoNull()
		{
			this[tablespSalesInvoiceNew.Print_Inv_NoColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsFooter_1Null()
		{
			return IsNull(tablespSalesInvoiceNew.Footer_1Column);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetFooter_1Null()
		{
			this[tablespSalesInvoiceNew.Footer_1Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsFooter_2Null()
		{
			return IsNull(tablespSalesInvoiceNew.Footer_2Column);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetFooter_2Null()
		{
			this[tablespSalesInvoiceNew.Footer_2Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsMOPNull()
		{
			return IsNull(tablespSalesInvoiceNew.MOPColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetMOPNull()
		{
			this[tablespSalesInvoiceNew.MOPColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsSTN_noNull()
		{
			return IsNull(tablespSalesInvoiceNew.STN_noColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetSTN_noNull()
		{
			this[tablespSalesInvoiceNew.STN_noColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsNTN_noNull()
		{
			return IsNull(tablespSalesInvoiceNew.NTN_noColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetNTN_noNull()
		{
			this[tablespSalesInvoiceNew.NTN_noColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPrint_STNNull()
		{
			return IsNull(tablespSalesInvoiceNew.Print_STNColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetPrint_STNNull()
		{
			this[tablespSalesInvoiceNew.Print_STNColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool Isprint_NTNNull()
		{
			return IsNull(tablespSalesInvoiceNew.print_NTNColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void Setprint_NTNNull()
		{
			this[tablespSalesInvoiceNew.print_NTNColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsSalePersonNull()
		{
			return IsNull(tablespSalesInvoiceNew.SalePersonColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetSalePersonNull()
		{
			this[tablespSalesInvoiceNew.SalePersonColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool Iscust_cashNull()
		{
			return IsNull(tablespSalesInvoiceNew.cust_cashColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void Setcust_cashNull()
		{
			this[tablespSalesInvoiceNew.cust_cashColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool Iscust_balNull()
		{
			return IsNull(tablespSalesInvoiceNew.cust_balColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void Setcust_balNull()
		{
			this[tablespSalesInvoiceNew.cust_balColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsCommentsNull()
		{
			return IsNull(tablespSalesInvoiceNew.CommentsColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetCommentsNull()
		{
			this[tablespSalesInvoiceNew.CommentsColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCust_nameNull()
		{
			return IsNull(tablespSalesInvoiceNew.Cust_nameColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetCust_nameNull()
		{
			this[tablespSalesInvoiceNew.Cust_nameColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsTechnicaldetailsNull()
		{
			return IsNull(tablespSalesInvoiceNew.TechnicaldetailsColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTechnicaldetailsNull()
		{
			this[tablespSalesInvoiceNew.TechnicaldetailsColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsDesignerNull()
		{
			return IsNull(tablespSalesInvoiceNew.DesignerColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetDesignerNull()
		{
			this[tablespSalesInvoiceNew.DesignerColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPrint_Invoice_HeaderNull()
		{
			return IsNull(tablespSalesInvoiceNew.Print_Invoice_HeaderColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetPrint_Invoice_HeaderNull()
		{
			this[tablespSalesInvoiceNew.Print_Invoice_HeaderColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPrint_Product_CodeNull()
		{
			return IsNull(tablespSalesInvoiceNew.Print_Product_CodeColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPrint_Product_CodeNull()
		{
			this[tablespSalesInvoiceNew.Print_Product_CodeColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsRound_FactorNull()
		{
			return IsNull(tablespSalesInvoiceNew.Round_FactorColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetRound_FactorNull()
		{
			this[tablespSalesInvoiceNew.Round_FactorColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsEnable_DecimalNull()
		{
			return IsNull(tablespSalesInvoiceNew.Enable_DecimalColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetEnable_DecimalNull()
		{
			this[tablespSalesInvoiceNew.Enable_DecimalColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsShowInvoiceLogoNull()
		{
			return IsNull(tablespSalesInvoiceNew.ShowInvoiceLogoColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetShowInvoiceLogoNull()
		{
			this[tablespSalesInvoiceNew.ShowInvoiceLogoColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool Ispro_vatNull()
		{
			return IsNull(tablespSalesInvoiceNew.pro_vatColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void Setpro_vatNull()
		{
			this[tablespSalesInvoiceNew.pro_vatColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsAmount_roundingNull()
		{
			return IsNull(tablespSalesInvoiceNew.Amount_roundingColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetAmount_roundingNull()
		{
			this[tablespSalesInvoiceNew.Amount_roundingColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsBatch_NoNull()
		{
			return IsNull(tablespSalesInvoiceNew.Batch_NoColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetBatch_NoNull()
		{
			this[tablespSalesInvoiceNew.Batch_NoColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool Isadditional_taxNull()
		{
			return IsNull(tablespSalesInvoiceNew.additional_taxColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void Setadditional_taxNull()
		{
			this[tablespSalesInvoiceNew.additional_taxColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool Isadditional_tax_percentNull()
		{
			return IsNull(tablespSalesInvoiceNew.additional_tax_percentColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void Setadditional_tax_percentNull()
		{
			this[tablespSalesInvoiceNew.additional_tax_percentColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsTotalForVatOnlyNull()
		{
			return IsNull(tablespSalesInvoiceNew.TotalForVatOnlyColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetTotalForVatOnlyNull()
		{
			this[tablespSalesInvoiceNew.TotalForVatOnlyColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsEmployeeRegNoNull()
		{
			return IsNull(tablespSalesInvoiceNew.EmployeeRegNoColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetEmployeeRegNoNull()
		{
			this[tablespSalesInvoiceNew.EmployeeRegNoColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsEmployeeNameNull()
		{
			return IsNull(tablespSalesInvoiceNew.EmployeeNameColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetEmployeeNameNull()
		{
			this[tablespSalesInvoiceNew.EmployeeNameColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsDepartmentNameNull()
		{
			return IsNull(tablespSalesInvoiceNew.DepartmentNameColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetDepartmentNameNull()
		{
			this[tablespSalesInvoiceNew.DepartmentNameColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsCustomerReceiptNull()
		{
			return IsNull(tablespSalesInvoiceNew.CustomerReceiptColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetCustomerReceiptNull()
		{
			this[tablespSalesInvoiceNew.CustomerReceiptColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCustomerPrevBalanceNull()
		{
			return IsNull(tablespSalesInvoiceNew.CustomerPrevBalanceColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetCustomerPrevBalanceNull()
		{
			this[tablespSalesInvoiceNew.CustomerPrevBalanceColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IstablenameNull()
		{
			return IsNull(tablespSalesInvoiceNew.tablenameColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SettablenameNull()
		{
			this[tablespSalesInvoiceNew.tablenameColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsGroupNameNull()
		{
			return IsNull(tablespSalesInvoiceNew.GroupNameColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetGroupNameNull()
		{
			this[tablespSalesInvoiceNew.GroupNameColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool Isphone_mobileNull()
		{
			return IsNull(tablespSalesInvoiceNew.phone_mobileColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void Setphone_mobileNull()
		{
			this[tablespSalesInvoiceNew.phone_mobileColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsSizeCodeNull()
		{
			return IsNull(tablespSalesInvoiceNew.SizeCodeColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetSizeCodeNull()
		{
			this[tablespSalesInvoiceNew.SizeCodeColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsSub_CategoryNull()
		{
			return IsNull(tablespSalesInvoiceNew.Sub_CategoryColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetSub_CategoryNull()
		{
			this[tablespSalesInvoiceNew.Sub_CategoryColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsvatfactorNull()
		{
			return IsNull(tablespSalesInvoiceNew.vatfactorColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetvatfactorNull()
		{
			this[tablespSalesInvoiceNew.vatfactorColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsGift_Card_AmtNull()
		{
			return IsNull(tablespSalesInvoiceNew.Gift_Card_AmtColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetGift_Card_AmtNull()
		{
			this[tablespSalesInvoiceNew.Gift_Card_AmtColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}
	}

	/// <summary>
	/// Represents strongly named DataRow class.
	/// </summary>
	public class ProductSalesPurchHistoryRow : DataRow
	{
		private ProductSalesPurchHistoryDataTable tableProductSalesPurchHistory;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string Line_Item_Name
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableProductSalesPurchHistory.Line_Item_NameColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Line Item Name' in table 'ProductSalesPurchHistory' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableProductSalesPurchHistory.Line_Item_NameColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string Product_code
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableProductSalesPurchHistory.Product_codeColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Product_code' in table 'ProductSalesPurchHistory' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableProductSalesPurchHistory.Product_codeColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string ProductName
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableProductSalesPurchHistory.ProductNameColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'ProductName' in table 'ProductSalesPurchHistory' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableProductSalesPurchHistory.ProductNameColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string SupplierName
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableProductSalesPurchHistory.SupplierNameColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'SupplierName' in table 'ProductSalesPurchHistory' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableProductSalesPurchHistory.SupplierNameColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DateTime _Date_Of_Purchase_Sale
		{
			get
			{
				try
				{
					return Conversions.ToDate(this[tableProductSalesPurchHistory._Date_Of_Purchase_SaleColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Date Of Purchase/Sale' in table 'ProductSalesPurchHistory' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableProductSalesPurchHistory._Date_Of_Purchase_SaleColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string comments
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableProductSalesPurchHistory.commentsColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'comments' in table 'ProductSalesPurchHistory' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableProductSalesPurchHistory.commentsColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal Qty
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tableProductSalesPurchHistory.QtyColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Qty' in table 'ProductSalesPurchHistory' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableProductSalesPurchHistory.QtyColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string Batch_No
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableProductSalesPurchHistory.Batch_NoColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Batch No' in table 'ProductSalesPurchHistory' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableProductSalesPurchHistory.Batch_NoColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string shop_name
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableProductSalesPurchHistory.shop_nameColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'shop_name' in table 'ProductSalesPurchHistory' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableProductSalesPurchHistory.shop_nameColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string Recognise
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tableProductSalesPurchHistory.RecogniseColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Recognise' in table 'ProductSalesPurchHistory' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableProductSalesPurchHistory.RecogniseColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public decimal CurrentStock
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tableProductSalesPurchHistory.CurrentStockColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'CurrentStock' in table 'ProductSalesPurchHistory' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableProductSalesPurchHistory.CurrentStockColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public decimal Balance
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tableProductSalesPurchHistory.BalanceColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Balance' in table 'ProductSalesPurchHistory' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableProductSalesPurchHistory.BalanceColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Product_Item_ID
		{
			get
			{
				try
				{
					return Conversions.ToInteger(this[tableProductSalesPurchHistory.Product_Item_IDColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Product_Item_ID' in table 'ProductSalesPurchHistory' is DBNull.", innerException);
				}
			}
			set
			{
				this[tableProductSalesPurchHistory.Product_Item_IDColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal ProductSalesPurchHistoryRow(DataRowBuilder rb)
			: base(rb)
		{
			tableProductSalesPurchHistory = (ProductSalesPurchHistoryDataTable)Table;
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsLine_Item_NameNull()
		{
			return IsNull(tableProductSalesPurchHistory.Line_Item_NameColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetLine_Item_NameNull()
		{
			this[tableProductSalesPurchHistory.Line_Item_NameColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsProduct_codeNull()
		{
			return IsNull(tableProductSalesPurchHistory.Product_codeColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetProduct_codeNull()
		{
			this[tableProductSalesPurchHistory.Product_codeColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsProductNameNull()
		{
			return IsNull(tableProductSalesPurchHistory.ProductNameColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetProductNameNull()
		{
			this[tableProductSalesPurchHistory.ProductNameColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsSupplierNameNull()
		{
			return IsNull(tableProductSalesPurchHistory.SupplierNameColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetSupplierNameNull()
		{
			this[tableProductSalesPurchHistory.SupplierNameColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool Is_Date_Of_Purchase_SaleNull()
		{
			return IsNull(tableProductSalesPurchHistory._Date_Of_Purchase_SaleColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void Set_Date_Of_Purchase_SaleNull()
		{
			this[tableProductSalesPurchHistory._Date_Of_Purchase_SaleColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IscommentsNull()
		{
			return IsNull(tableProductSalesPurchHistory.commentsColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetcommentsNull()
		{
			this[tableProductSalesPurchHistory.commentsColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsQtyNull()
		{
			return IsNull(tableProductSalesPurchHistory.QtyColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetQtyNull()
		{
			this[tableProductSalesPurchHistory.QtyColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsBatch_NoNull()
		{
			return IsNull(tableProductSalesPurchHistory.Batch_NoColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetBatch_NoNull()
		{
			this[tableProductSalesPurchHistory.Batch_NoColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool Isshop_nameNull()
		{
			return IsNull(tableProductSalesPurchHistory.shop_nameColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void Setshop_nameNull()
		{
			this[tableProductSalesPurchHistory.shop_nameColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsRecogniseNull()
		{
			return IsNull(tableProductSalesPurchHistory.RecogniseColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRecogniseNull()
		{
			this[tableProductSalesPurchHistory.RecogniseColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCurrentStockNull()
		{
			return IsNull(tableProductSalesPurchHistory.CurrentStockColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetCurrentStockNull()
		{
			this[tableProductSalesPurchHistory.CurrentStockColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsBalanceNull()
		{
			return IsNull(tableProductSalesPurchHistory.BalanceColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetBalanceNull()
		{
			this[tableProductSalesPurchHistory.BalanceColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsProduct_Item_IDNull()
		{
			return IsNull(tableProductSalesPurchHistory.Product_Item_IDColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetProduct_Item_IDNull()
		{
			this[tableProductSalesPurchHistory.Product_Item_IDColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class spBillInvoiceNewRowChangeEvent : EventArgs
	{
		private spBillInvoiceNewRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public spBillInvoiceNewRow Row => eventRow;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataRowAction Action => eventAction;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public spBillInvoiceNewRowChangeEvent(spBillInvoiceNewRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	/// <summary>
	/// Row event argument class
	/// </summary>
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class spPOSLineItemDetailRowChangeEvent : EventArgs
	{
		private spPOSLineItemDetailRow eventRow;

		private DataRowAction eventAction;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public spPOSLineItemDetailRow Row => eventRow;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public spPOSLineItemDetailRowChangeEvent(spPOSLineItemDetailRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class spSalesInvoiceNewLCRowChangeEvent : EventArgs
	{
		private spSalesInvoiceNewLCRow eventRow;

		private DataRowAction eventAction;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public spSalesInvoiceNewLCRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public spSalesInvoiceNewLCRowChangeEvent(spSalesInvoiceNewLCRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	/// <summary>
	/// Row event argument class
	/// </summary>
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class spSalesInvoiceRestaurantRowChangeEvent : EventArgs
	{
		private spSalesInvoiceRestaurantRow eventRow;

		private DataRowAction eventAction;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public spSalesInvoiceRestaurantRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public spSalesInvoiceRestaurantRowChangeEvent(spSalesInvoiceRestaurantRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class sp_PrdItemKitchenWiseRowChangeEvent : EventArgs
	{
		private sp_PrdItemKitchenWiseRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public sp_PrdItemKitchenWiseRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public sp_PrdItemKitchenWiseRowChangeEvent(sp_PrdItemKitchenWiseRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	/// <summary>
	/// Row event argument class
	/// </summary>
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class spSalesInvoiceNewRowChangeEvent : EventArgs
	{
		private spSalesInvoiceNewRow eventRow;

		private DataRowAction eventAction;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public spSalesInvoiceNewRow Row => eventRow;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataRowAction Action => eventAction;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public spSalesInvoiceNewRowChangeEvent(spSalesInvoiceNewRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class ProductSalesPurchHistoryRowChangeEvent : EventArgs
	{
		private ProductSalesPurchHistoryRow eventRow;

		private DataRowAction eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public ProductSalesPurchHistoryRow Row => eventRow;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataRowAction Action => eventAction;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public ProductSalesPurchHistoryRowChangeEvent(ProductSalesPurchHistoryRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private spBillInvoiceNewDataTable tablespBillInvoiceNew;

	private spPOSLineItemDetailDataTable tablespPOSLineItemDetail;

	private spSalesInvoiceNewLCDataTable tablespSalesInvoiceNewLC;

	private spSalesInvoiceRestaurantDataTable tablespSalesInvoiceRestaurant;

	private sp_PrdItemKitchenWiseDataTable tablesp_PrdItemKitchenWise;

	private spSalesInvoiceNewDataTable tablespSalesInvoiceNew;

	private ProductSalesPurchHistoryDataTable tableProductSalesPurchHistory;

	private SchemaSerializationMode _schemaSerializationMode;

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	[Browsable(false)]
	[DebuggerNonUserCode]
	public spBillInvoiceNewDataTable spBillInvoiceNew => tablespBillInvoiceNew;

	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[Browsable(false)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public spPOSLineItemDetailDataTable spPOSLineItemDetail => tablespPOSLineItemDetail;

	[DebuggerNonUserCode]
	[Browsable(false)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	public spSalesInvoiceNewLCDataTable spSalesInvoiceNewLC => tablespSalesInvoiceNewLC;

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	[DebuggerNonUserCode]
	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	public spSalesInvoiceRestaurantDataTable spSalesInvoiceRestaurant => tablespSalesInvoiceRestaurant;

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[Browsable(false)]
	[DebuggerNonUserCode]
	public sp_PrdItemKitchenWiseDataTable sp_PrdItemKitchenWise => tablesp_PrdItemKitchenWise;

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[Browsable(false)]
	public spSalesInvoiceNewDataTable spSalesInvoiceNew => tablespSalesInvoiceNew;

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	[Browsable(false)]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	public ProductSalesPurchHistoryDataTable ProductSalesPurchHistory => tableProductSalesPurchHistory;

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
	[Browsable(true)]
	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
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
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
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
	public CandelaKELDataSet()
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
	protected CandelaKELDataSet(SerializationInfo info, StreamingContext context)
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
			if (dataSet.Tables["spBillInvoiceNew"] != null)
			{
				base.Tables.Add(new spBillInvoiceNewDataTable(dataSet.Tables["spBillInvoiceNew"]));
			}
			if (dataSet.Tables["spPOSLineItemDetail"] != null)
			{
				base.Tables.Add(new spPOSLineItemDetailDataTable(dataSet.Tables["spPOSLineItemDetail"]));
			}
			if (dataSet.Tables["spSalesInvoiceNewLC"] != null)
			{
				base.Tables.Add(new spSalesInvoiceNewLCDataTable(dataSet.Tables["spSalesInvoiceNewLC"]));
			}
			if (dataSet.Tables["spSalesInvoiceRestaurant"] != null)
			{
				base.Tables.Add(new spSalesInvoiceRestaurantDataTable(dataSet.Tables["spSalesInvoiceRestaurant"]));
			}
			if (dataSet.Tables["sp_PrdItemKitchenWise"] != null)
			{
				base.Tables.Add(new sp_PrdItemKitchenWiseDataTable(dataSet.Tables["sp_PrdItemKitchenWise"]));
			}
			if (dataSet.Tables["spSalesInvoiceNew"] != null)
			{
				base.Tables.Add(new spSalesInvoiceNewDataTable(dataSet.Tables["spSalesInvoiceNew"]));
			}
			if (dataSet.Tables["ProductSalesPurchHistory"] != null)
			{
				base.Tables.Add(new ProductSalesPurchHistoryDataTable(dataSet.Tables["ProductSalesPurchHistory"]));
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
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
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
		CandelaKELDataSet candelaKELDataSet = (CandelaKELDataSet)base.Clone();
		candelaKELDataSet.InitVars();
		candelaKELDataSet.SchemaSerializationMode = SchemaSerializationMode;
		return candelaKELDataSet;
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

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	protected override void ReadXmlSerializable(XmlReader reader)
	{
		if (DetermineSchemaSerializationMode(reader) == SchemaSerializationMode.IncludeSchema)
		{
			Reset();
			DataSet dataSet = new DataSet();
			dataSet.ReadXml(reader);
			if (dataSet.Tables["spBillInvoiceNew"] != null)
			{
				base.Tables.Add(new spBillInvoiceNewDataTable(dataSet.Tables["spBillInvoiceNew"]));
			}
			if (dataSet.Tables["spPOSLineItemDetail"] != null)
			{
				base.Tables.Add(new spPOSLineItemDetailDataTable(dataSet.Tables["spPOSLineItemDetail"]));
			}
			if (dataSet.Tables["spSalesInvoiceNewLC"] != null)
			{
				base.Tables.Add(new spSalesInvoiceNewLCDataTable(dataSet.Tables["spSalesInvoiceNewLC"]));
			}
			if (dataSet.Tables["spSalesInvoiceRestaurant"] != null)
			{
				base.Tables.Add(new spSalesInvoiceRestaurantDataTable(dataSet.Tables["spSalesInvoiceRestaurant"]));
			}
			if (dataSet.Tables["sp_PrdItemKitchenWise"] != null)
			{
				base.Tables.Add(new sp_PrdItemKitchenWiseDataTable(dataSet.Tables["sp_PrdItemKitchenWise"]));
			}
			if (dataSet.Tables["spSalesInvoiceNew"] != null)
			{
				base.Tables.Add(new spSalesInvoiceNewDataTable(dataSet.Tables["spSalesInvoiceNew"]));
			}
			if (dataSet.Tables["ProductSalesPurchHistory"] != null)
			{
				base.Tables.Add(new ProductSalesPurchHistoryDataTable(dataSet.Tables["ProductSalesPurchHistory"]));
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
		tablespBillInvoiceNew = (spBillInvoiceNewDataTable)base.Tables["spBillInvoiceNew"];
		if (initTable && tablespBillInvoiceNew != null)
		{
			tablespBillInvoiceNew.InitVars();
		}
		tablespPOSLineItemDetail = (spPOSLineItemDetailDataTable)base.Tables["spPOSLineItemDetail"];
		if (initTable && tablespPOSLineItemDetail != null)
		{
			tablespPOSLineItemDetail.InitVars();
		}
		tablespSalesInvoiceNewLC = (spSalesInvoiceNewLCDataTable)base.Tables["spSalesInvoiceNewLC"];
		if (initTable && tablespSalesInvoiceNewLC != null)
		{
			tablespSalesInvoiceNewLC.InitVars();
		}
		tablespSalesInvoiceRestaurant = (spSalesInvoiceRestaurantDataTable)base.Tables["spSalesInvoiceRestaurant"];
		if (initTable && tablespSalesInvoiceRestaurant != null)
		{
			tablespSalesInvoiceRestaurant.InitVars();
		}
		tablesp_PrdItemKitchenWise = (sp_PrdItemKitchenWiseDataTable)base.Tables["sp_PrdItemKitchenWise"];
		if (initTable && tablesp_PrdItemKitchenWise != null)
		{
			tablesp_PrdItemKitchenWise.InitVars();
		}
		tablespSalesInvoiceNew = (spSalesInvoiceNewDataTable)base.Tables["spSalesInvoiceNew"];
		if (initTable && tablespSalesInvoiceNew != null)
		{
			tablespSalesInvoiceNew.InitVars();
		}
		tableProductSalesPurchHistory = (ProductSalesPurchHistoryDataTable)base.Tables["ProductSalesPurchHistory"];
		if (initTable && tableProductSalesPurchHistory != null)
		{
			tableProductSalesPurchHistory.InitVars();
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	[DebuggerNonUserCode]
	private void InitClass()
	{
		DataSetName = "CandelaKELDataSet";
		Prefix = "";
		Namespace = "http://tempuri.org/CandelaKELDataSet.xsd";
		EnforceConstraints = true;
		SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
		tablespBillInvoiceNew = new spBillInvoiceNewDataTable();
		base.Tables.Add(tablespBillInvoiceNew);
		tablespPOSLineItemDetail = new spPOSLineItemDetailDataTable();
		base.Tables.Add(tablespPOSLineItemDetail);
		tablespSalesInvoiceNewLC = new spSalesInvoiceNewLCDataTable();
		base.Tables.Add(tablespSalesInvoiceNewLC);
		tablespSalesInvoiceRestaurant = new spSalesInvoiceRestaurantDataTable();
		base.Tables.Add(tablespSalesInvoiceRestaurant);
		tablesp_PrdItemKitchenWise = new sp_PrdItemKitchenWiseDataTable();
		base.Tables.Add(tablesp_PrdItemKitchenWise);
		tablespSalesInvoiceNew = new spSalesInvoiceNewDataTable();
		base.Tables.Add(tablespSalesInvoiceNew);
		tableProductSalesPurchHistory = new ProductSalesPurchHistoryDataTable();
		base.Tables.Add(tableProductSalesPurchHistory);
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	[DebuggerNonUserCode]
	private bool ShouldSerializespBillInvoiceNew()
	{
		return false;
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	[DebuggerNonUserCode]
	private bool ShouldSerializespPOSLineItemDetail()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializespSalesInvoiceNewLC()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializespSalesInvoiceRestaurant()
	{
		return false;
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	[DebuggerNonUserCode]
	private bool ShouldSerializesp_PrdItemKitchenWise()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializespSalesInvoiceNew()
	{
		return false;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializeProductSalesPurchHistory()
	{
		return false;
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	[DebuggerNonUserCode]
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
		CandelaKELDataSet candelaKELDataSet = new CandelaKELDataSet();
		XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
		XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
		XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
		xmlSchemaAny.Namespace = candelaKELDataSet.Namespace;
		xmlSchemaSequence.Items.Add(xmlSchemaAny);
		xmlSchemaComplexType.Particle = xmlSchemaSequence;
		XmlSchema schemaSerializable = candelaKELDataSet.GetSchemaSerializable();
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
