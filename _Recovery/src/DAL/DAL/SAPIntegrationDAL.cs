using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;

namespace DAL;
public class SAPIntegrationDAL
{
	private int userId;

	public SAPIntegrationDAL()
	{
		userId = 0;
	}

	public DataTable getSizes()
	{
		string empty = string.Empty;
		try
		{
			DateTime lastSyncDate = GetLastSyncDate("B1Size");
			empty = " Select LineItemCode as [Line Item], sizename as [Size Name], sizecode as [Size Code] from B1Size where transactionTime > '" + Conversions.ToString(lastSyncDate) + "' ";
			return new DALReports().GetDataTable(empty);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public DataTable getColors()
	{
		string empty = string.Empty;
		try
		{
			DateTime lastSyncDate = GetLastSyncDate("B1Color");
			empty = " Select LineItemCode as [Line Item], ColorName as [Color Name], ColorCode as [Color Code] from B1Color where transactionTime > '" + Conversions.ToString(lastSyncDate) + "' ";
			return new DALReports().GetDataTable(empty);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public DataTable getLineItems()
	{
		string empty = string.Empty;
		try
		{
			DateTime lastSyncDate = GetLastSyncDate("B1lineitems");
			empty = " Select LineitemName [Line Item Name], LineItemCode as [Line Item Code], assortmentEnabled as [Assortment Enabled] from B1lineitems where transactionTime > '" + Conversions.ToString(lastSyncDate) + "' ";
			return new DALReports().GetDataTable(empty);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public DataTable getProducts()
	{
		string empty = string.Empty;
		try
		{
			DateTime lastSyncDate = GetLastSyncDate("B1Product");
			empty = " Select LineItemCode as [Line Item Code], ProductCode [Product Code], SizeCode as [Size Code], ColorCode as [Color Code], ItemName as [Item Name] from B1Product where transactionTime > '" + Conversions.ToString(lastSyncDate) + "' ";
			return new DALReports().GetDataTable(empty);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public DateTime GetLastSyncDate(string tableName)
	{
		string empty = string.Empty;
		try
		{
			empty = "Select SyncTime from B1syncConfiguration where tableName = '" + tableName + "'";
			object objectValue = RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, empty, null));
			if ((objectValue == null) | Information.IsDBNull(RuntimeHelpers.GetObjectValue(objectValue)))
			{
				return Convert.ToDateTime(DateTime.MinValue.ToString());
			}
			return Convert.ToDateTime(RuntimeHelpers.GetObjectValue(objectValue));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public bool Import(SAPIntegration obj)
	{
		userId = obj.userId;
		DateTime lastSyncDate = GetLastSyncDate("b1Product");
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		string empty = string.Empty;
		checked
		{
			try
			{
				DataTable dataTable = obj.dtProducts.DefaultView.ToTable(true, "lineitemcode");
				DataTable dataTable2 = obj.dtProducts.DefaultView.ToTable(true, "sizeCode", "lineitemcode");
				DataTable dataTable3 = obj.dtProducts.DefaultView.ToTable(true, "ColorCode", "lineitemcode");
				int num = default(int);
				foreach (DataRow row in dataTable.Rows)
				{
					AddLineItems(Conversions.ToString(row["lineitemcode"]), Conversions.ToString(row["lineitemcode"]), assortmentEnable: true, "LineItems", sqlTransaction);
					num++;
				}
				num = 0;
				foreach (DataRow row2 in dataTable2.Rows)
				{
					B1Size b1Size = new B1Size();
					b1Size.LineItemCode = Conversions.ToString(row2["lineitemcode"]);
					b1Size.SizeCode = Conversions.ToString(row2["sizeCode"]);
					b1Size.SizeName = Conversions.ToString(row2["sizeCode"]);
					AddSizes(b1Size, "", sqlTransaction);
					num++;
				}
				num = 0;
				foreach (DataRow row3 in dataTable3.Rows)
				{
					B1Color b1Color = new B1Color();
					b1Color.LineItemCode = Conversions.ToString(row3["lineitemcode"]);
					b1Color.ColorCode = Conversions.ToString(row3["ColorCode"]);
					b1Color.ColorName = Conversions.ToString(row3["ColorCode"]);
					AddColors(b1Color, "", sqlTransaction);
					num++;
				}
				DataTable dataTable4 = obj.dtProducts.Copy().DefaultView.ToTable(true, "lineitemcode", "productcode", "itemName");
				DataTable dataTable5 = obj.dtProducts.Copy();
				List<Size> list = new List<Size>();
				List<Combinations> list2 = new List<Combinations>();
				if (dataTable4 != null && dataTable4.Rows.Count > 0)
				{
					foreach (DataRow row4 in dataTable4.Rows)
					{
						list = new List<Size>();
						list2 = new List<Combinations>();
						LineItem lineItem = AddLineItems(Conversions.ToString(row4["lineitemcode"]), Conversions.ToString(row4["lineitemcode"]), assortmentEnable: true, "Products", sqlTransaction);
						Product product = new Product();
						product.LineItemID = lineItem.LineItemID;
						product.ItemName = Conversions.ToString(row4["itemName"]);
						product.ProductCode = Conversions.ToString(row4["productcode"]);
						product.ProductNumber = Conversions.ToString(row4["productcode"]);
						product.OtherCode = "";
						product.ProductThumbnail = "";
						product.ProductPic = "";
						product.CalendarSeasonID = 0;
						product.CategoryID = 0;
						product.SubCategoryID = 0;
						product.ProductGroupID = 0;
						product.AgeGroupsID = 0;
						product.PackagingCodeId = 0;
						product.ProductLifeType = 0;
						product.Gender = 0;
						product.ValueAdditionByID = 0;
						product.SupplierID = 0;
						product.AcquireType = 0;
						product.PurchaseType = 0;
						product.ManufactureType = 0;
						product.PurConUnit = 1;
						product.SaleTaxCodeID = 0;
						product.VAT = 0.0;
						product.NumberOfPieces = 0.0;
						product.BasicDesigned = 1;
						product.PurConFactor = 1.0;
						product.SaleTax = 0.0;
						product.TaxAtRetailPrice = true;
						product.VATType = Conversions.ToString(1);
						product.AverageCost = 0.0;
						product.Price = 0.0;
						product.CostType = 1;
						product.OpeningDate = DateTime.Now;
						product.Status = 1;
						product.CreationDate = DateTime.Now;
						product.TechnicalDetails = "";
						product.IsDefault = 0;
						product.IsUserDefine = false;
						product.BarcodePrint = false;
						product.DeleteSizeIDs = string.Empty;
						product.DeleteSizeIDs = string.Empty;
						product.FloatingPrice = false;
						product.CurrencyID = 0;
						product.InternalComments = "SAP";
						product.ActivityLog.ShopID = -1;
						product.ActivityLog.ScreenTitle = "SAP Integration";
						product.ActivityLog.LogGroup = "Configuration";
						product.ActivityLog.Source = "SAP Integration";
						product.ActivityLog.UserID = userId;
						product.EnteredBy = userId;
						product.EnteredDate = CBOCollectionDAL.GetServerDateTime();
						product.EditedBy = userId;
						product.EditedDate = CBOCollectionDAL.GetServerDateTime();
						product.AllowBelowCost = true;
						product.AllowPriceChange = true;
						foreach (DataRow row5 in dataTable5.Rows)
						{
							if ((Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row4["lineitemcode"], row5["lineitemcode"], TextCompare: true) && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row4["productcode"], row5["productcode"], TextCompare: true)) ? true : false)
							{
								B1Size b1Size2 = new B1Size();
								b1Size2.SizeCode = Conversions.ToString(row5["sizeCode"]);
								b1Size2.SizeName = Conversions.ToString(row5["sizeCode"]);
								b1Size2.LineItemCode = Conversions.ToString(row5["lineitemcode"]);
								int sizeID = AddSizes(b1Size2, "Products", sqlTransaction);
								Size size = new Size();
								size.SizeID = sizeID;
								list.Add(size);
								B1Color b1Color2 = new B1Color();
								b1Color2.ColorCode = Conversions.ToString(row5["ColorCode"]);
								b1Color2.ColorName = Conversions.ToString(row5["ColorCode"]);
								b1Color2.LineItemCode = Conversions.ToString(row5["lineitemcode"]);
								int combinationID = AddColors(b1Color2, "Products", sqlTransaction);
								Combinations combinations = new Combinations();
								combinations.CombinationID = combinationID;
								list2.Add(combinations);
							}
						}
						product.Sizes = list;
						product.Combinations = list2;
						if (new ProductDAL().Add(product, sqlTransaction))
						{
							UpdateSyncTime("B1product", sqlTransaction, UseCurrentDate: true, DateTime.MinValue);
						}
					}
				}
				sqlTransaction.Commit();
				return true;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				sqlTransaction.Rollback();
				throw ex2;
			}
			finally
			{
				sqlConnection.Close();
			}
		}
	}

	public bool ExportSalesData(List<ARInvoice> lstSalesDetail, List<ARMOPDetails> lstCards, [Optional][DateTimeConstant(0L)] DateTime TransferDate, [Optional][DateTimeConstant(0L)] DateTime startDate)
	{
		StringBuilder stringBuilder = new StringBuilder();
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			foreach (ARInvoice item in lstSalesDetail)
			{
				stringBuilder = new StringBuilder();
				stringBuilder.AppendLine(" INSERT INTO ARInvoice(CardCode,DocDate,FlgPosted,Flg1,CashSales,CreditSales) VALUES (");
				stringBuilder.AppendLine(" '" + item.CardCode + "','" + item.DocDate.ToString("yyyy-MM-dd HH:mm:ss.fff") + "', 0, 0, " + Conversions.ToString(item.CashSales) + ", " + Conversions.ToString(item.CreditSales) + ") Select Ident_Current('ARInvoice') ");
				item.DocEntry = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, stringBuilder.ToString(), null));
				foreach (ARInvoiceItems lstItem in item.lstItems)
				{
					stringBuilder = new StringBuilder();
					stringBuilder.AppendLine(" INSERT INTO ARInvoiceItem(DocEntry,LineNum,ItemCode,Quantity,Price,Discounts,Tax,Total) VALUES( ");
					stringBuilder.AppendLine(" " + Conversions.ToString(item.DocEntry) + ", '" + item.CardCode + "' , '" + lstItem.ItemCode + "', " + Conversions.ToString(lstItem.Quantity) + ", " + Conversions.ToString(lstItem.Price) + ", " + Conversions.ToString(lstItem.Discounts) + ", " + Conversions.ToString(lstItem.Tax) + ", " + Conversions.ToString(lstItem.Total) + ") ");
					SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, stringBuilder.ToString(), null);
				}
			}
			foreach (ARMOPDetails lstCard in lstCards)
			{
				stringBuilder = new StringBuilder();
				stringBuilder.AppendLine(" INSERT INTO ARMOPDetails(CardCode,BankCode,Amount, saleDate) VALUES( ");
				stringBuilder.AppendLine(" '" + lstCard.ShopCode + "', '" + lstCard.BankCode + "', " + Conversions.ToString(lstCard.Amount) + ", '" + lstCard.SaleDate.ToString("yyyy-MM-dd HH:mm:ss.fff") + "') ");
				SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, stringBuilder.ToString(), null);
			}
			UpdateSyncTime("Sales", sqlTransaction, UseCurrentDate: false, TransferDate);
			DataTable maxSyncDates = GetMaxSyncDates(TransferDate);
			DataTable fromDates = GetFromDates();
			DataColumn dataColumn = new DataColumn();
			dataColumn.DataType = typeof(DateTime);
			dataColumn.ColumnName = "synDateTo";
			maxSyncDates.Columns.Add(dataColumn);
			maxSyncDates.AcceptChanges();
			if (maxSyncDates.Rows.Count > 0)
			{
				if (fromDates.Rows.Count > 0)
				{
					foreach (DataRow row in maxSyncDates.Rows)
					{
						foreach (DataRow row2 in fromDates.Rows)
						{
							if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row.ItemArray[0], row2.ItemArray[0], TextCompare: true))
							{
								row[2] = RuntimeHelpers.GetObjectValue(row2.ItemArray[1]);
							}
						}
					}
					maxSyncDates.AcceptChanges();
				}
				foreach (DataRow row3 in maxSyncDates.Rows)
				{
					stringBuilder = new StringBuilder();
					stringBuilder.AppendLine(" INSERT INTO B1SyncConfigurationSales(ShopId,DateFrom,DateTo,SyncDateFrom,SyncDateTo) VALUES  ");
					stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" ( ", row3.ItemArray[0]), ", '"), startDate.ToString("yyyy-MM-dd HH:mm:ss.fff")), "', '"), TransferDate.ToString("yyyy-MM-dd HH:mm:ss.fff")), "','"), Convert.ToDateTime(RuntimeHelpers.GetObjectValue(row3.ItemArray[2])).ToString("yyyy-MM-dd HH:mm:ss.fff")), "', '"), Convert.ToDateTime(RuntimeHelpers.GetObjectValue(row3.ItemArray[1])).ToString("yyyy-MM-dd HH:mm:ss.fff")), "') ")));
					SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, stringBuilder.ToString(), null);
				}
			}
			sqlTransaction.Commit();
			return true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			sqlTransaction.Rollback();
			throw ex2;
		}
		finally
		{
			sqlConnection.Close();
		}
	}

	public int AddSizes(B1Size objSize, string calledFrom, SqlTransaction trans)
	{
		string empty = string.Empty;
		try
		{
			int num = 0;
			empty = " select size_id, comments from tblDefSizes where field_code = '" + objSize.SizeCode + "' and line_item_id = " + Conversions.ToString(GetLineItemId(objSize.LineItemCode, trans)) + " ";
			DataTable dataTable = new DALReports().GetDataTable(empty, trans);
			Size size = default(Size);
			if (dataTable != null && dataTable.Rows.Count > 0)
			{
				size = new Size();
				size.SizeID = Conversions.ToInteger(dataTable.Rows[0]["size_id"]);
				size.Comments = dataTable.Rows[0]["comments"].ToString();
			}
			LineItem lineItem = AddLineItems(objSize.LineItemCode, "", assortmentEnable: false, "", trans);
			if (size == null)
			{
				size = new Size();
				size.SizeCode = objSize.SizeCode;
				size.SizeName = objSize.SizeName;
				size.LineItemID = lineItem.LineItemID;
				size.Comments = "SAP";
				size.EnteredBy = userId;
				if (new SizeDAL().Add(size, trans))
				{
					UpdateSyncTime("B1size", trans, UseCurrentDate: true, DateTime.MinValue);
					return size.SizeID;
				}
			}
			else
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(calledFrom, "Products", TextCompare: true) == 0)
				{
					return Convert.ToInt32(size.SizeID);
				}
				size.SizeCode = objSize.SizeCode;
				size.SizeName = objSize.SizeName;
				size.LineItemID = lineItem.LineItemID;
				size.EnteredBy = userId;
				if (new SizeDAL().Update(size, trans))
				{
					UpdateSyncTime("B1size", trans, UseCurrentDate: true, DateTime.MinValue);
					return size.SizeID;
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		int result = default(int);
		return result;
	}

	public int AddColors(B1Color objColor, string calledFrom, SqlTransaction trans)
	{
		string empty = string.Empty;
		try
		{
			empty = " select combinition_id, comments from tblDefCombinitions where field_code = '" + objColor.ColorCode + "' and line_item_id = " + Conversions.ToString(GetLineItemId(objColor.LineItemCode, trans)) + " ";
			DataTable dataTable = new DALReports().GetDataTable(empty, trans);
			Combinations combinations = default(Combinations);
			if (dataTable != null && dataTable.Rows.Count != 0)
			{
				combinations = new Combinations();
				combinations.CombinationID = Conversions.ToInteger(dataTable.Rows[0]["combinition_id"]);
				combinations.Comments = dataTable.Rows[0]["comments"].ToString();
			}
			LineItem lineItem = AddLineItems(objColor.LineItemCode, "", assortmentEnable: false, "", trans);
			if (combinations == null)
			{
				combinations = new Combinations();
				combinations.CombinationCode = objColor.ColorCode;
				combinations.CombinationName = objColor.ColorName;
				combinations.LineItemID = lineItem.LineItemID;
				combinations.Comments = "SAP";
				combinations.EnteredBy = userId;
				if (new CombinationDAL().Add(combinations, trans))
				{
					UpdateSyncTime("B1Color", trans, UseCurrentDate: true, DateTime.MinValue);
					return combinations.CombinationID;
				}
			}
			else
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(calledFrom, "Products", TextCompare: true) == 0)
				{
					return Convert.ToInt32(combinations.CombinationID);
				}
				combinations.CombinationCode = objColor.ColorCode;
				combinations.CombinationName = objColor.ColorName;
				combinations.LineItemID = lineItem.LineItemID;
				combinations.EnteredBy = userId;
				if (new CombinationDAL().Update(combinations, trans))
				{
					UpdateSyncTime("B1Color", trans, UseCurrentDate: true, DateTime.MinValue);
					return combinations.CombinationID;
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		int result = default(int);
		return result;
	}

	public LineItem AddLineItems(string LICode, string LIName, bool assortmentEnable, string calledFrom, SqlTransaction trans, bool Auto = false)
	{
		string empty = string.Empty;
		try
		{
			empty = " select line_item_id as [LineItemID], field_name as [LineItemName], field_code as [LineItemCode], IsAssortmentEnabled, product_code, comments from tblDefLineItems where field_code = '" + LICode + "' ";
			DataTable dataTable = new DALReports().GetDataTable(empty, trans);
			LineItem lineItem = default(LineItem);
			if (dataTable != null && dataTable.Rows.Count > 0)
			{
				lineItem = new LineItem();
				lineItem.LineItemID = Conversions.ToInteger(dataTable.Rows[0]["LineItemID"]);
				lineItem.LineItemName = dataTable.Rows[0]["LineItemName"].ToString();
				lineItem.LineItemCode = dataTable.Rows[0]["LineItemCode"].ToString();
				lineItem.ProductCode = dataTable.Rows[0]["product_code"].ToString();
				lineItem.Comments = dataTable.Rows[0]["comments"].ToString();
				lineItem.WithSizeAndColor = Conversions.ToBoolean(dataTable.Rows[0]["IsAssortmentEnabled"]);
				lineItem.EnteredBy = userId;
				lineItem.EditedBy = userId;
				lineItem.isOneLoadLineItem = false;
			}
			if (lineItem == null)
			{
				lineItem = new LineItem();
				lineItem.LineItemCode = LIName;
				lineItem.LineItemName = LIName;
				lineItem.ProductCode = LICode;
				lineItem.Comments = "SAP";
				lineItem.WithSizeAndColor = assortmentEnable;
				lineItem.EnteredBy = userId;
				lineItem.isOneLoadLineItem = false;
				if (new LineItemDAL().Add(lineItem, trans, Auto))
				{
					UpdateSyncTime("B1lineitems", trans, UseCurrentDate: true, DateTime.MinValue);
					return lineItem;
				}
			}
			else
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(calledFrom, "Products", TextCompare: true) == 0)
				{
					return lineItem;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(calledFrom, "LineItems", TextCompare: true) != 0)
				{
					return lineItem;
				}
				if (new LineItemDAL().Update(lineItem, trans))
				{
					UpdateSyncTime("B1lineitems", trans, UseCurrentDate: true, DateTime.MinValue);
					return lineItem;
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		LineItem result = default(LineItem);
		return result;
	}

	public LineItem InsertLineItems(string LICode, string LIName, bool assortmentEnable, string calledFrom, SqlTransaction trans, bool Auto = false)
	{
		string empty = string.Empty;
		try
		{
			empty = " select line_item_id as [LineItemID], field_name as [LineItemName], field_code as [LineItemCode], IsAssortmentEnabled, product_code, comments from tblDefLineItems where Product_code = '" + LICode + "' ";
			DataTable dataTable = new DALReports().GetDataTable(empty, trans);
			LineItem lineItem = default(LineItem);
			if (dataTable != null && dataTable.Rows.Count > 0)
			{
				lineItem = new LineItem();
				lineItem.LineItemID = Conversions.ToInteger(dataTable.Rows[0]["LineItemID"]);
				lineItem.LineItemName = dataTable.Rows[0]["LineItemName"].ToString();
				lineItem.LineItemCode = dataTable.Rows[0]["LineItemCode"].ToString();
				lineItem.ProductCode = dataTable.Rows[0]["product_code"].ToString();
				lineItem.Comments = dataTable.Rows[0]["comments"].ToString();
				lineItem.WithSizeAndColor = Conversions.ToBoolean(dataTable.Rows[0]["IsAssortmentEnabled"]);
				lineItem.EnteredBy = userId;
				lineItem.EditedBy = userId;
				lineItem.isOneLoadLineItem = false;
			}
			if (lineItem == null)
			{
				lineItem = new LineItem();
				lineItem.LineItemCode = LIName;
				lineItem.LineItemName = LIName;
				lineItem.ProductCode = LICode;
				lineItem.Comments = "ERP";
				lineItem.WithSizeAndColor = assortmentEnable;
				lineItem.EnteredBy = userId;
				lineItem.isOneLoadLineItem = false;
				if (new LineItemDAL().Add(lineItem, trans, Auto))
				{
					UpdateSyncTime("B1lineitems", trans, UseCurrentDate: true, DateTime.MinValue);
					return lineItem;
				}
			}
			else
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(calledFrom, "Products", TextCompare: true) == 0)
				{
					return lineItem;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(calledFrom, "LineItems", TextCompare: true) != 0)
				{
					return lineItem;
				}
				if (new LineItemDAL().Update(lineItem, trans))
				{
					UpdateSyncTime("B1lineitems", trans, UseCurrentDate: true, DateTime.MinValue);
					return lineItem;
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		LineItem result = default(LineItem);
		return result;
	}

	public int AddProducts(B1Products objProduct, SqlTransaction trans)
	{
		string empty = string.Empty;
		try
		{
			LineItem lineItem = AddLineItems(objProduct.lineItemCode, "", assortmentEnable: true, "Products", trans);
			B1Color b1Color = new B1Color();
			b1Color.LineItemCode = objProduct.lineItemCode;
			b1Color.ColorCode = objProduct.colorCode;
			b1Color.ColorName = objProduct.colorCode;
			int num = AddColors(b1Color, "Products", trans);
			B1Size b1Size = new B1Size();
			b1Size.LineItemCode = objProduct.sizeCode;
			b1Size.SizeCode = objProduct.sizeCode;
			b1Size.SizeName = objProduct.sizeCode;
			int num2 = AddSizes(b1Size, "Products", trans);
			empty = " select product_item_id from tblDefProducts D inner join tblproductItem P on D.product_id = P.product_id where D.product_code= 'CR11111' and  D.line_item_id = " + Conversions.ToString(lineItem.LineItemID) + " and p.size_id = " + Conversions.ToString(num2) + " and p.combinition_id = " + Conversions.ToString(num) + " ";
			DataTable dataTable = new DALReports().GetDataTable(empty, trans);
			if (dataTable == null || dataTable.Rows.Count > 0)
			{
			}
			empty = " select lineitemcode, productcode from b1Product group by lineitemcode, productcode ";
			DataTable dataTable2 = new DALReports().GetDataTable(empty, trans);
			foreach (DataRow row in dataTable2.Rows)
			{
			}
			int result = default(int);
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public int UpdateSyncTime(string tableName, SqlTransaction trans, [Optional][DefaultParameterValue(true)] bool UseCurrentDate, [Optional][DateTimeConstant(0L)] DateTime TransferDate)
	{
		string empty = string.Empty;
		try
		{
			empty = " Select tableName from B1syncConfiguration where tableName = '" + tableName + "' ";
			object objectValue = RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(trans, CommandType.Text, empty, null));
			empty = ((objectValue == null) ? ((!UseCurrentDate) ? (" insert into B1syncConfiguration (TableName, SyncTime) VALUES ('" + tableName + "', '" + TransferDate.ToString("yyyy-MM-dd HH:mm:ss.fff") + "') ") : (" insert into B1syncConfiguration (TableName, SyncTime) VALUES ('" + tableName + "', GetDate()) ")) : ((!UseCurrentDate) ? (" update B1syncConfiguration set SyncTime = '" + TransferDate.ToString("yyyy-MM-dd HH:mm:ss.fff") + "' where tableName = '" + tableName + "'  ") : (" update B1syncConfiguration set SyncTime = getDate() where tableName = '" + tableName + "'  ")));
			string commandText = empty;
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected);
			int result = default(int);
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public int GetLineItemId(string LICode, SqlTransaction trans)
	{
		string empty = string.Empty;
		try
		{
			empty = " select line_item_id from tbldeflineitems where field_code = '" + LICode + "' ";
			return Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, empty, null));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public DataTable GetSalesData(DateTime startDate, DateTime endDate)
	{
		StringBuilder stringBuilder = new StringBuilder();
		try
		{
			DataTable maxSyncDates = GetMaxSyncDates(endDate);
			DataTable fromDates = GetFromDates();
			DataColumn dataColumn = new DataColumn();
			dataColumn.DataType = typeof(DateTime);
			dataColumn.ColumnName = "synDateTo";
			maxSyncDates.Columns.Add(dataColumn);
			maxSyncDates.AcceptChanges();
			if (maxSyncDates.Rows.Count > 0 && fromDates.Rows.Count > 0)
			{
				foreach (DataRow row in maxSyncDates.Rows)
				{
					foreach (DataRow row2 in fromDates.Rows)
					{
						if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row.ItemArray[0], row2.ItemArray[0], TextCompare: true))
						{
							row[2] = RuntimeHelpers.GetObjectValue(row2.ItemArray[1]);
						}
					}
				}
			}
			maxSyncDates.AcceptChanges();
			DataTable dataTable = new DataTable();
			DataTable dataTable2 = new DataTable();
			if (maxSyncDates.Rows.Count > 0)
			{
				foreach (DataRow row3 in maxSyncDates.Rows)
				{
					stringBuilder = new StringBuilder();
					stringBuilder.AppendLine(" Select  tblDefShops.shop_name AS Shop, tblSales.shop_id as [ShopId],tblDefShops.Shop_Code as [Shop Code],  isnull(sum(tblSales.Cash_amt),0) AS [Cash Sales],isnull(sum(tblsales.CreditAmount),0) as[Credit Sales] ");
					stringBuilder.AppendLine(" , CONVERT(VARCHAR(10),tblsales.Sale_date,105) as [Sale Date] FROM   tblSales ");
					stringBuilder.AppendLine(" INNER JOIN tblDefShops ON tblSales.shop_id = tblDefShops.shop_id  ");
					stringBuilder.AppendLine("  Where tblSales.SyncDate is not null and tblSales.syncDate  > '" + Convert.ToDateTime(RuntimeHelpers.GetObjectValue(row3.ItemArray[2])).ToString("MM/dd/yyyy hh:mm:ss.fff tt") + "' and tblSales.syncDate <= '" + Convert.ToDateTime(RuntimeHelpers.GetObjectValue(row3.ItemArray[1])).ToString("MM/dd/yyyy hh:mm:ss.fff tt") + "' and isnull(tblsales.external_ref_Id,'') = '' and tblsales.shop_id = " + Conversions.ToString(Convert.ToInt32(RuntimeHelpers.GetObjectValue(row3.ItemArray[0]))) + " ");
					stringBuilder.AppendLine(" GROUP BY tblDefShops.shop_name, tblSales.shop_id, tblDefShops.Shop_Code, CONVERT(VARCHAR(10),tblsales.Sale_date,105)  ");
					DataTable dataTable3 = new DataTable();
					dataTable3 = new DALReports().GetDataTable(stringBuilder.ToString());
					dataTable.Merge(dataTable3);
					stringBuilder = new StringBuilder();
					stringBuilder.AppendLine(" Select  tblDefShops.shop_name AS Shop , tblsales.shop_id as [ShopId],  case when tbldeflineitems.isassortmentenabled=1 then tblDefProducts.Product_number + '-' +  ");
					stringBuilder.AppendLine(" tblDefSizes.field_code + '-' + tbldefCombinitions.field_code else tblDefProducts.Product_number end AS [Product Code], isnull(tblsaleslineitems.qty,0) as Quantity, isnull ");
					stringBuilder.AppendLine(" (tblsaleslineitems.Unit_price,0) AS [Retail Price],  isnull(tblsaleslineitems.product_discount_amount,0)* isnull(tblsaleslineitems.qty,0) + ");
					stringBuilder.AppendLine(" case when(isnull(tblsaleslineitems.CustomerDiscount,0)=0) then isnull(tblsaleslineitems.mem_discount_amount,0) else isnull(tblsaleslineitems.CustomerDiscount,0) end * isnull ");
					stringBuilder.AppendLine(" (tblsaleslineitems.qty,0) + isnull(product_mkt_Discount,0) - isnull(product_adj_Discount,0) as [Discounts], ");
					stringBuilder.AppendLine(" case when isnull(tblSales.showtagprice,0)=0 then  ");
					stringBuilder.AppendLine(" (tblSalesLineItems.qty * tblSalesLineItems.Unit_price) - ((ISNULL(tblSalesLineItems.product_discount_amount, 0)  ");
					stringBuilder.AppendLine(" * ISNULL(tblSalesLineItems.qty, 0)) + (case when (ISNULL(tblSalesLineItems.CustomerDiscount, 0)=0) then ISNULL(tblSalesLineItems.mem_discount_amount, 0) else ISNULL ");
					stringBuilder.AppendLine(" (tblSalesLineItems.CustomerDiscount, 0) end * ISNULL(tblSalesLineItems.qty, 0))  ");
					stringBuilder.AppendLine("  + ISNULL(tblSalesLineItems.product_mkt_Discount, 0) - ISNULL(tblSalesLineItems.product_adj_Discount, 0)) + (isnull(tblsaleslineItems.vatchargedperunit,0)  *  ");
					stringBuilder.AppendLine(" (tblSalesLineItems.qty / case isnull(tblSalesLineItems.pro_weight,0) when 0 then 1 else tblSalesLineItems.pro_weight end )) Else ");
					stringBuilder.AppendLine("  (tblSalesLineItems.qty * tblSalesLineItems.Unit_price) - ((ISNULL(tblSalesLineItems.product_discount_amount, 0)   ");
					stringBuilder.AppendLine("  * ISNULL(tblSalesLineItems.qty, 0)) + (case when (ISNULL(tblSalesLineItems.CustomerDiscount, 0)=0) then ISNULL(tblSalesLineItems.mem_discount_amount, 0) else ISNULL ");
					stringBuilder.AppendLine(" (tblSalesLineItems.CustomerDiscount, 0) end * ISNULL(tblSalesLineItems.qty, 0)) + ISNULL(tblSalesLineItems.product_mkt_Discount, 0) - ISNULL(tblSalesLineItems.product_adj_Discount, 0))   End as [Gross Sale]  ");
					stringBuilder.AppendLine(" , isnull(tblsaleslineItems.vatchargedperunit,0)  *  (tblSalesLineItems.qty / case isnull(tblSalesLineItems.pro_weight,0) when 0 then 1 else tblSalesLineItems.pro_weight end ) as Tax ");
					stringBuilder.AppendLine(" ,CONVERT(VARCHAR(10),tblsales.Sale_date,105) as [Sale Date]   FROM         tblDefProducts INNER JOIN ");
					stringBuilder.AppendLine(" tblDefLineItems ON tblDefProducts.line_item_id = tblDefLineItems.line_item_id INNER JOIN tblSales INNER JOIN ");
					stringBuilder.AppendLine(" tblSalesLineItems ON tblSales.sale_id = tblSalesLineItems.sale_id AND tblSales.shop_id = tblSalesLineItems.shop_id  ");
					stringBuilder.AppendLine(" LEFT OUTER JOIN tblDefDiscounts on tblSalesLineItems.discount_ID=tblDefDiscounts.discount_ID INNER JOIN tblDefShops ON tblSales.shop_id = tblDefShops.shop_id INNER JOIN ");
					stringBuilder.AppendLine(" tblProductItem ON tblSalesLineItems.Product_Item_ID = tblProductItem.Product_Item_ID ON tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN ");
					stringBuilder.AppendLine(" tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id INNER JOIN ");
					stringBuilder.AppendLine(" tblDefCombinitions ON tblProductItem.combinition_id = tblDefCombinitions.combinition_id Left Outer Join TblDefReturnReasons ON tblSalesLineItems.ReasonID = TblDefReturnReasons.ReasonID ");
					stringBuilder.AppendLine(" Left outer join tblmemberinfo on tblsales.member_id=tblmemberinfo.member_id and tblsales.membershopid=tblmemberinfo.shop_id Where  1= 1 AND tblDefProductPrice.End_date Is Null and tblSales.SyncDate is not null ");
					stringBuilder.AppendLine("  and  tblSales.syncDate  > '" + Convert.ToDateTime(RuntimeHelpers.GetObjectValue(row3.ItemArray[2])).ToString("MM/dd/yyyy hh:mm:ss.fff tt") + "' and tblSales.syncDate <= '" + Convert.ToDateTime(RuntimeHelpers.GetObjectValue(row3.ItemArray[1])).ToString("MM/dd/yyyy hh:mm:ss.fff tt") + "' and tblsales.shop_id = " + Conversions.ToString(Convert.ToInt32(RuntimeHelpers.GetObjectValue(row3.ItemArray[0]))) + "  ");
					stringBuilder.AppendLine(" Order By tbldefshops.shop_name,tblsales.sale_Date, tblsales.sale_id ");
					dataTable3 = new DataTable();
					dataTable3 = new DALReports().GetDataTable(stringBuilder.ToString());
					dataTable2.Merge(dataTable3);
				}
				stringBuilder = new StringBuilder();
				dataTable2.TableName = "SaleDetails";
				DataSet dataSet = new DataSet();
				dataSet.Tables.Add(dataTable);
				dataSet.Tables.Add(dataTable2);
				DataColumn[] parentColumns = new DataColumn[2]
				{
					dataTable.Columns["ShopId"],
					dataTable.Columns["Sale Date"]
				};
				DataColumn[] childColumns = new DataColumn[2]
				{
					dataTable2.Columns["ShopId"],
					dataTable2.Columns["Sale Date"]
				};
				dataSet.Relations.Add("SaleDetails", parentColumns, childColumns, createConstraints: false);
				return dataTable;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		DataTable result = default(DataTable);
		return result;
	}

	public DataTable GetCreditCardSales(DateTime startDate, DateTime endDate)
	{
		StringBuilder stringBuilder = new StringBuilder();
		try
		{
			DataTable maxSyncDates = GetMaxSyncDates(endDate);
			DataTable fromDates = GetFromDates();
			DataColumn dataColumn = new DataColumn();
			dataColumn.DataType = typeof(DateTime);
			dataColumn.ColumnName = "synDateTo";
			maxSyncDates.Columns.Add(dataColumn);
			maxSyncDates.AcceptChanges();
			if (maxSyncDates.Rows.Count > 0 && fromDates.Rows.Count > 0)
			{
				foreach (DataRow row in maxSyncDates.Rows)
				{
					foreach (DataRow row2 in fromDates.Rows)
					{
						if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row.ItemArray[0], row2.ItemArray[0], TextCompare: true))
						{
							row[2] = RuntimeHelpers.GetObjectValue(row2.ItemArray[1]);
						}
					}
				}
			}
			maxSyncDates.AcceptChanges();
			DataTable dataTable = new DataTable();
			DataTable dataTable2 = new DataTable();
			if (maxSyncDates.Rows.Count > 0)
			{
				foreach (DataRow row3 in maxSyncDates.Rows)
				{
					stringBuilder = new StringBuilder();
					stringBuilder.AppendLine(" Select distinct tblDefShops.shop_id as ShopId, tblDefShops.Shop_name as [Shop Name], tblDefShops.Shop_Code as [Shop Code], CONVERT(VARCHAR(10),tblsales.Sale_date,105) as [Sale Date] from tblDefShops ");
					stringBuilder.AppendLine(" Inner join tblSales on tblSales.shop_id = tblDefShops.shop_Id  left outer join tblSalesCashTenders on tblsales.shop_id = tblSalesCashTenders.shopId and  ");
					stringBuilder.AppendLine(" tblsales.sale_id = tblSalesCashTenders.SaleID Where tblSales.SyncDate is not null and ");
					stringBuilder.AppendLine("  tblSales.syncDate  > '" + Convert.ToDateTime(RuntimeHelpers.GetObjectValue(row3.ItemArray[2])).ToString("MM/dd/yyyy hh:mm:ss.fff tt") + "' and tblSales.syncDate <= '" + Convert.ToDateTime(RuntimeHelpers.GetObjectValue(row3.ItemArray[1])).ToString("MM/dd/yyyy hh:mm:ss.fff tt") + "' and isnull(tblsales.external_ref_Id,'') = '' and tblsales.shop_id = '" + Conversions.ToString(Convert.ToInt32(RuntimeHelpers.GetObjectValue(row3.ItemArray[0]))) + "' ");
					DataTable dataTable3 = new DataTable();
					dataTable3 = new DALReports().GetDataTable(stringBuilder.ToString());
					dataTable.Merge(dataTable3);
					stringBuilder = new StringBuilder();
					stringBuilder.AppendLine(" SELECT  tblSales.shop_id as [ShopId], tblDefCreditCards.field_name as [Card],  SUM(tblSalesCashTenders.TenderAmount) as [Amount], CONVERT(VARCHAR(10),tblsales.Sale_date,105) as [Sale Date] FROM ");
					stringBuilder.AppendLine(" tblSalesCashTenders INNER JOIN tblSales ON tblSales.sale_id = tblSalesCashTenders.SaleID AND tblSales.shop_id = tblSalesCashTenders.ShopID  ");
					stringBuilder.AppendLine(" INNER JOIN tblDefCreditCards ON tblDefCreditCards.credit_card_id = tblSalesCashTenders.TenderID ");
					stringBuilder.AppendLine(" Where tblSales.SyncDate is not null and  ");
					stringBuilder.AppendLine("  tblSales.syncDate  > '" + Convert.ToDateTime(RuntimeHelpers.GetObjectValue(row3.ItemArray[2])).ToString("MM/dd/yyyy hh:mm:ss.fff tt") + "' and tblSales.syncDate <= '" + Convert.ToDateTime(RuntimeHelpers.GetObjectValue(row3.ItemArray[1])).ToString("MM/dd/yyyy hh:mm:ss.fff tt") + "' and isnull(tblsales.external_ref_Id,'') = '' and tblsales.shop_id = '" + Conversions.ToString(Convert.ToInt32(RuntimeHelpers.GetObjectValue(row3.ItemArray[0]))) + "' ");
					stringBuilder.AppendLine(" Group by tblSales.shop_id, tblDefCreditCards.field_name, CONVERT(VARCHAR(10),tblsales.Sale_date,105) ");
					dataTable3 = new DataTable();
					dataTable3 = new DALReports().GetDataTable(stringBuilder.ToString());
					dataTable2.Merge(dataTable3);
				}
				dataTable2.TableName = "dtCards";
				DataSet dataSet = new DataSet();
				dataSet.Tables.Add(dataTable);
				dataSet.Tables.Add(dataTable2);
				DataColumn[] parentColumns = new DataColumn[2]
				{
					dataTable.Columns["ShopId"],
					dataTable.Columns["Sale Date"]
				};
				DataColumn[] childColumns = new DataColumn[2]
				{
					dataTable2.Columns["ShopId"],
					dataTable2.Columns["Sale Date"]
				};
				dataSet.Relations.Add("dtCards", parentColumns, childColumns, createConstraints: false);
				return dataTable;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		DataTable result = default(DataTable);
		return result;
	}

	public int InsertFileReference(SqlTransaction trans, string FileName, string FileType, string Direction)
	{
		try
		{
			string commandText = " Insert Into tblFile(Name,CreationDate,FileType,Direction) Values ('" + FileName + "',GetDate(),'" + FileType + "','" + Direction + "')  Select Ident_current('tblFile')";
			return Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(trans, CommandType.Text, commandText, null)));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public object InsertFileReadError(string FileName, string FileType, string Action, string Status, string Description, string Direction)
	{
		try
		{
			string commandText = " Insert Into tblSAPErrorLog(FileName,FileType,Action,Error_Status,Error_Description,Date,Direction) Values ('" + FileName + "','" + FileType + "','" + Action + "','" + Status + "','" + Description.Replace("'", "''") + "',Getdate(),'" + Direction + "')";
			SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			object result = default(object);
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public void CleanData(byte days, string FilePath)
	{
		checked
		{
			try
			{
				object obj = "delete from tblFile where  CreationDate < '" + DateAndTime.Now.AddDays(days * -1).ToString("yyyy-MM-dd 23:59:59") + "'";
				SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, Conversions.ToString(obj), null);
				obj = "delete from arinvoice where exportdate < '" + DateAndTime.Now.AddDays(days * -1).ToString("yyyy-MM-dd 23:59:59") + "'";
				SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, Conversions.ToString(obj), null);
				obj = "delete from tblSAPExportedPayments where exportdate < '" + DateAndTime.Now.AddDays(days * -1).ToString("yyyy-MM-dd 23:59:59") + "'";
				SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, Conversions.ToString(obj), null);
				obj = "delete from tblSAPExportedEarnedPoints where exportdate < '" + DateAndTime.Now.AddDays(days * -1).ToString("yyyy-MM-dd 23:59:59") + "'";
				SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, Conversions.ToString(obj), null);
				obj = "delete from tblSAPExportedAdvanceReceived where exportdate < '" + DateAndTime.Now.AddDays(days * -1).ToString("yyyy-MM-dd 23:59:59") + "'";
				SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, Conversions.ToString(obj), null);
				obj = "delete from tblSAPExportedAudits where exportdate < '" + DateAndTime.Now.AddDays(days * -1).ToString("yyyy-MM-dd 23:59:59") + "'";
				SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, Conversions.ToString(obj), null);
				obj = "delete from tblSAPExportedSTRs where exportdate < '" + DateAndTime.Now.AddDays(days * -1).ToString("yyyy-MM-dd 23:59:59") + "'";
				SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, Conversions.ToString(obj), null);
				obj = "delete from tblSAPGRN where ImportDate < '" + DateAndTime.Now.AddDays(days * -1).ToString("yyyy-MM-dd 23:59:59") + "'";
				SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, Conversions.ToString(obj), null);
				obj = "delete from tblSAPProducts where ImportDate < '" + DateAndTime.Now.AddDays(days * -1).ToString("yyyy-MM-dd 23:59:59") + "'";
				SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, Conversions.ToString(obj), null);
				obj = "delete from tblSAPErrorLog where Error_Status is null and  date < '" + DateAndTime.Now.AddDays(days * -1).ToString("yyyy-MM-dd 23:59:59") + "'";
				SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, Conversions.ToString(obj), null);
				try
				{
					if (Directory.Exists(FilePath + "\\MM\\Processed"))
					{
						FileInfo[] files = new DirectoryInfo(FilePath + "\\MM\\Processed").GetFiles("*.dat");
						foreach (FileInfo fileInfo in files)
						{
							if ((DateAndTime.Now - fileInfo.CreationTime).Days > days)
							{
								fileInfo.Delete();
							}
						}
					}
					if (Directory.Exists(FilePath + "\\GR\\Processed"))
					{
						FileInfo[] files2 = new DirectoryInfo(FilePath + "\\GR\\Processed").GetFiles("*.dat");
						foreach (FileInfo fileInfo2 in files2)
						{
							if ((DateAndTime.Now - fileInfo2.CreationTime).Days > days)
							{
								fileInfo2.Delete();
							}
						}
					}
					if (!Directory.Exists(FilePath + "\\RV\\Processed"))
					{
						return;
					}
					FileInfo[] files3 = new DirectoryInfo(FilePath + "\\RV\\Processed").GetFiles("*.dat");
					foreach (FileInfo fileInfo3 in files3)
					{
						if ((DateAndTime.Now - fileInfo3.CreationTime).Days > days)
						{
							fileInfo3.Delete();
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
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				throw ex4;
			}
		}
	}

	public bool InsertGRNsInMediumTable(DataTable dtGRNs)
	{
		StringBuilder stringBuilder = new StringBuilder();
		DateTime dateTime = default(DateTime);
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			foreach (DataRow row in dtGRNs.Rows)
			{
				stringBuilder = new StringBuilder();
				stringBuilder.AppendLine(" INSERT INTO tblSAPGRN([Date],ReferenceNumber,ProductCode,Quantity,Rate,ImportDate,FileID,FileName,DocType, shop_code) VALUES ");
				stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("( '", row["Date"]), "', "), row["ReferenceNumber"]), ", '"), row["ProductCode"]), "', "), row["Quantity"]), ", "), row["Rate"]), ", '"), row["ImportDate"]), "',"), Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["FileID"].ToString(), "", TextCompare: true) == 0, 0, row["FileID"].ToString())), ", ")));
				stringBuilder.AppendLine("  '" + row["FileName"].ToString() + "','GR', '" + row["SHOPCODE"].ToString() + "' ) ");
				string commandText = stringBuilder.ToString();
				long RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
				dateTime = Convert.ToDateTime(RuntimeHelpers.GetObjectValue(row["TransactionTime"]));
			}
			if (DateTime.Compare(dateTime, DateTime.MinValue) != 0)
			{
				UpdateSyncTime("GR", sqlTransaction, UseCurrentDate: false, dateTime);
			}
			sqlTransaction.Commit();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			sqlTransaction.Rollback();
			throw ex2;
		}
		finally
		{
			sqlConnection.Close();
		}
		return false;
	}

	public DataTable GetMaxSyncDates(DateTime endDate)
	{
		try
		{
			string strSql = " select shop_id [ShopId], max(syncDate) as SyncDate from tblsales  where tblsales.Sale_date <= '" + endDate.ToString("MM/dd/yyyy hh:mm:ss.fff tt") + "' and syncDate is not null  group by shop_id ";
			return new DALReports().GetDataTable(strSql);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public DataTable GetFromDates()
	{
		try
		{
			string strSql = " select shopId, max(syncDateTo) synDateTo from b1syncconfigurationsales Group by shopId ";
			return new DALReports().GetDataTable(strSql);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}
}
