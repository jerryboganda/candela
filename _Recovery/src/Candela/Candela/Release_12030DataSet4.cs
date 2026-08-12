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
[XmlRoot("Release_12030DataSet4")]
[XmlSchemaProvider("GetTypedDataSetSchema")]
[DesignerCategory("code")]
public class Release_12030DataSet4 : DataSet
{
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public delegate void vwStrNewRowChangeEventHandler(object sender, vwStrNewRowChangeEvent e);

	[Serializable]
	[XmlSchemaProvider("GetTypedTableSchema")]
	public class vwStrNewDataTable : TypedTableBase<vwStrNewRow>
	{
		private static List<WeakReference> __ENCList = new List<WeakReference>();

		private DataColumn columnstr_master_id;

		private DataColumn columnstr_item_id;

		private DataColumn columnstr_number;

		private DataColumn columnstr_status;

		private DataColumn columnIssuedBy;

		private DataColumn columnDispatchedBy;

		private DataColumn columnReceivedBy;

		private DataColumn columnissue_date;

		private DataColumn columnstr_mode;

		private DataColumn columndispatch_date;

		private DataColumn columnDispatchShop;

		private DataColumn columnDispShopAddress;

		private DataColumn columnSTN_no;

		private DataColumn columnDisp_phone1;

		private DataColumn columnDisp_phone2;

		private DataColumn columnDispShopCode;

		private DataColumn columndispatch_status;

		private DataColumn columnreceive_date;

		private DataColumn columnPur_Con_factor;

		private DataColumn columnReceiveShop;

		private DataColumn columnRecvShopCode;

		private DataColumn columnRecvShopPharmacist;

		private DataColumn columnRecvShopAddress;

		private DataColumn columnProductGender;

		private DataColumn columncompany_name;

		private DataColumn columncompany_address;

		private DataColumn columnreceive_status;

		private DataColumn columndelivery_media;

		private DataColumn columnDispatch_Delivery_Media;

		private DataColumn columnRef_No;

		private DataColumn columncomments;

		private DataColumn columncarton_no;

		private DataColumn columnProduct_number;

		private DataColumn columnCombName;

		private DataColumn columnSizeCode;

		private DataColumn columnCombCode;

		private DataColumn columnstr_quantity;

		private DataColumn columndispatch_quantity;

		private DataColumn columnreceive_quantity;

		private DataColumn columnproduct_price;

		private DataColumn columnsort_order;

		private DataColumn columnExpr1;

		private DataColumn columnExpr2;

		private DataColumn columnExpr3;

		private DataColumn columnSKUCode;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn str_master_idColumn => columnstr_master_id;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn str_item_idColumn => columnstr_item_id;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn str_numberColumn => columnstr_number;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn str_statusColumn => columnstr_status;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn IssuedByColumn => columnIssuedBy;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn DispatchedByColumn => columnDispatchedBy;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn ReceivedByColumn => columnReceivedBy;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn issue_dateColumn => columnissue_date;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn str_modeColumn => columnstr_mode;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn dispatch_dateColumn => columndispatch_date;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn DispatchShopColumn => columnDispatchShop;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn DispShopAddressColumn => columnDispShopAddress;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn STN_noColumn => columnSTN_no;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn Disp_phone1Column => columnDisp_phone1;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn Disp_phone2Column => columnDisp_phone2;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn DispShopCodeColumn => columnDispShopCode;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn dispatch_statusColumn => columndispatch_status;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn receive_dateColumn => columnreceive_date;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn Pur_Con_factorColumn => columnPur_Con_factor;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn ReceiveShopColumn => columnReceiveShop;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn RecvShopCodeColumn => columnRecvShopCode;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn RecvShopPharmacistColumn => columnRecvShopPharmacist;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn RecvShopAddressColumn => columnRecvShopAddress;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn ProductGenderColumn => columnProductGender;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn company_nameColumn => columncompany_name;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn company_addressColumn => columncompany_address;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn receive_statusColumn => columnreceive_status;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn delivery_mediaColumn => columndelivery_media;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn Dispatch_Delivery_MediaColumn => columnDispatch_Delivery_Media;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn Ref_NoColumn => columnRef_No;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn commentsColumn => columncomments;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn carton_noColumn => columncarton_no;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn Product_numberColumn => columnProduct_number;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn CombNameColumn => columnCombName;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn SizeCodeColumn => columnSizeCode;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn CombCodeColumn => columnCombCode;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn str_quantityColumn => columnstr_quantity;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn dispatch_quantityColumn => columndispatch_quantity;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn receive_quantityColumn => columnreceive_quantity;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn product_priceColumn => columnproduct_price;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn sort_orderColumn => columnsort_order;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn Expr1Column => columnExpr1;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn Expr2Column => columnExpr2;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DataColumn Expr3Column => columnExpr3;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataColumn SKUCodeColumn => columnSKUCode;

		[Browsable(false)]
		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public int Count => Rows.Count;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public vwStrNewRow this[int index] => (vwStrNewRow)Rows[index];

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[method: DebuggerNonUserCode]
		public event vwStrNewRowChangeEventHandler vwStrNewRowChanging;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[method: DebuggerNonUserCode]
		public event vwStrNewRowChangeEventHandler vwStrNewRowChanged;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[method: DebuggerNonUserCode]
		public event vwStrNewRowChangeEventHandler vwStrNewRowDeleting;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[method: DebuggerNonUserCode]
		public event vwStrNewRowChangeEventHandler vwStrNewRowDeleted;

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
		public vwStrNewDataTable()
		{
			__ENCAddToList(this);
			TableName = "vwStrNew";
			BeginInit();
			InitClass();
			EndInit();
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		internal vwStrNewDataTable(DataTable table)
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
		protected vwStrNewDataTable(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			__ENCAddToList(this);
			InitVars();
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void AddvwStrNewRow(vwStrNewRow row)
		{
			Rows.Add(row);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public vwStrNewRow AddvwStrNewRow(decimal str_master_id, decimal str_item_id, decimal str_number, string str_status, string IssuedBy, string DispatchedBy, string ReceivedBy, DateTime issue_date, string str_mode, DateTime dispatch_date, string DispatchShop, string DispShopAddress, string STN_no, string Disp_phone1, string Disp_phone2, string DispShopCode, string dispatch_status, DateTime receive_date, decimal Pur_Con_factor, string ReceiveShop, string RecvShopCode, string RecvShopPharmacist, string RecvShopAddress, string ProductGender, string company_name, string company_address, string receive_status, string delivery_media, string Dispatch_Delivery_Media, string Ref_No, string comments, string carton_no, string Product_number, string CombName, string SizeCode, string CombCode, decimal str_quantity, decimal dispatch_quantity, decimal receive_quantity, decimal product_price, decimal sort_order, decimal Expr1, decimal Expr2, string Expr3, string SKUCode)
		{
			vwStrNewRow vwStrNewRow2 = (vwStrNewRow)NewRow();
			object[] itemArray = new object[45]
			{
				str_master_id, str_item_id, str_number, str_status, IssuedBy, DispatchedBy, ReceivedBy, issue_date, str_mode, dispatch_date,
				DispatchShop, DispShopAddress, STN_no, Disp_phone1, Disp_phone2, DispShopCode, dispatch_status, receive_date, Pur_Con_factor, ReceiveShop,
				RecvShopCode, RecvShopPharmacist, RecvShopAddress, ProductGender, company_name, company_address, receive_status, delivery_media, Dispatch_Delivery_Media, Ref_No,
				comments, carton_no, Product_number, CombName, SizeCode, CombCode, str_quantity, dispatch_quantity, receive_quantity, product_price,
				sort_order, Expr1, Expr2, Expr3, SKUCode
			};
			vwStrNewRow2.ItemArray = itemArray;
			Rows.Add(vwStrNewRow2);
			return vwStrNewRow2;
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public override DataTable Clone()
		{
			vwStrNewDataTable vwStrNewDataTable2 = (vwStrNewDataTable)base.Clone();
			vwStrNewDataTable2.InitVars();
			return vwStrNewDataTable2;
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		protected override DataTable CreateInstance()
		{
			return new vwStrNewDataTable();
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		internal void InitVars()
		{
			columnstr_master_id = base.Columns["str_master_id"];
			columnstr_item_id = base.Columns["str_item_id"];
			columnstr_number = base.Columns["str_number"];
			columnstr_status = base.Columns["str_status"];
			columnIssuedBy = base.Columns["IssuedBy"];
			columnDispatchedBy = base.Columns["DispatchedBy"];
			columnReceivedBy = base.Columns["ReceivedBy"];
			columnissue_date = base.Columns["issue_date"];
			columnstr_mode = base.Columns["str_mode"];
			columndispatch_date = base.Columns["dispatch_date"];
			columnDispatchShop = base.Columns["DispatchShop"];
			columnDispShopAddress = base.Columns["DispShopAddress"];
			columnSTN_no = base.Columns["STN_no"];
			columnDisp_phone1 = base.Columns["Disp_phone1"];
			columnDisp_phone2 = base.Columns["Disp_phone2"];
			columnDispShopCode = base.Columns["DispShopCode"];
			columndispatch_status = base.Columns["dispatch_status"];
			columnreceive_date = base.Columns["receive_date"];
			columnPur_Con_factor = base.Columns["Pur_Con_factor"];
			columnReceiveShop = base.Columns["ReceiveShop"];
			columnRecvShopCode = base.Columns["RecvShopCode"];
			columnRecvShopPharmacist = base.Columns["RecvShopPharmacist"];
			columnRecvShopAddress = base.Columns["RecvShopAddress"];
			columnProductGender = base.Columns["ProductGender"];
			columncompany_name = base.Columns["company_name"];
			columncompany_address = base.Columns["company_address"];
			columnreceive_status = base.Columns["receive_status"];
			columndelivery_media = base.Columns["delivery_media"];
			columnDispatch_Delivery_Media = base.Columns["Dispatch_Delivery_Media"];
			columnRef_No = base.Columns["Ref_No"];
			columncomments = base.Columns["comments"];
			columncarton_no = base.Columns["carton_no"];
			columnProduct_number = base.Columns["Product_number"];
			columnCombName = base.Columns["CombName"];
			columnSizeCode = base.Columns["SizeCode"];
			columnCombCode = base.Columns["CombCode"];
			columnstr_quantity = base.Columns["str_quantity"];
			columndispatch_quantity = base.Columns["dispatch_quantity"];
			columnreceive_quantity = base.Columns["receive_quantity"];
			columnproduct_price = base.Columns["product_price"];
			columnsort_order = base.Columns["sort_order"];
			columnExpr1 = base.Columns["Expr1"];
			columnExpr2 = base.Columns["Expr2"];
			columnExpr3 = base.Columns["Expr3"];
			columnSKUCode = base.Columns["SKUCode"];
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		private void InitClass()
		{
			columnstr_master_id = new DataColumn("str_master_id", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnstr_master_id);
			columnstr_item_id = new DataColumn("str_item_id", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnstr_item_id);
			columnstr_number = new DataColumn("str_number", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnstr_number);
			columnstr_status = new DataColumn("str_status", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnstr_status);
			columnIssuedBy = new DataColumn("IssuedBy", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnIssuedBy);
			columnDispatchedBy = new DataColumn("DispatchedBy", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnDispatchedBy);
			columnReceivedBy = new DataColumn("ReceivedBy", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnReceivedBy);
			columnissue_date = new DataColumn("issue_date", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnissue_date);
			columnstr_mode = new DataColumn("str_mode", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnstr_mode);
			columndispatch_date = new DataColumn("dispatch_date", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columndispatch_date);
			columnDispatchShop = new DataColumn("DispatchShop", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnDispatchShop);
			columnDispShopAddress = new DataColumn("DispShopAddress", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnDispShopAddress);
			columnSTN_no = new DataColumn("STN_no", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnSTN_no);
			columnDisp_phone1 = new DataColumn("Disp_phone1", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnDisp_phone1);
			columnDisp_phone2 = new DataColumn("Disp_phone2", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnDisp_phone2);
			columnDispShopCode = new DataColumn("DispShopCode", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnDispShopCode);
			columndispatch_status = new DataColumn("dispatch_status", typeof(string), null, MappingType.Element);
			base.Columns.Add(columndispatch_status);
			columnreceive_date = new DataColumn("receive_date", typeof(DateTime), null, MappingType.Element);
			base.Columns.Add(columnreceive_date);
			columnPur_Con_factor = new DataColumn("Pur_Con_factor", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnPur_Con_factor);
			columnReceiveShop = new DataColumn("ReceiveShop", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnReceiveShop);
			columnRecvShopCode = new DataColumn("RecvShopCode", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnRecvShopCode);
			columnRecvShopPharmacist = new DataColumn("RecvShopPharmacist", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnRecvShopPharmacist);
			columnRecvShopAddress = new DataColumn("RecvShopAddress", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnRecvShopAddress);
			columnProductGender = new DataColumn("ProductGender", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnProductGender);
			columncompany_name = new DataColumn("company_name", typeof(string), null, MappingType.Element);
			base.Columns.Add(columncompany_name);
			columncompany_address = new DataColumn("company_address", typeof(string), null, MappingType.Element);
			base.Columns.Add(columncompany_address);
			columnreceive_status = new DataColumn("receive_status", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnreceive_status);
			columndelivery_media = new DataColumn("delivery_media", typeof(string), null, MappingType.Element);
			base.Columns.Add(columndelivery_media);
			columnDispatch_Delivery_Media = new DataColumn("Dispatch_Delivery_Media", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnDispatch_Delivery_Media);
			columnRef_No = new DataColumn("Ref_No", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnRef_No);
			columncomments = new DataColumn("comments", typeof(string), null, MappingType.Element);
			base.Columns.Add(columncomments);
			columncarton_no = new DataColumn("carton_no", typeof(string), null, MappingType.Element);
			base.Columns.Add(columncarton_no);
			columnProduct_number = new DataColumn("Product_number", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnProduct_number);
			columnCombName = new DataColumn("CombName", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnCombName);
			columnSizeCode = new DataColumn("SizeCode", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnSizeCode);
			columnCombCode = new DataColumn("CombCode", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnCombCode);
			columnstr_quantity = new DataColumn("str_quantity", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnstr_quantity);
			columndispatch_quantity = new DataColumn("dispatch_quantity", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columndispatch_quantity);
			columnreceive_quantity = new DataColumn("receive_quantity", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnreceive_quantity);
			columnproduct_price = new DataColumn("product_price", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnproduct_price);
			columnsort_order = new DataColumn("sort_order", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnsort_order);
			columnExpr1 = new DataColumn("Expr1", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnExpr1);
			columnExpr2 = new DataColumn("Expr2", typeof(decimal), null, MappingType.Element);
			base.Columns.Add(columnExpr2);
			columnExpr3 = new DataColumn("Expr3", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnExpr3);
			columnSKUCode = new DataColumn("SKUCode", typeof(string), null, MappingType.Element);
			base.Columns.Add(columnSKUCode);
			columnstr_status.MaxLength = 20;
			columnIssuedBy.MaxLength = 50;
			columnDispatchedBy.MaxLength = 50;
			columnReceivedBy.MaxLength = 50;
			columnstr_mode.MaxLength = 10;
			columnDispatchShop.MaxLength = 50;
			columnDispShopAddress.MaxLength = 500;
			columnSTN_no.MaxLength = 50;
			columnDisp_phone1.MaxLength = 25;
			columnDisp_phone2.MaxLength = 25;
			columnDispShopCode.MaxLength = 50;
			columndispatch_status.MaxLength = 20;
			columnReceiveShop.MaxLength = 50;
			columnRecvShopCode.MaxLength = 50;
			columnRecvShopPharmacist.MaxLength = 50;
			columnRecvShopAddress.MaxLength = 500;
			columnProductGender.MaxLength = 50;
			columncompany_name.ReadOnly = true;
			columncompany_name.MaxLength = 1000;
			columncompany_address.ReadOnly = true;
			columncompany_address.MaxLength = 1000;
			columnreceive_status.MaxLength = 20;
			columndelivery_media.MaxLength = 50;
			columnDispatch_Delivery_Media.MaxLength = 50;
			columnRef_No.MaxLength = 50;
			columncomments.MaxLength = 250;
			columncarton_no.MaxLength = 50;
			columnProduct_number.ReadOnly = true;
			columnProduct_number.MaxLength = 310;
			columnCombName.MaxLength = 50;
			columnSizeCode.MaxLength = 50;
			columnCombCode.MaxLength = 50;
			columnExpr3.MaxLength = 50;
			columnSKUCode.MaxLength = 50;
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public vwStrNewRow NewvwStrNewRow()
		{
			return (vwStrNewRow)NewRow();
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override DataRow NewRowFromBuilder(DataRowBuilder builder)
		{
			return new vwStrNewRow(builder);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override Type GetRowType()
		{
			return typeof(vwStrNewRow);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		protected override void OnRowChanged(DataRowChangeEventArgs e)
		{
			base.OnRowChanged(e);
			if (vwStrNewRowChanged != null)
			{
				vwStrNewRowChanged?.Invoke(this, new vwStrNewRowChangeEvent((vwStrNewRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowChanging(DataRowChangeEventArgs e)
		{
			base.OnRowChanging(e);
			if (vwStrNewRowChanging != null)
			{
				vwStrNewRowChanging?.Invoke(this, new vwStrNewRowChangeEvent((vwStrNewRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		protected override void OnRowDeleted(DataRowChangeEventArgs e)
		{
			base.OnRowDeleted(e);
			if (vwStrNewRowDeleted != null)
			{
				vwStrNewRowDeleted?.Invoke(this, new vwStrNewRowChangeEvent((vwStrNewRow)e.Row, e.Action));
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		protected override void OnRowDeleting(DataRowChangeEventArgs e)
		{
			base.OnRowDeleting(e);
			if (vwStrNewRowDeleting != null)
			{
				vwStrNewRowDeleting?.Invoke(this, new vwStrNewRowChangeEvent((vwStrNewRow)e.Row, e.Action));
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void RemovevwStrNewRow(vwStrNewRow row)
		{
			Rows.Remove(row);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public static XmlSchemaComplexType GetTypedTableSchema(XmlSchemaSet xs)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			XmlSchemaSequence xmlSchemaSequence = new XmlSchemaSequence();
			Release_12030DataSet4 release_12030DataSet = new Release_12030DataSet4();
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
			xmlSchemaAttribute2.FixedValue = "vwStrNewDataTable";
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
	public class vwStrNewRow : DataRow
	{
		private vwStrNewDataTable tablevwStrNew;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal str_master_id
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablevwStrNew.str_master_idColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'str_master_id' in table 'vwStrNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablevwStrNew.str_master_idColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public decimal str_item_id
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablevwStrNew.str_item_idColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'str_item_id' in table 'vwStrNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablevwStrNew.str_item_idColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal str_number
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablevwStrNew.str_numberColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'str_number' in table 'vwStrNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablevwStrNew.str_numberColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string str_status
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablevwStrNew.str_statusColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'str_status' in table 'vwStrNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablevwStrNew.str_statusColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string IssuedBy
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablevwStrNew.IssuedByColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'IssuedBy' in table 'vwStrNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablevwStrNew.IssuedByColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string DispatchedBy
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablevwStrNew.DispatchedByColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'DispatchedBy' in table 'vwStrNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablevwStrNew.DispatchedByColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string ReceivedBy
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablevwStrNew.ReceivedByColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'ReceivedBy' in table 'vwStrNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablevwStrNew.ReceivedByColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DateTime issue_date
		{
			get
			{
				try
				{
					return Conversions.ToDate(this[tablevwStrNew.issue_dateColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'issue_date' in table 'vwStrNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablevwStrNew.issue_dateColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string str_mode
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablevwStrNew.str_modeColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'str_mode' in table 'vwStrNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablevwStrNew.str_modeColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public DateTime dispatch_date
		{
			get
			{
				try
				{
					return Conversions.ToDate(this[tablevwStrNew.dispatch_dateColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'dispatch_date' in table 'vwStrNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablevwStrNew.dispatch_dateColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string DispatchShop
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablevwStrNew.DispatchShopColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'DispatchShop' in table 'vwStrNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablevwStrNew.DispatchShopColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string DispShopAddress
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablevwStrNew.DispShopAddressColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'DispShopAddress' in table 'vwStrNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablevwStrNew.DispShopAddressColumn] = value;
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
					return Conversions.ToString(this[tablevwStrNew.STN_noColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'STN_no' in table 'vwStrNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablevwStrNew.STN_noColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string Disp_phone1
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablevwStrNew.Disp_phone1Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Disp_phone1' in table 'vwStrNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablevwStrNew.Disp_phone1Column] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string Disp_phone2
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablevwStrNew.Disp_phone2Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Disp_phone2' in table 'vwStrNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablevwStrNew.Disp_phone2Column] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string DispShopCode
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablevwStrNew.DispShopCodeColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'DispShopCode' in table 'vwStrNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablevwStrNew.DispShopCodeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string dispatch_status
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablevwStrNew.dispatch_statusColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'dispatch_status' in table 'vwStrNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablevwStrNew.dispatch_statusColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DateTime receive_date
		{
			get
			{
				try
				{
					return Conversions.ToDate(this[tablevwStrNew.receive_dateColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'receive_date' in table 'vwStrNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablevwStrNew.receive_dateColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public decimal Pur_Con_factor
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablevwStrNew.Pur_Con_factorColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Pur_Con_factor' in table 'vwStrNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablevwStrNew.Pur_Con_factorColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string ReceiveShop
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablevwStrNew.ReceiveShopColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'ReceiveShop' in table 'vwStrNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablevwStrNew.ReceiveShopColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string RecvShopCode
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablevwStrNew.RecvShopCodeColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'RecvShopCode' in table 'vwStrNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablevwStrNew.RecvShopCodeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string RecvShopPharmacist
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablevwStrNew.RecvShopPharmacistColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'RecvShopPharmacist' in table 'vwStrNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablevwStrNew.RecvShopPharmacistColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string RecvShopAddress
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablevwStrNew.RecvShopAddressColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'RecvShopAddress' in table 'vwStrNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablevwStrNew.RecvShopAddressColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string ProductGender
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablevwStrNew.ProductGenderColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'ProductGender' in table 'vwStrNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablevwStrNew.ProductGenderColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string company_name
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablevwStrNew.company_nameColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'company_name' in table 'vwStrNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablevwStrNew.company_nameColumn] = value;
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
					return Conversions.ToString(this[tablevwStrNew.company_addressColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'company_address' in table 'vwStrNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablevwStrNew.company_addressColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string receive_status
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablevwStrNew.receive_statusColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'receive_status' in table 'vwStrNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablevwStrNew.receive_statusColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string delivery_media
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablevwStrNew.delivery_mediaColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'delivery_media' in table 'vwStrNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablevwStrNew.delivery_mediaColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string Dispatch_Delivery_Media
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablevwStrNew.Dispatch_Delivery_MediaColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Dispatch_Delivery_Media' in table 'vwStrNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablevwStrNew.Dispatch_Delivery_MediaColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string Ref_No
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablevwStrNew.Ref_NoColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Ref_No' in table 'vwStrNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablevwStrNew.Ref_NoColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string comments
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablevwStrNew.commentsColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'comments' in table 'vwStrNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablevwStrNew.commentsColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string carton_no
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablevwStrNew.carton_noColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'carton_no' in table 'vwStrNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablevwStrNew.carton_noColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string Product_number
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablevwStrNew.Product_numberColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Product_number' in table 'vwStrNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablevwStrNew.Product_numberColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string CombName
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablevwStrNew.CombNameColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'CombName' in table 'vwStrNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablevwStrNew.CombNameColumn] = value;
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
					return Conversions.ToString(this[tablevwStrNew.SizeCodeColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'SizeCode' in table 'vwStrNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablevwStrNew.SizeCodeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string CombCode
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablevwStrNew.CombCodeColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'CombCode' in table 'vwStrNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablevwStrNew.CombCodeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal str_quantity
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablevwStrNew.str_quantityColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'str_quantity' in table 'vwStrNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablevwStrNew.str_quantityColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public decimal dispatch_quantity
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablevwStrNew.dispatch_quantityColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'dispatch_quantity' in table 'vwStrNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablevwStrNew.dispatch_quantityColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal receive_quantity
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablevwStrNew.receive_quantityColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'receive_quantity' in table 'vwStrNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablevwStrNew.receive_quantityColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal product_price
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablevwStrNew.product_priceColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'product_price' in table 'vwStrNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablevwStrNew.product_priceColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public decimal sort_order
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablevwStrNew.sort_orderColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'sort_order' in table 'vwStrNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablevwStrNew.sort_orderColumn] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public decimal Expr1
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablevwStrNew.Expr1Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Expr1' in table 'vwStrNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablevwStrNew.Expr1Column] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public decimal Expr2
		{
			get
			{
				try
				{
					return Conversions.ToDecimal(this[tablevwStrNew.Expr2Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Expr2' in table 'vwStrNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablevwStrNew.Expr2Column] = value;
			}
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public string Expr3
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablevwStrNew.Expr3Column]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'Expr3' in table 'vwStrNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablevwStrNew.Expr3Column] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public string SKUCode
		{
			get
			{
				try
				{
					return Conversions.ToString(this[tablevwStrNew.SKUCodeColumn]);
				}
				catch (InvalidCastException ex)
				{
					ProjectData.SetProjectError(ex);
					InvalidCastException innerException = ex;
					throw new StrongTypingException("The value for column 'SKUCode' in table 'vwStrNew' is DBNull.", innerException);
				}
			}
			set
			{
				this[tablevwStrNew.SKUCodeColumn] = value;
			}
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		internal vwStrNewRow(DataRowBuilder rb)
			: base(rb)
		{
			tablevwStrNew = (vwStrNewDataTable)Table;
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool Isstr_master_idNull()
		{
			return IsNull(tablevwStrNew.str_master_idColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void Setstr_master_idNull()
		{
			this[tablevwStrNew.str_master_idColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool Isstr_item_idNull()
		{
			return IsNull(tablevwStrNew.str_item_idColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void Setstr_item_idNull()
		{
			this[tablevwStrNew.str_item_idColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool Isstr_numberNull()
		{
			return IsNull(tablevwStrNew.str_numberColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void Setstr_numberNull()
		{
			this[tablevwStrNew.str_numberColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool Isstr_statusNull()
		{
			return IsNull(tablevwStrNew.str_statusColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void Setstr_statusNull()
		{
			this[tablevwStrNew.str_statusColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsIssuedByNull()
		{
			return IsNull(tablevwStrNew.IssuedByColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetIssuedByNull()
		{
			this[tablevwStrNew.IssuedByColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsDispatchedByNull()
		{
			return IsNull(tablevwStrNew.DispatchedByColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetDispatchedByNull()
		{
			this[tablevwStrNew.DispatchedByColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsReceivedByNull()
		{
			return IsNull(tablevwStrNew.ReceivedByColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetReceivedByNull()
		{
			this[tablevwStrNew.ReceivedByColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool Isissue_dateNull()
		{
			return IsNull(tablevwStrNew.issue_dateColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void Setissue_dateNull()
		{
			this[tablevwStrNew.issue_dateColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool Isstr_modeNull()
		{
			return IsNull(tablevwStrNew.str_modeColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void Setstr_modeNull()
		{
			this[tablevwStrNew.str_modeColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool Isdispatch_dateNull()
		{
			return IsNull(tablevwStrNew.dispatch_dateColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void Setdispatch_dateNull()
		{
			this[tablevwStrNew.dispatch_dateColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsDispatchShopNull()
		{
			return IsNull(tablevwStrNew.DispatchShopColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetDispatchShopNull()
		{
			this[tablevwStrNew.DispatchShopColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsDispShopAddressNull()
		{
			return IsNull(tablevwStrNew.DispShopAddressColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetDispShopAddressNull()
		{
			this[tablevwStrNew.DispShopAddressColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsSTN_noNull()
		{
			return IsNull(tablevwStrNew.STN_noColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetSTN_noNull()
		{
			this[tablevwStrNew.STN_noColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsDisp_phone1Null()
		{
			return IsNull(tablevwStrNew.Disp_phone1Column);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetDisp_phone1Null()
		{
			this[tablevwStrNew.Disp_phone1Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsDisp_phone2Null()
		{
			return IsNull(tablevwStrNew.Disp_phone2Column);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetDisp_phone2Null()
		{
			this[tablevwStrNew.Disp_phone2Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsDispShopCodeNull()
		{
			return IsNull(tablevwStrNew.DispShopCodeColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetDispShopCodeNull()
		{
			this[tablevwStrNew.DispShopCodeColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool Isdispatch_statusNull()
		{
			return IsNull(tablevwStrNew.dispatch_statusColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void Setdispatch_statusNull()
		{
			this[tablevwStrNew.dispatch_statusColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool Isreceive_dateNull()
		{
			return IsNull(tablevwStrNew.receive_dateColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void Setreceive_dateNull()
		{
			this[tablevwStrNew.receive_dateColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsPur_Con_factorNull()
		{
			return IsNull(tablevwStrNew.Pur_Con_factorColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetPur_Con_factorNull()
		{
			this[tablevwStrNew.Pur_Con_factorColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsReceiveShopNull()
		{
			return IsNull(tablevwStrNew.ReceiveShopColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetReceiveShopNull()
		{
			this[tablevwStrNew.ReceiveShopColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRecvShopCodeNull()
		{
			return IsNull(tablevwStrNew.RecvShopCodeColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRecvShopCodeNull()
		{
			this[tablevwStrNew.RecvShopCodeColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsRecvShopPharmacistNull()
		{
			return IsNull(tablevwStrNew.RecvShopPharmacistColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetRecvShopPharmacistNull()
		{
			this[tablevwStrNew.RecvShopPharmacistColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsRecvShopAddressNull()
		{
			return IsNull(tablevwStrNew.RecvShopAddressColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetRecvShopAddressNull()
		{
			this[tablevwStrNew.RecvShopAddressColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsProductGenderNull()
		{
			return IsNull(tablevwStrNew.ProductGenderColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetProductGenderNull()
		{
			this[tablevwStrNew.ProductGenderColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool Iscompany_nameNull()
		{
			return IsNull(tablevwStrNew.company_nameColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void Setcompany_nameNull()
		{
			this[tablevwStrNew.company_nameColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool Iscompany_addressNull()
		{
			return IsNull(tablevwStrNew.company_addressColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void Setcompany_addressNull()
		{
			this[tablevwStrNew.company_addressColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool Isreceive_statusNull()
		{
			return IsNull(tablevwStrNew.receive_statusColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void Setreceive_statusNull()
		{
			this[tablevwStrNew.receive_statusColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool Isdelivery_mediaNull()
		{
			return IsNull(tablevwStrNew.delivery_mediaColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void Setdelivery_mediaNull()
		{
			this[tablevwStrNew.delivery_mediaColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsDispatch_Delivery_MediaNull()
		{
			return IsNull(tablevwStrNew.Dispatch_Delivery_MediaColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetDispatch_Delivery_MediaNull()
		{
			this[tablevwStrNew.Dispatch_Delivery_MediaColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsRef_NoNull()
		{
			return IsNull(tablevwStrNew.Ref_NoColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetRef_NoNull()
		{
			this[tablevwStrNew.Ref_NoColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IscommentsNull()
		{
			return IsNull(tablevwStrNew.commentsColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetcommentsNull()
		{
			this[tablevwStrNew.commentsColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool Iscarton_noNull()
		{
			return IsNull(tablevwStrNew.carton_noColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void Setcarton_noNull()
		{
			this[tablevwStrNew.carton_noColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsProduct_numberNull()
		{
			return IsNull(tablevwStrNew.Product_numberColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetProduct_numberNull()
		{
			this[tablevwStrNew.Product_numberColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCombNameNull()
		{
			return IsNull(tablevwStrNew.CombNameColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetCombNameNull()
		{
			this[tablevwStrNew.CombNameColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsSizeCodeNull()
		{
			return IsNull(tablevwStrNew.SizeCodeColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetSizeCodeNull()
		{
			this[tablevwStrNew.SizeCodeColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsCombCodeNull()
		{
			return IsNull(tablevwStrNew.CombCodeColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetCombCodeNull()
		{
			this[tablevwStrNew.CombCodeColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool Isstr_quantityNull()
		{
			return IsNull(tablevwStrNew.str_quantityColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void Setstr_quantityNull()
		{
			this[tablevwStrNew.str_quantityColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool Isdispatch_quantityNull()
		{
			return IsNull(tablevwStrNew.dispatch_quantityColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void Setdispatch_quantityNull()
		{
			this[tablevwStrNew.dispatch_quantityColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool Isreceive_quantityNull()
		{
			return IsNull(tablevwStrNew.receive_quantityColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void Setreceive_quantityNull()
		{
			this[tablevwStrNew.receive_quantityColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool Isproduct_priceNull()
		{
			return IsNull(tablevwStrNew.product_priceColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void Setproduct_priceNull()
		{
			this[tablevwStrNew.product_priceColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool Issort_orderNull()
		{
			return IsNull(tablevwStrNew.sort_orderColumn);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void Setsort_orderNull()
		{
			this[tablevwStrNew.sort_orderColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsExpr1Null()
		{
			return IsNull(tablevwStrNew.Expr1Column);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetExpr1Null()
		{
			this[tablevwStrNew.Expr1Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public bool IsExpr2Null()
		{
			return IsNull(tablevwStrNew.Expr2Column);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetExpr2Null()
		{
			this[tablevwStrNew.Expr2Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsExpr3Null()
		{
			return IsNull(tablevwStrNew.Expr3Column);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public void SetExpr3Null()
		{
			this[tablevwStrNew.Expr3Column] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public bool IsSKUCodeNull()
		{
			return IsNull(tablevwStrNew.SKUCodeColumn);
		}

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public void SetSKUCodeNull()
		{
			this[tablevwStrNew.SKUCodeColumn] = RuntimeHelpers.GetObjectValue(Convert.DBNull);
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	public class vwStrNewRowChangeEvent : EventArgs
	{
		private vwStrNewRow eventRow;

		private DataRowAction eventAction;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public vwStrNewRow Row => eventRow;

		[DebuggerNonUserCode]
		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		public DataRowAction Action => eventAction;

		[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
		[DebuggerNonUserCode]
		public vwStrNewRowChangeEvent(vwStrNewRow row, DataRowAction action)
		{
			eventRow = row;
			eventAction = action;
		}
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private vwStrNewDataTable tablevwStrNew;

	private SchemaSerializationMode _schemaSerializationMode;

	[Browsable(false)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	[DebuggerNonUserCode]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	public vwStrNewDataTable vwStrNew => tablevwStrNew;

	[Browsable(true)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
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
	public Release_12030DataSet4()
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
	protected Release_12030DataSet4(SerializationInfo info, StreamingContext context)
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
			if (dataSet.Tables["vwStrNew"] != null)
			{
				base.Tables.Add(new vwStrNewDataTable(dataSet.Tables["vwStrNew"]));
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
		Release_12030DataSet4 release_12030DataSet = (Release_12030DataSet4)base.Clone();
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
			if (dataSet.Tables["vwStrNew"] != null)
			{
				base.Tables.Add(new vwStrNewDataTable(dataSet.Tables["vwStrNew"]));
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
		tablevwStrNew = (vwStrNewDataTable)base.Tables["vwStrNew"];
		if (initTable && tablevwStrNew != null)
		{
			tablevwStrNew.InitVars();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private void InitClass()
	{
		DataSetName = "Release_12030DataSet4";
		Prefix = "";
		Namespace = "http://tempuri.org/Release_12030DataSet4.xsd";
		EnforceConstraints = true;
		SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
		tablevwStrNew = new vwStrNewDataTable();
		base.Tables.Add(tablevwStrNew);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private bool ShouldSerializevwStrNew()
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
		Release_12030DataSet4 release_12030DataSet = new Release_12030DataSet4();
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
