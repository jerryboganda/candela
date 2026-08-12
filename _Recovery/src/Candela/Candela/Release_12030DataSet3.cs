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
[ToolboxItem(true)]
[HelpKeyword("vs.data.DataSet")]
[XmlRoot("Release_12030DataSet3")]
[XmlSchemaProvider("GetTypedDataSetSchema")]
[DesignerCategory("code")]
public class Release_12030DataSet3 : DataSet
{
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void spPurchase_GRNRowChangeEventHandler(object sender, spPurchase_GRNRowChangeEvent e);

	/// <summary>
	/// Represents the strongly named DataTable class.
	/// </summary>
	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class spPurchase_GRNDataTable : TypedTableBase<spPurchase_GRNRow>
	{
		private static List<WeakReference> __ENCList = new List<WeakReference>();

		private DataColumn columnvendor_name;

		private DataColumn columnproduct_code;

		private DataColumn columnProductGender;

		private DataColumn columnproduct_name;

		private DataColumn columnTechnical_details;

		private DataColumn columnPurchase_Unit;

		private DataColumn columnRate;

		private DataColumn columnDisc;

		private DataColumn columnST;

		private DataColumn columnQty;

		private DataColumn columnNetRate;

		private DataColumn columncompany_address;

		private DataColumn columnCategory_Name;

		private DataColumn columnFOC;

		private DataColumn columninvoice_no;

		private DataColumn columninvoice_date;

		private DataColumn columnbill_no;

		private DataColumn columnbill_date;

		private DataColumn columnbatch_no;

		private DataColumn columnadjustment_amount;

		private DataColumn columnsales_tax;

		private DataColumn columnU_Qty;

		private DataColumn columnLoadingExp;

		private DataColumn columnFreightExp;

		private DataColumn columnOtherExp;

		private DataColumn columnGRN_comment;

		private DataColumn columndue_date;

		private DataColumn columnpurchase_factor;

		private DataColumn columnCode;

		private DataColumn columnSTN_no;

		private DataColumn columnshop_name;

		private DataColumn columnshop_code;

		private DataColumn columnaddress;

		private DataColumn columnpo_no;

		private DataColumn columnphone1;

		private DataColumn columnphone2;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn vendor_nameColumn => columnvendor_name;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn product_codeColumn => columnproduct_code;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn ProductGenderColumn => columnProductGender;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn product_nameColumn => columnproduct_name;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn Technical_detailsColumn => columnTechnical_details;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn Purchase_UnitColumn => columnPurchase_Unit;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn RateColumn => columnRate;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn DiscColumn => columnDisc;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn STColumn => columnST;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn QtyColumn => columnQty;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn NetRateColumn => columnNetRate;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn company_addressColumn => columncompany_address;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn Category_NameColumn => columnCategory_Name;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn FOCColumn => columnFOC;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn invoice_noColumn => columninvoice_no;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn invoice_dateColumn => columninvoice_date;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn bill_noColumn => columnbill_no;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn bill_dateColumn => columnbill_date;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn batch_noColumn => columnbatch_no;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn adjustment_amountColumn => columnadjustment_amount;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn sales_taxColumn => columnsales_tax;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn U_QtyColumn => columnU_Qty;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn LoadingExpColumn => columnLoadingExp;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn FreightExpColumn => columnFreightExp;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn OtherExpColumn => columnOtherExp;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn GRN_commentColumn => columnGRN_comment;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn due_dateColumn => columndue_date;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn purchase_factorColumn => columnpurchase_factor;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn CodeColumn => columnCode;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn STN_noColumn => columnSTN_no;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn shop_nameColumn => columnshop_name;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn shop_codeColumn => columnshop_code;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn addressColumn => columnaddress;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn po_noColumn => columnpo_no;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn phone1Column => columnphone1;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn phone2Column => columnphone2;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[Browsable(false)]
		[DebuggerNonUserCode]
		public int Count => Rows.Count;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public spPurchase_GRNRow this[int index] => (spPurchase_GRNRow)Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[method: DebuggerNonUserCode]
		public event spPurchase_GRNRowChangeEventHandler spPurchase_GRNRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[method: DebuggerNonUserCode]
		public event spPurchase_GRNRowChangeEventHandler spPurchase_GRNRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[method: DebuggerNonUserCode]
		public event spPurchase_GRNRowChangeEventHandler spPurchase_GRNRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[method: DebuggerNonUserCode]
		public event spPurchase_GRNRowChangeEventHandler spPurchase_GRNRowDeleted;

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
		public spPurchase_GRNDataTable()
		{
			__ENCAddToList(this);
			TableName = "spPurchase_GRN";
			BeginInit();
			InitClass();
			EndInit();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal spPurchase_GRNDataTable(DataTable table)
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
		protected spPurchase_GRNDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			__ENCAddToList(this);
			InitVars();
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void AddspPurchase_GRNRow(spPurchase_GRNRow row)
		{
			Rows.Add(row);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public spPurchase_GRNRow AddspPurchase_GRNRow(string vendor_name, string product_code, string ProductGender, string product_name, string Technical_details, string Purchase_Unit, decimal Rate, decimal Disc, decimal ST, decimal Qty, decimal NetRate, string company_address, string Category_Name, decimal FOC, string invoice_no, DateTime invoice_date, string bill_no, DateTime bill_date, decimal batch_no, decimal adjustment_amount, decimal sales_tax, decimal U_Qty, decimal LoadingExp, decimal FreightExp, decimal OtherExp, string GRN_comment, DateTime due_date, decimal purchase_factor, string Code, string STN_no, string shop_name, string shop_code, string address, decimal po_no, string phone1, string phone2)
		{
			spPurchase_GRNRow spPurchase_GRNRow2 = (spPurchase_GRNRow)NewRow();
			object[] itemArray = new object[36]
			{
				vendor_name, product_code, ProductGender, product_name, Technical_details, Purchase_Unit, Rate, Disc, ST, Qty,
				NetRate, company_address, Category_Name, FOC, invoice_no, invoice_date, bill_no, bill_date, batch_no, adjustment_amount,
				sales_tax, U_Qty, LoadingExp, FreightExp, OtherExp, GRN_comment, due_date, purchase_factor, Code, STN_no,
				shop_name, shop_code, address, po_no, phone1, phone2
			};
			spPurchase_GRNRow2.ItemArray = itemArray;
			Rows.Add(spPurchase_GRNRow2);
			return spPurchase_GRNRow2;
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public override DataTable Clone()
		{
			spPurchase_GRNDataTable spPurchase_GRNDataTable2 = (spPurchase_GRNDataTable)base.Clone();
			spPurchase_GRNDataTable2.InitVars();
			return spPurchase_GRNDataTable2;
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		protected override DataTable CreateInstance()
		{
			return new spPurchase_GRNDataTable();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal void InitVars()
		{
			columnvendor_name = base.Columns["vendor_name"];
			columnproduct_code = base.Columns["product_code"];
			columnProductGender = base.Columns["ProductGender"];
			columnproduct_name = base.Columns["product_name"];
			columnTechnical_details = base.Columns["Technical_details"];
			columnPurchase_Unit = base.Columns["Purchase_Unit"];
			columnRate = base.Columns["Rate"];
			columnDisc = base.Columns["Disc"];
			columnST = base.Columns["ST"];
			columnQty = base.Columns["Qty"];
			columnNetRate = base.Columns["NetRate"];
			columncompany_address = base.Columns["company_address"];
			columnCategory_Name = base.Columns["Category_Name"];
			columnFOC = base.Columns["FOC"];
			columninvoice_no = base.Columns["invoice_no"];
			columninvoice_date = base.Columns["invoice_date"];
			columnbill_no = base.Columns["bill_no"];
			columnbill_date = base.Columns["bill_date"];
			columnbatch_no = base.Columns["batch_no"];
			columnadjustment_amount = base.Columns["adjustment_amount"];
			columnsales_tax = base.Columns["sales_tax"];
			columnU_Qty = base.Columns["U_Qty"];
			columnLoadingExp = base.Columns["LoadingExp"];
			columnFreightExp = base.Columns["FreightExp"];
			columnOtherExp = base.Columns["OtherExp"];
			columnGRN_comment = base.Columns["GRN_comment"];
			columndue_date = base.Columns["due_date"];
			columnpurchase_factor = base.Columns["purchase_factor"];
			columnCode = base.Columns["Code"];
			columnSTN_no = base.Columns["STN_no"];
			columnshop_name = base.Columns["shop_name"];
			columnshop_code = base.Columns["shop_code"];
			columnaddress = base.Columns["address"];
			columnpo_no = base.Columns["po_no"];
			columnphone1 = base.Columns["phone1"];
			columnphone2 = base.Columns["phone2"];
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		private void InitClass()
		{
			columnvendor_name = new DataColumn("vendor_name", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnvendor_name);
			columnproduct_code = new DataColumn("product_code", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnproduct_code);
			columnProductGender = new DataColumn("ProductGender", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnProductGender);
			columnproduct_name = new DataColumn("product_name", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnproduct_name);
			columnTechnical_details = new DataColumn("Technical_details", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnTechnical_details);
			columnPurchase_Unit = new DataColumn("Purchase_Unit", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnPurchase_Unit);
			columnRate = new DataColumn("Rate", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnRate);
			columnDisc = new DataColumn("Disc", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnDisc);
			columnST = new DataColumn("ST", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnST);
			columnQty = new DataColumn("Qty", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnQty);
			columnNetRate = new DataColumn("NetRate", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnNetRate);
			columncompany_address = new DataColumn("company_address", typeof(string), null, MappingType.Element);
			base.Columns.Add(columncompany_address);
			columnCategory_Name = new DataColumn("Category_Name", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnCategory_Name);
			columnFOC = new DataColumn("FOC", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnFOC);
			columninvoice_no = new DataColumn("invoice_no", typeof(string), null, MappingType.Element);
			base.Columns.Add(columninvoice_no);
			columninvoice_date = new DataColumn("invoice_date", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columninvoice_date);
			columnbill_no = new DataColumn("bill_no", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnbill_no);
			columnbill_date = new DataColumn("bill_date", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnbill_date);
			columnbatch_no = new DataColumn("batch_no", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnbatch_no);
			columnadjustment_amount = new DataColumn("adjustment_amount", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnadjustment_amount);
			columnsales_tax = new DataColumn("sales_tax", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnsales_tax);
			columnU_Qty = new DataColumn("U_Qty", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnU_Qty);
			columnLoadingExp = new DataColumn("LoadingExp", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnLoadingExp);
			columnFreightExp = new DataColumn("FreightExp", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnFreightExp);
			columnOtherExp = new DataColumn("OtherExp", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnOtherExp);
			columnGRN_comment = new DataColumn("GRN_comment", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnGRN_comment);
			columndue_date = new DataColumn("due_date", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columndue_date);
			columnpurchase_factor = new DataColumn("purchase_factor", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnpurchase_factor);
			columnCode = new DataColumn("Code", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnCode);
			columnSTN_no = new DataColumn("STN_no", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnSTN_no);
			columnshop_name = new DataColumn("shop_name", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnshop_name);
			columnshop_code = new DataColumn("shop_code", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnshop_code);
			columnaddress = new DataColumn("address", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnaddress);
			columnpo_no = new DataColumn("po_no", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnpo_no);
			columnphone1 = new DataColumn("phone1", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnphone1);
			columnphone2 = new DataColumn("phone2", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnphone2);
			columnvendor_name.MaxLength = 500;
			columnproduct_code.ReadOnly = true;
			columnproduct_code.MaxLength = 306;
			columnProductGender.MaxLength = 50;
			columnproduct_name.MaxLength = 250;
			columnTechnical_details.MaxLength = 1000;
			columnPurchase_Unit.MaxLength = 50;
			columnNetRate.ReadOnly = true;
			columncompany_address.ReadOnly = true;
			columncompany_address.MaxLength = 1000;
			columnCategory_Name.ReadOnly = true;
			columnCategory_Name.MaxLength = 50;
			columnFOC.ReadOnly = true;
			columninvoice_no.MaxLength = 25;
			columnbill_no.MaxLength = 25;
			columnGRN_comment.MaxLength = 250;
			columnCode.MaxLength = 50;
			columnSTN_no.MaxLength = 50;
			columnshop_name.MaxLength = 50;
			columnshop_code.MaxLength = 50;
			columnaddress.MaxLength = 500;
			columnphone1.MaxLength = 25;
			columnphone2.MaxLength = 25;
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public spPurchase_GRNRow NewspPurchase_GRNRow()
		{
			return (spPurchase_GRNRow)NewRow();
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new spPurchase_GRNRow(builder);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		protected override Type GetRowType()
		{
			return typeof(spPurchase_GRNRow);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (spPurchase_GRNRowChanged != null)
			{
				spPurchase_GRNRowChanged?.Invoke(this, new spPurchase_GRNRowChangeEvent((spPurchase_GRNRow)e.Row, e.Action));
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (spPurchase_GRNRowChanging != null)
			{
				spPurchase_GRNRowChanging?.Invoke(this, new spPurchase_GRNRowChangeEvent((spPurchase_GRNRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (spPurchase_GRNRowDeleted != null)
			{
				spPurchase_GRNRowDeleted?.Invoke(this, new spPurchase_GRNRowChangeEvent((spPurchase_GRNRow)e.Row, e.Action));
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (spPurchase_GRNRowDeleting != null)
			{
				spPurchase_GRNRowDeleting?.Invoke(this, new spPurchase_GRNRowChangeEvent((spPurchase_GRNRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemovespPurchase_GRNRow(spPurchase_GRNRow row)
		{
			Rows.Remove(row);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			Release_12030DataSet3 release_12030DataSet = new Release_12030DataSet3();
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
			xmlSchemaAttribute2.FixedValue = "spPurchase_GRNDataTable";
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

	public class spPurchase_GRNRow : DataRow
	{
		private spPurchase_GRNDataTable tablespPurchase_GRN;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string vendor_name
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespPurchase_GRN.vendor_nameColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'vendor_name' in table 'spPurchase_GRN' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespPurchase_GRN.vendor_nameColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string product_code
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespPurchase_GRN.product_codeColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'product_code' in table 'spPurchase_GRN' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespPurchase_GRN.product_codeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string ProductGender
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespPurchase_GRN.ProductGenderColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'ProductGender' in table 'spPurchase_GRN' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespPurchase_GRN.ProductGenderColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string product_name
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespPurchase_GRN.product_nameColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'product_name' in table 'spPurchase_GRN' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespPurchase_GRN.product_nameColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string Technical_details
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespPurchase_GRN.Technical_detailsColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Technical_details' in table 'spPurchase_GRN' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespPurchase_GRN.Technical_detailsColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string Purchase_Unit
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespPurchase_GRN.Purchase_UnitColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Purchase_Unit' in table 'spPurchase_GRN' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespPurchase_GRN.Purchase_UnitColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public decimal Rate
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablespPurchase_GRN.RateColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Rate' in table 'spPurchase_GRN' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespPurchase_GRN.RateColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public decimal Disc
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablespPurchase_GRN.DiscColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Disc' in table 'spPurchase_GRN' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespPurchase_GRN.DiscColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public decimal ST
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablespPurchase_GRN.STColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'ST' in table 'spPurchase_GRN' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespPurchase_GRN.STColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public decimal Qty
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablespPurchase_GRN.QtyColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Qty' in table 'spPurchase_GRN' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespPurchase_GRN.QtyColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public decimal NetRate
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablespPurchase_GRN.NetRateColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'NetRate' in table 'spPurchase_GRN' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespPurchase_GRN.NetRateColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string company_address
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespPurchase_GRN.company_addressColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'company_address' in table 'spPurchase_GRN' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespPurchase_GRN.company_addressColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string Category_Name
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespPurchase_GRN.Category_NameColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Category_Name' in table 'spPurchase_GRN' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespPurchase_GRN.Category_NameColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal FOC
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablespPurchase_GRN.FOCColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'FOC' in table 'spPurchase_GRN' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespPurchase_GRN.FOCColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string invoice_no
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespPurchase_GRN.invoice_noColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'invoice_no' in table 'spPurchase_GRN' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespPurchase_GRN.invoice_noColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DateTime invoice_date
		{
			get
			{
				try
				{
					return Conversions.ToDate(this[tablespPurchase_GRN.invoice_dateColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'invoice_date' in table 'spPurchase_GRN' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespPurchase_GRN.invoice_dateColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string bill_no
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespPurchase_GRN.bill_noColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'bill_no' in table 'spPurchase_GRN' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespPurchase_GRN.bill_noColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DateTime bill_date
		{
			get
			{
				try
				{
					return Conversions.ToDate(this[tablespPurchase_GRN.bill_dateColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'bill_date' in table 'spPurchase_GRN' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespPurchase_GRN.bill_dateColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public decimal batch_no
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablespPurchase_GRN.batch_noColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'batch_no' in table 'spPurchase_GRN' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespPurchase_GRN.batch_noColumn] = value;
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
					return Conversions.ToDecimal(this[tablespPurchase_GRN.adjustment_amountColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'adjustment_amount' in table 'spPurchase_GRN' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespPurchase_GRN.adjustment_amountColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal sales_tax
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablespPurchase_GRN.sales_taxColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'sales_tax' in table 'spPurchase_GRN' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespPurchase_GRN.sales_taxColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public decimal U_Qty
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablespPurchase_GRN.U_QtyColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'U_Qty' in table 'spPurchase_GRN' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespPurchase_GRN.U_QtyColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal LoadingExp
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablespPurchase_GRN.LoadingExpColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'LoadingExp' in table 'spPurchase_GRN' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespPurchase_GRN.LoadingExpColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal FreightExp
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablespPurchase_GRN.FreightExpColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'FreightExp' in table 'spPurchase_GRN' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespPurchase_GRN.FreightExpColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal OtherExp
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablespPurchase_GRN.OtherExpColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'OtherExp' in table 'spPurchase_GRN' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespPurchase_GRN.OtherExpColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string GRN_comment
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespPurchase_GRN.GRN_commentColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'GRN_comment' in table 'spPurchase_GRN' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespPurchase_GRN.GRN_commentColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DateTime due_date
		{
			get
			{
				try
				{
					return Conversions.ToDate(this[tablespPurchase_GRN.due_dateColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'due_date' in table 'spPurchase_GRN' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespPurchase_GRN.due_dateColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public decimal purchase_factor
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablespPurchase_GRN.purchase_factorColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'purchase_factor' in table 'spPurchase_GRN' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespPurchase_GRN.purchase_factorColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string Code
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespPurchase_GRN.CodeColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Code' in table 'spPurchase_GRN' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespPurchase_GRN.CodeColumn] = value;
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
					return Conversions.ToString(this[tablespPurchase_GRN.STN_noColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'STN_no' in table 'spPurchase_GRN' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespPurchase_GRN.STN_noColumn] = value;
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
					return Conversions.ToString(this[tablespPurchase_GRN.shop_nameColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'shop_name' in table 'spPurchase_GRN' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespPurchase_GRN.shop_nameColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string shop_code
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespPurchase_GRN.shop_codeColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'shop_code' in table 'spPurchase_GRN' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespPurchase_GRN.shop_codeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string address
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespPurchase_GRN.addressColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'address' in table 'spPurchase_GRN' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespPurchase_GRN.addressColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal po_no
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablespPurchase_GRN.po_noColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'po_no' in table 'spPurchase_GRN' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespPurchase_GRN.po_noColumn] = value;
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
					return Conversions.ToString(this[tablespPurchase_GRN.phone1Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'phone1' in table 'spPurchase_GRN' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespPurchase_GRN.phone1Column] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string phone2
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablespPurchase_GRN.phone2Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'phone2' in table 'spPurchase_GRN' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablespPurchase_GRN.phone2Column] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		internal spPurchase_GRNRow(DataRowBuilder rb)
			: base(rb)
		{
			tablespPurchase_GRN = (spPurchase_GRNDataTable)Table;
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool Isvendor_nameNull()
		{
			return IsNull(tablespPurchase_GRN.vendor_nameColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void Setvendor_nameNull()
		{
			this[tablespPurchase_GRN.vendor_nameColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool Isproduct_codeNull()
		{
			return IsNull(tablespPurchase_GRN.product_codeColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void Setproduct_codeNull()
		{
			this[tablespPurchase_GRN.product_codeColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsProductGenderNull()
		{
			return IsNull(tablespPurchase_GRN.ProductGenderColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetProductGenderNull()
		{
			this[tablespPurchase_GRN.ProductGenderColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool Isproduct_nameNull()
		{
			return IsNull(tablespPurchase_GRN.product_nameColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void Setproduct_nameNull()
		{
			this[tablespPurchase_GRN.product_nameColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsTechnical_detailsNull()
		{
			return IsNull(tablespPurchase_GRN.Technical_detailsColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetTechnical_detailsNull()
		{
			this[tablespPurchase_GRN.Technical_detailsColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsPurchase_UnitNull()
		{
			return IsNull(tablespPurchase_GRN.Purchase_UnitColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPurchase_UnitNull()
		{
			this[tablespPurchase_GRN.Purchase_UnitColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsRateNull()
		{
			return IsNull(tablespPurchase_GRN.RateColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetRateNull()
		{
			this[tablespPurchase_GRN.RateColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsDiscNull()
		{
			return IsNull(tablespPurchase_GRN.DiscColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetDiscNull()
		{
			this[tablespPurchase_GRN.DiscColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsSTNull()
		{
			return IsNull(tablespPurchase_GRN.STColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetSTNull()
		{
			this[tablespPurchase_GRN.STColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsQtyNull()
		{
			return IsNull(tablespPurchase_GRN.QtyColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetQtyNull()
		{
			this[tablespPurchase_GRN.QtyColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsNetRateNull()
		{
			return IsNull(tablespPurchase_GRN.NetRateColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetNetRateNull()
		{
			this[tablespPurchase_GRN.NetRateColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool Iscompany_addressNull()
		{
			return IsNull(tablespPurchase_GRN.company_addressColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void Setcompany_addressNull()
		{
			this[tablespPurchase_GRN.company_addressColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsCategory_NameNull()
		{
			return IsNull(tablespPurchase_GRN.Category_NameColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetCategory_NameNull()
		{
			this[tablespPurchase_GRN.Category_NameColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsFOCNull()
		{
			return IsNull(tablespPurchase_GRN.FOCColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetFOCNull()
		{
			this[tablespPurchase_GRN.FOCColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool Isinvoice_noNull()
		{
			return IsNull(tablespPurchase_GRN.invoice_noColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void Setinvoice_noNull()
		{
			this[tablespPurchase_GRN.invoice_noColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool Isinvoice_dateNull()
		{
			return IsNull(tablespPurchase_GRN.invoice_dateColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void Setinvoice_dateNull()
		{
			this[tablespPurchase_GRN.invoice_dateColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool Isbill_noNull()
		{
			return IsNull(tablespPurchase_GRN.bill_noColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void Setbill_noNull()
		{
			this[tablespPurchase_GRN.bill_noColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool Isbill_dateNull()
		{
			return IsNull(tablespPurchase_GRN.bill_dateColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void Setbill_dateNull()
		{
			this[tablespPurchase_GRN.bill_dateColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool Isbatch_noNull()
		{
			return IsNull(tablespPurchase_GRN.batch_noColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void Setbatch_noNull()
		{
			this[tablespPurchase_GRN.batch_noColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool Isadjustment_amountNull()
		{
			return IsNull(tablespPurchase_GRN.adjustment_amountColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void Setadjustment_amountNull()
		{
			this[tablespPurchase_GRN.adjustment_amountColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool Issales_taxNull()
		{
			return IsNull(tablespPurchase_GRN.sales_taxColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void Setsales_taxNull()
		{
			this[tablespPurchase_GRN.sales_taxColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsU_QtyNull()
		{
			return IsNull(tablespPurchase_GRN.U_QtyColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetU_QtyNull()
		{
			this[tablespPurchase_GRN.U_QtyColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsLoadingExpNull()
		{
			return IsNull(tablespPurchase_GRN.LoadingExpColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetLoadingExpNull()
		{
			this[tablespPurchase_GRN.LoadingExpColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsFreightExpNull()
		{
			return IsNull(tablespPurchase_GRN.FreightExpColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetFreightExpNull()
		{
			this[tablespPurchase_GRN.FreightExpColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsOtherExpNull()
		{
			return IsNull(tablespPurchase_GRN.OtherExpColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetOtherExpNull()
		{
			this[tablespPurchase_GRN.OtherExpColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsGRN_commentNull()
		{
			return IsNull(tablespPurchase_GRN.GRN_commentColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetGRN_commentNull()
		{
			this[tablespPurchase_GRN.GRN_commentColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool Isdue_dateNull()
		{
			return IsNull(tablespPurchase_GRN.due_dateColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void Setdue_dateNull()
		{
			this[tablespPurchase_GRN.due_dateColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool Ispurchase_factorNull()
		{
			return IsNull(tablespPurchase_GRN.purchase_factorColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void Setpurchase_factorNull()
		{
			this[tablespPurchase_GRN.purchase_factorColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCodeNull()
		{
			return IsNull(tablespPurchase_GRN.CodeColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetCodeNull()
		{
			this[tablespPurchase_GRN.CodeColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsSTN_noNull()
		{
			return IsNull(tablespPurchase_GRN.STN_noColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetSTN_noNull()
		{
			this[tablespPurchase_GRN.STN_noColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool Isshop_nameNull()
		{
			return IsNull(tablespPurchase_GRN.shop_nameColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void Setshop_nameNull()
		{
			this[tablespPurchase_GRN.shop_nameColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool Isshop_codeNull()
		{
			return IsNull(tablespPurchase_GRN.shop_codeColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void Setshop_codeNull()
		{
			this[tablespPurchase_GRN.shop_codeColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsaddressNull()
		{
			return IsNull(tablespPurchase_GRN.addressColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetaddressNull()
		{
			this[tablespPurchase_GRN.addressColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool Ispo_noNull()
		{
			return IsNull(tablespPurchase_GRN.po_noColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void Setpo_noNull()
		{
			this[tablespPurchase_GRN.po_noColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool Isphone1Null()
		{
			return IsNull(tablespPurchase_GRN.phone1Column);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void Setphone1Null()
		{
			this[tablespPurchase_GRN.phone1Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool Isphone2Null()
		{
			return IsNull(tablespPurchase_GRN.phone2Column);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void Setphone2Null()
		{
			this[tablespPurchase_GRN.phone2Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}
	}

	/// <summary>
	/// Row event argument class
	/// </summary>
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class spPurchase_GRNRowChangeEvent : EventArgs
	{
		private spPurchase_GRNRow eventRow;

		private DataRowAction eventAction;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public spPurchase_GRNRow Row => eventRow;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataRowAction Action => eventAction;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public spPurchase_GRNRowChangeEvent(spPurchase_GRNRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private spPurchase_GRNDataTable tablespPurchase_GRN;

	private SchemaSerializationMode _schemaSerializationMode;

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[Browsable(false)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	[DebuggerNonUserCode]
	public spPurchase_GRNDataTable spPurchase_GRN => tablespPurchase_GRN;

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
	[Browsable(true)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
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

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public new DataTableCollection Tables => base.Tables;

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[DebuggerNonUserCode]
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

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public Release_12030DataSet3()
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
	protected Release_12030DataSet3(SerializationInfo info, StreamingContext context)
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
			if (dataSet.Tables["spPurchase_GRN"] != null)
			{
				base.Tables.Add(new spPurchase_GRNDataTable(dataSet.Tables["spPurchase_GRN"]));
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

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	[DebuggerNonUserCode]
	public override DataSet Clone()
	{
		Release_12030DataSet3 release_12030DataSet = (Release_12030DataSet3)base.Clone();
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
			if (dataSet.Tables["spPurchase_GRN"] != null)
			{
				base.Tables.Add(new spPurchase_GRNDataTable(dataSet.Tables["spPurchase_GRN"]));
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
		tablespPurchase_GRN = (spPurchase_GRNDataTable)base.Tables["spPurchase_GRN"];
		if (initTable && tablespPurchase_GRN != null)
		{
			tablespPurchase_GRN.InitVars();
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	[DebuggerNonUserCode]
	private void InitClass()
	{
		DataSetName = "Release_12030DataSet3";
		Prefix = "";
		Namespace = "http://tempuri.org/Release_12030DataSet3.xsd";
		EnforceConstraints = true;
		SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
		tablespPurchase_GRN = new spPurchase_GRNDataTable();
		base.Tables.Add(tablespPurchase_GRN);
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	[DebuggerNonUserCode]
	private bool ShouldSerializespPurchase_GRN()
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

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public static XmlSchemaComplexType GetTypedDataSetSchema(XmlSchemaSet xs)
	{
		Release_12030DataSet3 release_12030DataSet = new Release_12030DataSet3();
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
