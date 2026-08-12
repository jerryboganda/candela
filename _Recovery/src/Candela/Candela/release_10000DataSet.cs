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
[HelpKeyword("vs.data.DataSet")]
[DesignerCategory("code")]
[XmlSchemaProvider("GetTypedDataSetSchema")]
[XmlRoot("release_10000DataSet")]
[ToolboxItem(true)]
public class release_10000DataSet : DataSet
{
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void spSalesInvoiceRestaurantRowChangeEventHandler(object sender, spSalesInvoiceRestaurantRowChangeEvent e);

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

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ModeColumn => columnMode;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn sale_idColumn => columnsale_id;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn shop_idColumn => columnshop_id;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn vat_typeColumn => columnvat_type;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn unit_priceColumn => columnunit_price;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn pro_weightColumn => columnpro_weight;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn Unit_MeasureColumn => columnUnit_Measure;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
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
		public DataColumn Duplicate_InvoiceColumn => columnDuplicate_Invoice;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn Unit_Price1Column => columnUnit_Price1;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn qtyColumn => columnqty;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn product_discount_amountColumn => columnproduct_discount_amount;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn mem_discount_amountColumn => columnmem_discount_amount;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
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

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn Cust_AddressColumn => columnCust_Address;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn Phone_offColumn => columnPhone_off;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn Invoice_CaptionColumn => columnInvoice_Caption;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn Invoice_Company_NameColumn => columnInvoice_Company_Name;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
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

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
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

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn TechnicaldetailsColumn => columnTechnicaldetails;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn DesignerColumn => columnDesigner;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn Print_Invoice_HeaderColumn => columnPrint_Invoice_Header;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn Print_Product_CodeColumn => columnPrint_Product_Code;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn Round_FactorColumn => columnRound_Factor;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn Enable_DecimalColumn => columnEnable_Decimal;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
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
		[Browsable(false)]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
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

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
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
		public spSalesInvoiceRestaurantRow AddspSalesInvoiceRestaurantRow(string Mode, string sale_id, decimal shop_id, string vat_type, decimal unit_price, decimal pro_weight, string Unit_Measure, decimal GT_amount, decimal Mark_Discount, decimal NT_amount, decimal adjustment_amount, DateTime sale_date, string item_name, string Product_code, string Duplicate_Invoice, decimal Unit_Price1, decimal qty, decimal product_discount_amount, decimal mem_discount_amount, string pos_code, string Address, string phone1, string member_no, string member_name, string Cust_Address, string Phone_off, string Invoice_Caption, string Invoice_Company_Name, string Invoice_Product_Name, string Print_Inv_No, string Footer_1, string Footer_2, string MOP, string STN_no, string NTN_no, bool Print_STN, bool print_NTN, string SalePerson, string cust_cash, string cust_bal, string Comments, string Cust_name, string Technicaldetails, string Designer, string Print_Invoice_Header, string Print_Product_Code, string Round_Factor, string Enable_Decimal, string ShowInvoiceLogo, decimal pro_vat, string Amount_rounding, string Batch_No, decimal additional_tax, decimal additional_tax_percent, decimal TotalForVatOnly, string EmployeeRegNo, string EmployeeName, string DepartmentName, string CustomerReceipt, string CustomerPrevBalance)
		{
			spSalesInvoiceRestaurantRow spSalesInvoiceRestaurantRow2 = (spSalesInvoiceRestaurantRow)NewRow();
			object[] itemArray = new object[60]
			{
				Mode, sale_id, shop_id, vat_type, unit_price, pro_weight, Unit_Measure, GT_amount, Mark_Discount, NT_amount,
				adjustment_amount, sale_date, item_name, Product_code, Duplicate_Invoice, Unit_Price1, qty, product_discount_amount, mem_discount_amount, pos_code,
				Address, phone1, member_no, member_name, Cust_Address, Phone_off, Invoice_Caption, Invoice_Company_Name, Invoice_Product_Name, Print_Inv_No,
				Footer_1, Footer_2, MOP, STN_no, NTN_no, Print_STN, print_NTN, SalePerson, cust_cash, cust_bal,
				Comments, Cust_name, Technicaldetails, Designer, Print_Invoice_Header, Print_Product_Code, Round_Factor, Enable_Decimal, ShowInvoiceLogo, pro_vat,
				Amount_rounding, Batch_No, additional_tax, additional_tax_percent, TotalForVatOnly, EmployeeRegNo, EmployeeName, DepartmentName, CustomerReceipt, CustomerPrevBalance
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

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		protected override DataTable CreateInstance()
		{
			return new spSalesInvoiceRestaurantDataTable();
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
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
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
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

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (spSalesInvoiceRestaurantRowChanged != null)
			{
				spSalesInvoiceRestaurantRowChanged?.Invoke(this, new spSalesInvoiceRestaurantRowChangeEvent((spSalesInvoiceRestaurantRow)e.Row, e.Action));
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (spSalesInvoiceRestaurantRowChanging != null)
			{
				spSalesInvoiceRestaurantRowChanging?.Invoke(this, new spSalesInvoiceRestaurantRowChangeEvent((spSalesInvoiceRestaurantRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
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

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void RemovespSalesInvoiceRestaurantRow(spSalesInvoiceRestaurantRow row)
		{
			Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			release_10000DataSet release_10000DataSet2 = new release_10000DataSet();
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
			xmlSchemaAttribute.FixedValue = release_10000DataSet2.Namespace;
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute);
			XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
			xmlSchemaAttribute2.Name = "tableTypeName";
			xmlSchemaAttribute2.FixedValue = "spSalesInvoiceRestaurantDataTable";
			xmlSchemaComplexType.Attributes.Add(xmlSchemaAttribute2);
			xmlSchemaComplexType.Particle = xmlSchemaSequence;
			XmlSchema schemaSerializable = release_10000DataSet2.GetSchemaSerializable();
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

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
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

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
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

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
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

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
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

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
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

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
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

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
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

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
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

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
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

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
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

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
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

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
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

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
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

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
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

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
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

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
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

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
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

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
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

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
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

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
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

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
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

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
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

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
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

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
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

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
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

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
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

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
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

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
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

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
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

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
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

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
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

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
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

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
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

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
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

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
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

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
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

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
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

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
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

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool Isunit_priceNull()
		{
			return IsNull(tablespSalesInvoiceRestaurant.unit_priceColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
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

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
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

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsNT_amountNull()
		{
			return IsNull(tablespSalesInvoiceRestaurant.NT_amountColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetNT_amountNull()
		{
			this[tablespSalesInvoiceRestaurant.NT_amountColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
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

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool Issale_dateNull()
		{
			return IsNull(tablespSalesInvoiceRestaurant.sale_dateColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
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

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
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

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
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

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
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

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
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

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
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

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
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

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void Setpos_codeNull()
		{
			this[tablespSalesInvoiceRestaurant.pos_codeColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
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

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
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

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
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

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsInvoice_CaptionNull()
		{
			return IsNull(tablespSalesInvoiceRestaurant.Invoice_CaptionColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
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

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsInvoice_Product_NameNull()
		{
			return IsNull(tablespSalesInvoiceRestaurant.Invoice_Product_NameColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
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

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetPrint_Inv_NoNull()
		{
			this[tablespSalesInvoiceRestaurant.Print_Inv_NoColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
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

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsFooter_2Null()
		{
			return IsNull(tablespSalesInvoiceRestaurant.Footer_2Column);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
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

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsSTN_noNull()
		{
			return IsNull(tablespSalesInvoiceRestaurant.STN_noColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetSTN_noNull()
		{
			this[tablespSalesInvoiceRestaurant.STN_noColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsNTN_noNull()
		{
			return IsNull(tablespSalesInvoiceRestaurant.NTN_noColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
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

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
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

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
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

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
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

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetCust_nameNull()
		{
			this[tablespSalesInvoiceRestaurant.Cust_nameColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsTechnicaldetailsNull()
		{
			return IsNull(tablespSalesInvoiceRestaurant.TechnicaldetailsColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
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

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsPrint_Invoice_HeaderNull()
		{
			return IsNull(tablespSalesInvoiceRestaurant.Print_Invoice_HeaderColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPrint_Invoice_HeaderNull()
		{
			this[tablespSalesInvoiceRestaurant.Print_Invoice_HeaderColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsPrint_Product_CodeNull()
		{
			return IsNull(tablespSalesInvoiceRestaurant.Print_Product_CodeColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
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

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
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

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetEnable_DecimalNull()
		{
			this[tablespSalesInvoiceRestaurant.Enable_DecimalColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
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

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool Ispro_vatNull()
		{
			return IsNull(tablespSalesInvoiceRestaurant.pro_vatColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void Setpro_vatNull()
		{
			this[tablespSalesInvoiceRestaurant.pro_vatColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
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

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsBatch_NoNull()
		{
			return IsNull(tablespSalesInvoiceRestaurant.Batch_NoColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetBatch_NoNull()
		{
			this[tablespSalesInvoiceRestaurant.Batch_NoColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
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

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool Isadditional_tax_percentNull()
		{
			return IsNull(tablespSalesInvoiceRestaurant.additional_tax_percentColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void Setadditional_tax_percentNull()
		{
			this[tablespSalesInvoiceRestaurant.additional_tax_percentColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTotalForVatOnlyNull()
		{
			return IsNull(tablespSalesInvoiceRestaurant.TotalForVatOnlyColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetTotalForVatOnlyNull()
		{
			this[tablespSalesInvoiceRestaurant.TotalForVatOnlyColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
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

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetEmployeeNameNull()
		{
			this[tablespSalesInvoiceRestaurant.EmployeeNameColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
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

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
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

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetCustomerPrevBalanceNull()
		{
			this[tablespSalesInvoiceRestaurant.CustomerPrevBalanceColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}
	}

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

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private spSalesInvoiceRestaurantDataTable tablespSalesInvoiceRestaurant;

	private SchemaSerializationMode _schemaSerializationMode;

	[Browsable(false)]
	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	public spSalesInvoiceRestaurantDataTable spSalesInvoiceRestaurant => tablespSalesInvoiceRestaurant;

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	[Browsable(true)]
	[DebuggerNonUserCode]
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

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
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
	public release_10000DataSet()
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
	protected release_10000DataSet(SerializationInfo info, StreamingContext context)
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
			if (dataSet.Tables["spSalesInvoiceRestaurant"] != null)
			{
				base.Tables.Add(new spSalesInvoiceRestaurantDataTable(dataSet.Tables["spSalesInvoiceRestaurant"]));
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
		release_10000DataSet release_10000DataSet2 = (release_10000DataSet)base.Clone();
		release_10000DataSet2.InitVars();
		release_10000DataSet2.SchemaSerializationMode = SchemaSerializationMode;
		return release_10000DataSet2;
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
			if (dataSet.Tables["spSalesInvoiceRestaurant"] != null)
			{
				base.Tables.Add(new spSalesInvoiceRestaurantDataTable(dataSet.Tables["spSalesInvoiceRestaurant"]));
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

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	[DebuggerNonUserCode]
	internal void InitVars(bool initTable)
	{
		tablespSalesInvoiceRestaurant = (spSalesInvoiceRestaurantDataTable)base.Tables["spSalesInvoiceRestaurant"];
		if (initTable && tablespSalesInvoiceRestaurant != null)
		{
			tablespSalesInvoiceRestaurant.InitVars();
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	[DebuggerNonUserCode]
	private void InitClass()
	{
		DataSetName = "release_10000DataSet";
		Prefix = "";
		Namespace = "http://tempuri.org/release_10000DataSet.xsd";
		EnforceConstraints = true;
		SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
		tablespSalesInvoiceRestaurant = new spSalesInvoiceRestaurantDataTable();
		base.Tables.Add(tablespSalesInvoiceRestaurant);
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	[DebuggerNonUserCode]
	private bool ShouldSerializespSalesInvoiceRestaurant()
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

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public static XmlSchemaComplexType GetTypedDataSetSchema(XmlSchemaSet xs)
	{
		release_10000DataSet release_10000DataSet2 = new release_10000DataSet();
		XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
		XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
		XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
		xmlSchemaAny.Namespace = release_10000DataSet2.Namespace;
		xmlSchemaSequence.Items.Add(xmlSchemaAny);
		xmlSchemaComplexType.Particle = xmlSchemaSequence;
		XmlSchema schemaSerializable = release_10000DataSet2.GetSchemaSerializable();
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
