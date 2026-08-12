using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace DAL;
public class KittingDAL
{
	[DebuggerNonUserCode]
	public KittingDAL()
	{
	}

	public bool ProcessKitting(Kitting objKitting, SqlTransaction trans)
	{
		try
		{
			bool flag = false;
			DataTable dataTable = objKitting.SellingProductsDataTable.Clone();
			DataTable dataTable2 = objKitting.ReturningProductsDataTable.Clone();
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objKitting.Source, "Sales", TextCompare: true) == 0)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Enable_Kitting_Recursion_Sales").ToUpper(), "TRUE", TextCompare: true) == 0)
				{
					flag = true;
				}
			}
			else if (((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objKitting.Source, "AutoAssembly", TextCompare: true) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objKitting.Source, "Manual", TextCompare: true) == 0)) && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Enable_Kitting_Recursion_Purchase").ToUpper(), "TRUE", TextCompare: true) == 0)
			{
				flag = true;
			}
			if (!flag)
			{
				foreach (DataRow row3 in objKitting.SellingProductsDataTable.Rows)
				{
					row3["Qty"] = Convert.ToDouble(RuntimeHelpers.GetObjectValue(row3["Qty"])) * Convert.ToDouble(RuntimeHelpers.GetObjectValue(row3["GridQty"]));
				}
				foreach (DataRow row4 in objKitting.ReturningProductsDataTable.Rows)
				{
					row4["Qty"] = Convert.ToDouble(RuntimeHelpers.GetObjectValue(row4["Qty"])) * Convert.ToDouble(RuntimeHelpers.GetObjectValue(row4["GridQty"]));
				}
			}
			else
			{
				foreach (DataRow row5 in objKitting.SellingProductsDataTable.Rows)
				{
					int num = Convert.ToInt32(RuntimeHelpers.GetObjectValue(row5["ProductItemID"]));
					double num2 = Convert.ToDouble(RuntimeHelpers.GetObjectValue(row5["GridQty"]));
					row5["Qty"] = Convert.ToDouble(RuntimeHelpers.GetObjectValue(row5["Qty"])) * num2;
					if (isAssemblyProduct(num, trans, objKitting.ShopID))
					{
						StartProcess(dataTable, dataTable2, objKitting, Conversions.ToString(num), Conversions.ToDouble(row5["Qty"]), num2, trans);
					}
				}
				foreach (DataRow row6 in objKitting.ReturningProductsDataTable.Rows)
				{
					int num = Convert.ToInt32(RuntimeHelpers.GetObjectValue(row6["ProductItemID"]));
					double num2 = Convert.ToDouble(RuntimeHelpers.GetObjectValue(row6["GridQty"]));
					row6["Qty"] = Convert.ToDouble(RuntimeHelpers.GetObjectValue(row6["Qty"])) * num2;
					if (isAssemblyProduct(num, trans, objKitting.ShopID))
					{
						StartProcess(dataTable, dataTable2, objKitting, Conversions.ToString(num), Conversions.ToDouble(row6["Qty"]), num2, trans);
					}
				}
			}
			foreach (DataRow row7 in dataTable.Rows)
			{
				objKitting.SellingProductsDataTable.ImportRow(row7);
			}
			foreach (DataRow row8 in dataTable2.Rows)
			{
				objKitting.ReturningProductsDataTable.ImportRow(row8);
			}
			SuppPurchaseReturn suppPurchaseReturn = FillGRR(objKitting.SellingProductsDataTable, objKitting.ReturningProductsDataTable, objKitting.StrSKUIDs, trans, objKitting.SupplierID, objKitting.ShopID, objKitting.Source, flag);
			SupplierInvoice supplierInvoice = FillGRN(objKitting.ReturningProductsDataTable, objKitting.SellingProductsDataTable, objKitting.StrSKUIDs, trans, objKitting.SupplierID, objKitting.ShopID, objKitting.POSCode, objKitting.Source, flag);
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objKitting.Source, "Sales", TextCompare: true) == 0)
			{
				supplierInvoice.bill_date = objKitting.SaleDate;
				supplierInvoice.due_date = objKitting.SaleDate;
				supplierInvoice.invoice_date = objKitting.SaleDate;
				supplierInvoice.prev_invoice_date = objKitting.SaleDate;
				supplierInvoice.transaction_time = objKitting.SaleDate;
				supplierInvoice.ProInv.transaction_date = objKitting.SaleDate;
				suppPurchaseReturn.prev_return_date = objKitting.SaleDate;
				suppPurchaseReturn.return_date = objKitting.SaleDate;
				suppPurchaseReturn.ProInv.transaction_date = objKitting.SaleDate;
				foreach (ProductionInventory item in suppPurchaseReturn.lstProInventory)
				{
					item.transaction_date = objKitting.SaleDate;
				}
				foreach (ProductionInventory item2 in supplierInvoice.lstProInventory)
				{
					item2.transaction_date = objKitting.SaleDate;
				}
			}
			if (supplierInvoice.invoice_amount > suppPurchaseReturn.return_amount * -1.0)
			{
				supplierInvoice.adjustment_amount = Conversions.ToDouble(Strings.FormatNumber((supplierInvoice.invoice_amount - suppPurchaseReturn.return_amount * -1.0) * -1.0, global::Utility.Utility.gintAmountRound, (TriState)Conversions.ToInteger(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, TriState.True, TriState.False)), TriState.True));
			}
			else if (supplierInvoice.invoice_amount < suppPurchaseReturn.return_amount * -1.0)
			{
				supplierInvoice.adjustment_amount = Conversions.ToDouble(Strings.FormatNumber(suppPurchaseReturn.return_amount * -1.0 - supplierInvoice.invoice_amount, global::Utility.Utility.gintAmountRound, (TriState)Conversions.ToInteger(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, TriState.True, TriState.False)), TriState.True));
			}
			foreach (ProductionInventory item3 in supplierInvoice.lstProInventory)
			{
				foreach (ProductionInventory item4 in suppPurchaseReturn.lstProInventory)
				{
					if ((item3.Product_Item_ID == item4.Product_Item_ID && item3.transfer_quantity == Math.Abs(item4.transfer_quantity)) ? true : false)
					{
						item3.transfer_quantity = 0.0;
						item4.transfer_quantity = 0.0;
					}
				}
			}
			SupplierInvoice supplierInvoice2 = supplierInvoice;
			supplierInvoice2.invoice_amount = Conversions.ToDouble(supplierInvoice2.CalculateInvoiceAmount());
			supplierInvoice2.total_amount = supplierInvoice2.invoice_amount;
			supplierInvoice2 = null;
			SuppPurchaseReturn suppPurchaseReturn2 = suppPurchaseReturn;
			suppPurchaseReturn2.return_amount = Conversions.ToDouble(suppPurchaseReturn2.CalculateReturnAmount());
			suppPurchaseReturn2.User = objKitting.User;
			suppPurchaseReturn2 = null;
			new PurchaseReturnDAL().Add(suppPurchaseReturn, trans);
			new GRNDAL().Add(supplierInvoice, trans);
			return true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public void StartProcess(DataTable dtSellingDummy, DataTable dtReturningDummy, Kitting objKitting, string SKUId, double SKUQty, double MasterGridQty, SqlTransaction trans)
	{
		try
		{
			DataTable dataTable = new ProductAssemblyCreationDismantlingDAL().LoadAssembly(SKUId, trans);
			if (dataTable.Rows.Count == 0)
			{
				return;
			}
			dataTable.Columns.Add("GridQty", Type.GetType("System.Double"), "");
			foreach (DataRow row in dataTable.Rows)
			{
				row["GridQty"] = MasterGridQty;
				row["Qty"] = Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(row["Qty"], SKUQty);
			}
			foreach (DataRow row2 in dataTable.Rows)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(row2["GridQty"], 0, TextCompare: true))
				{
					dtSellingDummy.ImportRow(row2);
				}
				else
				{
					dtReturningDummy.ImportRow(row2);
				}
			}
			foreach (DataRow row3 in dataTable.Rows)
			{
				if (isAssemblyProduct(Conversions.ToInteger(row3["ProductITemId"]), trans, objKitting.ShopID))
				{
					StartProcess(dtSellingDummy, dtReturningDummy, objKitting, Conversions.ToString(row3["ProductItemId"]), Conversions.ToDouble(row3["Qty"]), MasterGridQty, trans);
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private SuppPurchaseReturn FillGRR(DataTable SellingProductsDataTable, DataTable ReturnProductsDataTable, string strSKUIDs, SqlTransaction trans, long SupplierID, int ShopId, string Source, bool isRecursive)
	{
		checked
		{
			try
			{
				SuppPurchaseReturn suppPurchaseReturn = new SuppPurchaseReturn();
				SuppPurchaseReturn suppPurchaseReturn2 = suppPurchaseReturn;
				suppPurchaseReturn2.shop_id = ShopId;
				suppPurchaseReturn2.return_id = 0;
				suppPurchaseReturn2.invoice_id = Conversions.ToString(0);
				suppPurchaseReturn2.IsAssembly = true;
				suppPurchaseReturn2.return_batchno = (int)Math.Round(CommonDAL.GetNextBatchNo(suppPurchaseReturn2.shop_id, global::Utility.Utility.EnumTransactionType.Return, trans));
				suppPurchaseReturn2.return_no = "AS" + Conversions.ToString(CommonDAL.GetNextAssemblyInvoiceNo(suppPurchaseReturn2.shop_id, trans));
				suppPurchaseReturn2.return_date = CBOCollectionDAL.GetServerDateTime();
				suppPurchaseReturn2.prev_return_date = CBOCollectionDAL.GetServerDateTime().Date;
				suppPurchaseReturn2.supplier_id = (int)SupplierID;
				suppPurchaseReturn2.batch_type = global::Utility.Utility.EnumTransactionType.Return.ToString();
				suppPurchaseReturn2.comments = string.Empty;
				suppPurchaseReturn2.GRRSource = Source;
				short num = (short)(SellingProductsDataTable.Rows.Count - 1);
				short num2 = 0;
				double num5 = default(double);
				DateTime? expiry_date = default(DateTime?);
				while (true)
				{
					short num3 = num2;
					short num4 = num;
					if (num3 > num4)
					{
						break;
					}
					suppPurchaseReturn2.ProInv = new ProductionInventory();
					suppPurchaseReturn2.ProInv.transaction_date = suppPurchaseReturn2.return_date;
					suppPurchaseReturn2.ProInv.shop_id = suppPurchaseReturn2.shop_id;
					suppPurchaseReturn2.ProInv.Product_Item_ID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SellingProductsDataTable.Rows[num2]["ProductItemID"]));
					suppPurchaseReturn2.ProInv.transfer_quantity = Conversion.Val(RuntimeHelpers.GetObjectValue(SellingProductsDataTable.Rows[num2]["Qty"])) * -1.0;
					suppPurchaseReturn2.ProInv.comments = string.Empty;
					suppPurchaseReturn2.ProInv.Batch_No = suppPurchaseReturn2.return_batchno;
					suppPurchaseReturn2.ProInv.batch_type = global::Utility.Utility.EnumTransactionType.Return.ToString();
					DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSKUList.ToString()], "[Product Item ID] = " + Conversions.ToString(suppPurchaseReturn2.ProInv.Product_Item_ID));
					string empty = string.Empty;
					if (Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("is_weighted_price")))
					{
						empty = "SELECT    ISNULL ( Product_Unit_Price ,0) as Product_Unit_Price FROM         tblProductionInventory  WHERE     production_inventory_id = ( SELECT    MAX(production_inventory_id)  FROM         tblProductionInventory  WHERE     (Product_Item_ID = " + Conversions.ToString(suppPurchaseReturn2.ProInv.Product_Item_ID) + " ) AND batch_type IN ('" + global::Utility.Utility.EnumTransactionType.Purchase.ToString() + "', '" + global::Utility.Utility.EnumTransactionType.Return.ToString() + "') and shop_id = " + Conversions.ToString(suppPurchaseReturn2.ProInv.shop_id) + " ) and shop_id = " + Conversions.ToString(suppPurchaseReturn2.ProInv.shop_id);
						num5 = Conversions.ToDouble(SQLHelper.ExecuteScaler(trans, CommandType.Text, empty, null));
					}
					if (num5 == 0.0)
					{
						empty = "SELECT     Avg_Cost_Price  FROM         tblProductItem WHERE     (Product_Item_ID = " + Conversions.ToString(suppPurchaseReturn2.ProInv.Product_Item_ID) + ")  ";
						num5 = Conversions.ToDouble(SQLHelper.ExecuteScaler(trans, CommandType.Text, empty, null));
					}
					suppPurchaseReturn2.ProInv.Product_Unit_Price = Math.Round(num5, global::Utility.Utility.gintAmountRound);
					suppPurchaseReturn2.ProInv.Gross_Unit_Price = Math.Round(num5, global::Utility.Utility.gintAmountRound);
					suppPurchaseReturn2.ProInv.product_ref_no = "";
					suppPurchaseReturn2.ProInv.expiry_date = expiry_date;
					suppPurchaseReturn2.ProInv.Purchase_factor = 1.0;
					suppPurchaseReturn2.ProInv.Purchase_qty = Conversion.Val(RuntimeHelpers.GetObjectValue(SellingProductsDataTable.Rows[num2]["Qty"]));
					if (filterDataFromDataTable.Count > 0)
					{
						ProductionInventory proInv = suppPurchaseReturn2.ProInv;
						Type typeFromHandle = typeof(Math);
						object[] array = new object[2]
						{
							RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["Price"])), 0, RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["Price"]))),
							global::Utility.Utility.gintAmountRound
						};
						object[] arguments = array;
						bool[] array2 = new bool[2] { false, true };
						object value = NewLateBinding.LateGet(null, typeFromHandle, "Round", arguments, null, null, array2);
						if (array2[1])
						{
							global::Utility.Utility.gintAmountRound = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[1]), typeof(int));
						}
						proInv.price = Conversions.ToDouble(value);
					}
					suppPurchaseReturn2.ProInv.pro_Weight = 0;
					suppPurchaseReturn2.ProInv.RowState = "New";
					suppPurchaseReturn2.lstProInventory.Add(suppPurchaseReturn2.ProInv);
					num5 = 0.0;
					num2 = (short)unchecked(num2 + 1);
				}
				DataTable dataTable = new DataTable();
				dataTable = ReturnProductsDataTable.Clone();
				string[] array3 = strSKUIDs.Split(',');
				foreach (string text in array3)
				{
					DataRow[] array4 = ReturnProductsDataTable.Select("ProductAssID = " + text);
					if (array4.Length != 0)
					{
						DataRow dataRow = dataTable.NewRow();
						dataRow["ProductItemId"] = RuntimeHelpers.GetObjectValue(array4[0]["ProductAssID"]);
						dataRow["Qty"] = RuntimeHelpers.GetObjectValue(array4[0]["GridQty"]);
						dataTable.Rows.Add(dataRow);
					}
				}
				if (isRecursive)
				{
					foreach (DataRow row in ReturnProductsDataTable.Rows)
					{
						if (isAssemblyProduct(Conversions.ToInteger(row["ProductItemId"]), trans, ShopId))
						{
							dataTable.ImportRow(row);
						}
					}
				}
				short num6 = (short)(dataTable.Rows.Count - 1);
				short num7 = 0;
				double num9 = default(double);
				while (true)
				{
					short num8 = num7;
					short num4 = num6;
					if (num8 > num4)
					{
						break;
					}
					suppPurchaseReturn2.ProInv = new ProductionInventory();
					suppPurchaseReturn2.ProInv.transaction_date = suppPurchaseReturn2.return_date;
					suppPurchaseReturn2.ProInv.shop_id = suppPurchaseReturn2.shop_id;
					suppPurchaseReturn2.ProInv.Product_Item_ID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(dataTable.Rows[num7]["ProductItemID"]));
					suppPurchaseReturn2.ProInv.transfer_quantity = Math.Abs(Conversion.Val(RuntimeHelpers.GetObjectValue(dataTable.Rows[num7]["Qty"]))) * -1.0;
					suppPurchaseReturn2.ProInv.comments = string.Empty;
					suppPurchaseReturn2.ProInv.Batch_No = suppPurchaseReturn2.return_batchno;
					suppPurchaseReturn2.ProInv.batch_type = global::Utility.Utility.EnumTransactionType.Return.ToString();
					DataView filterDataFromDataTable2 = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSKUList.ToString()], "[Product Item ID] = " + Conversions.ToString(suppPurchaseReturn2.ProInv.Product_Item_ID));
					string empty2 = string.Empty;
					if (Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("is_weighted_price")))
					{
						empty2 = "SELECT    ISNULL ( Product_Unit_Price ,0) as Product_Unit_Price FROM         tblProductionInventory  WHERE     production_inventory_id = ( SELECT    MAX(production_inventory_id)  FROM         tblProductionInventory  WHERE     (Product_Item_ID = " + Conversions.ToString(suppPurchaseReturn2.ProInv.Product_Item_ID) + " ) AND batch_type IN ('" + global::Utility.Utility.EnumTransactionType.Purchase.ToString() + "', '" + global::Utility.Utility.EnumTransactionType.Return.ToString() + "') and shop_id = " + Conversions.ToString(suppPurchaseReturn2.ProInv.shop_id) + " ) and shop_id = " + Conversions.ToString(suppPurchaseReturn2.ProInv.shop_id);
						num9 = Conversions.ToDouble(SQLHelper.ExecuteScaler(trans, CommandType.Text, empty2, null));
					}
					if (num9 == 0.0)
					{
						empty2 = "SELECT     Avg_Cost_Price  FROM         tblProductItem WHERE     (Product_Item_ID = " + Conversions.ToString(suppPurchaseReturn2.ProInv.Product_Item_ID) + ")  ";
						num9 = Conversions.ToDouble(SQLHelper.ExecuteScaler(trans, CommandType.Text, empty2, null));
					}
					suppPurchaseReturn2.ProInv.Product_Unit_Price = Math.Round(num9, global::Utility.Utility.gintAmountRound);
					suppPurchaseReturn2.ProInv.Gross_Unit_Price = Math.Round(num9, global::Utility.Utility.gintAmountRound);
					suppPurchaseReturn2.ProInv.product_ref_no = "";
					suppPurchaseReturn2.ProInv.expiry_date = expiry_date;
					suppPurchaseReturn2.ProInv.Purchase_factor = 1.0;
					if (filterDataFromDataTable2.Count > 0)
					{
						ProductionInventory proInv2 = suppPurchaseReturn2.ProInv;
						Type typeFromHandle2 = typeof(Math);
						object[] array5 = new object[2]
						{
							RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(filterDataFromDataTable2[0]["Price"])), 0, RuntimeHelpers.GetObjectValue(filterDataFromDataTable2[0]["Price"]))),
							global::Utility.Utility.gintAmountRound
						};
						object[] arguments2 = array5;
						bool[] array2 = new bool[2] { false, true };
						object value2 = NewLateBinding.LateGet(null, typeFromHandle2, "Round", arguments2, null, null, array2);
						if (array2[1])
						{
							global::Utility.Utility.gintAmountRound = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array5[1]), typeof(int));
						}
						proInv2.price = Conversions.ToDouble(value2);
					}
					suppPurchaseReturn2.ProInv.pro_Weight = 0;
					suppPurchaseReturn2.ProInv.RowState = "New";
					suppPurchaseReturn2.lstProInventory.Add(suppPurchaseReturn2.ProInv);
					num9 = 0.0;
					num7 = (short)unchecked(num7 + 1);
				}
				suppPurchaseReturn2.return_amount = Conversions.ToDouble(suppPurchaseReturn2.CalculateReturnAmount());
				suppPurchaseReturn2 = null;
				return suppPurchaseReturn;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
		}
	}

	private SupplierInvoice FillGRN(DataTable ReturningProductsDataTable, DataTable SellingProductsDataTable, string strSKUIDs, SqlTransaction trans, long SupplierId, int ShopId, string POSCode, string Source, bool isRecursive)
	{
		checked
		{
			try
			{
				SupplierInvoice supplierInvoice = new SupplierInvoice();
				SupplierInvoice supplierInvoice2 = supplierInvoice;
				supplierInvoice2.shop_id = ShopId;
				supplierInvoice2.invoice_id = (int)Math.Round(CommonDAL.GetInvoiceID(supplierInvoice2.shop_id, trans));
				supplierInvoice2.batch_no = (int)Math.Round(CommonDAL.GetNextBatchNo(supplierInvoice2.shop_id, global::Utility.Utility.EnumTransactionType.Purchase, trans) + 1.0);
				supplierInvoice2.invoice_no = "AS" + Conversions.ToString(CommonDAL.GetNextAssemblyInvoiceNo(supplierInvoice2.shop_id, trans) + 1);
				supplierInvoice2.invoice_date = CBOCollectionDAL.GetServerDateTime();
				supplierInvoice2.prev_invoice_date = CBOCollectionDAL.GetServerDateTime().Date;
				supplierInvoice2.shop_id = supplierInvoice2.shop_id;
				supplierInvoice2.supplier_id = (int)SupplierId;
				supplierInvoice2.payment_mode = global::Utility.Utility.EnumSaleTransactionType.Credit.ToString();
				supplierInvoice2.due_date = CBOCollectionDAL.GetServerDateTime().Date;
				supplierInvoice2.bill_no = string.Empty;
				supplierInvoice2.batch_type = global::Utility.Utility.EnumTransactionType.Purchase.ToString();
				supplierInvoice2.bill_date = CBOCollectionDAL.GetServerDateTime().Date.Date;
				supplierInvoice2.IsAssembly = true;
				supplierInvoice2.po_id = 0;
				supplierInvoice2.sales_tax = 0.0;
				supplierInvoice2.GRN_Comment = string.Empty;
				supplierInvoice2.transaction_time = CBOCollectionDAL.GetServerDateTime();
				supplierInvoice2.LoadingExp = 0.0;
				supplierInvoice2.FreightExp = 0.0;
				supplierInvoice2.OtherExp = 0.0;
				supplierInvoice2.pos_code = POSCode;
				supplierInvoice2.GRNSource = Source;
				DataTable dataTable = new DataTable();
				dataTable = SellingProductsDataTable.Clone();
				string[] array = strSKUIDs.Split(',');
				foreach (string text in array)
				{
					DataRow[] array2 = SellingProductsDataTable.Select("ProductAssID = " + text);
					if (array2.Length != 0)
					{
						DataRow dataRow = dataTable.NewRow();
						dataRow["ProductItemId"] = RuntimeHelpers.GetObjectValue(array2[0]["ProductAssID"]);
						dataRow["Qty"] = RuntimeHelpers.GetObjectValue(array2[0]["GridQty"]);
						dataTable.Rows.Add(dataRow);
					}
				}
				if (isRecursive)
				{
					foreach (DataRow row in SellingProductsDataTable.Rows)
					{
						if (isAssemblyProduct(Conversions.ToInteger(row["ProductItemId"]), trans, ShopId))
						{
							dataTable.ImportRow(row);
						}
					}
				}
				short num = (short)(dataTable.Rows.Count - 1);
				short num2 = 0;
				while (true)
				{
					short num3 = num2;
					short num4 = num;
					if (num3 > num4)
					{
						break;
					}
					supplierInvoice2.ProInv = new ProductionInventory();
					supplierInvoice2.ProInv.transaction_date = CBOCollectionDAL.GetServerDateTime().Date;
					supplierInvoice2.ProInv.shop_id = supplierInvoice2.shop_id;
					supplierInvoice2.ProInv.Product_Item_ID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(dataTable.Rows[num2]["ProductItemID"]));
					supplierInvoice2.ProInv.transfer_quantity = Conversion.Val(RuntimeHelpers.GetObjectValue(dataTable.Rows[num2]["Qty"]));
					supplierInvoice2.ProInv.comments = string.Empty;
					supplierInvoice2.ProInv.Batch_No = supplierInvoice2.batch_no;
					supplierInvoice2.ProInv.batch_type = global::Utility.Utility.EnumTransactionType.Purchase.ToString();
					string commandText = "SELECT     Avg_Cost_Price  FROM         tblProductItem WHERE     (Product_Item_ID = " + Conversions.ToString(supplierInvoice2.ProInv.Product_Item_ID) + ")  ";
					double value = Conversions.ToDouble(SQLHelper.ExecuteScaler(trans, CommandType.Text, commandText, null));
					supplierInvoice2.ProInv.Gross_Unit_Price = Math.Round(value, global::Utility.Utility.gintAmountRound);
					supplierInvoice2.ProInv.Product_Unit_Price = Math.Round(value, global::Utility.Utility.gintAmountRound);
					supplierInvoice2.ProInv.product_ref_no = string.Empty;
					supplierInvoice2.ProInv.Product_distcount = 0.0;
					supplierInvoice2.ProInv.Product_Sampling = 0.0;
					supplierInvoice2.ProInv.Product_scheme = 0.0;
					supplierInvoice2.ProInv.product_batch_no = "";
					supplierInvoice2.ProInv.Purchase_qty = supplierInvoice2.ProInv.transfer_quantity;
					supplierInvoice2.ProInv.Purchase_Unit = string.Empty;
					supplierInvoice2.ProInv.Purchase_factor = 1.0;
					supplierInvoice2.ProInv.Sale_Tax = 0.0;
					supplierInvoice2.ProInv.Product_Discount_amount = 0.0;
					supplierInvoice2.ProInv.Sale_Tax_Amount = 0.0;
					supplierInvoice2.ProInv.Tax_At_Retail_Price = 0.0;
					DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSKUList.ToString()], "[Product Item ID] = " + Conversions.ToString(supplierInvoice2.ProInv.Product_Item_ID));
					if (filterDataFromDataTable.Count > 0)
					{
						ProductionInventory proInv = supplierInvoice2.ProInv;
						Type typeFromHandle = typeof(Math);
						object[] array3 = new object[2]
						{
							RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["Price"])), 0, RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["Price"]))),
							global::Utility.Utility.gintAmountRound
						};
						object[] arguments = array3;
						bool[] array4 = new bool[2] { false, true };
						object value2 = NewLateBinding.LateGet(null, typeFromHandle, "Round", arguments, null, null, array4);
						if (array4[1])
						{
							global::Utility.Utility.gintAmountRound = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(int));
						}
						proInv.price = Conversions.ToDouble(value2);
					}
					supplierInvoice2.ProInv.N_Rate = supplierInvoice2.ProInv.price;
					supplierInvoice2.ProInv.pro_Weight = 0;
					supplierInvoice2.ProInv.RowState = "New";
					supplierInvoice2.lstProInventory.Add(supplierInvoice2.ProInv);
					num2 = (short)unchecked(num2 + 1);
				}
				short num5 = (short)(ReturningProductsDataTable.Rows.Count - 1);
				short num6 = 0;
				while (true)
				{
					short num7 = num6;
					short num4 = num5;
					if (num7 > num4)
					{
						break;
					}
					supplierInvoice2.ProInv = new ProductionInventory();
					supplierInvoice2.ProInv.transaction_date = CBOCollectionDAL.GetServerDateTime().Date;
					supplierInvoice2.ProInv.shop_id = supplierInvoice2.shop_id;
					supplierInvoice2.ProInv.Product_Item_ID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(ReturningProductsDataTable.Rows[num6]["ProductItemID"]));
					supplierInvoice2.ProInv.transfer_quantity = Math.Abs(Conversion.Val(RuntimeHelpers.GetObjectValue(ReturningProductsDataTable.Rows[num6]["Qty"])));
					supplierInvoice2.ProInv.comments = string.Empty;
					supplierInvoice2.ProInv.Batch_No = supplierInvoice2.batch_no;
					supplierInvoice2.ProInv.batch_type = global::Utility.Utility.EnumTransactionType.Purchase.ToString();
					string commandText2 = "SELECT     Avg_Cost_Price  FROM         tblProductItem WHERE     (Product_Item_ID = " + Conversions.ToString(supplierInvoice2.ProInv.Product_Item_ID) + ")  ";
					double value3 = Conversions.ToDouble(SQLHelper.ExecuteScaler(trans, CommandType.Text, commandText2, null));
					supplierInvoice2.ProInv.Gross_Unit_Price = Math.Round(value3, global::Utility.Utility.gintAmountRound);
					supplierInvoice2.ProInv.Product_Unit_Price = Math.Round(value3, global::Utility.Utility.gintAmountRound);
					supplierInvoice2.ProInv.product_ref_no = string.Empty;
					supplierInvoice2.ProInv.Product_distcount = 0.0;
					supplierInvoice2.ProInv.Product_Sampling = 0.0;
					supplierInvoice2.ProInv.Product_scheme = 0.0;
					supplierInvoice2.ProInv.product_batch_no = "";
					supplierInvoice2.ProInv.Purchase_qty = supplierInvoice2.ProInv.transfer_quantity;
					supplierInvoice2.ProInv.Purchase_Unit = string.Empty;
					supplierInvoice2.ProInv.Purchase_factor = 1.0;
					supplierInvoice2.ProInv.Sale_Tax = 0.0;
					supplierInvoice2.ProInv.Product_Discount_amount = 0.0;
					supplierInvoice2.ProInv.Sale_Tax_Amount = 0.0;
					supplierInvoice2.ProInv.Tax_At_Retail_Price = 0.0;
					DataView filterDataFromDataTable2 = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSKUList.ToString()], "[Product Item ID] = " + Conversions.ToString(supplierInvoice2.ProInv.Product_Item_ID));
					if (filterDataFromDataTable2.Count > 0)
					{
						ProductionInventory proInv2 = supplierInvoice2.ProInv;
						Type typeFromHandle2 = typeof(Math);
						object[] array5 = new object[2]
						{
							RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(filterDataFromDataTable2[0]["Price"])), 0, RuntimeHelpers.GetObjectValue(filterDataFromDataTable2[0]["Price"]))),
							global::Utility.Utility.gintAmountRound
						};
						object[] arguments2 = array5;
						bool[] array4 = new bool[2] { false, true };
						object value4 = NewLateBinding.LateGet(null, typeFromHandle2, "Round", arguments2, null, null, array4);
						if (array4[1])
						{
							global::Utility.Utility.gintAmountRound = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array5[1]), typeof(int));
						}
						proInv2.price = Conversions.ToDouble(value4);
					}
					supplierInvoice2.ProInv.N_Rate = supplierInvoice2.ProInv.price;
					supplierInvoice2.ProInv.pro_Weight = 0;
					supplierInvoice2.ProInv.RowState = "New";
					supplierInvoice2.lstProInventory.Add(supplierInvoice2.ProInv);
					num6 = (short)unchecked(num6 + 1);
				}
				supplierInvoice2.invoice_amount = Conversions.ToDouble(supplierInvoice2.CalculateInvoiceAmount());
				supplierInvoice2.total_amount = supplierInvoice2.invoice_amount;
				supplierInvoice2.User = new SecurityUser();
				supplierInvoice2.User.UserID = global::Utility.Utility.gobjUserID;
				supplierInvoice2.User.POSCode = global::Utility.Utility.gobjPOSCode;
				supplierInvoice2 = null;
				return supplierInvoice;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
		}
	}

	private bool isAssemblyProduct(int ProductItemId, SqlTransaction trans, int ShopId)
	{
		try
		{
			string text = "";
			text = "select isnull(PA.AssemblyConsumptionLevel,2) from tblProductItem I inner join tbldefproducts P on p.Product_Id = I.Product_Id  Inner join tbldefProductAssembly PA on PA.Product_Item_Id_Assembly = I.Product_Item_Id  where isnull(P.Basic_designed,1) = 2 And I.Product_Item_Id = " + Conversions.ToString(ProductItemId) + " ";
			int num = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(trans, CommandType.Text, text, null)));
			if (num <= 0)
			{
				return false;
			}
			text = "select isnull(Config_Value,2) from tblshopConfiguration where config_name = 'AssemblyConsumptionLevel' and shop_id = " + Conversions.ToString(ShopId) + " ";
			int num2 = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(trans, CommandType.Text, text, null)));
			if (num2 == num)
			{
				return true;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		bool result = default(bool);
		return result;
	}
}
