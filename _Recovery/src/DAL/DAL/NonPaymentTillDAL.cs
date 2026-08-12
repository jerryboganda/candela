using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace DAL;
public class NonPaymentTillDAL
{
	[DebuggerNonUserCode]
	public NonPaymentTillDAL()
	{
	}

	public bool IsValidateForSave(SaleAndReturn ObjSaleAndReturn)
	{
		try
		{
			try
			{
				if (ObjSaleAndReturn.TransactionType == global::Utility.Utility.EnumSaleTransactionType.Credit && ObjSaleAndReturn.CustomerShopID == ObjSaleAndReturn.Shop.ShopID && DateTime.Compare(ObjSaleAndReturn.SaleDateTime.Date, new CustomerReceiptDAL().GetLastClosing(ObjSaleAndReturn.Customer.MemberID, ObjSaleAndReturn.CustomerShopID)) <= 0)
				{
					throw new Exception("Transaction Failed! Cusomer closing exists after the transaction date.");
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
			return true;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			throw ex4;
		}
	}

	public bool IsValidateForSave(SaleAndReturn ObjSaleAndReturn, bool blnAllowBackDateSales, bool blAllowTimeSales = false)
	{
		try
		{
			if (!blnAllowBackDateSales)
			{
				if (blAllowTimeSales)
				{
					DALReports dALReports = new DALReports();
					if (DateTime.Compare(ObjSaleAndReturn.SaleDateTime, Conversions.ToDate(dALReports.ReturnDataRow("select isnull(max(convert(datetime,convert(varchar,sale_date,101),101)), convert(datetime,convert(varchar,getdate(),101)+' 00:00:00',101)) from tblSalesNPTill  where shop_id=" + Conversions.ToString(ObjSaleAndReturn.Shop.ShopID))[0]).AddMinutes(-2.0)) < 0)
					{
						throw new Exception("Back date sales are not allowed");
					}
				}
				else
				{
					DALReports dALReports2 = new DALReports();
					if (DateTime.Compare(ObjSaleAndReturn.SaleDateTime, Conversions.ToDate(dALReports2.ReturnDataRow("select isnull(max(sale_date), convert(datetime,convert(varchar,getdate(),101)+' 00:00:00',101)) from tblSalesNPTill  where shop_id=" + Conversions.ToString(ObjSaleAndReturn.Shop.ShopID))[0]).AddMinutes(-2.0)) < 0)
					{
						throw new Exception("Back date/time sales are not allowed");
					}
				}
			}
			try
			{
				if (ObjSaleAndReturn.TransactionType == global::Utility.Utility.EnumSaleTransactionType.Credit && ObjSaleAndReturn.CustomerShopID == ObjSaleAndReturn.Shop.ShopID && DateTime.Compare(ObjSaleAndReturn.SaleDateTime.Date, new CustomerReceiptDAL().GetLastClosing(ObjSaleAndReturn.Customer.MemberID, ObjSaleAndReturn.CustomerShopID)) <= 0)
				{
					throw new Exception("Transaction Failed! Cusomer closing exists after the transaction date.");
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
			return true;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			throw ex4;
		}
	}

	public bool IsValidateForUpdate(SaleAndReturn ObjSaleAndReturn)
	{
		try
		{
			try
			{
				CommonDAL commonDAL = new CommonDAL();
				DateTime saleDateTime = ObjSaleAndReturn.SaleDateTime;
				if (ObjSaleAndReturn.SaleID > 0)
				{
					ObjSaleAndReturn.SaleDateTime = GetSaleInvoiceDateTime(ObjSaleAndReturn);
				}
				ObjSaleAndReturn.SaleDateTime = saleDateTime;
				commonDAL = null;
				if (ObjSaleAndReturn.TransactionType == global::Utility.Utility.EnumSaleTransactionType.Credit && ObjSaleAndReturn.CustomerShopID == ObjSaleAndReturn.Shop.ShopID && DateTime.Compare(ObjSaleAndReturn.SaleDateTime.Date, new CustomerReceiptDAL().GetLastClosing(ObjSaleAndReturn.Customer.MemberID, ObjSaleAndReturn.CustomerShopID)) <= 0)
				{
					throw new Exception("Transaction Failed! Cusomer closing exists after the transaction date.");
				}
				ObjSaleAndReturn.SaleDateTime = saleDateTime;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
			return true;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			throw ex4;
		}
	}

	public bool IsValidateForDelete(SaleAndReturn ObjSaleAndReturn)
	{
		try
		{
			try
			{
				if (ObjSaleAndReturn.SaleID > 0)
				{
					ObjSaleAndReturn.SaleDateTime = GetSaleInvoiceDateTime(ObjSaleAndReturn);
					if (ObjSaleAndReturn.TransactionType == global::Utility.Utility.EnumSaleTransactionType.Credit && ObjSaleAndReturn.CustomerShopID == ObjSaleAndReturn.Shop.ShopID && DateTime.Compare(ObjSaleAndReturn.SaleDateTime.Date, new CustomerReceiptDAL().GetLastClosing(ObjSaleAndReturn.Customer.MemberID, ObjSaleAndReturn.CustomerShopID)) <= 0)
					{
						throw new Exception("Transaction Failed! Cusomer closing exists after the transaction date.");
					}
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
			return true;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			throw ex4;
		}
	}

	private long GetNewSaleID(int intShopID, ref SqlTransaction trans)
	{
		try
		{
			string text = "";
			string text2 = "" + global::Utility.Utility.GetSystemConfigurationValue("InvoiceYearCode").ToString();
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text2, "", TextCompare: true) == 0)
			{
				text2 = "00";
			}
			text = "Select ISNULL(max(convert(numeric,left('000000000',9-len(sale_id)) + convert(varchar(9),sale_id))) + 1, '" + text2 + "' + '0000001') as NewSaleID from tblSalesNPTill    WHERE Shop_id = " + Conversions.ToString(intShopID) + " AND left(left('000000000',9-len(sale_id)) + convert(varchar(9),sale_id),2) = '" + text2 + "' ";
			DataRow dataRow = new DALReports().ReturnDataRow(text, trans);
			if (!Information.IsNothing(dataRow))
			{
				long num = checked((long)Math.Round(Conversion.Val(dataRow["NewSaleID"].ToString().Trim())));
				if (num == 0)
				{
					throw new Exception("New Invoice No. can not be zero.");
				}
				return num;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		long result = default(long);
		return result;
	}

	private long GetCustomerCreditLimit(int pvCustomerID)
	{
		try
		{
			string commandText = "SELECT credit_limit From tblMemberInfo Where (member_id = " + Conversions.ToString(pvCustomerID) + ")";
			using SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			if (!sqlDataReader.HasRows)
			{
				int num = Convert.ToInt32(RuntimeHelpers.GetObjectValue(sqlDataReader[0]));
			}
			return -1L;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw;
		}
	}

	private int GetSKUID(string strProductCompleteCode)
	{
		try
		{
			int num = 0;
			DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSKUList.ToString()], "[Product Code]='" + strProductCompleteCode + "'");
			if (filterDataFromDataTable.Count > 0)
			{
				num = Conversions.ToInteger(filterDataFromDataTable[0]["Line Item ID"]);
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

	public static double GetSKUDiscountValue(int _shopID, int _ProductItemID, DateTime _SaleDateTime, double _dblItemPrice, double _dblQty, ref int _DiscountID, bool _ApplyCutPieceDiscount = false)
	{
		checked
		{
			try
			{
				if (!_ApplyCutPieceDiscount)
				{
					string commandText = "SELECT discount_id, discount_name, charged_to [Charged To], discount_type, discount, which_products [Which Products],which_shops,discount_duration  FROM tblDefDiscounts WHERE  (convert(datetime,'" + Strings.Format(_SaleDateTime, "dd-MMM-yyyy") + "',107)   BETWEEN Convert(datetime,discount_start_date,107) AND  Convert(datetime,discount_end_date,107))      and ( Convert(varchar,Convert(datetime,'" + Strings.Format(_SaleDateTime, "hh:m tt") + "'),108)  BETWEEN CONVERT(varchar, discount_start_time, 108) AND CONVERT(varchar, discount_end_time, 108))  and Days_of_Weeks Like '%" + Strings.Format(_SaleDateTime, "dddd") + "%'  And charged_to = '1' ";
					bool flag = false;
					bool flag2 = false;
					using SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
					double result = default(double);
					if (sqlDataReader.HasRows)
					{
						while (sqlDataReader.Read() && !(flag & flag2))
						{
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(sqlDataReader["Charged To"].ToString(), "1", TextCompare: true) == 0)
							{
								if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(sqlDataReader["Which Products"], "All", TextCompare: true))
								{
									_DiscountID = Conversions.ToInteger(sqlDataReader["discount_id"]);
									result = CalculateDiscountValue(Conversions.ToString(sqlDataReader["discount_type"]), Conversions.ToDouble(sqlDataReader["discount"]), _dblItemPrice, _dblQty, Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(sqlDataReader["discount_duration"], "")));
									flag = true;
								}
								else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(sqlDataReader["which Products"].ToString(), "Selected", TextCompare: true) == 0)
								{
									commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat("SELECT b.product_item_id, b.discount_type, b.discount  FROM tblDefDiscounts a, tblDefDiscountProducts b  WHERE (convert(datetime,'" + Strings.Format(_SaleDateTime, "dd-MMM-yyyy"), "',107)    BETWEEN  convert(datetime, a.discount_start_date, 107) AND  convert(datetime, a.discount_end_date,107))  "), " and (b.discount_id = "), sqlDataReader["discount_id"]), ")"), " and b.product_item_id ='"), _ProductItemID), "'"), " and a.discount_id = b.discount_id "));
									using SqlDataReader sqlDataReader2 = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
									if (sqlDataReader2.HasRows)
									{
										sqlDataReader2.Read();
										_DiscountID = Conversions.ToInteger(sqlDataReader["discount_id"]);
										result = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(sqlDataReader2["discount_type"].ToString(), "1", TextCompare: true) == 0) ? Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(_dblItemPrice, sqlDataReader2["discount"])) : CalculateDiscountValue(Conversions.ToString(sqlDataReader2["discount_type"]), Conversions.ToDouble(sqlDataReader2["discount"]), _dblItemPrice, _dblQty, Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(sqlDataReader["discount_duration"], ""))));
										flag = true;
									}
									else
									{
										_DiscountID = 0;
										result = 0.0;
										flag = false;
									}
								}
							}
							if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(sqlDataReader["which_shops"], "Selected", TextCompare: true))
							{
								commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat("SELECT a.discount_type, a.discount  FROM tblDefDiscounts a, tblDefDiscountShops  b WHERE  convert(datetime,'" + Strings.Format(_SaleDateTime, "dd-MMM-yyyy"), "',107)   BETWEEN CONVERT(datetime, a.discount_start_date, 107) AND CONVERT(datetime, a.discount_end_date, 107) "), " and (b.discount_id = "), sqlDataReader["discount_id"]), ")"), "AND shop_id = '"), _shopID), "'"), "AND a.discount_id = b.discount_id"));
								using SqlDataReader sqlDataReader3 = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
								if (!sqlDataReader3.HasRows)
								{
									_DiscountID = 0;
									result = 0.0;
									flag2 = false;
								}
								else
								{
									flag2 = true;
								}
							}
							else
							{
								flag2 = true;
							}
						}
					}
					return result;
				}
				DataTable dataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetCupPieceDiscountList.ToString()]).Copy();
				int num = dataTable.Rows.Count - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 <= num4)
					{
						if (Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.AndObject(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectGreaterEqual(_dblQty, dataTable.Rows[num2]["FromQty"], TextCompare: true), Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectLessEqual(_dblQty, dataTable.Rows[num2]["ToQty"], TextCompare: true))))
						{
							double result = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(_dblItemPrice, Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(dataTable.Rows[num2]["DistPercentage"], 100)));
							dataTable = null;
							return result;
						}
						num2++;
						continue;
					}
					break;
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
			double result2 = default(double);
			return result2;
		}
	}

	public static double GetMarketingDiscountValue(int _shopID, DateTime _SaleDateTime, double _dblGrossSale, [Optional][DefaultParameterValue(false)] ref bool isApplicableOnAllSales)
	{
		try
		{
			return 0.0;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private static double CalculateMarketingDiscountValue(string DiscountType, double DiscountFigure, double GrossSale, long DiscountUnit)
	{
		try
		{
			return 0.0;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private static double CalculateDiscountValue(string DiscountType, double DiscountFigure, double ProductPrice, double Qty, double DiscountUnit)
	{
		if (Conversions.ToDouble(DiscountType) == 1.0)
		{
			return ProductPrice - DiscountFigure;
		}
		if (Conversions.ToDouble(DiscountType) == 2.0)
		{
			return DiscountFigure;
		}
		if (Conversions.ToDouble(DiscountType) == 3.0)
		{
			return ProductPrice * (DiscountFigure / 100.0);
		}
		if (Conversions.ToDouble(DiscountType) == 4.0)
		{
			if (Qty >= DiscountFigure)
			{
				return ProductPrice * (DiscountUnit / 100.0);
			}
		}
		else if (Conversions.ToDouble(DiscountType) == 5.0)
		{
			if (ProductPrice > DiscountUnit)
			{
				return ProductPrice * (DiscountFigure / 100.0);
			}
		}
		else
		{
			if (Conversions.ToDouble(DiscountType) == 6.0)
			{
				if (Conversion.Int(Qty / DiscountFigure + 1.0) > 0.0)
				{
					return Math.Round(ProductPrice * Conversion.Int(Qty / (DiscountFigure + 1.0)) / Qty);
				}
				return 0.0;
			}
			if (Conversions.ToDouble(DiscountType) == 7.0 && Qty >= DiscountFigure)
			{
				return DiscountUnit;
			}
		}
		double result = default(double);
		return result;
	}

	private static double GetProductCostPrice(string intProductItemID, double dblProductPrice, string strCostPrice)
	{
		try
		{
			string text = " SELECT     tblDefProducts.Average_cost, tblDefProducts.Cost_type , tblDefProducts.IsUserDefine ,tblProductItem.Avg_Cost_Price FROM         tblProductItem INNER JOIN    tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id";
			text = text + " Where (tblProductItem.product_item_id = " + intProductItemID + ")";
			string left;
			bool flag;
			double num;
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, text, null))
			{
				if (sqlDataReader.HasRows)
				{
					sqlDataReader.Read();
					left = Conversions.ToString(Interaction.IIf(Information.IsDBNull(sqlDataReader["Cost_type"].ToString()), "Fixed", RuntimeHelpers.GetObjectValue(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(sqlDataReader["Cost_type"].ToString(), "1", TextCompare: true) == 0, "Fixed", "Percentage"))));
					flag = Conversions.ToBoolean(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(sqlDataReader["IsUserDefine"])), 0, RuntimeHelpers.GetObjectValue(sqlDataReader["IsUserDefine"])));
					num = ((!flag) ? Conversions.ToDouble(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(sqlDataReader["Avg_Cost_Price"])), 0, RuntimeHelpers.GetObjectValue(sqlDataReader["Avg_Cost_Price"]))) : Conversions.ToDouble(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(sqlDataReader["Average_cost"])), 0, RuntimeHelpers.GetObjectValue(sqlDataReader["Average_cost"]))));
				}
				else
				{
					num = 0.0;
					left = "Fixed";
					flag = false;
				}
			}
			if (flag)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "Fixed", TextCompare: true) != 0)
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strCostPrice, "", TextCompare: true) != 0)
					{
						return Conversions.ToDouble(strCostPrice);
					}
					return Math.Round(dblProductPrice - Conversion.Val(dblProductPrice * (num / 100.0)), global::Utility.Utility.gintAmountRound);
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strCostPrice, "", TextCompare: true) != 0)
				{
					return Conversions.ToDouble(strCostPrice);
				}
				return num;
			}
			return num;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private bool SaleEffectUponInventory(ref SqlTransaction trans, SaleAndReturn objSaleAndReturn, global::Utility.Utility.EnumActions MyAction, ref string strMsgIfPhyAuditExists)
	{
		return true;
	}

	private static string SalesValidations(ref SqlTransaction trans, ref SaleAndReturn objSaleAndReturn, DateTime Invoice_Existing_date)
	{
		return "New Opperation";
	}

	private bool DeleteTransaction(SqlTransaction trans, long AcRecordID, float ShopID, [Optional][DateTimeConstant(0L)] DateTime Transaction_date)
	{
		return true;
	}

	private long GetAccountID(object Ac_Name)
	{
		return 0L;
	}

	public object SaveSnRAcEffect(ref SqlTransaction Trans, SaleAndReturn objSaleAndReturn, global::Utility.Utility.EnumActions MyAction = global::Utility.Utility.EnumActions.Save)
	{
		return true;
	}

	public DateTime funGetLastClosingDate(int ShopID, [Optional][DateTimeConstant(0L)] DateTime SourceDate)
	{
		using SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(commandText: (!Information.IsDate(SourceDate)) ? (" select max(transaction_time) as Closing_Date from tblDefShopOpenBalance  where shop_id = '" + Conversions.ToString(ShopID) + "' and  closing_balance is not null  GROUP BY shop_id") : ("select transaction_time as closing_date from tblDefShopOpenBalance  where transaction_time <'" + Conversions.ToString(SourceDate) + "'  AND shop_id ='" + Conversions.ToString(ShopID) + "' Order by transaction_time desc"), connectionString: SQLHelper.CON_STR, commandType: CommandType.Text, commandParameters: null);
		if (sqlDataReader.HasRows)
		{
			sqlDataReader.Read();
			return Conversions.ToDate(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(sqlDataReader["Closing_Date"])), Conversions.ToDate(global::Utility.Utility.GetSystemConfigurationValue("BUSINESS_START_DATE") + " 11:59 PM"), RuntimeHelpers.GetObjectValue(sqlDataReader["Closing_Date"])));
		}
		return Conversions.ToDate(global::Utility.Utility.GetSystemConfigurationValue("BUSINESS_START_DATE") + " 11:59 PM");
	}

	public static long GetCustomerCurrentOutStanding(int ShopId, int CustomerID)
	{
		try
		{
			string commandText = "SELECT member_id, closing_date, closing_balance  From tblMemberClosing  WHERE (member_id = " + Conversions.ToString(CustomerID) + ") AND Shop_id =" + Conversions.ToString(ShopId) + " AND closing_date =(SELECT MAX(closing_date) FROM tblMemberClosing WHERE (member_id = " + Conversions.ToString(CustomerID) + "))";
			SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			long result;
			if (sqlDataReader.HasRows)
			{
				sqlDataReader.Read();
				DateTime custLastClosing = Conversions.ToDate(sqlDataReader["closing_date"]);
				result = CalculateOutstanding(CustomerID, custLastClosing, DateAndTime.Now.Date, Conversions.ToDouble(sqlDataReader["closing_balance"]), global::Utility.Utility.EnumTransactionType.CustReceipt.ToString(), ShopId);
			}
			else
			{
				DateTime custLastClosing = Conversions.ToDate(global::Utility.Utility.GetSystemConfigurationValue("BUSINESS_START_DATE"));
				result = CalculateOutstanding(CustomerID, custLastClosing, DateAndTime.Now.Date, 0.0, global::Utility.Utility.EnumTransactionType.CustReceipt.ToString(), ShopId);
			}
			sqlDataReader.Close();
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private static long CalculateOutstanding(double CustomerId, DateTime CustLastClosing, DateTime CurrentDate, double LastClosingBal, string TranType, int ShopId)
	{
		checked
		{
			try
			{
				string text = "SELECT SUM(CreditAmount) AS totalSales From tblSales";
				text = text + " WHERE (tblSalesNPTill.sale_date  BETWEEN  '" + Strings.Format(CustLastClosing, "yyyy/MM/dd") + " 11:59:59 PM' AND  '" + Strings.Format(CurrentDate, "yyyy/MM/dd") + " 11:59:59 PM') AND";
				text = text + " (member_id = '" + Conversions.ToString(CustomerId) + "') AND  (isCreditSale = 1) and memberShopID =" + Conversions.ToString(ShopId) + "";
				double num = Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("", SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, text, null)));
				text = "SELECT     SUM(amount) AS total_receipts";
				text += " From tblMemberReceipts";
				text = text + " WHERE  (transaction_type = '" + global::Utility.Utility.EnumTransactionType.CustReceipt.ToString() + "') AND (member_id = " + Conversions.ToString(CustomerId) + ")";
				text = text + " AND (transaction_date >= '" + Conversions.ToString(CustLastClosing) + "') and shop_id =" + Conversions.ToString(ShopId) + "";
				double num2 = Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("", SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, text, null)));
				text = "SELECT     SUM(amount) AS total_payments";
				text += " From tblMemberReceipts";
				text = text + " WHERE  (transaction_type = '" + global::Utility.Utility.EnumTransactionType.CustPayment.ToString() + "') AND (member_id = " + Conversions.ToString(CustomerId) + ")";
				text = text + " AND (transaction_date  >= '" + Conversions.ToString(CustLastClosing) + "')and shop_id =" + Conversions.ToString(ShopId) + " ";
				double num3 = Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("", SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, text, null)));
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(TranType, global::Utility.Utility.EnumTransactionType.CustReceipt.ToString(), TextCompare: true) == 0)
				{
					double a = LastClosingBal + num - num2 + num3;
					return (long)Math.Round(a);
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(TranType, global::Utility.Utility.EnumTransactionType.CustPayment.ToString(), TextCompare: true) == 0)
				{
					double a = num2 - num3 - (LastClosingBal + num);
					return (long)Math.Round(a);
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
			long result = default(long);
			return result;
		}
	}

	public bool Add(SaleAndReturn objSaleAndReturn, global::Utility.Utility.EnumActions MyAction, ref string strMsgIfPhyAuditExists)
	{
		strMsgIfPhyAuditExists = "";
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction trans = sqlConnection.BeginTransaction();
		try
		{
			bool expression = false;
			bool expression2 = false;
			if (objSaleAndReturn.TransactionType == global::Utility.Utility.EnumSaleTransactionType.Cash)
			{
				expression2 = false;
				objSaleAndReturn.CreditCard.CreditCardID = 0;
			}
			else if (objSaleAndReturn.TransactionType == global::Utility.Utility.EnumSaleTransactionType.CreditCard)
			{
				expression = false;
				expression2 = false;
			}
			else if (objSaleAndReturn.TransactionType == global::Utility.Utility.EnumSaleTransactionType.Credit)
			{
				expression = true;
				expression2 = false;
				objSaleAndReturn.CreditCard.CreditCardID = 0;
			}
			else if (objSaleAndReturn.TransactionType == global::Utility.Utility.EnumSaleTransactionType.Mixed)
			{
				expression = false;
				expression2 = true;
			}
			if (SaleEffectUponInventory(ref trans, objSaleAndReturn, MyAction, ref strMsgIfPhyAuditExists))
			{
				if (objSaleAndReturn.SaleID > 0)
				{
					if (MyAction == global::Utility.Utility.EnumActions.Update)
					{
						string text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("UPDATE tblSalesNPTill SET  member_id = ", Interaction.IIf(objSaleAndReturn.Customer.MemberID == 0, "Null", objSaleAndReturn.Customer.MemberID)), ", "), " Cust_name ='"), objSaleAndReturn.Customer.MemberName.Replace("'", "''").ToString()), "', "), " sale_date ='"), Strings.Format(objSaleAndReturn.SaleDateTime, "yyyy/MM/dd hh:m:ss tt")), "', "), " credit_card_id ="), Interaction.IIf(objSaleAndReturn.CreditCard.CreditCardID == 0, "Null", objSaleAndReturn.CreditCard.CreditCardID)), ", "), " User_id ="), objSaleAndReturn.UserInfo.UserID), ", "), " adjustment_amount ="), objSaleAndReturn.AdjustmentAmount), ", "), " GT_amount ="), objSaleAndReturn.GrossTotal), ", "), " Mark_discount ="), objSaleAndReturn.MarketingDiscount), ", "), " NT_amount ="), objSaleAndReturn.NetTotal), ", "), " Adjustment_comments =N'"), objSaleAndReturn.Comments.Trim().Replace("'", "''")), "', "), " pos_Code ='"), objSaleAndReturn.UserInfo.POSCode), "', "), " sale_ref_no =Null, "), " employee_id ="), Interaction.IIf(objSaleAndReturn.Employee.ShopEmployeeID == 0, "Null", objSaleAndReturn.Employee.ShopEmployeeID)), " , "), " cust_cash ="), objSaleAndReturn.CashAmount), ", "), " cust_bal ="), objSaleAndReturn.BalanceAmount), ", "), " isCreditSale ="), Interaction.IIf(expression, 1, "NULL")), ", "), " invoice_type ="), Interaction.IIf(objSaleAndReturn.AllowCutPieceDiscount, "'True'", "NULL")), ", "), " isMixSale ="), Interaction.IIf(expression2, 1, "NULL")), ", "), " Cash_amt ="), Interaction.IIf(objSaleAndReturn.TransactionType == global::Utility.Utility.EnumSaleTransactionType.Cash, objSaleAndReturn.NetTotal, RuntimeHelpers.GetObjectValue(Interaction.IIf(objSaleAndReturn.TransactionType == global::Utility.Utility.EnumSaleTransactionType.Mixed, objSaleAndReturn.CashAmount, 0)))), ", "), " Card_amt ="), objSaleAndReturn.CreditCardAmount), ", "), " vat = "), objSaleAndReturn.VATAmount), ", "), " MemberShopID = "), objSaleAndReturn.CustomerShopID), ""), " WHERE shop_id = '"), objSaleAndReturn.Shop.ShopID), "' AND Sale_ID = '"), objSaleAndReturn.SaleID), "' "));
						SqlTransaction trans2 = trans;
						string commandText = text;
						long RecrodAffected = 0L;
						Convert.ToInt32(SQLHelper.ExecuteNonQuery(trans2, CommandType.Text, commandText, null, ref RecrodAffected));
						objSaleAndReturn.ActivityLog.SQLType = "UPDATE";
						objSaleAndReturn.ActivityLog.TableName = "tblSalesNPTill";
						objSaleAndReturn.ActivityLog.SQL = text;
						UtilityDAL.BuildSQLLog(objSaleAndReturn.ActivityLog, trans);
					}
				}
				else
				{
					string text2 = "" + global::Utility.Utility.GetSystemConfigurationValue("InvoiceYearCode").ToString();
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text2, "", TextCompare: true) == 0)
					{
						text2 = "00";
					}
					string text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat("INSERT INTO tblSalesNPTill (sale_id, shop_id, member_id, sale_date, credit_card_id,  User_id, adjustment_amount, GT_amount, Mark_discount, NT_amount, Adjustment_comments,  pos_Code, sale_ref_no, employee_id , cust_cash, cust_bal,  isCreditSale, invoice_type, isMixSale, Cash_amt, Card_amt, vat, MemberShopID, cust_name, Exchange_Rate)  values (" + Conversions.ToString(GetNewSaleID(objSaleAndReturn.Shop.ShopID, ref trans)), ",'"), Conversions.ToString(objSaleAndReturn.Shop.ShopID)), "',"), Interaction.IIf(objSaleAndReturn.Customer.MemberID == 0, "Null", objSaleAndReturn.Customer.MemberID)), ", '"), Strings.Format(objSaleAndReturn.SaleDateTime, "yyyy/MM/dd hh:m:ss tt")), "' ,"), Interaction.IIf(objSaleAndReturn.CreditCard.CreditCardID == 0, "Null", objSaleAndReturn.CreditCard.CreditCardID)), ", "), " "), objSaleAndReturn.UserInfo.UserID), ","), objSaleAndReturn.AdjustmentAmount), ", "), objSaleAndReturn.GrossTotal), ", "), objSaleAndReturn.MarketingDiscount), ", "), objSaleAndReturn.NetTotal), ", N'"), objSaleAndReturn.Comments.Trim().Replace("'", "''")), "', "), " '"), objSaleAndReturn.UserInfo.POSCode), "', Null, "), Interaction.IIf(objSaleAndReturn.Employee.ShopEmployeeID == 0, "Null", objSaleAndReturn.Employee.ShopEmployeeID)), ","), objSaleAndReturn.CashAmount), ","), objSaleAndReturn.BalanceAmount), ", "), " "), Interaction.IIf(expression, 1, "NULL")), " , "), Interaction.IIf(objSaleAndReturn.AllowCutPieceDiscount, "'True'", "NULL")), ", "), Interaction.IIf(expression2, 1, "NULL")), ","), Interaction.IIf(objSaleAndReturn.TransactionType == global::Utility.Utility.EnumSaleTransactionType.Cash, objSaleAndReturn.NetTotal, RuntimeHelpers.GetObjectValue(Interaction.IIf(objSaleAndReturn.TransactionType == global::Utility.Utility.EnumSaleTransactionType.Mixed, objSaleAndReturn.CashAmount, 0)))), ","), objSaleAndReturn.CreditCardAmount), ","), objSaleAndReturn.VATAmount), ",'"), objSaleAndReturn.CustomerShopID), "','"), objSaleAndReturn.Customer.MemberName.Replace("'", "''").ToString()), "',"), objSaleAndReturn.ExchangeRate), ") "), " Select max(sale_id) as NewSaleID from tblSalesNPTill WHERE Shop_id = "), objSaleAndReturn.Shop.ShopID), " AND left(left('000000000',9-len(sale_id)) + convert(varchar(9),sale_id),2) = '"), text2), "' "));
					objSaleAndReturn.SaleID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(trans, CommandType.Text, text, null)));
					objSaleAndReturn.ActivityLog.SQLType = "INSERT";
					objSaleAndReturn.ActivityLog.TableName = "tblSalesNPTill";
					objSaleAndReturn.ActivityLog.SQL = text;
					UtilityDAL.BuildSQLLog(objSaleAndReturn.ActivityLog, trans);
				}
				if (MyAction == global::Utility.Utility.EnumActions.Delete)
				{
					string text = "delete from tblSalesLineItemsNPTill  where Shop_id ='" + Conversions.ToString(objSaleAndReturn.Shop.ShopID) + "' and sale_id ='" + Conversions.ToString(objSaleAndReturn.SaleID) + "'";
					long RecrodAffected2 = 0L;
					Convert.ToInt32(SQLHelper.ExecuteNonQuery(trans, CommandType.Text, text, null, ref RecrodAffected2));
					RecrodAffected2 = 0L;
					objSaleAndReturn.ActivityLog.SQLType = "DELETE";
					objSaleAndReturn.ActivityLog.TableName = "tblSalesLineItemsNPTill";
					objSaleAndReturn.ActivityLog.SQL = text;
					UtilityDAL.BuildSQLLog(objSaleAndReturn.ActivityLog, trans);
				}
				else if ((MyAction == global::Utility.Utility.EnumActions.Save) | (MyAction == global::Utility.Utility.EnumActions.Update))
				{
					string text3 = "0";
					foreach (SaleAndReturnItems listOfSaleItem in objSaleAndReturn.ListOfSaleItems)
					{
						if (Conversion.Val(listOfSaleItem.SaleDetailID) > 0.0)
						{
							text3 = text3 + "," + Conversions.ToString(listOfSaleItem.SaleDetailID);
						}
					}
					string text = "delete from tblSalesLineItemsNPTill  where Shop_id ='" + Conversions.ToString(objSaleAndReturn.Shop.ShopID) + "' and sale_id ='" + Conversions.ToString(objSaleAndReturn.SaleID) + "' and sale_line_Item_ID Not IN (" + text3 + ")";
					long RecrodAffected3 = 0L;
					Convert.ToInt32(SQLHelper.ExecuteNonQuery(trans, CommandType.Text, text, null, ref RecrodAffected3));
					RecrodAffected3 = 0L;
					objSaleAndReturn.ActivityLog.SQLType = "DELETE";
					objSaleAndReturn.ActivityLog.TableName = "tblSalesLineItemsNPTill";
					objSaleAndReturn.ActivityLog.SQL = text;
					UtilityDAL.BuildSQLLog(objSaleAndReturn.ActivityLog, trans);
					double num = 0.0;
					foreach (SaleAndReturnItems listOfSaleItem2 in objSaleAndReturn.ListOfSaleItems)
					{
						num = GetProductCostPrice(Conversions.ToString(listOfSaleItem2.ProductItemID), listOfSaleItem2.RetailPrice, "");
						if (listOfSaleItem2.SaleDetailID > 0)
						{
							text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("Update tblSalesLineItemsNPTill Set   product_item_id = '" + Conversions.ToString(listOfSaleItem2.ProductItemID), "', "), " unit_price = '"), Conversions.ToString(listOfSaleItem2.RetailPrice)), "', "), " discount_id = "), Interaction.IIf(listOfSaleItem2.ProductDiscountID == 0.0, "NULL", listOfSaleItem2.ProductDiscountID)), ", "), " product_discount_amount = '"), listOfSaleItem2.ProductUnitDiscount), "', "), " mem_discount_amount = '"), listOfSaleItem2.CustomerDiscountPerUnit), "', "), " qty = '"), listOfSaleItem2.Qty), "', "), " is_return_item = '"), Interaction.IIf(listOfSaleItem2.Qty < 0.0, 1, 0)), "', "), " avg_cost = "), num), " , "), " product_adj_Discount = "), listOfSaleItem2.AdjustmentOnProduct), ","), " product_mkt_Discount = "), listOfSaleItem2.MarketingDiscountOnProduct), ", "), " pro_vat = "), listOfSaleItem2.VATValue), ","), " product_batch_no = '"), listOfSaleItem2.ProductBatchNo), "',"), " pro_weight = "), listOfSaleItem2.Con_Factor), " , PackSize= "), listOfSaleItem2.PackSize), ", employee_id="), listOfSaleItem2.Employee.ShopEmployeeID), " , VendorId="), listOfSaleItem2.VendorId), " WHERE sale_line_Item_ID = '"), listOfSaleItem2.SaleDetailID), "'"), " AND Shop_ID = '"), objSaleAndReturn.Shop.ShopID), "'"));
							SqlTransaction trans3 = trans;
							string commandText2 = text;
							long RecrodAffected = 0L;
							Convert.ToInt32(SQLHelper.ExecuteNonQuery(trans3, CommandType.Text, commandText2, null, ref RecrodAffected));
						}
						else
						{
							text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("insert into tblSalesLineItemsNPTill(shop_id, sale_id, product_item_id, unit_price, discount_id, product_discount_amount, mem_discount_amount, qty, is_return_item, avg_cost, product_adj_Discount, product_mkt_Discount, pro_vat,product_batch_no,pro_weight, Exchange_Rate, employee_id, VendorId,PackSize )  values ('" + Conversions.ToString(objSaleAndReturn.Shop.ShopID), "','"), Conversions.ToString(objSaleAndReturn.SaleID)), "','"), Conversions.ToString(listOfSaleItem2.ProductItemID)), "','"), Conversions.ToString(listOfSaleItem2.RetailPrice)), "',"), Interaction.IIf(listOfSaleItem2.ProductDiscountID == 0.0, "NULL", listOfSaleItem2.ProductDiscountID)), ",'"), listOfSaleItem2.ProductUnitDiscount), "','"), listOfSaleItem2.CustomerDiscountPerUnit), "','"), listOfSaleItem2.Qty), "','"), Interaction.IIf(listOfSaleItem2.Qty < 0.0, 1, 0)), "',"), num), ","), listOfSaleItem2.AdjustmentOnProduct), ","), listOfSaleItem2.MarketingDiscountOnProduct), ","), listOfSaleItem2.VATValue), ",'"), listOfSaleItem2.ProductBatchNo), "',"), listOfSaleItem2.Con_Factor), ", "), objSaleAndReturn.ExchangeRate), ", "), listOfSaleItem2.Employee.ShopEmployeeID), ", "), listOfSaleItem2.VendorId), ","), listOfSaleItem2.PackSize), ")"));
							SqlTransaction trans4 = trans;
							string commandText3 = text;
							long RecrodAffected = 0L;
							Convert.ToInt32(SQLHelper.ExecuteNonQuery(trans4, CommandType.Text, commandText3, null, ref RecrodAffected));
						}
					}
				}
				if (MyAction == global::Utility.Utility.EnumActions.Delete)
				{
					string text = "delete from tblSalesNPTill  where Shop_id ='" + Conversions.ToString(objSaleAndReturn.Shop.ShopID) + "' and sale_id ='" + Conversions.ToString(objSaleAndReturn.SaleID) + "'";
					long RecrodAffected4 = 0L;
					Convert.ToInt32(SQLHelper.ExecuteNonQuery(trans, CommandType.Text, text, null, ref RecrodAffected4));
					RecrodAffected4 = 0L;
				}
				switch (MyAction)
				{
				case global::Utility.Utility.EnumActions.Save:
					objSaleAndReturn.ActivityLog.FormAction = "Save";
					break;
				case global::Utility.Utility.EnumActions.Update:
					objSaleAndReturn.ActivityLog.FormAction = "Update";
					break;
				case global::Utility.Utility.EnumActions.Delete:
					objSaleAndReturn.ActivityLog.FormAction = "Delete";
					break;
				}
				objSaleAndReturn.ActivityLog.LogRef = Conversions.ToString(objSaleAndReturn.SaleID);
				objSaleAndReturn.ActivityLog.RefType = "Sale ID";
				UtilityDAL.BuildActivityLog(objSaleAndReturn.ActivityLog, trans);
				trans.Commit();
				return true;
			}
			trans.Rollback();
			return false;
		}
		catch (SqlException ex)
		{
			ProjectData.SetProjectError(ex);
			SqlException ex2 = ex;
			trans.Rollback();
			throw ex2;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			trans.Rollback();
			throw ex4;
		}
		finally
		{
			sqlConnection.Close();
		}
	}

	/// <summary>
	///  CR # 6980 This function will be calling from Sales
	///  </summary>
	/// <param name="objSaleAndReturn"></param>
	/// <param name="MyAction"></param>
	/// <param name="strMsgIfPhyAuditExists"></param>
	/// <returns></returns>
	/// <remarks></remarks>
	public bool AddToNPTill(SaleAndReturn objSaleAndReturn, global::Utility.Utility.EnumActions MyAction, ref string strMsgIfPhyAuditExists)
	{
		strMsgIfPhyAuditExists = "";
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction trans = sqlConnection.BeginTransaction();
		try
		{
			bool expression = false;
			bool expression2 = false;
			double num = 0.0;
			if (objSaleAndReturn.IsMultiplePyaments)
			{
				if ((objSaleAndReturn.CreditCardAmount != 0.0 && objSaleAndReturn.CashAmount != 0.0) ? true : false)
				{
					expression2 = true;
				}
				if (decimal.Compare(objSaleAndReturn.CreditAmount, 0m) != 0)
				{
					expression = true;
				}
				num = objSaleAndReturn.NetTotal - (Convert.ToDouble(objSaleAndReturn.CreditAmount) + objSaleAndReturn.CreditCardAmount);
			}
			else if (objSaleAndReturn.TransactionType == global::Utility.Utility.EnumSaleTransactionType.Cash)
			{
				expression2 = false;
				objSaleAndReturn.CreditCard.CreditCardID = 0;
				num = objSaleAndReturn.NetTotal;
			}
			else if (objSaleAndReturn.TransactionType == global::Utility.Utility.EnumSaleTransactionType.CreditCard)
			{
				expression = false;
				expression2 = false;
			}
			else if (objSaleAndReturn.TransactionType == global::Utility.Utility.EnumSaleTransactionType.Credit)
			{
				expression = true;
				expression2 = false;
				objSaleAndReturn.CreditCard.CreditCardID = 0;
			}
			else if (objSaleAndReturn.TransactionType == global::Utility.Utility.EnumSaleTransactionType.Mixed)
			{
				expression = false;
				expression2 = true;
				num = objSaleAndReturn.CashAmount;
			}
			if (SaleEffectUponInventory(ref trans, objSaleAndReturn, MyAction, ref strMsgIfPhyAuditExists))
			{
				if (objSaleAndReturn.SaleID > 0)
				{
					if (MyAction == global::Utility.Utility.EnumActions.Update)
					{
						string text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("UPDATE tblSalesNPTill SET  member_id = ", Interaction.IIf(objSaleAndReturn.Customer.MemberID == 0, "Null", objSaleAndReturn.Customer.MemberID)), ", "), " Cust_name ='"), objSaleAndReturn.Customer.MemberName.Replace("'", "''").ToString()), "', "), " sale_date ='"), Strings.Format(objSaleAndReturn.SaleDateTime, "yyyy/MM/dd hh:m:ss tt")), "', "), " credit_card_id ="), Interaction.IIf(objSaleAndReturn.CreditCard.CreditCardID == 0, "Null", objSaleAndReturn.CreditCard.CreditCardID)), ", "), " User_id ="), objSaleAndReturn.UserInfo.UserID), ", "), " adjustment_amount ="), objSaleAndReturn.AdjustmentAmount), ", "), " GT_amount ="), objSaleAndReturn.GrossTotal), ", "), " Mark_discount ="), objSaleAndReturn.MarketingDiscount), ", "), " NT_amount ="), objSaleAndReturn.NetTotal), ", "), " Adjustment_comments =N'"), objSaleAndReturn.Comments.Trim().Replace("'", "''")), "', "), " pos_Code ='"), objSaleAndReturn.UserInfo.POSCode), "', "), " sale_ref_no ='"), Interaction.IIf(objSaleAndReturn.CustomerEmployee.IsScanned, "*", "")), "', "), " employee_id ="), Interaction.IIf(objSaleAndReturn.Employee.ShopEmployeeID == 0, "Null", objSaleAndReturn.Employee.ShopEmployeeID)), " , "), " cust_cash ="), objSaleAndReturn.CashAmount), ", "), " cust_bal ="), objSaleAndReturn.BalanceAmount), ", "), " isCreditSale ="), Interaction.IIf(expression, 1, "NULL")), ", "), " invoice_type ="), Interaction.IIf(objSaleAndReturn.AllowCutPieceDiscount, "'True'", "NULL")), ", "), " isMixSale ="), Interaction.IIf(expression2, 1, "NULL")), ", "), " Cash_amt ="), num), ", "), " Card_amt ="), objSaleAndReturn.CreditCardAmount), ", "), " vat = "), objSaleAndReturn.VATAmount), ", "), " MemberShopID = "), objSaleAndReturn.CustomerShopID), ", "), " EmployeeRegNo='"), objSaleAndReturn.CustomerEmployee.RegisterationNo.Replace("'", "''").ToString()), "' , "), " EmployeeName ='"), objSaleAndReturn.CustomerEmployee.EmployeeName.Replace("'", "''").ToString()), "' , "), " [DepartmentName]='"), objSaleAndReturn.CustomerEmployee.Department.ShopDepartmentName.Replace("'", "''").ToString()), "' , "), " [DepartmentId]='"), objSaleAndReturn.CustomerEmployee.Department.ShopDepartmentID), "', "), " IsMultiplePayments ="), Interaction.IIf(objSaleAndReturn.IsMultiplePyaments, 1, 0)), ", "), " CreditAmount ="), objSaleAndReturn.CreditAmount), ","), " TableId = "), objSaleAndReturn.TableId), ","), " TableDesc = '"), objSaleAndReturn.TableDesc), "', "), " TableStatus = '"), objSaleAndReturn.TableStatus), "', "), " SaleReturningNo = '"), objSaleAndReturn.SaleReturningNo), "', "), " DMNO = '"), objSaleAndReturn.CustomerEmployee.DMNO), "', "), " DNO = '"), objSaleAndReturn.CustomerEmployee.DNO), "'"), ", mobileNumber = '"), objSaleAndReturn.CustomerMobileNo), "' "), " ,cust_address = '"), objSaleAndReturn.CustomerAddress.Trim().Replace("'", "''")), "' "), " WHERE shop_id = '"), objSaleAndReturn.Shop.ShopID), "' AND Sale_ID = '"), objSaleAndReturn.SaleID), "' "));
						SqlTransaction trans2 = trans;
						string commandText = text;
						long RecrodAffected = 0L;
						Convert.ToInt32(SQLHelper.ExecuteNonQuery(trans2, CommandType.Text, commandText, null, ref RecrodAffected));
						objSaleAndReturn.ActivityLog.SQLType = "UPDATE";
						objSaleAndReturn.ActivityLog.TableName = "tblSalesNPTill";
						objSaleAndReturn.ActivityLog.SQL = text;
						UtilityDAL.BuildSQLLog(objSaleAndReturn.ActivityLog, trans);
					}
				}
				else
				{
					double num2 = ((objSaleAndReturn.CustomerReceipt != null) ? objSaleAndReturn.CustomerReceipt.Amount : 0.0);
					string text2 = "" + global::Utility.Utility.GetSystemConfigurationValue("InvoiceYearCode").ToString();
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text2, "", TextCompare: true) == 0)
					{
						text2 = "00";
					}
					string text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(" INSERT INTO tblSalesNPTill (sale_id, shop_id, member_id, sale_date, credit_card_id,  User_id, adjustment_amount, GT_amount, Mark_discount, NT_amount, Adjustment_comments,  pos_Code, sale_ref_no, employee_id , cust_cash, cust_bal,  isCreditSale, invoice_type, isMixSale, Cash_amt, Card_amt, vat, MemberShopID, cust_name,  external_ref_Type, external_ref_id, Exchange_Rate,EmployeeRegNo, EmployeeName, DepartmentName, DepartmentId, IsMultiplePayments, CreditAmount,OfflineTillSaleID, CustomerReceipt, CustomerPrevBalance, TableId, TableDesc, TableStatus, SaleReturningNo,DMNO,DNO, IsWebSale, BuildFromSales,mobileNumber,cust_address)  values (" + Conversions.ToString(GetNewSaleID(objSaleAndReturn.Shop.ShopID, ref trans)), ",'"), Conversions.ToString(objSaleAndReturn.Shop.ShopID)), "',"), Interaction.IIf(objSaleAndReturn.Customer.MemberID == 0, "Null", objSaleAndReturn.Customer.MemberID)), ", '"), Strings.Format(objSaleAndReturn.SaleDateTime, "yyyy/MM/dd hh:m:ss tt")), "' ,"), Interaction.IIf(objSaleAndReturn.CreditCard.CreditCardID == 0, "Null", objSaleAndReturn.CreditCard.CreditCardID)), ", "), " "), objSaleAndReturn.UserInfo.UserID), ","), objSaleAndReturn.AdjustmentAmount), ", "), objSaleAndReturn.GrossTotal), ", "), objSaleAndReturn.MarketingDiscount), ", "), objSaleAndReturn.NetTotal), ", N'"), objSaleAndReturn.Comments.Trim().Replace("'", "''")), "', "), " '"), objSaleAndReturn.UserInfo.POSCode), "', '"), Interaction.IIf(objSaleAndReturn.CustomerEmployee.IsScanned, "*", "")), "', "), Interaction.IIf(objSaleAndReturn.Employee.ShopEmployeeID == 0, "Null", objSaleAndReturn.Employee.ShopEmployeeID)), ","), objSaleAndReturn.CashAmount), ","), objSaleAndReturn.BalanceAmount), ", "), " "), Interaction.IIf(expression, 1, "NULL")), " , "), Interaction.IIf(objSaleAndReturn.AllowCutPieceDiscount, "'True'", "NULL")), ", "), Interaction.IIf(expression2, 1, "NULL")), ","), num), ","), objSaleAndReturn.CreditCardAmount), ","), objSaleAndReturn.VATAmount), ",'"), objSaleAndReturn.CustomerShopID), "','"), objSaleAndReturn.Customer.MemberName.Replace("'", "''").ToString()), "' , "), " "), Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objSaleAndReturn.ExternalRefType.Trim(), "", TextCompare: true) == 0, "NULL", "'" + objSaleAndReturn.ExternalRefType.Trim() + "'")), " , "), Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objSaleAndReturn.ExternalRefID.Trim(), "", TextCompare: true) == 0, "NULL", "'" + objSaleAndReturn.ExternalRefID.Trim() + "'")), ","), objSaleAndReturn.ExchangeRate), ", '"), objSaleAndReturn.CustomerEmployee.RegisterationNo.Replace("'", "''").ToString()), "' ,'"), objSaleAndReturn.CustomerEmployee.EmployeeName.Replace("'", "''").ToString()), "' , '"), objSaleAndReturn.CustomerEmployee.Department.ShopDepartmentName.Replace("'", "''").ToString()), "' , '"), objSaleAndReturn.CustomerEmployee.Department.ShopDepartmentID), "', "), Interaction.IIf(objSaleAndReturn.IsMultiplePyaments, 1, 0)), ", "), objSaleAndReturn.CreditAmount), ","), objSaleAndReturn.OfflineTillSaleID), " ,"), num2), ","), objSaleAndReturn.CustomerPrevBalance), ","), objSaleAndReturn.TableId), ",'"), objSaleAndReturn.TableDesc), "','"), objSaleAndReturn.TableStatus), "' ,'"), objSaleAndReturn.SaleReturningNo), "','"), objSaleAndReturn.CustomerEmployee.DMNO), "','"), objSaleAndReturn.CustomerEmployee.DNO), "', "), Interaction.IIf(objSaleAndReturn.IsWebSale, 1, 0)), ", 1,'"), objSaleAndReturn.CustomerMobileNo), "','"), objSaleAndReturn.CustomerAddress.Trim().Replace("'", "''")), "') "), " Select max(sale_id) as NewSaleID from tblSalesNPTill WHERE Shop_id = "), objSaleAndReturn.Shop.ShopID), " AND left(left('000000000',9-len(sale_id)) + convert(varchar(9),sale_id),2) = '"), text2), "' "));
					objSaleAndReturn.SaleID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(trans, CommandType.Text, text, null)));
					objSaleAndReturn.ActivityLog.SQLType = "INSERT";
					objSaleAndReturn.ActivityLog.TableName = "tblSalesNPTill";
					objSaleAndReturn.ActivityLog.SQL = text;
					UtilityDAL.BuildSQLLog(objSaleAndReturn.ActivityLog, trans);
				}
				if (MyAction == global::Utility.Utility.EnumActions.Delete)
				{
					string text = "delete from tblSalesLineItemsNPTill  where Shop_id ='" + Conversions.ToString(objSaleAndReturn.Shop.ShopID) + "' and sale_id ='" + Conversions.ToString(objSaleAndReturn.SaleID) + "'";
					long RecrodAffected2 = 0L;
					Convert.ToInt32(SQLHelper.ExecuteNonQuery(trans, CommandType.Text, text, null, ref RecrodAffected2));
					RecrodAffected2 = 0L;
					objSaleAndReturn.ActivityLog.SQLType = "DELETE";
					objSaleAndReturn.ActivityLog.TableName = "tblSalesLineItemsNPTill";
					objSaleAndReturn.ActivityLog.SQL = text;
					UtilityDAL.BuildSQLLog(objSaleAndReturn.ActivityLog, trans);
				}
				else if ((MyAction == global::Utility.Utility.EnumActions.Save) | (MyAction == global::Utility.Utility.EnumActions.Update))
				{
					string text3 = "0";
					foreach (SaleAndReturnItems listOfSaleItem in objSaleAndReturn.ListOfSaleItems)
					{
						if (Conversion.Val(listOfSaleItem.SaleDetailID) > 0.0)
						{
							text3 = text3 + "," + Conversions.ToString(listOfSaleItem.SaleDetailID);
						}
					}
					string text = "delete from tblSalesLineItemsNPTill  where Shop_id ='" + Conversions.ToString(objSaleAndReturn.Shop.ShopID) + "' and sale_id ='" + Conversions.ToString(objSaleAndReturn.SaleID) + "' and sale_line_Item_ID Not IN (" + text3 + ")";
					long RecrodAffected3 = 0L;
					Convert.ToInt32(SQLHelper.ExecuteNonQuery(trans, CommandType.Text, text, null, ref RecrodAffected3));
					RecrodAffected3 = 0L;
					objSaleAndReturn.ActivityLog.SQLType = "DELETE";
					objSaleAndReturn.ActivityLog.TableName = "tblSalesLineItemsNPTill";
					objSaleAndReturn.ActivityLog.SQL = text;
					UtilityDAL.BuildSQLLog(objSaleAndReturn.ActivityLog, trans);
					double num3 = 0.0;
					foreach (SaleAndReturnItems listOfSaleItem2 in objSaleAndReturn.ListOfSaleItems)
					{
						num3 = GetProductCostPrice(Conversions.ToString(listOfSaleItem2.ProductItemID), listOfSaleItem2.RetailPrice, "");
						if (listOfSaleItem2.SaleDetailID > 0)
						{
							text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("Update tblSalesLineItemsNPTill Set   product_item_id = '" + Conversions.ToString(listOfSaleItem2.ProductItemID), "', "), " unit_price = '"), Conversions.ToString(listOfSaleItem2.RetailPrice)), "', "), " Taged_price = '"), Conversions.ToString(listOfSaleItem2.TaggedPrice)), "', "), " discount_id = "), Interaction.IIf(listOfSaleItem2.ProductDiscountID == 0.0, "NULL", listOfSaleItem2.ProductDiscountID)), ", "), " product_discount_amount = '"), listOfSaleItem2.ProductUnitDiscount), "', "), " mem_discount_amount = '"), listOfSaleItem2.CustomerDiscountPerUnit), "', "), " CustomerDiscount = '"), listOfSaleItem2.CustomerDiscount), "', "), " qty = '"), listOfSaleItem2.Qty), "', "), " is_return_item = '"), Interaction.IIf(listOfSaleItem2.Qty < 0.0, 1, 0)), "', "), " avg_cost = "), listOfSaleItem2.AvgCost), " , "), " product_adj_Discount = "), listOfSaleItem2.AdjustmentOnProduct), ","), " product_mkt_Discount = "), listOfSaleItem2.MarketingDiscountOnProduct), ", "), " pro_vat = "), listOfSaleItem2.VATValue), ", "), " product_batch_no=N'"), listOfSaleItem2.ProductBatchNo.Trim().Replace("'", "''")), "', "), " pro_weight="), listOfSaleItem2.Con_Factor), " ,additional_tax_percent= "), listOfSaleItem2.AdditionalTaxpercent), ",additional_tax="), listOfSaleItem2.AdditionalTax), ", "), " VatFactor="), listOfSaleItem2.VatFactor), ", PriceIncludeVat='"), listOfSaleItem2.PriceIncludeVat), "', DiscountFromTagPrice='"), listOfSaleItem2.DiscountFromTagPrice), "', VatOnRetailPrice="), listOfSaleItem2.VatOnRetailPrice), ","), " PriceForDiscount="), listOfSaleItem2.PriceForDiscount), ", PriceAfterDiscount="), listOfSaleItem2.PriceAfterDiscount), ", VatChargedPerUnit="), listOfSaleItem2.VatChargedPerUnit), " , employee_id="), listOfSaleItem2.Employee.ShopEmployeeID), ", VendorId="), listOfSaleItem2.VendorId), ", "), " vat_type='"), listOfSaleItem2.VatType), "', "), " Loyality_CashDiscount = '"), listOfSaleItem2.LoyalityCashDiscount), "', "), " Loyality_EarnedPoints = '"), listOfSaleItem2.LoyalityEarnedPoints), "', "), " DiscountCategory = '"), listOfSaleItem2.DiscCategory), "', PackSize= "), listOfSaleItem2.PackSize), ", Con_Unit= N'"), listOfSaleItem2.Con_Unit.Trim().Replace("'", "''")), "'"), " WHERE sale_line_Item_ID = '"), listOfSaleItem2.SaleDetailID), "'"), " AND Shop_ID = '"), objSaleAndReturn.Shop.ShopID), "'"));
							SqlTransaction trans3 = trans;
							string commandText2 = text;
							long RecrodAffected = 0L;
							Convert.ToInt32(SQLHelper.ExecuteNonQuery(trans3, CommandType.Text, commandText2, null, ref RecrodAffected));
						}
						else
						{
							text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("insert into tblSalesLineItemsNPTill( shop_id, sale_id, product_item_id, unit_price, taged_price, discount_id, product_discount_amount, mem_discount_amount,CustomerDiscount, qty, is_return_item, avg_cost, product_adj_Discount, product_mkt_Discount, pro_vat,product_batch_no, pro_weight , additional_tax_percent,additional_tax , Exchange_Rate, VatFactor, PriceIncludeVat, DiscountFromTagPrice, VatOnRetailPrice, PriceForDiscount, PriceAfterDiscount, VatChargedPerUnit, employee_id, VendorId, Vat_Type ,Loyality_CashDiscount ,Loyality_EarnedPoints ,DiscountCategory, Product_Code, NestedItemId,PackSize,Con_Unit, BarcodeType)  values (" + Conversions.ToString(objSaleAndReturn.Shop.ShopID), ","), Conversions.ToString(objSaleAndReturn.SaleID)), ","), Conversions.ToString(listOfSaleItem2.ProductItemID)), ",'"), Conversions.ToString(listOfSaleItem2.RetailPrice)), "','"), Conversions.ToString(listOfSaleItem2.TaggedPrice)), "',"), Interaction.IIf(listOfSaleItem2.ProductDiscountID == 0.0, "NULL", listOfSaleItem2.ProductDiscountID)), ",'"), listOfSaleItem2.ProductUnitDiscount), "','"), listOfSaleItem2.CustomerDiscountPerUnit), "','"), listOfSaleItem2.CustomerDiscount), "','"), listOfSaleItem2.Qty), "','"), Interaction.IIf(listOfSaleItem2.Qty < 0.0, 1, 0)), "',"), listOfSaleItem2.AvgCost), ","), listOfSaleItem2.AdjustmentOnProduct), ","), listOfSaleItem2.MarketingDiscountOnProduct), ","), listOfSaleItem2.VATValue), ",N'"), listOfSaleItem2.ProductBatchNo.Trim().Replace("'", "''")), "',"), listOfSaleItem2.Con_Factor), ","), listOfSaleItem2.AdditionalTaxpercent), ","), listOfSaleItem2.AdditionalTax), ", "), objSaleAndReturn.ExchangeRate), ", "), listOfSaleItem2.VatFactor), ", '"), listOfSaleItem2.PriceIncludeVat), "', '"), listOfSaleItem2.DiscountFromTagPrice), "', "), listOfSaleItem2.VatOnRetailPrice), ", "), listOfSaleItem2.PriceForDiscount), ", "), listOfSaleItem2.PriceAfterDiscount), ", "), listOfSaleItem2.VatChargedPerUnit), ", "), listOfSaleItem2.Employee.ShopEmployeeID), ", "), listOfSaleItem2.VendorId), ", '"), listOfSaleItem2.VatType), "','"), listOfSaleItem2.LoyalityCashDiscount), "','"), listOfSaleItem2.LoyalityEarnedPoints), "','"), listOfSaleItem2.DiscCategory), "','"), listOfSaleItem2.ProductCode), "',"), listOfSaleItem2.NestedItemId), ","), listOfSaleItem2.PackSize), ",N'"), listOfSaleItem2.Con_Unit.Trim().Replace("'", "''")), "' ,'"), listOfSaleItem2.BarcodeType), "')"));
							SqlTransaction trans4 = trans;
							string commandText3 = text;
							long RecrodAffected = 0L;
							Convert.ToInt32(SQLHelper.ExecuteNonQuery(trans4, CommandType.Text, commandText3, null, ref RecrodAffected));
						}
					}
				}
				if (MyAction == global::Utility.Utility.EnumActions.Delete)
				{
					string text = "delete from tblSalesNPTill  where Shop_id ='" + Conversions.ToString(objSaleAndReturn.Shop.ShopID) + "' and sale_id ='" + Conversions.ToString(objSaleAndReturn.SaleID) + "'";
					long RecrodAffected4 = 0L;
					Convert.ToInt32(SQLHelper.ExecuteNonQuery(trans, CommandType.Text, text, null, ref RecrodAffected4));
					RecrodAffected4 = 0L;
				}
				switch (MyAction)
				{
				case global::Utility.Utility.EnumActions.Save:
					objSaleAndReturn.ActivityLog.FormAction = "Save";
					break;
				case global::Utility.Utility.EnumActions.Update:
					objSaleAndReturn.ActivityLog.FormAction = "Update";
					break;
				case global::Utility.Utility.EnumActions.Delete:
					objSaleAndReturn.ActivityLog.FormAction = "Delete";
					break;
				}
				objSaleAndReturn.ActivityLog.LogRef = Conversions.ToString(objSaleAndReturn.SaleID);
				objSaleAndReturn.ActivityLog.RefType = "Sale ID";
				UtilityDAL.BuildActivityLog(objSaleAndReturn.ActivityLog, trans);
				trans.Commit();
				return true;
			}
			trans.Rollback();
			return false;
		}
		catch (SqlException ex)
		{
			ProjectData.SetProjectError(ex);
			SqlException ex2 = ex;
			trans.Rollback();
			throw ex2;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			trans.Rollback();
			throw ex4;
		}
		finally
		{
			sqlConnection.Close();
		}
	}

	public static DataTable GetAll(int intShopID, string POSCode, long ViewableInvoiceCount = 0L)
	{
		try
		{
			string text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("Select * from ( SELECT    ", Interaction.IIf(ViewableInvoiceCount > 0, "TOP " + Conversions.ToString(ViewableInvoiceCount) + "", "")), " tblSalesNPTill.sale_id AS [Invoice #], tblSalesNPTill.shop_id, tblMemberInfo.member_id AS [Customer ID], RIGHT('000' + tblDefShops.ShopMembershipCode, 3) + '-' + RIGHT('000000' + CONVERT(varchar(6), tblMemberInfo.member_no), 6) + '-' + CONVERT(varchar(2), tblDefMemberTypes.percentage_code) + '-' + RIGHT('0' + CONVERT(varchar(2), tblMemberInfo.card_duplicate_no), 2) AS [Customer Code], ISNULL(tblMemberInfo.member_name, tblSalesNPTill.cust_name) AS [Customer Name], tblDefShopEmployees.shop_employee_id AS [Sale Person ID], tblDefShopEmployees.field_Code AS [Sale Person Code], tblDefShopEmployees.field_name AS [Sale Person Name], tblSalesNPTill.sale_date AS [Sale Date], tblSalesNPTill.invoice_no AS [Invoice No], CONVERT(numeric(18, "), global::Utility.Utility.gintAmountRound), "), ROUND(tblSalesNPTill.GT_amount, "), global::Utility.Utility.gintAmountRound), ")) AS [Gross Total], CONVERT(numeric(18, "), global::Utility.Utility.gintAmountRound), "), ROUND(tblSalesNPTill.Mark_Discount, "), global::Utility.Utility.gintAmountRound), ")) AS [Marketing Discount Total], CONVERT(numeric(18, "), global::Utility.Utility.gintAmountRound), "), ROUND(tblSalesNPTill.adjustment_amount, "), global::Utility.Utility.gintAmountRound), ")) AS [Adjustment Total], CONVERT(numeric(18, "), global::Utility.Utility.gintAmountRound), "), ROUND(tblSalesNPTill.NT_amount, "), global::Utility.Utility.gintAmountRound), ")) AS [Net Total], tblSalesNPTill.adjustment_comments AS Comments, CONVERT(numeric(18, "), global::Utility.Utility.gintAmountRound), "), ROUND(tblSalesNPTill.cust_cash, "), global::Utility.Utility.gintAmountRound), ")) AS [Customer Cash], CONVERT(numeric(18, "), global::Utility.Utility.gintAmountRound), "), ROUND(tblSalesNPTill.cust_bal, "), global::Utility.Utility.gintAmountRound), ")) AS [Customer Balance], CONVERT(numeric(18, "), global::Utility.Utility.gintAmountRound), "), ROUND(tblSalesNPTill.isCreditSale, "), global::Utility.Utility.gintAmountRound), ")) AS [Is Credit Sale], tblSalesNPTill.isMixSale AS [Is Mix Sale], CONVERT(numeric(18, "), global::Utility.Utility.gintAmountRound), "), ROUND(tblSalesNPTill.Cash_amt, "), global::Utility.Utility.gintAmountRound), ")) AS [Cash Amount], CONVERT(numeric(18, "), global::Utility.Utility.gintAmountRound), "), ROUND(tblSalesNPTill.Card_amt, "), global::Utility.Utility.gintAmountRound), ")) AS [Card Amount], CONVERT(numeric(18, "), global::Utility.Utility.gintAmountRound), "), ROUND(tblSalesNPTill.vat, "), global::Utility.Utility.gintAmountRound), ")) AS VAT, tblSalesNPTill.credit_card_id AS [Credit Card ID], CONVERT(numeric(18, "), global::Utility.Utility.gintAmountRound), "), ROUND(SUM(tblSalesLineItemsNPTill.CustomerDiscount), "), global::Utility.Utility.gintAmountRound), ")) AS [Customer Discount], CONVERT(numeric(18, "), global::Utility.Utility.gintAmountRound), "), ROUND(SUM(tblSalesLineItemsNPTill.MarketingDiscount), "), global::Utility.Utility.gintAmountRound), ")) AS [Marketing Discount], CONVERT(numeric(18, "), global::Utility.Utility.gintAmountRound), "), ROUND(SUM(tblSalesLineItemsNPTill.Adjustment), "), global::Utility.Utility.gintAmountRound), ")) AS Adjustment, tblMemberInfo.Shop_ID as [Customer Shop ID], tblSalesNPTill.invoice_Type AS [Invoice Type], CONVERT(numeric(18, "), global::Utility.Utility.gintQtyRound), "), ROUND(SUM(tblSalesLineItemsNPTill.qty), "), global::Utility.Utility.gintQtyRound), ")) AS Qty "), " FROM         tblSalesNPTill LEFT OUTER JOIN tblDefShops INNER JOIN tblDefMemberTypes INNER JOIN tblMemberInfo ON tblDefMemberTypes.member_type_id = tblMemberInfo.member_type_id ON tblDefShops.shop_id = tblMemberInfo.shop_id ON tblSalesNPTill.member_id = tblMemberInfo.member_id AND tblSalesNPTill.memberShopID = tblMemberInfo.shop_id LEFT OUTER JOIN tblDefShopEmployees ON tblSalesNPTill.employee_id = tblDefShopEmployees.shop_employee_id LEFT OUTER JOIN "), " \t(SELECT     sale_id, shop_id, mem_discount_amount * qty AS CustomerDiscount, qty, product_adj_Discount AS Adjustment,  product_mkt_Discount * qty AS MarketingDiscount, pro_vat * qty AS VAT FROM tblSalesLineItemsNPTill AS tblSalesLineItemsNPTill_1 WHERE      (shop_id = '"), intShopID), "')) AS tblSalesLineItemsNPTill  "), " ON tblSalesNPTill.sale_id = tblSalesLineItemsNPTill.sale_id AND  tblSalesNPTill.shop_id = tblSalesLineItemsNPTill.shop_id LEFT OUTER JOIN tblDefCreditCards ON tblSalesNPTill.credit_card_id = tblDefCreditCards.credit_card_id "), " WHERE     (tblSalesNPTill.shop_id = '"), intShopID), "') and ( pos_code='"), POSCode), "') "), " Group BY tblSalesNPTill.sale_id, tblSalesNPTill.shop_id, tblMemberInfo.member_id, tblMemberInfo.member_no, ISNULL(tblMemberInfo.member_name, tblSalesNPTill.cust_name), tblDefShopEmployees.shop_employee_id , tblDefShopEmployees.field_Code , tblDefShopEmployees.field_name , tblSalesNPTill.sale_date , tblSalesNPTill.invoice_no , tblSalesNPTill.GT_amount , tblSalesNPTill.Mark_Discount , tblSalesNPTill.adjustment_amount , tblSalesNPTill.NT_amount , tblSalesNPTill.adjustment_comments , tblSalesNPTill.cust_cash , tblSalesNPTill.cust_bal , tblSalesNPTill.isCreditSale , tblSalesNPTill.isMixSale , tblSalesNPTill.Cash_amt , tblSalesNPTill.Card_amt , tblSalesNPTill.vat, tblSalesNPTill.credit_card_id, RIGHT('000' + tblDefShops.ShopMembershipCode, 3) + '-' + RIGHT('000000' + CONVERT(varchar(6), tblMemberInfo.member_no), 6) + '-' + CONVERT(varchar(2), tblDefMemberTypes.percentage_code) + '-' + RIGHT('0' + CONVERT(varchar(2), tblMemberInfo.card_duplicate_no), 2), tblMemberInfo.shop_id, tblSalesNPTill.invoice_Type   "), Interaction.IIf(ViewableInvoiceCount > 0, " ORDER BY [Invoice #] desc", "")), ") as tblSalesMaster"), " ORDER BY [Invoice #] asc"));
			DataTable dataTable = new DataTable("SaleMasterInfo");
			return new DALReports().GetDataTable(text.ToString());
		}
		catch (SqlException ex)
		{
			ProjectData.SetProjectError(ex);
			SqlException ex2 = ex;
			throw ex2;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			throw ex4;
		}
		finally
		{
			SqlDataAdapter sqlDataAdapter = null;
		}
	}

	public static DataTable funGetStrProducts(string STRNo, int ShopID)
	{
		try
		{
			string text;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.UCase(global::Utility.Utility.GetSystemConfigurationValue("product_code_only")), "TRUE", TextCompare: true) == 0)
			{
				text = "SELECT     tblProductItem.Product_Item_ID as [Product Item ID],tblDefProducts.Product_number AS [Product Code], ";
				text += "  tblDefProducts.item_name AS [Product Name], tblDefProductPrice.product_price AS Rate, tblStrItems.receive_quantity AS Qty, CASE WHEN tblDefProducts.vat_type = 'Value' THEN isnull(tblDefProducts.vat, 0) ELSE (CASE WHEN (tblDefProducts.IsUserDefine = 1) THEN isnull(tblDefProducts.vat, 0) ELSE isnull((tblDefProductPrice.product_price * (tblDefProducts.vat / 100)), 0) END) END AS VAT ";
				text += "  FROM         tblStrItems INNER JOIN tblProductItem ON tblStrItems.Product_Item_ID = tblProductItem.Product_Item_ID INNER JOIN tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN ";
				text += "  tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN tblStrs ON tblStrItems.str_id = tblStrs.str_id INNER JOIN tblDefProductPrice ON  ";
				text += "  tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id INNER JOIN tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id ";
				text = text + "  Where (tblStrs.str_number  = '" + STRNo + "' )And (tblDefProductPrice.end_date Is Null) and (tblStrs.receive_shop_id in (" + Conversions.ToString(ShopID) + "  )) AND  (tblStrs.receive_date Is Not Null) ";
				text += "  ORDER BY tblDefProducts.sort_order, tblDefProducts.Product_number, tblDefCombinitions.sort_order, tblDefCombinitions.field_code, tblDefSizes.sort_order , tblDefSizes.field_code ";
			}
			else
			{
				text = "SELECT     tblProductItem.Product_Item_ID as [Product Item ID],tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code AS [Product Code], ";
				text += "  tblDefProducts.item_name AS [Product Name], tblDefProductPrice.product_price AS Rate, tblStrItems.receive_quantity AS Qty, CASE WHEN tblDefProducts.vat_type = 'Value' THEN isnull(tblDefProducts.vat, 0) ELSE (CASE WHEN (tblDefProducts.IsUserDefine = 1) THEN isnull(tblDefProducts.vat, 0) ELSE isnull((tblDefProductPrice.product_price * (tblDefProducts.vat / 100)), 0) END) END AS VAT ";
				text += "  FROM         tblStrItems INNER JOIN tblProductItem ON tblStrItems.Product_Item_ID = tblProductItem.Product_Item_ID INNER JOIN tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN ";
				text += "  tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN tblStrs ON tblStrItems.str_id = tblStrs.str_id INNER JOIN tblDefProductPrice ON  ";
				text += "  tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id INNER JOIN tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id ";
				text = text + "  Where (tblStrs.str_number  = '" + STRNo + "' )And (tblDefProductPrice.end_date Is Null) and (tblStrs.receive_shop_id in (" + Conversions.ToString(ShopID) + "  )) AND  (tblStrs.receive_date Is Not Null) ";
				text += "  ORDER BY tblDefProducts.sort_order, tblDefProducts.Product_number, tblDefCombinitions.sort_order, tblDefCombinitions.field_code, tblDefSizes.sort_order , tblDefSizes.field_code ";
			}
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(text, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable("STRInfo");
			sqlDataAdapter.Fill(dataTable);
			return dataTable;
		}
		catch (SqlException ex)
		{
			ProjectData.SetProjectError(ex);
			SqlException ex2 = ex;
			throw ex2;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			throw ex4;
		}
		finally
		{
			SqlDataAdapter sqlDataAdapter = null;
		}
	}

	public static bool MarkIsScanned(int ShopID, int SaleID, string PosConnectionString = "")
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		if (PosConnectionString.ToString().Trim().Length > 0)
		{
			sqlConnection.ConnectionString = PosConnectionString;
		}
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string commandText = "UPDATE tblSalesNPTill SET  IsScanned = 1 WHERE Shop_Id = " + Conversions.ToString(ShopID) + " and Sale_id=" + Conversions.ToString(SaleID);
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected));
			sqlTransaction.Commit();
			return true;
		}
		catch (SqlException ex)
		{
			ProjectData.SetProjectError(ex);
			SqlException ex2 = ex;
			sqlTransaction.Rollback();
			throw ex2;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			sqlTransaction.Rollback();
			throw ex4;
		}
		finally
		{
			sqlConnection.Close();
		}
	}

	public static DataTable SearchInvoices(int ShopID, [Optional][DefaultParameterValue("")] string POSCode, [Optional][DefaultParameterValue("")] string SaleID, [Optional][DateTimeConstant(0L)] DateTime FromDate, [Optional][DateTimeConstant(0L)] DateTime ToDate, string PosConnectionString = "", bool IsCanceled = false)
	{
		SqlConnection sqlConnection = default(SqlConnection);
		try
		{
			SqlTransaction trans = default(SqlTransaction);
			if (PosConnectionString.ToString().Trim().Length > 0)
			{
				sqlConnection = new SqlConnection(PosConnectionString);
				sqlConnection.Open();
				trans = sqlConnection.BeginTransaction();
			}
			string text = "";
			if (!IsCanceled)
			{
				text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("Select * from ( SELECT    tblSalesNPTill.sale_id AS [Invoice #], tblSalesNPTill.shop_id, tblMemberInfo.member_id AS [Customer ID], RIGHT('000' + tblDefShops.ShopMembershipCode, 3) + '-' + RIGHT('000000' + CONVERT(varchar(6), tblMemberInfo.member_no), 6) + '-' + CONVERT(varchar(2), tblDefMemberTypes.percentage_code) + '-' + RIGHT('0' + CONVERT(varchar(2), tblMemberInfo.card_duplicate_no), 2) AS [Customer Code], tblMemberInfo.member_name AS [Customer Name], tblDefShopEmployees.shop_employee_id AS [Sale Person ID], tblDefShopEmployees.field_Code AS [Sale Person Code], tblDefShopEmployees.field_name AS [Sale Person Name], tblSalesNPTill.sale_date AS [Sale Date], tblSalesNPTill.invoice_no AS [Invoice No], CONVERT(numeric(18, " + Conversions.ToString(global::Utility.Utility.gintAmountRound), " ), ROUND(tblSalesNPTill.GT_amount, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " )) AS [Gross Total], CONVERT(numeric(18, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " ), ROUND(tblSalesNPTill.Mark_Discount, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " )) AS [Marketing Discount Total], CONVERT(numeric(18, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " ), ROUND(tblSalesNPTill.adjustment_amount, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " )) AS [Adjustment Total], CONVERT(numeric(18, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " ), ROUND(tblSalesNPTill.NT_amount, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " )) AS [Net Total], tblSalesNPTill.adjustment_comments AS Comments, CONVERT(numeric(18, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " ), ROUND(tblSalesNPTill.cust_cash, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " )) AS [Customer Cash], CONVERT(numeric(18, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " ), ROUND(tblSalesNPTill.cust_bal, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " )) AS [Customer Balance], CONVERT(numeric(18, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " ), ROUND(tblSalesNPTill.isCreditSale, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " )) AS [Is Credit Sale], tblSalesNPTill.isMixSale AS [Is Mix Sale], CONVERT(numeric(18, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " ), ROUND(tblSalesNPTill.Cash_amt, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " )) AS [Cash Amount], CONVERT(numeric(18, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " ), ROUND(tblSalesNPTill.Card_amt, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " )) AS [Card Amount], CONVERT(numeric(18, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " ), ROUND(tblSalesNPTill.vat, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " )) AS VAT, tblSalesNPTill.credit_card_id AS [Credit Card ID], CONVERT(numeric(18, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " ), ROUND(SUM(tblSalesLineItemsNPTill.CustomerDiscount), "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " )) AS [Customer Discount], CONVERT(numeric(18, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " ), ROUND(SUM(tblSalesLineItemsNPTill.MarketingDiscount), "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " )) AS [Marketing Discount], CONVERT(numeric(18, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " ), ROUND(SUM(tblSalesLineItemsNPTill.Adjustment),  "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), ")) AS Adjustment, tblMemberInfo.Shop_ID as [Customer Shop ID], tblSalesNPTill.invoice_Type AS [Invoice Type], CONVERT(numeric(18, "), Conversions.ToString(global::Utility.Utility.gintQtyRound)), "), ROUND(SUM(tblSalesLineItemsNPTill.qty), "), Conversions.ToString(global::Utility.Utility.gintQtyRound)), ")) AS Qty , 'Cancel' as [Cancel],'Delete' as [Delete], tblSalesNPTill.IsScanned, tblSalesNPTill.pos_code as [Pos Code]  "), " FROM         tblSalesNPTill LEFT OUTER JOIN tblDefShops INNER JOIN tblDefMemberTypes INNER JOIN tblMemberInfo ON tblDefMemberTypes.member_type_id = tblMemberInfo.member_type_id ON tblDefShops.shop_id = tblMemberInfo.shop_id ON tblSalesNPTill.member_id = tblMemberInfo.member_id AND tblSalesNPTill.memberShopID = tblMemberInfo.shop_id LEFT OUTER JOIN tblDefShopEmployees ON tblSalesNPTill.employee_id = tblDefShopEmployees.shop_employee_id LEFT OUTER JOIN "), " \t(SELECT     sale_id, shop_id, mem_discount_amount * qty AS CustomerDiscount, qty, product_adj_Discount AS Adjustment,  product_mkt_Discount * qty AS MarketingDiscount, pro_vat * qty AS VAT FROM tblSalesLineItemsNPTill AS tblSalesLineItemsNPTill_1 WHERE      (shop_id = '"), Conversions.ToString(ShopID)), "')) AS tblSalesLineItemsNPTill  "), " ON tblSalesNPTill.sale_id = tblSalesLineItemsNPTill.sale_id AND  tblSalesNPTill.shop_id = tblSalesLineItemsNPTill.shop_id LEFT OUTER JOIN tblDefCreditCards ON tblSalesNPTill.credit_card_id = tblDefCreditCards.credit_card_id "), " WHERE    sale_date between '"), Strings.Format(Conversions.ToDate(Conversions.ToString(FromDate.Date) + " 00:00:01"), "yyyy/MM/dd hh:mm:ss tt")), "' and  '"), Strings.Format(Conversions.ToDate(Conversions.ToString(ToDate.Date) + " 23:59:59"), "yyyy/MM/dd hh:mm:ss tt")), "'   "), Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(POSCode.Trim(), "", TextCompare: true) == 0, "", " and pos_code = '" + POSCode + "'")), Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(SaleID.Trim(), "", TextCompare: true) == 0, "", " and tblSalesNPTill.Sale_ID = '" + SaleID + "'")), " and (tblSalesNPTill.isCanceled=0 or tblSalesNPTill.isCanceled is null)"), " Group BY tblSalesNPTill.sale_id, tblSalesNPTill.shop_id, tblMemberInfo.member_id, tblMemberInfo.member_no, tblMemberInfo.member_name, tblDefShopEmployees.shop_employee_id , tblDefShopEmployees.field_Code , tblDefShopEmployees.field_name , tblSalesNPTill.sale_date , tblSalesNPTill.invoice_no , tblSalesNPTill.GT_amount , tblSalesNPTill.Mark_Discount , tblSalesNPTill.adjustment_amount , tblSalesNPTill.NT_amount , tblSalesNPTill.adjustment_comments , tblSalesNPTill.cust_cash , tblSalesNPTill.cust_bal , tblSalesNPTill.isCreditSale , tblSalesNPTill.isMixSale , tblSalesNPTill.Cash_amt , tblSalesNPTill.Card_amt , tblSalesNPTill.vat, tblSalesNPTill.credit_card_id, RIGHT('000' + tblDefShops.ShopMembershipCode, 3) + '-' + RIGHT('000000' + CONVERT(varchar(6), tblMemberInfo.member_no), 6) + '-' + CONVERT(varchar(2), tblDefMemberTypes.percentage_code) + '-' + RIGHT('0' + CONVERT(varchar(2), tblMemberInfo.card_duplicate_no), 2), tblMemberInfo.shop_id  , tblSalesNPTill.invoice_Type, IsScanned, tblSalesNPTill.pos_code "), ") as tblSalesMaster"), " ORDER BY [Invoice #] desc"));
			}
			else if (IsCanceled)
			{
				text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("Select * from ( SELECT    tblSalesNPTill.sale_id AS [Invoice #], tblSalesNPTill.shop_id, tblMemberInfo.member_id AS [Customer ID], RIGHT('000' + tblDefShops.ShopMembershipCode, 3) + '-' + RIGHT('000000' + CONVERT(varchar(6), tblMemberInfo.member_no), 6) + '-' + CONVERT(varchar(2), tblDefMemberTypes.percentage_code) + '-' + RIGHT('0' + CONVERT(varchar(2), tblMemberInfo.card_duplicate_no), 2) AS [Customer Code], tblMemberInfo.member_name AS [Customer Name], tblDefShopEmployees.shop_employee_id AS [Sale Person ID], tblDefShopEmployees.field_Code AS [Sale Person Code], tblDefShopEmployees.field_name AS [Sale Person Name], tblSalesNPTill.sale_date AS [Sale Date], tblSalesNPTill.invoice_no AS [Invoice No], CONVERT(numeric(18, " + Conversions.ToString(global::Utility.Utility.gintAmountRound), " ), ROUND(tblSalesNPTill.GT_amount, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " )) AS [Gross Total], CONVERT(numeric(18, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " ), ROUND(tblSalesNPTill.Mark_Discount, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " )) AS [Marketing Discount Total], CONVERT(numeric(18, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " ), ROUND(tblSalesNPTill.adjustment_amount, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " )) AS [Adjustment Total], CONVERT(numeric(18, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " ), ROUND(tblSalesNPTill.NT_amount, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " )) AS [Net Total], tblSalesNPTill.adjustment_comments AS Comments, CONVERT(numeric(18, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " ), ROUND(tblSalesNPTill.cust_cash, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " )) AS [Customer Cash], CONVERT(numeric(18, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " ), ROUND(tblSalesNPTill.cust_bal, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " )) AS [Customer Balance], CONVERT(numeric(18, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " ), ROUND(tblSalesNPTill.isCreditSale, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " )) AS [Is Credit Sale], tblSalesNPTill.isMixSale AS [Is Mix Sale], CONVERT(numeric(18, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " ), ROUND(tblSalesNPTill.Cash_amt, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " )) AS [Cash Amount], CONVERT(numeric(18, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " ), ROUND(tblSalesNPTill.Card_amt, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " )) AS [Card Amount], CONVERT(numeric(18, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " ), ROUND(tblSalesNPTill.vat, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " )) AS VAT, tblSalesNPTill.credit_card_id AS [Credit Card ID], CONVERT(numeric(18, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " ), ROUND(SUM(tblSalesLineItemsNPTill.CustomerDiscount), "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " )) AS [Customer Discount], CONVERT(numeric(18, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " ), ROUND(SUM(tblSalesLineItemsNPTill.MarketingDiscount), "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " )) AS [Marketing Discount], CONVERT(numeric(18, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " ), ROUND(SUM(tblSalesLineItemsNPTill.Adjustment),  "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), ")) AS Adjustment, tblMemberInfo.Shop_ID as [Customer Shop ID], tblSalesNPTill.invoice_Type AS [Invoice Type], CONVERT(numeric(18, "), Conversions.ToString(global::Utility.Utility.gintQtyRound)), "), ROUND(SUM(tblSalesLineItemsNPTill.qty), "), Conversions.ToString(global::Utility.Utility.gintQtyRound)), ")) AS Qty , 'Cancel' as [Cancel],'Delete' as [Delete], tblSalesNPTill.IsScanned, tblSalesNPTill.pos_code as [Pos Code]  "), " FROM         tblSalesNPTill LEFT OUTER JOIN tblDefShops INNER JOIN tblDefMemberTypes INNER JOIN tblMemberInfo ON tblDefMemberTypes.member_type_id = tblMemberInfo.member_type_id ON tblDefShops.shop_id = tblMemberInfo.shop_id ON tblSalesNPTill.member_id = tblMemberInfo.member_id AND tblSalesNPTill.memberShopID = tblMemberInfo.shop_id LEFT OUTER JOIN tblDefShopEmployees ON tblSalesNPTill.employee_id = tblDefShopEmployees.shop_employee_id LEFT OUTER JOIN "), " \t(SELECT     sale_id, shop_id, mem_discount_amount * qty AS CustomerDiscount, qty, product_adj_Discount AS Adjustment,  product_mkt_Discount * qty AS MarketingDiscount, pro_vat * qty AS VAT FROM tblSalesLineItemsNPTill AS tblSalesLineItemsNPTill_1 WHERE      (shop_id = '"), Conversions.ToString(ShopID)), "')) AS tblSalesLineItemsNPTill  "), " ON tblSalesNPTill.sale_id = tblSalesLineItemsNPTill.sale_id AND  tblSalesNPTill.shop_id = tblSalesLineItemsNPTill.shop_id LEFT OUTER JOIN tblDefCreditCards ON tblSalesNPTill.credit_card_id = tblDefCreditCards.credit_card_id "), " WHERE    sale_date between '"), Strings.Format(Conversions.ToDate(Conversions.ToString(FromDate.Date) + " 00:00:01"), "yyyy/MM/dd hh:mm:ss tt")), "' and  '"), Strings.Format(Conversions.ToDate(Conversions.ToString(ToDate.Date) + " 23:59:59"), "yyyy/MM/dd hh:mm:ss tt")), "'   "), Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(POSCode.Trim(), "", TextCompare: true) == 0, "", " and pos_code = '" + POSCode + "'")), Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(SaleID.Trim(), "", TextCompare: true) == 0, "", " and tblSalesNPTill.Sale_ID = '" + SaleID + "'")), " and (tblSalesNPTill.isCanceled=1 )"), " Group BY tblSalesNPTill.sale_id, tblSalesNPTill.shop_id, tblMemberInfo.member_id, tblMemberInfo.member_no, tblMemberInfo.member_name, tblDefShopEmployees.shop_employee_id , tblDefShopEmployees.field_Code , tblDefShopEmployees.field_name , tblSalesNPTill.sale_date , tblSalesNPTill.invoice_no , tblSalesNPTill.GT_amount , tblSalesNPTill.Mark_Discount , tblSalesNPTill.adjustment_amount , tblSalesNPTill.NT_amount , tblSalesNPTill.adjustment_comments , tblSalesNPTill.cust_cash , tblSalesNPTill.cust_bal , tblSalesNPTill.isCreditSale , tblSalesNPTill.isMixSale , tblSalesNPTill.Cash_amt , tblSalesNPTill.Card_amt , tblSalesNPTill.vat, tblSalesNPTill.credit_card_id, RIGHT('000' + tblDefShops.ShopMembershipCode, 3) + '-' + RIGHT('000000' + CONVERT(varchar(6), tblMemberInfo.member_no), 6) + '-' + CONVERT(varchar(2), tblDefMemberTypes.percentage_code) + '-' + RIGHT('0' + CONVERT(varchar(2), tblMemberInfo.card_duplicate_no), 2), tblMemberInfo.shop_id  , tblSalesNPTill.invoice_Type, IsScanned, tblSalesNPTill.pos_code "), ") as tblSalesMaster"), " ORDER BY [Invoice #] desc"));
			}
			DataTable dataTable = new DataTable("SaleSearchInfo");
			return new DALReports().GetDataTable(text.ToString(), trans);
		}
		catch (SqlException ex)
		{
			ProjectData.SetProjectError(ex);
			SqlException ex2 = ex;
			if ((double)ex2.ErrorCode == Conversions.ToDouble("-2146232060"))
			{
				throw new Exception("Could not connect the database.\nPlease check may be network is down or system is not running.");
			}
			throw ex2;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			throw ex4;
		}
		finally
		{
			SqlDataAdapter sqlDataAdapter = null;
			if ((sqlConnection != null && sqlConnection.State == ConnectionState.Open) ? true : false)
			{
				sqlConnection.Close();
			}
		}
	}

	public static DataTable SearchNPInvoices(int ShopID, [Optional][DefaultParameterValue("")] string POSCode, [Optional][DefaultParameterValue("")] string SaleID, [Optional][DateTimeConstant(0L)] DateTime FromDate, [Optional][DateTimeConstant(0L)] DateTime ToDate, bool IsCanceled = false)
	{
		try
		{
			string text = "";
			text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("Select * from ( SELECT    tblSalesNPTill.sale_id AS [Invoice #], tblSalesNPTill.shop_id, tblMemberInfo.member_id AS [Customer ID], RIGHT('000' + tblDefShops.ShopMembershipCode, 3) + '-' + RIGHT('000000' + CONVERT(varchar(6), tblMemberInfo.member_no), 6) + '-' + RIGHT('0' + CONVERT(varchar(2), tblMemberInfo.card_duplicate_no), 2) +   tblMemberInfo.Member_Security_Code AS [Customer Code], ISNULL(tblMemberInfo.member_name, tblSalesNPTill.cust_name) AS [Customer Name], tblDefShopEmployees.shop_employee_id AS [Sale Person ID], tblDefShopEmployees.field_Code AS [Sale Person Code], tblDefShopEmployees.field_name AS [Sale Person Name], tblSalesNPTill.sale_date AS [Sale Date], tblSalesNPTill.invoice_no AS [Invoice No], CONVERT(numeric(20, " + Conversions.ToString(global::Utility.Utility.gintAmountRound), " ), ROUND(tblSalesNPTill.GT_amount, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " )) AS [Gross Total], CONVERT(numeric(20, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " ), ROUND(tblSalesNPTill.Mark_Discount, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " )) AS [Marketing Discount Total], CONVERT(numeric(20, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " ), ROUND(tblSalesNPTill.adjustment_amount, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " )) AS [Adjustment Total], CONVERT(numeric(20, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " ), ROUND(tblSalesNPTill.NT_amount, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " )) AS [Net Total], tblSalesNPTill.adjustment_comments AS Comments, CONVERT(numeric(20, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " ), ROUND(tblSalesNPTill.cust_cash, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " )) AS [Customer Cash], CONVERT(numeric(20, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " ), ROUND(tblSalesNPTill.cust_bal, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " )) AS [Customer Balance], CONVERT(numeric(20, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " ), ROUND(tblSalesNPTill.isCreditSale, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " )) AS [Is Credit Sale], tblSalesNPTill.isMixSale AS [Is Mix Sale], CONVERT(numeric(20, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " ), ROUND(tblSalesNPTill.Cash_amt, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " )) AS [Cash Amount], CONVERT(numeric(20, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " ), ROUND(tblSalesNPTill.Card_amt, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " )) AS [Card Amount], CONVERT(numeric(20, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " ), ROUND(tblSalesNPTill.vat, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " )) AS VAT, tblSalesNPTill.credit_card_id AS [Credit Card ID], CONVERT(numeric(20, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " ), ROUND(SUM(tblSalesLineItemsNPTill.CustomerDiscount), "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " )) AS [Customer Discount], CONVERT(numeric(20, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " ), ROUND(SUM(tblSalesLineItemsNPTill.MarketingDiscount), "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " )) AS [Marketing Discount], CONVERT(numeric(20, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " ), ROUND(SUM(tblSalesLineItemsNPTill.Adjustment),  "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), ")) AS Adjustment, tblMemberInfo.Shop_ID as [Customer Shop ID], tblSalesNPTill.invoice_Type AS [Invoice Type], CONVERT(numeric(20, "), Conversions.ToString(global::Utility.Utility.gintQtyRound)), "), ROUND(SUM(tblSalesLineItemsNPTill.qty), "), Conversions.ToString(global::Utility.Utility.gintQtyRound)), ")) AS Qty,  "), " 'Cancel' as [Cancel],'Delete' as [Delete], tblSalesNPTill.IsScanned, tblSalesNPTill.pos_code as [Pos Code]  , external_ref_id  as [External RefID] "), " ,isnull(tblSalesNPTill.EmployeeRegNo,'') as EmployeeRegNo, isnull(tblSalesNPTill.EmployeeName,'') as EmployeeName , isnull(tblSalesNPTill.DepartmentName, '') as DepartmentName , isnull(tblSalesNPTill.DepartmentId, 0) as  DepartmentId, IsMultiplePayments, CreditAmount, isnull(offlineTillSaleId,0) as OfflineTillSaleId , isnull(tblSalesNPTill.SaleReturningNo,0) as SaleReturningNo,tblSalesNPTill.DMNO,tblSalesNPTill.DNO ,isnull(tblSalesNPTill.sale_ref_no,'') as sale_ref_no,mobilenumber,tblsalesNPTill.cust_address "), " FROM         tblSalesNPTill LEFT OUTER JOIN tblDefShops INNER JOIN tblDefMemberTypes INNER JOIN tblMemberInfo ON tblDefMemberTypes.member_type_id = tblMemberInfo.member_type_id ON tblDefShops.shop_id = tblMemberInfo.shop_id ON tblSalesNPTill.member_id = tblMemberInfo.member_id AND tblSalesNPTill.memberShopID = tblMemberInfo.shop_id LEFT OUTER JOIN tblDefShopEmployees ON tblSalesNPTill.employee_id = tblDefShopEmployees.shop_employee_id LEFT OUTER JOIN "), " \t(SELECT     sale_id, shop_id, mem_discount_amount * qty AS CustomerDiscount, qty, product_adj_Discount AS Adjustment,  product_mkt_Discount * qty AS MarketingDiscount, pro_vat * qty AS VAT FROM tblSalesLineItemsNPTill AS tblSalesLineItemsNPTill_1 WHERE      (shop_id = '"), Conversions.ToString(ShopID)), "')) AS tblSalesLineItemsNPTill  "), " ON tblSalesNPTill.sale_id = tblSalesLineItemsNPTill.sale_id AND  tblSalesNPTill.shop_id = tblSalesLineItemsNPTill.shop_id LEFT OUTER JOIN tblDefCreditCards ON tblSalesNPTill.credit_card_id = tblDefCreditCards.credit_card_id "), " WHERE     (tblSalesNPTill.shop_id = '"), Conversions.ToString(ShopID)), "')  and sale_date between '"), Strings.Format(Conversions.ToDate(Conversions.ToString(FromDate.Date) + " 00:00:01"), "yyyy/MM/dd hh:mm:ss tt")), "' and  '"), Strings.Format(Conversions.ToDate(Conversions.ToString(ToDate.Date) + " 23:59:59"), "yyyy/MM/dd hh:mm:ss tt")), "'   "), Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(POSCode.Trim(), "", TextCompare: true) == 0, "", " and pos_code = '" + POSCode + "'")), Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(SaleID.Trim(), "", TextCompare: true) != 0, " and tblSalesNPTill.Sale_ID = '" + SaleID + "'", "")), " and isnull(tblSalesNPTill.isCanceled,0) = "), Convert.ToByte(IsCanceled)), " and isnull(BuildFromSales,0) = 1 "), " Group BY tblSalesNPTill.sale_id, tblSalesNPTill.shop_id, tblMemberInfo.member_id, tblMemberInfo.member_no, ISNULL(tblMemberInfo.member_name, tblSalesNPTill.cust_name), tblDefShopEmployees.shop_employee_id , tblDefShopEmployees.field_Code , tblDefShopEmployees.field_name , tblSalesNPTill.sale_date , tblSalesNPTill.invoice_no , tblSalesNPTill.GT_amount , tblSalesNPTill.Mark_Discount , tblSalesNPTill.adjustment_amount , tblSalesNPTill.NT_amount , tblSalesNPTill.adjustment_comments , tblSalesNPTill.cust_cash , tblSalesNPTill.cust_bal , tblSalesNPTill.isCreditSale , tblSalesNPTill.isMixSale , tblSalesNPTill.Cash_amt , tblSalesNPTill.Card_amt , tblSalesNPTill.vat, tblSalesNPTill.credit_card_id, RIGHT('000' + tblDefShops.ShopMembershipCode, 3) + '-' + RIGHT('000000' + CONVERT(varchar(6), tblMemberInfo.member_no), 6) + '-' + RIGHT('0' + CONVERT(varchar(2), tblMemberInfo.card_duplicate_no), 2) +  tblMemberInfo.Member_Security_Code  , tblMemberInfo.shop_id  , tblSalesNPTill.invoice_Type , external_ref_id  "), " ,isnull(tblSalesNPTill.EmployeeRegNo,'') , isnull(tblSalesNPTill.EmployeeName,'')  , isnull(tblSalesNPTill.DepartmentName, '')  , isnull(tblSalesNPTill.DepartmentId, 0), IsMultiplePayments, CreditAmount, isnull(offlineTillSaleId,0), isnull(tblSalesNPTill.SaleReturningNo,0),tblSalesNPTill.DMNO,tblSalesNPTill.DNO,tblSalesNPTill.sale_ref_no , tblSalesNPTill.IsScanned, tblSalesNPTill.pos_code,mobilenumber,tblsalesNPTill.cust_address "), ") as tblSalesMaster"), " ORDER BY [Invoice #] desc"));
			DataTable dataTable = new DataTable("SaleSearchInfo");
			DALReports dALReports = new DALReports();
			return dALReports.GetDataTable(text);
		}
		catch (SqlException ex)
		{
			ProjectData.SetProjectError(ex);
			SqlException ex2 = ex;
			throw ex2;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			throw ex4;
		}
		finally
		{
		}
	}

	public static DataTable GetNonPaymentTillinvoices(int ShopID, [Optional][DefaultParameterValue("")] string POSCode, [Optional][DefaultParameterValue("")] string SaleID, [Optional][DateTimeConstant(0L)] DateTime FromDate, [Optional][DateTimeConstant(0L)] DateTime ToDate, bool isCanceled = false)
	{
		try
		{
			string text = "";
			if (!isCanceled)
			{
				text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("Select * from ( SELECT    tblSalesNPTill.sale_id AS [Invoice #], tblSalesNPTill.shop_id, tblMemberInfo.member_id AS [Customer ID], RIGHT('000' + tblDefShops.ShopMembershipCode, 3) + '-' + RIGHT('000000' + CONVERT(varchar(6), tblMemberInfo.member_no), 6) + '-' + CONVERT(varchar(2), tblDefMemberTypes.percentage_code) + '-' + RIGHT('0' + CONVERT(varchar(2), tblMemberInfo.card_duplicate_no), 2) AS [Customer Code], tblMemberInfo.member_name AS [Customer Name], tblDefShopEmployees.shop_employee_id AS [Sale Person ID], tblDefShopEmployees.field_Code AS [Sale Person Code], tblDefShopEmployees.field_name AS [Sale Person Name], tblSalesNPTill.sale_date AS [Sale Date], tblSalesNPTill.invoice_no AS [Invoice No], CONVERT(numeric(18, " + Conversions.ToString(global::Utility.Utility.gintAmountRound), " ), ROUND(tblSalesNPTill.GT_amount, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " )) AS [Gross Total], CONVERT(numeric(18, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " ), ROUND(tblSalesNPTill.Mark_Discount, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " )) AS [Marketing Discount Total], CONVERT(numeric(18, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " ), ROUND(tblSalesNPTill.adjustment_amount, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " )) AS [Adjustment Total], CONVERT(numeric(18, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " ), ROUND(tblSalesNPTill.NT_amount, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " )) AS [Net Total], tblSalesNPTill.adjustment_comments AS Comments, CONVERT(numeric(18, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " ), ROUND(tblSalesNPTill.cust_cash, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " )) AS [Customer Cash], CONVERT(numeric(18, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " ), ROUND(tblSalesNPTill.cust_bal, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " )) AS [Customer Balance], CONVERT(numeric(18, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " ), ROUND(tblSalesNPTill.isCreditSale, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " )) AS [Is Credit Sale], tblSalesNPTill.isMixSale AS [Is Mix Sale], CONVERT(numeric(18, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " ), ROUND(tblSalesNPTill.Cash_amt, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " )) AS [Cash Amount], CONVERT(numeric(18, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " ), ROUND(tblSalesNPTill.Card_amt, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " )) AS [Card Amount], CONVERT(numeric(18, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " ), ROUND(tblSalesNPTill.vat, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " )) AS VAT, tblSalesNPTill.credit_card_id AS [Credit Card ID], CONVERT(numeric(18, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " ), ROUND(SUM(tblSalesLineItemsNPTill.CustomerDiscount), "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " )) AS [Customer Discount], CONVERT(numeric(18, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " ), ROUND(SUM(tblSalesLineItemsNPTill.MarketingDiscount), "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " )) AS [Marketing Discount], CONVERT(numeric(18, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " ), ROUND(SUM(tblSalesLineItemsNPTill.Adjustment),  "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), ")) AS Adjustment, tblMemberInfo.Shop_ID as [Customer Shop ID], tblSalesNPTill.invoice_Type AS [Invoice Type], CONVERT(numeric(18, "), Conversions.ToString(global::Utility.Utility.gintQtyRound)), "), ROUND(SUM(tblSalesLineItemsNPTill.qty), "), Conversions.ToString(global::Utility.Utility.gintQtyRound)), ")) AS Qty , 'Delete' as [Delete], tblSalesNPTill.IsScanned, tblSalesNPTill.pos_code as [Pos Code]  "), " FROM         tblSalesNPTill LEFT OUTER JOIN tblDefShops INNER JOIN tblDefMemberTypes INNER JOIN tblMemberInfo ON tblDefMemberTypes.member_type_id = tblMemberInfo.member_type_id ON tblDefShops.shop_id = tblMemberInfo.shop_id ON tblSalesNPTill.member_id = tblMemberInfo.member_id AND tblSalesNPTill.memberShopID = tblMemberInfo.shop_id LEFT OUTER JOIN tblDefShopEmployees ON tblSalesNPTill.employee_id = tblDefShopEmployees.shop_employee_id LEFT OUTER JOIN "), " \t(SELECT     sale_id, shop_id, mem_discount_amount * qty AS CustomerDiscount, qty, product_adj_Discount AS Adjustment,  product_mkt_Discount * qty AS MarketingDiscount, pro_vat * qty AS VAT FROM tblSalesLineItemsNPTill AS tblSalesLineItemsNPTill_1 ) AS tblSalesLineItemsNPTill  "), " ON tblSalesNPTill.sale_id = tblSalesLineItemsNPTill.sale_id AND  tblSalesNPTill.shop_id = tblSalesLineItemsNPTill.shop_id LEFT OUTER JOIN tblDefCreditCards ON tblSalesNPTill.credit_card_id = tblDefCreditCards.credit_card_id "), " WHERE    sale_date between '"), Strings.Format(Conversions.ToDate(Conversions.ToString(FromDate.Date) + " 00:00:01"), "yyyy/MM/dd hh:mm:ss tt")), "' and  '"), Strings.Format(Conversions.ToDate(Conversions.ToString(ToDate.Date) + " 23:59:59"), "yyyy/MM/dd hh:mm:ss tt")), "'   "), Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(POSCode.Trim(), "", TextCompare: true) == 0, "", " and pos_code = '" + POSCode + "'")), Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(SaleID.Trim(), "", TextCompare: true) == 0, "", " and tblSalesNPTill.Sale_ID = '" + SaleID + "'")), " and isnull(tblSalesNPTill.IsScanned, 0) = 'False' and isnull(tblSalesNPTill.iscanceled, 0) = 'False' "), " Group BY tblSalesNPTill.sale_id, tblSalesNPTill.shop_id, tblMemberInfo.member_id, tblMemberInfo.member_no, tblMemberInfo.member_name, tblDefShopEmployees.shop_employee_id , tblDefShopEmployees.field_Code , tblDefShopEmployees.field_name , tblSalesNPTill.sale_date , tblSalesNPTill.invoice_no , tblSalesNPTill.GT_amount , tblSalesNPTill.Mark_Discount , tblSalesNPTill.adjustment_amount , tblSalesNPTill.NT_amount , tblSalesNPTill.adjustment_comments , tblSalesNPTill.cust_cash , tblSalesNPTill.cust_bal , tblSalesNPTill.isCreditSale , tblSalesNPTill.isMixSale , tblSalesNPTill.Cash_amt , tblSalesNPTill.Card_amt , tblSalesNPTill.vat, tblSalesNPTill.credit_card_id, RIGHT('000' + tblDefShops.ShopMembershipCode, 3) + '-' + RIGHT('000000' + CONVERT(varchar(6), tblMemberInfo.member_no), 6) + '-' + CONVERT(varchar(2), tblDefMemberTypes.percentage_code) + '-' + RIGHT('0' + CONVERT(varchar(2), tblMemberInfo.card_duplicate_no), 2), tblMemberInfo.shop_id  , tblSalesNPTill.invoice_Type, IsScanned, tblSalesNPTill.pos_code "), ") as tblSalesMaster"), " ORDER BY [Invoice #] desc"));
			}
			else if (isCanceled)
			{
				text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("Select * from ( SELECT    tblSalesNPTill.sale_id AS [Invoice #], tblSalesNPTill.shop_id, tblMemberInfo.member_id AS [Customer ID], RIGHT('000' + tblDefShops.ShopMembershipCode, 3) + '-' + RIGHT('000000' + CONVERT(varchar(6), tblMemberInfo.member_no), 6) + '-' + CONVERT(varchar(2), tblDefMemberTypes.percentage_code) + '-' + RIGHT('0' + CONVERT(varchar(2), tblMemberInfo.card_duplicate_no), 2) AS [Customer Code], tblMemberInfo.member_name AS [Customer Name], tblDefShopEmployees.shop_employee_id AS [Sale Person ID], tblDefShopEmployees.field_Code AS [Sale Person Code], tblDefShopEmployees.field_name AS [Sale Person Name], tblSalesNPTill.sale_date AS [Sale Date], tblSalesNPTill.invoice_no AS [Invoice No], CONVERT(numeric(18, " + Conversions.ToString(global::Utility.Utility.gintAmountRound), " ), ROUND(tblSalesNPTill.GT_amount, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " )) AS [Gross Total], CONVERT(numeric(18, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " ), ROUND(tblSalesNPTill.Mark_Discount, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " )) AS [Marketing Discount Total], CONVERT(numeric(18, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " ), ROUND(tblSalesNPTill.adjustment_amount, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " )) AS [Adjustment Total], CONVERT(numeric(18, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " ), ROUND(tblSalesNPTill.NT_amount, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " )) AS [Net Total], tblSalesNPTill.adjustment_comments AS Comments, CONVERT(numeric(18, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " ), ROUND(tblSalesNPTill.cust_cash, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " )) AS [Customer Cash], CONVERT(numeric(18, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " ), ROUND(tblSalesNPTill.cust_bal, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " )) AS [Customer Balance], CONVERT(numeric(18, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " ), ROUND(tblSalesNPTill.isCreditSale, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " )) AS [Is Credit Sale], tblSalesNPTill.isMixSale AS [Is Mix Sale], CONVERT(numeric(18, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " ), ROUND(tblSalesNPTill.Cash_amt, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " )) AS [Cash Amount], CONVERT(numeric(18, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " ), ROUND(tblSalesNPTill.Card_amt, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " )) AS [Card Amount], CONVERT(numeric(18, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " ), ROUND(tblSalesNPTill.vat, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " )) AS VAT, tblSalesNPTill.credit_card_id AS [Credit Card ID], CONVERT(numeric(18, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " ), ROUND(SUM(tblSalesLineItemsNPTill.CustomerDiscount), "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " )) AS [Customer Discount], CONVERT(numeric(18, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " ), ROUND(SUM(tblSalesLineItemsNPTill.MarketingDiscount), "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " )) AS [Marketing Discount], CONVERT(numeric(18, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " ), ROUND(SUM(tblSalesLineItemsNPTill.Adjustment),  "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), ")) AS Adjustment, tblMemberInfo.Shop_ID as [Customer Shop ID], tblSalesNPTill.invoice_Type AS [Invoice Type], CONVERT(numeric(18, "), Conversions.ToString(global::Utility.Utility.gintQtyRound)), "), ROUND(SUM(tblSalesLineItemsNPTill.qty), "), Conversions.ToString(global::Utility.Utility.gintQtyRound)), ")) AS Qty , 'Delete' as [Delete], tblSalesNPTill.IsScanned, tblSalesNPTill.pos_code as [Pos Code]  "), " FROM         tblSalesNPTill LEFT OUTER JOIN tblDefShops INNER JOIN tblDefMemberTypes INNER JOIN tblMemberInfo ON tblDefMemberTypes.member_type_id = tblMemberInfo.member_type_id ON tblDefShops.shop_id = tblMemberInfo.shop_id ON tblSalesNPTill.member_id = tblMemberInfo.member_id AND tblSalesNPTill.memberShopID = tblMemberInfo.shop_id LEFT OUTER JOIN tblDefShopEmployees ON tblSalesNPTill.employee_id = tblDefShopEmployees.shop_employee_id LEFT OUTER JOIN "), " \t(SELECT     sale_id, shop_id, mem_discount_amount * qty AS CustomerDiscount, qty, product_adj_Discount AS Adjustment,  product_mkt_Discount * qty AS MarketingDiscount, pro_vat * qty AS VAT FROM tblSalesLineItemsNPTill AS tblSalesLineItemsNPTill_1 ) AS tblSalesLineItemsNPTill  "), " ON tblSalesNPTill.sale_id = tblSalesLineItemsNPTill.sale_id AND  tblSalesNPTill.shop_id = tblSalesLineItemsNPTill.shop_id LEFT OUTER JOIN tblDefCreditCards ON tblSalesNPTill.credit_card_id = tblDefCreditCards.credit_card_id "), " WHERE    sale_date between '"), Strings.Format(Conversions.ToDate(Conversions.ToString(FromDate.Date) + " 00:00:01"), "yyyy/MM/dd hh:mm:ss tt")), "' and  '"), Strings.Format(Conversions.ToDate(Conversions.ToString(ToDate.Date) + " 23:59:59"), "yyyy/MM/dd hh:mm:ss tt")), "'   "), Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(POSCode.Trim(), "", TextCompare: true) == 0, "", " and pos_code = '" + POSCode + "'")), Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(SaleID.Trim(), "", TextCompare: true) == 0, "", " and tblSalesNPTill.Sale_ID = '" + SaleID + "'")), " and isnull(tblSalesNPTill.IsScanned, 0) = 'False' and isnull(tblSalesNPTill.iscanceled, 0) = 'True' "), " Group BY tblSalesNPTill.sale_id, tblSalesNPTill.shop_id, tblMemberInfo.member_id, tblMemberInfo.member_no, tblMemberInfo.member_name, tblDefShopEmployees.shop_employee_id , tblDefShopEmployees.field_Code , tblDefShopEmployees.field_name , tblSalesNPTill.sale_date , tblSalesNPTill.invoice_no , tblSalesNPTill.GT_amount , tblSalesNPTill.Mark_Discount , tblSalesNPTill.adjustment_amount , tblSalesNPTill.NT_amount , tblSalesNPTill.adjustment_comments , tblSalesNPTill.cust_cash , tblSalesNPTill.cust_bal , tblSalesNPTill.isCreditSale , tblSalesNPTill.isMixSale , tblSalesNPTill.Cash_amt , tblSalesNPTill.Card_amt , tblSalesNPTill.vat, tblSalesNPTill.credit_card_id, RIGHT('000' + tblDefShops.ShopMembershipCode, 3) + '-' + RIGHT('000000' + CONVERT(varchar(6), tblMemberInfo.member_no), 6) + '-' + CONVERT(varchar(2), tblDefMemberTypes.percentage_code) + '-' + RIGHT('0' + CONVERT(varchar(2), tblMemberInfo.card_duplicate_no), 2), tblMemberInfo.shop_id  , tblSalesNPTill.invoice_Type, IsScanned, tblSalesNPTill.pos_code "), ") as tblSalesMaster"), " ORDER BY [Invoice #] desc"));
			}
			DataTable dataTable = new DataTable("SaleSearchInfo");
			return new DALReports().GetDataTable(text.ToString());
		}
		catch (SqlException ex)
		{
			ProjectData.SetProjectError(ex);
			SqlException ex2 = ex;
			throw ex2;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			throw ex4;
		}
		finally
		{
			SqlDataAdapter sqlDataAdapter = null;
		}
	}

	public static void proPrintInvoiceNew(SaleAndReturn objSaleAndReturn, bool blnCanPrint, bool blnCanExport, bool PrintPreview = false)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction trans = sqlConnection.BeginTransaction();
		try
		{
			string commandText = "select * from dbo.sysobjects where id = object_id(N'[dbo].[spSalesInvoiceNew]') and OBJECTPROPERTY(id, N'IsProcedure') = 1";
			SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			if (!sqlDataReader.HasRows)
			{
				commandText = " CREATE PROCEDURE spSalesInvoiceNew\n";
				commandText += "(    \n";
				commandText += "    @Flag       INT,\n";
				commandText += "    @SalesIds   Varchar(1000),\n";
				commandText += "    @ShopIds    Varchar(1000)\n";
				commandText += " )   \n";
				commandText += " AS\n";
				commandText += "    IF @Flag = 0\n";
				commandText += "    SELECT     CONVERT(varchar, tblSalesNPTill.sale_id) AS sale_id, tblSalesNPTill.GT_amount, tblSalesNPTill.Mark_Discount, tblSalesNPTill.NT_amount, tblSalesNPTill.adjustment_amount,\n";
				commandText += "                      tblSalesNPTill.sale_date, tblDefProducts.item_name, tblDefProducts.Product_number AS Product_code, tblSalesLineItemsNPTill.Unit_price, tblSalesLineItemsNPTill.qty,\n";
				commandText += "                      tblSalesLineItemsNPTill.product_discount_amount * tblSalesLineItemsNPTill.qty AS product_discount_amount,\n";
				commandText += "                          (SELECT     SUM(tblSalesLineItemsNPTill.mem_discount_amount * tblSalesLineItemsNPTill.qty)\n";
				commandText += "                            From tblSales, tblSalesLineItemsNPTill\n";
				commandText += "                            WHERE      tblSalesNPTill.sale_id = tblSalesLineItemsNPTill.sale_id AND tblSalesNPTill.shop_id = tblSalesLineItemsNPTill.shop_id AND (tblSalesNPTill.sale_id = @SalesIds) AND\n";
				commandText += "                                                   (tblSalesNPTill.shop_id = @ShopIds)) AS mem_discount_amount, tblSalesNPTill.pos_code,\n";
				commandText += "                           tblDefShops.address AS Address, tblDefShops.phone1, RIGHT('000000' + CONVERT(varchar(6),\n";
				commandText += "                      tblMemberInfo.member_no), 6) + '-' + CONVERT(varchar(2), tblDefMemberTypes.percentage_code) + '-' + RIGHT('0' + CONVERT(varchar(2),\n";
				commandText += "                      tblMemberInfo.card_duplicate_no), 2) AS member_no, tblMemberInfo.member_name, tblMemberInfo.phone_Res , \n";
				commandText += "                          (SELECT     tblRCMSConfiguration.config_value\n";
				commandText += "                            From tblRCMSConfiguration\n";
				commandText += "                            WHERE      tblRCMSConfiguration.config_name = 'Invoice_Caption') AS Invoice_Caption,\n";
				commandText += "                          (SELECT     tblRCMSConfiguration.config_value\n";
				commandText += "                            From tblRCMSConfiguration\n";
				commandText += "                            WHERE      tblRCMSConfiguration.config_name = 'Invoice_Company_Name') AS Invoice_Company_Name,\n";
				commandText += "                          (SELECT     tblRCMSConfiguration.config_value\n";
				commandText += "                            From tblRCMSConfiguration\n";
				commandText += "                            WHERE      tblRCMSConfiguration.config_name = 'Invoice_Product_Name') AS Invoice_Product_Name,\n";
				commandText += "                          (SELECT     tblRCMSConfiguration.config_value\n";
				commandText += "                            From tblRCMSConfiguration\n";
				commandText += "                            WHERE      tblRCMSConfiguration.config_name = 'Assign Invoice No To All') AS Print_Inv_No,\n";
				commandText += "                          (SELECT     tblRCMSConfiguration.config_value\n";
				commandText += "                            From tblRCMSConfiguration\n";
				commandText += "                            WHERE      tblRCMSConfiguration.config_name = 'Invoice_Footer_1') AS Footer_1,\n";
				commandText += "                         (SELECT     tblRCMSConfiguration.config_value\n";
				commandText += "                            From tblRCMSConfiguration\n";
				commandText += "                            WHERE      tblRCMSConfiguration.config_name = 'Invoice_Footer_2') AS Footer_2,\n";
				commandText += "               (CASE WHEN (isnull(tblSalesNPTill.credit_card_id, 0)  = 0 and  isnull(tblSalesNPTill.isCreditSale, 0)   = 0) THEN 'Cash Sales' ELSE (CASE WHEN isnull(tblSalesNPTill.isCreditSale, 0)   = 0  THEN 'Credit Cards' ELSE 'Credit Sales' END) END) AS MOP, tblDefShops.STN_no, tblDefShops.NTN_no, tblDefShops.Print_STN, tblDefShops.print_NTN,\n";
				commandText += "                      tblDefShopEmployees.field_name AS SalePerson,  tblSalesNPTill.cust_cash, tblSalesNPTill.cust_bal, tblSalesNPTill.adjustment_comments As Comments, tblSalesNPTill.Cust_name, tblDefProducts.Technical_details as Technicaldetails ,tblSalesNPTill.vat ,tblDefCategory.field_name as Designer \n";
				commandText += "       FROM         tblDefShopEmployees RIGHT OUTER JOIN\n";
				commandText += "                      tblDefCombinitions INNER JOIN tblDefProducts INNER JOIN tblProductItem ON tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN\n";
				commandText += "                      tblSalesNPTill INNER JOIN\n";
				commandText += "                      tblSalesLineItemsNPTill AS tblSalesLineItemsNPTill ON tblSalesNPTill.sale_id = tblSalesLineItemsNPTill.sale_id AND\n";
				commandText += "                      tblSalesNPTill.shop_id = tblSalesLineItemsNPTill.shop_id ON tblProductItem.Product_Item_ID = tblSalesLineItemsNPTill.Product_Item_ID ON \n";
				commandText += "                      tblDefCombinitions.combinition_id = tblProductItem.Combinition_id INNER JOIN\n";
				commandText += "                      tblDefSizes ON tblDefSizes.size_id = tblProductItem.Size_ID INNER JOIN\n";
				commandText += "                      tblDefShops ON tblSalesNPTill.shop_id = tblDefShops.shop_id LEFT OUTER JOIN\n";
				commandText += "                      tblMemberInfo INNER JOIN tblDefMemberTypes ON tblMemberInfo.member_type_id = tblDefMemberTypes.member_type_id ON \n";
				commandText += "                      tblSalesNPTill.memberShopID = tblMemberInfo.shop_id AND tblSalesNPTill.member_id = tblMemberInfo.member_id ON tblDefShopEmployees.shop_employee_id = tblSalesNPTill.employee_id LEFT OUTER JOIN tblDefCategory ON tblDefCategory.category_id = tblDefProducts.category_id\n";
				commandText += "                   WHERE     (tblSalesNPTill.sale_id =@SalesIds) AND (tblDefShops.shop_id = @ShopIds)\n";
				commandText += "    ";
				commandText += "    ELSE IF @Flag = 1\n";
				commandText += "        SELECT     CONVERT(varchar, tblSalesNPTill.sale_id) AS sale_id, tblSalesNPTill.GT_amount, tblSalesNPTill.Mark_Discount, tblSalesNPTill.NT_amount, tblSalesNPTill.adjustment_amount,\n";
				commandText += "                      tblSalesNPTill.sale_date, tblDefProducts.item_name,";
				commandText += "                      tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code AS Product_code, tblSalesLineItemsNPTill.Unit_price,";
				commandText += "                      tblSalesLineItemsNPTill.qty, tblSalesLineItemsNPTill.product_discount_amount * tblSalesLineItemsNPTill.qty AS product_discount_amount,";
				commandText += "                          (SELECT     SUM(tblSalesLineItemsNPTill.mem_discount_amount * tblSalesLineItemsNPTill.qty)\n";
				commandText += "                            From tblSales, tblSalesLineItemsNPTill\n";
				commandText += "                            WHERE      tblSalesNPTill.sale_id = tblSalesLineItemsNPTill.sale_id AND tblSalesNPTill.shop_id = tblSalesLineItemsNPTill.shop_id AND (tblSalesNPTill.sale_id = @SalesIds) AND";
				commandText += "                                                   (tblSalesNPTill.shop_id = @ShopIds)) AS mem_discount_amount, tblSalesNPTill.pos_code,\n";
				commandText += "                           tblDefShops.address AS Address, tblDefShops.phone1, RIGHT('000000' + CONVERT(varchar(6),\n";
				commandText += "                      tblMemberInfo.member_no), 6) + '-' + CONVERT(varchar(2), tblDefMemberTypes.percentage_code) + '-' + RIGHT('0' + CONVERT(varchar(2),\n";
				commandText += "                      tblMemberInfo.card_duplicate_no), 2) AS member_no, tblMemberInfo.member_name, tblMemberInfo.phone_Res ,\n";
				commandText += "                          (SELECT     tblRCMSConfiguration.config_value\n";
				commandText += "                            From tblRCMSConfiguration\n";
				commandText += "                            WHERE      tblRCMSConfiguration.config_name = 'Invoice_Caption') AS Invoice_Caption,\n";
				commandText += "                          (SELECT     tblRCMSConfiguration.config_value\n";
				commandText += "                            From tblRCMSConfiguration\n";
				commandText += "                            WHERE      tblRCMSConfiguration.config_name = 'Invoice_Company_Name') AS Invoice_Company_Name,\n";
				commandText += "                          (SELECT     tblRCMSConfiguration.config_value\n";
				commandText += "                            From tblRCMSConfiguration\n";
				commandText += "                            WHERE      tblRCMSConfiguration.config_name = 'Invoice_Product_Name') AS Invoice_Product_Name,\n";
				commandText += "                          (SELECT     tblRCMSConfiguration.config_value\n";
				commandText += "                            From tblRCMSConfiguration\n";
				commandText += "                            WHERE      tblRCMSConfiguration.config_name = 'Assign Invoice No To All') AS Print_Inv_No,\n";
				commandText += "                          (SELECT     tblRCMSConfiguration.config_value\n";
				commandText += "                            From tblRCMSConfiguration";
				commandText += "                            WHERE      tblRCMSConfiguration.config_name = 'Invoice_Footer_1') AS Footer_1,";
				commandText += "                          (SELECT     tblRCMSConfiguration.config_value";
				commandText += "                            From tblRCMSConfiguration\n";
				commandText += "                            WHERE      tblRCMSConfiguration.config_name = 'Invoice_Footer_2') AS Footer_2,\n";
				commandText += "        (CASE WHEN (isnull(tblSalesNPTill.credit_card_id, 0)  = 0 and  isnull(tblSalesNPTill.isCreditSale, 0)   = 0) THEN 'Cash Sales' ELSE (CASE WHEN isnull(tblSalesNPTill.isCreditSale, 0)   = 0  THEN 'Credit Cards' ELSE 'Credit Sales' END) END) AS MOP, tblDefShops.STN_no, tblDefShops.NTN_no, tblDefShops.Print_STN, tblDefShops.print_NTN,";
				commandText += "                      tblDefShopEmployees.field_name AS SalePerson,  tblSalesNPTill.cust_cash, tblSalesNPTill.cust_bal, tblSalesNPTill.adjustment_comments As Comments, tblSalesNPTill.Cust_name , tblDefProducts.Technical_details as Technicaldetails ,tblSalesNPTill.vat  ,tblDefCategory.field_name as Designer";
				commandText += "            FROM         tblMemberInfo INNER JOIN\n";
				commandText += "                      tblDefMemberTypes ON tblMemberInfo.member_type_id = tblDefMemberTypes.member_type_id RIGHT OUTER JOIN";
				commandText += "                      tblSalesNPTill INNER JOIN";
				commandText += "                      tblSalesLineItemsNPTill AS tblSalesLineItemsNPTill ON tblSalesNPTill.sale_id = tblSalesLineItemsNPTill.sale_id AND ";
				commandText += "                      tblSalesNPTill.shop_id = tblSalesLineItemsNPTill.shop_id INNER JOIN\n";
				commandText += "                      tblProductItem INNER JOIN tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id ON ";
				commandText += "                      tblSalesLineItemsNPTill.Product_Item_ID = tblProductItem.Product_Item_ID INNER JOIN\n";
				commandText += "                      tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id INNER JOIN\n";
				commandText += "                      tblDefSizes ON tblDefSizes.size_id = tblProductItem.Size_ID INNER JOIN";
				commandText += "                      tblDefShops ON tblSalesNPTill.shop_id = tblDefShops.shop_id ON tblMemberInfo.shop_id = tblSalesNPTill.memberShopID AND \n";
				commandText += "                      tblMemberInfo.member_id = tblSalesNPTill.member_id LEFT OUTER JOIN";
				commandText += "                      tblDefShopEmployees ON tblSalesNPTill.employee_id = tblDefShopEmployees.shop_employee_id LEFT OUTER JOIN  tblDefCategory ON tblDefCategory.category_id = tblDefProducts.category_id  \n";
				commandText += "                    WHERE     (tblSalesNPTill.sale_id = @SalesIds) AND (tblDefShops.shop_id = @ShopIds)";
				string commandText2 = commandText;
				long RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText2, null, ref RecrodAffected);
			}
			PrintPreview = (Conversions.ToBoolean(Interaction.IIf(Information.IsDBNull(global::Utility.Utility.GetSystemConfigurationValue("EnablePrintPreviewInvoice")) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("EnablePrintPreviewInvoice"), "", TextCompare: true) == 0), 0, global::Utility.Utility.GetSystemConfigurationValue("EnablePrintPreviewInvoice"))) ? true : false);
			int num = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.UCase(global::Utility.Utility.GetSystemConfigurationValue("product_code_only")), "TRUE", TextCompare: true) != 0) ? 1 : 0);
			Hashtable hashtable = new Hashtable();
			hashtable.Add("ReportPath", "\\Sales Reports\\CrptPOSInvoice.rpt");
			hashtable.Add("@Flag", num);
			hashtable.Add("@SalesIds", objSaleAndReturn.SaleID);
			hashtable.Add("@ShopIds", objSaleAndReturn.Shop.ShopID);
			Hashtable hashtable2 = new Hashtable();
			if (PrintPreview)
			{
				hashtable2.Add("Print Option", null);
			}
			else
			{
				hashtable2.Add("Print Option", objSaleAndReturn.NoOfCopies);
			}
			hashtable.Add("PrintRights", blnCanPrint);
			hashtable.Add("ExportRights", blnCanExport);
			if (global::Utility.Utility.gObjMyAppHashTable.Contains(global::Utility.Utility.EnumHashTableKeyConstants.SetReportParametersList))
			{
				global::Utility.Utility.gObjMyAppHashTable.Remove(global::Utility.Utility.EnumHashTableKeyConstants.SetReportParametersList);
			}
			global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.SetReportParametersList, hashtable);
			global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.ReportViewOption, hashtable2);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public static DataTable GetSaleItems(int intShopID, int intSaleID, string PosConnectionString = "")
	{
		try
		{
			string empty = string.Empty;
			empty = " (CASE WHEN isnull(tblSalesLineItemsNPTill.Taged_Price, 0)  = 0  THEN tblSalesLineItemsNPTill.Unit_price else tblSalesLineItemsNPTill.Taged_Price end) ";
			string selectCommandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("SELECT   0 as [Sr#], tblSalesLineItemsNPTill.sale_line_item_id AS [Sale Line Item ID], tblSalesLineItemsNPTill.discount_ID AS [Discount ID], tblSalesLineItemsNPTill.employee_id as SalesPersonId, tblDefShopEmployees.field_code as SalesPersonCode, tblDefShopEmployees.field_name as SalesPersonName, tblSalesLineItemsNPTill.Product_Item_ID AS [Product Item ID], case when (tblSalesLineItemsNPTill.product_code is null OR tblSalesLineItemsNPTill.product_code = '') then  ", Interaction.IIf(Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("product_code_only")), "  tblDefProducts.Product_number ", " tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code ")), " else tblSalesLineItemsNPTill.product_code end AS [Product Code], tblDefProducts.item_name AS [Product Name],  "), " tblSalesLineItemsNPTill.product_batch_no [Batch No], (CASE WHEN isnull(tblSalesLineItemsNPTill.pro_weight, 0)   = 0  THEN 'Single' ELSE 'Pack' END) as Unit, isnull(tblSalesLineItemsNPTill.PackSize, 0) as Con_Factor, CONVERT(numeric(20,8),round( (CASE WHEN isnull(tblSalesLineItemsNPTill.pro_weight, 0)   = 0  THEN  "), empty), " ELSE  "), empty), "* tblSalesLineItemsNPTill.pro_weight END),8)) AS Rate, "), " tblSalesLineItemsNPTill.pro_vat  AS VAT,Case When isnull(tblSalesLineItemsNPTill.VAT_type , 0) = '0' or tblSalesLineItemsNPTill.VAT_type ='Percentage' then 'Percentage' else 'Value' end as VatType,tblDefProducts.Vat as VatRatio, "), " CONVERT(numeric(20,"), global::Utility.Utility.gintQtyRound), "),round((CASE WHEN isnull(tblSalesLineItemsNPTill.pro_weight, 0)   = 0  THEN tblSalesLineItemsNPTill.qty ELSE tblSalesLineItemsNPTill.qty/tblSalesLineItemsNPTill.pro_weight END),"), global::Utility.Utility.gintQtyRound), ")) AS Qty, "), " CASE WHEN isnull(tblSalesLineItemsNPTill.pro_weight, 0)   = 0  THEN tblSalesLineItemsNPTill.product_discount_amount ELSE tblSalesLineItemsNPTill.product_discount_amount*tblSalesLineItemsNPTill.pro_weight END AS [Unit Discount], "), " tblSalesLineItemsNPTill.qty * tblSalesLineItemsNPTill.product_discount_amount AS Discount, "), " (tblSalesLineItemsNPTill.qty * "), empty), ") - (tblSalesLineItemsNPTill.qty * tblSalesLineItemsNPTill.product_discount_amount) AS Total,  'Delete' as [Delete],  "), " tblSalesLineItemsNPTill.avg_cost AS AvgCost, tblDefProducts.line_item_id as [Line Item], isnull(tblSalesLineItemsNPTill.mem_discount_amount,0) as [Customer Disc] ,"), " isnull(tblSalesLineItemsNPTill.additional_tax_percent,0) AS Addtional_Vat_Percent, ISNULL(tblDefLineItems.IsLoyalityClubItem,0) IsLoyaltyClubItem "), " , ISNULL(tblDefLineItems.IsOneLoadLineItem, 0) AS IsOneLoadItem, VatFactor, PriceIncludeVat, DiscountFromTagPrice, VatOnRetailPrice, PriceForDiscount, PriceAfterDiscount, VatChargedPerUnit, 'False' as PrintStatus, VendorId "), " ,isnull(tblSalesLineItemsNPTill.Loyality_CashDiscount,0) as LoyaltyCashDiscount ,isnull(tblSalesLineItemsNPTill.Loyality_EarnedPoints,0) as LoyaltyPointPercentage,isnull(tblSalesLineItemsNPTill.DiscountCategory,'') as DiscountCategory "), " , ISNULL(tblSalesLineItemsNPTill.NestedItemId,0) as NestedItemId, isnull(BarcodeType,'') as BarcodeType "), " , isnull(RFIDProduct,0) as IsRFIDEnabled,isnull(tblDefProducts.HSCode,0) as [HSCode],isnull(tblDefProducts.tax_at_retail_price,0) as Tax_at_Retail_Price, isnull(tblDefProducts.NotForDiscount,0) as [NotForDiscount] "), " FROM         tblSalesLineItemsNPTill INNER JOIN tblProductItem ON tblSalesLineItemsNPTill.Product_Item_ID = tblProductItem.Product_Item_ID INNER JOIN tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id INNER JOIN tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN tblDefLineItems ON tblDefProducts.Line_Item_Id = tblDefLineItems.Line_Item_Id  LEFT OUTER JOIN tblDefShopEmployees ON tblSalesLineItemsNPTill.employee_id = tblDefShopEmployees.shop_employee_id "), " WHERE (tblSalesLineItemsNPTill.Sale_ID = '"), intSaleID), "') AND (tblSalesLineItemsNPTill.shop_ID = "), intShopID), ") "));
			SqlDataAdapter sqlDataAdapter = ((PosConnectionString.ToString().Trim().Length <= 0) ? new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR) : new SqlDataAdapter(selectCommandText, PosConnectionString));
			DataTable dataTable = new DataTable("SaleItems");
			sqlDataAdapter.Fill(dataTable);
			sqlDataAdapter.Dispose();
			return dataTable;
		}
		catch (SqlException ex)
		{
			ProjectData.SetProjectError(ex);
			SqlException ex2 = ex;
			throw ex2;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			throw ex4;
		}
		finally
		{
			SqlDataAdapter sqlDataAdapter = null;
		}
	}

	/// <summary>
	///  CR # 6980 this function will be calling from Sales to Get NPTill Items to load in edit mode
	///  </summary>
	/// <param name="intShopID"></param>
	/// <param name="intSaleID"></param>
	/// <param name="PriceIncludeVat"></param>
	/// <param name="TagedPrice"></param>
	/// <returns></returns>
	/// <remarks></remarks>
	public static DataTable GetNPTillItems(int intShopID, int intSaleID, bool PriceIncludeVat, bool TagedPrice)
	{
		try
		{
			string empty = string.Empty;
			empty = " (CASE WHEN isnull(tblSalesLineItemsNPTill.Taged_Price, 0)  = 0  THEN tblSalesLineItemsNPTill.Unit_price else tblSalesLineItemsNPTill.Taged_Price end) ";
			string selectCommandText = "SELECT   '' as [Sr#], tblSalesLineItemsNPTill.sale_line_item_id AS [Sale Line Item ID], tblSalesLineItemsNPTill.discount_ID AS [Discount ID], tblSalesLineItemsNPTill.employee_id as SalesPersonId, tblDefShopEmployees.field_code as SalesPersonCode, tblDefShopEmployees.field_name as SalesPersonName, tblSalesLineItemsNPTill.Product_Item_ID AS [Product Item ID], case when (tblSalesLineItemsNPTill.product_code is null OR tblSalesLineItemsNPTill.product_code = '') then  case when (tbldefLineItems.IsAssortmentEnabled = 0) then  tblDefProducts.Product_number else tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code end else tblSalesLineItemsNPTill.product_code end AS [Product Code],  case when (ISNULL(tblSalesLineItemsNPTill.NestedItemId,0) > 0 and len(nested.unit) > 0) then nested.unit else tblDefProducts.item_name end AS [Product Name],    tblSalesLineItemsNPTill.product_batch_no [Batch No], (CASE WHEN isnull(tblSalesLineItemsNPTill.pro_weight, 0)   = 0  THEN 'Single' ELSE 'Pack' END) as Unit, isnull(tblSalesLineItemsNPTill.PackSize, 0) as Con_Factor, CONVERT(numeric(20,8),round( (CASE WHEN isnull(tblSalesLineItemsNPTill.pro_weight, 0)   = 0  THEN  " + empty + " ELSE  " + empty + "* tblSalesLineItemsNPTill.pro_weight END),8)) AS Rate,0 As RRP,  tblSalesLineItemsNPTill.pro_vat  AS VAT,Case When isnull(tblSalesLineItemsNPTill.VAT_type , 0) = '0' or tblSalesLineItemsNPTill.VAT_type ='Percentage' then 'Percentage' else 'Value' end as VatType,tblDefProducts.Vat as VatRatio,  CONVERT(numeric(20," + Conversions.ToString(global::Utility.Utility.gintQtyRound) + "),round((CASE WHEN isnull(tblSalesLineItemsNPTill.pro_weight, 0)   = 0  THEN tblSalesLineItemsNPTill.qty ELSE tblSalesLineItemsNPTill.qty/tblSalesLineItemsNPTill.pro_weight END)," + Conversions.ToString(global::Utility.Utility.gintQtyRound) + ")) AS Qty,  CASE WHEN isnull(tblSalesLineItemsNPTill.pro_weight, 0)   = 0  THEN tblSalesLineItemsNPTill.product_discount_amount ELSE tblSalesLineItemsNPTill.product_discount_amount*tblSalesLineItemsNPTill.pro_weight END AS [Unit Discount],  tblSalesLineItemsNPTill.qty * tblSalesLineItemsNPTill.product_discount_amount AS Discount,  (tblSalesLineItemsNPTill.qty * " + empty + ") - (tblSalesLineItemsNPTill.qty * tblSalesLineItemsNPTill.product_discount_amount) AS Total,  'Delete' as [Delete],   tblSalesLineItemsNPTill.avg_cost AS AvgCost, tblDefProducts.line_item_id as [Line Item], isnull(tblSalesLineItemsNPTill.mem_discount_amount,0) as [Customer Disc] , isnull(tblSalesLineItemsNPTill.additional_tax_percent,0) AS Addtional_Vat_Percent, ISNULL(tblDefLineItems.IsLoyalityClubItem,0) IsLoyaltyClubItem  , ISNULL(tblDefLineItems.IsOneLoadLineItem, 0) AS IsOneLoadItem, VatFactor, PriceIncludeVat, DiscountFromTagPrice, VatOnRetailPrice, PriceForDiscount, PriceAfterDiscount, VatChargedPerUnit, 'False' as PrintStatus, VendorId  ,isnull(tblSalesLineItemsNPTill.Loyality_CashDiscount,0) as LoyaltyCashDiscount ,isnull(tblSalesLineItemsNPTill.Loyality_EarnedPoints,0) as LoyaltyPointPercentage,isnull(tblSalesLineItemsNPTill.DiscountCategory,'') as DiscountCategory  , ISNULL(tblSalesLineItemsNPTill.NestedItemId,0) as NestedItemId, isnull(BarcodeType,'') as BarcodeType  , Isnull(RFIDProduct,0) as IsRFIDEnabled,isnull(tblDefProducts.HSCode,0) as [HSCode],isnull(tblDefProducts.tax_at_retail_price,0) as Tax_at_Retail_Price, isnull(tblDefProducts.NotForDiscount,0) as [NotForDiscount]  FROM         tblSalesLineItemsNPTill INNER JOIN tblProductItem ON tblSalesLineItemsNPTill.Product_Item_ID = tblProductItem.Product_Item_ID INNER JOIN tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id INNER JOIN tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN tblDefLineItems ON tblDefProducts.Line_Item_Id = tblDefLineItems.Line_Item_Id  LEFT OUTER JOIN tblDefShopEmployees ON tblSalesLineItemsNPTill.employee_id = tblDefShopEmployees.shop_employee_id  left outer join tbldefProductAlternateBarcode nested on nested.product_item_id =  tblSalesLineItemsNPTill.Product_Item_ID and nested.AlternateBarcode_id = tblSalesLineItemsNPTill.NestedItemId  WHERE (tblSalesLineItemsNPTill.Sale_ID = '" + Conversions.ToString(intSaleID) + "') AND (tblSalesLineItemsNPTill.shop_ID = " + Conversions.ToString(intShopID) + ") ";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable("SaleItems");
			sqlDataAdapter.Fill(dataTable);
			sqlDataAdapter.Dispose();
			return dataTable;
		}
		catch (SqlException ex)
		{
			ProjectData.SetProjectError(ex);
			SqlException ex2 = ex;
			throw ex2;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			throw ex4;
		}
		finally
		{
			SqlDataAdapter sqlDataAdapter = null;
		}
	}

	public static DataTable GetNPTillItemsForScan(int intShopID, int intSaleID, bool PriceIncludeVat, bool IsShowTagPrice, string PosConnectionString = "")
	{
		try
		{
			string empty = string.Empty;
			empty = (((!Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("isEnablePriceIncludesVAT")) || IsShowTagPrice) && 0 == 0) ? " tblSalesLineItemsNPTill.Unit_price " : " (tblSalesLineItemsNPTill.Unit_price + isnull(tblSalesLineItemsNPTill.VatOnRetailPrice,0)) ");
			string selectCommandText = "SELECT   tblDefShopEmployees.field_code as SalesPersonCode,  case when (tblSalesLineItemsNPTill.product_code is null OR tblSalesLineItemsNPTill.product_code = '') then  case when (tbldefLineItems.IsAssortmentEnabled = 0) then  tblDefProducts.Product_number else tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code end else tblSalesLineItemsNPTill.product_code end AS [Product Code],  (CASE WHEN isnull(tblSalesLineItemsNPTill.pro_weight, 0)   = 0  THEN 'Single' ELSE 'Pack' END) as Unit, isnull(tblSalesLineItemsNPTill.PackSize, 0) as Con_Factor, CONVERT(numeric(20,8),round( (CASE WHEN isnull(tblSalesLineItemsNPTill.pro_weight, 0)   = 0  THEN  " + empty + " ELSE  " + empty + "* tblSalesLineItemsNPTill.pro_weight END),8)) AS Rate,  CONVERT(numeric(20," + Conversions.ToString(global::Utility.Utility.gintQtyRound) + "),round((CASE WHEN isnull(tblSalesLineItemsNPTill.pro_weight, 0)   = 0  THEN tblSalesLineItemsNPTill.qty ELSE tblSalesLineItemsNPTill.qty/tblSalesLineItemsNPTill.pro_weight END)," + Conversions.ToString(global::Utility.Utility.gintQtyRound) + ")) AS Qty,   ISNULL(tblDefLineItems.IsOneLoadLineItem, 0) AS IsOneLoadItem, tblSalesLineItemsNPTill.avg_cost as AvgCost  FROM         tblSalesLineItemsNPTill INNER JOIN tblProductItem ON tblSalesLineItemsNPTill.Product_Item_ID = tblProductItem.Product_Item_ID INNER JOIN tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id INNER JOIN tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN tblDefLineItems ON tblDefProducts.Line_Item_Id = tblDefLineItems.Line_Item_Id  LEFT OUTER JOIN tblDefShopEmployees ON tblSalesLineItemsNPTill.employee_id = tblDefShopEmployees.shop_employee_id  WHERE (tblSalesLineItemsNPTill.Sale_ID = '" + Conversions.ToString(intSaleID) + "') AND (tblSalesLineItemsNPTill.shop_ID = " + Conversions.ToString(intShopID) + ") ";
			SqlDataAdapter sqlDataAdapter = ((PosConnectionString.ToString().Trim().Length <= 0) ? new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR) : new SqlDataAdapter(selectCommandText, PosConnectionString));
			DataTable dataTable = new DataTable("SaleItems");
			sqlDataAdapter.Fill(dataTable);
			sqlDataAdapter.Dispose();
			return dataTable;
		}
		catch (SqlException ex)
		{
			ProjectData.SetProjectError(ex);
			SqlException ex2 = ex;
			throw ex2;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			throw ex4;
		}
		finally
		{
			SqlDataAdapter sqlDataAdapter = null;
		}
	}

	public static string funGetPicPath(int strProductId = 0)
	{
		try
		{
			if (strProductId > 0)
			{
				string text = "SELECT     tblDefProducts.Product_Thumbnail  FROM         tblProductItem INNER JOIN  tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id";
				text = text + " WHERE  (tblDefProducts.status = 1)  AND (tblProductItem.Product_Item_ID ='" + Conversions.ToString(strProductId) + "'   ) ";
				string text2 = Conversions.ToString(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, text, null));
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text2, "0", TextCompare: true) == 0)
				{
					return "";
				}
				return "\\images\\products\\" + text2;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		string result = default(string);
		return result;
	}

	private DateTime GetSaleInvoiceDateTime(SaleAndReturn objSR)
	{
		try
		{
			string commandText = "Select tblSalesNPTill.Sale_date AS [Sale Date]  FROM tblSalesNPTill  WHERE tblSalesNPTill.Sale_id = " + Conversions.ToString(objSR.SaleID) + " AND tblSalesNPTill.shop_id = " + Conversions.ToString(objSR.Shop.ShopID);
			return Conversions.ToDate(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public static bool DeleteSearched(List<SaleAndReturn> objCollectionSaleAndReturn, global::Utility.Utility.EnumActions MyAction)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "";
			foreach (SaleAndReturn item in objCollectionSaleAndReturn)
			{
				if (MyAction == global::Utility.Utility.EnumActions.Delete)
				{
					text = "delete from tblSalesLineItemsNPTill  where Shop_id ='" + Conversions.ToString(item.Shop.ShopID) + "' and sale_id ='" + Conversions.ToString(item.SaleID) + "'";
					long RecrodAffected = 0L;
					Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected));
					RecrodAffected = 0L;
					item.ActivityLog.SQLType = "DELETE";
					item.ActivityLog.TableName = "tblSalesLineItemsNPTill";
					item.ActivityLog.SQL = text;
					UtilityDAL.BuildSQLLog(item.ActivityLog, sqlTransaction);
				}
				if (MyAction == global::Utility.Utility.EnumActions.Delete)
				{
					text = "delete from tblSalesNPTill  where Shop_id ='" + Conversions.ToString(item.Shop.ShopID) + "' and sale_id ='" + Conversions.ToString(item.SaleID) + "'";
					long RecrodAffected2 = 0L;
					Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected2));
					RecrodAffected2 = 0L;
				}
			}
			sqlTransaction.Commit();
			bool result = default(bool);
			return result;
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

	public static DataTable Maxinvoice(int ShopID, string POSCode = "", string SaleID = "")
	{
		try
		{
			string text = "";
			text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("Select top(1) * from ( SELECT    tblSalesNPTill.sale_id AS [Invoice #], tblSalesNPTill.shop_id, tblMemberInfo.member_id AS [Customer ID], RIGHT('000' + tblDefShops.ShopMembershipCode, 3) + '-' + RIGHT('000000' + CONVERT(varchar(6), tblMemberInfo.member_no), 6) + '-' + CONVERT(varchar(2), tblDefMemberTypes.percentage_code) + '-' + RIGHT('0' + CONVERT(varchar(2), tblMemberInfo.card_duplicate_no), 2) AS [Customer Code], tblMemberInfo.member_name AS [Customer Name], tblDefShopEmployees.shop_employee_id AS [Sale Person ID], tblDefShopEmployees.field_Code AS [Sale Person Code], tblDefShopEmployees.field_name AS [Sale Person Name], tblSalesNPTill.sale_date AS [Sale Date], tblSalesNPTill.invoice_no AS [Invoice No], CONVERT(numeric(18, " + Conversions.ToString(global::Utility.Utility.gintAmountRound), " ), ROUND(tblSalesNPTill.GT_amount, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " )) AS [Gross Total], CONVERT(numeric(18, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " ), ROUND(tblSalesNPTill.Mark_Discount, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " )) AS [Marketing Discount Total], CONVERT(numeric(18, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " ), ROUND(tblSalesNPTill.adjustment_amount, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " )) AS [Adjustment Total], CONVERT(numeric(18, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " ), ROUND(tblSalesNPTill.NT_amount, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " )) AS [Net Total], tblSalesNPTill.adjustment_comments AS Comments, CONVERT(numeric(18, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " ), ROUND(tblSalesNPTill.cust_cash, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " )) AS [Customer Cash], CONVERT(numeric(18, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " ), ROUND(tblSalesNPTill.cust_bal, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " )) AS [Customer Balance], CONVERT(numeric(18, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " ), ROUND(tblSalesNPTill.isCreditSale, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " )) AS [Is Credit Sale], tblSalesNPTill.isMixSale AS [Is Mix Sale], CONVERT(numeric(18, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " ), ROUND(tblSalesNPTill.Cash_amt, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " )) AS [Cash Amount], CONVERT(numeric(18, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " ), ROUND(tblSalesNPTill.Card_amt, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " )) AS [Card Amount], CONVERT(numeric(18, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " ), ROUND(tblSalesNPTill.vat, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " )) AS VAT, tblSalesNPTill.credit_card_id AS [Credit Card ID], CONVERT(numeric(18, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " ), ROUND(SUM(tblSalesLineItemsNPTill.CustomerDiscount), "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " )) AS [Customer Discount], CONVERT(numeric(18, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " ), ROUND(SUM(tblSalesLineItemsNPTill.MarketingDiscount), "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " )) AS [Marketing Discount], CONVERT(numeric(18, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " ), ROUND(SUM(tblSalesLineItemsNPTill.Adjustment),  "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), ")) AS Adjustment, tblMemberInfo.Shop_ID as [Customer Shop ID], tblSalesNPTill.invoice_Type AS [Invoice Type], CONVERT(numeric(18, "), Conversions.ToString(global::Utility.Utility.gintQtyRound)), "), ROUND(SUM(tblSalesLineItemsNPTill.qty), "), Conversions.ToString(global::Utility.Utility.gintQtyRound)), ")) AS Qty , 'Delete' as [Delete], tblSalesNPTill.IsScanned, tblSalesNPTill.pos_code as Pos_Code  "), " FROM         tblSalesNPTill LEFT OUTER JOIN tblDefShops INNER JOIN tblDefMemberTypes INNER JOIN tblMemberInfo ON tblDefMemberTypes.member_type_id = tblMemberInfo.member_type_id ON tblDefShops.shop_id = tblMemberInfo.shop_id ON tblSalesNPTill.member_id = tblMemberInfo.member_id AND tblSalesNPTill.memberShopID = tblMemberInfo.shop_id LEFT OUTER JOIN tblDefShopEmployees ON tblSalesNPTill.employee_id = tblDefShopEmployees.shop_employee_id LEFT OUTER JOIN "), " \t(SELECT     sale_id, shop_id, mem_discount_amount * qty AS CustomerDiscount, qty, product_adj_Discount AS Adjustment,  product_mkt_Discount * qty AS MarketingDiscount, pro_vat * qty AS VAT FROM tblSalesLineItemsNPTill AS tblSalesLineItemsNPTill_1 WHERE      (shop_id = '"), Conversions.ToString(ShopID)), "')) AS tblSalesLineItemsNPTill  "), " ON tblSalesNPTill.sale_id = tblSalesLineItemsNPTill.sale_id AND  tblSalesNPTill.shop_id = tblSalesLineItemsNPTill.shop_id LEFT OUTER JOIN tblDefCreditCards ON tblSalesNPTill.credit_card_id = tblDefCreditCards.credit_card_id "), " WHERE  "), Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(POSCode.Trim(), "", TextCompare: true) == 0, "", " pos_code = '" + POSCode + "'")), Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(SaleID.Trim(), "", TextCompare: true) == 0, "", " and tblSalesNPTill.Sale_ID = '" + SaleID + "'")), " Group BY tblSalesNPTill.sale_id, tblSalesNPTill.shop_id, tblMemberInfo.member_id, tblMemberInfo.member_no, tblMemberInfo.member_name, tblDefShopEmployees.shop_employee_id , tblDefShopEmployees.field_Code , tblDefShopEmployees.field_name , tblSalesNPTill.sale_date , tblSalesNPTill.invoice_no , tblSalesNPTill.GT_amount , tblSalesNPTill.Mark_Discount , tblSalesNPTill.adjustment_amount , tblSalesNPTill.NT_amount , tblSalesNPTill.adjustment_comments , tblSalesNPTill.cust_cash , tblSalesNPTill.cust_bal , tblSalesNPTill.isCreditSale , tblSalesNPTill.isMixSale , tblSalesNPTill.Cash_amt , tblSalesNPTill.Card_amt , tblSalesNPTill.vat, tblSalesNPTill.credit_card_id, RIGHT('000' + tblDefShops.ShopMembershipCode, 3) + '-' + RIGHT('000000' + CONVERT(varchar(6), tblMemberInfo.member_no), 6) + '-' + CONVERT(varchar(2), tblDefMemberTypes.percentage_code) + '-' + RIGHT('0' + CONVERT(varchar(2), tblMemberInfo.card_duplicate_no), 2), tblMemberInfo.shop_id  , tblSalesNPTill.invoice_Type, IsScanned, tblSalesNPTill.pos_code "), ") as tblSalesMaster"), " ORDER BY [Invoice #] desc"));
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(text, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable("SaleSearchInfo");
			sqlDataAdapter.Fill(dataTable);
			return dataTable;
		}
		catch (SqlException ex)
		{
			ProjectData.SetProjectError(ex);
			SqlException ex2 = ex;
			throw ex2;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			throw ex4;
		}
		finally
		{
			SqlDataAdapter sqlDataAdapter = null;
		}
	}

	/// <summary>
	///  CR # 6980
	///  this function will be calling from Sales to load last NPTill Invoice
	///  </summary>
	/// <param name="ShopID"></param>
	/// <param name="POSCode"></param>
	/// <param name="SaleID"></param>
	/// <param name="FromDate"></param>
	/// <param name="ToDate"></param>
	/// <param name="ProductId"></param>
	/// <returns></returns>
	/// <remarks></remarks>
	public static DataTable MaxNPTill(int ShopID, [Optional][DefaultParameterValue("")] string POSCode, [Optional][DefaultParameterValue("")] string SaleID, [Optional][DateTimeConstant(0L)] DateTime FromDate, [Optional][DateTimeConstant(0L)] DateTime ToDate, string ProductId = "")
	{
		try
		{
			string text = "";
			text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("Select top(1) * from ( SELECT    tblSalesNPTill.sale_id AS [Invoice #], tblSalesNPTill.shop_id, tblMemberInfo.member_id AS [Customer ID], RIGHT('000' + tblDefShops.ShopMembershipCode, 3) + '-' + RIGHT('000000' + CONVERT(varchar(6), tblMemberInfo.member_no), 6) + '-' + RIGHT('0' + CONVERT(varchar(2), tblMemberInfo.card_duplicate_no), 2) + tblMemberInfo.Member_Security_Code AS [Customer Code], ISNULL(tblMemberInfo.member_name, tblSalesNPTill.cust_name) AS [Customer Name], tblDefShopEmployees.shop_employee_id AS [Sale Person ID], tblDefShopEmployees.field_Code AS [Sale Person Code], tblDefShopEmployees.field_name AS [Sale Person Name], tblSalesNPTill.sale_date AS [Sale Date], tblSalesNPTill.invoice_no AS [Invoice No], CONVERT(numeric(20, " + Conversions.ToString(global::Utility.Utility.gintAmountRound), " ), ROUND(tblSalesNPTill.GT_amount, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " )) AS [Gross Total], CONVERT(numeric(20, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " ), ROUND(tblSalesNPTill.Mark_Discount, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " )) AS [Marketing Discount Total], CONVERT(numeric(20, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " ), ROUND(tblSalesNPTill.adjustment_amount, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " )) AS [Adjustment Total], CONVERT(numeric(20, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " ), ROUND(tblSalesNPTill.NT_amount, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " )) AS [Net Total], tblSalesNPTill.adjustment_comments AS Comments, CONVERT(numeric(20, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " ), ROUND(tblSalesNPTill.cust_cash, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " )) AS [Customer Cash], CONVERT(numeric(20, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " ), ROUND(tblSalesNPTill.cust_bal, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " )) AS [Customer Balance], CONVERT(numeric(20, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " ), ROUND(tblSalesNPTill.isCreditSale, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " )) AS [Is Credit Sale], tblSalesNPTill.isMixSale AS [Is Mix Sale], CONVERT(numeric(20, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " ), ROUND(tblSalesNPTill.Cash_amt, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " )) AS [Cash Amount], CONVERT(numeric(20, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " ), ROUND(tblSalesNPTill.Card_amt, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " )) AS [Card Amount], CONVERT(numeric(20, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " ), ROUND(tblSalesNPTill.vat, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " )) AS VAT, tblSalesNPTill.credit_card_id AS [Credit Card ID], CONVERT(numeric(20, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " ), ROUND(SUM(tblSalesLineItemsNPTill.CustomerDiscount), "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " )) AS [Customer Discount], CONVERT(numeric(20, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " ), ROUND(SUM(tblSalesLineItemsNPTill.MarketingDiscount), "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " )) AS [Marketing Discount], CONVERT(numeric(20, "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), " ), ROUND(SUM(tblSalesLineItemsNPTill.Adjustment),  "), Conversions.ToString(global::Utility.Utility.gintAmountRound)), ")) AS Adjustment, tblMemberInfo.Shop_ID as [Customer Shop ID], tblSalesNPTill.invoice_Type AS [Invoice Type], CONVERT(numeric(20, "), Conversions.ToString(global::Utility.Utility.gintQtyRound)), "), ROUND(SUM(tblSalesLineItemsNPTill.qty), "), Conversions.ToString(global::Utility.Utility.gintQtyRound)), ")) AS Qty  ,"), " 'Cancel' as [Cancel],'Delete' as [Delete], tblSalesNPTill.IsScanned, tblSalesNPTill.pos_code as [Pos Code]  , external_ref_id  as [External RefID] "), " ,isnull(tblSalesNPTill.EmployeeRegNo,'') as EmployeeRegNo, isnull(tblSalesNPTill.EmployeeName,'') as EmployeeName , isnull(tblSalesNPTill.DepartmentName, '') as DepartmentName , isnull(tblSalesNPTill.DepartmentId, 0) as  DepartmentId, IsMultiplePayments, CreditAmount,isnull(offlineTillSaleId,0) as OfflineTillSaleId , isnull(tblSalesNPTill.SaleReturningNo,0) as SaleReturningNo ,DMNO,DNO,tblSalesNPTill.sale_ref_no,mobilenumber,tblSalesNPTill.cust_address "), " FROM         tblSalesNPTill LEFT OUTER JOIN tblDefShops INNER JOIN tblDefMemberTypes INNER JOIN tblMemberInfo ON tblDefMemberTypes.member_type_id = tblMemberInfo.member_type_id ON tblDefShops.shop_id = tblMemberInfo.shop_id ON tblSalesNPTill.member_id = tblMemberInfo.member_id AND tblSalesNPTill.memberShopID = tblMemberInfo.shop_id LEFT OUTER JOIN tblDefShopEmployees ON tblSalesNPTill.employee_id = tblDefShopEmployees.shop_employee_id LEFT OUTER JOIN "), " \t(SELECT     sale_id, shop_id, mem_discount_amount * qty AS CustomerDiscount, qty, product_adj_Discount AS Adjustment,  product_mkt_Discount * qty AS MarketingDiscount, pro_vat * qty AS VAT FROM tblSalesLineItemsNPTill AS tblSalesLineItems_1 WHERE      (shop_id = '"), Conversions.ToString(ShopID)), "')) AS tblSalesLineItemsNPTill  "), " ON tblSalesNPTill.sale_id = tblSalesLineItemsNPTill.sale_id AND  tblSalesNPTill.shop_id = tblSalesLineItemsNPTill.shop_id LEFT OUTER JOIN tblDefCreditCards ON tblSalesNPTill.credit_card_id = tblDefCreditCards.credit_card_id "), " WHERE     (tblSalesNPTill.shop_id = '"), Conversions.ToString(ShopID)), "')   "), Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(POSCode.Trim(), "", TextCompare: true) == 0, "", " and pos_code = '" + POSCode + "'")), Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(SaleID.Trim(), "", TextCompare: true) == 0, "", " and tblSalesNPTill.Sale_ID = '" + SaleID + "'")), Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ProductId.Trim(), "", TextCompare: true) == 0, "", " and tblSalesNPTill.Sale_ID in (select sale_id from tblSalesLineItems where product_item_id=" + ProductId + " and shop_id=" + Conversions.ToString(ShopID) + ")")), " and isnull(BuildFromSales,0) = 1 "), " Group BY tblSalesNPTill.sale_id, tblSalesNPTill.shop_id, tblMemberInfo.member_id, tblMemberInfo.member_no,ISNULL(tblMemberInfo.member_name, tblSalesNPTill.cust_name) , tblDefShopEmployees.shop_employee_id , tblDefShopEmployees.field_Code , tblDefShopEmployees.field_name , tblSalesNPTill.sale_date , tblSalesNPTill.invoice_no , tblSalesNPTill.GT_amount , tblSalesNPTill.Mark_Discount , tblSalesNPTill.adjustment_amount , tblSalesNPTill.NT_amount , tblSalesNPTill.adjustment_comments , tblSalesNPTill.cust_cash , tblSalesNPTill.cust_bal , tblSalesNPTill.isCreditSale , tblSalesNPTill.isMixSale , tblSalesNPTill.Cash_amt , tblSalesNPTill.Card_amt , tblSalesNPTill.vat, tblSalesNPTill.credit_card_id, RIGHT('000' + tblDefShops.ShopMembershipCode, 3) + '-' + RIGHT('000000' + CONVERT(varchar(6), tblMemberInfo.member_no), 6) + '-' + RIGHT('0' + CONVERT(varchar(2), tblMemberInfo.card_duplicate_no), 2) + tblMemberInfo.Member_Security_Code, tblMemberInfo.shop_id  , tblSalesNPTill.invoice_Type , external_ref_id  "), " ,isnull(tblSalesNPTill.EmployeeRegNo,'') , isnull(tblSalesNPTill.EmployeeName,'')  , isnull(tblSalesNPTill.DepartmentName, '')  , isnull(tblSalesNPTill.DepartmentId, 0), IsMultiplePayments, CreditAmount, isnull(offlineTillSaleId,0) ,isnull(tblSalesNPTill.SaleReturningNo,0),tblSalesNPTill.DMNO,tblSalesNPTill.DNO,tblSalesNPTill.sale_ref_no , tblSalesNPTill.IsScanned , tblSalesNPTill.pos_code,mobilenumber,tblSalesNPTill.cust_Address "), ") as tblSalesMaster"), " ORDER BY [Invoice #] desc"));
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(text, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable("SaleSearchInfo");
			sqlDataAdapter.Fill(dataTable);
			return dataTable;
		}
		catch (SqlException ex)
		{
			ProjectData.SetProjectError(ex);
			SqlException ex2 = ex;
			throw ex2;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			throw ex4;
		}
		finally
		{
			SqlDataAdapter sqlDataAdapter = null;
		}
	}

	public void GenerateSSInvoice(int intShopId, int intSaleIdForInvoiceNo, bool blnCanPrint, bool blnCanExport)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		checked
		{
			try
			{
				string[] array = new string[10];
				int[] array2 = new int[10];
				DataTable dataTable = new DataTable();
				int num = 0;
				int num2;
				int num3;
				do
				{
					array[num] = "";
					array2[num] = 0;
					num++;
					num2 = num;
					num3 = 8;
				}
				while (num2 <= num3);
				string text = "SELECT DISTINCT tblDefSizes.field_code  FROM         tblSalesLineItemsNPTill INNER JOIN                       tblProductItem ON tblSalesLineItemsNPTill.Product_Item_Id = tblProductItem.Product_Item_ID INNER JOIN";
				text = text + "    tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id  WHERE     (tblSalesLineItemsNPTill.sale_id = " + Conversions.ToString(Conversion.Val(intSaleIdForInvoiceNo)) + " ) and (tblSalesLineItemsNPTill.shop_id = " + Conversions.ToString(intShopId) + " )  ORDER BY tblDefSizes.field_code";
				SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(text, SQLHelper.CON_STR);
				sqlDataAdapter.Fill(dataTable);
				if (dataTable.Rows.Count > 0)
				{
					if (dataTable.Rows.Count > 9)
					{
						return;
					}
					int num4 = dataTable.Rows.Count - 1;
					num = 0;
					while (true)
					{
						int num5 = num;
						num3 = num4;
						if (num5 > num3)
						{
							break;
						}
						array[num] = Conversions.ToString(dataTable.Rows[num][0]);
						num++;
					}
				}
				DataTable dataTable2 = new DataTable();
				text = "select * from dbo.sysobjects where id = object_id(N'[dbo].[tblTempInvoice]') and OBJECTPROPERTY(id, N'IsUserTable') = 1 ";
				sqlDataAdapter = new SqlDataAdapter(text, SQLHelper.CON_STR);
				sqlDataAdapter.Fill(dataTable2);
				if (dataTable2.Rows.Count == 0)
				{
					text = "    CREATE TABLE [dbo].[tblTempInvoice] (";
					text += "    [Invoice_Number] [decimal](18, 0) NULL ,";
					text += "    [Invoice_date] [datetime] NULL ,";
					text += "     [Party_Code] [nvarchar] (50) NULL ,";
					text += "    [Party_Name] [nvarchar] (50) NULL ,";
					text += "     [Party_address] [nvarchar] (50) NULL ,";
					text += "    [Other_Code] [nvarchar] (50) NULL ,";
					text += "     [Article] [nvarchar] (50) NULL ,";
					text += "     [Color_Name] [nvarchar] (50) NULL ,";
					text += "     [s1_Name] [nvarchar] (50) NULL ,";
					text += "     [S1] [numeric](12, 4) NULL ,";
					text += "     [S2_Name] [nvarchar] (50) NULL ,";
					text += "     [S2] [numeric](12, 4) NULL ,";
					text += "     [S3_Name] [nvarchar] (50) NULL ,";
					text += "     [S3] [numeric](12, 4) NULL ,";
					text += "     [S4_Name] [nvarchar] (50) ,";
					text += "     [S4] [numeric](12, 4) NULL ,";
					text += "     [S5_Name] [nvarchar] (50) NULL ,";
					text += "     [S5] [numeric](12, 4) NULL ,";
					text += "     [S6_Name] [nvarchar] (50) NULL ,";
					text += "     [S6] [numeric](12, 4) NULL ,";
					text += "      [S7_Name] [nvarchar] (50) NULL ,";
					text += "     [S7] [numeric](12, 4) NULL ,";
					text += "     [S8_Name] [nvarchar] (50) NULL ,";
					text += "      [S8] [numeric](12, 4) NULL ,";
					text += "      [S9_Name] [nvarchar] (50) NULL ,";
					text += "     [S9] [numeric](12, 4) NULL ,";
					text += "     [QtyTotal] [numeric](12, 4) NULL ,";
					text += "    [Rate] [numeric](18, 2) NULL ,";
					text += "    [Price] [numeric](18, 2) NULL ,";
					text += "    [Discount_Amount] [numeric](18, 3) NULL ,";
					text += "    [Discount] [numeric](18, 3) NULL ,";
					text += "     [Prod_Discount_Amount] [numeric](18, 3) NULL ,";
					text += "    [Mrk_Discount_Amount] [numeric](18, 3) NULL ,";
					text += "     [Adj_Discount_Amount] [numeric](18, 3) NULL ,";
					text += "    [SaleTax] [numeric](18, 3) NULL ,";
					text += "    [Company] [nvarchar] (50) NULL ,";
					text += "    [Company_address] [nvarchar] (250) NULL ,";
					text += "     [Invoice_caption] [nvarchar] (50) NULL ,";
					text += "     [Commnet] [nvarchar] (250) NULL ,";
					text += "    ) ON [PRIMARY]";
					Convert.ToInt16(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, text, null)));
				}
				else
				{
					text = "DELETE FROM tblTempInvoice";
					string commandText = text;
					long RecrodAffected = 0L;
					Convert.ToInt16(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected));
				}
				text = " SELECT     CONVERT(varchar, tblSalesNPTill.sale_id) AS ID, tblSalesNPTill.sale_date AS SalesDate, tblDefProducts.Other_Code, ";
				text += "                       '[  ' + tblDefProducts.Product_number + '  ] ' + tblDefProducts.item_name AS Product,tblDefProducts.Product_number as Code , tblDefSizes.field_code AS Sizes,";
				text += "                       tblDefCombinitions.field_name AS Color, tblSalesLineItemsNPTill.Unit_price AS Price, tblSalesLineItemsNPTill.avg_Cost AS Rate,";
				text += "                        tblSalesLineItemsNPTill.qty AS Qty, tblSalesLineItemsNPTill.product_discount_amount * tblSalesLineItemsNPTill.qty AS product_discount_amount,";
				text += "                        tblSalesLineItemsNPTill.mem_discount_amount * tblSalesLineItemsNPTill.qty AS MemberDist,";
				text += "                        tblSalesLineItemsNPTill.product_adj_Discount  AS Adjdst,";
				text += "                        tblSalesLineItemsNPTill.product_mkt_Discount  AS mrkDist, RIGHT('000000' + CONVERT(varchar(6), tblMemberInfo.member_no), 6)";
				text += "                        + '-' + CONVERT(varchar(2), tblDefMemberTypes.percentage_code) + '-' + RIGHT('0' + CONVERT(varchar(2), tblMemberInfo.card_duplicate_no), 2)";
				text += "                        AS CustomerNo, tblMemberInfo.member_name AS Customer, tblMemberInfo.Cust_Address AS CustAddress, ";
				text += "                        tblDefShopEmployees.field_name AS SalePerson, (CASE WHEN (isnull(tblSalesNPTill.credit_card_id, 0)  = 0 and  isnull(tblSalesNPTill.isCreditSale, 0)   = 0) THEN 'Cash Sales' ELSE (CASE WHEN isnull(tblSalesNPTill.isCreditSale, 0)   = 0  THEN 'Credit Cards' ELSE 'Credit Sales' END) END)";
				text += "                        AS MOP, tblDefShops.STN_no AS STN, tblDefShops.NTN_no AS NTN, tblSalesNPTill.adjustment_comments AS Comments,";
				text += "                        tblDefProducts.Technical_details AS Technicaldetails,";
				text += "                            (SELECT     tblRCMSConfiguration.config_value";
				text += "                              From tblRCMSConfiguration";
				text += "                              WHERE      tblRCMSConfiguration.config_name = 'Invoice_Caption') AS Invoice_Caption,";
				text += "                            (SELECT     tblRCMSConfiguration.config_value";
				text += "                              From tblRCMSConfiguration";
				text += "                              WHERE      tblRCMSConfiguration.config_name = 'Invoice_Company_Name') AS Invoice_Company_Name,";
				text += "                            (SELECT     tblRCMSConfiguration.config_value";
				text += "                              From tblRCMSConfiguration";
				text += "                              WHERE      tblRCMSConfiguration.config_name = 'Company_Address') AS Invoice_Company_Address,";
				text += "                            (SELECT     tblRCMSConfiguration.config_value";
				text += "                              From tblRCMSConfiguration";
				text += "                              WHERE      tblRCMSConfiguration.config_name = 'Invoice_Footer_1') AS Footer_1,";
				text += "                            (SELECT     tblRCMSConfiguration.config_value";
				text += "                              From tblRCMSConfiguration";
				text += "                              WHERE      tblRCMSConfiguration.config_name = 'Invoice_Footer_2') AS Footer_2, tblSalesNPTill.cust_cash AS Cash, tblSalesNPTill.cust_bal AS Bal,tblDefMemberTypes.discount_percentage as  Discount";
				text += "      FROM         tblMemberInfo INNER JOIN";
				text += "                        tblDefMemberTypes ON tblMemberInfo.member_type_id = tblDefMemberTypes.member_type_id RIGHT OUTER JOIN";
				text += "                        tblSalesNPTill INNER JOIN";
				text += "                        tblSalesLineItemsNPTill ON tblSalesNPTill.sale_id = tblSalesLineItemsNPTill.sale_id AND tblSalesNPTill.shop_id = tblSalesLineItemsNPTill.shop_id INNER JOIN";
				text += "                        tblDefCombinitions INNER JOIN";
				text += "                        tblProductItem ON tblDefCombinitions.combinition_id = tblProductItem.Combinition_ID INNER JOIN";
				text += "                        tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id ON";
				text += "                        tblSalesLineItemsNPTill.Product_Item_ID = tblProductItem.Product_Item_ID ";
				text += "                         INNER JOIN";
				text += "                        tblDefSizes ON tblDefSizes.size_id = tblProductItem.Size_ID INNER JOIN";
				text += "                        tblDefShops ON tblSalesNPTill.shop_id = tblDefShops.shop_id ON tblMemberInfo.member_id = tblSalesNPTill.member_id LEFT OUTER JOIN";
				text += "                         tblDefShopEmployees ON tblSalesNPTill.employee_id = tblDefShopEmployees.shop_employee_id";
				text = text + "    WHERE     (tblDefShops.shop_id = " + Conversions.ToString(intShopId) + ") AND (CONVERT(varchar, tblSalesNPTill.sale_id) = '" + Conversions.ToString(intSaleIdForInvoiceNo) + "')";
				dataTable = new DataTable();
				sqlDataAdapter = new SqlDataAdapter(text, SQLHelper.CON_STR);
				sqlDataAdapter.Fill(dataTable);
				string right = Conversions.ToString(dataTable.Rows[0]["Code"]);
				string text2 = Conversions.ToString(dataTable.Rows[0]["Color"]);
				int num6 = 0;
				int num7 = 0;
				bool flag = false;
				long num8 = 0L;
				long num9 = dataTable.Rows.Count - 1;
				long num10 = num8;
				string text3 = default(string);
				string text4 = default(string);
				string text5 = default(string);
				string text6 = default(string);
				string text7 = default(string);
				double num14 = default(double);
				double num15 = default(double);
				double num16 = default(double);
				double num17 = default(double);
				string text8 = default(string);
				string text9 = default(string);
				double num18 = default(double);
				double num19 = default(double);
				double num20 = default(double);
				while (true)
				{
					long num11 = num10;
					long num12 = num9;
					if (num11 > num12)
					{
						break;
					}
					flag = false;
					if (Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.AndObject(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(dataTable.Rows[(int)num10]["Code"], right, TextCompare: true), Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(dataTable.Rows[(int)num10]["Color"], text2, TextCompare: true))))
					{
						right = Conversions.ToString(dataTable.Rows[(int)num10]["Code"]);
						text2 = Conversions.ToString(dataTable.Rows[(int)num10]["Color"]);
						text3 = Conversions.ToString(dataTable.Rows[(int)num10]["ID"]);
						text4 = Conversions.ToString(dataTable.Rows[(int)num10]["SalesDate"]);
						text5 = dataTable.Rows[(int)num10]["Customer"].ToString();
						text6 = dataTable.Rows[(int)num10]["CustAddress"].ToString();
						text7 = dataTable.Rows[(int)num10]["CustomerNo"].ToString();
						num = 0;
						int num13;
						do
						{
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Right: (Strings.Len(RuntimeHelpers.GetObjectValue(dataTable.Rows[(int)num10]["Sizes"])) >= 3) ? Conversions.ToString(dataTable.Rows[(int)num10]["Sizes"]) : Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("0", dataTable.Rows[(int)num10]["Sizes"])), Left: Strings.Trim(array[num]), TextCompare: true) == 0)
							{
								array2[num] = Conversions.ToInteger(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(array2[num], dataTable.Rows[(int)num10]["Qty"]));
								break;
							}
							num++;
							num13 = num;
							num3 = 8;
						}
						while (num13 <= num3);
						num7 = (int)Math.Round((double)num7 + Conversion.Val(RuntimeHelpers.GetObjectValue(dataTable.Rows[(int)num10]["Qty"])));
						num14 += Conversion.Val(RuntimeHelpers.GetObjectValue(dataTable.Rows[(int)num10]["product_discount_amount"]));
						num15 += Conversion.Val(RuntimeHelpers.GetObjectValue(dataTable.Rows[(int)num10]["MemberDist"]));
						num16 += Conversion.Val(RuntimeHelpers.GetObjectValue(dataTable.Rows[(int)num10]["MrkDist"]));
						num17 += Conversion.Val(RuntimeHelpers.GetObjectValue(dataTable.Rows[(int)num10]["AdjDst"]));
						text8 = dataTable.Rows[(int)num10]["Other_Code"].ToString();
						text9 = dataTable.Rows[(int)num10]["Product"].ToString();
						num18 = Conversions.ToDouble(dataTable.Rows[(int)num10]["Price"]);
						num19 = Conversion.Val(RuntimeHelpers.GetObjectValue(dataTable.Rows[(int)num10]["Rate"]));
						num20 = Conversion.Val(dataTable.Rows[(int)num10]["Discount"].ToString());
					}
					else
					{
						text = " INSERT INTO tblTempInvoice    (Invoice_Number, Invoice_date, Party_Code, Party_Name, Party_address, Other_Code, Article, Color_Name, s1_Name, S1, S2_Name, S2, S3_Name,";
						text += "   S3, S4_Name, S4, S5_Name, S5, S6_Name, S6, S7_Name, S7, S8_Name, S8, S9_Name, S9, QtyTotal, Rate, Price, Discount_Amount, Discount,";
						text += "   Prod_Discount_Amount, Mrk_Discount_Amount, Adj_Discount_Amount, Company, Company_address, Invoice_caption, Commnet)";
						text = text + "          VALUES     ('" + text3 + "','" + text4 + "'  ,'" + text7 + "' ,N'" + text5.Replace("'", "''") + "',N'" + text6.Replace("'", "''") + "','" + text8.Replace("'", "''") + "' , ";
						text = text + "   N'" + text9.Replace("'", "''") + "','" + text2.Replace("'", "''") + "',";
						text = text + "  '" + array[0] + "'," + Conversions.ToString(array2[0]) + ",'" + array[1] + "'," + Conversions.ToString(array2[1]) + ",'" + array[2] + "'," + Conversions.ToString(array2[2]) + ",'" + array[3] + "'," + Conversions.ToString(array2[3]) + ",";
						text = text + " '" + array[4] + "'," + Conversions.ToString(array2[4]) + ",'" + array[5] + "'," + Conversions.ToString(array2[5]) + ",'" + array[6] + "'," + Conversions.ToString(array2[6]) + ",'" + array[7] + "'," + Conversions.ToString(array2[7]) + ",'" + array[8] + "'," + Conversions.ToString(array2[8]) + ",";
						text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(text + " ", Conversions.ToString(num7)), " ,"), Conversions.ToString(num19)), ","), Conversions.ToString(num18)), ","), Conversions.ToString(num15)), ","), Conversions.ToString(num20)), ","), Conversions.ToString(num14)), ","), Conversions.ToString(num16)), ","), Conversions.ToString(num17)), ",'"), dataTable.Rows[(int)num10]["Invoice_Company_Name"]), "' ,'"), dataTable.Rows[(int)num10]["Invoice_Company_Address"]), "','"), dataTable.Rows[(int)num10]["Invoice_Caption"]), "','"), dataTable.Rows[(int)num10]["Comments"]), "' )"));
						flag = true;
						string commandText2 = text;
						long RecrodAffected = 0L;
						Convert.ToInt16(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected));
						num7 = 0;
						num = 0;
						int num21;
						do
						{
							array2[num] = 0;
							num++;
							num21 = num;
							num3 = 8;
						}
						while (num21 <= num3);
						right = Conversions.ToString(dataTable.Rows[(int)num10]["Code"]);
						text2 = Conversions.ToString(dataTable.Rows[(int)num10]["Color"]);
						text3 = Conversions.ToString(dataTable.Rows[(int)num10]["ID"]);
						text4 = Conversions.ToString(Conversions.ToDate(dataTable.Rows[(int)num10]["SalesDate"]));
						text5 = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable.Rows[(int)num10]["Customer"])), "", RuntimeHelpers.GetObjectValue(dataTable.Rows[(int)num10]["Customer"])));
						text6 = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable.Rows[(int)num10]["CustAddress"])), "", RuntimeHelpers.GetObjectValue(dataTable.Rows[(int)num10]["CustAddress"])));
						text7 = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable.Rows[(int)num10]["CustomerNo"])), "", RuntimeHelpers.GetObjectValue(dataTable.Rows[(int)num10]["CustomerNo"])));
						num = 0;
						int num22;
						do
						{
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Right: (Strings.Len(RuntimeHelpers.GetObjectValue(dataTable.Rows[(int)num10]["Sizes"])) >= 3) ? Conversions.ToString(dataTable.Rows[(int)num10]["Sizes"]) : Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("0", dataTable.Rows[(int)num10]["Sizes"])), Left: Strings.Trim(array[num]), TextCompare: true) == 0)
							{
								array2[num] = Conversions.ToInteger(dataTable.Rows[(int)num10]["Qty"]);
								break;
							}
							num++;
							num22 = num;
							num3 = 8;
						}
						while (num22 <= num3);
						num7 = (int)Math.Round((double)num7 + Conversion.Val(RuntimeHelpers.GetObjectValue(dataTable.Rows[(int)num10]["Qty"])));
						num14 += Conversion.Val(RuntimeHelpers.GetObjectValue(dataTable.Rows[(int)num10]["product_discount_amount"]));
						num15 += Conversion.Val(RuntimeHelpers.GetObjectValue(dataTable.Rows[(int)num10]["MemberDist"]));
						num16 += Conversion.Val(RuntimeHelpers.GetObjectValue(dataTable.Rows[(int)num10]["MrkDist"]));
						num17 += Conversion.Val(RuntimeHelpers.GetObjectValue(dataTable.Rows[(int)num10]["AdjDst"]));
						text8 = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable.Rows[(int)num10]["Other_Code"])), "", RuntimeHelpers.GetObjectValue(dataTable.Rows[(int)num10]["Other_Code"])));
						text9 = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable.Rows[(int)num10]["Product"])), "", RuntimeHelpers.GetObjectValue(dataTable.Rows[(int)num10]["Product"])));
						num18 = Conversions.ToDouble(dataTable.Rows[(int)num10]["Price"]);
						num19 = Conversions.ToDouble(dataTable.Rows[(int)num10]["Rate"]);
						num20 = Conversion.Val(dataTable.Rows[(int)num10]["Discount"].ToString());
						num6++;
						if (num10 == dataTable.Rows.Count - 1)
						{
							text = " INSERT INTO tblTempInvoice    (Invoice_Number, Invoice_date, Party_Code, Party_Name, Party_address, Other_Code, Article, Color_Name, s1_Name, S1, S2_Name, S2, S3_Name,";
							text += "   S3, S4_Name, S4, S5_Name, S5, S6_Name, S6, S7_Name, S7, S8_Name, S8, S9_Name, S9, QtyTotal, Rate, Price, Discount_Amount, Discount,";
							text += "   Prod_Discount_Amount, Mrk_Discount_Amount, Adj_Discount_Amount, Company, Company_address, Invoice_caption, Commnet)";
							text = text + "          VALUES     ('" + text3 + "','" + text4 + "'  ,'" + text7 + "' ,N'" + text5.Replace("'", "''") + "',N'" + text6.Replace("'", "''") + "','" + text8 + "' , ";
							text = text + "   N'" + text9.Replace("'", "''") + "','" + text2.Replace("'", "''") + "',";
							text = text + "  '" + array[0] + "'," + Conversions.ToString(array2[0]) + ",'" + array[1] + "'," + Conversions.ToString(array2[1]) + ",'" + array[2] + "'," + Conversions.ToString(array2[2]) + ",'" + array[3] + "'," + Conversions.ToString(array2[3]) + ",";
							text = text + " '" + array[4] + "'," + Conversions.ToString(array2[4]) + ",'" + array[5] + "'," + Conversions.ToString(array2[5]) + ",'" + array[6] + "'," + Conversions.ToString(array2[6]) + ",'" + array[7] + "'," + Conversions.ToString(array2[7]) + ",'" + array[8] + "'," + Conversions.ToString(array2[8]) + ",";
							text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(text + " ", Conversions.ToString(num7)), " ,"), Conversions.ToString(num19)), ","), Conversions.ToString(num18)), ","), Conversions.ToString(num15)), ","), Conversions.ToString(num20)), ","), Conversions.ToString(num14)), ","), Conversions.ToString(num16)), ","), Conversions.ToString(num17)), ",'"), dataTable.Rows[(int)num10]["Invoice_Company_Name"]), "' ,'"), dataTable.Rows[(int)num10]["Invoice_Company_Address"]), "','"), dataTable.Rows[(int)num10]["Invoice_Caption"]), "','"), dataTable.Rows[(int)num10]["Comments"]), "' )"));
							string commandText3 = text;
							RecrodAffected = 0L;
							Convert.ToInt16(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText3, null, ref RecrodAffected));
						}
					}
					num10++;
				}
				if (!flag)
				{
					text = " INSERT INTO tblTempInvoice    (Invoice_Number, Invoice_date, Party_Code, Party_Name, Party_address, Other_Code, Article, Color_Name, s1_Name, S1, S2_Name, S2, S3_Name,";
					text += "   S3, S4_Name, S4, S5_Name, S5, S6_Name, S6, S7_Name, S7, S8_Name, S8, S9_Name, S9, QtyTotal, Rate, Price, Discount_Amount, Discount,";
					text += "   Prod_Discount_Amount, Mrk_Discount_Amount, Adj_Discount_Amount, Company, Company_address, Invoice_caption, Commnet)";
					text = text + "          VALUES     ('" + text3 + "','" + text4 + "'  ,'" + text7 + "' ,N'" + text5.Replace("'", "''") + "',N'" + text6.Replace("'", "''") + "','" + text8 + "' , ";
					text = text + "   N'" + text9.Replace("'", "''") + "','" + text2.Replace("'", "''") + "',";
					text = text + "  '" + array[0] + "'," + Conversions.ToString(array2[0]) + ",'" + array[1] + "'," + Conversions.ToString(array2[1]) + ",'" + array[2] + "'," + Conversions.ToString(array2[2]) + ",'" + array[3] + "'," + Conversions.ToString(array2[3]) + ",";
					text = text + " '" + array[4] + "'," + Conversions.ToString(array2[4]) + ",'" + array[5] + "'," + Conversions.ToString(array2[5]) + ",'" + array[6] + "'," + Conversions.ToString(array2[6]) + ",'" + array[7] + "'," + Conversions.ToString(array2[7]) + ",'" + array[8] + "'," + Conversions.ToString(array2[8]) + ",";
					text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(text + " ", Conversions.ToString(num7)), " ,"), Conversions.ToString(num19)), ","), Conversions.ToString(num18)), ","), Conversions.ToString(num15)), ","), Conversions.ToString(num20)), ","), Conversions.ToString(num14)), ","), Conversions.ToString(num16)), ","), Conversions.ToString(num17)), ",'"), dataTable.Rows[(int)(num10 - 1)]["Invoice_Company_Name"]), "' ,'"), dataTable.Rows[(int)(num10 - 1)]["Invoice_Company_Address"]), "','"), dataTable.Rows[(int)(num10 - 1)]["Invoice_Caption"]), "','"), dataTable.Rows[(int)(num10 - 1)]["Comments"]), "'   )"));
					string commandText4 = text;
					long RecrodAffected = 0L;
					Convert.ToInt16(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText4, null, ref RecrodAffected));
				}
				sqlTransaction.Commit();
				Hashtable hashtable = new Hashtable();
				hashtable.Add("ReportPath", "\\Sales Reports\\rptInvoice.rpt");
				hashtable.Add("blnEnablePointInQty", global::Utility.Utility.gintQtyRound);
				hashtable.Add("PrintRights", blnCanPrint);
				hashtable.Add("ExportRights", blnCanExport);
				try
				{
					global::Utility.Utility.gObjMyAppHashTable.Remove(global::Utility.Utility.EnumHashTableKeyConstants.SetReportParametersList);
					global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.SetReportParametersList, hashtable);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					ProjectData.ClearProjectError();
				}
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				sqlTransaction.Rollback();
				throw ex4;
			}
			finally
			{
				SqlDataAdapter sqlDataAdapter = null;
			}
		}
	}

	public void CancelBill(List<SaleAndReturn> objCollectionSaleAndReturn)
	{
		try
		{
			SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
			sqlConnection.Open();
			SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
			string text = "";
			foreach (SaleAndReturn item in objCollectionSaleAndReturn)
			{
				text = "Update tblSalesNPTill set isCanceled=1  where Shop_id ='" + Conversions.ToString(item.Shop.ShopID) + "' and sale_id ='" + Conversions.ToString(item.SaleID) + "'";
				string commandText = text;
				long RecrodAffected = 0L;
				Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected));
				item.ActivityLog.SQLType = "DELETE";
				item.ActivityLog.TableName = "tblSalesNPTill";
				item.ActivityLog.SQL = text;
				UtilityDAL.BuildSQLLog(item.ActivityLog, sqlTransaction);
			}
			sqlTransaction.Commit();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}
}
