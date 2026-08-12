using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace DAL;
public class ProductDAL
{
	private string FormName;

	private bool isAllowAssembly;

	public ProductDAL()
	{
		FormName = "";
		isAllowAssembly = false;
	}

	public bool IsValidateForDelete(Product objProduct)
	{
		try
		{
			string commandText = "SELECT tblProductItem.Product_Item_ID [Shop SKU Count]  FROM tblProductItem  WHERE tblProductItem.Product_ID = " + Conversions.ToString(objProduct.ProductID) + " AND tblProductItem.Product_Item_ID IN (SELECT product_item_id FROM tblProductionInventory)";
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader.HasRows)
				{
					throw new Exception(global::Utility.Utility.gstrMsgDependentRecordExist + " (tblProductionInventory)");
				}
			}
			commandText = "SELECT product_Item_Id  FROM tblPurchaseOrderDetailHold  WHERE product_Item_Id IN (SELECT product_item_id FROM tblProductItem WHERE product_id = " + Conversions.ToString(objProduct.ProductID) + ")";
			using (SqlDataReader sqlDataReader2 = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader2.HasRows)
				{
					throw new Exception(global::Utility.Utility.gstrMsgDependentRecordExist + " (tblPurchaseOrderDetailHold)");
				}
			}
			commandText = "SELECT product_Item_Id  FROM tblProductionInventoryHold  WHERE product_Item_Id IN (SELECT product_item_id FROM tblProductItem WHERE product_id = " + Conversions.ToString(objProduct.ProductID) + ")";
			using (SqlDataReader sqlDataReader3 = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader3.HasRows)
				{
					throw new Exception(global::Utility.Utility.gstrMsgDependentRecordExist + " (tblProductionInventoryHold)");
				}
			}
			commandText = "SELECT tblProductItem.Product_Item_ID  FROM tblProductItem  WHERE tblProductItem.Product_ID = " + Conversions.ToString(objProduct.ProductID) + " AND tblProductItem.Product_Item_ID IN (SELECT product_item_id FROM tbldefProductAlternateBarcode)";
			using (SqlDataReader sqlDataReader4 = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader4.HasRows)
				{
					throw new Exception(global::Utility.Utility.gstrMsgDependentRecordExist + " (tbldefProductAlternateBarcode)");
				}
			}
			string left = global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f");
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "1", TextCompare: true) != 0)
			{
				commandText = "SELECT tblSTRMasterProductData.product_item_id  FROM tblSTRMasterProductData  INNER JOIN tblProductItem ON tblSTRMasterProductData.product_item_id = tblProductItem.Product_Item_Id  WHERE tblProductItem.product_Id  = " + Conversions.ToString(objProduct.ProductID);
				using SqlDataReader sqlDataReader5 = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
				if (sqlDataReader5.HasRows)
				{
					throw new Exception(global::Utility.Utility.gstrMsgDependentRecordExist + " (tblSTRMasterProductData)");
				}
			}
			commandText = "SELECT product_item_id  FROM tblSalesLineItems  WHERE product_item_id IN (SELECT product_item_id FROM tblProductItem WHERE product_id = " + Conversions.ToString(objProduct.ProductID) + ")";
			using (SqlDataReader sqlDataReader6 = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader6.HasRows)
				{
					throw new Exception(global::Utility.Utility.gstrMsgDependentRecordExist + " (tblSalesLineItems)");
				}
			}
			commandText = "SELECT product_item_id  FROM tblPhysicalInventoryItems  WHERE product_item_id IN (SELECT product_item_id FROM tblProductItem WHERE product_id = " + Conversions.ToString(objProduct.ProductID) + ")";
			using (SqlDataReader sqlDataReader7 = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader7.HasRows)
				{
					throw new Exception(global::Utility.Utility.gstrMsgDependentRecordExist + " (tblPhysicalInventoryItems)");
				}
			}
			commandText = "SELECT product_item_id  FROM tblStrItems  WHERE product_item_id IN (SELECT product_item_id FROM tblProductItem WHERE product_id = " + Conversions.ToString(objProduct.ProductID) + ")";
			using (SqlDataReader sqlDataReader8 = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader8.HasRows)
				{
					throw new Exception(global::Utility.Utility.gstrMsgDependentRecordExist + " (tblStrItems)");
				}
			}
			commandText = "SELECT product_item_ID  FROM tblSTRrequestDetail  WHERE product_item_ID IN (SELECT product_item_id FROM tblProductItem WHERE product_id = " + Conversions.ToString(objProduct.ProductID) + ")";
			using (SqlDataReader sqlDataReader9 = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader9.HasRows)
				{
					throw new Exception(global::Utility.Utility.gstrMsgDependentRecordExist + " (tblSTRrequestDetail)");
				}
			}
			commandText = "SELECT product_item_Id  FROM tblProductsBlockedforPO  WHERE product_item_ID IN (SELECT product_item_id FROM tblProductItem WHERE product_id = " + Conversions.ToString(objProduct.ProductID) + ")";
			using (SqlDataReader sqlDataReader10 = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader10.HasRows)
				{
					throw new Exception(global::Utility.Utility.gstrMsgDependentRecordExist + " (tblProductsBlockedforPO)");
				}
			}
			commandText = "SELECT product_item_ID  FROM tblpurchaseorderdetail  WHERE product_item_ID IN (SELECT product_item_id FROM tblProductItem WHERE product_id = " + Conversions.ToString(objProduct.ProductID) + ")";
			using (SqlDataReader sqlDataReader11 = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader11.HasRows)
				{
					throw new Exception(global::Utility.Utility.gstrMsgDependentRecordExist + " (Purchase Order)");
				}
			}
			commandText = "SELECT productItemId  FROM tblPromotionProducts  WHERE productItemId IN (SELECT product_item_id FROM tblProductItem WHERE product_id = " + Conversions.ToString(objProduct.ProductID) + ") Or PromotedProductItemId IN (SELECT product_item_id FROM tblProductItem WHERE product_id = " + Conversions.ToString(objProduct.ProductID) + ")";
			using (SqlDataReader sqlDataReader12 = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader12.HasRows)
				{
					throw new Exception(global::Utility.Utility.gstrMsgDependentRecordExist + " (tblPromotionProducts)");
				}
			}
			commandText = "SELECT product_Item_Id  FROM tblSalesLineItemsHolding  WHERE product_Item_Id IN (SELECT product_item_id FROM tblProductItem WHERE product_id = " + Conversions.ToString(objProduct.ProductID) + ")";
			using (SqlDataReader sqlDataReader13 = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader13.HasRows)
				{
					throw new Exception(global::Utility.Utility.gstrMsgDependentRecordExist + " (tblSalesLineItemsHolding)");
				}
			}
			commandText = "SELECT TouchProduct_Item_Id  FROM tblDefTouchGroupProduct  WHERE TouchProduct_Item_Id IN (SELECT product_item_id FROM tblProductItem WHERE product_id = " + Conversions.ToString(objProduct.ProductID) + ")";
			using (SqlDataReader sqlDataReader14 = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader14.HasRows)
				{
					throw new Exception(global::Utility.Utility.gstrMsgDependentRecordExist + " (tblDefTouchGroupProduct)");
				}
			}
			commandText = "SELECT ItemId  FROM tblDefKitchenItems  WHERE ItemId IN (SELECT product_item_id FROM tblProductItem WHERE product_id = " + Conversions.ToString(objProduct.ProductID) + ")";
			using (SqlDataReader sqlDataReader15 = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader15.HasRows)
				{
					throw new Exception(global::Utility.Utility.gstrMsgDependentRecordExist + " (tblDefKitchenItems)");
				}
			}
			commandText = "SELECT Product_Item_ID  FROM tblsalesLineItemsAdvanceOrders  WHERE Product_Item_ID IN (SELECT product_item_id FROM tblProductItem WHERE product_id = " + Conversions.ToString(objProduct.ProductID) + ")";
			using (SqlDataReader sqlDataReader16 = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader16.HasRows)
				{
					throw new Exception(global::Utility.Utility.gstrMsgDependentRecordExist + " (tblsalesLineItemsAdvanceOrders)");
				}
			}
			commandText = "SELECT Product_Item_ID  FROM tblsalesLineItemsNPTill  WHERE Product_Item_ID IN (SELECT product_item_id FROM tblProductItem WHERE product_id = " + Conversions.ToString(objProduct.ProductID) + ")";
			using (SqlDataReader sqlDataReader17 = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader17.HasRows)
				{
					throw new Exception(global::Utility.Utility.gstrMsgDependentRecordExist + " (tblsalesLineItemsNPTill)");
				}
			}
			using (SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR))
			{
				string systemConfigurationValue = global::Utility.Utility.GetSystemConfigurationValue("ServiceChargesFeeItem");
				sqlConnection.Open();
				commandText = "SELECT Product_Item_ID  FROM tblProductItem  WHERE Product_Item_ID IN (SELECT product_item_id FROM tblProductItem WHERE product_id = " + Conversions.ToString(objProduct.ProductID) + ")";
				string left2 = default(string);
				using (SqlCommand sqlCommand = new SqlCommand(commandText, sqlConnection))
				{
					SqlDataReader sqlDataReader18 = sqlCommand.ExecuteReader();
					if (sqlDataReader18.HasRows)
					{
						sqlDataReader18.Read();
						left2 = sqlDataReader18["Product_Item_ID"].ToString();
					}
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left2, systemConfigurationValue, TextCompare: true) == 0)
				{
					throw new Exception(global::Utility.Utility.gstrMsgDependentRecordExist + " (tblrcmsconfiguration)");
				}
			}
			commandText = "SELECT IsNull(SPCommission,0) as [SPCommission] FROM tblProductItem WHERE product_id = " + Conversions.ToString(objProduct.ProductID) + " and IsNull(SPCommission,0)>0";
			using (SqlDataReader sqlDataReader19 = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader19.HasRows)
				{
					throw new Exception(global::Utility.Utility.gstrMsgDependentRecordExist + " (tblProductItem)");
				}
			}
			commandText = "SELECT ProductItemID  FROM tblProductHoldDetail  WHERE ProductItemID IN (SELECT product_item_id FROM tblProductItem WHERE product_id = " + Conversions.ToString(objProduct.ProductID) + ")";
			using (SqlDataReader sqlDataReader20 = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader20.HasRows)
				{
					throw new Exception(global::Utility.Utility.gstrMsgDependentRecordExist + " (tblProductHoldDetail)");
				}
			}
			string text = IsAssemblyChild(objProduct.ProductID);
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, "", TextCompare: true) != 0)
			{
				throw new Exception("This product is included as child item of '" + text + "' , so can't be deleted.");
			}
			return true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public bool IsPriceValidForDelete(ProductPrice objProductPrice)
	{
		checked
		{
			try
			{
				string commandText = "SELECT product_item_id FROM tblDefProductPrice  WHERE product_price_id = " + Conversions.ToString(objProductPrice.ProductPriceID);
				if ((int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null)))) != 0)
				{
					commandText = "select product_item_id from tblExchangeRequestItems  where product_item_id in (" + Conversions.ToString(objProductPrice.ProductItemID) + ")";
					int num = (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null))));
					if (num > 0)
					{
						return false;
					}
					commandText = "select product_item_id from tblPhysicalInventoryItems  where product_item_id in (" + Conversions.ToString(objProductPrice.ProductItemID) + ")";
					num = (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null))));
					if (num > 0)
					{
						return false;
					}
					commandText = "select product_item_id from tblProductionInventory  where product_item_id in (" + Conversions.ToString(objProductPrice.ProductItemID) + ")";
					num = (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null))));
					if (num > 0)
					{
						return false;
					}
					commandText = "select product_item_id from tblProductsBlocked  where product_item_id in (" + Conversions.ToString(objProductPrice.ProductItemID) + ")";
					num = (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null))));
					if (num > 0)
					{
						return false;
					}
					commandText = "select product_item_id from tblSalesLineItems  where product_item_id in (" + Conversions.ToString(objProductPrice.ProductItemID) + ")";
					num = (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null))));
					if (num > 0)
					{
						return false;
					}
					commandText = "select product_item_id from tblShopProductInventory  where product_item_id in (" + Conversions.ToString(objProductPrice.ProductItemID) + ")";
					num = (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null))));
					if (num > 0)
					{
						return false;
					}
					commandText = "select product_item_id from tblShopProductopeningInventory  where product_item_id in (" + Conversions.ToString(objProductPrice.ProductItemID) + ")";
					num = (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null))));
					if (num > 0)
					{
						return false;
					}
					commandText = "select product_item_id from tblShopWastage  where product_item_id in (" + Conversions.ToString(objProductPrice.ProductItemID) + ")";
					num = (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null))));
					if (num > 0)
					{
						return false;
					}
					commandText = "select product_item_id from tblShopWastageDetails  where product_item_id in (" + Conversions.ToString(objProductPrice.ProductItemID) + ")";
					num = (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null))));
					if (num > 0)
					{
						return false;
					}
					commandText = "select product_item_id from tblStrItems  where product_item_id in (" + Conversions.ToString(objProductPrice.ProductItemID) + ")";
					num = (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null))));
					if (num > 0)
					{
						return false;
					}
					commandText = "select product_item_id from tblStrMasterProductData  where product_item_id in (" + Conversions.ToString(objProductPrice.ProductItemID) + ")";
					num = (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null))));
					if (num > 0)
					{
						return false;
					}
				}
				return true;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
		}
	}

	public bool IsValidNewPrice(ProductPrice objProductPrice)
	{
		try
		{
			string text = "0";
			foreach (ProductItem productItem in objProductPrice.ProductItems)
			{
				string commandText = "SELECT product_item_id FROM tblProductItem  WHERE size_id = " + Conversions.ToString(productItem.SizeID) + " AND combinition_id = " + Conversions.ToString(productItem.CombinitionID) + " AND product_id = " + Conversions.ToString(productItem.ProductID);
				productItem.ProductItemID = checked((int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null)))));
				text = text + "," + Conversions.ToString(productItem.ProductItemID);
			}
			int num = default(int);
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objProductPrice.Action, "Save", TextCompare: true) == 0)
			{
				string commandText = "SELECT COUNT(*) FROM tblDefProductPrice  WHERE product_item_id IN ( " + text + ") AND Convert(datetime,'" + Strings.Format(objProductPrice.StartDate, "dd-MMM-yyyy hh:mm tt") + "',108)  <= start_date ";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null));
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objProductPrice.Action, "Update", TextCompare: true) == 0)
			{
				string commandText = "SELECT COUNT(*) FROM tblDefProductPrice  WHERE product_item_id IN ( " + text + ") AND Convert(datetime,'" + Strings.Format(objProductPrice.StartDate, "dd-MMM-yyyy hh:mm tt") + "',108)  <= start_date  AND END_DATE IS Not NULL";
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null));
			}
			if (num > 0)
			{
				throw new Exception("Start date of new price should be greater than Start Date of old price");
			}
			return true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public bool IsValidProductName(Product objProduct, string strMode)
	{
		try
		{
			string text = "SELECT COUNT(*) FROM tblDefProducts  WHERE item_name = N'" + objProduct.ItemName.Replace("'", "''") + "'";
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strMode, "Edit", TextCompare: true) == 0)
			{
				text = text + " AND product_id <> " + Conversions.ToString(objProduct.ProductID);
			}
			int num = Conversions.ToInteger(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, text, null));
			if (num > 0)
			{
				return false;
			}
			return true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public bool IsValidOtherCode(Product objProduct, string strMode)
	{
		try
		{
			string text = "SELECT COUNT(*) FROM tblDefProducts  WHERE other_code = '" + objProduct.OtherCode + "'";
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strMode, "Edit", TextCompare: true) == 0)
			{
				text = text + " AND product_id <> " + Conversions.ToString(objProduct.ProductID);
			}
			int num = Conversions.ToInteger(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, text, null));
			if (num > 0)
			{
				return false;
			}
			return true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public bool Add(Product objProduct, SqlTransaction transaction = null)
	{
		SqlConnection sqlConnection;
		SqlTransaction sqlTransaction;
		if (transaction == null)
		{
			sqlConnection = new SqlConnection(SQLHelper.CON_STR);
			sqlConnection.Open();
			sqlTransaction = sqlConnection.BeginTransaction();
		}
		else
		{
			sqlConnection = transaction.Connection;
			sqlTransaction = transaction;
		}
		try
		{
			string commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("INSERT INTO tblDefProducts  (line_item_id, item_name, sort_order, category_id, Gender, Average_cost, product_life_type, Product_code, Product_number,  calendar_season_id, Technical_details, supplier_id, Basic_designed, Value_addition_by_ID, Product_group_id, Acquire_type, Manufacture_type,  Purchase_type, Packaging_code_id, Age_groups_id, status, IsDefault, mem_discount_criteria, custom_discount, number_of_pieces, Creation_Date,  Product_Thumbnail, Product_Pic, subcategory_id, Cost_Type, IsUserDefine, Other_Code, Pur_Con_Unit, Pur_Con_factor, Tax_At_Retail_Price,   Sale_Tax, Barcode_Print, vat, vat_type, FloatingPrice, CurrencyID, SalesTaxCodeID, EnteredBy, EnteredDate, InternalComments, Allow_Below_Cost, Allow_Price_Change,HSCode,RFIDProduct,iswebItem, NotForDiscount )  VALUES(" + Conversions.ToString(objProduct.LineItemID), ", "), "N'"), objProduct.ItemName.Replace("'", "''")), "', "), Conversions.ToString(objProduct.SortOrder)), ", "), Interaction.IIf(objProduct.CategoryID == 0, "NULL", objProduct.CategoryID)), ", "), "'"), objProduct.Gender), "', "), objProduct.AverageCost), ", "), objProduct.ProductLifeType), ", "), "N'"), objProduct.ProductCode), "', "), "N'"), objProduct.ProductNumber), "', "), Interaction.IIf(objProduct.CalendarSeasonID == 0, "NULL", objProduct.CalendarSeasonID)), ", "), "N'"), objProduct.TechnicalDetails.Replace("'", "''")), "', "), Interaction.IIf(objProduct.SupplierID == 0, "NULL", objProduct.SupplierID)), ", "), objProduct.BasicDesigned), ", "), Interaction.IIf(objProduct.ValueAdditionByID == 0, "NULL", objProduct.ValueAdditionByID)), ", "), Interaction.IIf(objProduct.ProductGroupID == 0, "NULL", objProduct.ProductGroupID)), ", "), Interaction.IIf(objProduct.AcquireType == 0, "NULL", objProduct.AcquireType)), ", "), Interaction.IIf(objProduct.ManufactureType == 0, "NULL", objProduct.ManufactureType)), ", "), objProduct.PurchaseType), ", "), Interaction.IIf(objProduct.PackagingCodeId == 0, "NULL", objProduct.PackagingCodeId)), ", "), Interaction.IIf(objProduct.AgeGroupsID == 0, "NULL", objProduct.AgeGroupsID)), ", "), objProduct.Status), ", "), objProduct.IsDefault), ", "), "'"), objProduct.MemberDiscountCriteria), "', "), objProduct.CustomDiscount), ", "), objProduct.NumberOfPieces), ", "), "'"), Strings.Format(objProduct.CreationDate, "yyyy-MM-dd")), "', "), "'"), objProduct.ProductThumbnail), "', "), "'"), objProduct.ProductPic), "', "), Interaction.IIf(objProduct.SubCategoryID == 0, "NULL", objProduct.SubCategoryID)), ", "), objProduct.CostType), ", "), Interaction.IIf(objProduct.IsUserDefine, 1, 0)), ", "), "'"), objProduct.OtherCode), "', "), objProduct.PurConUnit), ", "), objProduct.PurConFactor), ", "), Interaction.IIf(objProduct.TaxAtRetailPrice, 1, 0)), ", "), objProduct.SaleTax), ", "), Interaction.IIf(objProduct.BarcodePrint, 1, 0)), ", "), objProduct.VAT), ", "), " '"), objProduct.VATType), "',"), Convert.ToByte(objProduct.FloatingPrice)), ","), objProduct.CurrencyID), ", "), objProduct.SaleTaxCodeID), " , "), objProduct.EnteredBy), " , '"), objProduct.EnteredDate.ToString("yyyy-MM-dd hh:mm:ss tt")), "' ,"), "N'"), objProduct.InternalComments.Replace("'", "''")), "' "), ","), Interaction.IIf(objProduct.AllowBelowCost, 1, 0)), " "), ","), Interaction.IIf(objProduct.AllowPriceChange, 1, 0)), " "), ",'"), objProduct.HSCode), "', "), Interaction.IIf(objProduct.RFIDEnabled, 1, 0)), ", "), Interaction.IIf(objProduct.isWebItem, 1, 0)), " "), ","), Interaction.IIf(objProduct.ItemNotForDiscount, 1, 0)), " "), ") SELECT Ident_Current('tblDefProducts') "));
			objProduct.ProductID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null)));
			commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("INSERT INTO tblDefProducts  (product_id,line_item_id, item_name, sort_order, category_id, Gender, Average_cost, product_life_type, Product_code, Product_number,  calendar_season_id, Technical_details, supplier_id, Basic_designed, Value_addition_by_ID, Product_group_id, Acquire_type, Manufacture_type,  Purchase_type, Packaging_code_id, Age_groups_id, status, IsDefault, mem_discount_criteria, custom_discount, number_of_pieces, Creation_Date,  Product_Thumbnail, Product_Pic, subcategory_id, Cost_Type, IsUserDefine, Other_Code, Pur_Con_Unit, Pur_Con_factor, Tax_At_Retail_Price,   Sale_Tax, Barcode_Print, vat, vat_type, FloatingPrice, CurrencyID, SalesTaxCodeID, EnteredBy, EnteredDate, InternalComments, Allow_Below_Cost, Allow_Price_Change,HSCode,RFIDProduct,IsWebItem, NotForDiscount )  VALUES(" + Conversions.ToString(objProduct.ProductID), ","), Conversions.ToString(objProduct.LineItemID)), ", "), "N'"), objProduct.ItemName.Replace("'", "''")), "', "), Conversions.ToString(objProduct.SortOrder)), ", "), Interaction.IIf(objProduct.CategoryID == 0, "NULL", objProduct.CategoryID)), ", "), "'"), objProduct.Gender), "', "), objProduct.AverageCost), ", "), objProduct.ProductLifeType), ", "), "N'"), objProduct.ProductCode), "', "), "N'"), objProduct.ProductNumber), "', "), Interaction.IIf(objProduct.CalendarSeasonID == 0, "NULL", objProduct.CalendarSeasonID)), ", "), "N'"), objProduct.TechnicalDetails.Replace("'", "''")), "', "), Interaction.IIf(objProduct.SupplierID == 0, "NULL", objProduct.SupplierID)), ", "), objProduct.BasicDesigned), ", "), Interaction.IIf(objProduct.ValueAdditionByID == 0, "NULL", objProduct.ValueAdditionByID)), ", "), Interaction.IIf(objProduct.ProductGroupID == 0, "NULL", objProduct.ProductGroupID)), ", "), Interaction.IIf(objProduct.AcquireType == 0, "NULL", objProduct.AcquireType)), ", "), Interaction.IIf(objProduct.ManufactureType == 0, "NULL", objProduct.ManufactureType)), ", "), objProduct.PurchaseType), ", "), Interaction.IIf(objProduct.PackagingCodeId == 0, "NULL", objProduct.PackagingCodeId)), ", "), Interaction.IIf(objProduct.AgeGroupsID == 0, "NULL", objProduct.AgeGroupsID)), ", "), objProduct.Status), ", "), objProduct.IsDefault), ", "), "'"), objProduct.MemberDiscountCriteria), "', "), objProduct.CustomDiscount), ", "), objProduct.NumberOfPieces), ", "), "'"), Strings.Format(objProduct.CreationDate, "yyyy-MM-dd")), "', "), "'"), objProduct.ProductThumbnail), "', "), "'"), objProduct.ProductPic), "', "), Interaction.IIf(objProduct.SubCategoryID == 0, "NULL", objProduct.SubCategoryID)), ", "), objProduct.CostType), ", "), Interaction.IIf(objProduct.IsUserDefine, 1, 0)), ", "), "'"), objProduct.OtherCode), "', "), objProduct.PurConUnit), ", "), objProduct.PurConFactor), ", "), Interaction.IIf(objProduct.TaxAtRetailPrice, 1, 0)), ", "), objProduct.SaleTax), ", "), Interaction.IIf(objProduct.BarcodePrint, 1, 0)), ", "), objProduct.VAT), ", "), " '"), objProduct.VATType), "',"), Convert.ToByte(objProduct.FloatingPrice)), ","), objProduct.CurrencyID), ", "), objProduct.SaleTaxCodeID), " , "), objProduct.EnteredBy), " , '"), objProduct.EnteredDate.ToString("yyyy-MM-dd hh:mm:ss tt")), "' , "), "N'"), objProduct.InternalComments.Replace("'", "''")), "' ,"), Interaction.IIf(objProduct.AllowBelowCost, 1, 0)), " ,"), Interaction.IIf(objProduct.AllowPriceChange, 1, 0)), ",'"), objProduct.HSCode), "',"), Interaction.IIf(objProduct.RFIDEnabled, 1, 0)), ", "), Interaction.IIf(objProduct.isWebItem, 1, 0)), ", "), Interaction.IIf(objProduct.ItemNotForDiscount, 1, 0)), "  )"));
			objProduct.ActivityLog.SQLType = "INSERT";
			objProduct.ActivityLog.TableName = "tblDefProducts";
			objProduct.ActivityLog.SQL = commandText;
			objProduct.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objProduct.ActivityLog, sqlTransaction);
			commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("insert into tbldefproducts  (product_id,line_item_id, item_name, sort_order, category_id, gender, average_cost, product_life_type, product_code, product_number,  calendar_season_id, technical_details, supplier_id, basic_designed, value_addition_by_id, product_group_id, acquire_type, manufacture_type,  purchase_type, packaging_code_id, age_groups_id, status, isdefault, mem_discount_criteria, custom_discount, number_of_pieces, creation_date,  product_thumbnail, product_pic, subcategory_id, cost_type, isuserdefine, other_code, pur_con_unit, pur_con_factor, tax_at_retail_price,   sale_tax, barcode_print, vat, vat_type, floatingprice, currencyid, salestaxcodeid, enteredby, entereddate, candela_client_id )  values(" + Conversions.ToString(objProduct.ProductID), ","), Conversions.ToString(objProduct.LineItemID)), ", "), "'"), objProduct.ItemName.Replace("'", "\\'")), "', "), Conversions.ToString(objProduct.SortOrder)), ", "), Interaction.IIf(objProduct.CategoryID == 0, "null", objProduct.CategoryID)), ", "), "'"), objProduct.Gender), "', "), objProduct.AverageCost), ", "), objProduct.ProductLifeType), ", "), "'"), objProduct.ProductCode), "', "), "'"), objProduct.ProductNumber), "', "), Interaction.IIf(objProduct.CalendarSeasonID == 0, "null", objProduct.CalendarSeasonID)), ", "), "'"), objProduct.TechnicalDetails.Replace("'", "\\'")), "', "), Interaction.IIf(objProduct.SupplierID == 0, "null", objProduct.SupplierID)), ", "), objProduct.BasicDesigned), ", "), Interaction.IIf(objProduct.ValueAdditionByID == 0, "null", objProduct.ValueAdditionByID)), ", "), Interaction.IIf(objProduct.ProductGroupID == 0, "null", objProduct.ProductGroupID)), ", "), Interaction.IIf(objProduct.AcquireType == 0, "null", objProduct.AcquireType)), ", "), Interaction.IIf(objProduct.ManufactureType == 0, "null", objProduct.ManufactureType)), ", "), objProduct.PurchaseType), ", "), Interaction.IIf(objProduct.PackagingCodeId == 0, "null", objProduct.PackagingCodeId)), ", "), Interaction.IIf(objProduct.AgeGroupsID == 0, "null", objProduct.AgeGroupsID)), ", "), objProduct.Status), ", "), objProduct.IsDefault), ", "), "'"), objProduct.MemberDiscountCriteria), "', "), objProduct.CustomDiscount), ", "), objProduct.NumberOfPieces), ", "), "'"), Strings.Format(objProduct.CreationDate, "yyyy-mm-dd hh:mm:ss")), "', "), "'"), objProduct.ProductThumbnail), "', "), "'"), objProduct.ProductPic), "', "), Interaction.IIf(objProduct.SubCategoryID == 0, "null", objProduct.SubCategoryID)), ", "), objProduct.CostType), ", "), Interaction.IIf(objProduct.IsUserDefine, 1, 0)), ", "), "'"), objProduct.OtherCode), "', "), objProduct.PurConUnit), ", "), objProduct.PurConFactor), ", "), Interaction.IIf(objProduct.TaxAtRetailPrice, 1, 0)), ", "), objProduct.SaleTax), ", "), Interaction.IIf(objProduct.BarcodePrint, 1, 0)), ", "), objProduct.VAT), ", "), " '"), objProduct.VATType), "',"), Convert.ToByte(objProduct.FloatingPrice)), ","), objProduct.CurrencyID), ","), objProduct.SaleTaxCodeID), " , "), objProduct.EnteredBy), " , '"), objProduct.EnteredDate.ToString("yyyy-MM-dd hh:mm:ss")), "' ,"), global::Utility.Utility.gintWebStoreID), " ) "));
			objProduct.ActivityLog.SQLType = "INSERT";
			objProduct.ActivityLog.TableName = "tblDefProducts";
			objProduct.ActivityLog.SQL = commandText;
			objProduct.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLogForWebstore(objProduct.ActivityLog, sqlTransaction);
			objProduct.ActivityLog.FormAction = "Save";
			objProduct.ActivityLog.LogRef = Conversions.ToString(objProduct.ProductID);
			objProduct.ActivityLog.RefType = "Product ID";
			UtilityDAL.BuildActivityLog(objProduct.ActivityLog, sqlTransaction);
			FormName = objProduct.ActivityLog.Source;
			SaveSKUs(sqlTransaction, objProduct, "Save", FormName);
			string commandText2 = "SELECT isAssortmentEnabled FROM tblDefLineItems WHERE line_item_id = " + Conversions.ToString(objProduct.LineItemID);
			bool flag = Conversions.ToBoolean(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText2, null));
			string empty = string.Empty;
			empty = ((!objProduct.AutoInsert) ? global::Utility.Utility.GetSystemConfigurationValue("Version") : global::Utility.Utility.GetSystemConfigurationValue("Version", BackEnd: true));
			if (!flag & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(empty, "f"), "1", TextCompare: true) == 0))
			{
				objProduct.ReOrderLevel.strProducts = Conversions.ToString(objProduct.ProductID);
				ModifyReOrderLevel(sqlTransaction, objProduct.ReOrderLevel, "Save");
			}
			if (transaction == null)
			{
				sqlTransaction.Commit();
			}
			string left = Strings.Right(global::Utility.Utility.GetSystemConfigurationValue("OnlineRegistrationKey"), 5);
			string systemConfigurationValue = global::Utility.Utility.GetSystemConfigurationValue("HMSIntegration");
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, systemConfigurationValue, TextCompare: true) == 0)
			{
				string systemConfigurationValue2 = global::Utility.Utility.GetSystemConfigurationValue("HMSBearerToken");
				string productCode = objProduct.ProductCode;
				string itemName = objProduct.ItemName;
				string compnayName = objProduct.CompnayName;
				string generic = objProduct.Generic;
				string cetegory = objProduct.Cetegory;
				decimal num = new decimal(objProduct.Price);
				HttpClient httpClient = new HttpClient();
				ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
				object result = default(object);
				try
				{
					HttpRequestMessage httpRequestMessage = new HttpRequestMessage(HttpMethod.Post, "https://apis.sihs.org.pk/api/FZDAPI/AddProduct?ProductCode='" + productCode + "'&ProductName='" + itemName + "'&CompnayName='" + compnayName + "'&Generic='" + generic + "'&Cetegory='" + cetegory + "'&Price=" + Conversions.ToString(num) + "");
					httpRequestMessage.Headers.Authorization = new AuthenticationHeaderValue("Bearer", systemConfigurationValue2);
					result = httpClient.SendAsync(httpRequestMessage).GetAwaiter().GetResult();
					NewLateBinding.LateCall(result, null, "EnsureSuccessStatusCode", new object[0], null, null, null, IgnoreReturn: true);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					SqlConnection sqlConnection2 = new SqlConnection(SQLHelper.CON_STR);
					sqlConnection2.Open();
					SqlTransaction sqlTransaction2 = sqlConnection2.BeginTransaction();
					string empty2 = string.Empty;
					try
					{
						empty2 = "insert into tblIntegrationErrorLog (TableName,TableId,ShopId,Message,CandelaMessage,RequestData,RequestTime,ResponseTime,IsFixed,TimeStamp,LastTimeSynced) values('" + productCode + "'," + Conversions.ToString(objProduct.ProductID) + "," + Conversions.ToString(global::Utility.Utility.gobjUserShopID) + ",'" + ((HttpResponseMessage)result).ReasonPhrase + "','Error in Syncing Product','" + productCode + "','" + Conversions.ToString(DateTime.Now) + "','" + Conversions.ToString(DateTime.Now) + "',0,'" + Conversions.ToString(DateTime.Now) + "','" + Conversions.ToString(DateTime.Now) + "')";
						string commandText3 = empty2;
						long RecrodAffected = 0L;
						SQLHelper.ExecuteNonQuery(sqlTransaction2, CommandType.Text, commandText3, null, ref RecrodAffected);
						sqlTransaction2.Commit();
					}
					catch (Exception ex3)
					{
						ProjectData.SetProjectError(ex3);
						Exception ex4 = ex3;
						sqlTransaction2.Rollback();
						ProjectData.ClearProjectError();
					}
					finally
					{
						sqlConnection2.Close();
					}
					ProjectData.ClearProjectError();
				}
			}
			return true;
		}
		catch (Exception ex5)
		{
			ProjectData.SetProjectError(ex5);
			Exception ex6 = ex5;
			if (transaction == null)
			{
				sqlTransaction.Rollback();
			}
			throw ex6;
		}
		finally
		{
			if (transaction == null)
			{
				sqlConnection.Close();
			}
		}
	}

	public bool Update(Product objProduct)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		checked
		{
			try
			{
				string text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("UPDATE tblDefProducts SET  line_item_id = " + Conversions.ToString(objProduct.LineItemID), ", "), " item_name = N'"), objProduct.ItemName.Replace("'", "''")), "', "), " sort_order = "), Conversions.ToString(objProduct.SortOrder)), ","), " category_id = "), Interaction.IIf(objProduct.CategoryID == 0, "NULL", objProduct.CategoryID)), ", "), " Gender = "), objProduct.Gender), ", "), " Average_cost = "), objProduct.AverageCost), ","), " product_life_type = "), objProduct.ProductLifeType), ","), " calendar_season_id = "), Interaction.IIf(objProduct.CalendarSeasonID == 0, "NULL", objProduct.CalendarSeasonID)), ", "), " Technical_details = N'"), objProduct.TechnicalDetails.Replace("'", "''")), "', "), " supplier_id = "), Interaction.IIf(objProduct.SupplierID == 0, "NULL", objProduct.SupplierID)), ", "), " Basic_designed = "), objProduct.BasicDesigned), ", "), " Value_addition_by_ID = "), Interaction.IIf(objProduct.ValueAdditionByID == 0, "NULL", objProduct.ValueAdditionByID)), ", "), " Product_group_id = "), Interaction.IIf(objProduct.ProductGroupID == 0, "NULL", objProduct.ProductGroupID)), ", "), " Acquire_type = "), Interaction.IIf(objProduct.AcquireType == 0, "NULL", objProduct.AcquireType)), ", "), " Manufacture_type = "), Interaction.IIf(objProduct.ManufactureType == 0, "NULL", objProduct.ManufactureType)), ", "), " Purchase_type = "), objProduct.PurchaseType), ", "), " Packaging_code_id = "), Interaction.IIf(objProduct.PackagingCodeId == 0, "NULL", objProduct.PackagingCodeId)), ", "), " Age_groups_id = "), Interaction.IIf(objProduct.AgeGroupsID == 0, "NULL", objProduct.AgeGroupsID)), ", "), " status = "), objProduct.Status), ", "), " IsDefault = "), objProduct.IsDefault), ", "), " mem_discount_criteria = '"), objProduct.MemberDiscountCriteria), "', "), " custom_discount = "), objProduct.CustomDiscount), ", "), " number_of_pieces = "), objProduct.NumberOfPieces), ", "), " Creation_Date = '"), Strings.Format(objProduct.CreationDate, "yyyy-MM-dd")), "', "), " Product_Thumbnail = '"), objProduct.ProductThumbnail), "', "), " Product_Pic = '"), objProduct.ProductPic), "', "), " subcategory_id = "), Interaction.IIf(objProduct.SubCategoryID == 0, "NULL", objProduct.SubCategoryID)), ", "), " Cost_Type = "), objProduct.CostType), ", "), " IsUserDefine = "), Interaction.IIf(objProduct.IsUserDefine, 1, 0)), ", "), " Other_Code = '"), objProduct.OtherCode), "', "), " Pur_Con_Unit = "), objProduct.PurConUnit), ", "), " Pur_Con_factor = "), objProduct.PurConFactor), ", "), " Tax_At_Retail_Price = "), Interaction.IIf(objProduct.TaxAtRetailPrice, 1, 0)), ", "), " Sale_Tax = "), objProduct.SaleTax), ", "), " Barcode_Print = "), Interaction.IIf(objProduct.BarcodePrint, 1, 0)), ", "), " vat = "), objProduct.VAT), ", "), " vat_type = '"), objProduct.VATType), "',"), " FloatingPrice = "), Convert.ToByte(objProduct.FloatingPrice)), ","), " SalesTaxCodeID = "), objProduct.SaleTaxCodeID), ","), " CurrencyID = "), objProduct.CurrencyID), ","), " EditedBy = "), objProduct.EditedBy), ","), " EditedDate  = '"), objProduct.EditedDate.ToString("yyyy-MM-dd hh:mm:ss tt")), "' ,"), " InternalComments = N'"), objProduct.InternalComments.Replace("'", "''")), "' "), " , Allow_Below_Cost = "), Interaction.IIf(objProduct.AllowBelowCost, 1, 0)), " "), " , Allow_Price_Change = "), Interaction.IIf(objProduct.AllowPriceChange, 1, 0)), " "), " , HSCode = '"), objProduct.HSCode), "', RFIDProduct = "), Interaction.IIf(objProduct.RFIDEnabled, 1, 0)), " , iswebitem="), Interaction.IIf(objProduct.isWebItem, 1, 0)), " "), " , NotForDiscount = "), Interaction.IIf(objProduct.ItemNotForDiscount, 1, 0)), " "), Interaction.IIf(!objProduct.isWebItem, " , OnlineProductId = NULL ", " ")), " "), " WHERE product_id = "), objProduct.ProductID));
				string commandText = text;
				long RecrodAffected = 0L;
				Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected));
				if (objProduct.DeleteSizeIDs.Length > 0)
				{
					string[] array = objProduct.DeleteSizeIDs.Split(',');
					int num = array.Length - 1;
					int num2 = 0;
					while (true)
					{
						int num3 = num2;
						int num4 = num;
						if (num3 > num4)
						{
							break;
						}
						if (CanRemoveSize(sqlTransaction, objProduct.ProductID, Conversions.ToInteger(array[num2])))
						{
							DeleteSKU(sqlTransaction, objProduct.ProductID, Conversions.ToInteger(array[num2]), 0L);
						}
						num2++;
					}
				}
				if (objProduct.DeleteCombinationIDs.Length > 0)
				{
					string[] array2 = objProduct.DeleteCombinationIDs.Split(',');
					int num5 = array2.Length - 1;
					int num6 = 0;
					while (true)
					{
						int num7 = num6;
						int num4 = num5;
						if (num7 > num4)
						{
							break;
						}
						if (CanRemoveCombination(sqlTransaction, objProduct.ProductID, Conversions.ToInteger(array2[num6])))
						{
							DeleteSKU(sqlTransaction, objProduct.ProductID, 0L, Conversions.ToInteger(array2[num6]));
						}
						num6++;
					}
				}
				FormName = objProduct.ActivityLog.Source;
				SaveSKUs(sqlTransaction, objProduct, "Update", FormName);
				string commandText2 = "SELECT isAssortmentEnabled FROM tblDefLineItems WHERE line_item_id = " + Conversions.ToString(objProduct.LineItemID);
				bool flag = Conversions.ToBoolean(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText2, null));
				if (!flag & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f"), "1", TextCompare: true) == 0))
				{
					ModifyReOrderLevel(sqlTransaction, objProduct.ReOrderLevel, "Update");
				}
				objProduct.ActivityLog.SQLType = "UPDATE";
				objProduct.ActivityLog.TableName = "tblDefProducts";
				objProduct.ActivityLog.SQL = text;
				objProduct.ActivityLog.ShopID = -1;
				UtilityDAL.BuildSQLLog(objProduct.ActivityLog, sqlTransaction);
				text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("update tbldefproducts set  line_item_id = " + Conversions.ToString(objProduct.LineItemID), ", "), " item_name = '"), objProduct.ItemName.Replace("'", "\\'")), "', "), " sort_order = "), Conversions.ToString(objProduct.SortOrder)), ","), " category_id = "), Interaction.IIf(objProduct.CategoryID == 0, "null", objProduct.CategoryID)), ", "), " gender = "), objProduct.Gender), ", "), " average_cost = "), objProduct.AverageCost), ","), " product_life_type = "), objProduct.ProductLifeType), ","), " calendar_season_id = "), Interaction.IIf(objProduct.CalendarSeasonID == 0, "null", objProduct.CalendarSeasonID)), ", "), " technical_details = '"), objProduct.TechnicalDetails.Replace("'", "\\'")), "', "), " supplier_id = "), Interaction.IIf(objProduct.SupplierID == 0, "null", objProduct.SupplierID)), ", "), " basic_designed = "), objProduct.BasicDesigned), ", "), " value_addition_by_id = "), Interaction.IIf(objProduct.ValueAdditionByID == 0, "null", objProduct.ValueAdditionByID)), ", "), " product_group_id = "), Interaction.IIf(objProduct.ProductGroupID == 0, "null", objProduct.ProductGroupID)), ", "), " acquire_type = "), Interaction.IIf(objProduct.AcquireType == 0, "null", objProduct.AcquireType)), ", "), " manufacture_type = "), Interaction.IIf(objProduct.ManufactureType == 0, "null", objProduct.ManufactureType)), ", "), " purchase_type = "), objProduct.PurchaseType), ", "), " packaging_code_id = "), Interaction.IIf(objProduct.PackagingCodeId == 0, "null", objProduct.PackagingCodeId)), ", "), " age_groups_id = "), Interaction.IIf(objProduct.AgeGroupsID == 0, "null", objProduct.AgeGroupsID)), ", "), " status = "), objProduct.Status), ", "), " isdefault = "), objProduct.IsDefault), ", "), " mem_discount_criteria = '"), objProduct.MemberDiscountCriteria), "', "), " custom_discount = "), objProduct.CustomDiscount), ", "), " number_of_pieces = "), objProduct.NumberOfPieces), ", "), " creation_date = '"), Strings.Format(objProduct.CreationDate, "yyyy-mm-dd hh:mm:ss")), "', "), " product_thumbnail = '"), objProduct.ProductThumbnail), "', "), " product_pic = '"), objProduct.ProductPic), "', "), " subcategory_id = "), Interaction.IIf(objProduct.SubCategoryID == 0, "null", objProduct.SubCategoryID)), ", "), " cost_type = "), objProduct.CostType), ", "), " isuserdefine = "), Interaction.IIf(objProduct.IsUserDefine, 1, 0)), ", "), " other_code = '"), objProduct.OtherCode), "', "), " pur_con_unit = "), objProduct.PurConUnit), ", "), " pur_con_factor = "), objProduct.PurConFactor), ", "), " tax_at_retail_price = "), Interaction.IIf(objProduct.TaxAtRetailPrice, 1, 0)), ", "), " sale_tax = "), objProduct.SaleTax), ", "), " barcode_print = "), Interaction.IIf(objProduct.BarcodePrint, 1, 0)), ", "), " vat = "), objProduct.VAT), ", "), " vat_type = '"), objProduct.VATType), "',"), " floatingprice = "), Convert.ToByte(objProduct.FloatingPrice)), ","), " salestaxcodeid = "), objProduct.SaleTaxCodeID), ","), " currencyid = "), objProduct.CurrencyID), ","), " editedby = "), objProduct.EditedBy), ","), " editeddate  = '"), objProduct.EditedDate.ToString("yyyy-MM-dd hh:mm:ss")), "' "), " , NotForDiscount = "), objProduct.ItemNotForDiscount), " "), " where product_id  = "), objProduct.ProductID), " and candela_client_id = "), global::Utility.Utility.gintWebStoreID));
				objProduct.ActivityLog.SQLType = "UPDATE";
				objProduct.ActivityLog.TableName = "tblDefProducts";
				objProduct.ActivityLog.SQL = text;
				objProduct.ActivityLog.ShopID = -1;
				UtilityDAL.BuildSQLLogForWebstore(objProduct.ActivityLog, sqlTransaction);
				objProduct.ActivityLog.FormAction = "Update";
				objProduct.ActivityLog.LogRef = Conversions.ToString(objProduct.ProductID);
				objProduct.ActivityLog.RefType = "Product ID";
				UtilityDAL.BuildActivityLog(objProduct.ActivityLog, sqlTransaction);
				sqlTransaction.Commit();
				string left = Strings.Right(global::Utility.Utility.GetSystemConfigurationValue("OnlineRegistrationKey"), 5);
				string systemConfigurationValue = global::Utility.Utility.GetSystemConfigurationValue("HMSIntegration");
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, systemConfigurationValue, TextCompare: true) == 0)
				{
					string systemConfigurationValue2 = global::Utility.Utility.GetSystemConfigurationValue("HMSBearerToken");
					string productCode = objProduct.ProductCode;
					decimal num8 = new decimal(objProduct.Price);
					HttpClient httpClient = new HttpClient();
					ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
					object result = default(object);
					try
					{
						HttpRequestMessage httpRequestMessage = new HttpRequestMessage(HttpMethod.Post, "https://apis.sihs.org.pk/api/FZDAPI/UpdateProduct?ProductCode='" + productCode + "'&NewPrice=" + Conversions.ToString(num8) + "");
						httpRequestMessage.Headers.Authorization = new AuthenticationHeaderValue("Bearer", systemConfigurationValue2);
						result = httpClient.SendAsync(httpRequestMessage).GetAwaiter().GetResult();
						NewLateBinding.LateCall(result, null, "EnsureSuccessStatusCode", new object[0], null, null, null, IgnoreReturn: true);
					}
					catch (Exception ex)
					{
						ProjectData.SetProjectError(ex);
						Exception ex2 = ex;
						SqlConnection sqlConnection2 = new SqlConnection(SQLHelper.CON_STR);
						sqlConnection2.Open();
						SqlTransaction sqlTransaction2 = sqlConnection2.BeginTransaction();
						string empty = string.Empty;
						try
						{
							empty = "insert into tblIntegrationErrorLog (TableName,TableId,ShopId,Message,CandelaMessage,RequestData,RequestTime,ResponseTime,IsFixed,TimeStamp,LastTimeSynced) values('" + productCode + "'," + Conversions.ToString(objProduct.ProductID) + "," + Conversions.ToString(global::Utility.Utility.gobjUserShopID) + ",'" + ((HttpResponseMessage)result).ReasonPhrase + "','Error in Syncing Product','" + productCode + "','" + Conversions.ToString(DateTime.Now) + "','" + Conversions.ToString(DateTime.Now) + "',0,'" + Conversions.ToString(DateTime.Now) + "','" + Conversions.ToString(DateTime.Now) + "')";
							string commandText3 = empty;
							RecrodAffected = 0L;
							SQLHelper.ExecuteNonQuery(sqlTransaction2, CommandType.Text, commandText3, null, ref RecrodAffected);
							sqlTransaction2.Commit();
						}
						catch (Exception ex3)
						{
							ProjectData.SetProjectError(ex3);
							Exception ex4 = ex3;
							sqlTransaction2.Rollback();
							ProjectData.ClearProjectError();
						}
						finally
						{
							sqlConnection2.Close();
						}
						ProjectData.ClearProjectError();
					}
				}
				return true;
			}
			catch (Exception ex5)
			{
				ProjectData.SetProjectError(ex5);
				Exception ex6 = ex5;
				sqlTransaction.Rollback();
				throw ex6;
			}
			finally
			{
				sqlConnection.Close();
			}
		}
	}

	public bool UpdateProductInformation(List<Product> objProductlist, string UpdateRetailPrice, bool blnAssortmentEnabled = false)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		checked
		{
			try
			{
				frmProgressBar_Dynamic frmProgressBar_Dynamic2 = (frmProgressBar_Dynamic)global::Utility.Utility.ShowProgressBar_Dynamic("frmUpdateProductInformation", objProductlist.Count, "Updating Grid");
				frmProgressBar_Dynamic2.Show();
				Application.DoEvents();
				Application.DoEvents();
				foreach (Product item in objProductlist)
				{
					frmProgressBar_Dynamic2.PB.Value++;
					Application.DoEvents();
					Application.DoEvents();
					Application.DoEvents();
					Application.DoEvents();
					Application.DoEvents();
					Application.DoEvents();
					string text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat("UPDATE tblDefProducts SET  item_name = N'" + item.ItemName.Replace("'", "''"), "', "), " category_id = "), Interaction.IIf(item.CategoryID == 0, "NULL", item.CategoryID)), ", "), " Gender = "), item.Gender), ", "), " product_life_type = "), item.ProductLifeType), ","), " calendar_season_id = "), Interaction.IIf(item.CalendarSeasonID == 0, "NULL", item.CalendarSeasonID)), ", "), " Technical_details = N'"), item.TechnicalDetails.Replace("'", "''")), "', "), " supplier_id = "), Interaction.IIf(item.SupplierID == 0, "NULL", item.SupplierID)), ", "), " Value_addition_by_ID = "), Interaction.IIf(item.ValueAdditionByID == 0, "NULL", item.ValueAdditionByID)), ", "), " Product_group_id = "), Interaction.IIf(item.ProductGroupID == 0, "NULL", item.ProductGroupID)), ", "), " Acquire_type = "), Interaction.IIf(item.AcquireType == 0, "NULL", item.AcquireType)), ", "), " Manufacture_type = "), Interaction.IIf(item.ManufactureType == 0, "NULL", item.ManufactureType)), ", "), " Purchase_type = "), item.PurchaseType), ", "), " Packaging_code_id = "), Interaction.IIf(item.PackagingCodeId == 0, "NULL", item.PackagingCodeId)), ", "), " Age_groups_id = "), Interaction.IIf(item.AgeGroupsID == 0, "NULL", item.AgeGroupsID)), ", "), " subcategory_id = "), Interaction.IIf(item.SubCategoryID == 0, "NULL", item.SubCategoryID)), ", "), " Cost_Type = "), item.CostType), ", "), " IsUserDefine = "), Interaction.IIf(item.IsUserDefine, 1, 0)), ", "), " Other_Code = '"), item.OtherCode), "', "), " HSCode = '"), item.HSCode), "', "), " Pur_Con_Unit = "), item.PurConUnit), ", "), " Pur_Con_factor = "), item.PurConFactor), ", "), " Tax_At_Retail_Price = "), Interaction.IIf(item.TaxAtRetailPrice, 1, 0)), ", "), " Sale_Tax = "), item.SaleTax), ", "), " Barcode_Print = "), Interaction.IIf(item.BarcodePrint, 1, 0)), ", "), " vat = "), item.VAT), ", "), " sort_order = "), item.SortOrder), ", "), " vat_type = '"), item.VATType), "',"), " FloatingPrice = "), Interaction.IIf(item.FloatingPrice, 1, 0)), ", "), " CurrencyID = "), item.CurrencyID), ", "), " SalesTaxCodeID = "), item.SaleTaxCodeID), ","), "product_pic = '"), item.ProductPic), "',"), "product_thumbnail = '"), item.ProductThumbnail), "', "), " EditedBy = "), item.EditedBy), ","), " EditedDate  = '"), item.EditedDate.ToString("yyyy-MM-dd hh:mm:ss tt")), "' "), " , Allow_Below_Cost = "), Interaction.IIf(item.AllowBelowCost, 1, 0)), " "), " , Allow_Price_Change = "), Interaction.IIf(item.AllowPriceChange, 1, 0)), " "), " , iswebitem = "), Interaction.IIf(item.isWebItem, 1, 0)), " , RFIDProduct = "), Interaction.IIf(item.RFIDEnabled, 1, 0)), "  "), " , NotForDiscount = "), Interaction.IIf(item.ItemNotForDiscount, 1, 0)), "  "), " WHERE product_id = "), item.ProductID));
					string commandText = text;
					long RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
					item.ActivityLog.SQLType = "UPDATE";
					item.ActivityLog.TableName = "tblDefProducts";
					item.ActivityLog.SQL = text;
					item.ActivityLog.ShopID = -1;
					item.ActivityLog.Source = "Update Product info.";
					UtilityDAL.BuildSQLLog(item.ActivityLog, sqlTransaction);
					text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat("update tbldefproducts set  item_name = '" + item.ItemName.Replace("'", "\\'"), "', "), " category_id = "), Interaction.IIf(item.CategoryID == 0, "null", item.CategoryID)), ", "), " gender = "), item.Gender), ", "), " product_life_type = "), item.ProductLifeType), ","), " calendar_season_id = "), Interaction.IIf(item.CalendarSeasonID == 0, "null", item.CalendarSeasonID)), ", "), " technical_details = '"), item.TechnicalDetails.Replace("'", "\\'")), "', "), " supplier_id = "), Interaction.IIf(item.SupplierID == 0, "null", item.SupplierID)), ", "), " value_addition_by_id = "), Interaction.IIf(item.ValueAdditionByID == 0, "null", item.ValueAdditionByID)), ", "), " product_group_id = "), Interaction.IIf(item.ProductGroupID == 0, "null", item.ProductGroupID)), ", "), " acquire_type = "), Interaction.IIf(item.AcquireType == 0, "null", item.AcquireType)), ", "), " manufacture_type = "), Interaction.IIf(item.ManufactureType == 0, "null", item.ManufactureType)), ", "), " purchase_type = "), item.PurchaseType), ", "), " packaging_code_id = "), Interaction.IIf(item.PackagingCodeId == 0, "null", item.PackagingCodeId)), ", "), " age_groups_id = "), Interaction.IIf(item.AgeGroupsID == 0, "null", item.AgeGroupsID)), ", "), " subcategory_id = "), Interaction.IIf(item.SubCategoryID == 0, "null", item.SubCategoryID)), ", "), " cost_type = "), item.CostType), ", "), " isuserdefine = "), Interaction.IIf(item.IsUserDefine, 1, 0)), ", "), " other_code = '"), item.OtherCode), "', "), " pur_con_unit = "), item.PurConUnit), ", "), " pur_con_factor = "), item.PurConFactor), ", "), " tax_at_retail_price = "), Interaction.IIf(item.TaxAtRetailPrice, 1, 0)), ", "), " sale_tax = "), item.SaleTax), ", "), " barcode_print = "), Interaction.IIf(item.BarcodePrint, 1, 0)), ", "), " vat = "), item.VAT), ", "), " sort_order = "), item.SortOrder), ", "), " vat_type = '"), item.VATType), "',"), " floatingprice = "), Interaction.IIf(item.FloatingPrice, 1, 0)), ", "), " currencyid = "), item.CurrencyID), ", "), " salestaxcodeid = "), item.SaleTaxCodeID), ","), "product_pic = '"), item.ProductPic), "',"), "product_thumbnail = '"), item.ProductThumbnail), "', "), " editedby = "), item.EditedBy), ","), " editeddate  = '"), item.EditedDate.ToString("yyyy-MM-dd hh:mm:ss")), "', "), " iswebitem = "), Interaction.IIf(item.isWebItem, 1, 0)), " "), " NotForDiscount = "), Interaction.IIf(item.ItemNotForDiscount, 1, 0)), " "), " where product_id  = "), item.ProductID), " and  candela_client_id = "), global::Utility.Utility.gintWebStoreID));
					item.ActivityLog.SQLType = "UPDATE";
					item.ActivityLog.TableName = "tblDefProducts";
					item.ActivityLog.SQL = text;
					item.ActivityLog.ShopID = -1;
					item.ActivityLog.Source = "Update Product info.";
					UtilityDAL.BuildSQLLogForWebstore(item.ActivityLog, sqlTransaction);
					Application.DoEvents();
					Application.DoEvents();
					if (!blnAssortmentEnabled)
					{
						text = "UPDATE tblProductItem SET  WholeSalePrice = " + Conversions.ToString(item.WholeSalePrice) + "  WHERE product_item_id = " + Conversions.ToString(item.ProductItemId);
						string commandText2 = text;
						RecrodAffected = 0L;
						SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected);
						item.ActivityLog.SQLType = "UPDATE";
						item.ActivityLog.TableName = "tblProductItem";
						item.ActivityLog.SQL = text;
						item.ActivityLog.ShopID = -1;
						item.ActivityLog.Source = "Update Product info.";
						UtilityDAL.BuildSQLLogForWebstore(item.ActivityLog, sqlTransaction);
						Application.DoEvents();
						Application.DoEvents();
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(UpdateRetailPrice, "False", TextCompare: true) == 0)
						{
							string text2 = "";
							text2 = "UPDATE tblDefProductPrice SET  product_price = " + Conversions.ToString(item.Price) + " ,syncdate=getdate() WHERE product_item_id = " + Conversions.ToString(item.ProductItemId) + "  and end_date is null ";
							string commandText3 = text2;
							RecrodAffected = 0L;
							SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText3, null, ref RecrodAffected);
							item.ActivityLog.SQLType = "UPDATE";
							item.ActivityLog.TableName = "tblDefProductPrice";
							item.ActivityLog.SQL = text2;
							item.ActivityLog.ShopID = -1;
							item.ActivityLog.Source = "Update Product info.";
							UtilityDAL.BuildSQLLog(item.ActivityLog, sqlTransaction);
							text2 = "update tbldefproductprice set  product_price = " + Conversions.ToString(item.Price) + "  where product_item_id = " + Conversions.ToString(item.ProductItemId) + "  and end_date is null and candela_client_id = " + Conversions.ToString(global::Utility.Utility.gintWebStoreID);
							item.ActivityLog.SQLType = "UPDATE";
							item.ActivityLog.TableName = "tblDefProductPrice";
							item.ActivityLog.SQL = text2;
							item.ActivityLog.ShopID = -1;
							item.ActivityLog.Source = "Update Product info.";
							UtilityDAL.BuildSQLLogForWebstore(item.ActivityLog, sqlTransaction);
						}
					}
					Application.DoEvents();
					Application.DoEvents();
					item.ActivityLog.FormAction = "Update";
					item.ActivityLog.LogRef = Conversions.ToString(item.ProductID);
					item.ActivityLog.RefType = "Product ID";
					item.ActivityLog.Source = "Update Product info.";
					UtilityDAL.BuildActivityLog(item.ActivityLog, sqlTransaction);
					if (!item.isWebItem)
					{
						continue;
					}
					text = "  select   'replace into  tbldefproducts (product_id ,  line_item_id, item_name , sort_order,  category_id , gender,average_cost,product_life_type,product_code,product_number,calendar_season_id,technical_details,supplier_id,basic_designed,value_addition_by_id,product_group_id,acquire_type,manufacture_type,purchase_type,packaging_code_id,age_groups_id,status,isdefault,mem_discount_criteria,custom_discount, number_of_pieces, creation_date, product_thumbnail, product_pic,subcategory_id, cost_type, isuserdefine, other_code, pur_con_unit, pur_con_factor, tax_at_retail_price, sale_tax, barcode_print,vat,vat_type,floatingprice,currencyid,salestaxcodeid,enteredby,entereddate,editedby,editeddate,internalcomments,allow_below_cost,allow_price_change,iswebitem,hscode,candela_client_id )   values( '+  convert(varchar(30) , product_id) + ',' +   convert(varchar(30) , line_item_id)  + '     , '+    case when (item_name is null ) then   '  null '  else + ''''+ replace(convert(varchar(30) , item_name ),'''','\\''')+ '''' end + ' , ' + isnull(convert ( varchar (100) , sort_order ),'null') + ',' + isnull(convert ( varchar (100) , category_id ),'null') + ' ,'+    case when (gender is null ) then   '  null '  else + ''''+ convert(varchar(30) , gender )+ '''' end + ' , ' + isnull(convert ( varchar (100) , average_cost ),'null') + ','+    case when (product_life_type is null ) then   '  null '  else + ''''+ convert(varchar(30) , product_life_type )+ '''' end + ',''' + product_code + ''',''' + product_number + ''',' + isnull(convert ( varchar (100) , calendar_season_id ),'null') + '  , '+    case when (technical_details is null ) then   '  null '  else + ''''+ replace(convert(varchar(30) , technical_details ),'''','\\''')+ '''' end + ', ' + isnull(convert ( varchar (100) , supplier_id ),'null') + ','+    case when (basic_designed is null ) then   '  null '  else + ''''+ convert(varchar(30) , basic_designed )+ '''' end + '     ,' + isnull(convert ( varchar (100) , value_addition_by_id ),'null') + ',  ' + isnull(convert ( varchar (100) , product_group_id ),'null') + ' ,'+    case when (acquire_type is null ) then   '  null '  else + ''''+ convert(varchar(30) , acquire_type )+ '''' end + '  ,'+    case when (manufacture_type is null ) then   '  null '  else + ''''+ convert(varchar(30) , manufacture_type )+ '''' end + ','+    case when (purchase_type is null ) then   '  null '  else + ''''+ convert(varchar(30) , purchase_type )+ '''' end + '   , ' + isnull(convert ( varchar (100) , packaging_code_id ),'null') + ',' + isnull(convert ( varchar (100) , age_groups_id ),'null') + ',' + isnull(convert ( varchar (100) , status ),'null') + ',    ' + isnull(convert ( varchar (100) , isdefault ),'null') + ','+    case when (mem_discount_criteria is null ) then   '  null '  else + ''''+ convert(varchar(30) , mem_discount_criteria )+ '''' end + ',' + isnull(convert ( varchar (100) , custom_discount ),'null') + ',    ' + isnull(convert ( varchar (100) , number_of_pieces ),'null') + ','+    case when (creation_date is null ) then   '  null '  else + ''''+ convert(varchar(30) , creation_date,121 )+ '''' end + ', '+    case when (product_thumbnail is null ) then   '  null '  else + ''''+ convert(varchar(30) , product_thumbnail )+ '''' end + ',   '+    case when (product_pic is null ) then   '  null '  else + ''''+ convert(varchar(30) , product_pic )+ '''' end + ', ' + isnull(convert ( varchar (100) , subcategory_id ),'null') + ',     '+    case when (cost_type is null ) then   '  null '  else + ''''+ convert(varchar(30) , cost_type )+ '''' end + ',  '+    case when (isuserdefine is null ) then   '  null '   else  convert(varchar(30) , isuserdefine )  end + ','+    case when (other_code is null ) then   '  null '  else + ''''+ convert(varchar(30) , other_code )+ '''' end + ',' + isnull(convert ( varchar (100) , pur_con_unit ),'null') + ',   ' + isnull(convert ( varchar (100) , pur_con_factor ),'null') + ','+    case when (tax_at_retail_price is null ) then   '  null '   else  convert(varchar(30) , tax_at_retail_price )  end + ',' + isnull(convert ( varchar (100) , sale_tax ),'null') + ',  '+    case when (barcode_print is null ) then   '  null '   else  convert(varchar(30) , barcode_print )  end + ',' + isnull(convert ( varchar (100) , vat ),'null') + ','+    case when (vat_type is null ) then   '  null '  else + ''''+ convert(varchar(30) , vat_type )+ '''' end + ',   '+    case when (floatingprice is null ) then   '  null '   else  convert(varchar(30) , floatingprice )  end + ',' + isnull(convert ( varchar (100) , currencyid ),'null') + ', ' + isnull(convert ( varchar (100) , salestaxcodeid ),'null') + ', ' + isnull(convert ( varchar (100) , enteredby ),'null') + ','+    case when (entereddate is null ) then   '  null '  else + ''''+ convert(varchar(30) , entereddate,121 )+ '''' end + ', ' + isnull(convert ( varchar (100) , editedby ),'null') + ', '+    case when (editeddate is null ) then   '  null '  else + ''''+ convert(varchar(30) , editeddate,121 )+ '''' end + ' , '+    case when (internalcomments is null ) then   '  null '  else + ''''+ replace(convert(varchar(30) , internalcomments ),'''','\\''')+ '''' end + ', '+    case when (allow_below_cost is null ) then   '  null '   else  convert(varchar(30) , allow_below_cost )  end + ','+    case when (allow_price_change is null ) then   '  null '   else  convert(varchar(30) , allow_price_change )  end + ',  '+    case when (iswebitem is null ) then   '  null '   else  convert(varchar(30) , iswebitem )  end + ' ,'+    case when (hscode is null ) then   '  null '  else + ''''+ convert(varchar(30) , hscode )+ '''' end + '," + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + ") ' from tbldefproducts where product_id  =  " + Conversions.ToString(item.ProductID) + " ";
					DataTable dataTable = new DALReports().GetDataTable(text, sqlTransaction);
					item.ActivityLog.SQLType = "INSERT";
					item.ActivityLog.TableName = "tblDefProducts";
					item.ActivityLog.SQL = Conversions.ToString(dataTable.Rows[0][0]);
					item.ActivityLog.ShopID = -1;
					item.ActivityLog.Source = "Update Product info.";
					UtilityDAL.BuildSQLLogForWebstore(item.ActivityLog, sqlTransaction);
					if (blnAssortmentEnabled)
					{
						continue;
					}
					text = "  select   'replace into tblproductitem (product_item_id ,  product_id, size_id , avg_cost_price , customerskucode,combinition_id,customerskucode2,customerskucode3,customerskucode4,customerskucode5,candela_client_id )   values('+  convert(varchar(30) , product_item_id) + ', '+  convert(varchar(30) , product_id) + ','+  convert(varchar(30) , size_id) + ' , ' + isnull(convert ( varchar (100) , avg_cost_price ),'null') + ','+    case when (customerskucode is null ) then   '  null '  else + ''''+ convert(varchar(30) , customerskucode )+ '''' end + ',' + isnull(convert ( varchar (100) , combinition_id ),'null') + ','+    case when (customerskucode2 is null ) then   '  null '  else + ''''+ convert(varchar(30) , customerskucode2 )+ '''' end + ','+    case when (customerskucode3 is null ) then   '  null '  else + ''''+ convert(varchar(30) , customerskucode3 )+ '''' end + ', '+    case when (customerskucode4 is null ) then   '  null '  else + ''''+ convert(varchar(30) , customerskucode4 )+ '''' end + ', '+    case when (customerskucode5 is null ) then   '  null '  else + ''''+ convert(varchar(30) , customerskucode5 )+ '''' end + ' ," + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + " ) ' from tblproductitem where product_item_id  =  " + Conversions.ToString(item.ProductItemId) + "";
					DataTable dataTable2 = new DALReports().GetDataTable(text, sqlTransaction);
					item.ActivityLog.SQLType = "INSERT";
					item.ActivityLog.TableName = "tblProductItem";
					item.ActivityLog.SQL = Conversions.ToString(dataTable2.Rows[0][0]);
					item.ActivityLog.ShopID = -1;
					item.ActivityLog.Source = "Update Product info.";
					UtilityDAL.BuildSQLLogForWebstore(item.ActivityLog, sqlTransaction);
					string strSql = " Select product_price_id FROM tblDefProductPrice where product_item_id = " + Conversions.ToString(item.ProductItemId) + " ";
					DataTable dataTable3 = new DALReports().GetDataTable(strSql, sqlTransaction);
					foreach (DataRow row in dataTable3.Rows)
					{
						text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat("  select   'replace into tbldefproductprice (product_price_id ,  product_price,start_date,end_date,readonly , product_item_id,candela_client_id )   values('+  convert(varchar(30) , product_price_id) + ',  ' + isnull(convert ( varchar (100) , product_price ),'null') + ', '+    case when (start_date is null ) then   '  null '  else + ''''+ convert(varchar(30) , start_date,121 )+ '''' end + ', '+    case when (end_date is null ) then   '  null '  else + ''''+ convert(varchar(30) , end_date,121 )+ '''' end + ','+    case when (readonly is null ) then   '  null '  else + ''''+ convert(varchar(30) , readonly )+ '''' end + ' ,'+  convert(varchar(30) , product_item_id) + ' ," + Conversions.ToString(global::Utility.Utility.gintWebStoreID), " ) '"), " from tbldefproductprice where product_price_id  =  "), row["product_price_id"]), ""));
						DataTable dataTable4 = new DALReports().GetDataTable(text, sqlTransaction);
						if (dataTable4 != null && dataTable4.Rows.Count > 0)
						{
							item.ActivityLog.SQLType = "INSERT";
							item.ActivityLog.TableName = "tblDefProductPrice";
							item.ActivityLog.SQL = Conversions.ToString(dataTable4.Rows[0][0]);
							item.ActivityLog.ShopID = -1;
							item.ActivityLog.Source = "Update Product info.";
							UtilityDAL.BuildSQLLogForWebstore(item.ActivityLog, sqlTransaction);
						}
					}
					string strSql2 = " Select discount_product_id FROM tblDefDiscountProducts where product_item_id = " + Conversions.ToString(item.ProductItemId) + " ";
					DataTable dataTable5 = new DALReports().GetDataTable(strSql2, sqlTransaction);
					foreach (DataRow row2 in dataTable5.Rows)
					{
						text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat("  select   'replace into tbldefdiscountproducts (discount_product_id , discount_id,discount,discount_type,product_item_id,disccategory,candela_client_id)   values('+  convert(varchar(30) , discount_product_id) + ','+  convert(varchar(30) , discount_id) + ' , ' + isnull(convert ( varchar (100) , discount ),'null') + ', '+    case when (discount_type is null ) then   '  null '  else + ''''+ convert(varchar(30) , discount_type )+ '''' end + ' ,'+  convert(varchar(30) , product_item_id) + ' , '+    case when (disccategory is null ) then   '  null '  else + ''''+ convert(varchar(30) , disccategory )+ '''' end + ' ," + Conversions.ToString(global::Utility.Utility.gintWebStoreID), ") '"), " from tbldefdiscountproducts where discount_product_id  =  "), row2["discount_product_id"]), ""));
						DataTable dataTable6 = new DALReports().GetDataTable(text, sqlTransaction);
						if (dataTable6 != null && dataTable6.Rows.Count > 0)
						{
							item.ActivityLog.SQLType = "INSERT";
							item.ActivityLog.TableName = "tblDefDiscountProducts";
							item.ActivityLog.SQL = Conversions.ToString(dataTable6.Rows[0][0]);
							item.ActivityLog.ShopID = -1;
							item.ActivityLog.Source = "Update Product info.";
							UtilityDAL.BuildSQLLogForWebstore(item.ActivityLog, sqlTransaction);
						}
					}
					string strSql3 = " Select shop_inventory_id FROM tblShopProductInventory where product_item_id = " + Conversions.ToString(item.ProductItemId) + " ";
					DataTable dataTable7 = new DALReports().GetDataTable(strSql3, sqlTransaction);
					foreach (DataRow row3 in dataTable7.Rows)
					{
						text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat("  select   'replace into tblshopproductinventory (shop_inventory_id ,shop_id,quantity,product_item_id,closing_inv,candela_client_id)   values('+  convert(varchar(30) , shop_inventory_id) + ','+  convert(varchar(30) , shop_id) + ' , ' + isnull(convert ( varchar (100) , quantity ),'null') + ', '+  convert(varchar(30) , product_item_id) + ' , ' + isnull(convert ( varchar (100) , closing_inv ),'null') + ' ," + Conversions.ToString(global::Utility.Utility.gintWebStoreID), ") '"), " from tblshopproductinventory where shop_inventory_id  =  "), row3["shop_inventory_id"]), ""));
						DataTable dataTable8 = new DALReports().GetDataTable(text, sqlTransaction);
						if (dataTable8 != null && dataTable8.Rows.Count > 0)
						{
							item.ActivityLog.SQLType = "INSERT";
							item.ActivityLog.TableName = "tblShopProductInventory";
							item.ActivityLog.SQL = Conversions.ToString(dataTable8.Rows[0][0]);
							item.ActivityLog.ShopID = -1;
							item.ActivityLog.Source = "Update Product info.";
							UtilityDAL.BuildSQLLogForWebstore(item.ActivityLog, sqlTransaction);
						}
					}
				}
				frmProgressBar_Dynamic2.lblStatus.Text = "Grid Filing completed";
				frmProgressBar_Dynamic2.Dispose();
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

	public int Get_ProductITem(int Product_ID, int Size_Id, int Color_Id)
	{
		try
		{
			string strSql = " Select product_item_id FROM tblProductItem where Product_ID = " + Conversions.ToString(Product_ID) + " And Size_ID = " + Conversions.ToString(Size_Id) + " And Combinition_ID = " + Conversions.ToString(Color_Id) + " ";
			DALReports dALReports = new DALReports();
			DataRow dataRow = dALReports.ReturnDataRow(strSql);
			if (dataRow != null)
			{
				return Conversions.ToInteger(dataRow[0]);
			}
			return 0;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public string Get_ProductID(string strProductCode)
	{
		try
		{
			string strSql = "Select Product_ID from tblDefProducts where product_code = '" + strProductCode + "'";
			DALReports dALReports = new DALReports();
			DataRow dataRow = dALReports.ReturnDataRow(strSql);
			if (dataRow != null)
			{
				return dataRow[0].ToString();
			}
			return Conversions.ToString(0);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public bool Deleted(Product objProduct)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only"), "True", TextCompare: true) == 0) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f"), "1", TextCompare: true) == 0))
			{
				ModifyReOrderLevel(sqlTransaction, objProduct.ReOrderLevel, "Delete");
			}
			string text = "DELETE FROM tblShopProductInventory WHERE product_item_id IN (SELECT product_item_id FROM tblProductItem WHERE product_id = " + Conversions.ToString(objProduct.ProductID) + ")";
			string commandText = text;
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected));
			objProduct.ActivityLog.SQLType = "DELETE";
			objProduct.ActivityLog.TableName = "tblShopProductInventory";
			objProduct.ActivityLog.SQL = text;
			objProduct.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objProduct.ActivityLog, sqlTransaction);
			text = "DELETE FROM tblDefProductInvLevelNBlock WHERE product_item_id IN (SELECT product_item_id FROM tblProductItem WHERE product_id = " + Conversions.ToString(objProduct.ProductID) + ")";
			string commandText2 = text;
			RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected));
			objProduct.ActivityLog.SQLType = "DELETE";
			objProduct.ActivityLog.TableName = "tblDefProductInvLevelNBlock";
			objProduct.ActivityLog.SQL = text;
			objProduct.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objProduct.ActivityLog, sqlTransaction);
			text = "DELETE FROM tblConflictPrevention  WHERE product_price_id IN  (SELECT product_price_id FROM tblDefProductPrice  WHERE product_item_id IN  (SELECT product_item_id FROM tblProductItem  WHERE product_id = " + Conversions.ToString(objProduct.ProductID) + "))";
			string commandText3 = text;
			RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText3, null, ref RecrodAffected));
			text = "DELETE FROM tblConflictPrevention  WHERE product_item_id IN (SELECT product_item_id FROM tblProductItem WHERE product_id = " + Conversions.ToString(objProduct.ProductID) + ")";
			string commandText4 = text;
			RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText4, null, ref RecrodAffected));
			text = "DELETE FROM tblDefProductPrice  WHERE product_item_id IN (SELECT product_item_id FROM tblProductItem WHERE product_id = " + Conversions.ToString(objProduct.ProductID) + ")";
			string commandText5 = text;
			RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText5, null, ref RecrodAffected));
			objProduct.ActivityLog.SQLType = "DELETE";
			objProduct.ActivityLog.TableName = "tblDefProductPrice";
			objProduct.ActivityLog.SQL = text;
			objProduct.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objProduct.ActivityLog, sqlTransaction);
			text = "delete from tbldefproductprice  where product_item_id in (select product_item_id from tblproductitem where candela_client_id = " + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + " and product_id = " + Conversions.ToString(objProduct.ProductID) + ") and candela_client_id = " + Conversions.ToString(global::Utility.Utility.gintWebStoreID);
			objProduct.ActivityLog.SQLType = "DELETE";
			objProduct.ActivityLog.TableName = "tblDefProductPrice";
			objProduct.ActivityLog.SQL = text;
			objProduct.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLogForWebstore(objProduct.ActivityLog, sqlTransaction);
			text = "DELETE FROM tblDefProductAssembly  WHERE Product_Item_ID_Assembly IN (SELECT product_item_id FROM tblProductItem WHERE product_id = " + Conversions.ToString(objProduct.ProductID) + ")";
			string commandText6 = text;
			RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText6, null, ref RecrodAffected));
			objProduct.ActivityLog.SQLType = "DELETE";
			objProduct.ActivityLog.TableName = "tblDefProductAssembly";
			objProduct.ActivityLog.SQL = text;
			objProduct.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objProduct.ActivityLog, sqlTransaction);
			text = "delete from tbldefproductassembly  where product_item_id_assembly IN (SELECT product_item_id FROM tblProductItem WHERE product_id = " + Conversions.ToString(objProduct.ProductID) + ") and  candela_client_id=" + Conversions.ToString(global::Utility.Utility.gintWebStoreID);
			objProduct.ActivityLog.SQLType = "DELETE";
			objProduct.ActivityLog.TableName = "tblDefProductAssembly";
			objProduct.ActivityLog.SQL = text;
			objProduct.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLogForWebstore(objProduct.ActivityLog, sqlTransaction);
			objProduct.ActivityLog.FormAction = "Delete";
			UtilityDAL.BuildActivityLog(objProduct.ActivityLog, sqlTransaction);
			text = "DELETE FROM tblProductAttribute  WHERE productid = " + Conversions.ToString(objProduct.ProductID);
			string commandText7 = text;
			RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText7, null, ref RecrodAffected));
			objProduct.ActivityLog.SQLType = "DELETE";
			objProduct.ActivityLog.TableName = "tblProductAttribute";
			objProduct.ActivityLog.SQL = text;
			objProduct.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objProduct.ActivityLog, sqlTransaction);
			text = "DELETE FROM TblProductItem  WHERE product_id = " + Conversions.ToString(objProduct.ProductID);
			string commandText8 = text;
			RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText8, null, ref RecrodAffected));
			objProduct.ActivityLog.SQLType = "DELETE";
			objProduct.ActivityLog.TableName = "TblProductItem";
			objProduct.ActivityLog.SQL = text;
			objProduct.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objProduct.ActivityLog, sqlTransaction);
			text = "delete from tblproductitem  where product_id = " + Conversions.ToString(objProduct.ProductID) + " and candela_client_id = " + Conversions.ToString(global::Utility.Utility.gintWebStoreID);
			objProduct.ActivityLog.SQLType = "DELETE";
			objProduct.ActivityLog.TableName = "TblProductItem";
			objProduct.ActivityLog.SQL = text;
			objProduct.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLogForWebstore(objProduct.ActivityLog, sqlTransaction);
			text = "DELETE FROM TblDefProducts  WHERE product_id = " + Conversions.ToString(objProduct.ProductID);
			string commandText9 = text;
			RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText9, null, ref RecrodAffected));
			objProduct.ActivityLog.SQLType = "DELETE";
			objProduct.ActivityLog.TableName = "TblDefProducts";
			objProduct.ActivityLog.SQL = text;
			objProduct.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objProduct.ActivityLog, sqlTransaction);
			text = "delete from tbldefproducts  where product_id  = " + Conversions.ToString(objProduct.ProductID) + " and candela_client_id  =  " + Conversions.ToString(global::Utility.Utility.gintWebStoreID);
			objProduct.ActivityLog.SQLType = "DELETE";
			objProduct.ActivityLog.TableName = "TblDefProducts";
			objProduct.ActivityLog.SQL = text;
			objProduct.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLogForWebstore(objProduct.ActivityLog, sqlTransaction);
			objProduct.ActivityLog.FormAction = "Delete";
			objProduct.ActivityLog.LogRef = Conversions.ToString(objProduct.ProductID);
			objProduct.ActivityLog.RefType = "Product ID";
			UtilityDAL.BuildActivityLog(objProduct.ActivityLog, sqlTransaction);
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

	public DataTable GetProductCode(string Product_Code)
	{
		DataTable result = default(DataTable);
		try
		{
			string selectCommandText = "Select Product_Code from tbldefproducts where PRoduct_Code = '" + Product_Code + "'";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetProductList.ToString());
			sqlDataAdapter.Fill(dataTable);
			if (dataTable.Rows.Count > 0)
			{
				result = dataTable;
				return result;
			}
			selectCommandText = "SELECT * FROM tblProductItem WHERE (CustomerSKUCode = '" + Product_Code + "') OR  (CustomerSKUCode2 = '" + Product_Code + "') OR (CustomerSKUCode3 = '" + Product_Code + "') OR  (CustomerSKUCode4 = '" + Product_Code + "') OR (CustomerSKUCode5 = '" + Product_Code + "')";
			sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetProductList.ToString());
			sqlDataAdapter.Fill(dataTable);
			result = dataTable;
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public DataTable GetAllProductsAttributes(string strCondition = "", bool blnAssortmentEnabled = false)
	{
		try
		{
			string text;
			if (!blnAssortmentEnabled)
			{
				text = " SELECT     tblDefProducts.product_id, tblDefProducts.line_item_id, tblDefProducts.Product_code AS [Product Code], tblDefProducts.item_name AS [Product Name],  tblDefProducts.category_id, tblDefProducts.subcategory_id,  tblDefProducts.Gender,  tblDefProducts.calendar_season_id, tblDefProducts.Product_group_id,   tblDefProducts.Age_groups_id,  tblDefProducts.number_of_pieces AS [Style ID], tblDefProducts.Creation_Date AS [Creation Date], tblDefProducts.Basic_designed AS [Design ID],  tblDefProducts.status AS Active, tblProductItem.Avg_Cost_Price [Average Cost],tblDefProductPrice.product_price as [Retial Price],  ISNULL(tblProductItem.WholesalePrice,0) AS [Wholesale Price]  , tblDefProducts.product_life_type, cboProductLifeType.field_name AS [Product Life Type], tblDefProducts.Manufacture_type AS ManufactureTypeID,  ctcManufacturedBy.ENGL_US AS [Manufacture Type], tblDefProducts.Purchase_type AS PurchaseTypeID,  tblDefProducts.Acquire_type AS AcquireTypeID,  tblDefProducts.supplier_id,  tblDefProducts.Packaging_code_id,tblDefProducts.Value_addition_by_ID,  tblDefProducts.Technical_details AS [Technical Details],  tblDefProducts.sort_order AS Sort, tblDefProducts.Cost_Type AS [Cost Type], tblDefProducts.IsUserDefine AS [User Defined],  tblDefProducts.Other_Code AS [Other Code], tblDefProducts.Pur_Con_Unit AS [Purchase Unit ID],  tblDefProducts.Pur_Con_factor AS [Purchase Con.], tblDefProducts.Tax_At_Retail_Price AS [Tax At Retail Price],   tblDefProducts.Sale_Tax AS [Sales Tax], tblDefProducts.Barcode_Print AS [No Barcode],  isnull(tbldefproducts.SalestaxCodeID, 0) As SalesTaxCodeID, tblDefProducts.vat AS VAT,  tblDefProducts.vat_type AS [VAT Type],  tblProductItem.Product_Item_ID as Product_Item_ID, tblDefProducts.FloatingPrice AS [Floating Price], tblDefProducts.CurrencyID AS [Currency ID],  isnull(Allow_Below_Cost,0) as [Below Cost Sale] ,  isnull(Allow_Price_Change,0) as [Allow Price Change] ,  isnull(iswebitem,0) as [Web Item] ,  EnteredUser.user_name AS [Entered By], tblDefProducts.EnteredDate as [Entered Date],   EditedUser.user_name AS [Edited By], tblDefProducts.EditedDate as [Edited Date],  tblDefProducts.product_pic AS [Image],tblDefProducts.product_thumbnail AS [ImageThumbnail],'' AS [ImagePath],  tblDefProducts.RFIDProduct as [RFID Product],tblDefProducts.HSCode as [HSCode], tblDefProducts.NotForDiscount as [Not For Discount] FROM         cboDiscountTypes RIGHT OUTER JOIN  tblDefProducts LEFT OUTER JOIN  cboProductGender ON tblDefProducts.Gender = cboProductGender.Product_Gender_ID LEFT OUTER JOIN  tblDefCategory ON tblDefProducts.category_id = tblDefCategory.category_id LEFT OUTER JOIN  tblDefDefects ON tblDefProducts.subcategory_id = tblDefDefects.defect_id LEFT OUTER JOIN  tblDefCalendarSeasons ON tblDefProducts.calendar_season_id = tblDefCalendarSeasons.calendar_season_id LEFT OUTER JOIN  tblDefProductGroups ON tblDefProducts.Product_group_id = tblDefProductGroups.product_group_id LEFT OUTER JOIN  tblDefAgeGroups ON tblDefProducts.Age_groups_id = tblDefAgeGroups.age_group_id LEFT OUTER JOIN  cboProductLifeType ON tblDefProducts.product_life_type = cboProductLifeType.Product_Life_Type_ID LEFT OUTER JOIN  cboTableCollection ctcManufacturedBy ON tblDefProducts.Manufacture_type = ctcManufacturedBy.CboId AND ctcManufacturedBy.cbotablename = 'cboProductManufacturedBy' LEFT OUTER JOIN  CboTableCollection ctcPurchaseType ON CASE WHEN (tblDefProducts.Purchase_type = '') THEN NULL  ELSE tblDefProducts.Purchase_type END = ctcPurchaseType.CboId and ctcPurchaseType.CboTableName = 'cboProductPurchaseType' LEFT OUTER JOIN  CboTableCollection ctcAcquireType ON CASE WHEN (tblDefProducts.Acquire_type = '') THEN NULL  ELSE dbo.tblDefProducts.Acquire_type END = ctcAcquireType.CboId and ctcAcquireType.CboTableName = 'cboProductAcquireType' LEFT OUTER JOIN  tblDefSuppliers ON tblDefProducts.supplier_id = tblDefSuppliers.supplier_id LEFT OUTER JOIN  tblDefPackagingCodes ON tblDefProducts.Packaging_code_id = tblDefPackagingCodes.packaging_code_id LEFT OUTER JOIN  tblDefProductValueAdditionBy ON tblDefProducts.Value_addition_by_ID = tblDefProductValueAdditionBy.Value_Addition_By_ID INNER JOIN  cboTableCollection ON tblDefProducts.Basic_designed = cboTableCollection.CboID AND cboTableCollection.CboTableName = 'cboDesign' INNER JOIN  tblProductItem INNER JOIN  tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id ON  tblDefProducts.product_id = tblProductItem.Product_ID ON cboDiscountTypes.discount_type_id = tblDefProducts.Pur_Con_Unit  LEFT OUTER JOIN tblsecurityuser EnteredUser on EnteredUser.user_id = tbldefproducts.enteredby  LEFT OUTER JOIN tblsecurityuser EditedUser on EditedUser.user_id = tbldefproducts.editedby ";
				if (strCondition.Trim().Length > 0)
				{
					text = text + " WHERE " + strCondition + "";
				}
				text += " ORDER BY tblDefProducts.sort_order, tblDefProducts.Product_number";
			}
			else
			{
				text = "SELECT     tblDefProducts.product_id, tblDefProducts.line_item_id, tblDefProducts.Product_code AS [Product Code], tblDefProducts.item_name AS [Product Name],  tblDefProducts.category_id, tblDefProducts.subcategory_id,  tblDefProducts.Gender,  tblDefProducts.calendar_season_id, tblDefProducts.Product_group_id,  tblDefProducts.Age_groups_id,  tblDefProducts.number_of_pieces AS [Style ID], tblDefProducts.Creation_Date AS [Creation Date], tblDefProducts.Basic_designed AS [Design ID],  tblDefProducts.status AS Active, tblDefProducts.Average_cost AS [Average Cost],0 as [Retial Price],0 AS [Wholesale Price], tblDefProducts.product_life_type,cboProductLifeType.field_name AS [Product Life Type],  tblDefProducts.Manufacture_type AS ManufactureTypeID,ctcManufacturedBy.ENGL_US AS [Manufacture Type],  tblDefProducts.Purchase_type AS PurchaseTypeID,  tblDefProducts.Acquire_type AS AcquireTypeID,  tblDefProducts.supplier_id,  tblDefProducts.Packaging_code_id, tblDefProducts.Value_addition_by_ID,  tblDefProducts.Technical_details AS [Technical Details],  tblDefProducts.sort_order AS Sort, tblDefProducts.Cost_Type AS [Cost Type], tblDefProducts.IsUserDefine AS [User Defined],  tblDefProducts.Other_Code AS [Other Code], tblDefProducts.Pur_Con_Unit AS [Purchase Unit ID], tblDefProducts.Pur_Con_factor AS [Purchase Con.],  tblDefProducts.Tax_At_Retail_Price AS [Tax At Retail Price],  tblDefProducts.Sale_Tax AS [Sales Tax], tblDefProducts.Barcode_Print AS [No Barcode], isnull(tbldefproducts.SalestaxCodeID, 0) As SalesTaxCodeID,  tblDefProducts.vat AS VAT, tblDefProducts.vat_type AS [VAT Type],  0 as Product_Item_ID,  tblDefProducts.FloatingPrice AS [Floating Price], tblDefProducts.CurrencyID AS [Currency ID],   isnull(Allow_Below_Cost,0) as [Below Cost Sale] ,  isnull(Allow_Price_Change,0) as [Allow Price Change] ,  isnull(iswebitem,0) as [Web Item] ,  EnteredUser.user_name AS [Entered By], tblDefProducts.EnteredDate as [Entered Date],   EditedUser.user_name AS [Edited By], tblDefProducts.EditedDate as [Edited Date], tblDefProducts.product_pic AS [Image],tblDefProducts.product_thumbnail AS [ImageThumbnail],'' AS [ImagePath], tblDefProducts.RFIDProduct as [RFID Product],tblDefProducts.HSCode as [HSCode], tblDefProducts.NotForDiscount as [Not For Discount]  FROM         tblDefProducts LEFT OUTER JOIN  cboProductGender ON tblDefProducts.Gender = cboProductGender.Product_Gender_ID LEFT OUTER JOIN  tblDefCategory ON tblDefProducts.category_id = tblDefCategory.category_id LEFT OUTER JOIN  tblDefDefects ON tblDefProducts.subcategory_id = tblDefDefects.defect_id LEFT OUTER JOIN  tblDefCalendarSeasons ON tblDefProducts.calendar_season_id = tblDefCalendarSeasons.calendar_season_id LEFT OUTER JOIN  tblDefProductGroups ON tblDefProducts.Product_group_id = tblDefProductGroups.product_group_id LEFT OUTER JOIN  tblDefAgeGroups ON tblDefProducts.Age_groups_id = tblDefAgeGroups.age_group_id LEFT OUTER JOIN  cboProductLifeType ON tblDefProducts.product_life_type = cboProductLifeType.Product_Life_Type_ID LEFT OUTER JOIN  cboTableCollection ctcManufacturedBy ON tblDefProducts.Manufacture_type = ctcManufacturedBy.CboId AND ctcManufacturedBy.cbotablename = 'cboProductManufacturedBy' LEFT OUTER JOIN  CboTableCollection ctcPurchaseType ON CASE WHEN (tblDefProducts.Purchase_type = '') THEN NULL  ELSE tblDefProducts.Purchase_type END = ctcPurchaseType.CboId and ctcPurchaseType.CboTableName = 'cboProductPurchaseType' LEFT OUTER JOIN  CboTableCollection ctcAcquireType ON CASE WHEN (tblDefProducts.Acquire_type = '') THEN NULL  ELSE dbo.tblDefProducts.Acquire_type END = ctcAcquireType.CboId and ctcAcquireType.CboTableName = 'cboProductAcquireType' LEFT OUTER JOIN  tblDefSuppliers ON tblDefProducts.supplier_id = tblDefSuppliers.supplier_id LEFT OUTER JOIN  tblDefPackagingCodes ON tblDefProducts.Packaging_code_id = tblDefPackagingCodes.packaging_code_id LEFT OUTER JOIN  tblDefProductValueAdditionBy ON tblDefProducts.Value_addition_by_ID = tblDefProductValueAdditionBy.Value_Addition_By_ID INNER JOIN  cboTableCollection ON tblDefProducts.Basic_designed = cboTableCollection.CboID AND cboTableCollection.CboTableName = 'cboDesign' Left Outer Join  cboDiscountTypes on tblDefProducts.Pur_Con_Unit = cboDiscountTypes.discount_type_id  LEFT OUTER JOIN tblsecurityuser EnteredUser on EnteredUser.user_id = tbldefproducts.enteredby  LEFT OUTER JOIN tblsecurityuser EditedUser on EditedUser.user_id = tbldefproducts.editedby ";
				if (strCondition.Trim().Length > 0)
				{
					text = text + " WHERE  " + strCondition.Replace("AND tblDefProductPrice.end_date Is Null", "");
				}
				text += " ORDER BY tblDefProducts.sort_order, tblDefProducts.Product_number";
			}
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(text, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetProductList.ToString());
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

	public DataTable GetAllAdditionalAttributes(string strCondition = "", bool blnAssortmentEnabled = false)
	{
		try
		{
			string text;
			if (!blnAssortmentEnabled)
			{
				text = " SELECT     tblDefProducts.product_id, tblDefProducts.line_item_id, tblDefProducts.Product_code AS [Product Code], tblDefProducts.item_name AS [Product Name],  tblDefProducts.category_id, tblDefProducts.subcategory_id,  tblDefProducts.Gender,  tblDefProducts.calendar_season_id, tblDefProducts.Product_group_id,   tblDefProducts.Age_groups_id,  tblDefProducts.number_of_pieces AS [Style ID], tblDefProducts.Creation_Date AS [Creation Date], tblDefProducts.Basic_designed AS [Design ID],  tblDefProducts.status AS Active, tblProductItem.Avg_Cost_Price [Average Cost],tblDefProductPrice.product_price as [Retial Price],  ISNULL(tblProductItem.WholesalePrice,0) AS [Wholesale Price]  , tblDefProducts.product_life_type, cboProductLifeType.field_name AS [Product Life Type], tblDefProducts.Manufacture_type AS ManufactureTypeID,  ctcManufacturedBy.ENGL_US AS [Manufacture Type], tblDefProducts.Purchase_type AS PurchaseTypeID,  tblDefProducts.Acquire_type AS AcquireTypeID,  tblDefProducts.supplier_id,  tblDefProducts.Packaging_code_id,tblDefProducts.Value_addition_by_ID,  tblDefProducts.Technical_details AS [Technical Details],  tblDefProducts.sort_order AS Sort, tblDefProducts.Cost_Type AS [Cost Type], tblDefProducts.IsUserDefine AS [User Defined],  tblDefProducts.Other_Code AS [Other Code], tblDefProducts.Pur_Con_Unit AS [Purchase Unit ID],  tblDefProducts.Pur_Con_factor AS [Purchase Con.], tblDefProducts.Tax_At_Retail_Price AS [Tax At Retail Price],   tblDefProducts.Sale_Tax AS [Sales Tax], tblDefProducts.Barcode_Print AS [No Barcode],  isnull(tbldefproducts.SalestaxCodeID, 0) As SalesTaxCodeID, tblDefProducts.vat AS VAT,  tblDefProducts.vat_type AS [VAT Type],  tblProductItem.Product_Item_ID as Product_Item_ID, tblDefProducts.FloatingPrice AS [Floating Price], tblDefProducts.CurrencyID AS [Currency ID],  isnull(Allow_Below_Cost,0) as [Below Cost Sale] ,  isnull(Allow_Price_Change,0) as [Allow Price Change] ,  isnull(iswebitem,0) as [Web Item] ,  EnteredUser.user_name AS [Entered By], tblDefProducts.EnteredDate as [Entered Date],   EditedUser.user_name AS [Edited By], tblDefProducts.EditedDate as [Edited Date],  tblDefProducts.product_pic AS [Image],tblDefProducts.product_thumbnail AS [ImageThumbnail],'' AS [ImagePath],  tblDefProducts.RFIDProduct as [RFID Product],tblDefProducts.HSCode as [HSCode], tblDefProducts.NotForDiscount as [Not For Discount],tblProductAttribute.Attribute1ID AS Attribute1Value  ,tblProductAttribute.Attribute2ID AS Attribute2Value    ,tblProductAttribute.Attribute3ID AS Attribute3Value    ,tblProductAttribute.Attribute4ID AS Attribute4Value    ,tblProductAttribute.Attribute5ID AS Attribute5Value    ,tblProductAttribute.Attribute6ID AS Attribute6Value    ,tblProductAttribute.Attribute7ID AS Attribute7Value    ,tblProductAttribute.Attribute8ID AS Attribute8Value    ,tblProductAttribute.Attribute9ID AS Attribute9Value    ,tblProductAttribute.Attribute10ID AS Attribute10Value  ,tblProductAttribute.Attribute11ID AS Attribute11Value  ,tblProductAttribute.Attribute12ID AS Attribute12Value  ,tblProductAttribute.Attribute13ID AS Attribute13Value  ,tblProductAttribute.Attribute14ID AS Attribute14Value  ,tblProductAttribute.Attribute15ID AS Attribute15Value  ,tblProductAttribute.Attribute16ID AS Attribute16Value  ,tblProductAttribute.Attribute17ID AS Attribute17Value  ,tblProductAttribute.Attribute18ID AS Attribute18Value  ,tblProductAttribute.Attribute19ID AS Attribute19Value  ,tblProductAttribute.Attribute20ID AS Attribute20Value  ,tblProductAttribute.Attribute21ID AS Attribute21Value  ,tblProductAttribute.Attribute22ID AS Attribute22Value  ,tblProductAttribute.Attribute23ID AS Attribute23Value  ,tblProductAttribute.Attribute24ID AS Attribute24Value  ,tblProductAttribute.Attribute25ID AS Attribute25Value  ,tblProductAttribute.Attribute26ID AS Attribute26Value  ,tblProductAttribute.Attribute27ID AS Attribute27Value  ,tblProductAttribute.Attribute28ID AS Attribute28Value  ,tblProductAttribute.Attribute29ID AS Attribute29Value  ,tblProductAttribute.Attribute30ID AS Attribute30Value  FROM         cboDiscountTypes  RIGHT OUTER JOIN  tblDefProducts LEFT OUTER JOIN  cboProductGender ON tblDefProducts.Gender = cboProductGender.Product_Gender_ID LEFT OUTER JOIN  tblDefCategory ON tblDefProducts.category_id = tblDefCategory.category_id LEFT OUTER JOIN  tblDefDefects ON tblDefProducts.subcategory_id = tblDefDefects.defect_id LEFT OUTER JOIN  tblDefCalendarSeasons ON tblDefProducts.calendar_season_id = tblDefCalendarSeasons.calendar_season_id LEFT OUTER JOIN  tblDefProductGroups ON tblDefProducts.Product_group_id = tblDefProductGroups.product_group_id LEFT OUTER JOIN  tblDefAgeGroups ON tblDefProducts.Age_groups_id = tblDefAgeGroups.age_group_id LEFT OUTER JOIN  cboProductLifeType ON tblDefProducts.product_life_type = cboProductLifeType.Product_Life_Type_ID LEFT OUTER JOIN  cboTableCollection ctcManufacturedBy ON tblDefProducts.Manufacture_type = ctcManufacturedBy.CboId AND ctcManufacturedBy.cbotablename = 'cboProductManufacturedBy' LEFT OUTER JOIN  CboTableCollection ctcPurchaseType ON CASE WHEN (tblDefProducts.Purchase_type = '') THEN NULL  ELSE tblDefProducts.Purchase_type END = ctcPurchaseType.CboId and ctcPurchaseType.CboTableName = 'cboProductPurchaseType' LEFT OUTER JOIN  CboTableCollection ctcAcquireType ON CASE WHEN (tblDefProducts.Acquire_type = '') THEN NULL  ELSE dbo.tblDefProducts.Acquire_type END = ctcAcquireType.CboId and ctcAcquireType.CboTableName = 'cboProductAcquireType' LEFT OUTER JOIN  tblDefSuppliers ON tblDefProducts.supplier_id = tblDefSuppliers.supplier_id LEFT OUTER JOIN  tblDefPackagingCodes ON tblDefProducts.Packaging_code_id = tblDefPackagingCodes.packaging_code_id LEFT OUTER JOIN  tblDefProductValueAdditionBy ON tblDefProducts.Value_addition_by_ID = tblDefProductValueAdditionBy.Value_Addition_By_ID INNER JOIN  cboTableCollection ON tblDefProducts.Basic_designed = cboTableCollection.CboID AND cboTableCollection.CboTableName = 'cboDesign' INNER JOIN  tblProductItem INNER JOIN  tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id ON  tblDefProducts.product_id = tblProductItem.Product_ID ON cboDiscountTypes.discount_type_id = tblDefProducts.Pur_Con_Unit  LEFT OUTER JOIN tblsecurityuser EnteredUser on EnteredUser.user_id = tbldefproducts.enteredby  LEFT OUTER JOIN tblsecurityuser EditedUser on EditedUser.user_id = tbldefproducts.editedby  LEFT JOIN tblProductAttribute on tblDefProducts.product_id = tblProductAttribute.productid ";
				if (strCondition.Trim().Length > 0)
				{
					text = text + " WHERE " + strCondition + "";
				}
				text += " ORDER BY tblDefProducts.sort_order, tblDefProducts.Product_number";
			}
			else
			{
				text = "SELECT     tblDefProducts.product_id, tblDefProducts.line_item_id, tblDefProducts.Product_code AS [Product Code], tblDefProducts.item_name AS [Product Name],  tblDefProducts.category_id, tblDefProducts.subcategory_id,  tblDefProducts.Gender,  tblDefProducts.calendar_season_id, tblDefProducts.Product_group_id,  tblDefProducts.Age_groups_id,  tblDefProducts.number_of_pieces AS [Style ID], tblDefProducts.Creation_Date AS [Creation Date], tblDefProducts.Basic_designed AS [Design ID],  tblDefProducts.status AS Active, tblDefProducts.Average_cost AS [Average Cost],0 as [Retial Price],0 AS [Wholesale Price], tblDefProducts.product_life_type,cboProductLifeType.field_name AS [Product Life Type],  tblDefProducts.Manufacture_type AS ManufactureTypeID,ctcManufacturedBy.ENGL_US AS [Manufacture Type],  tblDefProducts.Purchase_type AS PurchaseTypeID,  tblDefProducts.Acquire_type AS AcquireTypeID,  tblDefProducts.supplier_id,  tblDefProducts.Packaging_code_id, tblDefProducts.Value_addition_by_ID,  tblDefProducts.Technical_details AS [Technical Details],  tblDefProducts.sort_order AS Sort, tblDefProducts.Cost_Type AS [Cost Type], tblDefProducts.IsUserDefine AS [User Defined],  tblDefProducts.Other_Code AS [Other Code], tblDefProducts.Pur_Con_Unit AS [Purchase Unit ID], tblDefProducts.Pur_Con_factor AS [Purchase Con.],  tblDefProducts.Tax_At_Retail_Price AS [Tax At Retail Price],  tblDefProducts.Sale_Tax AS [Sales Tax], tblDefProducts.Barcode_Print AS [No Barcode], isnull(tbldefproducts.SalestaxCodeID, 0) As SalesTaxCodeID,  tblDefProducts.vat AS VAT, tblDefProducts.vat_type AS [VAT Type],  0 as Product_Item_ID,  tblDefProducts.FloatingPrice AS [Floating Price], tblDefProducts.CurrencyID AS [Currency ID],   isnull(Allow_Below_Cost,0) as [Below Cost Sale] ,  isnull(Allow_Price_Change,0) as [Allow Price Change] ,  isnull(iswebitem,0) as [Web Item] ,  EnteredUser.user_name AS [Entered By], tblDefProducts.EnteredDate as [Entered Date],   EditedUser.user_name AS [Edited By], tblDefProducts.EditedDate as [Edited Date], tblDefProducts.product_pic AS [Image],tblDefProducts.product_thumbnail AS [ImageThumbnail],'' AS [ImagePath], tblDefProducts.RFIDProduct as [RFID Product],tblDefProducts.HSCode as [HSCode], tblDefProducts.NotForDiscount as [Not For Discount],tblProductAttribute.Attribute1ID AS Attribute1Value  ,tblProductAttribute.Attribute2ID AS Attribute2Value    ,tblProductAttribute.Attribute3ID AS Attribute3Value    ,tblProductAttribute.Attribute4ID AS Attribute4Value    ,tblProductAttribute.Attribute5ID AS Attribute5Value    ,tblProductAttribute.Attribute6ID AS Attribute6Value    ,tblProductAttribute.Attribute7ID AS Attribute7Value    ,tblProductAttribute.Attribute8ID AS Attribute8Value    ,tblProductAttribute.Attribute9ID AS Attribute9Value    ,tblProductAttribute.Attribute10ID AS Attribute10Value  ,tblProductAttribute.Attribute11ID AS Attribute11Value  ,tblProductAttribute.Attribute12ID AS Attribute12Value  ,tblProductAttribute.Attribute13ID AS Attribute13Value  ,tblProductAttribute.Attribute14ID AS Attribute14Value  ,tblProductAttribute.Attribute15ID AS Attribute15Value  ,tblProductAttribute.Attribute16ID AS Attribute16Value  ,tblProductAttribute.Attribute17ID AS Attribute17Value  ,tblProductAttribute.Attribute18ID AS Attribute18Value  ,tblProductAttribute.Attribute19ID AS Attribute19Value  ,tblProductAttribute.Attribute20ID AS Attribute20Value  ,tblProductAttribute.Attribute21ID AS Attribute21Value  ,tblProductAttribute.Attribute22ID AS Attribute22Value  ,tblProductAttribute.Attribute23ID AS Attribute23Value  ,tblProductAttribute.Attribute24ID AS Attribute24Value  ,tblProductAttribute.Attribute25ID AS Attribute25Value  ,tblProductAttribute.Attribute26ID AS Attribute26Value  ,tblProductAttribute.Attribute27ID AS Attribute27Value  ,tblProductAttribute.Attribute28ID AS Attribute28Value  ,tblProductAttribute.Attribute29ID AS Attribute29Value  ,tblProductAttribute.Attribute30ID AS Attribute30Value  FROM         tblDefProducts LEFT OUTER JOIN  cboProductGender ON tblDefProducts.Gender = cboProductGender.Product_Gender_ID LEFT OUTER JOIN  tblDefCategory ON tblDefProducts.category_id = tblDefCategory.category_id LEFT OUTER JOIN  tblDefDefects ON tblDefProducts.subcategory_id = tblDefDefects.defect_id LEFT OUTER JOIN  tblDefCalendarSeasons ON tblDefProducts.calendar_season_id = tblDefCalendarSeasons.calendar_season_id LEFT OUTER JOIN  tblDefProductGroups ON tblDefProducts.Product_group_id = tblDefProductGroups.product_group_id LEFT OUTER JOIN  tblDefAgeGroups ON tblDefProducts.Age_groups_id = tblDefAgeGroups.age_group_id LEFT OUTER JOIN  cboProductLifeType ON tblDefProducts.product_life_type = cboProductLifeType.Product_Life_Type_ID LEFT OUTER JOIN  cboTableCollection ctcManufacturedBy ON tblDefProducts.Manufacture_type = ctcManufacturedBy.CboId AND ctcManufacturedBy.cbotablename = 'cboProductManufacturedBy' LEFT OUTER JOIN  CboTableCollection ctcPurchaseType ON CASE WHEN (tblDefProducts.Purchase_type = '') THEN NULL  ELSE tblDefProducts.Purchase_type END = ctcPurchaseType.CboId and ctcPurchaseType.CboTableName = 'cboProductPurchaseType' LEFT OUTER JOIN  CboTableCollection ctcAcquireType ON CASE WHEN (tblDefProducts.Acquire_type = '') THEN NULL  ELSE dbo.tblDefProducts.Acquire_type END = ctcAcquireType.CboId and ctcAcquireType.CboTableName = 'cboProductAcquireType' LEFT OUTER JOIN  tblDefSuppliers ON tblDefProducts.supplier_id = tblDefSuppliers.supplier_id LEFT OUTER JOIN  tblDefPackagingCodes ON tblDefProducts.Packaging_code_id = tblDefPackagingCodes.packaging_code_id LEFT OUTER JOIN  tblDefProductValueAdditionBy ON tblDefProducts.Value_addition_by_ID = tblDefProductValueAdditionBy.Value_Addition_By_ID INNER JOIN  cboTableCollection ON tblDefProducts.Basic_designed = cboTableCollection.CboID AND cboTableCollection.CboTableName = 'cboDesign' Left Outer Join  cboDiscountTypes on tblDefProducts.Pur_Con_Unit = cboDiscountTypes.discount_type_id  LEFT OUTER JOIN tblsecurityuser EnteredUser on EnteredUser.user_id = tbldefproducts.enteredby  LEFT OUTER JOIN tblsecurityuser EditedUser on EditedUser.user_id = tbldefproducts.editedby  LEFT JOIN tblProductAttribute on tblDefProducts.product_id = tblProductAttribute.productid  ";
				if (strCondition.Trim().Length > 0)
				{
					text = text + " WHERE  " + strCondition.Replace("AND tblDefProductPrice.end_date Is Null", "");
				}
				text += " ORDER BY tblDefProducts.sort_order, tblDefProducts.Product_number";
			}
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(text, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetProductList.ToString());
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

	public DataTable GetAll(string strCondition = "", bool Onload = false, string PrdCode = "")
	{
		try
		{
			string text = Strings.Right(global::Utility.Utility.GetSystemConfigurationValue("OnlineRegistrationKey"), 5);
			string systemConfigurationValue = global::Utility.Utility.GetSystemConfigurationValue("AdditionalAttribute");
			string text2;
			try
			{
				text2 = global::Utility.Utility.GetSystemConfigurationValue("Top_Products_Num");
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text2, string.Empty, TextCompare: true) == 0)
				{
					text2 = "100";
				}
				else if (text2.Contains("."))
				{
					text2 = Conversions.ToString(text2.Split('.').GetValue(0));
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				text2 = "100";
				ProjectData.ClearProjectError();
			}
			string text3 = ((!Onload) ? " select " : (" Select Top " + text2 + " "));
			text3 += " tblDefProducts.product_id, tblDefProducts.line_item_id, tblDefProducts.Product_code AS [Product Code], tblDefProducts.item_name AS [Product Name],  tblDefProducts.category_id AS [Category ID], tblDefCategory.field_name AS [Category Name], tblDefProducts.subcategory_id,  tblDefDefects.field_name AS [Sub Category Name], tblDefProducts.Gender, cboProductGender.field_name AS [Product Gender],  tblDefProducts.calendar_season_id, tblDefCalendarSeasons.field_name AS [Calendar Season], tblDefProducts.Product_group_id AS [Product Group ID],  tblDefProductGroups.field_name AS [Product Group], tblDefProducts.Age_groups_id, tblDefAgeGroups.field_name AS [Age Group],  tblDefProducts.number_of_pieces AS [Style ID], tblDefProducts.Creation_Date AS [Creation Date], tblDefProducts.Basic_designed AS [Design ID],cboTableCollection.ENGL_US As [Design],  tblDefProducts.status AS Active, tblProductItem.AverageCost AS [Average Cost], tblDefProducts.product_life_type,  cboProductLifeType.field_name AS [Product Life Type], tblDefProducts.Manufacture_type AS ManufactureTypeID,  ctcManufacturedBy.ENGL_US AS [Manufacture Type], tblDefProducts.Purchase_type AS PurchaseTypeID,  ctcPurchaseType.ENGL_US AS [Purchase Type], tblDefProducts.Acquire_type AS AcquireTypeID,  ctcAcquireType.ENGL_US AS [Acquire Type], tblDefProducts.supplier_id, tblDefSuppliers.field_name AS [Supplier Name],  tblDefProducts.Packaging_code_id, tblDefPackagingCodes.field_name AS [Packaging Type], tblDefProducts.Value_addition_by_ID,  tblDefProductValueAdditionBy.Field_Name AS [Value Addition], tblDefProducts.Technical_details AS [Technical Details],  tblDefProducts.sort_order AS Sort, tblDefProducts.Cost_Type AS [Cost Type], tblDefProducts.IsUserDefine AS [User Defined],  tblDefProducts.Other_Code AS [Other Code], tblDefProducts.Pur_Con_Unit AS [Purchase Unit ID],cboDiscountTypes.field_name As [Purchase Unit], tblDefProducts.Pur_Con_factor AS [Purchase Con.],  tblDefProducts.Tax_At_Retail_Price AS [Tax At Retail Price], tblDefProducts.Sale_Tax AS [Sales Tax], tblDefProducts.Barcode_Print AS [No Barcode],  tblDefProducts.vat AS VAT, tblDefProducts.vat_type AS [VAT Type], tblDefProducts.Product_Pic AS [Product Pic],  tblDefProducts.Product_Thumbnail AS [Product Thumbnail], tblDefProducts.IsDefault, FloatingPrice, CurrencyID, tblDefTaxCodes.Code as TaxCode,  EnteredUser.user_name AS [Entered By], tblDefProducts.EnteredDate as [Entered Date],   EditedUser.user_name AS [Edited By], tblDefProducts.EditedDate as [Edited Date], tblDefProducts.InternalComments as [Internal Comments]   , isnull(Allow_Below_Cost,0) as [Allow Below Cost]  , isnull(Allow_Price_Change,0) as [Allow Price Change]  , isnull(HSCode,'') as [HS Code], isnull(RFIDProduct,0) as [RFID Enabled] ,isnull(iswebitem,0) as IsWebItem , isnull(NotForDiscount,0) as [Not For Discount], [Wholesale Price] ";
			text3 += " FROM         tblDefProducts LEFT OUTER JOIN  ( Select  tblProductItem.Product_ID, MIN(Avg_Cost_Price) as AverageCost, isnull(MIN(WholesalePrice),0) as [Wholesale Price] from tblProductItem inner join tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id  ";
			if (strCondition.Trim().Length > 0)
			{
				text3 = text3 + " WHERE tblDefProducts.line_item_id = '" + Conversions.ToString(Conversions.ToInteger(strCondition)) + "'";
			}
			if (PrdCode.Trim().Length > 0)
			{
				text3 = text3 + " and tbldefproducts.product_code='" + PrdCode + "'";
			}
			text3 += "Group by tblProductItem.Product_ID ) tbLProductItem ON tblProductItem.Product_ID = tblDefProducts.product_id  ";
			text3 += "LEFT OUTER JOIN  cboProductGender ON tblDefProducts.Gender = cboProductGender.Product_Gender_ID LEFT OUTER JOIN  tblDefCategory ON tblDefProducts.category_id = tblDefCategory.category_id LEFT OUTER JOIN  tblDefDefects ON tblDefProducts.subcategory_id = tblDefDefects.defect_id LEFT OUTER JOIN  tblDefCalendarSeasons ON tblDefProducts.calendar_season_id = tblDefCalendarSeasons.calendar_season_id LEFT OUTER JOIN  tblDefProductGroups ON tblDefProducts.Product_group_id = tblDefProductGroups.product_group_id LEFT OUTER JOIN  tblDefAgeGroups ON tblDefProducts.Age_groups_id = tblDefAgeGroups.age_group_id LEFT OUTER JOIN  cboProductLifeType ON tblDefProducts.product_life_type = cboProductLifeType.Product_Life_Type_ID LEFT OUTER JOIN  CboTableCollection ctcManufacturedBy ON tblDefProducts.Manufacture_type = ctcManufacturedBy.CboId and ctcManufacturedBy.CboTableName = 'cboProductManufacturedBy' LEFT OUTER JOIN  CboTableCollection ctcPurchaseType ON CASE WHEN (tblDefProducts.Purchase_type = '') THEN NULL  ELSE tblDefProducts.Purchase_type END = ctcPurchaseType.CboId AND ctcPurchaseType.CboTableName = 'cboProductPurchaseType' LEFT OUTER JOIN  CboTableCollection ctcAcquireType ON CASE WHEN (tblDefProducts.Acquire_type = '') THEN NULL  ELSE dbo.tblDefProducts.Acquire_type END = ctcAcquireType.CboId AND ctcAcquireType.CboTableName = 'cboProductAcquireType' LEFT OUTER JOIN  tblDefSuppliers ON tblDefProducts.supplier_id = tblDefSuppliers.supplier_id LEFT OUTER JOIN  tblDefPackagingCodes ON tblDefProducts.Packaging_code_id = tblDefPackagingCodes.packaging_code_id LEFT OUTER JOIN  tblDefProductValueAdditionBy ON tblDefProducts.Value_addition_by_ID = tblDefProductValueAdditionBy.Value_Addition_By_ID INNER JOIN  cboTableCollection ON tblDefProducts.Basic_designed = cboTableCollection.CboID AND cboTableCollection.CboTableName = 'cboDesign' Left Outer Join  cboDiscountTypes on tblDefProducts.Pur_Con_Unit = cboDiscountTypes.discount_type_id LEFT OUTER JOIN  tblDefTaxCodes ON tblDefProducts.SalesTaxCodeID=tblDefTaxCodes.ID  LEFT OUTER JOIN tblsecurityuser EnteredUser on EnteredUser.user_id = tbldefproducts.enteredby  LEFT OUTER JOIN tblsecurityuser EditedUser on EditedUser.user_id = tbldefproducts.editedby      ";
			if (strCondition.Trim().Length > 0)
			{
				text3 = text3 + " WHERE tblDefProducts.line_item_id = " + Conversions.ToString(Conversions.ToInteger(strCondition));
			}
			if (PrdCode.Trim().Length > 0)
			{
				text3 = text3 + " and tbldefproducts.product_code='" + PrdCode + "'";
			}
			text3 += " ORDER BY  tbldefproducts.product_id desc";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(text3, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetProductList.ToString());
			sqlDataAdapter.Fill(dataTable);
			return dataTable;
		}
		catch (SqlException ex3)
		{
			ProjectData.SetProjectError(ex3);
			SqlException ex4 = ex3;
			throw ex4;
		}
		catch (Exception ex5)
		{
			ProjectData.SetProjectError(ex5);
			Exception ex6 = ex5;
			throw ex6;
		}
		finally
		{
			SqlDataAdapter sqlDataAdapter = null;
		}
	}

	public DataTable GetAllAttributes(string strCondition = "", bool blnAssortmentEnabled = false, string PrdCode = "", bool FirstFifteen = true)
	{
		try
		{
			string text;
			if (FirstFifteen)
			{
				text = " SELECT tbldefproducts.product_id,A1.AttributeValue AS Attribute1Value,  A2.AttributeValue AS Attribute2Value, A3.AttributeValue As Attribute3Value,   A4.AttributeValue AS Attribute4Value,   A5.AttributeValue AS Attribute5Value,A6.AttributeValue AS Attribute6Value, A7.AttributeValue AS Attribute7Value, A8.AttributeValue AS Attribute8Value,A9.AttributeValue AS Attribute9Value, A10.AttributeValue AS Attribute10Value,A11.AttributeValue AS Attribute11Value,A12.AttributeValue AS Attribute12Value,A13.AttributeValue AS Attribute13Value, A14.AttributeValue AS Attribute14Value,A15.AttributeValue AS Attribute15Value  FROM         tblDefProducts  INNER JOIN tblProductAttribute ON tblProductAttribute.ProductID = tblDefProducts.product_id  LEFT OUTER JOIN ( SELECT pa.ProductID,  pv.AttributeValue FROM tblProductAttribute pa  INNER JOIN tblProductAttributeValue pv ON pa.Attribute1ID = pv.attributevalueid) A1 ON A1.ProductID = tblDefProducts.product_id   LEFT OUTER JOIN ( SELECT pa.ProductID,  pv.AttributeValue FROM tblProductAttribute pa INNER JOIN tblProductAttributeValue pv ON pa.Attribute2ID = pv.attributevalueid) A2 ON A2.ProductID = tblDefProducts.product_id   LEFT OUTER JOIN ( SELECT pa.ProductID, pv.AttributeValue FROM tblProductAttribute pa  INNER JOIN tblProductAttributeValue pv ON pa.Attribute3ID = pv.attributevalueid) A3 ON A3.ProductID = tblDefProducts.product_id  LEFT OUTER JOIN ( SELECT pa.ProductID,  pv.AttributeValue FROM tblProductAttribute pa  INNER JOIN tblProductAttributeValue pv ON pa.Attribute4ID = pv.attributevalueid) A4 ON A4.ProductID = tblDefProducts.product_id  LEFT OUTER JOIN ( SELECT pa.ProductID,  pv.AttributeValue FROM tblProductAttribute pa  INNER JOIN tblProductAttributeValue pv ON pa.Attribute5ID = pv.attributevalueid) A5 ON A5.ProductID = tblDefProducts.product_id  LEFT OUTER JOIN ( SELECT pa.ProductID,  pv.AttributeValue FROM tblProductAttribute pa  INNER JOIN tblProductAttributeValue pv ON pa.Attribute6ID = pv.attributevalueid) A6 ON A6.ProductID = tblDefProducts.product_id  LEFT OUTER JOIN ( SELECT pa.ProductID,  pv.AttributeValue FROM tblProductAttribute pa  INNER JOIN tblProductAttributeValue pv ON pa.Attribute7ID = pv.attributevalueid) A7 ON A7.ProductID = tblDefProducts.product_id  LEFT OUTER JOIN ( SELECT pa.ProductID,  pv.AttributeValue FROM tblProductAttribute pa  INNER JOIN tblProductAttributeValue pv ON pa.Attribute8ID = pv.attributevalueid) A8 ON A8.ProductID = tblDefProducts.product_id  LEFT OUTER JOIN ( SELECT pa.ProductID,  pv.AttributeValue FROM tblProductAttribute pa  INNER JOIN tblProductAttributeValue pv ON pa.Attribute9ID = pv.attributevalueid) A9 ON A9.ProductID = tblDefProducts.product_id  LEFT OUTER JOIN ( SELECT pa.ProductID,  pv.AttributeValue FROM tblProductAttribute pa  INNER JOIN tblProductAttributeValue pv ON pa.Attribute10ID = pv.attributevalueid) A10 ON A10.ProductID = tblDefProducts.product_id  LEFT OUTER JOIN ( SELECT pa.ProductID,  pv.AttributeValue FROM tblProductAttribute pa  INNER JOIN tblProductAttributeValue pv ON pa.Attribute11ID = pv.attributevalueid) A11 ON A11.ProductID = tblDefProducts.product_id  LEFT OUTER JOIN ( SELECT pa.ProductID,  pv.AttributeValue FROM tblProductAttribute pa  INNER JOIN tblProductAttributeValue pv ON pa.Attribute12ID = pv.attributevalueid) A12 ON A12.ProductID = tblDefProducts.product_id  LEFT OUTER JOIN ( SELECT pa.ProductID, pv.AttributeValue FROM tblProductAttribute pa  INNER JOIN tblProductAttributeValue pv ON pa.Attribute13ID = pv.attributevalueid) A13 ON A13.ProductID = tblDefProducts.product_id  LEFT OUTER JOIN ( SELECT pa.ProductID, pv.AttributeValue FROM tblProductAttribute pa  INNER JOIN tblProductAttributeValue pv ON pa.Attribute14ID = pv.attributevalueid) A14 ON A14.ProductID = tblDefProducts.product_id  LEFT OUTER JOIN ( SELECT pa.ProductID, pv.AttributeValue FROM tblProductAttribute pa  INNER JOIN tblProductAttributeValue pv ON pa.Attribute15ID = pv.attributevalueid) A15 ON A15.ProductID = tblDefProducts.product_id ";
				if (strCondition.Trim().Length > 0)
				{
					text = text + " WHERE tblDefProducts.line_item_id = " + Conversions.ToString(Conversions.ToInteger(strCondition));
				}
				if (PrdCode.Trim().Length > 0)
				{
					text = text + " and tbldefproducts.product_code='" + PrdCode + "'";
				}
			}
			else
			{
				text = " SELECT tbldefproducts.product_id,A16.AttributeValue AS Attribute16Value,A17.AttributeValue AS Attribute17Value,A18.AttributeValue AS Attribute18Value,A19.AttributeValue AS Attribute19Value,A20.AttributeValue AS Attribute20Value,A21.AttributeValue AS Attribute21Value,A22.AttributeValue AS Attribute22Value,A23.AttributeValue AS Attribute23Value,A24.AttributeValue AS Attribute24Value, A25.AttributeValue AS Attribute25Value,A26.AttributeValue AS Attribute26Value,A27.AttributeValue AS Attribute27Value,A28.AttributeValue AS Attribute28Value,A29.AttributeValue AS Attribute29Value,A30.AttributeValue AS Attribute30Value FROM         tblDefProducts  INNER JOIN tblProductAttribute ON tblProductAttribute.ProductID = tblDefProducts.product_id  LEFT OUTER JOIN ( SELECT pa.ProductID, pv.AttributeValue FROM tblProductAttribute pa  INNER JOIN tblProductAttributeValue pv ON pa.Attribute16ID = pv.attributevalueid) A16 ON A16.ProductID = tblDefProducts.product_id  LEFT OUTER JOIN ( SELECT pa.ProductID, pv.AttributeValue FROM tblProductAttribute pa  INNER JOIN tblProductAttributeValue pv ON pa.Attribute17ID = pv.attributevalueid) A17 ON A17.ProductID = tblDefProducts.product_id  LEFT OUTER JOIN ( SELECT pa.ProductID, pv.AttributeValue FROM tblProductAttribute pa  INNER JOIN tblProductAttributeValue pv ON pa.Attribute18ID = pv.attributevalueid) A18 ON A18.ProductID = tblDefProducts.product_id  LEFT OUTER JOIN ( SELECT pa.ProductID, pv.AttributeValue FROM tblProductAttribute pa  INNER JOIN tblProductAttributeValue pv ON pa.Attribute19ID = pv.attributevalueid) A19 ON A19.ProductID = tblDefProducts.product_id  LEFT OUTER JOIN ( SELECT pa.ProductID, pv.AttributeValue FROM tblProductAttribute pa  INNER JOIN tblProductAttributeValue pv ON pa.Attribute20ID = pv.attributevalueid) A20 ON A20.ProductID = tblDefProducts.product_id  LEFT OUTER JOIN ( SELECT pa.ProductID, pv.AttributeValue FROM tblProductAttribute pa  INNER JOIN tblProductAttributeValue pv ON pa.Attribute21ID = pv.attributevalueid) A21 ON A21.ProductID = tblDefProducts.product_id  LEFT OUTER JOIN ( SELECT pa.ProductID, pv.AttributeValue FROM tblProductAttribute pa  INNER JOIN tblProductAttributeValue pv ON pa.Attribute22ID = pv.attributevalueid) A22 ON A22.ProductID = tblDefProducts.product_id  LEFT OUTER JOIN ( SELECT pa.ProductID, pv.AttributeValue FROM tblProductAttribute pa  INNER JOIN tblProductAttributeValue pv ON pa.Attribute23ID = pv.attributevalueid) A23 ON A23.ProductID = tblDefProducts.product_id  LEFT OUTER JOIN ( SELECT pa.ProductID, pv.AttributeValue FROM tblProductAttribute pa  INNER JOIN tblProductAttributeValue pv ON pa.Attribute24ID = pv.attributevalueid) A24 ON A24.ProductID = tblDefProducts.product_id  LEFT OUTER JOIN ( SELECT pa.ProductID, pv.AttributeValue FROM tblProductAttribute pa  INNER JOIN tblProductAttributeValue pv ON pa.Attribute25ID = pv.attributevalueid) A25 ON A25.ProductID = tblDefProducts.product_id  LEFT OUTER JOIN ( SELECT pa.ProductID, pv.AttributeValue FROM tblProductAttribute pa  INNER JOIN tblProductAttributeValue pv ON pa.Attribute26ID = pv.attributevalueid) A26 ON A26.ProductID = tblDefProducts.product_id  LEFT OUTER JOIN ( SELECT pa.ProductID, pv.AttributeValue FROM tblProductAttribute pa  INNER JOIN tblProductAttributeValue pv ON pa.Attribute27ID = pv.attributevalueid) A27 ON A27.ProductID = tblDefProducts.product_id  LEFT OUTER JOIN ( SELECT pa.ProductID, pv.AttributeValue FROM tblProductAttribute pa  INNER JOIN tblProductAttributeValue pv ON pa.Attribute28ID = pv.attributevalueid) A28 ON A28.ProductID = tblDefProducts.product_id  LEFT OUTER JOIN ( SELECT pa.ProductID, pv.AttributeValue FROM tblProductAttribute pa  INNER JOIN tblProductAttributeValue pv ON pa.Attribute29ID = pv.attributevalueid) A29 ON A29.ProductID = tblDefProducts.product_id  LEFT OUTER JOIN ( SELECT pa.ProductID, pv.AttributeValue FROM tblProductAttribute pa  INNER JOIN tblProductAttributeValue pv ON pa.Attribute30ID = pv.attributevalueid) A30 ON A30.ProductID = tblDefProducts.product_id ";
				if (strCondition.Trim().Length > 0)
				{
					text = text + " WHERE tblDefProducts.line_item_id = " + Conversions.ToString(Conversions.ToInteger(strCondition));
				}
				if (PrdCode.Trim().Length > 0)
				{
					text = text + " and tbldefproducts.product_code='" + PrdCode + "'";
				}
			}
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(text, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetProductList.ToString());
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

	public DataTable GetProductHelpList(global::Utility.Utility.EnumProductHelpFor Criteria, DateTime? dtDateForRetailPrice, int intShopID = 0, string LoggedInUserType = "", string strLineItemIDCriteria = "")
	{
		try
		{
			int num = checked((int)Math.Round(Conversion.Val(global::Utility.Utility.GetSystemConfigurationValue("Product_Help_Option", SQLHelper.CON_STR))));
			string text = string.Empty;
			string empty = string.Empty;
			string text2 = string.Empty;
			string text3 = string.Empty;
			string text4 = string.Empty;
			string text5 = string.Empty;
			string text6 = string.Empty;
			string text7 = string.Empty;
			bool result;
			try
			{
				bool.TryParse(global::Utility.Utility.GetSystemConfigurationValue("ShowAllItemInF4"), out result);
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				result = false;
				ProjectData.ClearProjectError();
			}
			try
			{
				if (Criteria == global::Utility.Utility.EnumProductHelpFor.SKUListWithNestedBarcodes)
				{
					text2 = ", CASE WHEN (tblDefProducts.Pur_Con_factor IS NULL OR tblDefProducts.Pur_Con_factor = 0) THEN 1 ELSE tblDefProducts.Pur_Con_factor END AS [Pack Qty] ";
					text4 += ",[Pack Qty]";
					text5 = ", tbldefProductAlternateBarcode.Qty as [Pack Qty] ";
					text7 += ",[Pack Qty]";
				}
				empty = global::Utility.Utility.GetSystemConfigurationValue("ProductAttributeSequence", SQLHelper.CON_STR);
				if (empty.Length > 0)
				{
					string[] array = empty.Split(',');
					foreach (string text8 in array)
					{
						string left = text8;
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "1", TextCompare: true) == 0)
						{
							if (Criteria == global::Utility.Utility.EnumProductHelpFor.SKUListWithNestedBarcodes)
							{
								continue;
							}
							if (!text2.Contains(", CASE WHEN (tblDefProducts.Pur_Con_factor IS NULL OR tblDefProducts.Pur_Con_factor = 0) THEN 1 ELSE tblDefProducts.Pur_Con_factor END AS [Pack Qty] "))
							{
								text2 += ", CASE WHEN (tblDefProducts.Pur_Con_factor IS NULL OR tblDefProducts.Pur_Con_factor = 0) THEN 1 ELSE tblDefProducts.Pur_Con_factor END AS [Pack Qty] ";
							}
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("RetailPriceMethodology", SQLHelper.CON_STR), "2", TextCompare: true) == 0)
							{
								if (!text4.Contains(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(",SKUHelp.[Pack Qty] as [Pack Units], ", Interaction.IIf(intShopID != 0, "convert(numeric(18,4),quantity /isnull(SKUHelp.[Pack Qty],1))", "convert(numeric(18,4),0)")), " as [Pack Qty], Isnull(shopbasedskuprices.price, SKUHelp.price) * SKUHelp.[Pack Qty] * "), global::Utility.Utility.gBaseCurrency), " AS [Pack Price]"))))
								{
									text4 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text4 + ",SKUHelp.[Pack Qty] as [Pack Units], ", Interaction.IIf(intShopID != 0, "convert(numeric(18,4),quantity /isnull(SKUHelp.[Pack Qty],1))", "convert(numeric(18,4),0)")), " as [Pack Qty], Isnull(shopbasedskuprices.price, SKUHelp.price) * SKUHelp.[Pack Qty] * "), global::Utility.Utility.gBaseCurrency), " AS [Pack Price]"));
								}
							}
							else if (!text4.Contains(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(",SKUHelp.[Pack Qty] as [Pack Units], ", Interaction.IIf(intShopID != 0, "convert(numeric(18,4),quantity /isnull(SKUHelp.[Pack Qty],1))", "convert(numeric(18,4),0)")), " as [Pack Qty], SKUHelp.Price * SKUHelp.[Pack Qty] * "), global::Utility.Utility.gBaseCurrency), " AS [Pack Price]"))))
							{
								text4 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text4 + ",SKUHelp.[Pack Qty] as [Pack Units], ", Interaction.IIf(intShopID != 0, "convert(numeric(18,4),quantity /isnull(SKUHelp.[Pack Qty],1))", "convert(numeric(18,4),0)")), " as [Pack Qty], SKUHelp.Price * SKUHelp.[Pack Qty] * "), global::Utility.Utility.gBaseCurrency), " AS [Pack Price]"));
							}
						}
						else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "2", TextCompare: true) == 0)
						{
							if (!text2.Contains(",  tblDefCategory.field_name AS Category"))
							{
								text2 += ",  tblDefCategory.field_name AS Category";
							}
							if (!text4.Contains(" , Category "))
							{
								text4 += " , Category ";
							}
							if (!text3.Contains(" left outer JOIN tblDefCategory ON tblDefProducts.category_id = tblDefCategory.category_id AND tblDefProducts.line_item_id = tblDefCategory.line_item_id"))
							{
								text3 += " left outer JOIN tblDefCategory ON tblDefProducts.category_id = tblDefCategory.category_id AND tblDefProducts.line_item_id = tblDefCategory.line_item_id";
							}
							if (Criteria == global::Utility.Utility.EnumProductHelpFor.SKUListWithNestedBarcodes)
							{
								if (!text5.Contains(",  tblDefCategory.field_name AS Category"))
								{
									text5 += ",  tblDefCategory.field_name AS Category";
								}
								if (!text7.Contains(" , Category "))
								{
									text7 += " , Category ";
								}
								if (!text6.Contains(" left outer JOIN tblDefCategory ON tblDefProducts.category_id = tblDefCategory.category_id AND tblDefProducts.line_item_id = tblDefCategory.line_item_id"))
								{
									text6 += " left outer JOIN tblDefCategory ON tblDefProducts.category_id = tblDefCategory.category_id AND tblDefProducts.line_item_id = tblDefCategory.line_item_id";
								}
							}
						}
						else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "3", TextCompare: true) == 0)
						{
							if (!text2.Contains(",  tbldefdefects.field_name as [Sub Category]"))
							{
								text2 += ",  tbldefdefects.field_name as [Sub Category]";
							}
							if (!text4.Contains(" , [Sub Category] "))
							{
								text4 += " , [Sub Category] ";
							}
							if (!text3.Contains(" LEFT OUTER JOIN tblDefDefects ON  tblDefProducts.subcategory_id = tblDefDefects.defect_id"))
							{
								text3 += " LEFT OUTER JOIN tblDefDefects ON  tblDefProducts.subcategory_id = tblDefDefects.defect_id";
							}
							if (Criteria == global::Utility.Utility.EnumProductHelpFor.SKUListWithNestedBarcodes)
							{
								if (!text5.Contains(",  tbldefdefects.field_name as [Sub Category]"))
								{
									text5 += ",  tbldefdefects.field_name as [Sub Category]";
								}
								if (!text7.Contains(" , [Sub Category] "))
								{
									text7 += " , [Sub Category] ";
								}
								if (!text6.Contains(" LEFT OUTER JOIN tblDefDefects ON tblDefProducts.subcategory_id = tblDefDefects.defect_id"))
								{
									text6 += " LEFT OUTER JOIN tblDefDefects ON  tblDefProducts.subcategory_id = tblDefDefects.defect_id";
								}
							}
						}
						else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "4", TextCompare: true) == 0)
						{
							if (!text2.Contains(",  tblDefProductGroups.field_name AS [Product Group]"))
							{
								text2 += ",  tblDefProductGroups.field_name AS [Product Group]";
							}
							if (!text4.Contains(" , [Product Group] "))
							{
								text4 += " , [Product Group] ";
							}
							if (!text3.Contains(" LEFT OUTER JOIN tblDefProductGroups ON tblDefProducts.Product_group_id = tblDefProductGroups.product_group_id AND tblDefProducts.line_item_id = tblDefProductGroups.line_item_id"))
							{
								text3 += " LEFT OUTER JOIN tblDefProductGroups ON tblDefProducts.Product_group_id = tblDefProductGroups.product_group_id AND tblDefProducts.line_item_id = tblDefProductGroups.line_item_id";
							}
							if (Criteria == global::Utility.Utility.EnumProductHelpFor.SKUListWithNestedBarcodes)
							{
								if (!text5.Contains(",  tblDefProductGroups.field_name AS [Product Group]"))
								{
									text5 += ",  tblDefProductGroups.field_name AS [Product Group]";
								}
								if (!text7.Contains(" , [Product Group] "))
								{
									text7 += " , [Product Group] ";
								}
								if (!text6.Contains(" LEFT OUTER JOIN tblDefProductGroups ON tblDefProducts.Product_group_id = tblDefProductGroups.product_group_id AND tblDefProducts.line_item_id = tblDefProductGroups.line_item_id"))
								{
									text6 += " LEFT OUTER JOIN tblDefProductGroups ON tblDefProducts.Product_group_id = tblDefProductGroups.product_group_id AND tblDefProducts.line_item_id = tblDefProductGroups.line_item_id";
								}
							}
						}
						else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "5", TextCompare: true) == 0)
						{
							if (!text2.Contains(",  tblDefAgeGroups.field_name AS [" + global::Utility.Utility.GetSystemConfigurationValue("Age Group", SQLHelper.CON_STR) + "]"))
							{
								text2 = text2 + ",  tblDefAgeGroups.field_name AS [" + global::Utility.Utility.GetSystemConfigurationValue("Age Group", SQLHelper.CON_STR) + "]";
							}
							if (!text4.Contains(" , [" + global::Utility.Utility.GetSystemConfigurationValue("Age Group", SQLHelper.CON_STR) + "] "))
							{
								text4 = text4 + " , [" + global::Utility.Utility.GetSystemConfigurationValue("Age Group", SQLHelper.CON_STR) + "] ";
							}
							if (!text3.Contains(" LEFT OUTER JOIN tblDefAgeGroups ON tblDefProducts.Age_groups_id = tblDefAgeGroups.age_group_id AND tblDefProducts.line_item_id = tblDefAgeGroups.line_item_id "))
							{
								text3 += " LEFT OUTER JOIN tblDefAgeGroups ON tblDefProducts.Age_groups_id = tblDefAgeGroups.age_group_id AND tblDefProducts.line_item_id = tblDefAgeGroups.line_item_id ";
							}
							if (Criteria == global::Utility.Utility.EnumProductHelpFor.SKUListWithNestedBarcodes)
							{
								if (!text5.Contains(",  tblDefAgeGroups.field_name AS [" + global::Utility.Utility.GetSystemConfigurationValue("Age Group", SQLHelper.CON_STR) + "]"))
								{
									text5 = text5 + ",  tblDefAgeGroups.field_name AS [" + global::Utility.Utility.GetSystemConfigurationValue("Age Group", SQLHelper.CON_STR) + "]";
								}
								if (!text7.Contains(" , [" + global::Utility.Utility.GetSystemConfigurationValue("Age Group", SQLHelper.CON_STR) + "] "))
								{
									text7 = text7 + " , [" + global::Utility.Utility.GetSystemConfigurationValue("Age Group", SQLHelper.CON_STR) + "] ";
								}
								if (!text6.Contains(" LEFT OUTER JOIN tblDefAgeGroups ON tblDefProducts.Age_groups_id = tblDefAgeGroups.age_group_id AND tblDefProducts.line_item_id = tblDefAgeGroups.line_item_id "))
								{
									text6 += " LEFT OUTER JOIN tblDefAgeGroups ON tblDefProducts.Age_groups_id = tblDefAgeGroups.age_group_id AND tblDefProducts.line_item_id = tblDefAgeGroups.line_item_id ";
								}
							}
						}
						else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "6", TextCompare: true) == 0)
						{
							if (!text2.Contains(",  tblDefPackagingCodes.field_name AS [" + global::Utility.Utility.GetSystemConfigurationValue("Packaging Type", SQLHelper.CON_STR) + "]"))
							{
								text2 = text2 + ",  tblDefPackagingCodes.field_name AS [" + global::Utility.Utility.GetSystemConfigurationValue("Packaging Type", SQLHelper.CON_STR) + "]";
							}
							if (!text4.Contains(" , [" + global::Utility.Utility.GetSystemConfigurationValue("Packaging Type", SQLHelper.CON_STR) + "] "))
							{
								text4 = text4 + " , [" + global::Utility.Utility.GetSystemConfigurationValue("Packaging Type", SQLHelper.CON_STR) + "] ";
							}
							if (!text3.Contains(" LEFT OUTER JOIN tblDefPackagingCodes ON tblDefProducts.Packaging_code_id = tblDefPackagingCodes.packaging_code_id AND tblDefProducts.line_item_id = tblDefPackagingCodes.line_item_id "))
							{
								text3 += " LEFT OUTER JOIN tblDefPackagingCodes ON tblDefProducts.Packaging_code_id = tblDefPackagingCodes.packaging_code_id AND tblDefProducts.line_item_id = tblDefPackagingCodes.line_item_id ";
							}
							if (Criteria == global::Utility.Utility.EnumProductHelpFor.SKUListWithNestedBarcodes)
							{
								if (!text5.Contains(",  tblDefPackagingCodes.field_name AS [" + global::Utility.Utility.GetSystemConfigurationValue("Packaging Type", SQLHelper.CON_STR) + "]"))
								{
									text5 = text5 + ",  tblDefPackagingCodes.field_name AS [" + global::Utility.Utility.GetSystemConfigurationValue("Packaging Type", SQLHelper.CON_STR) + "]";
								}
								if (!text7.Contains(" , [" + global::Utility.Utility.GetSystemConfigurationValue("Packaging Type", SQLHelper.CON_STR) + "] "))
								{
									text7 = text7 + " , [" + global::Utility.Utility.GetSystemConfigurationValue("Packaging Type", SQLHelper.CON_STR) + "] ";
								}
								if (!text6.Contains(" LEFT OUTER JOIN tblDefPackagingCodes ON tblDefProducts.Packaging_code_id = tblDefPackagingCodes.packaging_code_id AND tblDefProducts.line_item_id = tblDefPackagingCodes.line_item_id "))
								{
									text6 += " LEFT OUTER JOIN tblDefPackagingCodes ON tblDefProducts.Packaging_code_id = tblDefPackagingCodes.packaging_code_id AND tblDefProducts.line_item_id = tblDefPackagingCodes.line_item_id ";
								}
							}
						}
						else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "7", TextCompare: true) == 0)
						{
							if (!text2.Contains(",  tblDefCalendarSeasons.field_name AS [Cal Season]"))
							{
								text2 += ",  tblDefCalendarSeasons.field_name AS [Cal Season]";
							}
							if (!text4.Contains(" , [Cal Season]"))
							{
								text4 += " , [Cal Season]";
							}
							if (!text3.Contains(" LEFT OUTER JOIN tblDefCalendarSeasons ON tblDefProducts.calendar_season_id = tblDefCalendarSeasons.calendar_season_id "))
							{
								text3 += " LEFT OUTER JOIN tblDefCalendarSeasons ON tblDefProducts.calendar_season_id = tblDefCalendarSeasons.calendar_season_id ";
							}
							if (Criteria == global::Utility.Utility.EnumProductHelpFor.SKUListWithNestedBarcodes)
							{
								if (!text5.Contains(",  tblDefCalendarSeasons.field_name AS [Cal Season]"))
								{
									text5 += ",  tblDefCalendarSeasons.field_name AS [Cal Season]";
								}
								if (!text7.Contains(" , [Cal Season]"))
								{
									text7 += " , [Cal Season]";
								}
								if (!text6.Contains(" LEFT OUTER JOIN tblDefCalendarSeasons ON tblDefProducts.calendar_season_id = tblDefCalendarSeasons.calendar_season_id "))
								{
									text6 += " LEFT OUTER JOIN tblDefCalendarSeasons ON tblDefProducts.calendar_season_id = tblDefCalendarSeasons.calendar_season_id ";
								}
							}
						}
						else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "8", TextCompare: true) == 0)
						{
							if (!text2.Contains(",  cboProductGender.field_name AS [" + global::Utility.Utility.GetSystemConfigurationValue("Product Gender", SQLHelper.CON_STR) + "]"))
							{
								text2 = text2 + ",  cboProductGender.field_name AS [" + global::Utility.Utility.GetSystemConfigurationValue("Product Gender", SQLHelper.CON_STR) + "]";
							}
							if (!text4.Contains(" , [" + global::Utility.Utility.GetSystemConfigurationValue("Product Gender", SQLHelper.CON_STR) + "] "))
							{
								text4 = text4 + " , [" + global::Utility.Utility.GetSystemConfigurationValue("Product Gender", SQLHelper.CON_STR) + "] ";
							}
							if (!text3.Contains(" LEFT OUTER JOIN cboProductGender ON tblDefProducts.Gender = cboProductGender.Product_Gender_ID "))
							{
								text3 += " LEFT OUTER JOIN cboProductGender ON tblDefProducts.Gender = cboProductGender.Product_Gender_ID ";
							}
							if (Criteria == global::Utility.Utility.EnumProductHelpFor.SKUListWithNestedBarcodes)
							{
								if (!text5.Contains(",  cboProductGender.field_name AS [" + global::Utility.Utility.GetSystemConfigurationValue("Product Gender", SQLHelper.CON_STR) + "]"))
								{
									text5 = text5 + ",  cboProductGender.field_name AS [" + global::Utility.Utility.GetSystemConfigurationValue("Product Gender", SQLHelper.CON_STR) + "]";
								}
								if (!text7.Contains(" , [" + global::Utility.Utility.GetSystemConfigurationValue("Product Gender", SQLHelper.CON_STR) + "] "))
								{
									text7 = text7 + " , [" + global::Utility.Utility.GetSystemConfigurationValue("Product Gender", SQLHelper.CON_STR) + "] ";
								}
								if (!text6.Contains(" LEFT OUTER JOIN cboProductGender ON tblDefProducts.Gender = cboProductGender.Product_Gender_ID "))
								{
									text6 += " LEFT OUTER JOIN cboProductGender ON tblDefProducts.Gender = cboProductGender.Product_Gender_ID ";
								}
							}
						}
						else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "9", TextCompare: true) == 0)
						{
							if (!text2.Contains(",  tblDefProductValueAdditionBy.field_name AS [" + global::Utility.Utility.GetSystemConfigurationValue("Value Addition", SQLHelper.CON_STR) + "]"))
							{
								text2 = text2 + ",  tblDefProductValueAdditionBy.field_name AS [" + global::Utility.Utility.GetSystemConfigurationValue("Value Addition", SQLHelper.CON_STR) + "]";
							}
							if (!text4.Contains(" , [" + global::Utility.Utility.GetSystemConfigurationValue("Value Addition", SQLHelper.CON_STR) + "] "))
							{
								text4 = text4 + " , [" + global::Utility.Utility.GetSystemConfigurationValue("Value Addition", SQLHelper.CON_STR) + "] ";
							}
							if (!text3.Contains(" LEFT OUTER JOIN tblDefProductValueAdditionBy ON tblDefProducts.Value_addition_by_ID = tblDefProductValueAdditionBy.Value_Addition_By_ID "))
							{
								text3 += " LEFT OUTER JOIN tblDefProductValueAdditionBy ON tblDefProducts.Value_addition_by_ID = tblDefProductValueAdditionBy.Value_Addition_By_ID ";
							}
							if (Criteria == global::Utility.Utility.EnumProductHelpFor.SKUListWithNestedBarcodes)
							{
								if (!text5.Contains(",  tblDefProductValueAdditionBy.field_name AS [" + global::Utility.Utility.GetSystemConfigurationValue("Value Addition", SQLHelper.CON_STR) + "]"))
								{
									text5 = text5 + ",  tblDefProductValueAdditionBy.field_name AS [" + global::Utility.Utility.GetSystemConfigurationValue("Value Addition", SQLHelper.CON_STR) + "]";
								}
								if (!text7.Contains(" , [" + global::Utility.Utility.GetSystemConfigurationValue("Value Addition", SQLHelper.CON_STR) + "] "))
								{
									text7 = text7 + " , [" + global::Utility.Utility.GetSystemConfigurationValue("Value Addition", SQLHelper.CON_STR) + "] ";
								}
								if (!text6.Contains(" LEFT OUTER JOIN tblDefProductValueAdditionBy ON tblDefProducts.Value_addition_by_ID = tblDefProductValueAdditionBy.Value_Addition_By_ID "))
								{
									text6 += " LEFT OUTER JOIN tblDefProductValueAdditionBy ON tblDefProducts.Value_addition_by_ID = tblDefProductValueAdditionBy.Value_Addition_By_ID ";
								}
							}
						}
						else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "10", TextCompare: true) == 0)
						{
							if (!text2.Contains(",  cboProductLifeType.field_name AS [" + global::Utility.Utility.GetSystemConfigurationValue("Life Type", SQLHelper.CON_STR) + "]"))
							{
								text2 = text2 + ",  cboProductLifeType.field_name AS [" + global::Utility.Utility.GetSystemConfigurationValue("Life Type", SQLHelper.CON_STR) + "]";
							}
							if (!text4.Contains(" , [" + global::Utility.Utility.GetSystemConfigurationValue("Life Type", SQLHelper.CON_STR) + "] "))
							{
								text4 = text4 + " , [" + global::Utility.Utility.GetSystemConfigurationValue("Life Type", SQLHelper.CON_STR) + "] ";
							}
							if (!text3.Contains(" LEFT OUTER JOIN cboProductLifeType ON tblDefProducts.product_life_type = cboProductLifeType.Product_Life_Type_ID "))
							{
								text3 += " LEFT OUTER JOIN cboProductLifeType ON tblDefProducts.product_life_type = cboProductLifeType.Product_Life_Type_ID ";
							}
							if (Criteria == global::Utility.Utility.EnumProductHelpFor.SKUListWithNestedBarcodes)
							{
								if (!text5.Contains(",  cboProductLifeType.field_name AS [" + global::Utility.Utility.GetSystemConfigurationValue("Life Type", SQLHelper.CON_STR) + "]"))
								{
									text5 = text5 + ",  cboProductLifeType.field_name AS [" + global::Utility.Utility.GetSystemConfigurationValue("Life Type", SQLHelper.CON_STR) + "]";
								}
								if (!text7.Contains(" , [" + global::Utility.Utility.GetSystemConfigurationValue("Life Type", SQLHelper.CON_STR) + "] "))
								{
									text7 = text7 + " , [" + global::Utility.Utility.GetSystemConfigurationValue("Life Type", SQLHelper.CON_STR) + "] ";
								}
								if (!text6.Contains(" LEFT OUTER JOIN cboProductLifeType ON tblDefProducts.product_life_type = cboProductLifeType.Product_Life_Type_ID "))
								{
									text6 += " LEFT OUTER JOIN cboProductLifeType ON tblDefProducts.product_life_type = cboProductLifeType.Product_Life_Type_ID ";
								}
							}
						}
						else
						{
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "11", TextCompare: true) != 0)
							{
								continue;
							}
							if (!text2.Contains(",  tblDefSuppliers.field_name AS [Supplier]"))
							{
								text2 += ",  tblDefSuppliers.field_name AS [Supplier]";
							}
							if (!text4.Contains(" , [Supplier]"))
							{
								text4 += " , [Supplier]";
							}
							if (!text3.Contains(" LEFT OUTER JOIN tblDefSuppliers ON tblDefProducts.supplier_id = tblDefSuppliers.supplier_id "))
							{
								text3 += " LEFT OUTER JOIN tblDefSuppliers ON tblDefProducts.supplier_id = tblDefSuppliers.supplier_id ";
							}
							if (Criteria == global::Utility.Utility.EnumProductHelpFor.SKUListWithNestedBarcodes)
							{
								if (!text5.Contains(",  tblDefSuppliers.field_name AS [Supplier]"))
								{
									text5 += ",  tblDefSuppliers.field_name AS [Supplier]";
								}
								if (!text7.Contains(" , [Supplier]"))
								{
									text7 += " , [Supplier]";
								}
								if (!text6.Contains(" LEFT OUTER JOIN tblDefSuppliers ON tblDefProducts.supplier_id = tblDefSuppliers.supplier_id "))
								{
									text6 += " LEFT OUTER JOIN tblDefSuppliers ON tblDefProducts.supplier_id = tblDefSuppliers.supplier_id ";
								}
							}
						}
					}
				}
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				if (Criteria != global::Utility.Utility.EnumProductHelpFor.SKUListWithNestedBarcodes)
				{
					text2 = ", CASE WHEN (tblDefProducts.Pur_Con_factor IS NULL OR tblDefProducts.Pur_Con_factor = 0) THEN 1 ELSE tblDefProducts.Pur_Con_factor END AS [Pack Qty] ";
					text4 = ",SKUHelp.[Pack Qty], SKUHelp.Price * SKUHelp.[Pack Qty] * " + Conversions.ToString(global::Utility.Utility.gBaseCurrency) + " AS [Pack Price]";
					text2 = text2 + ",  cboProductGender.field_name AS [" + global::Utility.Utility.GetSystemConfigurationValue("Product Gender", SQLHelper.CON_STR) + "]";
					text4 = text4 + " , [" + global::Utility.Utility.GetSystemConfigurationValue("Product Gender", SQLHelper.CON_STR) + "] ";
					text3 += " LEFT OUTER JOIN cboProductGender ON tblDefProducts.Gender = cboProductGender.Product_Gender_ID ";
				}
				ProjectData.ClearProjectError();
			}
			string text9 = "0";
			bool.TryParse(global::Utility.Utility.GetSystemConfigurationValue("isEnablePriceIncludesVAT", SQLHelper.CON_STR), out var result2);
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(LoggedInUserType, "1", TextCompare: true) != 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version", SQLHelper.CON_STR), "f"), "3", TextCompare: true) == 0) ? true : false)
			{
				text = "select config_value from tblShopConfiguration where config_name = 'Shop_Line_Items' and shop_id = " + Conversions.ToString(intShopID);
				text9 = Conversions.ToString(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, text, null));
			}
			string text10 = string.Empty;
			string empty2 = string.Empty;
			string empty3 = string.Empty;
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(LoggedInUserType, "3", TextCompare: true) == 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Talk_Time", SQLHelper.CON_STR).ToUpper(), "CGRATE", TextCompare: true) != 0) ? true : false)
			{
				empty2 = ShopDAL.GetShopConfigurationValue(intShopID, "OneLoadUserName");
				empty3 = ShopDAL.GetShopConfigurationValue(intShopID, "OneLoadPassword");
				if (Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.OrObject(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(Interaction.IIf(Information.IsNothing(empty2), string.Empty, empty2), string.Empty, TextCompare: true), Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(Interaction.IIf(Information.IsNothing(empty3), string.Empty, empty3), string.Empty, TextCompare: true))))
				{
					text10 = " AND (ISNULL(tblDefLineItems.IsOneLoadLineItem, 0) = 0) ";
				}
			}
			else if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version", SQLHelper.CON_STR), "f"), "1", TextCompare: true) == 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Talk_Time", SQLHelper.CON_STR).ToUpper(), "CGRATE", TextCompare: true) != 0) ? true : false)
			{
				int num2 = 0;
				num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, "select top(1) shop_id from tblsecurityuser where isnull(shop_id,0) <> 0", null));
				empty2 = ShopDAL.GetShopConfigurationValue(num2, "OneLoadUserName");
				empty3 = ShopDAL.GetShopConfigurationValue(num2, "OneLoadPassword");
				if (Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.OrObject(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(Interaction.IIf(Information.IsNothing(empty2), string.Empty, empty2), string.Empty, TextCompare: true), Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(Interaction.IIf(Information.IsNothing(empty3), string.Empty, empty3), string.Empty, TextCompare: true))))
				{
					text10 = " AND (ISNULL(tblDefLineItems.IsOneLoadLineItem, 0) = 0) ";
				}
			}
			text9 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text9, Interaction.IIf(Information.IsNothing(text9) | Information.IsDBNull(text9) | Information.IsNothing(global::Utility.Utility.strPOSLineItemIDs) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text9, "", TextCompare: true) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text9, "0", TextCompare: true) == 0) | Information.IsDBNull(global::Utility.Utility.strPOSLineItemIDs) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.strPOSLineItemIDs, "", TextCompare: true) == 0), "", ",")), global::Utility.Utility.strPOSLineItemIDs));
			switch (Criteria)
			{
			case global::Utility.Utility.EnumProductHelpFor.ProductList:
				text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" SELECT line_item_id as [Line Item ID],NULL as [Product Item ID],product_id as [Product ID], Null as [Size ID], Null As [Combinition ID], Null as [Product Combinition ID], Product_code as [Product Code], item_name as [Product Name], Null AS [Line Item Name] , Null as [Size] , NULL as [Size Name], Null as [Combinition], Null as [Combinition Name], NULL as [Price], Null as [Cost Price], NULL as[Stock], '0' As VAT, isnUll(tblDefProducts.Other_Code,0) as [Other Code],  tblDefProducts.IsUserDefine as [Is User Define] ,'' as [Customer SKU Code] , Cost_Type as [Cost Type], Vat as [Vat Value] , case when(vat_type = '0' or vat_type = 'Percentage') then  'Percentage' else 'Value' end as [Vat Type], null as [ProductSorting],'FALSE' as IsLoyaltyClubItem , 'False' as IsOneLoadLineItem, 'Single' as Unit, 'False' as IsNestedBarcode , 0 as NestedBarcodeID,   '' as [Customer SKU Code 2], '' as [Customer SKU Code 3], '' as [Customer SKU Code 4], '' as  [Customer SKU Code 5]  , CASE WHEN (tblDefProducts.Pur_Con_factor IS NULL OR tblDefProducts.Pur_Con_factor = 0) THEN 1 ELSE tblDefProducts.Pur_Con_factor END AS ConFactor , Null as BlockedItemID, isnull(tblDefProducts.RFIDProduct,0) as RFIDProduct,isnull(tblDefProducts.HSCode,0) as [HSCode], Null as RRP,isnull(tblDefProducts.Tax_At_Retail_Price,0) as [Tax_At_Retail_Price], Isnull(NotForDiscount,0) as NotForDiscount, product_pic  FROM tblDefProducts WHERE 1=1 ", Interaction.IIf(strLineItemIDCriteria.Length > 0, " AND line_item_id IN (" + strLineItemIDCriteria + ")", "")), ""), Interaction.IIf(Information.IsNothing(text9) | Information.IsDBNull(text9) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text9, "0", TextCompare: true) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text9, "", TextCompare: true) == 0), "", Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" and line_item_id in (", Interaction.IIf(Information.IsNothing(text9) | Information.IsDBNull(text9), 0, text9)), ")"))), Interaction.IIf(num == 1, " ORDER BY  Product_code ", " ORDER BY  item_name")));
				break;
			case global::Utility.Utility.EnumProductHelpFor.ProductListWithAttributes:
				text2 = string.Empty;
				text3 = string.Empty;
				try
				{
					empty = global::Utility.Utility.GetSystemConfigurationValue("ProductAttributeSequence", SQLHelper.CON_STR);
					if (empty.Length > 0)
					{
						string[] array2 = empty.Split(',');
						foreach (string text17 in array2)
						{
							string left2 = text17;
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left2, "1", TextCompare: true) == 0)
							{
								if (!text2.Contains(", CASE WHEN (tblDefProducts.Pur_Con_factor IS NULL OR tblDefProducts.Pur_Con_factor = 0) THEN 1 ELSE tblDefProducts.Pur_Con_factor END AS [Pack Qty] "))
								{
									text2 += ", CASE WHEN (tblDefProducts.Pur_Con_factor IS NULL OR tblDefProducts.Pur_Con_factor = 0) THEN 1 ELSE tblDefProducts.Pur_Con_factor END AS [Pack Qty] ";
								}
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left2, "2", TextCompare: true) == 0)
							{
								if (!text2.Contains(",  tblDefCategory.field_name AS Category"))
								{
									text2 += ",  tblDefCategory.field_name AS Category";
								}
								if (!text3.Contains(" left outer JOIN tblDefCategory ON tblDefProducts.category_id = tblDefCategory.category_id AND tblDefProducts.line_item_id = tblDefCategory.line_item_id"))
								{
									text3 += " left outer JOIN tblDefCategory ON tblDefProducts.category_id = tblDefCategory.category_id AND tblDefProducts.line_item_id = tblDefCategory.line_item_id";
								}
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left2, "3", TextCompare: true) == 0)
							{
								if (!text2.Contains(",  tbldefdefects.field_name as [Sub Category]"))
								{
									text2 += ",  tbldefdefects.field_name as [Sub Category]";
								}
								if (!text3.Contains(" LEFT OUTER JOIN tblDefDefects ON tblDefProducts.subcategory_id = tblDefDefects.defect_id"))
								{
									text3 += " LEFT OUTER JOIN tblDefDefects ON  tblDefProducts.subcategory_id = tblDefDefects.defect_id";
								}
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left2, "4", TextCompare: true) == 0)
							{
								if (!text2.Contains(",  tblDefProductGroups.field_name AS [Product Group]"))
								{
									text2 += ",  tblDefProductGroups.field_name AS [Product Group]";
								}
								if (!text3.Contains(" LEFT OUTER JOIN tblDefProductGroups ON tblDefProducts.Product_group_id = tblDefProductGroups.product_group_id AND tblDefProducts.line_item_id = tblDefProductGroups.line_item_id"))
								{
									text3 += " LEFT OUTER JOIN tblDefProductGroups ON tblDefProducts.Product_group_id = tblDefProductGroups.product_group_id AND tblDefProducts.line_item_id = tblDefProductGroups.line_item_id";
								}
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left2, "5", TextCompare: true) == 0)
							{
								if (!text2.Contains(",  tblDefAgeGroups.field_name AS [" + global::Utility.Utility.GetSystemConfigurationValue("Age Group", SQLHelper.CON_STR) + "]"))
								{
									text2 = text2 + ",  tblDefAgeGroups.field_name AS [" + global::Utility.Utility.GetSystemConfigurationValue("Age Group", SQLHelper.CON_STR) + "]";
								}
								if (!text3.Contains(" LEFT OUTER JOIN tblDefAgeGroups ON tblDefProducts.Age_groups_id = tblDefAgeGroups.age_group_id AND tblDefProducts.line_item_id = tblDefAgeGroups.line_item_id "))
								{
									text3 += " LEFT OUTER JOIN tblDefAgeGroups ON tblDefProducts.Age_groups_id = tblDefAgeGroups.age_group_id AND tblDefProducts.line_item_id = tblDefAgeGroups.line_item_id ";
								}
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left2, "6", TextCompare: true) == 0)
							{
								if (!text2.Contains(",  tblDefPackagingCodes.field_name AS [" + global::Utility.Utility.GetSystemConfigurationValue("Packaging Type", SQLHelper.CON_STR) + "]"))
								{
									text2 = text2 + ",  tblDefPackagingCodes.field_name AS [" + global::Utility.Utility.GetSystemConfigurationValue("Packaging Type", SQLHelper.CON_STR) + "]";
								}
								if (!text3.Contains(" LEFT OUTER JOIN tblDefPackagingCodes ON tblDefProducts.Packaging_code_id = tblDefPackagingCodes.packaging_code_id AND tblDefProducts.line_item_id = tblDefPackagingCodes.line_item_id "))
								{
									text3 += " LEFT OUTER JOIN tblDefPackagingCodes ON tblDefProducts.Packaging_code_id = tblDefPackagingCodes.packaging_code_id AND tblDefProducts.line_item_id = tblDefPackagingCodes.line_item_id ";
								}
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left2, "7", TextCompare: true) == 0)
							{
								if (!text2.Contains(",  tblDefCalendarSeasons.field_name AS [Cal Season]"))
								{
									text2 += ",  tblDefCalendarSeasons.field_name AS [Cal Season]";
								}
								if (!text3.Contains(" LEFT OUTER JOIN tblDefCalendarSeasons ON tblDefProducts.calendar_season_id = tblDefCalendarSeasons.calendar_season_id "))
								{
									text3 += " LEFT OUTER JOIN tblDefCalendarSeasons ON tblDefProducts.calendar_season_id = tblDefCalendarSeasons.calendar_season_id ";
								}
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left2, "8", TextCompare: true) == 0)
							{
								if (!text2.Contains(",  cboProductGender.field_name AS [" + global::Utility.Utility.GetSystemConfigurationValue("Product Gender", SQLHelper.CON_STR) + "]"))
								{
									text2 = text2 + ",  cboProductGender.field_name AS [" + global::Utility.Utility.GetSystemConfigurationValue("Product Gender", SQLHelper.CON_STR) + "]";
								}
								if (!text3.Contains(" LEFT OUTER JOIN cboProductGender ON tblDefProducts.Gender = cboProductGender.Product_Gender_ID "))
								{
									text3 += " LEFT OUTER JOIN cboProductGender ON tblDefProducts.Gender = cboProductGender.Product_Gender_ID ";
								}
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left2, "9", TextCompare: true) == 0)
							{
								if (!text2.Contains(",  tblDefProductValueAdditionBy.field_name AS [" + global::Utility.Utility.GetSystemConfigurationValue("Value Addition", SQLHelper.CON_STR) + "]"))
								{
									text2 = text2 + ",  tblDefProductValueAdditionBy.field_name AS [" + global::Utility.Utility.GetSystemConfigurationValue("Value Addition", SQLHelper.CON_STR) + "]";
								}
								if (!text3.Contains(" LEFT OUTER JOIN tblDefProductValueAdditionBy ON tblDefProducts.Value_addition_by_ID = tblDefProductValueAdditionBy.Value_Addition_By_ID "))
								{
									text3 += " LEFT OUTER JOIN tblDefProductValueAdditionBy ON tblDefProducts.Value_addition_by_ID = tblDefProductValueAdditionBy.Value_Addition_By_ID ";
								}
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left2, "10", TextCompare: true) == 0)
							{
								if (!text2.Contains(",  cboProductLifeType.field_name AS [" + global::Utility.Utility.GetSystemConfigurationValue("Life Type", SQLHelper.CON_STR) + "]"))
								{
									text2 = text2 + ",  cboProductLifeType.field_name AS [" + global::Utility.Utility.GetSystemConfigurationValue("Life Type", SQLHelper.CON_STR) + "]";
								}
								if (!text3.Contains(" LEFT OUTER JOIN cboProductLifeType ON tblDefProducts.product_life_type = cboProductLifeType.Product_Life_Type_ID "))
								{
									text3 += " LEFT OUTER JOIN cboProductLifeType ON tblDefProducts.product_life_type = cboProductLifeType.Product_Life_Type_ID ";
								}
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left2, "11", TextCompare: true) == 0)
							{
								if (!text2.Contains(",  tblDefSuppliers.field_name AS [Supplier]"))
								{
									text2 += ",  tblDefSuppliers.field_name AS [Supplier]";
								}
								if (!text3.Contains(" LEFT OUTER JOIN tblDefSuppliers ON tblDefProducts.supplier_id = tblDefSuppliers.supplier_id "))
								{
									text3 += " LEFT OUTER JOIN tblDefSuppliers ON tblDefProducts.supplier_id = tblDefSuppliers.supplier_id ";
								}
							}
						}
					}
				}
				catch (Exception ex5)
				{
					ProjectData.SetProjectError(ex5);
					Exception ex6 = ex5;
					text2 = ", CASE WHEN (tblDefProducts.Pur_Con_factor IS NULL OR tblDefProducts.Pur_Con_factor = 0) THEN 1 ELSE tblDefProducts.Pur_Con_factor END AS [Pack Qty] ";
					text2 = text2 + ",  cboProductGender.field_name AS [" + global::Utility.Utility.GetSystemConfigurationValue("Product Gender", SQLHelper.CON_STR) + "]";
					text3 += " LEFT OUTER JOIN cboProductGender ON tblDefProducts.Gender = cboProductGender.Product_Gender_ID ";
					ProjectData.ClearProjectError();
				}
				text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(" SELECT tbldefProducts.line_item_id as [Line Item ID],NULL as [Product Item ID],product_id as [Product ID], Null as [Size ID], Null As [Combinition ID], Null as [Product Combinition ID], Product_code as [Product Code], item_name as [Product Name], Null AS [Line Item Name] , Null as [Size] , NULL as [Size Name], Null as [Combinition], Null as [Combinition Name], NULL as [Price], Null as [Cost Price], NULL as[Stock], '0' As VAT, isnUll(tblDefProducts.Other_Code,0) as [Other Code],  tblDefProducts.IsUserDefine as [Is User Define] ,'' as [Customer SKU Code] , Cost_Type as [Cost Type], Vat as [Vat Value] , case when(vat_type = '0' or vat_type = 'Percentage') then  'Percentage' else 'Value' end as [Vat Type], null as [ProductSorting],'FALSE' as IsLoyaltyClubItem, 'False' as IsOneLoadLineItem  ,'Single' As Unit,'False' as IsNestedBarcode , 0 as NestedBarcodeID,  '' as [Customer SKU Code 2], '' as [Customer SKU Code 3], '' as [Customer SKU Code 4], '' as  [Customer SKU Code 5] , CASE WHEN (tblDefProducts.Pur_Con_factor IS NULL OR tblDefProducts.Pur_Con_factor = 0) THEN 1 ELSE tblDefProducts.Pur_Con_factor END AS ConFactor, Null as BlockedItemID, isnull(tblDefProducts.RFIDProduct,0) as RFIDProduct,isnull(tblDefProducts.HSCode,0) as [HSCode], Null as RRP,isnull(tblDefProducts.Tax_At_Retail_Price,0) as [Tax_At_Retail_Price], Isnull(NotForDiscount,0) as NotForDiscount, product_pic " + text2, " FROM tblDefProducts "), text3), " WHERE 1=1 "), ""), Interaction.IIf(strLineItemIDCriteria.Length > 0, " AND line_item_id IN (" + strLineItemIDCriteria + ")", "")), ""), Interaction.IIf(Information.IsNothing(text9) | Information.IsDBNull(text9) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text9, "0", TextCompare: true) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text9, "", TextCompare: true) == 0), "", Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" and line_item_id in (", Interaction.IIf(Information.IsNothing(text9) | Information.IsDBNull(text9), 0, text9)), ")"))), Interaction.IIf(num == 1, " ORDER BY  Product_code ", " ORDER BY  item_name")));
				break;
			case global::Utility.Utility.EnumProductHelpFor.SKUList:
				if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("RetailPriceMethodology", SQLHelper.CON_STR), "2", TextCompare: true) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("RetailPriceMethodology", SQLHelper.CON_STR), "3", TextCompare: true) == 0))
				{
					if (Information.IsNothing(dtDateForRetailPrice))
					{
						dtDateForRetailPrice = DateTime.Today;
					}
					string text22 = " SELECT     line_item_id AS [Line Item ID], Product_Item_ID AS [Product Item ID], Product_ID AS [Product ID], size_id AS [Size ID],  combinition_id AS [Combinition ID], product_combinition_id AS [Product Combinition ID], Product_code AS [Product Code],  item_name AS [Product Name], NULL AS [Line Item Name], SizeCode AS [Size], SizeName AS [Size Name], CombinitionCode AS Combinition, CombinitionName   AS [Combinition Name], ISNULL(ShopBasedSKUPrices.Price, SKUHelp.Price) as Price, [Cost Price] AS [Cost Price], NULL AS Stock, VAT , isnUll(Other_Code,0) as [Other Code] ,  [Is User Define], [Customer SKU Code], [Cost Type], [Vat Value], [Vat Type],[ProductSorting], IsLoyaltyClubItem,isnull(IsOneLoadLineItem,0) IsOneLoadLineItem   ,'Single' as Unit ,'False' as IsNestedBarcode , 0 as NestedBarcodeID, [Customer SKU Code 2] , [Customer SKU Code 3], [Customer SKU Code 4], [Customer SKU Code 5]  ,  ConFactor , BlockedItemID  , RFIDProduct,isnull(HSCode,0) as [HSCode], isnull(SKUHelp.RRP,0) as RRP,isnull(Tax_At_Retail_Price,0) as [Tax_At_Retail_Price], Isnull(NotForDiscount,0) as NotForDiscount, product_pic  FROM ( ";
					if (global::Utility.Utility.gblnMultiCurrencyON)
					{
						string text23 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(" SELECT tblProductItem.Avg_Cost_Price * " + Conversions.ToString(global::Utility.Utility.gBaseCurrency), " as [Cost Price], tblDefProducts.line_item_id, tblProductItem.Product_Item_ID, tblDefProducts.Product_ID,tblDefSizes.size_id, tblDefCombinitions.combinition_id , '' as product_combinition_id ,   CASE WHEN IsNull(IsAssortmentEnabled, 0) = 0 THEN  tblDefProducts.Product_number  ELSE  tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code END AS Product_code , tblDefProducts.item_name as item_name, tblDefSizes.field_code as SizeCode ,  tblDefSizes.field_name AS SizeName, tblDefCombinitions.field_code as CombinitionCode, tblDefCombinitions.field_name AS CombinitionName, CASE WHEN (ShopBasePrice.Item_id IS null ) THEN tblDefProductPrice.product_price * "), Conversions.ToString(global::Utility.Utility.gBaseCurrency)), " ELSE ShopBasePrice.Price END as Price, VAT ,    ISNULL(dbo.tblDefProducts.Other_Code, 0) AS [Other_Code],  tblDefProducts.IsUserDefine as [Is User Define], tblProductItem.CustomerSKUCode as [Customer SKU Code] , tblDefProducts.Cost_Type as [Cost Type] , CONVERT(Decimal(9,2), ROUND(ISNULL( Case When VAT_type ='0' or VAT_type ='Percentage' Then ( "), Interaction.IIf(result2, " tblDefProductPrice.product_price - tblDefProductPrice.product_price / (1 + (VAT /100))", "tblDefProductPrice.product_price * VAT /100 ")), " ) Else VAT END,0),2),2) as [Vat Value] , case when(vat_type = '0' or vat_type = 'Percentage') then  'Percentage' else 'Value' end as [Vat Type],tblDefProducts.Product_number as [ProductSorting], ISNULL(IsLoyalityClubItem,0) IsLoyaltyClubItem "), " ,isnull(IsOneLoadLineItem,0) IsOneLoadLineItem, CustomerSKUCode2 as [Customer SKU Code 2], CustomerSKUCode3 as [Customer SKU Code 3], CustomerSKUCode4 as [Customer SKU Code 4], CustomerSKUCode5 as  [Customer SKU Code 5]  "), " , CASE WHEN (tblDefProducts.Pur_Con_factor IS NULL OR tblDefProducts.Pur_Con_factor = 0) THEN 1 ELSE tblDefProducts.Pur_Con_factor END AS ConFactor, isnull(tblDefProducts.RFIDProduct,0) as RFIDProduct,isnull(HSCode,0) as [HSCode], tblDefProductPrice.RRP * "), global::Utility.Utility.gBaseCurrency), " as RRP,isnull(Tax_At_Retail_Price,0) as [Tax_At_Retail_Price], Isnull(NotForDiscount,0) as NotForDiscount, product_pic  "), "     FROM tblDefLineItems  INNER JOIN  tblDefProducts ON tblDefLineItems.Line_Item_ID = tblDefProducts.Line_Item_ID INNER JOIN tblProductItem  ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN tblDefCombinitions ON tblProductItem.Combinition_ID = tblDefCombinitions.combinition_id "), "\t\tINNER JOIN tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id  "), " LEFT OUTER JOIN (select Item_id, price from tblDefProductPriceShopBased where Shop_id= "), intShopID), " ) ShopBasePrice on  tblProductItem.product_item_id = ShopBasePrice .Item_id  "), "\t    WHERE  ((convert(datetime,'"), dtDateForRetailPrice.Value.ToString("dd/MMM/yyyy")), "',102) >= Start_Date "), "     and convert(datetime,'"), dtDateForRetailPrice.Value.ToString("dd/MMM/yyyy")), "',102) <= tblDefProductPrice.End_date and tblDefProductPrice.end_date is not null) "), "     OR (convert(datetime,'"), dtDateForRetailPrice.Value.ToString("dd/MMM/yyyy")), "',102) >= Start_Date and tblDefProductPrice.End_Date is null)) AND tblDefProducts.status = 1  "), "     "), Interaction.IIf(strLineItemIDCriteria.Length > 0, " AND ( tblDefProducts.Line_Item_Id IN (" + strLineItemIDCriteria + "))", "")), ""), text10), " )  SKUHelp  Left Outer Join "), " (select * from dbo.tblDefProductPriceShopBased where Shop_id = "), intShopID), ") as ShopBasedSKUPrices ON ShopBasedSKUPrices.Item_id = SKUHelp.Product_item_ID "), " left outer join (select Product_Item_ID as BlockedItemID  from tblBlockPrdctsForSale where ShopID = "), intShopID), ") blk on SKUHelp.product_Item_ID = blk.BlockedItemID "), Interaction.IIf(Information.IsNothing(text9) | Information.IsDBNull(text9) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text9, "0", TextCompare: true) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text9, "", TextCompare: true) == 0), "", Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" WHERE line_item_id in (", Interaction.IIf(Information.IsNothing(text9) | Information.IsDBNull(text9), 0, text9)), ")"))), Interaction.IIf(num == 1, " ORDER BY  [ProductSorting],[Combinition],[Size] ", " ORDER BY  item_name,[Combinition],[Size]")));
						text = text22 + " " + text23;
					}
					else
					{
						string text24 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" SELECT tblProductItem.Avg_Cost_Price as [Cost Price], tblDefProducts.line_item_id, tblProductItem.Product_Item_ID, tblDefProducts.Product_ID,tblDefSizes.size_id, tblDefCombinitions.combinition_id , '' as product_combinition_id ,   CASE WHEN IsNull(IsAssortmentEnabled, 0) = 0 THEN  tblDefProducts.Product_number  ELSE  tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code END AS Product_code , tblDefProducts.item_name as item_name, tblDefSizes.field_code as SizeCode ,  tblDefSizes.field_name AS SizeName, tblDefCombinitions.field_code as CombinitionCode, tblDefCombinitions.field_name AS CombinitionName,   case when (isnull(tbldefProducts.FloatingPrice,0) = 1) then  tblDefProductPrice.product_price * isnull(FloatPrice.Exchange_Rate,1) else  tblDefProductPrice.product_price end as Price, VAT ,    ISNULL(dbo.tblDefProducts.Other_Code, 0) AS [Other_Code],  tblDefProducts.IsUserDefine as [Is User Define], tblProductItem.CustomerSKUCode as [Customer SKU Code] , tblDefProducts.Cost_Type as [Cost Type] , CONVERT(Decimal(9,2), ROUND(ISNULL( Case When VAT_type ='0' or VAT_type ='Percentage' Then ( ", Interaction.IIf(result2, " case when (isnull(tbldefProducts.FloatingPrice,0) = 1) then (tblDefProductPrice.product_price * isnull(FloatPrice.Exchange_Rate,1)) - (tblDefProductPrice.product_price * isnull(FloatPrice.Exchange_Rate,1)) / (1 + (VAT /100)) else tblDefProductPrice.product_price - tblDefProductPrice.product_price / (1 + (VAT /100)) end", "case when (isnull(tbldefProducts.FloatingPrice,0) = 1) then tblDefProductPrice.product_price * isnull(FloatPrice.Exchange_Rate,1) * VAT /100 else tblDefProductPrice.product_price * VAT /100 end ")), " ) Else VAT END,0),2),2) as [Vat Value] , case when(vat_type = '0' or vat_type = 'Percentage') then  'Percentage' else 'Value' end as [Vat Type],tblDefProducts.Product_number as [ProductSorting], ISNULL(IsLoyalityClubItem,0) IsLoyaltyClubItem "), " , isnull(IsOneLoadLineItem,0) IsOneLoadLineItem, CustomerSKUCode2 as [Customer SKU Code 2], CustomerSKUCode3 as [Customer SKU Code 3], CustomerSKUCode4 as [Customer SKU Code 4], CustomerSKUCode5 as  [Customer SKU Code 5]"), " , CASE WHEN (tblDefProducts.Pur_Con_factor IS NULL OR tblDefProducts.Pur_Con_factor = 0) THEN 1 ELSE tblDefProducts.Pur_Con_factor END AS ConFactor, isnull(tblDefProducts.RFIDProduct,0) as RFIDProduct,isnull(HSCode,0) as [HSCode],tblDefProductPrice.RRP as RRP,isnull(Tax_At_Retail_Price,0) as [Tax_At_Retail_Price], Isnull(NotForDiscount,0) as NotForDiscount, product_pic "), "     FROM tblDefLineItems  INNER JOIN  tblDefProducts ON tblDefLineItems.Line_Item_ID = tblDefProducts.Line_Item_ID INNER JOIN tblProductItem  ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN tblDefCombinitions ON tblProductItem.Combinition_ID = tblDefCombinitions.combinition_id "), "\t\tINNER JOIN tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id  "), "  left outer join (select Exchange_Rate, currency_id from tblCurrencyRates where End_date is null ) as FloatPrice on tblDefProducts.CurrencyID = FloatPrice.Currency_ID"), "\t    WHERE  ((convert(datetime,'"), dtDateForRetailPrice.Value.ToString("dd/MMM/yyyy")), "',102) >= Start_Date "), "     and convert(datetime,'"), dtDateForRetailPrice.Value.ToString("dd/MMM/yyyy")), "',102) <= tblDefProductPrice.End_date and tblDefProductPrice.end_date is not null) "), "     OR (convert(datetime,'"), dtDateForRetailPrice.Value.ToString("dd/MMM/yyyy")), "',102) >= Start_Date and tblDefProductPrice.End_Date is null)) AND tblDefProducts.status = 1  "), "     "), Interaction.IIf(strLineItemIDCriteria.Length > 0, " AND ( tblDefProducts.Line_Item_Id IN (" + strLineItemIDCriteria + "))", "")), ""), text10), " )  SKUHelp  Left Outer Join "), " (select * from dbo.tblDefProductPriceShopBased where Shop_id = "), intShopID), ") as ShopBasedSKUPrices ON ShopBasedSKUPrices.Item_id = SKUHelp.Product_item_ID "), " left outer join (select Product_Item_ID as BlockedItemID  from tblBlockPrdctsForSale where ShopID = "), intShopID), ") blk on SKUHelp.product_Item_ID = blk.BlockedItemID "), Interaction.IIf(Information.IsNothing(text9) | Information.IsDBNull(text9) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text9, "0", TextCompare: true) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text9, "", TextCompare: true) == 0), "", Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" WHERE line_item_id in (", Interaction.IIf(Information.IsNothing(text9) | Information.IsDBNull(text9), 0, text9)), ")"))), Interaction.IIf(num == 1, " ORDER BY  [ProductSorting],[Combinition],[Size] ", " ORDER BY  item_name,[Combinition],[Size]")));
						text = text22 + " " + text24;
					}
				}
				else
				{
					if (Information.IsNothing(dtDateForRetailPrice))
					{
						dtDateForRetailPrice = DateTime.Today;
					}
					string text25 = " SELECT     line_item_id AS [Line Item ID], Product_Item_ID AS [Product Item ID], Product_ID AS [Product ID], size_id AS [Size ID],  combinition_id AS [Combinition ID], product_combinition_id AS [Product Combinition ID], Product_code AS [Product Code],  item_name AS [Product Name], NULL AS [Line Item Name], SizeCode AS [Size], SizeName AS [Size Name], CombinitionCode AS Combinition, CombinitionName   AS [Combinition Name], skuHelp.Price AS Price, [Cost Price] AS [Cost Price], NULL AS Stock, VAT , isnUll(Other_Code,0) as [Other Code] ,  [Is User Define], [Customer SKU Code], [Cost Type], [Vat Value], [Vat Type],[ProductSorting], IsLoyaltyClubItem, isnull(IsOneLoadLineItem,0) IsOneLoadLineItem,'Single' as Unit ,'False' as IsNestedBarcode , 0 as NestedBarcodeID, [Customer SKU Code 2] , [Customer SKU Code 3], [Customer SKU Code 4], [Customer SKU Code 5],  ConFactor, BlockedItemID, RFIDProduct,isnull(HSCode,0) as [HSCode], isnull (Skuhelp.RRP,0) as RRP,isnull(Tax_At_Retail_Price,0) as [Tax_At_Retail_Price], Isnull(NotForDiscount,0) as NotForDiscount, product_pic  FROM ( ";
					if (global::Utility.Utility.gblnMultiCurrencyON)
					{
						string text26 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(" SELECT tblProductItem.Avg_Cost_Price * " + Conversions.ToString(global::Utility.Utility.gBaseCurrency), " as [Cost Price], tblDefProducts.line_item_id, tblProductItem.Product_Item_ID, tblDefProducts.Product_ID,tblDefSizes.size_id, tblDefCombinitions.combinition_id , '' as product_combinition_id ,   CASE WHEN IsNull(IsAssortmentEnabled, 0) = 0 THEN  tblDefProducts.Product_number  ELSE  tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code END AS Product_code , tblDefProducts.item_name as item_name, tblDefSizes.field_code as SizeCode ,  tblDefSizes.field_name AS SizeName, tblDefCombinitions.field_code as CombinitionCode, tblDefCombinitions.field_name AS CombinitionName, CASE WHEN (ShopBasePrice.Item_id IS null ) THEN tblDefProductPrice.product_price * "), Conversions.ToString(global::Utility.Utility.gBaseCurrency)), " ELSE ShopBasePrice.Price END as Price, VAT ,    ISNULL(dbo.tblDefProducts.Other_Code, 0) AS [Other_Code],  tblDefProducts.IsUserDefine as [Is User Define], tblProductItem.CustomerSKUCode as [Customer SKU Code] , tblDefProducts.Cost_Type as [Cost Type] , CONVERT(Decimal(9,2), ROUND(ISNULL( Case When VAT_type ='0' or VAT_type ='Percentage' Then ( "), Interaction.IIf(result2, " tblDefProductPrice.product_price - tblDefProductPrice.product_price / (1 + (VAT /100))", "tblDefProductPrice.product_price * VAT /100 ")), " ) Else VAT END,0),2),2) as [Vat Value] , case when(vat_type = '0' or vat_type = 'Percentage') then  'Percentage' else 'Value' end as [Vat Type],tblDefProducts.Product_number as [ProductSorting], ISNULL(IsLoyalityClubItem,0) IsLoyaltyClubItem  "), " , isnull(IsOneLoadLineItem,0) IsOneLoadLineItem, CustomerSKUCode2 as [Customer SKU Code 2], CustomerSKUCode3 as [Customer SKU Code 3], CustomerSKUCode4 as [Customer SKU Code 4], CustomerSKUCode5 as  [Customer SKU Code 5] "), " , CASE WHEN (tblDefProducts.Pur_Con_factor IS NULL OR tblDefProducts.Pur_Con_factor = 0) THEN 1 ELSE tblDefProducts.Pur_Con_factor END AS ConFactor, isnull(tblDefProducts.RFIDProduct,0) as RFIDProduct,isnull(HSCode,0) as [HSCode], isnull(tbldefproductprice.RRP,0) as RRP,isnull(Tax_At_Retail_Price,0) as [Tax_At_Retail_Price], Isnull(NotForDiscount,0) as NotForDiscount, product_pic "), "     FROM tblDefLineItems  INNER JOIN  tblDefProducts ON tblDefLineItems.Line_Item_ID = tblDefProducts.Line_Item_ID INNER JOIN tblProductItem  ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN tblDefCombinitions ON tblProductItem.Combinition_ID = tblDefCombinitions.combinition_id "), "\t\tINNER JOIN tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id  "), " LEFT OUTER JOIN (select Item_id, price from tblDefProductPriceShopBased where Shop_id= "), intShopID), " ) ShopBasePrice on  tblProductItem.product_item_id = ShopBasePrice .Item_id  "), "\t    WHERE  ((convert(datetime,'"), dtDateForRetailPrice.Value.ToString("dd/MMM/yyyy")), "',102) >= Start_Date "), "     and convert(datetime,'"), dtDateForRetailPrice.Value.ToString("dd/MMM/yyyy")), "',102) <= tblDefProductPrice.End_date and tblDefProductPrice.end_date is not null) "), "     OR (convert(datetime,'"), dtDateForRetailPrice.Value.ToString("dd/MMM/yyyy")), "',102) >= Start_Date and tblDefProductPrice.End_Date is null)) AND tblDefProducts.status = 1  "), "     "), Interaction.IIf(strLineItemIDCriteria.Length > 0, " AND ( tblDefProducts.Line_Item_Id IN (" + strLineItemIDCriteria + "))", "")), ""), text10), " )  SKUHelp  Left Outer Join "), " (select * from dbo.tblDefProductPriceShopBased where Shop_id = "), intShopID), ") as ShopBasedSKUPrices ON ShopBasedSKUPrices.Item_id = SKUHelp.Product_item_ID "), " left outer join (select Product_Item_ID as BlockedItemID  from tblBlockPrdctsForSale where ShopID = "), intShopID), ") blk on SKUHelp.product_Item_ID = blk.BlockedItemID "), Interaction.IIf(Information.IsNothing(text9) | Information.IsDBNull(text9) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text9, "0", TextCompare: true) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text9, "", TextCompare: true) == 0), "", Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" WHERE line_item_id in (", Interaction.IIf(Information.IsNothing(text9) | Information.IsDBNull(text9), 0, text9)), ")"))), Interaction.IIf(num == 1, " ORDER BY  [ProductSorting],[Combinition],[Size] ", " ORDER BY  item_name,[Combinition],[Size]")));
						text = text25 + " " + text26;
					}
					else
					{
						string text27 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" SELECT tblProductItem.Avg_Cost_Price as [Cost Price], tblDefProducts.line_item_id, tblProductItem.Product_Item_ID, tblDefProducts.Product_ID,tblDefSizes.size_id, tblDefCombinitions.combinition_id , '' as product_combinition_id ,   CASE WHEN IsNull(IsAssortmentEnabled, 0) = 0 THEN  tblDefProducts.Product_number  ELSE  tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code END AS Product_code , tblDefProducts.item_name as item_name, tblDefSizes.field_code as SizeCode ,  tblDefSizes.field_name AS SizeName, tblDefCombinitions.field_code as CombinitionCode, tblDefCombinitions.field_name AS CombinitionName, case when (isnull(tbldefProducts.FloatingPrice,0) = 1) then  tblDefProductPrice.product_price * isnull(FloatPrice.Exchange_Rate,1) else  tblDefProductPrice.product_price end as Price,  VAT,    ISNULL(dbo.tblDefProducts.Other_Code, 0) AS [Other_Code],  tblDefProducts.IsUserDefine as [Is User Define], tblProductItem.CustomerSKUCode as [Customer SKU Code] , tblDefProducts.Cost_Type as [Cost Type]  ,  CONVERT(Decimal(9,2), ROUND(ISNULL( Case When VAT_type ='0' or VAT_type ='Percentage' Then ( ", Interaction.IIf(result2, " case when (isnull(tbldefProducts.FloatingPrice,0) = 1) then (tblDefProductPrice.product_price * isnull(FloatPrice.Exchange_Rate,1)) - (tblDefProductPrice.product_price * isnull(FloatPrice.Exchange_Rate,1)) / (1 + (VAT /100)) else tblDefProductPrice.product_price - tblDefProductPrice.product_price / (1 + (VAT /100)) end", "case when (isnull(tbldefProducts.FloatingPrice,0) = 1) then tblDefProductPrice.product_price * isnull(FloatPrice.Exchange_Rate,1) * VAT /100 else tblDefProductPrice.product_price * VAT /100 end ")), " ) Else VAT END,0),2),2)  as [Vat Value] , case when(vat_type = '0' or vat_type = 'Percentage') then  'Percentage' else 'Value' end as [Vat Type],tblDefProducts.Product_number as [ProductSorting], ISNULL(IsLoyalityClubItem,0) IsLoyaltyClubItem "), " ,  isnull(IsOneLoadLineItem,0) IsOneLoadLineItem, CustomerSKUCode2 as [Customer SKU Code 2], CustomerSKUCode3 as [Customer SKU Code 3], CustomerSKUCode4 as [Customer SKU Code 4], CustomerSKUCode5 as  [Customer SKU Code 5]  "), " , CASE WHEN (tblDefProducts.Pur_Con_factor IS NULL OR tblDefProducts.Pur_Con_factor = 0) THEN 1 ELSE tblDefProducts.Pur_Con_factor END AS ConFactor, isnull(tblDefProducts.RFIDProduct,0) as RFIDProduct,isnull(HSCode,0) as [HSCode], isnull(tbldefproductprice.RRP,0) as RRP,isnull(Tax_At_Retail_Price,0) as [Tax_At_Retail_Price], Isnull(NotForDiscount,0) as NotForDiscount, product_pic "), "     FROM tblDefLineItems  INNER JOIN  tblDefProducts ON tblDefLineItems.Line_Item_ID = tblDefProducts.Line_Item_ID INNER JOIN tblProductItem  ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN tblDefCombinitions ON tblProductItem.Combinition_ID = tblDefCombinitions.combinition_id "), "\t\tINNER JOIN tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id  "), "  left outer join (select Exchange_Rate, currency_id from tblCurrencyRates where End_date is null ) as FloatPrice on tblDefProducts.CurrencyID = FloatPrice.Currency_ID"), "\t    WHERE  ((convert(datetime,'"), dtDateForRetailPrice.Value.ToString("dd/MMM/yyyy")), "',102) >= Start_Date "), "     and convert(datetime,'"), dtDateForRetailPrice.Value.ToString("dd/MMM/yyyy")), "',102) <= tblDefProductPrice.End_date and tblDefProductPrice.end_date is not null) "), "     OR (convert(datetime,'"), dtDateForRetailPrice.Value.ToString("dd/MMM/yyyy")), "',102) >= Start_Date and tblDefProductPrice.End_Date is null)) AND tblDefProducts.status = 1  "), "     "), Interaction.IIf(strLineItemIDCriteria.Length > 0, " AND ( tblDefProducts.Line_Item_Id IN (" + strLineItemIDCriteria + "))", "")), ""), text10), " )  SKUHelp "), " left outer join (select Product_Item_ID as BlockedItemID  from tblBlockPrdctsForSale where ShopID = "), intShopID), ") blk on SKUHelp.product_Item_ID = blk.BlockedItemID "), Interaction.IIf(Information.IsNothing(text9) | Information.IsDBNull(text9) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text9, "", TextCompare: true) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text9, "0", TextCompare: true) == 0), "", Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" WHERE line_item_id in (", Interaction.IIf(Information.IsNothing(text9) | Information.IsDBNull(text9), 0, text9)), ")"))), Interaction.IIf(num == 1, " ORDER BY  [ProductSorting],[Combinition],[Size] ", " ORDER BY  item_name,[Combinition],[Size]")));
						text = text25 + " " + text27;
					}
				}
				break;
			case global::Utility.Utility.EnumProductHelpFor.SKUShopWiseList:
				if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("RetailPriceMethodology", SQLHelper.CON_STR), "2", TextCompare: true) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("RetailPriceMethodology", SQLHelper.CON_STR), "3", TextCompare: true) == 0))
				{
					if (Information.IsNothing(dtDateForRetailPrice))
					{
						dtDateForRetailPrice = DateTime.Today;
					}
					string text18 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" SELECT     line_item_id AS [Line Item ID], SKUHelp.Product_Item_ID AS [Product Item ID], Product_ID AS [Product ID], size_id AS [Size ID],  combinition_id AS [Combinition ID], product_combinition_id AS [Product Combinition ID], Product_code AS [Product Code],  item_name AS [Product Name], NULL AS [Line Item Name], SizeCode AS [Size], SizeName AS [Size Name], CombinitionCode AS Combinition, CombinitionName   AS [Combinition Name], ISNULL(ShopBasedSKUPrices.Price, SKUHelp.Price) as Price, [Cost Price] AS [Cost Price],", Interaction.IIf(intShopID != 0, " tblShopProductInventory.Quantity ", " 0 ")), "  as [Stock], VAT , isnUll(Other_Code,0) as [Other Code],  [Is User Define] , [Customer SKU Code] , [Cost Type], [Vat Value],  [Vat Type],[ProductSorting], IsLoyaltyClubItem "), " , isnull(IsOneLoadLineItem,0) IsOneLoadLineItem ,'Single' as Unit, 'False' as IsNestedBarcode , 0 as NestedBarcodeID,  '' as [Customer SKU Code 2], '' as [Customer SKU Code 3], '' as [Customer SKU Code 4], '' as  [Customer SKU Code 5] ,  ConFactor , BlockedItemID ,RFIDProduct,isnull(HSCode,0) as [HSCode], isnull(skuhelp.rrp,0) as RRP,isnull(Tax_At_Retail_Price,0) as [Tax_At_Retail_Price], Isnull(NotForDiscount,0) as NotForDiscount, product_pic "));
					text18 += text4;
					text18 += "  FROM ( ";
					string text19;
					if (global::Utility.Utility.gblnMultiCurrencyON)
					{
						text19 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(" SELECT tblProductItem.Avg_Cost_Price * " + Conversions.ToString(global::Utility.Utility.gBaseCurrency), " as [Cost Price], tblDefProducts.line_item_id, tblProductItem.Product_Item_ID, tblDefProducts.Product_ID,tblDefSizes.size_id, tblDefCombinitions.combinition_id , '' as product_combinition_id ,  CASE WHEN IsNull(IsAssortmentEnabled, 0) = 0 THEN  tblDefProducts.Product_number  ELSE  tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code END AS Product_code , tblDefProducts.item_name as item_name, tblDefSizes.field_code as SizeCode ,  tblDefSizes.field_name AS SizeName, tblDefCombinitions.field_code as CombinitionCode, tblDefCombinitions.field_name AS CombinitionName, CASE WHEN (ShopBasePrice.Item_id IS null ) THEN tblDefProductPrice.product_price * "), Conversions.ToString(global::Utility.Utility.gBaseCurrency)), " ELSE ShopBasePrice.Price END as Price  , VAT, isnUll(Other_Code,0) as [Other_Code] ,  tblDefProducts.IsUserDefine as [Is User Define], tblProductItem.CustomerSKUCode as [Customer SKU Code] , tblDefProducts.Cost_Type as [Cost Type],  CONVERT(Decimal(9,2), ROUND(ISNULL( Case When VAT_type ='0' or VAT_type ='Percentage' Then ( "), Interaction.IIf(result2, " tblDefProductPrice.product_price - tblDefProductPrice.product_price / (1 + (VAT /100))", "tblDefProductPrice.product_price * VAT /100 ")), " ) Else VAT END,0),2),2)  as [Vat Value] , case when(vat_type = '0' or vat_type = 'Percentage') then  'Percentage' else 'Value' end as [Vat Type] ,tblDefProducts.Product_number as [ProductSorting], ISNULL(IsLoyalityClubItem,0) IsLoyaltyClubItem, isnull(IsOneLoadLineItem, 0) IsOneLoadLineItem  "));
						text19 += text2;
						text19 = text19 + " , CASE WHEN (tblDefProducts.Pur_Con_factor IS NULL OR tblDefProducts.Pur_Con_factor = 0) THEN 1 ELSE tblDefProducts.Pur_Con_factor END AS ConFactor, isnull(tblDefProducts.RFIDProduct,0) as RFIDProduct,isnull(HSCode,0) as [HSCode], isnull(tbldefproductprice.RRP, 0) as RRP,isnull(Tax_At_Retail_Price,0) as [Tax_At_Retail_Price], Isnull(NotForDiscount,0) as NotForDiscount, product_pic      FROM tblDefLineItems  INNER JOIN  tblDefProducts ON tblDefLineItems.Line_Item_ID = tblDefProducts.Line_Item_ID INNER JOIN tblProductItem  ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN tblDefCombinitions ON tblProductItem.Combinition_ID = tblDefCombinitions.combinition_id \t\t INNER JOIN tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id   LEFT OUTER JOIN (select Item_id, price from tblDefProductPriceShopBased where Shop_id= " + Conversions.ToString(intShopID) + " ) ShopBasePrice on  tblProductItem.product_item_id = ShopBasePrice .Item_id  ";
					}
					else
					{
						text19 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" SELECT tblProductItem.Avg_Cost_Price as [Cost Price], tblDefProducts.line_item_id, tblProductItem.Product_Item_ID, tblDefProducts.Product_ID,tblDefSizes.size_id, tblDefCombinitions.combinition_id , '' as product_combinition_id ,  CASE WHEN IsNull(IsAssortmentEnabled, 0) = 0 THEN  tblDefProducts.Product_number  ELSE  tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code END AS Product_code , tblDefProducts.item_name as item_name, tblDefSizes.field_code as SizeCode ,  tblDefSizes.field_name AS SizeName, tblDefCombinitions.field_code as CombinitionCode, tblDefCombinitions.field_name AS CombinitionName, case when (isnull(tbldefProducts.FloatingPrice,0) = 1) then  tblDefProductPrice.product_price * isnull(FloatPrice.Exchange_Rate,1) else  tblDefProductPrice.product_price end as Price , VAT, isnUll(Other_Code,0) as [Other_Code] ,  tblDefProducts.IsUserDefine as [Is User Define], tblProductItem.CustomerSKUCode as [Customer SKU Code] , tblDefProducts.Cost_Type as [Cost Type],  CONVERT(Decimal(9,2), ROUND(ISNULL( Case When VAT_type ='0' or VAT_type ='Percentage' Then ( ", Interaction.IIf(result2, " case when (isnull(tbldefProducts.FloatingPrice,0) = 1) then (tblDefProductPrice.product_price * isnull(FloatPrice.Exchange_Rate,1)) - (tblDefProductPrice.product_price * isnull(FloatPrice.Exchange_Rate,1)) / (1 + (VAT /100)) else tblDefProductPrice.product_price - tblDefProductPrice.product_price / (1 + (VAT /100)) end", "case when (isnull(tbldefProducts.FloatingPrice,0) = 1) then tblDefProductPrice.product_price * isnull(FloatPrice.Exchange_Rate,1) * VAT /100 else tblDefProductPrice.product_price * VAT /100 end ")), " ) Else VAT END,0),2),2)  as [Vat Value] , case when(vat_type = '0' or vat_type = 'Percentage') then  'Percentage' else 'Value' end as [Vat Type] ,tblDefProducts.Product_number as [ProductSorting], ISNULL(IsLoyalityCLubItem,0) IsLoyaltyClubItem, isnull(IsOneLoadLineItem, 0) IsOneLoadLineItem "));
						text19 += text2;
						text19 += " , CASE WHEN (tblDefProducts.Pur_Con_factor IS NULL OR tblDefProducts.Pur_Con_factor = 0) THEN 1 ELSE tblDefProducts.Pur_Con_factor END AS ConFactor , isnull(tblDefProducts.RFIDProduct,0) as RFIDProduct,isnull(HSCode,0) as [HSCode], isnull(tbldefproductprice.rrp,0) as RRP,isnull(Tax_At_Retail_Price,0) as [Tax_At_Retail_Price], Isnull(NotForDiscount,0) as NotForDiscount, product_pic    FROM tblDefLineItems  INNER JOIN  tblDefProducts ON tblDefLineItems.Line_Item_ID = tblDefProducts.Line_Item_ID INNER JOIN tblProductItem  ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN tblDefCombinitions ON tblProductItem.Combinition_ID = tblDefCombinitions.combinition_id \t\t INNER JOIN tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id    left outer join (select Exchange_Rate, currency_id from tblCurrencyRates where End_date is null ) as FloatPrice on tblDefProducts.CurrencyID = FloatPrice.Currency_ID";
					}
					text19 += text3;
					text19 = text19 + "\t    WHERE  ((convert(datetime,'" + dtDateForRetailPrice.Value.ToString("dd/MMM/yyyy") + "',102) >= Start_Date      and convert(datetime,'" + dtDateForRetailPrice.Value.ToString("dd/MMM/yyyy") + "',102) <= tblDefProductPrice.End_date and tblDefProductPrice.end_date is not null)      OR (convert(datetime,'" + dtDateForRetailPrice.Value.ToString("dd/MMM/yyyy") + "',102) >= Start_Date and tblDefProductPrice.End_Date is null)) AND tblDefProducts.status = 1  " + text10 + " )  SKUHelp ";
					if (intShopID != 0)
					{
						text19 = ((!result) ? (text19 + " inner JOIN tblShopProductInventory ON  SKUHelp.Product_Item_ID = tblShopProductInventory.Product_Item_ID ") : (text19 + " LEFT OUTER JOIN (Select Quantity , Shop_Id, Product_Item_ID from tblShopProductInventory where Shop_Id = " + Conversions.ToString(intShopID) + " ) as tblShopProductInventory ON  SKUHelp.Product_Item_ID = tblShopProductInventory.Product_Item_ID "));
					}
					text19 = text19 + " left outer join  (    select Product_Item_ID as BlockedItemID  from tblBlockPrdctsForSale  where ShopID = " + Conversions.ToString(intShopID) + " ) blk on SKUHelp.product_Item_ID = blk.BlockedItemID ";
					text19 = text19 + " Left Outer Join  (select * from dbo.tblDefProductPriceShopBased where Shop_id = " + Conversions.ToString(intShopID) + ") as ShopBasedSKUPrices ON ShopBasedSKUPrices.Item_id = SKUHelp.Product_item_ID Where 1 = 1 ";
					if (!result && intShopID != 0)
					{
						text19 = text19 + " and tblShopProductInventory.shop_id = " + Conversions.ToString(intShopID) + " ";
					}
					text19 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text19, Interaction.IIf(Information.IsNothing(text9) | Information.IsDBNull(text9) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text9, "0", TextCompare: true) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text9, "", TextCompare: true) == 0), "", Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" AND line_item_id in (", Interaction.IIf(Information.IsNothing(text9) | Information.IsDBNull(text9), 0, text9)), ")"))), Interaction.IIf(num == 1, " ORDER BY  [ProductSorting],[Combinition],[Size] ", " ORDER BY  item_name,[Combinition],[Size]")));
					text = text18 + "  " + text19;
				}
				else
				{
					if (Information.IsNothing(dtDateForRetailPrice))
					{
						dtDateForRetailPrice = DateTime.Today;
					}
					string text20 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" SELECT     line_item_id AS [Line Item ID], SKUHelp.Product_Item_ID AS [Product Item ID], Product_ID AS [Product ID], size_id AS [Size ID],  combinition_id AS [Combinition ID], product_combinition_id AS [Product Combinition ID], Product_code AS [Product Code],  item_name AS [Product Name], NULL AS [Line Item Name], SizeCode AS [Size], SizeName AS [Size Name], CombinitionCode AS Combinition, CombinitionName   AS [Combinition Name], skuHelp.Price AS Price, [Cost Price] AS [Cost Price], ", Interaction.IIf(intShopID != 0, " tblShopProductInventory.Quantity ", " 0 ")), " as [Stock], VAT , isnUll(Other_Code,0) as [Other Code],  [Is User Define] , [Customer SKU Code] , [Cost Type], [Vat Value], [Vat Type],[ProductSorting], IsLoyaltyClubItem "), " , isnull(IsOneLoadLineItem,0) IsOneLoadLineItem,'Single' as Unit, 'False' as IsNestedBarcode , 0 as NestedBarcodeID, '' as [Customer SKU Code 2], '' as [Customer SKU Code 3], '' as [Customer SKU Code 4], '' as  [Customer SKU Code 5]   ,  ConFactor, BlockedItemID,RFIDProduct,isnull(HSCode,0) as [HSCode], isnull(skuhelp.rrp,0) as RRP,isnull(Tax_At_Retail_Price,0) as [Tax_At_Retail_Price], Isnull(NotForDiscount,0) as NotForDiscount, product_pic "));
					text20 += text4;
					text20 += "  FROM ( ";
					string text21;
					if (global::Utility.Utility.gblnMultiCurrencyON)
					{
						text21 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(" SELECT tblProductItem.Avg_Cost_Price * " + Conversions.ToString(global::Utility.Utility.gBaseCurrency), " as [Cost Price], tblDefProducts.line_item_id, tblProductItem.Product_Item_ID, tblDefProducts.Product_ID,tblDefSizes.size_id, tblDefCombinitions.combinition_id , '' as product_combinition_id ,  CASE WHEN IsNull(IsAssortmentEnabled, 0) = 0 THEN  tblDefProducts.Product_number  ELSE  tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code END AS Product_code , tblDefProducts.item_name as item_name, tblDefSizes.field_code as SizeCode ,  tblDefSizes.field_name AS SizeName, tblDefCombinitions.field_code as CombinitionCode, tblDefCombinitions.field_name AS CombinitionName, CASE WHEN (ShopBasePrice.Item_id IS null ) THEN tblDefProductPrice.product_price * "), Conversions.ToString(global::Utility.Utility.gBaseCurrency)), " ELSE ShopBasePrice.Price END as Price  , VAT, isnUll(Other_Code,0) as [Other_Code] ,  tblDefProducts.IsUserDefine as [Is User Define], tblProductItem.CustomerSKUCode as [Customer SKU Code] , tblDefProducts.Cost_Type as [Cost Type],  CONVERT(Decimal(9,2), ROUND(ISNULL( Case When VAT_type ='0' or VAT_type ='Percentage' Then ( "), Interaction.IIf(result2, " tblDefProductPrice.product_price - tblDefProductPrice.product_price / (1 + (VAT /100))", "tblDefProductPrice.product_price * VAT /100 ")), " ) Else VAT END,0),2),2)  as [Vat Value] , case when(vat_type = '0' or vat_type = 'Percentage') then  'Percentage' else 'Value' end as [Vat Type] ,tblDefProducts.Product_number as [ProductSorting], ISNULL(IsLoyalityClubItem,0) IsLoyaltyClubItem, isnull(IsOneLoadLineItem,0) IsOneLoadLineItem, tbldefproducts.rfidproduct,isnull(HSCode,0) as [HSCode],isnull(Tax_At_Retail_Price,0) as [Tax_At_Retail_Price], Isnull(NotForDiscount,0) as NotForDiscount, product_pic  "));
						text21 += text2;
						text21 = text21 + " , CASE WHEN (tblDefProducts.Pur_Con_factor IS NULL OR tblDefProducts.Pur_Con_factor = 0) THEN 1 ELSE tblDefProducts.Pur_Con_factor END AS ConFactor, isnull(tbldefproductprice.RRP,0) as RRP    FROM tblDefLineItems  INNER JOIN  tblDefProducts ON tblDefLineItems.Line_Item_ID = tblDefProducts.Line_Item_ID INNER JOIN tblProductItem  ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN tblDefCombinitions ON tblProductItem.Combinition_ID = tblDefCombinitions.combinition_id \t\t INNER JOIN tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id  LEFT OUTER JOIN (select Item_id, price from tblDefProductPriceShopBased where Shop_id= " + Conversions.ToString(intShopID) + " ) ShopBasePrice on  tblProductItem.product_item_id = ShopBasePrice .Item_id  ";
					}
					else
					{
						text21 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" SELECT tblProductItem.Avg_Cost_Price as [Cost Price], tblDefProducts.line_item_id, tblProductItem.Product_Item_ID, tblDefProducts.Product_ID,tblDefSizes.size_id, tblDefCombinitions.combinition_id , '' as product_combinition_id ,   CASE WHEN IsNull(IsAssortmentEnabled, 0) = 0 THEN  tblDefProducts.Product_number  ELSE  tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code END AS Product_code , tblDefProducts.item_name as item_name, tblDefSizes.field_code as SizeCode ,  tblDefSizes.field_name AS SizeName, tblDefCombinitions.field_code as CombinitionCode, tblDefCombinitions.field_name AS CombinitionName, case when (isnull(tbldefProducts.FloatingPrice,0) = 1) then  tblDefProductPrice.product_price * isnull(FloatPrice.Exchange_Rate,1) else  tblDefProductPrice.product_price end as Price  ,  VAT, isnUll(Other_Code,0) as [Other_Code] ,  tblDefProducts.IsUserDefine as [Is User Define], tblProductItem.CustomerSKUCode as [Customer SKU Code] , tblDefProducts.Cost_Type as [Cost Type],  CONVERT(Decimal(9,2), ROUND(ISNULL( Case When VAT_type ='0' or VAT_type ='Percentage' Then ( ", Interaction.IIf(result2, " case when (isnull(tbldefProducts.FloatingPrice,0) = 1) then (tblDefProductPrice.product_price * isnull(FloatPrice.Exchange_Rate,1)) - (tblDefProductPrice.product_price * isnull(FloatPrice.Exchange_Rate,1)) / (1 + (VAT /100)) else tblDefProductPrice.product_price - tblDefProductPrice.product_price / (1 + (VAT /100)) end", " case when (isnull(tbldefProducts.FloatingPrice,0) = 1) then tblDefProductPrice.product_price * isnull(FloatPrice.Exchange_Rate,1) * VAT /100 else tblDefProductPrice.product_price * VAT /100 end ")), " ) Else VAT END,0),2),2) as [Vat Value] , case when(vat_type = '0' or vat_type = 'Percentage') then  'Percentage' else 'Value' end as [Vat Type], tblDefProducts.Product_number as [ProductSorting], ISNULL(IsLoyalityClubItem,0) IsLoyaltyClubItem, isnull(IsOneLoadLineItem,0) IsOneLoadLineItem "));
						text21 += text2;
						text21 += " , CASE WHEN (tblDefProducts.Pur_Con_factor IS NULL OR tblDefProducts.Pur_Con_factor = 0) THEN 1 ELSE tblDefProducts.Pur_Con_factor END AS ConFactor,isnull(tblDefProducts.RFIDProduct,0) as RFIDProduct,isnull(HSCode,0) as [HSCode], isnull(tbldefproductprice.RRP,0) as RRP,isnull(Tax_At_Retail_Price,0) as [Tax_At_Retail_Price] , Isnull(NotForDiscount,0) as NotForDiscount, product_pic    FROM tblDefLineItems  INNER JOIN  tblDefProducts ON tblDefLineItems.Line_Item_ID = tblDefProducts.Line_Item_ID INNER JOIN tblProductItem  ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN tblDefCombinitions ON tblProductItem.Combinition_ID = tblDefCombinitions.combinition_id \t\t INNER JOIN tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id    left outer join (select Exchange_Rate, currency_id from tblCurrencyRates where End_date is null ) as FloatPrice on tblDefProducts.CurrencyID = FloatPrice.Currency_ID";
					}
					text21 += text3;
					text21 = text21 + "\t    WHERE  ((convert(datetime,'" + dtDateForRetailPrice.Value.ToString("dd/MMM/yyyy") + "',102) >= Start_Date      and convert(datetime,'" + dtDateForRetailPrice.Value.ToString("dd/MMM/yyyy") + "',102) <= tblDefProductPrice.End_date and tblDefProductPrice.end_date is not null)      OR (convert(datetime,'" + dtDateForRetailPrice.Value.ToString("dd/MMM/yyyy") + "',102) >= Start_Date and tblDefProductPrice.End_Date is null))  AND tblDefProducts.status = 1  " + text10 + " )  SKUHelp ";
					if (intShopID != 0)
					{
						text21 = (result ? (text21 + " LEFT OUTER JOIN (Select Quantity , Shop_Id, Product_Item_ID from tblShopProductInventory where Shop_Id = " + Conversions.ToString(intShopID) + " ) as tblShopProductInventory ON  SKUHelp.Product_Item_ID = tblShopProductInventory.Product_Item_ID ") : (text21 + " inner join tblShopProductInventory ON  SKUHelp.Product_Item_ID = tblShopProductInventory.Product_Item_ID "));
					}
					text21 = text21 + " left outer join  (    select Product_Item_ID as BlockedItemID  from tblBlockPrdctsForSale  where ShopID = " + Conversions.ToString(intShopID) + " ) blk on SKUHelp.product_Item_ID = BlockedItemID ";
					text21 = (result ? (text21 + " Where 1=1 ") : Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text21 + " Where 1=1 ", Interaction.IIf(intShopID != 0, " and tblShopProductInventory.shop_id = " + Conversions.ToString(intShopID) + " ", " "))));
					text21 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text21, Interaction.IIf(Information.IsNothing(text9) | Information.IsDBNull(text9) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text9, "0", TextCompare: true) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text9, "", TextCompare: true) == 0), "", Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" AND line_item_id in (", Interaction.IIf(Information.IsNothing(text9) | Information.IsDBNull(text9), 0, text9)), ")"))), Interaction.IIf(num == 1, " ORDER BY  [ProductSorting],[Combinition],[Size] ", " ORDER BY  item_name,[Combinition],[Size]")));
					text = text20 + "  " + text21;
				}
				break;
			case global::Utility.Utility.EnumProductHelpFor.SKUListWithNestedBarcodes:
			{
				if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("RetailPriceMethodology", SQLHelper.CON_STR), "2", TextCompare: true) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("RetailPriceMethodology", SQLHelper.CON_STR), "3", TextCompare: true) == 0))
				{
					if (Information.IsNothing(dtDateForRetailPrice))
					{
						dtDateForRetailPrice = DateTime.Today;
					}
					string text11 = " SELECT     [Line Item ID], [Product Item ID], [Product ID], [Size ID],  [Combinition ID], [Product Combinition ID], [Product Code],  [Product Name], [Line Item Name], [Size], [Size Name], Combinition, [Combinition Name], Price, [Cost Price], Stock, VAT , [Other Code] ,  [Is User Define], [Customer SKU Code], [Cost Type], [Vat Value], [Vat Type],[ProductSorting], IsLoyaltyClubItem,isnull(IsOneLoadLineItem,0) IsOneLoadLineItem   ,Unit, IsNestedBarcode , NestedBarcodeID, [Customer SKU Code 2] , [Customer SKU Code 3], [Customer SKU Code 4], [Customer SKU Code 5] , ConFactor, BlockedItemID, RFIDProduct,isnull(HSCode,0) as [HSCode], isnull(RRP,0) as RRP,isnull(Tax_At_Retail_Price,0) as [Tax_At_Retail_Price], Isnull(NotForDiscount,0) as NotForDiscount, product_pic " + text4 + " FROM ( ";
					if (global::Utility.Utility.gblnMultiCurrencyON | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("RetailPriceMethodology", SQLHelper.CON_STR), "1", TextCompare: true) != 0))
					{
						string text12 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(" Select MasterProducts.line_item_id AS [Line Item ID], MasterProducts.Product_Item_ID AS [Product Item ID], MasterProducts.product_id AS [Product ID],  MasterProducts.size_id AS [Size ID], MasterProducts.combinition_id AS [Combinition ID], MasterProducts.product_combinition_id AS [Product Combinition ID],  MasterProducts.Product_code AS [Product Code], MasterProducts.item_name AS [Product Name], NULL AS [Line Item Name], MasterProducts.SizeCode AS Size,   MasterProducts.SizeName AS [Size Name], MasterProducts.CombinitionCode AS Combinition, MasterProducts.CombinitionName AS [Combinition Name],   ISNULL(ShopBasedSKUPrices.Price, MasterProducts.Price) AS Price, MasterProducts.[Cost Price], NULL AS Stock, MasterProducts.vat, ISNULL(MasterProducts.Other_Code, 0)   AS [Other Code], MasterProducts.[Is User Define], MasterProducts.[Customer SKU Code], MasterProducts.[Cost Type], MasterProducts.[Vat Value], MasterProducts.[Vat Type],   MasterProducts.ProductSorting, MasterProducts.IsLoyaltyClubItem, ISNULL(MasterProducts.IsOneLoadLineItem, 0) AS IsOneLoadLineItem,  Unit,  'False' as IsNestedBarcode , 0 as NestedBarcodeID, MasterProducts.[Customer SKU Code 2], MasterProducts.[Customer SKU Code 3], MasterProducts.[Customer SKU Code 4], MasterProducts.[Customer SKU Code 5], MasterProducts.ConFactor  " + text4, " , MasterProducts.RFIDProduct as RFIDProduct,isnull(MasterProducts.HSCode,0) as [HSCode], isnull(MasterProducts.RRP,0) as RRP,isnull(MasterProducts.Tax_At_Retail_Price,0) as [Tax_At_Retail_Price], Isnull(MasterProducts.NotForDiscount,0) as NotForDiscount, MasterProducts.product_pic "), " from  (SELECT     tblProductItem.Avg_Cost_Price * "), Conversions.ToString(global::Utility.Utility.gBaseCurrency)), " AS [Cost Price], tblDefProducts.line_item_id, tblProductItem.Product_Item_ID, tblDefProducts.product_id,  "), " tblDefSizes.size_id, tblDefCombinitions.combinition_id, '' AS product_combinition_id, CASE WHEN IsNull(IsAssortmentEnabled, 0)  "), " = 0 THEN tblDefProducts.Product_number ELSE tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code "), " END AS Product_code, tblDefProducts.item_name, tblDefSizes.field_code AS SizeCode, tblDefSizes.field_name AS SizeName,  "), " tblDefCombinitions.field_code AS CombinitionCode, tblDefCombinitions.field_name AS CombinitionName,  "), " CASE WHEN (ShopBasePrice.Item_id IS NULL) THEN tblDefProductPrice.product_price * "), Conversions.ToString(global::Utility.Utility.gBaseCurrency)), " ELSE ShopBasePrice.Price END AS Price,  "), " tblDefProducts.vat, ISNULL(tblDefProducts.Other_Code, 0) AS Other_Code, tblDefProducts.IsUserDefine AS [Is User Define],  "), " tblProductItem.CustomerSKUCode AS [Customer SKU Code], tblDefProducts.Cost_Type AS [Cost Type], "), " CONVERT(Decimal(9, 2),  "), " ROUND(ISNULL(CASE WHEN VAT_type = '0' OR"), " VAT_type = 'Percentage' THEN ("), Interaction.IIf(result2, "  tblDefProductPrice.product_price - tblDefProductPrice.product_price / (1 + (VAT /100))", "tblDefProductPrice.product_price * VAT /100 ")), " ) Else VAT END,0),2),2) as [Vat Value],"), " CASE WHEN (vat_type = '0' OR "), " vat_type = 'Percentage') THEN 'Percentage' ELSE 'Value' END AS [Vat Type], tblDefProducts.Product_number AS ProductSorting,  "), " ISNULL(tblDefLineItems.IsLoyalityClubItem, 0) AS IsLoyaltyClubItem, ISNULL(tblDefLineItems.IsOneLoadLineItem, 0) AS IsOneLoadLineItem, Isnull(cboDiscountTypes.field_name, 'Single') as Unit,  "), " tblProductItem.CustomerSKUCode2 AS [Customer SKU Code 2], tblProductItem.CustomerSKUCode3 AS [Customer SKU Code 3],  "), " tblProductItem.CustomerSKUCode4 AS [Customer SKU Code 4], tblProductItem.CustomerSKUCode5 AS [Customer SKU Code 5] , CASE WHEN (tblDefProducts.Pur_Con_factor IS NULL OR tblDefProducts.Pur_Con_factor = 0) THEN 1 ELSE tblDefProducts.Pur_Con_factor END AS ConFactor "), text2), " , tbldefProducts.RFIDProduct as RFIDProduct,isnull(HSCode,0) as [HSCode], isnull(tbldefproductprice.RRP,0) as RRP,isnull(Tax_At_Retail_Price,0) as [Tax_At_Retail_Price], Isnull(NotForDiscount,0) as NotForDiscount, product_pic "), " FROM          tblDefLineItems INNER JOIN "), " tblDefProducts ON tblDefLineItems.line_item_id = tblDefProducts.line_item_id INNER JOIN "), " tblProductItem ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN "), " tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN "), " tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id INNER JOIN "), " tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id  "), " Left Outer Join cboDiscountTypes ON tblDefProducts.Pur_Con_Unit = cboDiscountTypes.discount_type_id "), text3), " LEFT OUTER JOIN (SELECT     Item_id, Price"), " FROM tblDefProductPriceShopBased "), " WHERE      (Shop_id = "), intShopID), ")) AS ShopBasePrice ON tblProductItem.Product_Item_ID = ShopBasePrice.Item_id "), " WHERE      (CONVERT(datetime, '"), dtDateForRetailPrice.Value.ToString("dd/MMM/yyyy")), "', 102) >= tblDefProductPrice.start_date) AND (CONVERT(datetime, '"), dtDateForRetailPrice.Value.ToString("dd/MMM/yyyy")), "', 102)  "), " <= tblDefProductPrice.end_date) AND (tblDefProductPrice.end_date IS NOT NULL) AND (tblDefProducts.status = 1) OR "), " (CONVERT(datetime, '"), dtDateForRetailPrice.Value.ToString("dd/MMM/yyyy")), "', 102) >= tblDefProductPrice.start_date) AND (tblDefProductPrice.end_date IS NULL) AND  "), " (tblDefProducts.status = 1)"), Interaction.IIf(strLineItemIDCriteria.Length > 0, " AND ( tblDefProducts.Line_Item_Id IN (" + strLineItemIDCriteria + "))", "")), ""), text10), " ) AS MasterProducts LEFT OUTER JOIN "), " (SELECT     Shop_product_price_id, Shop_id, Item_id, Price, Last_updated "), " FROM tblDefProductPriceShopBased "), " WHERE      (Shop_id = "), intShopID), ")) AS ShopBasedSKUPrices ON ShopBasedSKUPrices.Item_id = MasterProducts.Product_Item_ID "), " union all "), "\r\n"), " Select MasterProducts.line_item_id AS [Line Item ID], MasterProducts.Product_Item_ID AS [Product Item ID], MasterProducts.product_id AS [Product ID],  "), " MasterProducts.size_id AS [Size ID], MasterProducts.combinition_id AS [Combinition ID], MasterProducts.product_combinition_id AS [Product Combinition ID],  "), " MasterProducts.Product_code AS [Product Code], MasterProducts.item_name AS [Product Name], NULL AS [Line Item Name], MasterProducts.SizeCode AS Size,  "), " MasterProducts.SizeName AS [Size Name], MasterProducts.CombinitionCode AS Combinition, MasterProducts.CombinitionName AS [Combinition Name],  "), " isnull(NestedProductPriceShopBased.Price,MasterProducts.Price) AS Price, MasterProducts.[Cost Price], NULL AS Stock, MasterProducts.vat, ISNULL(MasterProducts.Other_Code, 0)  "), " AS [Other Code], MasterProducts.[Is User Define], MasterProducts.[Customer SKU Code], MasterProducts.[Cost Type], MasterProducts.[Vat Value], MasterProducts.[Vat Type],  "), " MasterProducts.ProductSorting, MasterProducts.IsLoyaltyClubItem, ISNULL(MasterProducts.IsOneLoadLineItem, 0) AS IsOneLoadLineItem, Unit ,  "), " 'True' as IsNestedBarcode , NestedBarcodeID, MasterProducts.[Customer SKU Code 2], MasterProducts.[Customer SKU Code 3], MasterProducts.[Customer SKU Code 4], MasterProducts.[Customer SKU Code 5] , MasterProducts.ConFactor "), text7), " ,MasterProducts.RFIDProduct as RFIDProduct,isnull(MasterProducts.HSCode,0) as [HSCode], isnull(masterproducts.rrp,0) as RRP,isnull(MasterProducts.Tax_At_Retail_Price,0) as [Tax_At_Retail_Price], Isnull(MasterProducts.NotForDiscount,0) as NotForDiscount, MasterProducts.product_pic "), " from (SELECT     tblProductItem.Avg_Cost_Price  AS [Cost Price], tblDefProducts.line_item_id, tblProductItem.Product_Item_ID, tblDefProducts.product_id,  "), " tblDefSizes.size_id, tblDefCombinitions.combinition_id, '' AS product_combinition_id, CASE WHEN IsNull(IsAssortmentEnabled, 0)  "), " = 0 THEN tbldefProductAlternateBarcode.Barcode ELSE tbldefProductAlternateBarcode.Barcode + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code "), " END AS Product_code, tblDefProducts.item_name, tblDefSizes.field_code AS SizeCode, tblDefSizes.field_name AS SizeName,  "), " tblDefCombinitions.field_code AS CombinitionCode, tblDefCombinitions.field_name AS CombinitionName,  "), " tblDefproductAlternateBarcodePrice.price  AS Price,  "), " tblDefProducts.vat, ISNULL(tblDefProducts.Other_Code, 0) AS Other_Code, tblDefProducts.IsUserDefine AS [Is User Define],  "), " tblProductItem.CustomerSKUCode AS [Customer SKU Code], tblDefProducts.Cost_Type AS [Cost Type], CONVERT(Decimal(9, 2),  "), " ROUND(ISNULL(CASE WHEN VAT_type = '0' OR "), " VAT_type = 'Percentage' THEN ("), Interaction.IIf(result2, "  tblDefproductAlternateBarcodePrice.price - tblDefproductAlternateBarcodePrice.price / (1 + (VAT /100))", "tblDefproductAlternateBarcodePrice.price * VAT /100 ")), " ) Else VAT END,0),2),2) as [Vat Value],"), "  CASE WHEN (vat_type = '0' OR "), " vat_type = 'Percentage') THEN 'Percentage' ELSE 'Value' END AS [Vat Type], tblDefProducts.Product_number AS ProductSorting,  "), " ISNULL(tblDefLineItems.IsLoyalityClubItem, 0) AS IsLoyaltyClubItem, ISNULL(tblDefLineItems.IsOneLoadLineItem, 0) AS IsOneLoadLineItem,isnull(tbldefProductAlternateBarcode.Unit, 'Single') as Unit,  "), " tbldefProductAlternateBarcode.AlternateBarcode_ID as NestedBarcodeID , tblProductItem.CustomerSKUCode2 AS [Customer SKU Code 2], tblProductItem.CustomerSKUCode3 AS [Customer SKU Code 3],  "), " tblProductItem.CustomerSKUCode4 AS [Customer SKU Code 4], tblProductItem.CustomerSKUCode5 AS [Customer SKU Code 5] , isnull(tbldefProductAlternateBarcode.Qty,1) as ConFactor "), text5), " , tblDefProducts.RFIDProduct as RFIDProduct,isnull(tblDefProducts.HSCode,0) as [HSCode], 0 as RRP,isnull(tblDefProducts.Tax_At_Retail_Price,0) as [Tax_At_Retail_Price], Isnull(tblDefproducts.NotForDiscount,0) as NotForDiscount, tbldefproducts.product_pic "), " FROM          tblDefLineItems INNER JOIN "), " tblDefProducts ON tblDefLineItems.line_item_id = tblDefProducts.line_item_id INNER JOIN "), " tblProductItem ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN "), " tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN "), " tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id INNER JOIN "), " tbldefProductAlternateBarcode on tblProductItem.Product_Item_ID  = tbldefProductAlternateBarcode.Product_Item_ID inner join  "), " tblDefproductAlternateBarcodePrice ON tbldefProductAlternateBarcode.AlternateBarcode_ID = tblDefproductAlternateBarcodePrice.AlternateBarcode_ID  "), text6), " WHERE      (CONVERT(datetime, '"), dtDateForRetailPrice.Value.ToString("dd/MMM/yyyy")), "', 102) >= tblDefproductAlternateBarcodePrice.start_date) AND (CONVERT(datetime, '"), dtDateForRetailPrice.Value.ToString("dd/MMM/yyyy")), "', 102)  "), " <= tblDefproductAlternateBarcodePrice.end_date) AND (tblDefproductAlternateBarcodePrice.end_date IS NOT NULL) AND (tblDefProducts.status = 1) OR  "), " (CONVERT(datetime, '"), dtDateForRetailPrice.Value.ToString("dd/MMM/yyyy")), "', 102) >= tblDefproductAlternateBarcodePrice.start_date) AND (tblDefproductAlternateBarcodePrice.end_date IS NULL) AND "), " (tblDefProducts.status = 1)"), Interaction.IIf(strLineItemIDCriteria.Length > 0, " AND ( tblDefProducts.Line_Item_Id IN (" + strLineItemIDCriteria + "))", "")), ""), text10), " ) AS MasterProducts  "), " Left outer join (Select * from tblDefNestedProductPriceShopBased  WHERE      (Shop_id ="), intShopID), " )) AS NestedProductPriceShopBased on NestedProductPriceShopBased.item_id = MasterProducts.Product_item_id "), " AND MasterProducts.NestedBarcodeID = NestedProductPriceShopBased.Nested_ID "), " ) as SKUHelp  left outer join (select Product_Item_ID as BlockedItemID  from tblBlockPrdctsForSale where ShopID = "), intShopID), ") blk on SKUHelp.[product Item ID] = blk.BlockedItemID  "), Interaction.IIf(Information.IsNothing(text9) | Information.IsDBNull(text9) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text9, "0", TextCompare: true) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text9, "", TextCompare: true) == 0), "", Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" WHERE [Line Item ID] in (", Interaction.IIf(Information.IsNothing(text9) | Information.IsDBNull(text9), 0, text9)), ")"))), ""), Interaction.IIf(num == 1, " ORDER BY  [ProductSorting],[Combinition],[Size] ", " ORDER BY  [Product Name],[Combinition],[Size]")));
						text = text11 + " " + text12;
					}
					else
					{
						string text13 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("SELECT MasterProducts.Avg_Cost_Price as [Cost Price], MasterProducts.line_item_id as [Line Item ID] , Product_Item_ID as [Product Item ID] , Product_ID as [Product ID], size_id as [Size ID], combinition_id as [Combinition ID] , product_combinition_id [Product Combinition ID], Product_code  as [Product Code] , item_name as [Product Name], NULL as [Line Item Name] ,  SizeCode as [Size], SizeName [Size Name], CombinitionCode Combinition, CombinitionName [Combinition Name],  MasterProducts.Price, VAT ,    ISNULL(Other_Code, 0) AS [Other Code],  IsUserDefine as [Is User Define], CustomerSKUCode as [Customer SKU Code] , Cost_Type as [Cost Type], NULL AS Stock ,  [Vat Value] , [Vat Type], Product_number as [ProductSorting],  IsLoyaltyClubItem  , IsOneLoadLineItem,Unit ,'False' as IsNestedBarcode , 0 as NestedBarcodeID,  CustomerSKUCode2 as [Customer SKU Code 2], CustomerSKUCode3 as [Customer SKU Code 3], CustomerSKUCode4 as [Customer SKU Code 4], CustomerSKUCode5 as  [Customer SKU Code 5], ConFactor " + text4, " , MasterProducts.RFIDProduct,isnull(Masterproducts.HSCode,0) as [HSCode], Masterproducts.RRP,isnull(Masterproducts.Tax_At_Retail_Price,0) as [Tax_At_Retail_Price], Isnull(MasterProducts.NotForDiscount,0) as NotForDiscount, MasterProducts.product_pic "), " From ( SELECT tblProductItem.Avg_Cost_Price , tblDefProducts.line_item_id, tblProductItem.Product_Item_ID, tblDefProducts.Product_ID,"), " tblDefSizes.size_id, tblDefCombinitions.combinition_id , '' as product_combinition_id ,   "), " CASE WHEN IsNull(IsAssortmentEnabled, 0) = 0 THEN  tblDefProducts.Product_number  ELSE  tblDefProducts.Product_number "), " + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code END AS Product_code ,"), " tblDefProducts.item_name as item_name, tblDefSizes.field_code as SizeCode ,  tblDefSizes.field_name AS SizeName, "), " tblDefCombinitions.field_code as CombinitionCode, tblDefCombinitions.field_name AS CombinitionName, "), "  case when (isnull(tbldefProducts.FloatingPrice,0) = 1) then  tblDefProductPrice.product_price * "), " isnull(FloatPrice.Exchange_Rate,1) else  tblDefProductPrice.product_price end as Price, VAT ,    "), " ISNULL(dbo.tblDefProducts.Other_Code, 0) AS [Other_Code],  tblDefProducts.IsUserDefine , "), " tblProductItem.CustomerSKUCode , tblDefProducts.Cost_Type  , CONVERT(Decimal(9,2), "), " ROUND(ISNULL( Case When VAT_type ='0' or VAT_type ='Percentage' Then ( "), Interaction.IIf(result2, " case when (isnull(tbldefProducts.FloatingPrice,0) = 1) then (tblDefProductPrice.product_price *  isnull(FloatPrice.Exchange_Rate,1)) - (tblDefProductPrice.product_price * isnull(FloatPrice.Exchange_Rate,1))  / (1 + (VAT /100)) else tblDefProductPrice.product_price - tblDefProductPrice.product_price / (1 + (VAT /100)) end", "case when (isnull(tbldefProducts.FloatingPrice,0) = 1) then tblDefProductPrice.product_price *  isnull(FloatPrice.Exchange_Rate,1) * VAT /100 else tblDefProductPrice.product_price * VAT /100 end ")), " ) "), " Else VAT END,0),2),2) as [Vat Value] , case when(vat_type = '0' or vat_type = 'Percentage') then  "), " 'Percentage' else 'Value' end as [Vat Type],tblDefProducts.Product_number , ISNULL(IsLoyalityClubItem,0) IsLoyaltyClubItem "), " , isnull(IsOneLoadLineItem,0) IsOneLoadLineItem, Isnull(cboDiscountTypes.field_name, 'Single') as Unit , CustomerSKUCode2 , CustomerSKUCode3 , CustomerSKUCode4 , CustomerSKUCode5,  CASE WHEN (tblDefProducts.Pur_Con_factor IS NULL OR tblDefProducts.Pur_Con_factor = 0) THEN 1 ELSE tblDefProducts.Pur_Con_factor END AS ConFactor "), text2), " , tblDefProducts.RFIDProduct AS RFIDProduct,isnull(tblDefProducts.HSCode,0) as [HSCode], isnull(tbldefproductprice.RRP,0) as RRP,isnull(tblDefProducts.Tax_At_Retail_Price,0) as [Tax_At_Retail_Price], Isnull(tblDefproducts.NotForDiscount,0) as NotForDiscount, tbldefproducts.product_pic "), "     FROM tblDefLineItems  INNER JOIN  tblDefProducts ON tblDefLineItems.Line_Item_ID = tblDefProducts.Line_Item_ID INNER JOIN tblProductItem  ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN tblDefCombinitions ON tblProductItem.Combinition_ID = tblDefCombinitions.combinition_id "), "\t\tINNER JOIN tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id  "), "  left outer join (select Exchange_Rate, currency_id from tblCurrencyRates where End_date is null ) as FloatPrice on tblDefProducts.CurrencyID = FloatPrice.Currency_ID"), " Left Outer Join cboDiscountTypes ON tblDefProducts.Pur_Con_Unit = cboDiscountTypes.discount_type_id "), text3), "\t    WHERE  ((convert(datetime,'"), dtDateForRetailPrice.Value.ToString("dd/MMM/yyyy")), "',102) >= Start_Date "), "     and convert(datetime,'"), dtDateForRetailPrice.Value.ToString("dd/MMM/yyyy")), "',102) <= tblDefProductPrice.End_date and tblDefProductPrice.end_date is not null) "), "     OR (convert(datetime,'"), dtDateForRetailPrice.Value.ToString("dd/MMM/yyyy")), "',102) >= Start_Date and tblDefProductPrice.End_Date is null)) AND tblDefProducts.status = 1  "), "     "), Interaction.IIf(strLineItemIDCriteria.Length > 0, " AND ( tblDefProducts.Line_Item_Id IN (" + strLineItemIDCriteria + "))", "")), ""), text10), " )  MasterProducts  Left Outer Join "), " (select * from dbo.tblDefProductPriceShopBased where Shop_id = "), intShopID), ") as ShopBasedSKUPrices ON ShopBasedSKUPrices.Item_id = MasterProducts.Product_item_ID "), " Union All "), "\r\n"), " SELECT MasterProducts.Avg_Cost_Price as [Cost Price], MasterProducts.line_item_id as [Line Item ID] ,"), " Product_Item_ID as [Product Item ID] , Product_ID as [Product ID],"), " size_id as [Size ID], combinition_id as [Combinition ID] , product_combinition_id [Product Combinition ID],"), " Product_code  as [Product Code] , item_name as [Product Name], NULL as [Line Item Name] ,  SizeCode as [Size],"), " SizeName [Size Name], CombinitionCode Combinition, CombinitionName [Combinition Name], "), " isnull(NestedProductPriceShopBased.Price,MasterProducts.Price) As Price , VAT ,    ISNULL(Other_Code, 0) AS [Other Code],  IsUserDefine as [Is User Define],"), " CustomerSKUCode as [Customer SKU Code] , Cost_Type as [Cost Type] , NULL AS Stock , "), " [Vat Value] , [Vat Type], Product_number as [ProductSorting], IsLoyaltyClubItem "), " , isnull(IsOneLoadLineItem,0) IsOneLoadLineItem,Unit ,'True' as IsNestedBarcode , NestedBarcodeID,  CustomerSKUCode2 as [Customer SKU Code 2], CustomerSKUCode3 as [Customer SKU Code 3],"), " CustomerSKUCode4 as [Customer SKU Code 4], CustomerSKUCode5 as  [Customer SKU Code 5], ConFactor "), text7), " ,MasterProducts.RFIDProduct,isnull(MasterProducts.HSCode,0) as [HSCode], MasterProducts.RRP,isnull(MasterProducts.Tax_At_Retail_Price,0) as [Tax_At_Retail_Price], Isnull(MasterProducts.NotForDiscount,0) as NotForDiscount, MasterProducts.product_pic "), " From ( SELECT tblProductItem.Avg_Cost_Price , tblDefProducts.line_item_id, tblProductItem.Product_Item_ID, tblDefProducts.Product_ID,"), " tblDefSizes.size_id, tblDefCombinitions.combinition_id , '' as product_combinition_id ,   "), " CASE WHEN IsNull(IsAssortmentEnabled, 0) = 0 THEN  tbldefProductAlternateBarcode.Barcode  ELSE  tbldefProductAlternateBarcode.Barcode "), " + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code END AS Product_code ,"), " tblDefProducts.item_name as item_name, tblDefSizes.field_code as SizeCode ,  tblDefSizes.field_name AS SizeName, "), " tblDefCombinitions.field_code as CombinitionCode, tblDefCombinitions.field_name AS CombinitionName, "), " tblDefproductAlternateBarcodePrice.price as Price, VAT ,    "), " ISNULL(dbo.tblDefProducts.Other_Code, 0) AS [Other_Code],  tblDefProducts.IsUserDefine , "), " tblProductItem.CustomerSKUCode , tblDefProducts.Cost_Type  , CONVERT(Decimal(9,2), "), " ROUND(ISNULL( Case When VAT_type ='0' or VAT_type ='Percentage' Then ( "), Interaction.IIf(result2, " tblDefproductAlternateBarcodePrice.price - tblDefproductAlternateBarcodePrice.price / (1 + (VAT /100))", " tblDefproductAlternateBarcodePrice.price * VAT /100 ")), " ) Else VAT END,0),2),2) "), " as [Vat Value] , case when(vat_type = '0' or vat_type = 'Percentage') then  "), " 'Percentage' else 'Value' end as [Vat Type],tblDefProducts.Product_number , ISNULL(IsLoyalityClubItem,0) IsLoyaltyClubItem "), " , isnull(IsOneLoadLineItem,0) IsOneLoadLineItem,isnull(tbldefProductAlternateBarcode.Unit, 'Single') as Unit,tbldefProductAlternateBarcode.AlternateBarcode_ID as NestedBarcodeID,"), " CustomerSKUCode2 , CustomerSKUCode3 , CustomerSKUCode4 , CustomerSKUCode5, isnull(tbldefProductAlternateBarcode.Qty,1) as ConFactor "), text5), " ,tblDefProducts.RFIDProduct AS RFIDProduct,isnull(tblDefProducts.HSCode,0) as [HSCode], 0 as RRP,isnull(tblDefProducts.Tax_At_Retail_Price,0) as [Tax_At_Retail_Price], Isnull(tblDefproducts.NotForDiscount,0) as NotForDiscount, tbldefproducts.product_pic "), "     FROM tblDefLineItems  INNER JOIN  tblDefProducts ON tblDefLineItems.Line_Item_ID = tblDefProducts.Line_Item_ID INNER JOIN "), " tblProductItem  ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN "), " tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN tblDefCombinitions ON tblProductItem.Combinition_ID = tblDefCombinitions.combinition_id  INNER JOIN "), " tbldefProductAlternateBarcode on tblProductItem.Product_Item_ID  = tbldefProductAlternateBarcode.Product_Item_ID inner join  "), " tblDefproductAlternateBarcodePrice ON tbldefProductAlternateBarcode.AlternateBarcode_ID = tblDefproductAlternateBarcodePrice.AlternateBarcode_ID  "), text6), "\t    WHERE  ((convert(datetime,'"), dtDateForRetailPrice.Value.ToString("dd/MMM/yyyy")), "',102) >= Start_Date "), "     and convert(datetime,'"), dtDateForRetailPrice.Value.ToString("dd/MMM/yyyy")), "',102) <= tblDefproductAlternateBarcodePrice.End_date and tblDefproductAlternateBarcodePrice.end_date is not null) "), "     OR (convert(datetime,'"), dtDateForRetailPrice.Value.ToString("dd/MMM/yyyy")), "',102) >= Start_Date and tblDefproductAlternateBarcodePrice.End_Date is null)) AND tblDefProducts.status = 1  "), "     "), Interaction.IIf(strLineItemIDCriteria.Length > 0, " AND ( tblDefProducts.Line_Item_Id IN (" + strLineItemIDCriteria + "))", "")), ""), text10), " )  MasterProducts   Left outer join (Select * from tblDefNestedProductPriceShopBased  WHERE      (Shop_id = "), intShopID), " )) AS NestedProductPriceShopBased on NestedProductPriceShopBased.item_id = MasterProducts.Product_item_id  AND MasterProducts.NestedBarcodeID = NestedProductPriceShopBased.Nested_ID "), " )  as SKUHelp   left outer join (select Product_Item_ID as BlockedItemID  from tblBlockPrdctsForSale where ShopID = "), intShopID), ") blk on SKUHelp.[product Item ID] = blk.BlockedItemID "), Interaction.IIf(Information.IsNothing(text9) | Information.IsDBNull(text9) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text9, "0", TextCompare: true) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text9, "", TextCompare: true) == 0), "", Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" WHERE [Line Item ID] in (", Interaction.IIf(Information.IsNothing(text9) | Information.IsDBNull(text9), 0, text9)), ")"))), Interaction.IIf(num == 1, " ORDER BY  [ProductSorting],[Combinition],[Size] ", " ORDER BY  [Product Name],[Combinition],[Size]")));
						text = text11 + " " + text13;
					}
					break;
				}
				if (Information.IsNothing(dtDateForRetailPrice))
				{
					dtDateForRetailPrice = DateTime.Today;
				}
				string text14 = " SELECT     [Line Item ID], [Product Item ID], [Product ID], [Size ID],  [Combinition ID], [Product Combinition ID], [Product Code],  [Product Name], NULL as [Line Item Name], [Size], [Size Name], Combinition, [Combinition Name], Price, [Cost Price], null as    Stock, VAT , [Other Code] ,  [Is User Define], [Customer SKU Code], [Cost Type], [Vat Value], [Vat Type],[ProductSorting], IsLoyaltyClubItem, isnull(IsOneLoadLineItem,0) IsOneLoadLineItem,Unit, IsNestedBarcode , NestedBarcodeID,  [Customer SKU Code 2] , [Customer SKU Code 3], [Customer SKU Code 4], [Customer SKU Code 5] , ConFactor, BlockedItemID, RFIDProduct as RFIDProduct,isnull(HSCode,0) as [HSCode], isnull(RRP,0) as RRP,isnull(Tax_At_Retail_Price,0) as [Tax_At_Retail_Price], Isnull(NotForDiscount,0) as NotForDiscount, product_pic " + text4 + " FROM ( ";
				if (global::Utility.Utility.gblnMultiCurrencyON)
				{
					string text15 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(" SELECT Avg_Cost_Price  as [Cost Price], line_item_id as [Line Item ID], Product_Item_ID [Product Item ID], Product_ID [Product ID], size_id [Size ID], combinition_id [Combinition ID],   product_combinition_id  [Product Combinition ID],   Product_code as [Product Code], item_name [Product Name] , SizeCode [Size],  SizeName [Size Name], CombinitionCode as Combinition , CombinitionName as [Combinition Name] , MasterProducts.Price, VAT ,  [Other_Code] as [Other Code],  IsUserDefine as [Is User Define], CustomerSKUCode as [Customer SKU Code] , Cost_Type as [Cost Type] , [Vat Value] , [Vat Type], Product_number as [ProductSorting], IsLoyaltyClubItem   , isnull(IsOneLoadLineItem,0) IsOneLoadLineItem, Unit ,'False' as IsNestedBarcode , 0 as NestedBarcodeID, CustomerSKUCode2 as [Customer SKU Code 2], CustomerSKUCode3 as [Customer SKU Code 3] , CustomerSKUCode4 as [Customer SKU Code 4], CustomerSKUCode5 as  [Customer SKU Code 5], ConFactor, RFIDProduct,isnull(HSCode,0) as [HSCode], isnull(RRP,0) as RRP,isnull(Tax_At_Retail_Price,0) as [Tax_At_Retail_Price], Isnull(NotForDiscount,0) as NotForDiscount, product_pic " + text4, " From (SELECT tblProductItem.Avg_Cost_Price * "), Conversions.ToString(global::Utility.Utility.gBaseCurrency)), " as Avg_Cost_Price, tblDefProducts.line_item_id,"), " tblProductItem.Product_Item_ID, tblDefProducts.Product_ID,tblDefSizes.size_id, tblDefCombinitions.combinition_id ,"), " '' as product_combinition_id ,   CASE WHEN IsNull(IsAssortmentEnabled, 0) = 0 THEN  tblDefProducts.Product_number "), " ELSE  tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code END "), " AS Product_code , tblDefProducts.item_name as item_name, tblDefSizes.field_code as SizeCode ,  "), " tblDefSizes.field_name AS SizeName, tblDefCombinitions.field_code as CombinitionCode, tblDefCombinitions.field_name "), " AS CombinitionName, CASE WHEN (ShopBasePrice.Item_id IS null ) THEN tblDefProductPrice.product_price * "), Conversions.ToString(global::Utility.Utility.gBaseCurrency)), " ELSE ShopBasePrice.Price END as Price, VAT ,    ISNULL(dbo.tblDefProducts.Other_Code, 0)"), " AS [Other_Code],  tblDefProducts.IsUserDefine , tblProductItem.CustomerSKUCode  , tblDefProducts.Cost_Type ,"), " CONVERT(Decimal(9,2), ROUND(ISNULL( Case When VAT_type ='0' or VAT_type ='Percentage' Then "), " ( "), Interaction.IIf(result2, " tblDefProductPrice.product_price - tblDefProductPrice.product_price /  (1 + (VAT /100))", "tblDefProductPrice.product_price * VAT /100 ")), " ) Else VAT END,0),2),2) as [Vat Value] "), " , case when(vat_type = '0' or vat_type = 'Percentage') then  'Percentage' else 'Value' end as [Vat Type],"), " tblDefProducts.Product_number , ISNULL(IsLoyalityClubItem,0) IsLoyaltyClubItem  "), " , isnull(IsOneLoadLineItem,0) IsOneLoadLineItem , Isnull(cboDiscountTypes.field_name, 'Single') as Unit, CustomerSKUCode2 , CustomerSKUCode3 , CustomerSKUCode4 , CustomerSKUCode5,  CASE WHEN (tblDefProducts.Pur_Con_factor IS NULL OR tblDefProducts.Pur_Con_factor = 0) THEN 1 ELSE tblDefProducts.Pur_Con_factor END AS ConFactor,tblDefproducts.rfidproduct,isnull(tblDefProducts.HSCode,0) as [HSCode], isnull(tbldefproductprice.RRP,0) as RRP,isnull(tblDefProducts.Tax_At_Retail_Price,0)  * "), global::Utility.Utility.gBaseCurrency), " as [Tax_At_Retail_Price],Isnull(NotForDiscount,0) as NotForDiscount, product_pic  "), text2), "     FROM tblDefLineItems  INNER JOIN  tblDefProducts ON tblDefLineItems.Line_Item_ID = tblDefProducts.Line_Item_ID INNER JOIN tblProductItem  ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN tblDefCombinitions ON tblProductItem.Combinition_ID = tblDefCombinitions.combinition_id "), "\t\tINNER JOIN tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id  "), " Left Outer Join cboDiscountTypes ON tblDefProducts.Pur_Con_Unit = cboDiscountTypes.discount_type_id "), text3), " LEFT OUTER JOIN (select Item_id, price from tblDefProductPriceShopBased where Shop_id= "), intShopID), " ) ShopBasePrice on  tblProductItem.product_item_id = ShopBasePrice .Item_id  "), "\t    WHERE  ((convert(datetime,'"), dtDateForRetailPrice.Value.ToString("dd/MMM/yyyy")), "',102) >= Start_Date "), "     and convert(datetime,'"), dtDateForRetailPrice.Value.ToString("dd/MMM/yyyy")), "',102) <= tblDefProductPrice.End_date and tblDefProductPrice.end_date is not null) "), "     OR (convert(datetime,'"), dtDateForRetailPrice.Value.ToString("dd/MMM/yyyy")), "',102) >= Start_Date and tblDefProductPrice.End_Date is null)) AND tblDefProducts.status = 1  "), "     "), Interaction.IIf(strLineItemIDCriteria.Length > 0, " AND ( tblDefProducts.Line_Item_Id IN (" + strLineItemIDCriteria + "))", "")), ""), text10), " )  MasterProducts  Left Outer Join "), " (select * from dbo.tblDefProductPriceShopBased where Shop_id = "), intShopID), ") as ShopBasedSKUPrices ON ShopBasedSKUPrices.Item_id = MasterProducts.Product_item_ID "), " Union All "), "\r\n"), " SELECT Avg_Cost_Price  as [Cost Price], line_item_id as [Line Item ID],"), " Product_Item_ID [Product Item ID], Product_ID [Product ID],"), " size_id [Size ID], combinition_id [Combinition ID], "), " product_combinition_id  [Product Combinition ID],   Product_code as [Product Code], item_name [Product Name]"), " , SizeCode [Size],  SizeName [Size Name], CombinitionCode as Combinition , CombinitionName as [Combinition Name]"), " , MasterProducts.Price, VAT ,  [Other_Code] as [Other Code],  IsUserDefine as [Is User Define], CustomerSKUCode as [Customer SKU Code]"), " , Cost_Type as [Cost Type] , [Vat Value] , [Vat Type], Product_number as [ProductSorting], IsLoyaltyClubItem  "), " , isnull(IsOneLoadLineItem,0) IsOneLoadLineItem, Unit,'True' as IsNestedBarcode , NestedBarcodeID,  CustomerSKUCode2 as [Customer SKU Code 2], CustomerSKUCode3 as [Customer SKU Code 3]"), " , CustomerSKUCode4 as [Customer SKU Code 4], CustomerSKUCode5 as  [Customer SKU Code 5], ConFactor,rfidproduct,isnull(HSCode,0) as [HSCode], isnull(RRP,0) as RRP,isnull(Tax_At_Retail_Price,0) as [Tax_At_Retail_Price], Isnull(NotForDiscount,0) as NotForDiscount, product_pic "), text7), " From (SELECT tblProductItem.Avg_Cost_Price  as Avg_Cost_Price, tblDefProducts.line_item_id,"), " tblProductItem.Product_Item_ID, tblDefProducts.Product_ID,tblDefSizes.size_id, tblDefCombinitions.combinition_id ,"), " '' as product_combinition_id ,   CASE WHEN IsNull(IsAssortmentEnabled, 0) = 0 THEN  tbldefProductAlternateBarcode.Barcode "), " ELSE  tbldefProductAlternateBarcode.Barcode + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code END "), " AS Product_code , tblDefProducts.item_name as item_name, tblDefSizes.field_code as SizeCode ,  "), " tblDefSizes.field_name AS SizeName, tblDefCombinitions.field_code as CombinitionCode, tblDefCombinitions.field_name "), " AS CombinitionName, tblDefproductAlternateBarcodePrice.price  Price, VAT ,    ISNULL(dbo.tblDefProducts.Other_Code, 0)"), " AS [Other_Code],  tblDefProducts.IsUserDefine , tblProductItem.CustomerSKUCode  , tblDefProducts.Cost_Type ,"), " CONVERT(Decimal(9,2), ROUND(ISNULL( Case When VAT_type ='0' or VAT_type ='Percentage' Then "), " ( "), Interaction.IIf(result2, " tblDefproductAlternateBarcodePrice.price - tblDefproductAlternateBarcodePrice.price /  (1 + (VAT /100))", "tblDefproductAlternateBarcodePrice.price * VAT /100 ")), " ) Else VAT END,0),2),2) as [Vat Value] "), " , case when(vat_type = '0' or vat_type = 'Percentage') then  'Percentage' else 'Value' end as [Vat Type],"), " tblDefProducts.Product_number , ISNULL(IsLoyalityClubItem,0) IsLoyaltyClubItem  "), " , isnull(IsOneLoadLineItem,0) IsOneLoadLineItem , isnull(tbldefProductAlternateBarcode.Unit, 'Single') as Unit,  tbldefProductAlternateBarcode.AlternateBarcode_ID as NestedBarcodeID, "), " CustomerSKUCode2 , CustomerSKUCode3 , CustomerSKUCode4 , CustomerSKUCode5, isnull(tbldefProductAlternateBarcode.Qty,1) as ConFactor,tblDefproducts.rfidproduct,isnull(tblDefProducts.HSCode,0) as [HSCode], 0 as RRP,isnull(tblDefProducts.Tax_At_Retail_Price,0) as [Tax_At_Retail_Price], Isnull(tblDefproducts.NotForDiscount,0) as NotForDiscount, tbldefproducts.product_pic "), text5), "     FROM tblDefLineItems  INNER JOIN  tblDefProducts ON tblDefLineItems.Line_Item_ID = tblDefProducts.Line_Item_ID INNER JOIN tblProductItem  ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN tblDefCombinitions ON tblProductItem.Combinition_ID = tblDefCombinitions.combinition_id "), " inner join tbldefProductAlternateBarcode on tblProductItem.Product_Item_ID  = tbldefProductAlternateBarcode.Product_Item_ID inner join  "), " tblDefproductAlternateBarcodePrice ON tbldefProductAlternateBarcode.AlternateBarcode_ID = tblDefproductAlternateBarcodePrice.AlternateBarcode_ID  "), text6), "\t    WHERE  ((convert(datetime,'"), dtDateForRetailPrice.Value.ToString("dd/MMM/yyyy")), "',102) >= tblDefproductAlternateBarcodePrice.Start_Date "), "     and convert(datetime,'"), dtDateForRetailPrice.Value.ToString("dd/MMM/yyyy")), "',102) <= tblDefproductAlternateBarcodePrice.End_date and tblDefproductAlternateBarcodePrice.end_date is not null) "), "     OR (convert(datetime,'"), dtDateForRetailPrice.Value.ToString("dd/MMM/yyyy")), "',102) >= tblDefproductAlternateBarcodePrice.Start_Date and tblDefproductAlternateBarcodePrice.End_Date is null)) AND tblDefProducts.status = 1  "), "     "), Interaction.IIf(strLineItemIDCriteria.Length > 0, " AND ( tblDefProducts.Line_Item_Id IN (" + strLineItemIDCriteria + "))", "")), ""), text10), " )  MasterProducts  ) SKUHelp  left outer join (select Product_Item_ID as BlockedItemID  from tblBlockPrdctsForSale where ShopID = "), intShopID), ") blk on SKUHelp.[product Item ID] = blk.BlockedItemID  "), Interaction.IIf(Information.IsNothing(text9) | Information.IsDBNull(text9) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text9, "0", TextCompare: true) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text9, "", TextCompare: true) == 0), "", Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" WHERE [Line Item ID] in (", Interaction.IIf(Information.IsNothing(text9) | Information.IsDBNull(text9), 0, text9)), ")"))), Interaction.IIf(num == 1, " ORDER BY  [ProductSorting],[Combinition],[Size] ", " ORDER BY  [Product Name],[Combinition],[Size]")));
					text = text14 + " " + text15;
				}
				else
				{
					string text16 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" SELECT isnull(tblDefProducts.RFIDProduct,0) as RFIDProduct,isnull(tblDefProducts.HSCode,0) as [HSCode], isnull(tbldefproductprice.RRP,0) as RRP,isnull(Tax_At_Retail_Price,0) as [Tax_At_Retail_Price], tblProductItem.Avg_Cost_Price as [Cost Price], tblDefProducts.line_item_id as [Line Item ID]  , tblProductItem.Product_Item_ID [Product Item ID] , tblDefProducts.Product_ID [Product ID] , tblDefSizes.size_id [Size ID], tblDefCombinitions.combinition_id [Combinition ID] , '' as   [Product Combinition ID] ,   CASE WHEN IsNull(IsAssortmentEnabled, 0) = 0 THEN  tblDefProducts.Product_number  ELSE  tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code END AS [Product Code]  , tblDefProducts.item_name as [Product Name], tblDefSizes.field_code as Size ,  tblDefSizes.field_name AS [Size Name], tblDefCombinitions.field_code as Combinition, tblDefCombinitions.field_name AS [Combinition Name],  case when (isnull(tbldefProducts.FloatingPrice,0) = 1) then  tblDefProductPrice.product_price *  isnull(FloatPrice.Exchange_Rate,1) else  tblDefProductPrice.product_price end as Price,  VAT,     ISNULL(dbo.tblDefProducts.Other_Code, 0) AS [Other Code],  tblDefProducts.IsUserDefine as [Is User Define], tblProductItem.CustomerSKUCode as [Customer SKU Code] , tblDefProducts.Cost_Type as [Cost Type]  ,  CONVERT(Decimal(9,2), ROUND(ISNULL( Case When VAT_type ='0' or VAT_type ='Percentage' Then ( ", Interaction.IIf(result2, " case when (isnull(tbldefProducts.FloatingPrice,0) = 1) then (tblDefProductPrice.product_price * isnull(FloatPrice.Exchange_Rate,1)) - (tblDefProductPrice.product_price * isnull(FloatPrice.Exchange_Rate,1)) / (1 + (VAT /100)) else tblDefProductPrice.product_price - tblDefProductPrice.product_price / (1 + (VAT /100)) end", "case when (isnull(tbldefProducts.FloatingPrice,0) = 1) then tblDefProductPrice.product_price * isnull(FloatPrice.Exchange_Rate,1) * VAT /100 else tblDefProductPrice.product_price * VAT /100 end ")), " ) Else VAT END,0),2),2)  as [Vat Value] , case when(vat_type = '0' or vat_type = 'Percentage') then  'Percentage' else 'Value' end as [Vat Type],tblDefProducts.Product_number as [ProductSorting], ISNULL(IsLoyalityClubItem,0) IsLoyaltyClubItem "), " ,  isnull(IsOneLoadLineItem,0) IsOneLoadLineItem,Isnull(cboDiscountTypes.field_name, 'Single') AS Unit,'False' as IsNestedBarcode , 0 as NestedBarcodeID,  CustomerSKUCode2 as [Customer SKU Code 2], CustomerSKUCode3 as [Customer SKU Code 3], CustomerSKUCode4 as [Customer SKU Code 4], CustomerSKUCode5 as  [Customer SKU Code 5], CASE WHEN (tblDefProducts.Pur_Con_factor IS NULL OR tblDefProducts.Pur_Con_factor = 0) THEN 1 ELSE tblDefProducts.Pur_Con_factor END AS ConFactor, Isnull(NotForDiscount,0) as NotForDiscount, product_pic  "), text2), "     FROM tblDefLineItems  INNER JOIN  tblDefProducts ON tblDefLineItems.Line_Item_ID = tblDefProducts.Line_Item_ID INNER JOIN tblProductItem  ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN tblDefCombinitions ON tblProductItem.Combinition_ID = tblDefCombinitions.combinition_id "), "\t\tINNER JOIN tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id  "), "  left outer join (select Exchange_Rate, currency_id from tblCurrencyRates where End_date is null ) as FloatPrice on tblDefProducts.CurrencyID = FloatPrice.Currency_ID"), " Left Outer Join cboDiscountTypes ON tblDefProducts.Pur_Con_Unit = cboDiscountTypes.discount_type_id "), text3), "\t    WHERE  ((convert(datetime,'"), dtDateForRetailPrice.Value.ToString("dd/MMM/yyyy")), "',102) >= Start_Date "), "     and convert(datetime,'"), dtDateForRetailPrice.Value.ToString("dd/MMM/yyyy")), "',102) <= tblDefProductPrice.End_date and tblDefProductPrice.end_date is not null) "), "     OR (convert(datetime,'"), dtDateForRetailPrice.Value.ToString("dd/MMM/yyyy")), "',102) >= Start_Date and tblDefProductPrice.End_Date is null)) AND tblDefProducts.status = 1  "), "     "), Interaction.IIf(strLineItemIDCriteria.Length > 0, " AND ( tblDefProducts.Line_Item_Id IN (" + strLineItemIDCriteria + "))", "")), ""), text10), " union all "), "\r\n"), " SELECT isnull(tblDefProducts.RFIDProduct,0) as RFIDProduct,isnull(tblDefProducts.HSCode,0) as [HSCode], 0 as RRP,isnull(tblDefProducts.Tax_At_Retail_Price,0) as [Tax_At_Retail_Price], tblProductItem.Avg_Cost_Price as [Cost Price], tblDefProducts.line_item_id, tblProductItem.Product_Item_ID,"), " tblDefProducts.Product_ID,tblDefSizes.size_id, tblDefCombinitions.combinition_id , '' as product_combinition_id ,   "), " CASE WHEN IsNull(IsAssortmentEnabled, 0) = 0 THEN  tbldefProductAlternateBarcode.Barcode  ELSE"), "   tbldefProductAlternateBarcode.Barcode + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code "), " END AS Product_code , tblDefProducts.item_name as item_name, tblDefSizes.field_code as SizeCode , "), " tblDefSizes.field_name AS SizeName, tblDefCombinitions.field_code as CombinitionCode, tblDefCombinitions.field_name "), " AS CombinitionName, tblDefproductAlternateBarcodePrice.price as Price,  VAT,    ISNULL(dbo.tblDefProducts.Other_Code, 0) AS [Other_Code],"), " tblDefProducts.IsUserDefine as [Is User Define], tblProductItem.CustomerSKUCode as [Customer SKU Code] ,"), " tblDefProducts.Cost_Type as [Cost Type]  ,  CONVERT(Decimal(9,2), ROUND(ISNULL( Case When VAT_type ='0' or "), " VAT_type ='Percentage' Then ( "), Interaction.IIf(result2, " tblDefproductAlternateBarcodePrice.price - tblDefproductAlternateBarcodePrice.price / (1 + (VAT /100))", "tblDefproductAlternateBarcodePrice.price * VAT /100 ")), " ) Else VAT END,0),2),2)  as [Vat Value]"));
					text16 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(text16 + " , case when(vat_type = '0' or vat_type = 'Percentage') then  'Percentage' else 'Value' end as [Vat Type],", " tblDefProducts.Product_number as [ProductSorting], ISNULL(IsLoyalityClubItem,0) IsLoyaltyClubItem "), " ,  isnull(IsOneLoadLineItem,0) IsOneLoadLineItem,isnull(tbldefProductAlternateBarcode.Unit, 'Single') as Unit , "), " 'True' as IsNestedBarcode , tbldefProductAlternateBarcode.AlternateBarcode_ID as NestedBarcodeID,"), " CustomerSKUCode2 as [Customer SKU Code 2], "), " CustomerSKUCode3 as [Customer SKU Code 3], CustomerSKUCode4 as [Customer SKU Code 4], "), " CustomerSKUCode5 as  [Customer SKU Code 5], isnull(tbldefProductAlternateBarcode.Qty,1) as ConFactor , Isnull(NotForDiscount,0) as NotForDiscount, product_pic "), text5), "     FROM tblDefLineItems  INNER JOIN  tblDefProducts ON tblDefLineItems.Line_Item_ID = tblDefProducts.Line_Item_ID INNER JOIN tblProductItem  ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN tblDefCombinitions ON tblProductItem.Combinition_ID = tblDefCombinitions.combinition_id "), " Inner Join tbldefProductAlternateBarcode on tblProductItem.Product_Item_ID  = tbldefProductAlternateBarcode.Product_Item_ID inner join  "), " tblDefproductAlternateBarcodePrice ON tbldefProductAlternateBarcode.AlternateBarcode_ID = tblDefproductAlternateBarcodePrice.AlternateBarcode_ID  "), text6), "\t    WHERE  ((convert(datetime,'"), dtDateForRetailPrice.Value.ToString("dd/MMM/yyyy")), "',102) >= tblDefproductAlternateBarcodePrice. Start_Date "), "     and convert(datetime,'"), dtDateForRetailPrice.Value.ToString("dd/MMM/yyyy")), "',102) <= tblDefproductAlternateBarcodePrice.End_date and tblDefproductAlternateBarcodePrice.end_date is not null) "), "     OR (convert(datetime,'"), dtDateForRetailPrice.Value.ToString("dd/MMM/yyyy")), "',102) >= tblDefproductAlternateBarcodePrice. Start_Date and tblDefproductAlternateBarcodePrice.End_Date is null)) AND tblDefProducts.status = 1  "), "     "), Interaction.IIf(strLineItemIDCriteria.Length > 0, " AND ( tblDefProducts.Line_Item_Id IN (" + strLineItemIDCriteria + "))", "")), ""), text10), " )  SKUHelp  left outer join (select Product_Item_ID as BlockedItemID  from tblBlockPrdctsForSale where ShopID = "), intShopID), ") blk on SKUHelp.[product Item ID] = blk.BlockedItemID "), Interaction.IIf(Information.IsNothing(text9) | Information.IsDBNull(text9) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text9, "", TextCompare: true) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text9, "0", TextCompare: true) == 0), "", Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" WHERE [Line Item ID] in (", Interaction.IIf(Information.IsNothing(text9) | Information.IsDBNull(text9), 0, text9)), ")"))), Interaction.IIf(num == 1, " ORDER BY  [ProductSorting],[Combinition],[Size] ", " ORDER BY  [Product Name],[Combinition],[Size]")));
					text = text14 + " " + text16;
				}
				break;
			}
			}
			DataTable dataTable = new DALReports().GetDataTable(text);
			dataTable.TableName = global::Utility.Utility.EnumHashTableKeyConstants.GetProductList.ToString();
			return dataTable;
		}
		catch (SqlException ex7)
		{
			ProjectData.SetProjectError(ex7);
			SqlException ex8 = ex7;
			throw ex8;
		}
		catch (Exception ex9)
		{
			ProjectData.SetProjectError(ex9);
			Exception ex10 = ex9;
			throw new Exception("get product help list function " + ex10.Message);
		}
		finally
		{
			SqlDataAdapter sqlDataAdapter = null;
		}
	}

	public DataTable GetProductsByAttributeSelection(string strSQL)
	{
		try
		{
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(strSQL, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable("ProductsByAttribute");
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

	public DataTable GetProductItems(long lngProductId)
	{
		SqlDataAdapter sqlDataAdapter = default(SqlDataAdapter);
		try
		{
			string selectCommandText = "SELECT tblDefProductPrice.Product_Price_Id, tblProductItem.Product_Item_ID [Product Item ID], tblProductItem.Size_ID [Size ID], tblDefSizes.field_name [Size Name], tblProductItem.Combinition_id [Combination ID],  tblDefCombinitions.field_name [Combination Name], tblDefProductPrice.product_price [Price], tblDefProductPrice.start_date [Start Date], tblDefProductPrice.end_date [End Date] FROM tblProductItem INNER JOIN tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN tblDefCombinitions ON tblProductItem.Combinition_Id = tblDefCombinitions.combinition_id INNER JOIN tblDefProductPrice ON tblDefProductPrice.product_item_id = tblProductItem.Product_Item_ID WHERE tblProductItem.PRODUCT_ID = " + Conversions.ToString(lngProductId) + " and tblDefProductPrice.End_Date is null";
			sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetSKUList.ToString());
			sqlDataAdapter.Fill(dataTable);
			return dataTable;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		finally
		{
			sqlDataAdapter.Dispose();
		}
	}

	public DataTable GetProductSizes(int intProductId)
	{
		DataTable dataTable = new DataTable();
		SqlDataAdapter sqlDataAdapter = default(SqlDataAdapter);
		try
		{
			string selectCommandText = "SELECT DISTINCT tblDefSizes.size_id [Size ID], tblDefSizes.field_name + '(' + tblDefSizes.field_code + ')' [Size Name], tblDefSizes.Sort_Order FROM tblDefSizes LEFT OUTER JOIN tblProductItem ON tblDefSizes.size_id  = tblProductItem.Size_ID  WHERE tblProductItem.Product_ID = " + Conversions.ToString(intProductId) + " ORDER BY tblDefSizes.Sort_Order ASC, tblDefSizes.field_name + '(' + tblDefSizes.field_code + ')' ";
			sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			sqlDataAdapter.Fill(dataTable);
			return dataTable;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		finally
		{
			sqlDataAdapter.Dispose();
		}
	}

	public DataTable GetProductCombinations(int intProductId)
	{
		DataTable dataTable = new DataTable();
		SqlDataAdapter sqlDataAdapter = default(SqlDataAdapter);
		try
		{
			string selectCommandText = "SELECT DISTINCT tblDefCombinitions.combinition_id [Combination ID], tblDefCombinitions.field_name + '(' + tblDefCombinitions.field_code + ')' [Combination Name], tblDefCombinitions.Sort_Order FROM tblDefCombinitions LEFT OUTER JOIN tblProductItem ON tblDefCombinitions.combinition_id = tblProductItem.Combinition_id  WHERE tblProductItem.Product_ID = " + Conversions.ToString(intProductId) + " ORDER BY tblDefCombinitions.Sort_Order ASC,tblDefCombinitions.field_name + '(' + tblDefCombinitions.field_code + ')'";
			sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			sqlDataAdapter.Fill(dataTable);
			return dataTable;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		finally
		{
			sqlDataAdapter.Dispose();
		}
	}

	public DataTable GetProductPrices(int intProductId, bool blnShowHistory = false)
	{
		DataTable dataTable = new DataTable();
		SqlDataAdapter sqlDataAdapter = default(SqlDataAdapter);
		try
		{
			string text = "SELECT tblDefProductPrice.product_price_id [Product_Price_ID], tblProductItem.Product_Item_ID [Product_Item_ID], tblDefSizes.size_id [Size ID], tblDefSizes.field_name [Size],  tblDefCombinitions.combinition_id [Combinition ID], tblDefCombinitions.field_name [Color],  tblDefProductPrice.product_price [Product Price], tblDefProductPrice.RRP [RRP], tblDefProductPrice.start_date [Start Date],  tblDefProductPrice.end_date [End Date]  FROM tblProductItem INNER JOIN  tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id INNER JOIN  tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN  tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id  WHERE tblProductItem.Product_ID = " + Conversions.ToString(intProductId) + "";
			text = ((!blnShowHistory) ? (text + " AND tblDefProductPrice.End_Date IS NULL") : (text + " AND tblDefProductPrice.End_Date IS NOT NULL"));
			sqlDataAdapter = new SqlDataAdapter(text, SQLHelper.CON_STR);
			sqlDataAdapter.Fill(dataTable);
			return dataTable;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		finally
		{
			sqlDataAdapter.Dispose();
		}
	}

	public void SaveSKUs(SqlTransaction trans, Product objProduct, string strAction, string FormName = "")
	{
		ProductItem productItem = new ProductItem();
		List<ProductItem> list = new List<ProductItem>();
		string empty = string.Empty;
		try
		{
			foreach (Size size in objProduct.Sizes)
			{
				DataRow dataRow = new DALReports().ReturnDataRow("select line_item_id from tbldefsizes where size_id=" + Conversions.ToString(size.SizeID) + "", trans);
				foreach (Combinations combination in objProduct.Combinations)
				{
					DataRow dataRow2 = new DALReports().ReturnDataRow("select line_item_id from tbldefcombinitions where combinition_id=" + Conversions.ToString(combination.CombinationID) + "", trans);
					if (Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.OrObject(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectNotEqual(dataRow[0], objProduct.LineItemID, TextCompare: true), Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectNotEqual(dataRow2[0], objProduct.LineItemID, TextCompare: true))))
					{
						throw new Exception("Please refresh the screen and try again later.");
					}
					if (!SKUExists(trans, objProduct.ProductID, size.SizeID, combination.CombinationID))
					{
						empty = "INSERT INTO tblProductItem (Product_ID, Size_ID, Combinition_id, Avg_Cost_Price,WholeSalePrice)  VALUES(" + Conversions.ToString(objProduct.ProductID) + ", " + Conversions.ToString(size.SizeID) + ", " + Conversions.ToString(combination.CombinationID) + ", " + Conversions.ToString(objProduct.AverageCost) + ", " + Conversions.ToString(objProduct.WholeSalePrice) + ") SELECT Ident_Current('tblProductItem')";
						productItem.ProductItemID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(trans, CommandType.Text, empty, null)));
						empty = "INSERT INTO tblProductItem (Product_Item_ID,Product_ID, Size_ID, Combinition_id, Avg_Cost_Price, WholeSalePrice)  VALUES(" + Conversions.ToString(productItem.ProductItemID) + "," + Conversions.ToString(objProduct.ProductID) + ", " + Conversions.ToString(size.SizeID) + ", " + Conversions.ToString(combination.CombinationID) + ", " + Conversions.ToString(objProduct.AverageCost) + ", " + Conversions.ToString(objProduct.WholeSalePrice) + ") ";
						productItem.ActivityLog.SQLType = "INSERT";
						productItem.ActivityLog.TableName = "tblProductItem";
						productItem.ActivityLog.SQL = empty;
						productItem.ActivityLog.ShopID = -1;
						productItem.ActivityLog.UserID = global::Utility.Utility.gobjUserID;
						productItem.ActivityLog.Source = FormName;
						UtilityDAL.BuildSQLLog(productItem.ActivityLog, trans);
						empty = "insert into tblproductitem (product_item_id,product_id, size_id, combinition_id, avg_cost_price,candela_client_id, WholeSalePrice)  values(" + Conversions.ToString(productItem.ProductItemID) + "," + Conversions.ToString(objProduct.ProductID) + ", " + Conversions.ToString(size.SizeID) + ", " + Conversions.ToString(combination.CombinationID) + ", " + Conversions.ToString(objProduct.AverageCost) + "," + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + ", " + Conversions.ToString(objProduct.WholeSalePrice) + ") ";
						productItem.ActivityLog.SQLType = "INSERT";
						productItem.ActivityLog.TableName = "tblProductItem";
						productItem.ActivityLog.SQL = empty;
						productItem.ActivityLog.ShopID = -1;
						productItem.ActivityLog.UserID = global::Utility.Utility.gobjUserID;
						UtilityDAL.BuildSQLLogForWebstore(productItem.ActivityLog, trans);
						empty = "INSERT INTO tblConflictPrevention(product_item_id) VALUES(" + Conversions.ToString(productItem.ProductItemID) + ") ";
						Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(trans, CommandType.Text, empty, null)));
						empty = "INSERT INTO tblDefProductPrice (Product_item_ID, Product_Price, Start_Date, readonly,SyncDate)  VALUES(" + Conversions.ToString(productItem.ProductItemID) + ", " + Conversions.ToString(objProduct.Price) + ", '" + Strings.Format(objProduct.OpeningDate, "yyyy-MM-dd") + "', '',getdate()) SELECT Ident_Current('tblDefProductPrice')";
						int num = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(trans, CommandType.Text, empty, null)));
						empty = "INSERT INTO tblDefProductPrice (product_price_id,Product_item_ID, Product_Price, Start_Date, readonly,SyncDate)  VALUES(" + Conversions.ToString(num) + "," + Conversions.ToString(productItem.ProductItemID) + ", " + Conversions.ToString(objProduct.Price) + ", '" + Strings.Format(objProduct.OpeningDate, "yyyy-MM-dd") + "', '',getdate()) ";
						productItem.ActivityLog.SQLType = "INSERT";
						productItem.ActivityLog.TableName = "tblDefProductPrice";
						productItem.ActivityLog.SQL = empty;
						productItem.ActivityLog.ShopID = -1;
						productItem.ActivityLog.UserID = global::Utility.Utility.gobjUserID;
						productItem.ActivityLog.Source = FormName;
						UtilityDAL.BuildSQLLog(productItem.ActivityLog, trans);
						empty = "insert into tbldefproductprice (product_price_id,product_item_id, product_price, start_date, end_date, readonly,candela_client_id)  VALUES(" + Conversions.ToString(num) + "," + Conversions.ToString(productItem.ProductItemID) + ", " + Conversions.ToString(objProduct.Price) + ", '" + Strings.Format(objProduct.OpeningDate, "yyyy-MM-dd HH:mm:ss") + "', null, ''," + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + ") ";
						productItem.ActivityLog.SQLType = "INSERT";
						productItem.ActivityLog.TableName = "tblDefProductPrice";
						productItem.ActivityLog.SQL = empty;
						productItem.ActivityLog.ShopID = -1;
						productItem.ActivityLog.UserID = global::Utility.Utility.gobjUserID;
						UtilityDAL.BuildSQLLogForWebstore(productItem.ActivityLog, trans);
						empty = "INSERT INTO tblConflictPrevention (product_price_id) VALUES (" + Conversions.ToString(num) + ") ";
						Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(trans, CommandType.Text, empty, null)));
					}
					else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strAction, "Update", TextCompare: true) == 0 && Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("product_code_only")))
					{
						ProductPrice productPrice = new ProductPrice();
						productPrice.StartDate = objProduct.OpeningDate;
						productPrice.Price = objProduct.Price;
						empty = "SELECT product_item_id FROM tblProductItem  WHERE size_id = " + Conversions.ToString(size.SizeID) + " AND combinition_id = " + Conversions.ToString(combination.CombinationID) + " AND product_id = " + Conversions.ToString(objProduct.ProductID);
						productItem.ProductItemID = checked((int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(trans, CommandType.Text, empty, null)))));
						empty = " SELECT product_Price_Id FROM tblDefProductPrice  WHERE product_item_id =  " + Conversions.ToString(productItem.ProductItemID) + " AND end_date IS NULL";
						object objectValue = RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(trans, CommandType.Text, empty, null));
						int num2 = Conversions.ToInteger(objectValue);
						empty = "UPDATE tblDefProductPrice SET  product_price = " + Conversions.ToString(productPrice.Price) + ",syncdate=getdate(),  start_date = '" + Strings.Format(productPrice.StartDate, "yyyy-MM-dd") + "' WHERE product_price_id = " + Conversions.ToString(num2) + " AND end_date IS NULL";
						string commandText = empty;
						long RecrodAffected = 0L;
						Convert.ToInt32(SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected));
						productPrice.ActivityLog.SQLType = "UPDATE";
						productPrice.ActivityLog.TableName = "TblDefProductPrice";
						productPrice.ActivityLog.SQL = empty;
						productPrice.ActivityLog.ShopID = -1;
						productPrice.ActivityLog.UserID = global::Utility.Utility.gobjUserID;
						productItem.ActivityLog.Source = FormName;
						UtilityDAL.BuildSQLLog(productPrice.ActivityLog, trans);
						empty = "update tbldefproductprice set  product_price = " + Conversions.ToString(productPrice.Price) + ",  start_date = '" + productPrice.StartDate.ToString("yyyy-MM-dd HH:mm:ss") + "' where product_price_id = " + Conversions.ToString(num2) + " and end_date is null and candela_client_id = " + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + "";
						productPrice.ActivityLog.SQLType = "UPDATE";
						productPrice.ActivityLog.TableName = "TblDefProductPrice";
						productPrice.ActivityLog.SQL = empty;
						productPrice.ActivityLog.ShopID = -1;
						productPrice.ActivityLog.UserID = global::Utility.Utility.gobjUserID;
						UtilityDAL.BuildSQLLogForWebstore(productPrice.ActivityLog, trans);
						productPrice.ActivityLog.FormAction = "Update";
					}
				}
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strAction, "Update", TextCompare: true) == 0 && !objProduct.isWebItem)
			{
				empty = " UPDATE tblProductItem  SET OnlineProductId = NULL, OnlineVariantId = NULL, ShopifyInventoryItemId = NULL  WHERE product_id = " + Conversions.ToString(objProduct.ProductID) + " ";
				string commandText2 = empty;
				long RecrodAffected = 0L;
				Convert.ToInt32(SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText2, null, ref RecrodAffected));
				productItem.ActivityLog.SQLType = "Update";
				productItem.ActivityLog.TableName = "tblProductItem";
				productItem.ActivityLog.SQL = empty;
				productItem.ActivityLog.ShopID = -1;
				productItem.ActivityLog.UserID = global::Utility.Utility.gobjUserID;
				productItem.ActivityLog.Source = FormName;
				UtilityDAL.BuildSQLLog(productItem.ActivityLog, trans);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public bool SavePrice(ProductPrice objProductPrice)
	{
		string empty = string.Empty;
		DataTable dataTable = new DataTable();
		string text = string.Empty;
		string text2 = string.Empty;
		string text3 = string.Empty;
		DataTable dataTable2 = new DataTable();
		DataTable dataTable3 = new DataTable();
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		checked
		{
			try
			{
				int productID = default(int);
				foreach (ProductItem productItem in objProductPrice.ProductItems)
				{
					text2 = ((text2.Length <= 0) ? Conversions.ToString(productItem.SizeID) : (text2 + ", " + Conversions.ToString(productItem.SizeID)));
					text3 = ((text3.Length <= 0) ? Conversions.ToString(productItem.CombinitionID) : (text3 + ", " + Conversions.ToString(productItem.CombinitionID)));
					productID = productItem.ProductID;
				}
				empty = "SELECT product_item_id FROM tblProductItem  WHERE product_id = " + Conversions.ToString(productID) + " AND size_id IN (" + text2 + ")  AND combinition_id IN (" + text3 + ") ";
				SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(empty, SQLHelper.CON_STR);
				sqlDataAdapter.Fill(dataTable);
				int num = dataTable.Rows.Count - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					text = ((text.Length != 0) ? Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text, Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(", ", dataTable.Rows[0][0]))) : Conversions.ToString(dataTable.Rows[0][0]));
					num2++;
				}
				empty = "SELECT product_item_id FROM tblDefProductPrice  WHERE product_item_id IN (" + text + ")  AND start_date > '" + Strings.Format(objProductPrice.StartDate, "yyyy-MM-dd") + "'  AND end_date IS NULL";
				sqlDataAdapter = new SqlDataAdapter(empty, SQLHelper.CON_STR);
				sqlDataAdapter.Fill(dataTable3);
				if (dataTable3.Rows.Count <= 0)
				{
					empty = "SELECT product_item_id FROM tblDefProductPrice  WHERE product_item_id IN (" + text + ")  AND start_date <= '" + Strings.Format(objProductPrice.StartDate, "yyyy-MM-dd") + "'  AND end_date IS NULL";
					sqlDataAdapter = new SqlDataAdapter(empty, SQLHelper.CON_STR);
					sqlDataAdapter.Fill(dataTable3);
					if (dataTable3.Rows.Count != 0)
					{
						foreach (DataRow row in dataTable.Rows)
						{
							empty = "UPDATE tblDefProductPrice SET  start_Date = CONVERT(DATETIME, '" + Strings.Format(objProductPrice.StartDate, "dd-MMM-yyyy") + "', 108),syncdate=getdate(),  product_price = " + Conversions.ToString(objProductPrice.Price) + " WHERE start_date = (SELECT max(start_date) FROM tblDefProductPrice WHERE product_item_id = " + Conversions.ToString(Conversions.ToInteger(row[0])) + ")  AND end_date IS NULL  AND start_date = '" + Strings.Format(objProductPrice.StartDate, "yyyy-MM-dd") + "'";
							string commandText = empty;
							long RecrodAffected = 0L;
							int num5 = Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected));
							objProductPrice.ActivityLog = new ActivityLog();
							objProductPrice.ActivityLog.SQLType = "UPDATE";
							objProductPrice.ActivityLog.TableName = "tblDefProductPrice";
							objProductPrice.ActivityLog.SQL = empty;
							objProductPrice.ActivityLog.ShopID = -1;
							UtilityDAL.BuildSQLLog(objProductPrice.ActivityLog, sqlTransaction);
							empty = "update tbldefproductprice set  start_date = '" + Strings.Format(objProductPrice.StartDate, "yyyy-MM-dd") + "',  product_price = " + Conversions.ToString(objProductPrice.Price) + " where start_date = (select max(start_date) from tbldefproductprice where product_item_id = " + Conversions.ToString(Conversions.ToInteger(row[0])) + ")  and start_date = '" + Strings.Format(objProductPrice.StartDate, "yyyy-MM-dd") + "' and end_date is null  and candela_client_id  = " + Conversions.ToString(global::Utility.Utility.gintWebStoreID);
							objProductPrice.ActivityLog = new ActivityLog();
							objProductPrice.ActivityLog.SQLType = "UPDATE";
							objProductPrice.ActivityLog.TableName = "tblDefProductPrice";
							objProductPrice.ActivityLog.SQL = empty;
							objProductPrice.ActivityLog.ShopID = -1;
							UtilityDAL.BuildSQLLogForWebstore(objProductPrice.ActivityLog, sqlTransaction);
							if (num5 == 0)
							{
								empty = "UPDATE tblDefProductPrice SET  end_date = CONVERT(DATETIME, '" + Strings.Format(objProductPrice.StartDate, "dd-MMM-yyyy hh:m tt") + "', 108) ,syncdate=getdate() WHERE start_date = (SELECT MAX(start_date) FROM tbldefProductPrice WHERE product_item_id = " + Conversions.ToString(Conversions.ToInteger(row[0])) + ")  AND end_date IS NULL  AND product_item_id = " + Conversions.ToString(Conversions.ToInteger(row[0]));
								string commandText2 = empty;
								RecrodAffected = 0L;
								Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected));
								objProductPrice.ActivityLog = new ActivityLog();
								objProductPrice.ActivityLog.SQLType = "UPDATE";
								objProductPrice.ActivityLog.TableName = "tblDefProductPrice";
								objProductPrice.ActivityLog.SQL = empty;
								objProductPrice.ActivityLog.ShopID = -1;
								UtilityDAL.BuildSQLLog(objProductPrice.ActivityLog, sqlTransaction);
								empty = "update tbldefproductprice set  end_date = '" + Strings.Format(objProductPrice.StartDate, "yyyy-MM-dd HH:mm:ss") + "'  where start_date = (select max(start_date) from tbldefproductprice where product_item_id = " + Conversions.ToString(Conversions.ToInteger(row[0])) + ")  and product_item_id = " + Conversions.ToString(Conversions.ToInteger(row[0])) + " and end_date is null  and candela_client_id  = " + Conversions.ToString(global::Utility.Utility.gintWebStoreID);
								objProductPrice.ActivityLog = new ActivityLog();
								objProductPrice.ActivityLog.SQLType = "UPDATE";
								objProductPrice.ActivityLog.TableName = "tblDefProductPrice";
								objProductPrice.ActivityLog.SQL = empty;
								objProductPrice.ActivityLog.ShopID = -1;
								UtilityDAL.BuildSQLLogForWebstore(objProductPrice.ActivityLog, sqlTransaction);
								empty = "INSERT INTO tblDefProductPrice(Product_item_ID, Product_Price,SyncDate, Start_Date)  VALUES(" + Conversions.ToString(Conversions.ToInteger(row[0])) + ", " + Conversions.ToString(objProductPrice.Price) + ",getdate(), CONVERT(DATETIME, '" + Strings.Format(objProductPrice.StartDate, "dd-MMM-yyyy hh:m tt") + "', 108)) SELECT Ident_Current('tblDefProductPrice')";
								int num6 = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null)));
								empty = "INSERT INTO tblDefProductPrice(product_price_id,Product_item_ID, Product_Price,SyncDate, Start_Date)  VALUES(" + Conversions.ToString(num6) + "," + Conversions.ToString(Conversions.ToInteger(row[0])) + ", " + Conversions.ToString(objProductPrice.Price) + ",getdate(), CONVERT(DATETIME, '" + Strings.Format(objProductPrice.StartDate, "dd-MMM-yyyy hh:m tt") + "', 108))";
								objProductPrice.ActivityLog = new ActivityLog();
								objProductPrice.ActivityLog.SQLType = "INSERT";
								objProductPrice.ActivityLog.TableName = "tblDefProductPrice";
								objProductPrice.ActivityLog.SQL = empty;
								objProductPrice.ActivityLog.ShopID = -1;
								UtilityDAL.BuildSQLLog(objProductPrice.ActivityLog, sqlTransaction);
								empty = "insert into tbldefproductprice(product_price_id,product_item_id, product_price, start_date, end_date,candela_client_id)  values(" + Conversions.ToString(num6) + "," + Conversions.ToString(Conversions.ToInteger(row[0])) + ", " + Conversions.ToString(objProductPrice.Price) + ", '" + Strings.Format(objProductPrice.StartDate, "yyyy-MM-dd HH:mm:ss") + "', null ," + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + ")";
								objProductPrice.ActivityLog = new ActivityLog();
								objProductPrice.ActivityLog.SQLType = "INSERT";
								objProductPrice.ActivityLog.TableName = "tblDefProductPrice";
								objProductPrice.ActivityLog.SQL = empty;
								objProductPrice.ActivityLog.ShopID = -1;
								UtilityDAL.BuildSQLLogForWebstore(objProductPrice.ActivityLog, sqlTransaction);
								empty = "INSERT INTO tblConflictPrevention (product_price_id) VALUES (" + Conversions.ToString(num6) + ") ";
								Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null)));
							}
						}
					}
					else
					{
						foreach (DataRow row2 in dataTable.Rows)
						{
							empty = "UPDATE tblDefProductPrice SET  end_date = CONVERT(DATETIME, '" + Strings.Format(objProductPrice.StartDate.AddDays(-1.0), "dd-MMM-yyyy hh:m tt") + "', 108),syncdate=getdate() WHERE start_date = (SELECT MAX(start_date) FROM tbldefProductPrice WHERE product_item_id = " + Conversions.ToString(Conversions.ToInteger(row2[0])) + ")  AND end_date IS NULL  AND product_item_id = " + Conversions.ToString(Conversions.ToInteger(row2[0]));
							string commandText3 = empty;
							long RecrodAffected = 0L;
							Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText3, null, ref RecrodAffected));
							objProductPrice.ActivityLog = new ActivityLog();
							objProductPrice.ActivityLog.SQLType = "UPDATE";
							objProductPrice.ActivityLog.TableName = "tblDefProductPrice";
							objProductPrice.ActivityLog.SQL = empty;
							objProductPrice.ActivityLog.ShopID = -1;
							UtilityDAL.BuildSQLLog(objProductPrice.ActivityLog, sqlTransaction);
							empty = "update tbldefproductprice set  end_date = '" + Strings.Format(objProductPrice.StartDate.AddDays(-1.0), "yyyy-MM-dd HH:mm:ss") + "' where start_date = (select max(start_date) from tbldefproductprice where product_item_id = " + Conversions.ToString(Conversions.ToInteger(row2[0])) + ")   and product_item_id  = " + Conversions.ToString(Conversions.ToInteger(row2[0])) + " and end_date is null  and candela_client_id  = " + Conversions.ToString(global::Utility.Utility.gintWebStoreID);
							objProductPrice.ActivityLog = new ActivityLog();
							objProductPrice.ActivityLog.SQLType = "UPDATE";
							objProductPrice.ActivityLog.TableName = "tblDefProductPrice";
							objProductPrice.ActivityLog.SQL = empty;
							objProductPrice.ActivityLog.ShopID = -1;
							UtilityDAL.BuildSQLLogForWebstore(objProductPrice.ActivityLog, sqlTransaction);
						}
						foreach (DataRow row3 in dataTable.Rows)
						{
							empty = "INSERT INTO tblDefProductPrice (Product_item_ID, Product_Price, Start_Date, readonly,SyncDate)  VALUES(" + Conversions.ToString(Conversions.ToInteger(row3[0])) + ", " + Conversions.ToString(objProductPrice.Price) + ", CONVERT(DATETIME, '" + Strings.Format(objProductPrice.StartDate, "dd-MMM-yyyy hh:m tt") + "', 108), '" + objProductPrice.IsReadonly + "',getdate()) SELECT Ident_Current('tblDefProductPrice')";
							int num6 = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null)));
							empty = "INSERT INTO tblDefProductPrice (product_price_id,Product_item_ID, Product_Price, Start_Date, readonly,SyncDate)  VALUES(" + Conversions.ToString(num6) + "," + Conversions.ToString(Conversions.ToInteger(row3[0])) + ", " + Conversions.ToString(objProductPrice.Price) + ", CONVERT(DATETIME, '" + Strings.Format(objProductPrice.StartDate, "dd-MMM-yyyy hh:m tt") + "', 108), '" + objProductPrice.IsReadonly + "',getdate())";
							objProductPrice.ActivityLog = new ActivityLog();
							objProductPrice.ActivityLog.SQLType = "INSERT";
							objProductPrice.ActivityLog.TableName = "tblDefProductPrice";
							objProductPrice.ActivityLog.SQL = empty;
							objProductPrice.ActivityLog.ShopID = -1;
							UtilityDAL.BuildSQLLog(objProductPrice.ActivityLog, sqlTransaction);
							empty = "insert into tbldefproductprice (product_price_id,product_item_id, product_price, start_date, end_date, readonly,candela_client_id)  values(" + Conversions.ToString(num6) + "," + Conversions.ToString(Conversions.ToInteger(row3[0])) + ", " + Conversions.ToString(objProductPrice.Price) + ", '" + Strings.Format(objProductPrice.StartDate, "yyyy-MM-dd HH:mm:ss") + "', null,'" + objProductPrice.IsReadonly + "'," + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + ")";
							objProductPrice.ActivityLog = new ActivityLog();
							objProductPrice.ActivityLog.SQLType = "INSERT";
							objProductPrice.ActivityLog.TableName = "tblDefProductPrice";
							objProductPrice.ActivityLog.SQL = empty;
							objProductPrice.ActivityLog.ShopID = -1;
							UtilityDAL.BuildSQLLogForWebstore(objProductPrice.ActivityLog, sqlTransaction);
							empty = "INSERT INTO tblConflictPrevention (product_price_id) VALUES (" + Conversions.ToString(num6) + ")";
							Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null)));
						}
					}
					DataTable dataTable4 = new DataTable();
					empty = "SELECT Average_cost, Cost_Type FROM tblDefProducts WHERE product_id = " + Conversions.ToString(productID);
					sqlDataAdapter = new SqlDataAdapter(empty, SQLHelper.CON_STR);
					sqlDataAdapter.Fill(dataTable4);
					double num7 = default(double);
					string left = default(string);
					if (dataTable4.Rows.Count > 0)
					{
						num7 = Conversions.ToDouble(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable4.Rows[0]["Average_cost"])), 0, RuntimeHelpers.GetObjectValue(dataTable4.Rows[0]["Average_cost"])));
						left = Strings.Trim(Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable4.Rows[0]["Cost_Type"])), "Fixed", RuntimeHelpers.GetObjectValue(dataTable4.Rows[0]["Cost_Type"]))));
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "Percentage", TextCompare: true) == 0)
					{
						foreach (DataRow row4 in dataTable.Rows)
						{
							double num8 = Conversion.Val(objProductPrice.Price) - Conversion.Val(num7 / 100.0) * Conversion.Val(objProductPrice.Price);
							empty = "UPDATE tblProductItem SET Avg_Cost_Price =" + Conversions.ToString(num8) + " WHERE Product_Item_ID = " + Conversions.ToString(Conversions.ToInteger(row4[0]));
							string commandText4 = empty;
							long RecrodAffected = 0L;
							Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText4, null, ref RecrodAffected));
							objProductPrice.ActivityLog = new ActivityLog();
							objProductPrice.ActivityLog.SQLType = "UPDATE";
							objProductPrice.ActivityLog.TableName = "tblDefProductPrice";
							objProductPrice.ActivityLog.SQL = empty;
							objProductPrice.ActivityLog.ShopID = -1;
							UtilityDAL.BuildSQLLog(objProductPrice.ActivityLog, sqlTransaction);
							empty = "update tblproductitem set avg_cost_price =" + Conversions.ToString(num8) + " where product_item_id = " + Conversions.ToString(Conversions.ToInteger(row4[0])) + " and candela_client_id = " + Conversions.ToString(global::Utility.Utility.gintWebStoreID);
							objProductPrice.ActivityLog = new ActivityLog();
							objProductPrice.ActivityLog.SQLType = "UPDATE";
							objProductPrice.ActivityLog.TableName = "tblDefProductPrice";
							objProductPrice.ActivityLog.SQL = empty;
							objProductPrice.ActivityLog.ShopID = -1;
							UtilityDAL.BuildSQLLogForWebstore(objProductPrice.ActivityLog, sqlTransaction);
						}
					}
					sqlTransaction.Commit();
					return true;
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				sqlTransaction.Rollback();
				throw ex2;
			}
			bool result = default(bool);
			return result;
		}
	}

	public bool UpdatePrice(ProductPrice objProductPrice)
	{
		string empty = string.Empty;
		DataTable dataTable = new DataTable();
		DataTable dataTable2 = new DataTable();
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			empty = "UPDATE tblDefProductPrice SET  product_price = " + Conversions.ToString(objProductPrice.Price) + ",  start_date = '" + Strings.Format(objProductPrice.StartDate, "yyyy-MM-dd") + "',syncdate=getdate() WHERE product_price_id = " + Conversions.ToString(objProductPrice.ProductPriceID);
			string commandText = empty;
			long RecrodAffected = 0L;
			int num = Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected));
			objProductPrice.ActivityLog = new ActivityLog();
			objProductPrice.ActivityLog.SQLType = "UPDATE";
			objProductPrice.ActivityLog.TableName = "tblDefProductPrice";
			objProductPrice.ActivityLog.SQL = empty;
			objProductPrice.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objProductPrice.ActivityLog, sqlTransaction);
			empty = "update tbldefproductprice set  product_price = " + Conversions.ToString(objProductPrice.Price) + ",  start_date = '" + Strings.Format(objProductPrice.StartDate, "yyyy-MM-dd HH:mm:ss") + "' where product_price_id = " + Conversions.ToString(objProductPrice.ProductPriceID) + " and  candela_client_id = " + Conversions.ToString(global::Utility.Utility.gintWebStoreID);
			objProductPrice.ActivityLog = new ActivityLog();
			objProductPrice.ActivityLog.SQLType = "UPDATE";
			objProductPrice.ActivityLog.TableName = "tblDefProductPrice";
			objProductPrice.ActivityLog.SQL = empty;
			objProductPrice.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLogForWebstore(objProductPrice.ActivityLog, sqlTransaction);
			if (num > 0)
			{
				empty = "SELECT Average_cost, Cost_Type FROM tblDefProducts  WHERE product_id = " + Conversions.ToString(objProductPrice.ProductID);
				SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(empty, SQLHelper.CON_STR);
				sqlDataAdapter.Fill(dataTable);
				sqlDataAdapter.Dispose();
				double num2 = default(double);
				string left = default(string);
				if (dataTable.Rows.Count > 0)
				{
					num2 = Conversions.ToDouble(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["Average_cost"])), 0, RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["Average_cost"])));
					left = Strings.Trim(Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["Cost_Type"])), "Fixed", RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["Cost_Type"]))));
				}
				empty = "SELECT product_item_id FROM tblDefProductPrice  WHERE product_price_id = " + Conversions.ToString(objProductPrice.ProductPriceID);
				long num3 = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null)));
				if (!(Information.IsDBNull(num3) | (num3 == 0)) && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "Percentage", TextCompare: true) == 0)
				{
					double num4 = Conversion.Val(objProductPrice.Price) - Conversion.Val(num2 / 100.0) * Conversion.Val(objProductPrice.Price);
					empty = "UPDATE tblProductItem SET  Avg_Cost_Price = " + Conversions.ToString(num4) + " WHERE Product_Item_ID = " + Conversions.ToString(num3);
					Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null)));
					objProductPrice.ActivityLog = new ActivityLog();
					objProductPrice.ActivityLog.SQLType = "UPDATE";
					objProductPrice.ActivityLog.TableName = "tblDefProductPrice";
					objProductPrice.ActivityLog.SQL = empty;
					objProductPrice.ActivityLog.ShopID = -1;
					UtilityDAL.BuildSQLLog(objProductPrice.ActivityLog, sqlTransaction);
					empty = "update tblproductitem set  avg_cost_price = " + Conversions.ToString(num4) + " where product_item_id = " + Conversions.ToString(num3) + " and  candela_client_id = " + Conversions.ToString(global::Utility.Utility.gintWebStoreID);
					objProductPrice.ActivityLog = new ActivityLog();
					objProductPrice.ActivityLog.SQLType = "UPDATE";
					objProductPrice.ActivityLog.TableName = "tblDefProductPrice";
					objProductPrice.ActivityLog.SQL = empty;
					objProductPrice.ActivityLog.ShopID = -1;
					UtilityDAL.BuildSQLLogForWebstore(objProductPrice.ActivityLog, sqlTransaction);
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
	}

	public bool DeletePrice(ProductPrice objProductPrice)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		checked
		{
			try
			{
				string commandText = "select product_item_id from tblDefProductInvLevelNBlock  where product_item_id in (" + Conversions.ToString(objProductPrice.ProductItemID) + ")";
				int num = (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null))));
				if (num > 0)
				{
					commandText = "Delete from tblDefProductInvLevelNBlock where product_item_id in (" + Conversions.ToString(objProductPrice.ProductItemID) + ")";
					SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null);
					objProductPrice.ActivityLog = new ActivityLog();
					objProductPrice.ActivityLog.SQLType = "DELETE";
					objProductPrice.ActivityLog.TableName = "tblDefProductInvLevelNBlock";
					objProductPrice.ActivityLog.SQL = commandText;
					objProductPrice.ActivityLog.ShopID = -1;
					UtilityDAL.BuildSQLLog(objProductPrice.ActivityLog, sqlTransaction);
				}
				commandText = "select product_item_id from tblProductsBlocked  where product_item_id in (" + Conversions.ToString(objProductPrice.ProductItemID) + ")";
				num = (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null))));
				if (num > 0)
				{
					commandText = "Delete from tblProductsBlocked where product_item_id in (" + Conversions.ToString(objProductPrice.ProductItemID) + ")";
					SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null);
					objProductPrice.ActivityLog = new ActivityLog();
					objProductPrice.ActivityLog.SQLType = "DELETE";
					objProductPrice.ActivityLog.TableName = "tblProductsBlocked";
					objProductPrice.ActivityLog.SQL = commandText;
					objProductPrice.ActivityLog.ShopID = -1;
					UtilityDAL.BuildSQLLog(objProductPrice.ActivityLog, sqlTransaction);
				}
				commandText = "DELETE FROM tblConflictPrevention WHERE (product_price_id IN (SELECT product_price_id From tblDefProductPrice WHERE (product_item_id IN (" + Conversions.ToString(objProductPrice.ProductItemID) + "))))";
				string commandText2 = commandText;
				long RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected);
				commandText = "delete from tblDefProductPrice  where product_item_id in (" + Conversions.ToString(objProductPrice.ProductItemID) + ")";
				string commandText3 = commandText;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText3, null, ref RecrodAffected);
				objProductPrice.ActivityLog = new ActivityLog();
				objProductPrice.ActivityLog.SQLType = "DELETE";
				objProductPrice.ActivityLog.TableName = "tblDefProductPrice";
				objProductPrice.ActivityLog.SQL = commandText;
				objProductPrice.ActivityLog.ShopID = -1;
				UtilityDAL.BuildSQLLog(objProductPrice.ActivityLog, sqlTransaction);
				commandText = "delete from tbldefproductprice  where product_item_id in (" + Conversions.ToString(objProductPrice.ProductItemID) + ") and candela_client_id = " + Conversions.ToString(global::Utility.Utility.gintWebStoreID);
				objProductPrice.ActivityLog = new ActivityLog();
				objProductPrice.ActivityLog.SQLType = "DELETE";
				objProductPrice.ActivityLog.TableName = "tblDefProductPrice";
				objProductPrice.ActivityLog.SQL = commandText;
				objProductPrice.ActivityLog.ShopID = -1;
				UtilityDAL.BuildSQLLogForWebstore(objProductPrice.ActivityLog, sqlTransaction);
				commandText = "UPDATE tblDefProductPrice SET  end_date = NULL ,syncdate=getdate() WHERE product_price_id = (SELECT MAX(product_price_id) FROM tblDefProductPrice  WHERE product_item_id = (SELECT MAX(product_item_id) FROM tblProductItem  WHERE product_id = " + Conversions.ToString(objProductPrice.ProductID) + "))";
				string commandText4 = commandText;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText4, null, ref RecrodAffected);
				objProductPrice.ActivityLog = new ActivityLog();
				objProductPrice.ActivityLog.SQLType = "UPDATE";
				objProductPrice.ActivityLog.TableName = "tblDefProductPrice";
				objProductPrice.ActivityLog.SQL = commandText;
				objProductPrice.ActivityLog.ShopID = -1;
				UtilityDAL.BuildSQLLog(objProductPrice.ActivityLog, sqlTransaction);
				commandText = "update tbldefproductprice set  end_date = null  where product_price_id = (select max(product_price_id) from tbldefproductprice  where product_item_id = (select max(product_item_id) from tblproductitem  where product_id = " + Conversions.ToString(objProductPrice.ProductID) + ")) and candela_client_id = " + Conversions.ToString(global::Utility.Utility.gintWebStoreID);
				objProductPrice.ActivityLog = new ActivityLog();
				objProductPrice.ActivityLog.SQLType = "UPDATE";
				objProductPrice.ActivityLog.TableName = "tblDefProductPrice";
				objProductPrice.ActivityLog.SQL = commandText;
				objProductPrice.ActivityLog.ShopID = -1;
				UtilityDAL.BuildSQLLogForWebstore(objProductPrice.ActivityLog, sqlTransaction);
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
		}
	}

	public bool SaveProductDefaultValues(Product objProduct)
	{
		string empty = string.Empty;
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			empty = "SELECT line_item_id FROM tblDefProductsDefaultValues WHERE line_item_id = " + Conversions.ToString(objProduct.LineItemID);
			if (Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, empty, null))) == 0)
			{
				empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("INSERT INTO tblDefProductsDefaultValues  (line_item_id, category_id, Gender, Average_cost, product_life_type, calendar_season_id, Technical_details, supplier_id, Basic_designed,  Value_addition_by_ID, Product_group_id, Acquire_type, Manufacture_type, Purchase_type, Packaging_code_id, Age_groups_id, status,   Creation_Date, subcategory_id, Cost_type, Barcode_Print, SalesTaxCodeID,HSCode,vat,sale_tax)  VALUES( " + Conversions.ToString(objProduct.LineItemID), ", "), Conversions.ToString(objProduct.CategoryID)), ", "), "'"), Conversions.ToString(objProduct.Gender)), "', "), Conversions.ToString(objProduct.AverageCost)), ", "), Conversions.ToString(objProduct.ProductLifeType)), ", "), Conversions.ToString(objProduct.CalendarSeasonID)), ", "), "'"), objProduct.TechnicalDetails.Replace("'", "''")), "', "), Conversions.ToString(objProduct.SupplierID)), ", "), Conversions.ToString(objProduct.BasicDesigned)), ", "), Conversions.ToString(objProduct.ValueAdditionByID)), ", "), Conversions.ToString(objProduct.ProductGroupID)), ", "), Conversions.ToString(objProduct.AcquireType)), ", "), Conversions.ToString(objProduct.ManufactureType)), ", "), Conversions.ToString(objProduct.PurchaseType)), ", "), Conversions.ToString(objProduct.PackagingCodeId)), ", "), Conversions.ToString(objProduct.AgeGroupsID)), ", "), Conversions.ToString(objProduct.Status)), ", "), "'"), Strings.Format(objProduct.CreationDate, "yyyy-MM-dd")), "', "), Conversions.ToString(objProduct.SubCategoryID)), ", "), Conversions.ToString(objProduct.CostType)), ", "), Interaction.IIf(objProduct.BarcodePrint, 1, 0)), ", "), objProduct.SaleTaxCodeID), ", "), "'"), objProduct.HSCode), "', "), objProduct.VAT), ", "), objProduct.SaleTax), ""), ") Select Ident_Current('tblDefProductsDefaultValues')"));
				int num = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null)));
				empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("INSERT INTO tblDefProductsDefaultValues  (Product_Default_Value_ID,line_item_id, category_id, Gender, Average_cost, product_life_type, calendar_season_id, Technical_details, supplier_id, Basic_designed,  Value_addition_by_ID, Product_group_id, Acquire_type, Manufacture_type, Purchase_type, Packaging_code_id, Age_groups_id, status,   Creation_Date, subcategory_id, Cost_type, Barcode_Print, SalesTaxCodeID,HSCode,vat,sale_tax)  VALUES( " + Conversions.ToString(num), ","), Conversions.ToString(objProduct.LineItemID)), ", "), Conversions.ToString(objProduct.CategoryID)), ", "), "'"), Conversions.ToString(objProduct.Gender)), "', "), Conversions.ToString(objProduct.AverageCost)), ", "), Conversions.ToString(objProduct.ProductLifeType)), ", "), Conversions.ToString(objProduct.CalendarSeasonID)), ", "), "'"), objProduct.TechnicalDetails.Replace("'", "''")), "', "), Conversions.ToString(objProduct.SupplierID)), ", "), Conversions.ToString(objProduct.BasicDesigned)), ", "), Conversions.ToString(objProduct.ValueAdditionByID)), ", "), Conversions.ToString(objProduct.ProductGroupID)), ", "), Conversions.ToString(objProduct.AcquireType)), ", "), Conversions.ToString(objProduct.ManufactureType)), ", "), Conversions.ToString(objProduct.PurchaseType)), ", "), Conversions.ToString(objProduct.PackagingCodeId)), ", "), Conversions.ToString(objProduct.AgeGroupsID)), ", "), Conversions.ToString(objProduct.Status)), ", "), "'"), Strings.Format(objProduct.CreationDate, "yyyy-MM-dd")), "', "), Conversions.ToString(objProduct.SubCategoryID)), ", "), Conversions.ToString(objProduct.CostType)), ", "), Interaction.IIf(objProduct.BarcodePrint, 1, 0)), ", "), objProduct.SaleTaxCodeID), ", "), "'"), objProduct.HSCode), "', "), objProduct.VAT), ", "), objProduct.SaleTax), ")"));
				objProduct.ActivityLog = new ActivityLog();
				objProduct.ActivityLog.SQLType = "INSERT";
				objProduct.ActivityLog.TableName = "tblDefProductsDefaultValues";
				objProduct.ActivityLog.SQL = empty;
				objProduct.ActivityLog.ShopID = -1;
				UtilityDAL.BuildSQLLog(objProduct.ActivityLog, sqlTransaction);
			}
			else
			{
				empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("UPDATE tblDefProductsDefaultValues SET  line_item_id = " + Conversions.ToString(objProduct.LineItemID), ", "), " category_id = "), Conversions.ToString(objProduct.CategoryID)), ", "), " Gender = "), Conversions.ToString(objProduct.Gender)), ", "), " Average_cost = "), Conversions.ToString(objProduct.AverageCost)), ","), " product_life_type = "), Conversions.ToString(objProduct.ProductLifeType)), ","), " calendar_season_id = "), Conversions.ToString(objProduct.CalendarSeasonID)), ", "), " Technical_details = '"), objProduct.TechnicalDetails.Replace("'", "''")), "', "), " supplier_id = "), Conversions.ToString(objProduct.SupplierID)), ", "), " Basic_designed = "), Conversions.ToString(objProduct.BasicDesigned)), ", "), " Value_addition_by_ID = "), Conversions.ToString(objProduct.ValueAdditionByID)), ", "), " Product_group_id = "), Conversions.ToString(objProduct.ProductGroupID)), ", "), " Acquire_type = "), Conversions.ToString(objProduct.AcquireType)), ", "), " Manufacture_type = "), Conversions.ToString(objProduct.ManufactureType)), ", "), " Purchase_type = "), Conversions.ToString(objProduct.PurchaseType)), ", "), " Packaging_code_id = "), Conversions.ToString(objProduct.PackagingCodeId)), ", "), " Age_groups_id = "), Conversions.ToString(objProduct.AgeGroupsID)), ", "), " status = "), Conversions.ToString(objProduct.Status)), ", "), " Creation_Date = '"), Strings.Format(objProduct.CreationDate, "yyyy-MM-dd")), "', "), " subcategory_id = "), Conversions.ToString(objProduct.SubCategoryID)), ", "), " Cost_Type = "), Conversions.ToString(objProduct.CostType)), ", "), " Barcode_Print = "), Interaction.IIf(objProduct.BarcodePrint, 1, 0)), ", "), " SalesTaxCodeID = "), objProduct.SaleTaxCodeID), ", "), " HSCode = '"), objProduct.HSCode), "', "), " vat = "), objProduct.VAT), ", "), " sale_tax = "), objProduct.SaleTax), ", "), " WholeSalePrice = "), objProduct.WholeSalePrice), ""), " WHERE line_item_id = "), objProduct.LineItemID));
				string commandText = empty;
				long RecrodAffected = 0L;
				Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected));
				objProduct.ActivityLog = new ActivityLog();
				objProduct.ActivityLog.SQLType = "UPDATE";
				objProduct.ActivityLog.TableName = "tblDefProductsDefaultValues";
				objProduct.ActivityLog.SQL = empty;
				objProduct.ActivityLog.ShopID = -1;
				UtilityDAL.BuildSQLLog(objProduct.ActivityLog, sqlTransaction);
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
	}

	public DataTable GetProductDefaultValues(int intLineItemId)
	{
		SqlDataAdapter sqlDataAdapter = default(SqlDataAdapter);
		try
		{
			DataTable dataTable = new DataTable();
			string selectCommandText = "SELECT sort_order [Sort Order], category_id [Category ID], Gender, Average_cost [Average Cost], product_life_type [Product Life Type],  calendar_season_id [Calendar Season Id], Technical_details [Technical Details], supplier_id [Supplier Id], Basic_designed [Basic Designed],  Value_addition_by_ID [Value Addition By Id], Product_group_id [Product Group Id], Acquire_type [Acquire Type], Manufacture_type [Manufacture Type],  Purchase_type [Purchase Type], Packaging_code_id [Packaging Code Id], Age_groups_id [Age Group Id], status, custom_discount [Custom Discount],  number_of_pieces [No Of Pieces], Creation_Date [Creation Date], subcategory_id [Sub Category Id], Cost_type [Cost Type], Barcode_Print [Barcode Print], SalesTaxCodeID,HSCode ,vat,sale_tax [Sale Tax], WholeSalePrice [WholeSale Price] FROM tblDefProductsDefaultValues WHERE line_item_id = " + Conversions.ToString(intLineItemId);
			sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			sqlDataAdapter.Fill(dataTable);
			return dataTable;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		finally
		{
			sqlDataAdapter.Dispose();
		}
	}

	public static DataTable GetTemplateProBarCode()
	{
		DataTable dataTable = new DataTable();
		try
		{
			string selectCommandText = "SELECT barcode_name, image_name, rpt_file_name, with_size_color, is_active,no_of_rows, left_margin, top_margin, max_product_code, default_left_margin, default_right_margin  From tblTemplateProductBarcode WHERE (is_active = 1)";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			sqlDataAdapter.Fill(dataTable);
			return dataTable;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public static bool CanRemoveSize(SqlTransaction trans, long lngProductId, long lngSizeId)
	{
		try
		{
			string commandText = "SELECT COUNT(*) FROM tblShopProductInventory INNER JOIN tblProductItem ON tblShopProductInventory.Product_Item_Id = tblProductItem.Product_Item_Id WHERE tblProductItem.Product_Id = " + Conversions.ToString(lngProductId) + " AND tblProductItem.Size_Id = " + Conversions.ToString(lngSizeId);
			if (Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, commandText, null)) == 0)
			{
				commandText = "SELECT COUNT(*) FROM tblpurchaseorderdetail  INNER JOIN tblProductItem ON tblpurchaseorderdetail.Product_Item_Id = tblProductItem.Product_Item_Id WHERE tblProductItem.Product_Id = " + Conversions.ToString(lngProductId) + " AND tblProductItem.Size_Id = " + Conversions.ToString(lngSizeId);
				if (Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, commandText, null)) == 0)
				{
					return true;
				}
				return false;
			}
			return false;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		finally
		{
			SqlDataAdapter sqlDataAdapter = null;
		}
	}

	public static bool CanRemoveCombination(SqlTransaction trans, long lngProductId, long lngCombinationId)
	{
		try
		{
			string commandText = "SELECT COUNT(*) FROM tblShopProductInventory INNER JOIN tblProductItem ON tblShopProductInventory.Product_Item_Id = tblProductItem.Product_Item_Id WHERE tblProductItem.Product_Id = " + Conversions.ToString(lngProductId) + " AND tblProductItem.Combinition_Id = " + Conversions.ToString(lngCombinationId);
			if (Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, commandText, null)) == 0)
			{
				commandText = "SELECT COUNT(*) FROM tblpurchaseorderdetail  INNER JOIN tblProductItem ON tblpurchaseorderdetail.Product_Item_Id = tblProductItem.Product_Item_Id WHERE tblProductItem.Product_Id = " + Conversions.ToString(lngProductId) + " AND tblProductItem.Combinition_Id = " + Conversions.ToString(lngCombinationId);
				if (Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, commandText, null)) == 0)
				{
					return true;
				}
				return false;
			}
			return false;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		finally
		{
			SqlDataAdapter sqlDataAdapter = null;
		}
	}

	public static bool DeleteSKU(SqlTransaction trans, long lngProductId, long lngSizeId = 0L, long lngCombinationId = 0L)
	{
		Product product = new Product();
		try
		{
			if (lngSizeId > 0)
			{
				string text = "DELETE FROM tblConflictPrevention  WHERE product_item_id IN  (SELECT product_item_id FROM tblProductItem  WHERE product_id = " + Conversions.ToString(lngProductId) + " AND size_id = " + Conversions.ToString(lngSizeId) + ")";
				string commandText = text;
				long RecrodAffected = 0L;
				Convert.ToInt32(SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected));
				text = "DELETE FROM tblConflictPrevention  WHERE product_price_id IN  (SELECT product_price_id FROM tblDefProductPrice  WHERE product_item_id IN  (SELECT product_item_id FROM tblProductItem  WHERE product_id = " + Conversions.ToString(lngProductId) + " AND size_id = " + Conversions.ToString(lngSizeId) + "))";
				string commandText2 = text;
				RecrodAffected = 0L;
				Convert.ToInt32(SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText2, null, ref RecrodAffected));
				text = "DELETE FROM tblDefProductPrice  WHERE product_item_id IN  (SELECT product_item_id FROM tblProductItem  WHERE product_id = " + Conversions.ToString(lngProductId) + " AND size_id = " + Conversions.ToString(lngSizeId) + ")";
				string commandText3 = text;
				RecrodAffected = 0L;
				Convert.ToInt32(SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText3, null, ref RecrodAffected));
				product.ActivityLog.SQLType = "DELETE";
				product.ActivityLog.TableName = "tblDefProductPrice";
				product.ActivityLog.SQL = text;
				product.ActivityLog.ShopID = -1;
				UtilityDAL.BuildSQLLog(product.ActivityLog, trans);
				text = "delete from tbldefproductprice  where product_item_id in  (select product_item_id from tblproductitem  where product_id = " + Conversions.ToString(lngProductId) + " and size_id = " + Conversions.ToString(lngSizeId) + " and candela_client_id = " + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + ") and candela_client_id = " + Conversions.ToString(global::Utility.Utility.gintWebStoreID);
				product.ActivityLog.SQLType = "DELETE";
				product.ActivityLog.TableName = "tblDefProductPrice";
				product.ActivityLog.SQL = text;
				product.ActivityLog.ShopID = -1;
				UtilityDAL.BuildSQLLogForWebstore(product.ActivityLog, trans);
				text = "DELETE FROM TblProductItem  WHERE product_id = " + Conversions.ToString(lngProductId) + " AND size_id = " + Conversions.ToString(lngSizeId);
				string commandText4 = text;
				RecrodAffected = 0L;
				Convert.ToInt32(SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText4, null, ref RecrodAffected));
				product.ActivityLog.SQLType = "DELETE";
				product.ActivityLog.TableName = "TblProductItem";
				product.ActivityLog.SQL = text;
				product.ActivityLog.ShopID = -1;
				UtilityDAL.BuildSQLLog(product.ActivityLog, trans);
				text = "delete from tblproductitem  where size_id  = " + Conversions.ToString(lngSizeId) + " and product_id = " + Conversions.ToString(lngProductId) + " and candela_client_id = " + Conversions.ToString(global::Utility.Utility.gintWebStoreID);
				product.ActivityLog.SQLType = "DELETE";
				product.ActivityLog.TableName = "TblProductItem";
				product.ActivityLog.SQL = text;
				product.ActivityLog.ShopID = -1;
				UtilityDAL.BuildSQLLogForWebstore(product.ActivityLog, trans);
			}
			else if (lngCombinationId > 0)
			{
				string text = "DELETE FROM tblConflictPrevention  WHERE product_item_id IN  (SELECT product_item_id FROM tblProductItem  WHERE product_id = " + Conversions.ToString(lngProductId) + " AND combinition_id = " + Conversions.ToString(lngCombinationId) + ")";
				string commandText5 = text;
				long RecrodAffected = 0L;
				Convert.ToInt32(SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText5, null, ref RecrodAffected));
				text = "DELETE FROM tblConflictPrevention  WHERE product_price_id IN  (SELECT product_price_id FROM tblDefProductPrice  WHERE product_item_id IN  (SELECT product_item_id FROM tblProductItem  WHERE product_id = " + Conversions.ToString(lngProductId) + " AND combinition_id = " + Conversions.ToString(lngCombinationId) + "))";
				string commandText6 = text;
				RecrodAffected = 0L;
				Convert.ToInt32(SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText6, null, ref RecrodAffected));
				text = "DELETE FROM tblDefProductPrice  WHERE product_item_id IN  (SELECT product_item_id FROM tblProductItem  WHERE product_id = " + Conversions.ToString(lngProductId) + " AND combinition_id = " + Conversions.ToString(lngCombinationId) + ")";
				string commandText7 = text;
				RecrodAffected = 0L;
				Convert.ToInt32(SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText7, null, ref RecrodAffected));
				product.ActivityLog.SQLType = "DELETE";
				product.ActivityLog.TableName = "tblDefProductPrice";
				product.ActivityLog.SQL = text;
				product.ActivityLog.ShopID = -1;
				UtilityDAL.BuildSQLLog(product.ActivityLog, trans);
				text = "delete from tbldefproductprice  where product_item_id in  (select product_item_id from tblproductitem  where product_id = " + Conversions.ToString(lngProductId) + " and combinition_id = " + Conversions.ToString(lngCombinationId) + " and candela_client_id = " + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + " ) and candela_client_id = " + Conversions.ToString(global::Utility.Utility.gintWebStoreID);
				product.ActivityLog.SQLType = "DELETE";
				product.ActivityLog.TableName = "tblDefProductPrice";
				product.ActivityLog.SQL = text;
				product.ActivityLog.ShopID = -1;
				UtilityDAL.BuildSQLLogForWebstore(product.ActivityLog, trans);
				text = "DELETE FROM TblProductItem  WHERE product_id = " + Conversions.ToString(lngProductId) + " AND combinition_id = " + Conversions.ToString(lngCombinationId);
				string commandText8 = text;
				RecrodAffected = 0L;
				Convert.ToInt32(SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText8, null, ref RecrodAffected));
				product.ActivityLog.SQLType = "DELETE";
				product.ActivityLog.TableName = "TblProductItem";
				product.ActivityLog.SQL = text;
				product.ActivityLog.ShopID = -1;
				UtilityDAL.BuildSQLLog(product.ActivityLog, trans);
				text = "delete from tblproductitem  where combinition_id = " + Conversions.ToString(lngCombinationId) + " and product_id = " + Conversions.ToString(lngProductId) + " and candela_client_id  = " + Conversions.ToString(global::Utility.Utility.gintWebStoreID);
				product.ActivityLog.SQLType = "DELETE";
				product.ActivityLog.TableName = "TblProductItem";
				product.ActivityLog.SQL = text;
				product.ActivityLog.ShopID = -1;
				UtilityDAL.BuildSQLLogForWebstore(product.ActivityLog, trans);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		finally
		{
		}
		bool result = default(bool);
		return result;
	}

	public bool SKUExists(SqlTransaction trans, long lngProductId, long lngSizeId, long lngCombinationId)
	{
		try
		{
			string commandText = "SELECT Count(*) FROM tblProductItem WHERE product_id = " + Conversions.ToString(lngProductId) + " AND size_id = " + Conversions.ToString(lngSizeId) + " AND combinition_id = " + Conversions.ToString(lngCombinationId);
			if (Convert.ToInt16(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(trans, CommandType.Text, commandText, null))) == 0)
			{
				return false;
			}
			return true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public static void GenerateBarcodeReport(int intProductId, int intSizeId, int intCombinationId, int intFrom, int intTo, bool blnRange, int intNoOfBarcodes, ProductBarcode objProductBarcode, bool objWithSizeAndColor)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		checked
		{
			try
			{
				string text = "DELETE FROM TmpLabels";
				string commandText = text;
				long RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
				text = (objWithSizeAndColor ? ("SELECT (SELECT config_value FROM tblRCMSConfiguration WHERE (config_no = 116)) AS Company,  tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code AS Prod_code,   tblDefSizes.field_name AS [Size], tblDefProducts.item_name, tblDefProductPrice.product_price,   tblDefCombinitions.field_name AS Combination, isnull(tblDefProductGroups.field_name,'') AS Atbs1,   isnull(tblDefCategory.field_name,'') AS Atbs2, ISNULL(tblDefDefects.field_name, 0) AS Atbs3,   (SELECT     config_value FROM          tblRCMSConfiguration         WHERE      (config_no = 70)) AS Atbs4,   tbldefproducts.Other_Code AS Vendor_Code FROM tblDefProductPrice  INNER JOIN       tblDefProducts   INNER JOIN     tblProductItem ON tblDefProducts.product_id = tblProductItem.Product_ID   INNER JOIN tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id   INNER JOIN  tblDefCombinitions ON tblProductItem.Combinition_ID = tblDefCombinitions.combinition_id   ON tblDefProductPrice.product_item_id = tblProductItem.Product_Item_ID   LEFT OUTER JOIN tblDefCategory ON tblDefProducts.category_id = tblDefCategory.category_id   LEFT OUTER JOIN tblDefProductGroups ON tblDefProducts.Product_group_id = tblDefProductGroups.product_group_id   LEFT OUTER JOIN tblDefDefects ON tblDefProducts.subcategory_id = tblDefDefects.defect_id   WHERE tblDefProductPrice.end_date Is NULL  AND tblDefProducts.product_id = " + Conversions.ToString(intProductId) + " AND tblDefCombinitions.combinition_id = " + Conversions.ToString(intCombinationId) + " AND tblDefSizes.size_id = " + Conversions.ToString(intSizeId) + " ORDER BY tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code, tblDefProducts.item_name") : ("SELECT (SELECT config_value FROM tblRCMSConfiguration WHERE (config_no = 116)) AS Company,  tblDefProducts.Product_number  AS Prod_code, tblDefSizes.field_name AS [Size], tblDefProducts.item_name,   tblDefProductPrice.product_price, tblDefCombinitions.field_name AS Combination,   isnull(tblDefProductGroups.field_name,'') AS Atbs1, isnull(tblDefCategory.field_name,'') AS Atbs2,   ISNULL(tblDefDefects.field_name, '') AS Atbs3,   (SELECT config_value FROM tblRCMSConfiguration WHERE (config_no = 70)) AS Atbs4,   tbldefproducts.Other_code AS Vendor_Code FROM tblDefProductPrice  INNER JOIN tblDefProducts   INNER JOIN     tblProductItem ON tblDefProducts.product_id = tblProductItem.Product_ID   INNER JOIN tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id   INNER JOIN        tblDefCombinitions ON tblProductItem.Combinition_ID = tblDefCombinitions.combinition_id   ON tblDefProductPrice.product_item_id = tblProductItem.Product_Item_ID   LEFT OUTER JOIN tblDefCategory ON tblDefProducts.category_id = tblDefCategory.category_id   LEFT OUTER JOIN tblDefProductGroups ON tblDefProducts.Product_group_id = tblDefProductGroups.product_group_id   LEFT OUTER JOIN tblDefDefects ON tblDefProducts.subcategory_id = tblDefDefects.defect_id   WHERE(tblDefProductPrice.end_date Is NULL)  AND tblDefProducts.product_id = " + Conversions.ToString(intProductId) + " AND tblDefCombinitions.combinition_id = " + Conversions.ToString(intCombinationId) + " AND tblDefSizes.size_id = " + Conversions.ToString(intSizeId) + " ORDER BY tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code, tblDefProducts.item_name"));
				SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(text, SQLHelper.CON_STR);
				DataTable dataTable = new DataTable();
				sqlDataAdapter.Fill(dataTable);
				if (objProductBarcode.WithSizeColor)
				{
					objProductBarcode.MaxProductCode = Conversions.ToInteger(global::Utility.Utility.GetSystemConfigurationValue("product_code_length")) + 8;
				}
				else
				{
					objProductBarcode.MaxProductCode = Conversions.ToInteger(global::Utility.Utility.GetSystemConfigurationValue("product_code_length"));
				}
				if (dataTable.Rows.Count > 0)
				{
					DataRow dataRow = dataTable.Rows[0];
					if (blnRange)
					{
						int noOfRows = objProductBarcode.NoOfRows;
						int num = 1;
						while (true)
						{
							int num2 = num;
							int num3 = noOfRows;
							if (num2 > num3)
							{
								break;
							}
							if ((num >= intFrom) & (num <= intTo))
							{
								int noOfColumns = objProductBarcode.NoOfColumns;
								int num4 = 1;
								while (true)
								{
									int num5 = num4;
									num3 = noOfColumns;
									if (num5 > num3)
									{
										break;
									}
									if (dataRow["Prod_code"].ToString().Length <= objProductBarcode.MaxProductCode)
									{
										text = "INSERT INTO TmpLabels (Company, prod_code, prod_name, prod_size, prod_color, prod_price,prod_atbs1,prod_atbs2,prod_atbs3,prod_atbs4,prod_atbs5,prod_atbs6,Vendor_Code) VALUES ('" + dataRow["Company"].ToString().Replace("'", "''") + "', '" + dataRow["Prod_code"].ToString().Replace("'", "''") + "', '" + dataRow["item_name"].ToString().Replace("'", "''") + "', '" + dataRow["Size"].ToString().Replace("'", "''") + "', '" + dataRow["Combination"].ToString().Replace("'", "''") + "', " + dataRow["product_price"].ToString().Replace("'", "''") + ",'" + dataRow["Atbs1"].ToString().Replace("'", "''") + "','" + dataRow["Atbs2"].ToString().Replace("'", "''") + "','" + dataRow["Atbs3"].ToString().Replace("'", "''") + "','" + dataRow["Atbs4"].ToString().Replace("'", "''") + "',Null,Null,'" + dataRow["Vendor_Code"].ToString().Replace("'", "''") + "')";
										Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null)));
									}
									num4++;
								}
							}
							num++;
						}
					}
					else
					{
						int num6 = intNoOfBarcodes - 1;
						int num7 = 0;
						while (true)
						{
							int num8 = num7;
							int num3 = num6;
							if (num8 > num3)
							{
								break;
							}
							if (dataRow["Prod_code"].ToString().Length <= objProductBarcode.MaxProductCode)
							{
								text = "INSERT INTO TmpLabels (Company, prod_code, prod_name, prod_size, prod_color, prod_price,prod_atbs1,prod_atbs2,prod_atbs3,prod_atbs4,prod_atbs5,prod_atbs6,Vendor_Code) VALUES ('" + dataRow["Company"].ToString().Replace("'", "''") + "', '" + dataRow["Prod_code"].ToString().Replace("'", "''") + "', '" + dataRow["item_name"].ToString().Replace("'", "''") + "', '" + dataRow["Size"].ToString().Replace("'", "''") + "', '" + dataRow["Combination"].ToString().Replace("'", "''") + "', " + dataRow["product_price"].ToString().Replace("'", "''") + ",'" + dataRow["Atbs1"].ToString().Replace("'", "''") + "','" + dataRow["Atbs2"].ToString().Replace("'", "''") + "','" + dataRow["Atbs3"].ToString().Replace("'", "''") + "','" + dataRow["Atbs4"].ToString().Replace("'", "''") + "',Null,Null, '" + dataRow["Vendor_Code"].ToString().Replace("'", "''") + "')";
								Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null)));
							}
							num7++;
						}
					}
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
				SqlDataAdapter sqlDataAdapter = null;
			}
		}
	}

	public ProductBarcode GetProductBarcode()
	{
		try
		{
			DataTable dataTable = new DataTable();
			string selectCommandText = "SELECT barcode_name, image_name, rpt_file_name, with_size_color, is_active, no_of_rows, no_of_columns,  left_margin, top_margin, max_product_code, default_left_margin, default_right_margin  FROM tblTemplateProductBarcode WHERE (is_active = 1)";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			sqlDataAdapter.Fill(dataTable);
			ProductBarcode productBarcode = new ProductBarcode();
			ProductBarcode productBarcode2 = productBarcode;
			if (dataTable.Rows.Count > 0)
			{
				productBarcode2.BarcodeName = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["barcode_name"])), "", RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["barcode_name"])));
				productBarcode2.ImageName = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["image_name"])), "", RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["image_name"])));
				productBarcode2.RptFileName = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["rpt_file_name"])), "", RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["rpt_file_name"])));
				productBarcode2.WithSizeColor = Conversions.ToBoolean(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["with_size_color"])), false, RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["with_size_color"])));
				productBarcode2.IsActive = Conversions.ToBoolean(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["is_active"])), false, RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["is_active"])));
				productBarcode2.NoOfRows = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["no_of_rows"])), 0, RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["no_of_rows"])));
				productBarcode2.NoOfColumns = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["no_of_columns"])), 0, RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["no_of_columns"])));
				productBarcode2.LeftMargin = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["left_margin"])), 0, RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["left_margin"])));
				productBarcode2.TopMargin = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["top_margin"])), 0, RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["top_margin"])));
				productBarcode2.MaxProductCode = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["max_product_code"])), 0, RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["max_product_code"])));
				productBarcode2.DefaultLeftMargin = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["default_left_margin"])), 0, RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["default_left_margin"])));
				productBarcode2.DefaultRightMargin = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["default_right_margin"])), 0, RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["default_right_margin"])));
			}
			productBarcode2 = null;
			return productBarcode;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		finally
		{
			SqlDataAdapter sqlDataAdapter = null;
		}
	}

	public ProductBarcode GetProductBarcode(DataRowView row)
	{
		try
		{
			ProductBarcode productBarcode = new ProductBarcode();
			ProductBarcode productBarcode2 = productBarcode;
			productBarcode2.BarcodeName = Conversions.ToString(row["barcode_name"]);
			productBarcode2.ImageName = row["image_name"].ToString();
			productBarcode2.RptFileName = row["rpt_file_name"].ToString();
			productBarcode2.WithSizeColor = Conversions.ToBoolean(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(row["with_size_color"])), false, RuntimeHelpers.GetObjectValue(row["With_size_color"])));
			productBarcode2.IsActive = Conversions.ToBoolean(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(row["is_active"])), false, RuntimeHelpers.GetObjectValue(row["is_active"])));
			productBarcode2.NoOfRows = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(row["no_of_rows"])), 0, RuntimeHelpers.GetObjectValue(row["no_of_rows"])));
			productBarcode2.NoOfColumns = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(row["no_of_columns"])), 0, RuntimeHelpers.GetObjectValue(row["no_of_columns"])));
			productBarcode2.LeftMargin = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(row["left_margin"])), 0, RuntimeHelpers.GetObjectValue(row["left_margin"])));
			productBarcode2.TopMargin = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(row["top_margin"])), 0, RuntimeHelpers.GetObjectValue(row["top_margin"])));
			productBarcode2.MaxProductCode = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(row["max_product_code"])), 0, RuntimeHelpers.GetObjectValue(row["max_product_code"])));
			productBarcode2.DefaultLeftMargin = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(row["default_left_margin"])), 0, RuntimeHelpers.GetObjectValue(row["default_left_margin"])));
			productBarcode2.DefaultRightMargin = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(row["default_right_margin"])), 0, RuntimeHelpers.GetObjectValue(row["default_right_margin"])));
			productBarcode2 = null;
			return productBarcode;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		finally
		{
			SqlDataAdapter sqlDataAdapter = null;
		}
	}

	public bool CanChangeProductType(long lngProductID)
	{
		DataTable productItems = GetProductItems(lngProductID);
		UniqueConstraint constraint = new UniqueConstraint("PrdItemID", productItems.Columns["Product Item ID"], isPrimaryKey: true);
		productItems.Constraints.Add(constraint);
		checked
		{
			int num = productItems.Rows.Count - 1;
			int num2 = 0;
			string text = default(string);
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 > num4)
				{
					break;
				}
				text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text + ",", productItems.Rows[num2]["Product item id"]));
				num2++;
			}
			text = Strings.Mid(text, 2, Strings.Len(text) - 1);
			string strSql = "Select Product_Item_ID, Quantity from tblShopProductInventory where product_item_id in ( " + text + ") and quantity <> 0";
			DataTable dataTable = new DALReports().GetDataTable(strSql);
			try
			{
				int num5 = dataTable.Rows.Count - 1;
				int num6 = 0;
				while (true)
				{
					int num7 = num6;
					int num4 = num5;
					if (num7 > num4)
					{
						break;
					}
					DataRow dataRow = productItems.Rows.Find(RuntimeHelpers.GetObjectValue(dataTable.Rows[num6]["Product_Item_ID"]));
					if (dataRow != null)
					{
						return false;
					}
					num6++;
				}
				return true;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
			finally
			{
				productItems.Dispose();
				dataTable.Dispose();
			}
		}
	}

	public bool IsExistsAssembly(long lngProductID)
	{
		try
		{
			DataTable productItems = GetProductItems(lngProductID);
			string text = string.Empty;
			foreach (DataRow row in productItems.Rows)
			{
				text = ((text.Length != 0) ? (text + ", " + row["Product Item ID"].ToString()) : row["Product Item ID"].ToString());
			}
			string strSql = "Select Product_Item_ID_Assembly from tblDefProductAssembly where Product_Item_ID_Assembly in(" + text + ")";
			DataTable dataTable = new DALReports().GetDataTable(strSql);
			if (dataTable.Rows.Count > 0)
			{
				return true;
			}
			return false;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public string IsAssemblyChild(long lngProductID)
	{
		try
		{
			DataTable productItems = GetProductItems(lngProductID);
			string text = string.Empty;
			foreach (DataRow row in productItems.Rows)
			{
				text = ((text.Length != 0) ? (text + ", " + row["Product Item ID"].ToString()) : row["Product Item ID"].ToString());
			}
			string strSql = "select Product_code from tbldefproducts inner join tblProductItem on tblProductItem.Product_ID=tbldefproducts.product_id inner join tbldefProductAssembly on tbldefProductAssembly.Product_Item_ID_Assembly=tblProductItem.Product_Item_ID where Product_Item_ID_Part in(" + text + ")";
			DataTable dataTable = new DALReports().GetDataTable(strSql);
			if (dataTable.Rows.Count > 0)
			{
				return Conversions.ToString(dataTable.Rows[0]["Product_code"]);
			}
			return "";
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public DataTable GetAssembly(long lngProductItemID)
	{
		string strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("SELECT     dbo.tblDefProductAssembly.Product_Item_ID_Part ProductItemID, NULL AS [SR No],", Interaction.IIf(Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("product_code_only")), "  tblDefProducts.Product_number  AS Code ", " tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code AS Code")), ", dbo.tblDefProducts.item_name AS [Name], "), " dbo.tblDefProductAssembly.Quantity Qty,0.00 as [Retail Price], 0.00 as [Cost Price], 0.00 as [Net Retail Amount],0.00 As [Net Cost Amount], 'Delete' as [Delete] "), " FROM         dbo.tblDefProductAssembly inner join"), " tblproductItem on tblproductItem.Product_Item_ID = tblDefProductAssembly.Product_Item_ID_Part  INNER JOIN "), " dbo.tblDefProducts ON tbldefproducts.product_id = tblproductItem.Product_ID inner join "), " tbldefsizes on tbldefsizes.size_id = tblproductItem.Size_ID inner join "), " tbldefCombinitions on tbldefcombinitions.combinition_id = tblproductItem.Combinition_id  "), "     where(tblDefProductAssembly.Product_Item_ID_Assembly = "), lngProductItemID), ")"));
		DataTable dataTable = new DALReports().GetDataTable(strSql);
		checked
		{
			try
			{
				if (dataTable.Rows.Count > 0)
				{
					int num = dataTable.Rows.Count - 1;
					int num2 = 0;
					while (true)
					{
						int num3 = num2;
						int num4 = num;
						if (num3 > num4)
						{
							break;
						}
						dataTable.Rows[num2]["Sr No"] = num2 + 1;
						num2++;
					}
				}
				return dataTable;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
			finally
			{
				dataTable.Dispose();
			}
		}
	}

	public int GetAssemblyConsumptionLevel(int masterProductItemID)
	{
		string commandText = "sELECT     top(1)  isnull(AssemblyConsumptionLevel, 2) from  dbo.tblDefProductAssembly       where(tblDefProductAssembly.Product_Item_ID_Assembly = " + Conversions.ToString(masterProductItemID) + ")";
		try
		{
			return checked((int)Math.Round(Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("", SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null)))));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public bool SaveAssembly(List<ProductAssembly> objProductAssembly)
	{
		string empty = string.Empty;
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			foreach (ProductAssembly item in objProductAssembly)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(item.RowState, "Add", TextCompare: true) == 0)
				{
					empty = "INSERT INTO tblDefProductAssembly (Product_Item_ID_Assembly, Product_Item_ID_Part, Start_Date, Quantity, AssemblyConsumptionLevel)  VALUES(" + Conversions.ToString(item.ProductIDAssembly) + ", " + Conversions.ToString(item.Product.ProductID) + ",  getdate(),  " + Conversions.ToString(item.Quantity) + ", " + Conversions.ToString(item.AssemblyConsumptionLevel) + ") Select  Ident_Current('tblDefProductAssembly')";
					int num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null));
					empty = "INSERT INTO tblDefProductAssembly (Product_Assembly_ID,Product_Item_ID_Assembly, Product_Item_ID_Part, Start_Date, Quantity, AssemblyConsumptionLevel)  VALUES(" + Conversions.ToString(num) + "," + Conversions.ToString(item.ProductIDAssembly) + ", " + Conversions.ToString(item.Product.ProductID) + ",  getdate(), " + Conversions.ToString(item.Quantity) + ", " + Conversions.ToString(item.AssemblyConsumptionLevel) + ")";
					item.ActivityLog.SQLType = "INSERT";
					item.ActivityLog.TableName = "tblDefProductAssembly";
					item.ActivityLog.SQL = empty;
					item.ActivityLog.ShopID = -1;
					item.ActivityLog.UserID = global::Utility.Utility.gobjUserID;
					UtilityDAL.BuildSQLLog(item.ActivityLog, sqlTransaction);
					empty = "insert into tbldefproductassembly (product_assembly_id,product_item_id_assembly, product_item_id_part, start_date, quantity,candela_client_id)  values(" + Conversions.ToString(num) + "," + Conversions.ToString(item.ProductIDAssembly) + ", " + Conversions.ToString(item.Product.ProductID) + ",  Now(), " + Conversions.ToString(item.Quantity) + "," + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + ")";
					item.ActivityLog.SQLType = "INSERT";
					item.ActivityLog.TableName = "tblDefProductAssembly";
					item.ActivityLog.SQL = empty;
					item.ActivityLog.ShopID = -1;
					item.ActivityLog.UserID = global::Utility.Utility.gobjUserID;
					UtilityDAL.BuildSQLLogForWebstore(item.ActivityLog, sqlTransaction);
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(item.RowState, "Edit", TextCompare: true) == 0)
				{
					empty = "Update tblDefProductAssembly Set Product_Item_ID_Part = " + Conversions.ToString(item.Product.ProductID) + ",   Quantity=" + Conversions.ToString(item.Quantity) + " , AssemblyConsumptionLevel = " + Conversions.ToString(item.AssemblyConsumptionLevel) + "  Where Product_Item_ID_Part =" + Conversions.ToString(item.Product.ProductID) + " and Product_Item_ID_Assembly=" + Conversions.ToString(item.ProductIDAssembly);
					SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null);
					item.ActivityLog.SQLType = "UPDATE";
					item.ActivityLog.TableName = "tblDefProductAssembly";
					item.ActivityLog.SQL = empty;
					item.ActivityLog.ShopID = -1;
					item.ActivityLog.UserID = global::Utility.Utility.gobjUserID;
					UtilityDAL.BuildSQLLog(item.ActivityLog, sqlTransaction);
					empty = "update tbldefproductassembly set product_item_id_part = " + Conversions.ToString(item.Product.ProductID) + ",   quantity=" + Conversions.ToString(item.Quantity) + "   where product_item_id_assembly  = " + Conversions.ToString(item.ProductIDAssembly) + " and product_item_id_part =" + Conversions.ToString(item.Product.ProductID) + " and candela_client_id =" + Conversions.ToString(global::Utility.Utility.gintWebStoreID);
					item.ActivityLog.SQLType = "UPDATE";
					item.ActivityLog.TableName = "tblDefProductAssembly";
					item.ActivityLog.SQL = empty;
					item.ActivityLog.ShopID = -1;
					item.ActivityLog.UserID = global::Utility.Utility.gobjUserID;
					UtilityDAL.BuildSQLLogForWebstore(item.ActivityLog, sqlTransaction);
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(item.RowState, "Delete", TextCompare: true) == 0)
				{
					empty = "Delete from  tblDefProductAssembly Where Product_Item_ID_Part =" + Conversions.ToString(item.Product.ProductID) + " and Product_Item_ID_Assembly=" + Conversions.ToString(item.ProductIDAssembly);
					SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null);
					item.ActivityLog.SQLType = "DELETE";
					item.ActivityLog.TableName = "tblDefProductAssembly";
					item.ActivityLog.SQL = empty;
					item.ActivityLog.ShopID = -1;
					item.ActivityLog.UserID = global::Utility.Utility.gobjUserID;
					UtilityDAL.BuildSQLLog(item.ActivityLog, sqlTransaction);
					empty = "delete from  tbldefproductassembly where product_item_id_part =" + Conversions.ToString(item.Product.ProductID) + " and product_item_id_assembly=" + Conversions.ToString(item.ProductIDAssembly);
					item.ActivityLog.SQLType = "DELETE";
					item.ActivityLog.TableName = "tblDefProductAssembly";
					item.ActivityLog.SQL = empty;
					item.ActivityLog.ShopID = -1;
					item.ActivityLog.UserID = global::Utility.Utility.gobjUserID;
					UtilityDAL.BuildSQLLogForWebstore(item.ActivityLog, sqlTransaction);
				}
				else
				{
					empty = "Update tblDefProductAssembly Set AssemblyConsumptionLevel = " + Conversions.ToString(item.AssemblyConsumptionLevel) + "  Where  Product_Item_ID_Assembly=" + Conversions.ToString(item.ProductIDAssembly);
					SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null);
					item.ActivityLog.SQLType = "UPDATE";
					item.ActivityLog.TableName = "tblDefProductAssembly";
					item.ActivityLog.SQL = empty;
					item.ActivityLog.ShopID = -1;
					item.ActivityLog.UserID = global::Utility.Utility.gobjUserID;
					UtilityDAL.BuildSQLLog(item.ActivityLog, sqlTransaction);
				}
			}
			DataTable dataTable = Make_DataTable_FromList(objProductAssembly);
			if (dataTable.Rows.Count > 0)
			{
				UpdateCostOfAssembly(objProductAssembly[0].ProductIDAssembly, sqlTransaction);
				new GRNDAL().AutoUpdate_AssemblyCost(objProductAssembly[0].ProductIDAssembly, sqlTransaction);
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
	}

	public bool SavePromotion(ProductPromotion objPromotion, DataTable dt)
	{
		string empty = string.Empty;
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			long RecrodAffected;
			if (dt != null)
			{
				DataTable dataTable = new DataTable();
				DataTable dataTable2 = new DataTable();
				dataTable = dt.GetChanges(DataRowState.Added);
				dataTable2 = dt.GetChanges(DataRowState.Deleted);
				if (dataTable2 != null)
				{
					foreach (DataRow row in dataTable2.Rows)
					{
						if (row.RowState == DataRowState.Deleted)
						{
							int num = Conversions.ToInteger(row[0, DataRowVersion.Original]);
							empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat("Delete from  tblPromotionProducts Where ProductItemId =" + Conversions.ToString(objPromotion.productItemID), " and PromotedProductItemId ="), row["ProductItemId", DataRowVersion.Original]));
							string commandText = empty;
							RecrodAffected = 0L;
							SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
							objPromotion.ActivityLog.SQLType = "DELETE";
							objPromotion.ActivityLog.TableName = "tblPromotionProducts";
							objPromotion.ActivityLog.SQL = empty;
							objPromotion.ActivityLog.ShopID = -1;
							UtilityDAL.BuildSQLLog(objPromotion.ActivityLog, sqlTransaction);
						}
					}
				}
				if (dataTable != null)
				{
					foreach (DataRow row2 in dataTable.Rows)
					{
						if (row2.RowState == DataRowState.Added)
						{
							empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("INSERT INTO tblPromotionProducts (ProductItemId, Fromdate, ToDate, PromotionMessage,PromotedProductItemId)  VALUES(" + Conversions.ToString(objPromotion.productItemID), ", "), " '"), objPromotion.startDate.ToString("yyyy-MM-dd")), "' , "), " '"), objPromotion.EndDate.ToString("yyyy-MM-dd")), "' , "), "N'"), objPromotion.PromotionMessage.Replace("'", "''")), "', "), row2["ProductItemId"]), ") Select  Ident_Current('tblPromotionProducts')"));
							int num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null));
							empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("INSERT INTO tblPromotionProducts (PromotionId,ProductItemId, Fromdate, ToDate, PromotionMessage,PromotedProductItemId)  VALUES(" + Conversions.ToString(num2), ","), Conversions.ToString(objPromotion.productItemID)), ", "), " '"), objPromotion.startDate.ToString("yyyy-MM-dd")), "' , "), " '"), objPromotion.EndDate.ToString("yyyy-MM-dd")), "' , "), "N'"), objPromotion.PromotionMessage.Replace("'", "''")), "', "), row2["ProductItemId"]), ")"));
							objPromotion.ActivityLog.SQLType = "INSERT";
							objPromotion.ActivityLog.TableName = "tblPromotionProducts";
							objPromotion.ActivityLog.SQL = empty;
							objPromotion.ActivityLog.ShopID = -1;
							UtilityDAL.BuildSQLLog(objPromotion.ActivityLog, sqlTransaction);
						}
					}
				}
			}
			empty = "update tblPromotionProducts set  Fromdate = '" + objPromotion.startDate.ToString("yyyy-MM-dd") + "', ToDate = '" + objPromotion.EndDate.ToString("yyyy-MM-dd") + "', PromotionMessage =N'" + objPromotion.PromotionMessage.Replace("'", "''") + "' where ProductItemId = " + Conversions.ToString(objPromotion.productItemID) + "  ";
			string commandText2 = empty;
			RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected);
			objPromotion.ActivityLog.SQLType = "update";
			objPromotion.ActivityLog.TableName = "tblPromotionProducts";
			objPromotion.ActivityLog.SQL = empty;
			objPromotion.ActivityLog.ShopID = 0;
			UtilityDAL.BuildSQLLog(objPromotion.ActivityLog, sqlTransaction);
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
	}

	private void UpdateCostOfAssembly(int Assembly_Product_Id, SqlTransaction trans)
	{
		checked
		{
			try
			{
				string text = "";
				DataTable dataTable = new DataTable();
				DALReports dALReports = new DALReports();
				text = "Select PA.Product_Item_ID_Part, PA.Quantity, PItem.Avg_Cost_Price from tblDefProductAssembly PA  Inner join tblProductItem PItem on PA.Product_Item_ID_Part = PItem.Product_Item_ID  where PA.Product_Item_ID_Assembly = " + Conversions.ToString(Assembly_Product_Id) + " ";
				dataTable = dALReports.GetDataTable(text, trans);
				int num = dataTable.Rows.Count - 1;
				int num2 = 0;
				double num5 = default(double);
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					num5 += Conversions.ToDouble(dataTable.Rows[num2]["Avg_Cost_Price"].ToString()) * Conversions.ToDouble(dataTable.Rows[num2]["Quantity"].ToString());
					num2++;
				}
				text = "";
				text = "Update tblProductItem Set Avg_Cost_Price = " + Conversions.ToString(num5) + " Where Product_Item_ID = " + Conversions.ToString(Assembly_Product_Id) + "";
				string commandText = text;
				long RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected);
				ActivityLog activityLog = new ActivityLog();
				activityLog.SQLType = "Update";
				activityLog.TableName = "tblProductItem";
				activityLog.SQL = text;
				activityLog.UserID = global::Utility.Utility.gobjUserID;
				UtilityDAL.BuildSQLLog(activityLog, trans);
				text = "update tblproductitem set avg_cost_price = " + Conversions.ToString(num5) + " where product_item_id = " + Conversions.ToString(Assembly_Product_Id) + " and  candela_client_id = " + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + "";
				activityLog.SQLType = "Update";
				activityLog.TableName = "tblProductItem";
				activityLog.SQL = text;
				activityLog.UserID = global::Utility.Utility.gobjUserID;
				UtilityDAL.BuildSQLLogForWebstore(activityLog, trans);
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
		}
	}

	private DataTable Make_DataTable_FromList(List<ProductAssembly> lst)
	{
		DataTable dataTable = new DataTable();
		DataColumn column = new DataColumn("Product_Item_ID", typeof(int));
		dataTable.Columns.Add(column);
		int num = 0;
		foreach (ProductAssembly item in lst)
		{
			DataRow dataRow = dataTable.NewRow();
			if (item.Product.ProductID != 0)
			{
				dataRow[0] = item.Product.ProductID;
				dataTable.Rows.Add(dataRow);
			}
		}
		return dataTable;
	}

	public bool DeleteAssembly(ProductAssembly objProductAssembly)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "DELETE FROM tblDefProductAssembly  WHERE Product_Item_ID_Assembly=" + Conversions.ToString(objProductAssembly.ProductIDAssembly);
			string commandText = text;
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected));
			objProductAssembly.ActivityLog = new ActivityLog();
			objProductAssembly.ActivityLog.SQLType = "DELETE";
			objProductAssembly.ActivityLog.TableName = "tblDefProductAssembly";
			objProductAssembly.ActivityLog.SQL = text;
			objProductAssembly.ActivityLog.ShopID = -1;
			objProductAssembly.ActivityLog.UserID = global::Utility.Utility.gobjUserID;
			UtilityDAL.BuildSQLLog(objProductAssembly.ActivityLog, sqlTransaction);
			text = "delete from tbldefproductassembly  where product_item_id_assembly =  " + Conversions.ToString(objProductAssembly.ProductIDAssembly) + " and  candela_client_id=" + Conversions.ToString(global::Utility.Utility.gintWebStoreID);
			objProductAssembly.ActivityLog = new ActivityLog();
			objProductAssembly.ActivityLog.SQLType = "DELETE";
			objProductAssembly.ActivityLog.TableName = "tblDefProductAssembly";
			objProductAssembly.ActivityLog.SQL = text;
			objProductAssembly.ActivityLog.ShopID = -1;
			objProductAssembly.ActivityLog.UserID = global::Utility.Utility.gobjUserID;
			UtilityDAL.BuildSQLLogForWebstore(objProductAssembly.ActivityLog, sqlTransaction);
			objProductAssembly.ActivityLog.FormAction = "Delete";
			UtilityDAL.BuildActivityLog(objProductAssembly.ActivityLog, sqlTransaction);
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

	public bool UpdateAllPrices(ProductPrice objProductPrice)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			foreach (ProductItem productItem in objProductPrice.ProductItems)
			{
				string text = "UPDATE tblDefProductPrice SET  Product_Price = " + productItem.CustomerSKUCode + ", syncdate=getdate() WHERE end_date IS NULL  AND product_item_id = " + Conversions.ToString(productItem.ProductItemID);
				string commandText = text;
				long RecrodAffected = 0L;
				Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected));
				objProductPrice.ActivityLog.SQLType = "UPDATE";
				objProductPrice.ActivityLog.TableName = "TblDefProductPrice";
				objProductPrice.ActivityLog.SQL = text;
				objProductPrice.ActivityLog.Source = "Utility from Prd def";
				objProductPrice.ActivityLog.RefType = "Product Item ID";
				objProductPrice.ActivityLog.LogRef = Conversions.ToString(productItem.ProductItemID);
				objProductPrice.ActivityLog.ShopID = -1;
				UtilityDAL.BuildSQLLog(objProductPrice.ActivityLog, sqlTransaction);
				text = "UPDATE tblProductItem SET  avg_cost_price = " + Conversions.ToString(productItem.AvgCostPrice) + "  ,wholesaleprice = " + productItem.CustomerSKUCode2 + " WHERE   product_item_id = " + Conversions.ToString(productItem.ProductItemID);
				string commandText2 = text;
				RecrodAffected = 0L;
				Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected));
				objProductPrice.ActivityLog.SQLType = "UPDATE";
				objProductPrice.ActivityLog.TableName = "tblProductItem";
				objProductPrice.ActivityLog.Source = "Utility from Prd def";
				objProductPrice.ActivityLog.RefType = "Product Item ID";
				objProductPrice.ActivityLog.LogRef = Conversions.ToString(productItem.ProductItemID);
				objProductPrice.ActivityLog.SQL = text;
				objProductPrice.ActivityLog.ShopID = -1;
				UtilityDAL.BuildSQLLog(objProductPrice.ActivityLog, sqlTransaction);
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
	}

	public bool ModifyPrice(ProductPrice objProductPrice)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		int num = 0;
		try
		{
			object result = default(object);
			foreach (ProductItem productItem in objProductPrice.ProductItems)
			{
				string commandText = "SELECT product_item_id FROM tblProductItem  WHERE size_id = " + Conversions.ToString(productItem.SizeID) + " AND combinition_id = " + Conversions.ToString(productItem.CombinitionID) + " AND product_id = " + Conversions.ToString(objProductPrice.ProductID);
				productItem.ProductItemID = checked((int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null)))));
				commandText = " SELECT product_Price_Id FROM tblDefProductPrice  WHERE product_item_id =  " + Conversions.ToString(productItem.ProductItemID) + " AND end_date IS NULL";
				object objectValue = RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null));
				if (objectValue != null)
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objProductPrice.Action, "Save", TextCompare: true) == 0)
					{
						num = Conversions.ToInteger(objectValue);
						commandText = "UPDATE tblDefProductPrice SET  end_date = CONVERT(DATETIME, '" + Strings.Format(objProductPrice.StartDate.AddDays(-1.0), "dd-MMM-yyyy hh:m tt") + "', 108),syncdate=getdate() WHERE end_date IS NULL  AND product_item_id = " + Conversions.ToString(productItem.ProductItemID);
						string commandText2 = commandText;
						long RecrodAffected = 0L;
						Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected));
						objProductPrice.ActivityLog.SQLType = "UPDATE";
						objProductPrice.ActivityLog.TableName = "TblDefProductPrice";
						objProductPrice.ActivityLog.SQL = commandText;
						objProductPrice.ActivityLog.ShopID = -1;
						UtilityDAL.BuildSQLLog(objProductPrice.ActivityLog, sqlTransaction);
						commandText = "update tbldefproductprice set  end_date = '" + Strings.Format(objProductPrice.StartDate.AddDays(-1.0), "yyyy-MM-dd HH:mm:ss") + "' where product_item_id  = " + Conversions.ToString(productItem.ProductItemID) + " and end_date is null  and candela_client_id = " + Conversions.ToString(global::Utility.Utility.gintWebStoreID);
						objProductPrice.ActivityLog.SQLType = "UPDATE";
						objProductPrice.ActivityLog.TableName = "TblDefProductPrice";
						objProductPrice.ActivityLog.SQL = commandText;
						objProductPrice.ActivityLog.ShopID = -1;
						UtilityDAL.BuildSQLLogForWebstore(objProductPrice.ActivityLog, sqlTransaction);
						commandText = "INSERT INTO tblDefProductPrice (Product_item_ID, Product_Price, Start_Date, readonly,SyncDate,RRP)  VALUES(" + Conversions.ToString(productItem.ProductItemID) + ", " + Conversions.ToString(objProductPrice.Price) + ", CONVERT(DATETIME, '" + Strings.Format(objProductPrice.StartDate, "dd-MMM-yyyy hh:m tt") + "', 108), '" + objProductPrice.IsReadonly + "',getdate()," + Conversions.ToString(objProductPrice.RRP) + ") SELECT Ident_Current('tblDefProductPrice')";
						num = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null)));
						commandText = "INSERT INTO tblDefProductPrice (product_price_id,Product_item_ID, Product_Price, Start_Date, readonly,SyncDate,RRP)  VALUES(" + Conversions.ToString(num) + "," + Conversions.ToString(productItem.ProductItemID) + ", " + Conversions.ToString(objProductPrice.Price) + ", CONVERT(DATETIME, '" + Strings.Format(objProductPrice.StartDate, "dd-MMM-yyyy hh:m tt") + "', 108), '" + objProductPrice.IsReadonly + "',getdate()," + Conversions.ToString(objProductPrice.RRP) + ") ";
						objProductPrice.ActivityLog.SQLType = "INSERT";
						objProductPrice.ActivityLog.TableName = "TblDefProductPrice";
						objProductPrice.ActivityLog.SQL = commandText;
						objProductPrice.ActivityLog.ShopID = -1;
						UtilityDAL.BuildSQLLog(objProductPrice.ActivityLog, sqlTransaction);
						commandText = "insert into tbldefproductprice (product_price_id,product_item_id, product_price, start_date, end_date, readonly,candela_client_id)  values(" + Conversions.ToString(num) + "," + Conversions.ToString(productItem.ProductItemID) + ", " + Conversions.ToString(objProductPrice.Price) + ", '" + Strings.Format(objProductPrice.StartDate, "yyyy-MM-dd HH:mm:ss") + "', null, '" + objProductPrice.IsReadonly + "'," + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + ") ";
						objProductPrice.ActivityLog.SQLType = "INSERT";
						objProductPrice.ActivityLog.TableName = "TblDefProductPrice";
						objProductPrice.ActivityLog.SQL = commandText;
						objProductPrice.ActivityLog.ShopID = -1;
						UtilityDAL.BuildSQLLogForWebstore(objProductPrice.ActivityLog, sqlTransaction);
						commandText = "INSERT INTO tblConflictPrevention (product_price_id) VALUES (" + Conversions.ToString(num) + ")";
						Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null)));
						objProductPrice.ActivityLog.FormAction = "Save";
						objProductPrice.ActivityLog.LogRef = objProductPrice.ProductPriceID + "," + objProductPrice.ProductCode.ToString();
						objProductPrice.ActivityLog.RefType = "Product Price ID, Product Code";
						UtilityDAL.BuildActivityLog(objProductPrice.ActivityLog, sqlTransaction);
					}
					else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objProductPrice.Action, "Update", TextCompare: true) == 0)
					{
						num = Conversions.ToInteger(objectValue);
						commandText = "UPDATE tblDefProductPrice SET  end_date = CONVERT(DATETIME, '" + Strings.Format(objProductPrice.StartDate.AddDays(-1.0), "dd-MMM-yyyy hh:mm tt") + "', 108),syncdate=getdate() WHERE product_price_id = (SELECT MAX(product_price_id) FROM tblDefProductPrice  WHERE product_item_id = " + Conversions.ToString(productItem.ProductItemID) + " AND end_date IS NOT NULL) ";
						string commandText3 = commandText;
						long RecrodAffected = 0L;
						Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText3, null, ref RecrodAffected));
						objProductPrice.ActivityLog.SQLType = "UPDATE";
						objProductPrice.ActivityLog.TableName = "tblDefProductPrice";
						objProductPrice.ActivityLog.SQL = commandText;
						objProductPrice.ActivityLog.ShopID = -1;
						UtilityDAL.BuildSQLLog(objProductPrice.ActivityLog, sqlTransaction);
						commandText = "update tbldefproductprice set end_date = '" + Strings.Format(objProductPrice.StartDate.AddDays(-1.0), "yyyy-mm-dd hh:mm:ss") + "' where candela_client_id = " + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + " and product_price_id  = (select * from (select max(product_price_id) from tbldefproductprice  where  product_item_id = " + Conversions.ToString(productItem.ProductItemID) + " and end_date is not null and candela_client_id = " + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + ") as newtbl) ";
						objProductPrice.ActivityLog.SQLType = "UPDATE";
						objProductPrice.ActivityLog.TableName = "tblDefProductPrice";
						objProductPrice.ActivityLog.SQL = commandText;
						objProductPrice.ActivityLog.ShopID = -1;
						UtilityDAL.BuildSQLLogForWebstore(objProductPrice.ActivityLog, sqlTransaction);
						commandText = "UPDATE tblDefProductPrice SET  product_price = " + Conversions.ToString(objProductPrice.Price) + ",syncdate=getdate(),  start_date = '" + Strings.Format(objProductPrice.StartDate, "yyyy-MM-dd") + "' ,RRP=" + Conversions.ToString(objProductPrice.RRP) + "  WHERE product_price_id = " + Conversions.ToString(num) + " AND end_date IS NULL";
						string commandText4 = commandText;
						RecrodAffected = 0L;
						Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText4, null, ref RecrodAffected));
						objProductPrice.ActivityLog.SQLType = "UPDATE";
						objProductPrice.ActivityLog.TableName = "TblDefProductPrice";
						objProductPrice.ActivityLog.SQL = commandText;
						objProductPrice.ActivityLog.ShopID = -1;
						UtilityDAL.BuildSQLLog(objProductPrice.ActivityLog, sqlTransaction);
						commandText = "update tbldefproductprice set  product_price = " + Conversions.ToString(objProductPrice.Price) + ",  start_date = '" + Strings.Format(objProductPrice.StartDate, "yyyy-MM-dd HH:mm:ss") + "' where product_price_id = " + Conversions.ToString(num) + " and end_date is null and candela_client_id = " + Conversions.ToString(global::Utility.Utility.gintWebStoreID);
						objProductPrice.ActivityLog.SQLType = "UPDATE";
						objProductPrice.ActivityLog.TableName = "TblDefProductPrice";
						objProductPrice.ActivityLog.SQL = commandText;
						objProductPrice.ActivityLog.ShopID = -1;
						UtilityDAL.BuildSQLLogForWebstore(objProductPrice.ActivityLog, sqlTransaction);
						objProductPrice.ActivityLog.FormAction = "Update";
						objProductPrice.ActivityLog.LogRef = objProductPrice.ProductPriceID + "," + objProductPrice.ProductCode.ToString();
						objProductPrice.ActivityLog.RefType = "Product Price ID, Product Code";
						UtilityDAL.BuildActivityLog(objProductPrice.ActivityLog, sqlTransaction);
						string left = Strings.Right(global::Utility.Utility.GetSystemConfigurationValue("OnlineRegistrationKey"), 5);
						string systemConfigurationValue = global::Utility.Utility.GetSystemConfigurationValue("HMSIntegration");
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, systemConfigurationValue, TextCompare: true) != 0)
						{
							continue;
						}
						string systemConfigurationValue2 = global::Utility.Utility.GetSystemConfigurationValue("HMSBearerToken");
						string productCode = objProductPrice.ProductCode;
						decimal num2 = new decimal(objProductPrice.Price);
						HttpClient httpClient = new HttpClient();
						ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
						try
						{
							HttpRequestMessage httpRequestMessage = new HttpRequestMessage(HttpMethod.Post, "https://apis.sihs.org.pk/api/FZDAPI/UpdateProduct?ProductCode='" + productCode + "'&NewPrice=" + Conversions.ToString(num2) + "");
							httpRequestMessage.Headers.Authorization = new AuthenticationHeaderValue("Bearer", systemConfigurationValue2);
							result = httpClient.SendAsync(httpRequestMessage).GetAwaiter().GetResult();
							NewLateBinding.LateCall(result, null, "EnsureSuccessStatusCode", new object[0], null, null, null, IgnoreReturn: true);
						}
						catch (Exception ex)
						{
							ProjectData.SetProjectError(ex);
							Exception ex2 = ex;
							SqlConnection sqlConnection2 = new SqlConnection(SQLHelper.CON_STR);
							sqlConnection2.Open();
							SqlTransaction sqlTransaction2 = sqlConnection.BeginTransaction();
							string empty = string.Empty;
							try
							{
								empty = "insert into tblIntegrationErrorLog (TableName,TableId,ShopId,Message,CandelaMessage,RequestData,RequestTime,ResponseTime,IsFixed,TimeStamp,LastTimeSynced) values('" + productCode + "'," + Conversions.ToString(objProductPrice.ProductID) + "," + Conversions.ToString(global::Utility.Utility.gobjUserShopID) + ",'" + ((HttpResponseMessage)result).ReasonPhrase + "','Error in Syncing Product','" + productCode + "','" + Conversions.ToString(DateTime.Now) + "','" + Conversions.ToString(DateTime.Now) + "',0,'" + Conversions.ToString(DateTime.Now) + "','" + Conversions.ToString(DateTime.Now) + "')";
								string commandText5 = empty;
								RecrodAffected = 0L;
								SQLHelper.ExecuteNonQuery(sqlTransaction2, CommandType.Text, commandText5, null, ref RecrodAffected);
								sqlTransaction2.Commit();
							}
							catch (Exception ex3)
							{
								ProjectData.SetProjectError(ex3);
								Exception ex4 = ex3;
								sqlTransaction2.Rollback();
								ProjectData.ClearProjectError();
							}
							finally
							{
								sqlConnection2.Close();
							}
							ProjectData.ClearProjectError();
						}
					}
					else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objProductPrice.Action, "Delete", TextCompare: true) == 0)
					{
						commandText = "Delete from tblDefProductInvLevelNBlock where product_item_id in (" + Conversions.ToString(productItem.ProductItemID) + ")";
						SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null);
						objProductPrice.ActivityLog.SQLType = "DELETE";
						objProductPrice.ActivityLog.TableName = "tblDefProductInvLevelNBlock";
						objProductPrice.ActivityLog.SQL = commandText;
						UtilityDAL.BuildSQLLog(objProductPrice.ActivityLog, sqlTransaction);
						commandText = "Delete from tblProductsBlocked where product_item_id in (" + Conversions.ToString(productItem.ProductItemID) + ")";
						SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null);
						objProductPrice.ActivityLog.SQLType = "DELETE";
						objProductPrice.ActivityLog.TableName = "tblProductsBlocked";
						objProductPrice.ActivityLog.SQL = commandText;
						objProductPrice.ActivityLog.ShopID = -1;
						UtilityDAL.BuildSQLLog(objProductPrice.ActivityLog, sqlTransaction);
						commandText = "DELETE FROM tblConflictPrevention WHERE (product_price_id IN (SELECT product_price_id From tblDefProductPrice WHERE (product_item_id IN (" + Conversions.ToString(productItem.ProductItemID) + "))))";
						string commandText6 = commandText;
						long RecrodAffected = 0L;
						SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText6, null, ref RecrodAffected);
						commandText = "delete from tblDefProductPrice  where product_item_id = " + Conversions.ToString(productItem.ProductItemID) + "  AND end_date is NULL";
						string commandText7 = commandText;
						RecrodAffected = 0L;
						SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText7, null, ref RecrodAffected);
						objProductPrice.ActivityLog.SQLType = "DELETE";
						objProductPrice.ActivityLog.TableName = "tblDefProductPrice";
						objProductPrice.ActivityLog.SQL = commandText;
						objProductPrice.ActivityLog.ShopID = -1;
						UtilityDAL.BuildSQLLog(objProductPrice.ActivityLog, sqlTransaction);
						commandText = "delete from tbldefproductprice  where product_item_id = " + Conversions.ToString(productItem.ProductItemID) + "  and end_date is null and candela_client_id = " + Conversions.ToString(global::Utility.Utility.gintWebStoreID);
						objProductPrice.ActivityLog.SQLType = "DELETE";
						objProductPrice.ActivityLog.TableName = "tblDefProductPrice";
						objProductPrice.ActivityLog.SQL = commandText;
						objProductPrice.ActivityLog.ShopID = -1;
						UtilityDAL.BuildSQLLogForWebstore(objProductPrice.ActivityLog, sqlTransaction);
						commandText = "UPDATE tblDefProductPrice SET  end_date = NULL,syncdate=getdate()  WHERE product_price_id = (SELECT MAX(product_price_id) FROM tblDefProductPrice  WHERE product_item_id = " + Conversions.ToString(objProductPrice.ProductItemID) + " )";
						string commandText8 = commandText;
						RecrodAffected = 0L;
						SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText8, null, ref RecrodAffected);
						objProductPrice.ActivityLog.SQLType = "Update";
						objProductPrice.ActivityLog.TableName = "tblDefProductPrice";
						objProductPrice.ActivityLog.SQL = commandText;
						objProductPrice.ActivityLog.ShopID = -1;
						UtilityDAL.BuildSQLLog(objProductPrice.ActivityLog, sqlTransaction);
						commandText = "update tbldefproductprice set end_date = null  Where product_price_id  = (SELECT * FROM (select max(product_price_id) from tbldefproductprice  Where  product_item_id = " + Conversions.ToString(productItem.ProductItemID) + " and candela_client_id = " + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + ") as newTbl) and candela_client_id = " + Conversions.ToString(global::Utility.Utility.gintWebStoreID);
						objProductPrice.ActivityLog.SQLType = "Update";
						objProductPrice.ActivityLog.TableName = "tblDefProductPrice";
						objProductPrice.ActivityLog.SQL = commandText;
						objProductPrice.ActivityLog.ShopID = -1;
						UtilityDAL.BuildSQLLogForWebstore(objProductPrice.ActivityLog, sqlTransaction);
						objProductPrice.ActivityLog.FormAction = "Delete";
						objProductPrice.ActivityLog.LogRef = objProductPrice.ProductPriceID + "," + objProductPrice.ProductCode.ToString();
						objProductPrice.ActivityLog.RefType = "Product Price ID, Product Code";
						UtilityDAL.BuildActivityLog(objProductPrice.ActivityLog, sqlTransaction);
					}
				}
				else if (productItem.ProductItemID > 0)
				{
					commandText = "INSERT INTO tblDefProductPrice (Product_item_ID, Product_Price, Start_Date, readonly,SyncDate,RRP)  VALUES(" + Conversions.ToString(productItem.ProductItemID) + ", " + Conversions.ToString(objProductPrice.Price) + ", CONVERT(DATETIME, '" + Strings.Format(objProductPrice.StartDate, "dd-MMM-yyyy hh:m tt") + "', 108), '" + objProductPrice.IsReadonly + "',getdate()," + Conversions.ToString(objProductPrice.RRP) + ") SELECT Ident_Current('tblDefProductPrice')";
					num = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null)));
					commandText = "INSERT INTO tblDefProductPrice (Product_Price_id,Product_item_ID, Product_Price, Start_Date, readonly,SyncDate,RRP)  VALUES(" + Conversions.ToString(num) + "," + Conversions.ToString(productItem.ProductItemID) + ", " + Conversions.ToString(objProductPrice.Price) + ", CONVERT(DATETIME, '" + Strings.Format(objProductPrice.StartDate, "dd-MMM-yyyy hh:m tt") + "', 108), '" + objProductPrice.IsReadonly + "',getdate()," + Conversions.ToString(objProductPrice.RRP) + ")";
					objProductPrice.ActivityLog.SQLType = "INSERT";
					objProductPrice.ActivityLog.TableName = "TblDefProductPrice";
					objProductPrice.ActivityLog.SQL = commandText;
					objProductPrice.ActivityLog.ShopID = -1;
					UtilityDAL.BuildSQLLog(objProductPrice.ActivityLog, sqlTransaction);
					commandText = "insert into tbldefproductprice (product_price_id,product_item_id, product_price, start_date, end_date, readonly,candela_client_id)  values(" + Conversions.ToString(num) + "," + Conversions.ToString(productItem.ProductItemID) + ", " + Conversions.ToString(objProductPrice.Price) + ", '" + Strings.Format(objProductPrice.StartDate, "yyyy-MM-dd HH:mm:ss") + "', null, '" + objProductPrice.IsReadonly + "'," + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + ")";
					objProductPrice.ActivityLog.SQLType = "INSERT";
					objProductPrice.ActivityLog.TableName = "TblDefProductPrice";
					objProductPrice.ActivityLog.SQL = commandText;
					objProductPrice.ActivityLog.ShopID = -1;
					UtilityDAL.BuildSQLLogForWebstore(objProductPrice.ActivityLog, sqlTransaction);
					commandText = "INSERT INTO tblConflictPrevention (product_price_id) VALUES (" + Conversions.ToString(num) + ") ";
					Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null)));
					objProductPrice.ActivityLog.FormAction = "Save";
				}
			}
			sqlTransaction.Commit();
			return true;
		}
		catch (Exception ex5)
		{
			ProjectData.SetProjectError(ex5);
			Exception ex6 = ex5;
			sqlTransaction.Rollback();
			throw ex6;
		}
	}

	public string GetNextProductNo(string strTemplateCode)
	{
		checked
		{
			try
			{
				string commandText = "SELECT IsAssortmentEnabled FROM tblDefLineItems LEFT OUTER JOIN tblDefTemplate ON tblDefLineItems.line_item_id = tblDefTemplate.line_item_id  WHERE tblDefTemplate.field_code = '" + strTemplateCode + "'";
				bool flag = Conversions.ToBoolean(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null));
				string text;
				if (Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("variable_length_code")))
				{
					commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat("SELECT (isNull(Max(RIGHT(product_code, len(product_code)- len(field_code))), 0) +1) NextNo FROM tblDefProducts    INNER JOIN tbldefTemplate ON    tbldefTemplate.field_code = LEFT(product_code, LEN(field_code))    and field_code = '" + strTemplateCode, "' "), " WHERE len(product_code) = "), Interaction.IIf(!flag, global::Utility.Utility.GetSystemConfigurationValue("variable_product_code_length"), global::Utility.Utility.GetSystemConfigurationValue("product_code_length"))), ""), "   and ISNUMERIC(RIGHT(product_code, LEN(product_code)- LEN(field_code))) = 1"));
					text = Conversions.ToString(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null));
				}
				else
				{
					commandText = "SELECT (isNull(Max(RIGHT(product_code, len(product_code)- len(field_code))), 0) +1) NextNo FROM tblDefProducts    INNER JOIN tbldefTemplate ON    tbldefTemplate.field_code = LEFT(product_code, LEN(field_code))    and field_code = '" + strTemplateCode + "'  WHERE len(product_code) = " + global::Utility.Utility.GetSystemConfigurationValue("product_code_length") + "   and ISNUMERIC(RIGHT(product_code, LEN(product_code)- LEN(field_code))) = 1";
					text = Conversions.ToString(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null));
				}
				int num;
				string text2;
				if (flag)
				{
					num = Conversions.ToInteger(global::Utility.Utility.GetSystemConfigurationValue("product_code_length"));
					if (num - (strTemplateCode.Length + text.Length) < 0)
					{
						throw new Exception("Template Range Expired");
					}
					text2 = new string('0', num - (strTemplateCode.Length + text.Length));
					return strTemplateCode + text2 + text;
				}
				if (Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("variable_length_code")))
				{
					num = Conversions.ToInteger(global::Utility.Utility.GetSystemConfigurationValue("variable_product_code_length"));
					text2 = "";
					if (num - (strTemplateCode.Length + text.Length) < 0)
					{
						throw new Exception("Template Range Expired");
					}
					text2 = new string('0', num - (strTemplateCode.Length + text.Length));
					return strTemplateCode + text2 + text;
				}
				num = Conversions.ToInteger(global::Utility.Utility.GetSystemConfigurationValue("product_code_length"));
				if (num - (strTemplateCode.Length + text.Length) < 0)
				{
					throw new Exception("Template Range Expired");
				}
				text2 = new string('0', num - (strTemplateCode.Length + text.Length));
				return strTemplateCode + text2 + text;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
		}
	}

	public string GetNextProductNoByLineItemID(int intLineItemID)
	{
		try
		{
			string commandText = "SELECT field_code FROM tblDefTemplate WHERE line_item_id = " + Conversions.ToString(intLineItemID);
			string text = Conversions.ToString(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null));
			commandText = "SELECT (isNull(Max(RIGHT(product_code, len(product_code)- len(field_code))), 0) +1) NextNo FROM tblDefProducts    INNER JOIN tbldefTemplate ON    tbldefTemplate.field_code = LEFT(product_code, LEN(field_code))    and ISNUMERIC(RIGHT(product_code, LEN(product_code)- LEN(field_code))) = 1 AND tbldefTemplate.line_item_id = " + Conversions.ToString(intLineItemID) + " and len(product_code) = " + global::Utility.Utility.GetSystemConfigurationValue("variable_product_code_length") + "";
			string text2 = Conversions.ToString(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null));
			commandText = "SELECT IsAssortmentEnabled FROM tblDefLineItems LEFT OUTER JOIN tblDefTemplate ON tblDefLineItems.line_item_id = tblDefTemplate.line_item_id  WHERE tblDefTemplate.field_code = '" + text + "'";
			int num = (Conversions.ToBoolean(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null)) ? Conversions.ToInteger(global::Utility.Utility.GetSystemConfigurationValue("product_code_length")) : ((!Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("variable_length_code"))) ? Conversions.ToInteger(global::Utility.Utility.GetSystemConfigurationValue("product_code_length")) : Conversions.ToInteger(global::Utility.Utility.GetSystemConfigurationValue("variable_product_code_length"))));
			string text3 = new string('0', checked(num - (text.Length + text2.Length)));
			return text + text3 + text2;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public double GetProductPrice(int intProductId)
	{
		try
		{
			string commandText = "SELECT top 1 product_price FROM tblDefProductPrice WHERE product_item_id in       (SELECT product_item_id FROM tblProductItem        WHERE product_id = " + Conversions.ToString(intProductId) + ") and end_date is Null and isnull(product_price,0) <> 0 ";
			return Conversions.ToDouble(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public DataTable GetProductPrice_Latest(int intProductId)
	{
		try
		{
			string strSql = "SELECT top 1 product_price, start_date, isnull(p.WholeSalePrice,0) as WholeSalePrice FROM tblDefProductPrice pr inner join  tblProductItem p on pr.product_item_id = p.Product_Item_ID        WHERE p.product_id = (" + Conversions.ToString(intProductId) + ") and end_date is Null and isnull(product_price,0) <> 0 ";
			return new DALReports().GetDataTable(strSql);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public DateTime GetPriceStartDate(int intProductId)
	{
		try
		{
			string commandText = "SELECT start_date FROM tblDefProductPrice WHERE product_item_id =       (SELECT product_item_id FROM tblProductItem        WHERE product_id = " + Conversions.ToString(intProductId) + ") AND end_date IS NULL";
			return Conversions.ToDate(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public bool DeleteDefaultValues(int intLineItemId)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		ProductPrice productPrice = new ProductPrice();
		try
		{
			string text = "DELETE FROM tblDefProductsDefaultValues WHERE line_item_id = " + Conversions.ToString(intLineItemId);
			long RecrodAffected = 0L;
			int num = Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected));
			productPrice.ActivityLog.SQLType = "DELETE";
			productPrice.ActivityLog.TableName = "tblDefProductsDefaultValues";
			productPrice.ActivityLog.SQL = text;
			productPrice.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(productPrice.ActivityLog, sqlTransaction);
			sqlTransaction.Commit();
			if (num > 0)
			{
				return true;
			}
			return false;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			sqlTransaction.Rollback();
			throw new Exception("Default values could not be deleted");
		}
	}

	public DataTable GetProductTemplates(string Condition = "")
	{
		try
		{
			string selectCommandText = "SELECT     Template_id AS [Template ID], line_item_id AS [Line Item ID], field_code AS [Template Code], field_name AS [Template Name], sort_order AS [Sort Order]  FROM         TblDefTemplate  ORDER BY [Sort Order], [Template Code]";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable();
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

	public static int GetProductCostingMethod(int product_id)
	{
		try
		{
			string commandText = "SELECT     Cost_type  FROM         tblDefProducts  WHERE     (Product_ID = " + Conversions.ToString(product_id) + ")  ";
			return checked((int)Math.Round(Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("", SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null)))));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public static int GetProductCostingMethod(int product_id, SqlTransaction trans = null)
	{
		try
		{
			string commandText = "SELECT     Cost_type  FROM         tblDefProducts  WHERE     (Product_ID = " + Conversions.ToString(product_id) + ")  ";
			return checked((int)Math.Round(Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("", SQLHelper.ExecuteScaler(trans, CommandType.Text, commandText, null)))));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public static double GetProductCostPercentage(int product_id)
	{
		try
		{
			string commandText = "SELECT     Average_Cost  FROM         tblDefProducts  WHERE     (Product_ID = " + Conversions.ToString(product_id) + ")  ";
			return Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("", SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null)));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public double CalculatePrice(SqlTransaction trans, double dblProfitMargin, int intProductItemId)
	{
		try
		{
			string commandText = "SELECT product_price FROM tblDefProductPrice  WHERE product_item_id = " + Conversions.ToString(intProductItemId) + " AND end_date IS NULL";
			double num = Conversions.ToDouble(SQLHelper.ExecuteScaler(trans, CommandType.Text, commandText, null));
			return num * ((100.0 - dblProfitMargin) / 100.0);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public bool ModifyReOrderLevel(SqlTransaction trans, ProductInventoryLevelAndBlock objReOrderLevel, string strAction)
	{
		try
		{
			string text = "SELECT product_item_id FROM tblProductItem  WHERE product_id = " + Conversions.ToString(Conversions.ToInteger(objReOrderLevel.strProducts)) + " AND size_id = " + Conversions.ToString(Conversions.ToInteger(objReOrderLevel.strSizes)) + " AND combinition_id = " + Conversions.ToString(Conversions.ToInteger(objReOrderLevel.strCombinations));
			int num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, text, null));
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strAction, "Save", TextCompare: true) == 0)
			{
				text = "INSERT INTO tblDefProductInvLevelNBlock(shop_id, min_level, opt_level, max_level, Product_Item_ID)   VALUES(" + Conversions.ToString(objReOrderLevel.ShopID) + ", " + objReOrderLevel.Min + ", " + Conversions.ToString(objReOrderLevel.Opt) + ", " + objReOrderLevel.Max + ", " + Conversions.ToString(num) + ") Select Ident_Current('tblDefProductInvLevelNBlock')";
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strAction, "Update", TextCompare: true) == 0)
			{
				text = "UPDATE tblDefProductInvLevelNBlock  SET min_level = " + objReOrderLevel.Min + ",  opt_level = " + Conversions.ToString(objReOrderLevel.Opt) + ",  max_level = " + objReOrderLevel.Max + " WHERE Product_Item_ID = " + Conversions.ToString(num) + " AND shop_id = " + Conversions.ToString(objReOrderLevel.ShopID);
				string commandText = text;
				long RecrodAffected = 0L;
				Convert.ToInt32(SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected));
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strAction, "Delete", TextCompare: true) == 0)
			{
				text = "DELETE FROM tblDefProductInvLevelNBlock  WHERE Product_Item_ID = " + Conversions.ToString(num) + " AND shop_id = " + Conversions.ToString(objReOrderLevel.ShopID);
				string commandText2 = text;
				long RecrodAffected = 0L;
				Convert.ToInt32(SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText2, null, ref RecrodAffected));
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strAction, "Save", TextCompare: true) == 0)
			{
				objReOrderLevel.ProductInventoryId = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(trans, CommandType.Text, text, null)));
				text = "INSERT INTO tblDefProductInvLevelNBlock(product_inventory_id,shop_id, min_level, opt_level, max_level, Product_Item_ID)   VALUES(" + Conversions.ToString(objReOrderLevel.ProductInventoryId) + "," + Conversions.ToString(objReOrderLevel.ShopID) + ", " + objReOrderLevel.Min + ", " + Conversions.ToString(objReOrderLevel.Opt) + ", " + objReOrderLevel.Max + ", " + Conversions.ToString(num) + ") ";
				objReOrderLevel.ActivityLog.SQLType = "Insert";
				objReOrderLevel.ActivityLog.TableName = "tblDefProductInvLevelNBlock";
				objReOrderLevel.ActivityLog.SQL = text;
				UtilityDAL.BuildSQLLog(objReOrderLevel.ActivityLog, trans);
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strAction, "Update", TextCompare: true) == 0)
			{
				objReOrderLevel.ActivityLog.SQLType = "Update";
				objReOrderLevel.ActivityLog.TableName = "tblDefProductInvLevelNBlock";
				objReOrderLevel.ActivityLog.SQL = text;
				UtilityDAL.BuildSQLLog(objReOrderLevel.ActivityLog, trans);
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strAction, "Delete", TextCompare: true) == 0)
			{
				objReOrderLevel.ActivityLog.SQLType = "DELETE";
				objReOrderLevel.ActivityLog.TableName = "tblDefProductInvLevelNBlock";
				objReOrderLevel.ActivityLog.SQL = text;
				UtilityDAL.BuildSQLLog(objReOrderLevel.ActivityLog, trans);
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

	public string GetReOrderLevels(int intProductId)
	{
		try
		{
			string selectCommandText = "SELECT min_level, opt_level, max_level FROM tblDefProductInvLevelNBlock  WHERE product_item_id = (SELECT product_item_id FROM tblProductItem  WHERE product_id = " + Conversions.ToString(intProductId) + ")";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable();
			sqlDataAdapter.Fill(dataTable);
			if (dataTable.Rows.Count == 0)
			{
				return "0,0,0";
			}
			return Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(dataTable.Rows[0]["min_level"], ","), dataTable.Rows[0]["opt_level"]), ","), dataTable.Rows[0]["max_level"]));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public int GetProductCodeTemplateCount(int intLineItemId)
	{
		try
		{
			string commandText = "SELECT COUNT(*) FROM TblDefTemplate  WHERE line_item_id = " + Conversions.ToString(intLineItemId);
			return Conversions.ToInteger(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public string GetProductCodeTemplateCode(int intLineItemId)
	{
		try
		{
			string commandText = "SELECT Field_Code FROM TblDefTemplate  WHERE line_item_id = " + Conversions.ToString(intLineItemId);
			return Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("", SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null)));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public double GetAverageCost(int product_id)
	{
		try
		{
			string commandText = "SELECT top 1    isnull(tblProductItem.Avg_Cost_Price,0) FROM tblProductItem   WHERE     (Product_ID = " + Conversions.ToString(product_id) + ") ";
			return Conversions.ToDouble(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public static double GetAverageCostByProductItem(int product_Item_id)
	{
		try
		{
			string commandText = "SELECT top 1    isnull(tblProductItem.Avg_Cost_Price,0) FROM tblProductItem   WHERE     (Product_item_id = " + Conversions.ToString(product_Item_id) + ") ";
			return Conversions.ToDouble(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public bool ValidateAssembly(int ParentId, int ChildId)
	{
		checked
		{
			try
			{
				string empty = string.Empty;
				int num = 0;
				DataTable dataTable = new DataTable();
				empty = "select distinct product_item_id_assembly from tblDefProductAssembly where product_item_id_part = " + Conversions.ToString(ParentId) + " ";
				SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(empty, SQLHelper.CON_STR);
				sqlDataAdapter.Fill(dataTable);
				int count = dataTable.Rows.Count;
				int num2 = count - 1;
				int num3 = 0;
				while (true)
				{
					int num4 = num3;
					int num5 = num2;
					if (num4 <= num5)
					{
						num = Convert.ToInt32(RuntimeHelpers.GetObjectValue(dataTable.Rows[num3][0]));
						if (num == ChildId)
						{
							break;
						}
						ValidateAssembly(num, ChildId);
						num3++;
						continue;
					}
					return isAllowAssembly;
				}
				isAllowAssembly = true;
				if (num3 == 0)
				{
					return isAllowAssembly;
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

	public DataTable GetPromotedProducts(int ProductItemID)
	{
		string strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("SELECT     tblPromotionProducts.PromotedProductItemId ProductItemID,tblPromotionProducts.FromDate,tblPromotionProducts.ToDate,tblPromotionProducts.PromotionMessage,", Interaction.IIf(Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("product_code_only")), "  tblDefProducts.Product_number  AS ProductCode ", " case when tbldeflineitems.isassortmentenabled=1 then tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code else  tblDefProducts.Product_number end AS ProductCode")), ", dbo.tblDefProducts.item_name AS [ProductName], "), "  'Delete' as [Delete] "), " FROM        tblPromotionProducts inner join"), " tblproductItem on tblproductItem.Product_Item_ID = tblPromotionProducts.PromotedProductItemId  INNER JOIN "), " dbo.tblDefProducts ON tbldefproducts.product_id = tblproductItem.Product_ID inner join "), " tbldefsizes on tbldefsizes.size_id = tblproductItem.Size_ID inner join "), " tbldefCombinitions on tbldefcombinitions.combinition_id = tblproductItem.Combinition_id  "), " inner join tbldeflineitems on tbldeflineitems.line_item_id=tbldefproducts.line_item_id "), "     where(tblPromotionProducts.ProductItemId = "), ProductItemID), ")"));
		DataTable dataTable = new DALReports().GetDataTable(strSql);
		try
		{
			return dataTable;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		finally
		{
			dataTable.Dispose();
		}
	}

	public bool AddDatalog(double ProductId, int UserId, SqlTransaction transaction = null)
	{
		Product product = new Product();
		ProductItem productItem = new ProductItem();
		Size size = new Size();
		Combinations combinations = new Combinations();
		SqlConnection sqlConnection;
		SqlTransaction sqlTransaction;
		if (transaction == null)
		{
			sqlConnection = new SqlConnection(SQLHelper.CON_STR);
			sqlConnection.Open();
			sqlTransaction = sqlConnection.BeginTransaction();
		}
		else
		{
			sqlConnection = transaction.Connection;
			sqlTransaction = transaction;
		}
		try
		{
			string strSql = "  select   'if not exists ( select * from tblDefProducts where product_id  =  " + Conversions.ToString(ProductId) + " )   begin  insert into tblDefProducts (Product_ID ,  line_item_id, item_name , sort_order,  Category_ID , Gender,Average_cost,product_life_type,Product_code,Product_number,calendar_season_id,Technical_details,supplier_id,Basic_designed,Value_addition_by_ID,Product_group_id,Acquire_type,Manufacture_type,Purchase_type,Packaging_code_id,Age_groups_id,status,IsDefault,mem_discount_criteria,custom_discount, number_of_pieces, Creation_Date, Product_Thumbnail, Product_Pic,subcategory_id, Cost_Type, IsUserDefine, Other_Code, Pur_Con_Unit, Pur_Con_factor, Tax_At_Retail_Price, Sale_Tax, Barcode_Print,vat,vat_type,FloatingPrice,CurrencyID,SalesTaxCodeID,InternalComments,Allow_Below_Cost,Allow_Price_Change,iswebitem,HSCode )   VALUES( '+  convert(varchar(30) , Product_ID) + ',' +   convert(varchar(30) , Line_Item_Id)  + '     , '+    case when (Item_Name is null ) then   '  NULL '  else + ''''+ Replace(convert(varchar(30) , Item_Name ),'''','''''')+ '''' end + ' , ' + isnull(convert ( varchar (100) , Sort_Order ),'null') + ',' + isnull(convert ( varchar (100) , Category_Id ),'null') + ' ,'+    case when (Gender is null ) then   '  NULL '  else + ''''+ convert(varchar(30) , Gender )+ '''' end + ' , ' + isnull(convert ( varchar (100) , Average_Cost ),'null') + ','+    case when (product_life_type is null ) then   '  NULL '  else + ''''+ convert(varchar(30) , product_life_type )+ '''' end + ',''' + Product_code + ''',''' + Product_number + ''',' + isnull(convert ( varchar (100) , calendar_season_id ),'null') + '  , '+    case when (Technical_details is null ) then   '  NULL '  else + ''''+ Replace(convert(varchar(30) , Technical_details ),'''','''''')+ '''' end + ', ' + isnull(convert ( varchar (100) , supplier_id ),'null') + ','+    case when (Basic_designed is null ) then   '  NULL '  else + ''''+ convert(varchar(30) , Basic_designed )+ '''' end + '     ,' + isnull(convert ( varchar (100) , Value_addition_by_ID ),'null') + ',  ' + isnull(convert ( varchar (100) , Product_group_id ),'null') + ' ,'+    case when (Acquire_type is null ) then   '  NULL '  else + ''''+ convert(varchar(30) , Acquire_type )+ '''' end + '  ,'+    case when (Manufacture_type is null ) then   '  NULL '  else + ''''+ convert(varchar(30) , Manufacture_type )+ '''' end + ','+    case when (Purchase_type is null ) then   '  NULL '  else + ''''+ convert(varchar(30) , Purchase_type )+ '''' end + '   , ' + isnull(convert ( varchar (100) , Packaging_code_id ),'null') + ',' + isnull(convert ( varchar (100) , Age_groups_id ),'null') + ',' + isnull(convert ( varchar (100) , status ),'null') + ',    ' + isnull(convert ( varchar (100) , IsDefault ),'null') + ','+    case when (mem_discount_criteria is null ) then   '  NULL '  else + ''''+ convert(varchar(30) , mem_discount_criteria )+ '''' end + ',' + isnull(convert ( varchar (100) , custom_discount ),'null') + ',    ' + isnull(convert ( varchar (100) , number_of_pieces ),'null') + ','+    case when (Creation_Date is null ) then   '  NULL '  else + ''''+ convert(varchar(30) , Creation_Date,121 )+ '''' end + ', '+    case when (Product_Thumbnail is null ) then   '  NULL '  else + ''''+ convert(varchar(30) , Product_Thumbnail )+ '''' end + ',   '+    case when (Product_Pic is null ) then   '  NULL '  else + ''''+ convert(varchar(30) , Product_Pic )+ '''' end + ', ' + isnull(convert ( varchar (100) , subcategory_id ),'null') + ',     '+    case when (Cost_Type is null ) then   '  NULL '  else + ''''+ convert(varchar(30) , Cost_Type )+ '''' end + ',  '+    case when (IsUserDefine is null ) then   '  NULL '   else  convert(varchar(30) , IsUserDefine )  end + ','+    case when (Other_Code is null ) then   '  NULL '  else + ''''+ convert(varchar(30) , Other_Code )+ '''' end + ',' + isnull(convert ( varchar (100) , Pur_Con_Unit ),'null') + ',   ' + isnull(convert ( varchar (100) , Pur_Con_Factor ),'null') + ','+    case when (Tax_At_Retail_Price is null ) then   '  NULL '   else  convert(varchar(30) , Tax_At_Retail_Price )  end + ',' + isnull(convert ( varchar (100) , Sale_Tax ),'null') + ',  '+    case when (Barcode_Print is null ) then   '  NULL '   else  convert(varchar(30) , Barcode_Print )  end + ',' + isnull(convert ( varchar (100) , vat ),'null') + ','+    case when (vat_type is null ) then   '  NULL '  else + ''''+ convert(varchar(30) , vat_type )+ '''' end + ',   '+    case when (FloatingPrice is null ) then   '  NULL '   else  convert(varchar(30) , FloatingPrice )  end + ',' + isnull(convert ( varchar (100) , CurrencyID ),'null') + ', ' + isnull(convert ( varchar (100) , SalesTaxCodeID ),'null') + ',  '+    case when (InternalComments is null ) then   '  NULL '  else + ''''+ Replace(convert(varchar(30) , InternalComments ),'''','''''')+ '''' end + ', '+    case when (Allow_Below_Cost is null ) then   '  NULL '   else  convert(varchar(30) , Allow_Below_Cost )  end + ','+    case when (Allow_Price_Change is null ) then   '  NULL '   else  convert(varchar(30) , Allow_Price_Change )  end + ',  '+    case when (iswebitem is null ) then   '  NULL '   else  convert(varchar(30) , iswebitem )  end + ' ,'+    case when (HSCode is null ) then   '  NULL '  else + ''''+ convert(varchar(30) , HSCode )+ '''' end + ')  End '  from tblDefProducts where product_id  =  " + Conversions.ToString(ProductId) + "";
			DataTable dataTable = new DALReports().GetDataTable(strSql);
			product.ActivityLog.SQLType = "INSERT";
			product.ActivityLog.TableName = "tblDefProducts";
			product.ActivityLog.SQL = Conversions.ToString(dataTable.Rows[0][0]);
			product.ActivityLog.ShopID = 0;
			product.ActivityLog.UserID = UserId;
			product.ActivityLog.Source = "Product Completion";
			UtilityDAL.BuildSQLLog(product.ActivityLog, sqlTransaction);
			string strSql2 = " Select * FROM tblProductItem where Product_ID = " + Conversions.ToString(ProductId) + " ";
			DALReports dALReports = new DALReports();
			DataTable dataTable2 = new DALReports().GetDataTable(strSql2);
			foreach (DataRow row in dataTable2.Rows)
			{
				string strSql3 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("  select   'if not exists ( select * from tblproductitem where product_item_id  =  ", row["product_item_id"]), " )  "), " begin "), " insert into tblproductitem (Product_Item_ID ,  Product_ID, Size_ID , Avg_Cost_Price , CustomerSKUCode,Combinition_id,CustomerSKUCode2,CustomerSKUCode3,CustomerSKUCode4,CustomerSKUCode5, WholeSalePrice )  "), " VALUES('+  convert(varchar(30) , Product_Item_Id) + ', '+  convert(varchar(30) , Product_ID) + ','+  convert(varchar(30) , size_id) + ' , ' + isnull(convert ( varchar (100) , Avg_Cost_Price ),'null') + ','+    case when (CustomerSKUCode is null ) then   '  NULL '  else + ''''+ convert(varchar(30) , CustomerSKUCode )+ '''' end + ',' + isnull(convert ( varchar (100) , Combinition_id ),'null') + ','+    case when (CustomerSKUCode2 is null ) then   '  NULL '  else + ''''+ convert(varchar(30) , CustomerSKUCode2 )+ '''' end + ','+    case when (CustomerSKUCode3 is null ) then   '  NULL '  else + ''''+ convert(varchar(30) , CustomerSKUCode3 )+ '''' end + ', '+    case when (CustomerSKUCode4 is null ) then   '  NULL '  else + ''''+ convert(varchar(30) , CustomerSKUCode4 )+ '''' end + ', '+    case when (CustomerSKUCode5 is null ) then   '  NULL '  else + ''''+ convert(varchar(30) , CustomerSKUCode5 )+ '''' end + ', ' + isnull(convert ( varchar (100) , WholesalePrice ),'null') + ' ) "), " End ' "), " from tblproductitem where product_item_id  =  "), row["product_item_id"]), ""));
				DataTable dataTable3 = new DALReports().GetDataTable(strSql3);
				productItem.ActivityLog.SQLType = "INSERT";
				productItem.ActivityLog.TableName = "tblproductitem";
				productItem.ActivityLog.SQL = Conversions.ToString(dataTable3.Rows[0][0]);
				productItem.ActivityLog.ShopID = 0;
				productItem.ActivityLog.UserID = UserId;
				productItem.ActivityLog.Source = "Product Completion";
				UtilityDAL.BuildSQLLog(productItem.ActivityLog, sqlTransaction);
				string strSql4 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" Select product_price_id FROM tblDefProductPrice where product_item_id = ", row["product_item_id"]), " "));
				DataTable dataTable4 = new DALReports().GetDataTable(strSql4);
				foreach (DataRow row2 in dataTable4.Rows)
				{
					string strSql5 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("  select   'if not exists ( select * from tblDefProductPrice where product_price_id  =  ", row2["product_price_id"]), "  )  "), " begin "), " insert into tblDefProductPrice (product_price_id ,  product_price,start_date,end_date,readonly , product_item_id,SyncDate )  "), " VALUES('+  convert(varchar(30) , product_price_id) + ',  ' + isnull(convert ( varchar (100) , product_price ),'null') + ', '+    case when (start_date is null ) then   '  NULL '  else + ''''+ convert(varchar(30) , start_date,121 )+ '''' end + ', '+    case when (end_date is null ) then   '  NULL '  else + ''''+ convert(varchar(30) , end_date,121 )+ '''' end + ','+    case when (readonly is null ) then   '  NULL '  else + ''''+ convert(varchar(30) , readonly )+ '''' end + ' ,'+  convert(varchar(30) , product_item_id) + ',getdate() ) "), " End ' "), " from tblDefProductPrice where product_price_id  =  "), row2["product_price_id"]), " "));
					DataTable dataTable5 = new DALReports().GetDataTable(strSql5);
					if (dataTable5 != null && dataTable5.Rows.Count > 0)
					{
						productItem.ActivityLog.SQLType = "INSERT";
						productItem.ActivityLog.TableName = "tblDefProductPrice";
						productItem.ActivityLog.SQL = Conversions.ToString(dataTable5.Rows[0][0]);
						productItem.ActivityLog.ShopID = 0;
						productItem.ActivityLog.UserID = UserId;
						productItem.ActivityLog.Source = "Product Completion";
						UtilityDAL.BuildSQLLog(productItem.ActivityLog, sqlTransaction);
					}
				}
				string strSql6 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("  select   'if not exists ( select * from tblDefSizes where size_id  =  ", row["size_id"]), " )  "), " begin "), " insert into tblDefSizes (size_id , line_item_id, field_name , field_code,  sort_order , comments,readonly  )  "), " VALUES('+  convert(varchar(30) , size_id) + ','+  convert(varchar(30) , line_item_id) + ', '+    case when (field_name is null ) then   '  null '  else + ''''+ replace(convert(varchar(30) , field_name ),'''','''''')+ '''' end + ', '+    case when (field_code is null ) then   '  null '  else + ''''+ replace(convert(varchar(30) , field_code ),'''','''''')+ '''' end + ',' + isnull(convert ( varchar (100) , Sort_Order ),'null') + ', '+    case when (comments is null ) then   '  NULL '  else + ''''+ Replace(convert(varchar(30) , comments ),'''','''''')+ '''' end + ','+    case when (readonly is null ) then   '  NULL '  else + ''''+ convert(varchar(30) , readonly )+ '''' end + ' ) "), " End ' "), " from tblDefSizes where size_id  =  "), row["size_id"]), ""));
				DataTable dataTable6 = new DALReports().GetDataTable(strSql6);
				size.ActivityLog.SQLType = "INSERT";
				size.ActivityLog.TableName = "tblDefSizes";
				size.ActivityLog.SQL = Conversions.ToString(dataTable6.Rows[0][0]);
				size.ActivityLog.ShopID = 0;
				size.ActivityLog.UserID = UserId;
				size.ActivityLog.Source = "Product Completion";
				UtilityDAL.BuildSQLLog(size.ActivityLog, sqlTransaction);
				string strSql7 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("  select   'if not exists ( select * from tblDefCombinitions where combinition_id  =  ", row["combinition_id"]), " )  "), " begin "), " insert into tblDefCombinitions (combinition_id , line_item_id, field_name , field_code,  sort_order , comments,readonly )  "), " VALUES('+  convert(varchar(30) , combinition_id) + ','+  convert(varchar(30) , line_item_id) + ', '+    case when (field_name is null ) then   '  null '  else + ''''+ replace(convert(varchar(30) , field_name ),'''','''''')+ '''' end + ', '+    case when (field_code is null ) then   '  null '  else + ''''+ replace(convert(varchar(30) , field_code ),'''','''''')+ '''' end + ',' + isnull(convert ( varchar (100) , Sort_Order ),'null') + ', '+    case when (comments is null ) then   '  NULL '  else + ''''+ Replace(convert(varchar(30) , comments ),'''','''''')+ '''' end + ','+    case when (readonly is null ) then   '  NULL '  else + ''''+ convert(varchar(30) , readonly )+ '''' end + ' ) "), " End ' "), " from tblDefCombinitions where combinition_id  =  "), row["combinition_id"]), ""));
				DataTable dataTable7 = new DALReports().GetDataTable(strSql7);
				combinations.ActivityLog.SQLType = "INSERT";
				combinations.ActivityLog.TableName = "tblDefCombinitions";
				combinations.ActivityLog.SQL = Conversions.ToString(dataTable7.Rows[0][0]);
				combinations.ActivityLog.ShopID = 0;
				combinations.ActivityLog.UserID = UserId;
				combinations.ActivityLog.Source = "Product Completion";
				UtilityDAL.BuildSQLLog(combinations.ActivityLog, sqlTransaction);
			}
			if (transaction == null)
			{
				sqlTransaction.Commit();
			}
			return true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			if (transaction == null)
			{
				sqlTransaction.Rollback();
			}
			throw ex2;
		}
		finally
		{
			if (transaction == null)
			{
				sqlConnection.Close();
			}
		}
	}

	public DataTable GetProductHelpList_OnlyRate(global::Utility.Utility.EnumProductHelpFor Criteria, DateTime? dtDateForRetailPrice, int intShopID = 0, string LoggedInUserType = "", string strLineItemIDCriteria = "", int ProductItemID = 0, int NestedBarcodeID = 0)
	{
		try
		{
			int num = checked((int)Math.Round(Conversion.Val(global::Utility.Utility.GetSystemConfigurationValue("Product_Help_Option", SQLHelper.CON_STR))));
			string text = string.Empty;
			string empty = string.Empty;
			string empty2 = string.Empty;
			string empty3 = string.Empty;
			string empty4 = string.Empty;
			string empty5 = string.Empty;
			string empty6 = string.Empty;
			string empty7 = string.Empty;
			try
			{
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
			string text2 = "0";
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(LoggedInUserType, "1", TextCompare: true) != 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version", SQLHelper.CON_STR), "f"), "3", TextCompare: true) == 0) ? true : false)
			{
				text = "select config_value from tblShopConfiguration where config_name = 'Shop_Line_Items' and shop_id = " + Conversions.ToString(intShopID);
				text2 = Conversions.ToString(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, text, null));
			}
			switch (Criteria)
			{
			case global::Utility.Utility.EnumProductHelpFor.SKUList:
			{
				short num2 = checked((short)Conversions.ToInteger(global::Utility.Utility.GetSystemConfigurationValue("RetailPriceMethodology", SQLHelper.CON_STR)));
				if (Information.IsNothing(dtDateForRetailPrice))
				{
					dtDateForRetailPrice = DateTime.Today;
				}
				string text6 = " SELECT    Product_Item_ID AS [Product Item ID], case when " + Conversions.ToString((int)num2) + " =1 then cast(ISNULL(SKUHelp.Price,0) as float) else  isnull(ShopBasedSKUPrices.price, SKUHelp.Price) end  AS Price FROM ( ";
				if (global::Utility.Utility.gblnMultiCurrencyON)
				{
					string text7 = " SELECT  tblProductItem.Product_Item_ID, CASE WHEN (ShopBasePrice.Item_id IS null ) THEN tblDefProductPrice.product_price * " + Conversions.ToString(global::Utility.Utility.gBaseCurrency) + " ELSE ShopBasePrice.Price END as Price      FROM tblProductItem   \t\tINNER JOIN tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id   LEFT OUTER JOIN (select Item_id, price from tblDefProductPriceShopBased where Shop_id= " + Conversions.ToString(intShopID) + " ) ShopBasePrice on  tblProductItem.product_item_id = ShopBasePrice .Item_id  \t    WHERE tblProductItem.Product_Item_ID = " + Conversions.ToString(ProductItemID) + " and  ((convert(datetime,'" + dtDateForRetailPrice.Value.ToString("dd/MMM/yyyy") + "',102) >= Start_Date      and convert(datetime,'" + dtDateForRetailPrice.Value.ToString("dd/MMM/yyyy") + "',102) <= tblDefProductPrice.End_date and tblDefProductPrice.end_date is not null)      OR (convert(datetime,'" + dtDateForRetailPrice.Value.ToString("dd/MMM/yyyy") + "',102) >= Start_Date and tblDefProductPrice.End_Date is null))   )  SKUHelp  Left Outer Join  (select * from dbo.tblDefProductPriceShopBased where Shop_id = " + Conversions.ToString(intShopID) + " and Item_ID = " + Conversions.ToString(ProductItemID) + ") as ShopBasedSKUPrices ON ShopBasedSKUPrices.Item_id = SKUHelp.Product_item_ID  left outer join (select Product_Item_ID as BlockedItemID  from tblBlockPrdctsForSale where ShopID = " + Conversions.ToString(intShopID) + " and Product_Item_ID = " + Conversions.ToString(ProductItemID) + ") blk on SKUHelp.product_Item_ID = blk.BlockedItemID ";
					text = text6 + " " + text7;
				}
				else
				{
					string text8 = " SELECT tblProductItem.Product_Item_ID,   tblDefProductPrice.product_price * " + Conversions.ToString(global::Utility.Utility.gBaseCurrency) + "  as Price      FROM tblProductItem   \t\tINNER JOIN tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id   LEFT OUTER JOIN (select Item_id, price from tblDefProductPriceShopBased where Shop_id= " + Conversions.ToString(intShopID) + " ) ShopBasePrice on  tblProductItem.product_item_id = ShopBasePrice .Item_id  \t    WHERE tblProductItem.Product_Item_ID = " + Conversions.ToString(ProductItemID) + " and ((convert(datetime,'" + dtDateForRetailPrice.Value.ToString("dd/MMM/yyyy") + "',102) >= Start_Date      and convert(datetime,'" + dtDateForRetailPrice.Value.ToString("dd/MMM/yyyy") + "',102) <= tblDefProductPrice.End_date and tblDefProductPrice.end_date is not null)      OR (convert(datetime,'" + dtDateForRetailPrice.Value.ToString("dd/MMM/yyyy") + "',102) >= Start_Date and tblDefProductPrice.End_Date is null))   )  SKUHelp  Left Outer Join  (select * from dbo.tblDefProductPriceShopBased where Shop_id = " + Conversions.ToString(intShopID) + " and Item_ID = " + Conversions.ToString(ProductItemID) + ") as ShopBasedSKUPrices ON ShopBasedSKUPrices.Item_id = SKUHelp.Product_item_ID  left outer join (select Product_Item_ID as BlockedItemID  from tblBlockPrdctsForSale where ShopID = " + Conversions.ToString(intShopID) + " and Product_Item_ID = " + Conversions.ToString(ProductItemID) + ") blk on SKUHelp.product_Item_ID = blk.BlockedItemID ";
					text = text6 + " " + text8;
				}
				break;
			}
			case global::Utility.Utility.EnumProductHelpFor.SKUListWithNestedBarcodes:
				if (!((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("RetailPriceMethodology", SQLHelper.CON_STR), "2", TextCompare: true) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("RetailPriceMethodology", SQLHelper.CON_STR), "3", TextCompare: true) == 0)))
				{
					if (Information.IsNothing(dtDateForRetailPrice))
					{
						dtDateForRetailPrice = DateTime.Today;
					}
					string text3 = " SELECT    [Product Item ID], Price FROM ( ";
					if (global::Utility.Utility.gblnMultiCurrencyON)
					{
						string text4 = " SELECT  Product_Item_ID [Product Item ID], MasterProducts.Price  From (SELECT tblProductItem.Product_Item_ID, tblDefproductAlternateBarcodePrice.price  Price      FROM tblProductItem    inner join tbldefProductAlternateBarcode on tblProductItem.Product_Item_ID  = tbldefProductAlternateBarcode.Product_Item_ID inner join   tblDefproductAlternateBarcodePrice ON tbldefProductAlternateBarcode.AlternateBarcode_ID = tblDefproductAlternateBarcodePrice.AlternateBarcode_ID  \t    WHERE tbldefProductAlternateBarcode.AlternateBarcode_ID = " + Conversions.ToString(NestedBarcodeID) + " and tbldefProductAlternateBarcode.Product_Item_ID = " + Conversions.ToString(ProductItemID) + " and   ((convert(datetime,'" + dtDateForRetailPrice.Value.ToString("dd/MMM/yyyy") + "',102) >= tblDefproductAlternateBarcodePrice.Start_Date      and convert(datetime,'" + dtDateForRetailPrice.Value.ToString("dd/MMM/yyyy") + "',102) <= tblDefproductAlternateBarcodePrice.End_date and tblDefproductAlternateBarcodePrice.end_date is not null)      OR (convert(datetime,'" + dtDateForRetailPrice.Value.ToString("dd/MMM/yyyy") + "',102) >= tblDefproductAlternateBarcodePrice.Start_Date and tblDefproductAlternateBarcodePrice.End_Date is null))    )  MasterProducts  ) SKUHelp  left outer join (select Product_Item_ID as BlockedItemID  from tblBlockPrdctsForSale where ShopID = " + Conversions.ToString(intShopID) + ") blk on SKUHelp.[product Item ID] = blk.BlockedItemID  ";
						text = text3 + " " + text4;
					}
					else
					{
						string text5 = " SELECT  Product_Item_ID [Product Item ID], MasterProducts.Price  From (    SELECT tblProductItem.Product_Item_ID, tblDefproductAlternateBarcodePrice.price  Price      FROM tblProductItem    inner join tbldefProductAlternateBarcode on tblProductItem.Product_Item_ID  = tbldefProductAlternateBarcode.Product_Item_ID inner join   tblDefproductAlternateBarcodePrice ON tbldefProductAlternateBarcode.AlternateBarcode_ID = tblDefproductAlternateBarcodePrice.AlternateBarcode_ID  \t    WHERE tbldefProductAlternateBarcode.AlternateBarcode_ID = " + Conversions.ToString(NestedBarcodeID) + " and tbldefProductAlternateBarcode.Product_Item_ID = " + Conversions.ToString(ProductItemID) + " and   ((convert(datetime,'" + dtDateForRetailPrice.Value.ToString("dd/MMM/yyyy") + "',102) >= tblDefproductAlternateBarcodePrice.Start_Date      and convert(datetime,'" + dtDateForRetailPrice.Value.ToString("dd/MMM/yyyy") + "',102) <= tblDefproductAlternateBarcodePrice.End_date and tblDefproductAlternateBarcodePrice.end_date is not null)      OR (convert(datetime,'" + dtDateForRetailPrice.Value.ToString("dd/MMM/yyyy") + "',102) >= tblDefproductAlternateBarcodePrice.Start_Date and tblDefproductAlternateBarcodePrice.End_Date is null))    )  MasterProducts  ) SKUHelp  left outer join (select Product_Item_ID as BlockedItemID  from tblBlockPrdctsForSale where ShopID = " + Conversions.ToString(intShopID) + ") blk on SKUHelp.[product Item ID] = blk.BlockedItemID  ";
						text = text3 + " " + text5;
					}
				}
				break;
			}
			return new DALReports().GetDataTable(text);
		}
		catch (SqlException ex3)
		{
			ProjectData.SetProjectError(ex3);
			SqlException ex4 = ex3;
			throw ex4;
		}
		catch (Exception ex5)
		{
			ProjectData.SetProjectError(ex5);
			Exception ex6 = ex5;
			throw new Exception("get product help list function " + ex6.Message);
		}
		finally
		{
			SqlDataAdapter sqlDataAdapter = null;
		}
	}

	public DataTable GetProductAlternateBarcode(int ProductID)
	{
		try
		{
			string selectCommandText = " SELECT     tbldefProductAlternateBarcode.Barcode, tbldefProductAlternateBarcode.Qty, tblDefproductAlternateBarcodePrice.Price ,tbldefProductAlternateBarcode.AlternateBarcode_ID , tbldefProductAlternateBarcode.unit as [Description]  , 'Delete' as [Delete]        FROM         tbldefProductAlternateBarcode INNER JOIN    tblDefproductAlternateBarcodePrice ON   tbldefProductAlternateBarcode.AlternateBarcode_ID = tblDefproductAlternateBarcodePrice.AlternateBarcode_ID   INNER JOIN   tblProductItem ON tbldefProductAlternateBarcode.Product_item_id = tblProductItem.Product_Item_ID         WHERE(tblDefproductAlternateBarcodePrice.End_date Is NULL)  and (tblProductItem.Product_ID = " + Conversions.ToString(ProductID) + " )";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable();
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

	public DataTable GetProductAlternateBarcodeNested(int ProductItemID)
	{
		try
		{
			string selectCommandText = " SELECT     tbldefProductAlternateBarcode.Barcode, tbldefProductAlternateBarcode.Qty,  tblDefproductAlternateBarcodePrice_1.Price ,tbldefProductAlternateBarcode.AlternateBarcode_ID , tbldefProductAlternateBarcode.unit as [Description]  , 'Delete' as [Delete]        FROM         tbldefProductAlternateBarcode INNER JOIN   ( Select Max(AlternateBarcodePrice_ID) as ID, AlternateBarcode_ID from tblDefproductAlternateBarcodePrice Where(Convert(varchar, start_date, 111) <= GETDATE()) Group By AlternateBarcode_ID ) AlternateBarcodePrice ON   tbldefProductAlternateBarcode.AlternateBarcode_ID = AlternateBarcodePrice.AlternateBarcode_ID   INNER JOIN   tblProductItem ON tbldefProductAlternateBarcode.Product_item_id = tblProductItem.Product_Item_ID  Inner Join tblDefproductAlternateBarcodePrice AS tblDefproductAlternateBarcodePrice_1 ON  tbldefProductAlternateBarcode.AlternateBarcode_ID = tblDefproductAlternateBarcodePrice_1.AlternateBarcode_ID AND  AlternateBarcodePrice.AlternateBarcode_ID = tblDefproductAlternateBarcodePrice_1.AlternateBarcode_ID AND  AlternateBarcodePrice.ID = tblDefproductAlternateBarcodePrice_1.AlternateBarcodePrice_id         WHERE    (tblProductItem.Product_Item_ID = " + Conversions.ToString(ProductItemID) + " )";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable();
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

	public int Get_ProductITem(int Product_ID)
	{
		try
		{
			string strSql = " Select product_item_id FROM tblProductItem where Product_ID = " + Conversions.ToString(Product_ID) + " ";
			DALReports dALReports = new DALReports();
			DataRow dataRow = dALReports.ReturnDataRow(strSql);
			if (dataRow != null)
			{
				return Conversions.ToInteger(dataRow[0]);
			}
			return 0;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public string ModifyAlternatebarcodeAndPrice(List<AlternateBarcode> objAltBarCode, string strAlternatebarcodeIds = "")
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		int num = 0;
		string text = "";
		try
		{
			int num2 = 0;
			int num3 = 0;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strAlternatebarcodeIds, "", TextCompare: true) != 0)
			{
				string text2 = "  DELETE FROM tblDefproductAlternateBarcodePrice           FROM         tblDefproductAlternateBarcodePrice INNER JOIN       tbldefProductAlternateBarcode ON tblDefproductAlternateBarcodePrice.AlternateBarcode_ID = tbldefProductAlternateBarcode.AlternateBarcode_ID  WHERE     (tblDefproductAlternateBarcodePrice.AlternateBarcode_ID  IN (" + strAlternatebarcodeIds + ")) ";
				string commandText = text2;
				long RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
				ActivityLog activityLog = new ActivityLog();
				activityLog.SQLType = "DELETE";
				activityLog.TableName = "tbldefproductAlternatebarcodePrice";
				activityLog.SQL = text2;
				activityLog.ShopID = -1;
				UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
				text2 = "  delete from tbldefproductalternatebarcodeprice           from         tbldefproductalternatebarcodeprice inner join       tbldefproductalternatebarcode on tbldefproductalternatebarcodeprice.alternatebarcode_id = tbldefproductalternatebarcode.alternatebarcode_id  where     (tbldefproductalternatebarcodeprice.alternatebarcode_id  in (" + strAlternatebarcodeIds + "))  and (tbldefproductalternatebarcode.candela_client_id  = " + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + " ) ";
				activityLog.SQL = text2;
				UtilityDAL.BuildSQLLogForWebstore(activityLog, sqlTransaction);
				text2 = "Delete  from tbldefproductAlternatebarcode  where AlternateBarcode_id  in  ( " + strAlternatebarcodeIds + "  ) ";
				string commandText2 = text2;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected);
				activityLog = new ActivityLog();
				activityLog.SQLType = "DELETE";
				activityLog.TableName = "tbldefproductAlternatebarcode";
				activityLog.SQL = text2;
				activityLog.ShopID = -1;
				UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
				text2 = "delete  from tbldefproductalternatebarcode  where alternatebarcode_id  in  ( " + strAlternatebarcodeIds + "  )  and  candela_client_id = " + Conversions.ToString(global::Utility.Utility.gintWebStoreID);
				activityLog.SQL = text2;
				UtilityDAL.BuildSQLLogForWebstore(activityLog, sqlTransaction);
			}
			string text3 = "";
			foreach (AlternateBarcode item in objAltBarCode)
			{
				string text2;
				if (item.AlternateBarcodeID == 0)
				{
					text2 = " SELECT     tblDefProducts.Product_code, tbldefProductAlternateBarcode.Barcode         FROM         tbldefProductAlternateBarcode INNER JOIN                               tblProductItem ON tbldefProductAlternateBarcode.Product_item_id = tblProductItem.Product_Item_ID INNER JOIN                               tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id         where tbldefProductAlternateBarcode.Barcode = '" + item.AlternateBarcodeValue + "'    ";
					DALReports dALReports = new DALReports();
					DataRow dataRow = dALReports.ReturnDataRow(text2, sqlTransaction);
					if (dataRow != null)
					{
						text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text + " Product Code = [", dataRow[0]), "] and Nested Alternate Barcode Code =["), dataRow[1]), "] "));
						continue;
					}
					text2 = "SELECT Product_ID FROM tbldefproducts  WHERE Product_code = '" + item.AlternateBarcodeValue + "' ";
					if (Convert.ToInt32(Conversion.Val(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text2, null)))) != 0)
					{
						text = text + " Product Code = [" + item.AlternateBarcodeValue + "] ";
						continue;
					}
					text2 = "INSERT INTO tbldefproductAlternatebarcode (Product_item_ID, Qty, Barcode , unit )  VALUES(" + Conversions.ToString(item.ProductItemID) + ", " + Conversions.ToString(item.QTY) + ", '" + item.AlternateBarcodeValue + "' , '" + item.Unit + "' ) SELECT Ident_Current('tbldefproductAlternatebarcode')";
					num2 = Convert.ToInt32(Conversion.Val(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text2, null))));
					text2 = "INSERT INTO tbldefproductAlternatebarcode ( AlternateBarcode_id , Product_item_ID, Qty, Barcode ,unit )  VALUES(" + Conversions.ToString(num2) + " , " + Conversions.ToString(item.ProductItemID) + ", " + Conversions.ToString(item.QTY) + ", '" + item.AlternateBarcodeValue + "'  , '" + item.Unit + "') ";
					text3 = "insert into tbldefproductalternatebarcode ( alternatebarcode_id , product_item_id, qty, barcode , unit , candela_client_id  )  values(" + Conversions.ToString(num2) + " , " + Conversions.ToString(item.ProductItemID) + ", " + Conversions.ToString(item.QTY) + ", '" + item.AlternateBarcodeValue + "'  , '" + item.Unit + "' , " + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + " ) ";
				}
				else
				{
					text2 = "Update tbldefproductAlternatebarcode set qty =  " + Conversions.ToString(item.QTY) + " , unit =  '" + item.Unit + "' where Barcode = '" + item.AlternateBarcodeValue + "' ";
					num2 = Convert.ToInt32(Conversion.Val(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text2, null))));
					text3 = "update tbldefproductalternatebarcode set qty =  " + Conversions.ToString(item.QTY) + " , unit =  '" + item.Unit + "' where barcode = '" + item.AlternateBarcodeValue + "' and  candela_client_id = " + Conversions.ToString(global::Utility.Utility.gintWebStoreID);
				}
				item.ActivityLog = new ActivityLog();
				item.ActivityLog.SQLType = Conversions.ToString(Interaction.IIf(num2 == 0, "UPDATE", "INSERT"));
				item.ActivityLog.TableName = "tbldefproductAlternatebarcode";
				item.ActivityLog.SQL = text2;
				item.ActivityLog.ShopID = -1;
				UtilityDAL.BuildSQLLog(item.ActivityLog, sqlTransaction);
				item.ActivityLog.SQL = text3;
				UtilityDAL.BuildSQLLogForWebstore(item.ActivityLog, sqlTransaction);
				if (num2 == 0)
				{
					text2 = "Select count(*) from   tbldefproductAlternatebarcodePrice  where start_date = CONVERT(DATETIME, '" + Strings.Format(item.AlternateBarcodePrice.StartDate, "dd-MMM-yyyy hh:m tt") + "', 108)  and  AlternateBarcode_id = " + Conversions.ToString(item.AlternateBarcodeID) + "   ";
					int num4 = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text2, null)));
					long RecrodAffected;
					if (num4 > 0)
					{
						text2 = "Update  tbldefproductAlternatebarcodePrice set Price = " + Conversions.ToString(item.AlternateBarcodePrice.Price) + "  where AlternateBarcode_id = " + Conversions.ToString(item.AlternateBarcodeID) + " and  End_date is null  ";
						string commandText3 = text2;
						RecrodAffected = 0L;
						Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText3, null, ref RecrodAffected));
						item.AlternateBarcodePrice.ActivityLog = new ActivityLog();
						item.AlternateBarcodePrice.ActivityLog.SQLType = "UPDATE";
						item.AlternateBarcodePrice.ActivityLog.TableName = "tbldefproductAlternatebarcodePrice";
						item.AlternateBarcodePrice.ActivityLog.SQL = text2;
						item.AlternateBarcodePrice.ActivityLog.ShopID = -1;
						UtilityDAL.BuildSQLLog(item.AlternateBarcodePrice.ActivityLog, sqlTransaction);
						text3 = "update  tbldefproductalternatebarcodeprice set price = " + Conversions.ToString(item.AlternateBarcodePrice.Price) + "  where alternatebarcode_id = " + Conversions.ToString(item.AlternateBarcodeID) + " and  end_date is null    and  candela_client_id = " + Conversions.ToString(global::Utility.Utility.gintWebStoreID);
						item.AlternateBarcodePrice.ActivityLog.SQL = text3;
						UtilityDAL.BuildSQLLogForWebstore(item.AlternateBarcodePrice.ActivityLog, sqlTransaction);
						continue;
					}
					text2 = "Update  tbldefproductAlternatebarcodePrice set End_date = CONVERT(DATETIME, '" + Strings.Format(item.AlternateBarcodePrice.StartDate.AddDays(-1.0), "dd-MMM-yyyy hh:m tt") + "', 108)  where AlternateBarcode_id = " + Conversions.ToString(item.AlternateBarcodeID) + " and  End_date is null  ";
					string commandText4 = text2;
					RecrodAffected = 0L;
					Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText4, null, ref RecrodAffected));
					item.AlternateBarcodePrice.ActivityLog = new ActivityLog();
					item.AlternateBarcodePrice.ActivityLog.SQLType = "UPDATE";
					item.AlternateBarcodePrice.ActivityLog.TableName = "tbldefproductAlternatebarcodePrice";
					item.AlternateBarcodePrice.ActivityLog.SQL = text2;
					item.AlternateBarcodePrice.ActivityLog.ShopID = -1;
					UtilityDAL.BuildSQLLog(item.AlternateBarcodePrice.ActivityLog, sqlTransaction);
					text3 = "update  tbldefproductalternatebarcodeprice set end_date = convert(datetime, '" + Strings.Format(item.AlternateBarcodePrice.StartDate.AddDays(-1.0), "dd-mmm-yyyy hh:m tt") + "', 108)  where alternatebarcode_id = " + Conversions.ToString(item.AlternateBarcodeID) + " and  end_date is null  and  candela_client_id = " + Conversions.ToString(global::Utility.Utility.gintWebStoreID);
					item.AlternateBarcodePrice.ActivityLog.SQL = text3;
					UtilityDAL.BuildSQLLogForWebstore(item.AlternateBarcodePrice.ActivityLog, sqlTransaction);
				}
				text2 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("INSERT INTO tbldefproductAlternatebarcodePrice (AlternateBarcode_id, Start_date, price )  VALUES(", Interaction.IIf(num2 == 0, item.AlternateBarcodeID, num2)), ", CONVERT(DATETIME, '"), Strings.Format(item.AlternateBarcodePrice.StartDate, "dd-MMM-yyyy hh:m tt")), "', 108)  , "), " "), item.AlternateBarcodePrice.Price), " ) SELECT Ident_Current('tbldefproductAlternatebarcodePrice') "));
				num3 = Convert.ToInt32(Conversion.Val(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text2, null))));
				text2 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat("INSERT INTO tbldefproductAlternatebarcodePrice ( AlternatebarcodePrice_ID , AlternateBarcode_id, Start_date, price )  VALUES(" + Conversions.ToString(num3), " ,"), Interaction.IIf(num2 == 0, item.AlternateBarcodeID, num2)), ", CONVERT(DATETIME, '"), Strings.Format(item.AlternateBarcodePrice.StartDate, "dd-MMM-yyyy hh:m tt")), "', 108) , "), " "), item.AlternateBarcodePrice.Price), " ) "));
				item.AlternateBarcodePrice.ActivityLog = new ActivityLog();
				item.AlternateBarcodePrice.ActivityLog.SQLType = "INSERT";
				item.AlternateBarcodePrice.ActivityLog.TableName = "tbldefproductAlternatebarcodePrice";
				item.AlternateBarcodePrice.ActivityLog.SQL = text2;
				item.AlternateBarcodePrice.ActivityLog.ShopID = -1;
				UtilityDAL.BuildSQLLog(item.AlternateBarcodePrice.ActivityLog, sqlTransaction);
				text3 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat("insert into tbldefproductalternatebarcodeprice ( alternatebarcodeprice_id , alternatebarcode_id, start_date, price ,candela_client_id   )  values(" + Conversions.ToString(num3), " ,"), Interaction.IIf(num2 == 0, item.AlternateBarcodeID, num2)), ", convert(datetime,  '"), Strings.Format(item.AlternateBarcodePrice.StartDate, "dd-MMM-yyyy hh:m tt")), "', 108) , "), " "), item.AlternateBarcodePrice.Price), " , "), global::Utility.Utility.gintWebStoreID), " ) "));
				item.AlternateBarcodePrice.ActivityLog.SQL = text3;
				UtilityDAL.BuildSQLLogForWebstore(item.AlternateBarcodePrice.ActivityLog, sqlTransaction);
			}
			sqlTransaction.Commit();
			return text;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			sqlTransaction.Rollback();
			throw ex2;
		}
	}

	public bool DeleteAlternatebarcodeAndPrice(int IntProductId)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		int num = 0;
		try
		{
			ActivityLog activityLog = new ActivityLog();
			int num2 = Get_ProductITem(IntProductId);
			string text = "Delete from tbldefproductAlternatebarcodePrice where alternateBarcode_id  in (   select  alternateBarcode_id from tbldefproductAlternatebarcode where Product_item_id  =  " + Conversions.ToString(num2) + " ) ";
			string commandText = text;
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
			activityLog = new ActivityLog();
			activityLog.SQLType = "DELETE";
			activityLog.TableName = "tbldefproductAlternatebarcodePrice";
			activityLog.SQL = text;
			activityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
			text = "delete from tbldefproductalternatebarcodeprice where alternatebarcode_id  in (   select  alternatebarcode_id from tbldefproductalternatebarcode where product_item_id  =  " + Conversions.ToString(num2) + " and candela_client_id = " + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + " ) and candela_client_id = " + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + " ";
			activityLog.SQL = text;
			UtilityDAL.BuildSQLLogForWebstore(activityLog, sqlTransaction);
			text = "Delete  from tbldefproductAlternatebarcode  where Product_item_id = " + Conversions.ToString(num2) + " ";
			string commandText2 = text;
			RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected);
			activityLog = new ActivityLog();
			activityLog.SQLType = "DELETE";
			activityLog.TableName = "tbldefproductAlternatebarcode";
			activityLog.SQL = text;
			activityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
			text = "delete  from tbldefproductalternatebarcode  where product_item_id = " + Conversions.ToString(num2) + " and candela_client_id = " + Conversions.ToString(global::Utility.Utility.gintWebStoreID);
			activityLog.SQL = text;
			UtilityDAL.BuildSQLLogForWebstore(activityLog, sqlTransaction);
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
	}

	public bool DeleteAlternatebarcodeAndPrice(string IntAlternateBarcodeId)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		int num = 0;
		try
		{
			ActivityLog activityLog = new ActivityLog();
			string text = "Delete from tbldefproductAlternatebarcodePrice where alternateBarcode_id  =  " + IntAlternateBarcodeId + " ";
			string commandText = text;
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
			activityLog = new ActivityLog();
			activityLog.SQLType = "DELETE";
			activityLog.TableName = "tbldefproductAlternatebarcodePrice";
			activityLog.SQL = text;
			activityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
			text = "delete from tbldefproductalternatebarcodeprice where alternatebarcode_id =  " + IntAlternateBarcodeId + "  and candela_client_id = " + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + " ";
			activityLog.SQL = text;
			UtilityDAL.BuildSQLLogForWebstore(activityLog, sqlTransaction);
			text = "Delete  from tbldefproductAlternatebarcode  where alternateBarcode_id = " + IntAlternateBarcodeId + " ";
			string commandText2 = text;
			RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected);
			activityLog = new ActivityLog();
			activityLog.SQLType = "DELETE";
			activityLog.TableName = "tbldefproductAlternatebarcode";
			activityLog.SQL = text;
			activityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
			text = "delete  from tbldefproductalternatebarcode  where alternatebarcode_id = " + IntAlternateBarcodeId + " and candela_client_id = " + Conversions.ToString(global::Utility.Utility.gintWebStoreID);
			activityLog.SQL = text;
			UtilityDAL.BuildSQLLogForWebstore(activityLog, sqlTransaction);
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
	}

	public string ValidateProductCode(string ProductCode)
	{
		try
		{
			string strSql = " SELECT     tblDefProducts.Product_code, tbldefProductAlternateBarcode.Barcode       FROM         tbldefProductAlternateBarcode INNER JOIN                             tblProductItem ON tbldefProductAlternateBarcode.Product_item_id = tblProductItem.Product_Item_ID INNER JOIN                              tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id       where tbldefProductAlternateBarcode.Barcode = '" + ProductCode + "'";
			DALReports dALReports = new DALReports();
			DataRow dataRow = dALReports.ReturnDataRow(strSql);
			if (dataRow != null)
			{
				return Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("Product Code = [", dataRow[0]), "] and Nested Alternate Barcode Code =["), dataRow[1]), "] "));
			}
			return "FALSE";
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public static string GetProductCodeAgainstItemID(int product_Item_id)
	{
		try
		{
			string commandText = "SELECT CASE WHEN IsNull(IsAssortmentEnabled, 0) = 0 THEN  p.Product_number  ELSE  p.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code END as Product_Code   FROM tblDefProducts P inner join tblProductItem pt on p.product_id = pt.product_id inner join tblDeflineitems Lt on lt.line_item_id = p.line_item_id  INNER JOIN tblDefSizes ON pt.Size_ID = tblDefSizes.size_id INNER JOIN tblDefCombinitions ON pt.Combinition_ID = tblDefCombinitions.combinition_id  WHERE     (pt.product_Item_id = " + Conversions.ToString(product_Item_id) + ")  ";
			return Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("", SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null)));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public int getPendingOnlineItemsCount(bool IsMappedProducts = false)
	{
		string text = "";
		text = (IsMappedProducts ? "select count(*) from tbldefProducts where iswebitem=1 and OnlineProductId is not null" : "select count(*) from tbldefProducts where iswebitem=1 and OnlineProductId is null");
		object objectValue = RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, text, null));
		return Conversions.ToInteger(objectValue);
	}

	public bool SaveAttributeMapping(string Query)
	{
		try
		{
			SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, Query, null);
			bool result = default(bool);
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public DataTable GetAttributeMapping()
	{
		try
		{
			string selectCommandText = "select OnlineStoreAttribute,CandelaAttribute from tblOnlineProductAttributeMapping";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable();
			sqlDataAdapter.Fill(dataTable);
			return dataTable;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public bool UpdateNestedBarcodePrice(DataTable dt)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		string text = "";
		try
		{
			foreach (DataRow row in dt.Rows)
			{
				if ((!string.IsNullOrEmpty(row[0].ToString()) && !string.IsNullOrEmpty(row[1].ToString())) ? true : false)
				{
					text = " DECLARE @AlternateBarcodeID AS INT  IF EXISTS (SELECT AlternateBarcode_ID FROM tbldefProductAlternateBarcode WHERE Barcode = '" + (string)row[0] + "' )  BEGIN  SELECT TOP 1 @AlternateBarcodeID = AlternateBarcode_ID FROM tbldefProductAlternateBarcode WHERE Barcode = '" + (string)row[0] + "'  Update tbldefproductalternatebarcodeprice set Price = " + Conversions.ToString((double)row[1]) + " where AlternateBarcode_ID = @AlternateBarcodeID  END ";
					string commandText = text;
					long RecrodAffected = 0L;
					int num = Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected));
					ActivityLog activityLog = new ActivityLog();
					activityLog.SQLType = "UPDATE";
					activityLog.TableName = "tbldefproductAlternatebarcodePrice";
					activityLog.SQL = text;
					activityLog.ShopID = -1;
					UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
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
	}

	public DataTable GetItemModifiersMaster()
	{
		try
		{
			string strSql = " WITH CTE AS (  SELECT ProductItemID, PromotionId, tblDefProducts.Product_code AS [Item Code],tblDefProducts.item_name AS [Item Name],  ROW_NUMBER() OVER (PARTITION BY ProductItemID ORDER BY PromotionId ASC) AS [Modifier Count]  FROM tblPromotionProducts  INNER JOIN tblproductItem ON tblproductItem.Product_Item_Id = tblPromotionProducts.ProductItemId  INNER JOIN tblDefProducts ON tblproductItem.Product_Id = tblDefProducts.Product_Id )  SELECT ProductItemID,  [Item Code], [Item Name], [Modifier Count] FROM CTE  WHERE [Modifier Count] = (SELECT MAX([Modifier Count]) FROM CTE AS R WHERE R.ProductItemID = CTE.ProductItemID)  order by PromotionId desc ";
			return new DALReports().GetDataTable(strSql);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public DataTable GetItemModifiersSpecific(int ProductItemID)
	{
		try
		{
			string strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("SELECT      tblPromotionProducts.PromotedProductItemId ProductItemId, ", Interaction.IIf(Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("product_code_only")), "  tblDefProducts.Product_number  AS ProductCode ", " case when tbldeflineitems.isassortmentenabled=1 then tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code else  tblDefProducts.Product_number end AS ProductCode")), ", dbo.tblDefProducts.item_name AS [ProductName], "), " tblProductItem.Avg_Cost_Price as CostPrice, tblDefProductPrice.product_price as Price, 'Delete' as [Delete] "), " FROM        tblPromotionProducts inner join"), " tblproductItem on tblproductItem.Product_Item_ID = tblPromotionProducts.PromotedProductItemId  INNER JOIN "), " dbo.tblDefProducts ON tbldefproducts.product_id = tblproductItem.Product_ID inner join "), " tbldefsizes on tbldefsizes.size_id = tblproductItem.Size_ID inner join "), " tbldefCombinitions on tbldefcombinitions.combinition_id = tblproductItem.Combinition_id  "), " inner join tbldeflineitems on tbldeflineitems.line_item_id=tbldefproducts.line_item_id "), " inner join tblDefProductPrice on tblDefProductPrice.product_item_id = tblproductItem.Product_Item_ID "), " where(tblPromotionProducts.ProductItemId = "), ProductItemID), " and tblDefProductPrice.end_date is null ) "));
			return new DALReports().GetDataTable(strSql);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public DataTable PrintAllModifiers()
	{
		try
		{
			string strSql = " WITH CTE AS (  SELECT ProductItemID, PromotionId, tblDefProducts.Product_code AS [Item Code],tblDefProducts.item_name AS [Item Name],   ROW_NUMBER() OVER (ORDER BY PromotionId DESC) AS [Count] ,  PromotedProductItemId, t3.Product_code AS [Modifier Code] ,t3.item_name AS [Modifier Name]  FROM tblPromotionProducts   INNER JOIN tblproductItem ON tblproductItem.Product_Item_Id = tblPromotionProducts.ProductItemId   INNER JOIN tblDefProducts ON tblproductItem.Product_Id = tblDefProducts.Product_Id  INNER JOIN tblproductItem t2 ON t2.Product_Item_Id = tblPromotionProducts.PromotedProductItemId   INNER JOIN tblDefProducts t3 ON t2.Product_Id = t3.Product_Id )   SELECT [Count] as [Sr.] ,  [Item Code],[Item Name], [Modifier Code],[Modifier Name] FROM CTE  order by PromotionId desc  ";
			return new DALReports().GetDataTable(strSql);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public bool UpdateProductAttributes(List<Product> objProductlist, string UpdateRetailPrice, bool blnAssortmentEnabled = false)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		checked
		{
			try
			{
				frmProgressBar_Dynamic frmProgressBar_Dynamic2 = (frmProgressBar_Dynamic)global::Utility.Utility.ShowProgressBar_Dynamic("frmUpdateProductInformation", objProductlist.Count, "Updating Grid");
				frmProgressBar_Dynamic2.Show();
				Application.DoEvents();
				Application.DoEvents();
				foreach (Product item in objProductlist)
				{
					frmProgressBar_Dynamic2.PB.Value++;
					Application.DoEvents();
					Application.DoEvents();
					Application.DoEvents();
					Application.DoEvents();
					Application.DoEvents();
					Application.DoEvents();
					string strSql = "select * from tblProductAttribute where productid = " + Conversions.ToString(item.ProductID) + "";
					object dataTable = new DALReports().GetDataTable(strSql);
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(NewLateBinding.LateGet(NewLateBinding.LateGet(dataTable, null, "Rows", new object[0], null, null, null), null, "Count", new object[0], null, null, null), 0, TextCompare: true))
					{
						UpdateAttribute(item);
					}
					else
					{
						InsertAttribute(item);
					}
					string text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat("UPDATE tblDefProducts SET  item_name = N'" + item.ItemName.Replace("'", "''"), "', "), " category_id = "), Interaction.IIf(item.CategoryID == 0, "NULL", item.CategoryID)), ", "), " Gender = "), item.Gender), ", "), " product_life_type = "), item.ProductLifeType), ","), " calendar_season_id = "), Interaction.IIf(item.CalendarSeasonID == 0, "NULL", item.CalendarSeasonID)), ", "), " Technical_details = N'"), item.TechnicalDetails.Replace("'", "''")), "', "), " supplier_id = "), Interaction.IIf(item.SupplierID == 0, "NULL", item.SupplierID)), ", "), " Value_addition_by_ID = "), Interaction.IIf(item.ValueAdditionByID == 0, "NULL", item.ValueAdditionByID)), ", "), " Product_group_id = "), Interaction.IIf(item.ProductGroupID == 0, "NULL", item.ProductGroupID)), ", "), " Acquire_type = "), Interaction.IIf(item.AcquireType == 0, "NULL", item.AcquireType)), ", "), " Manufacture_type = "), Interaction.IIf(item.ManufactureType == 0, "NULL", item.ManufactureType)), ", "), " Purchase_type = "), item.PurchaseType), ", "), " Packaging_code_id = "), Interaction.IIf(item.PackagingCodeId == 0, "NULL", item.PackagingCodeId)), ", "), " Age_groups_id = "), Interaction.IIf(item.AgeGroupsID == 0, "NULL", item.AgeGroupsID)), ", "), " subcategory_id = "), Interaction.IIf(item.SubCategoryID == 0, "NULL", item.SubCategoryID)), ", "), " Cost_Type = "), item.CostType), ", "), " IsUserDefine = "), Interaction.IIf(item.IsUserDefine, 1, 0)), ", "), " Other_Code = '"), item.OtherCode), "', "), " HSCode = '"), item.HSCode), "', "), " Pur_Con_Unit = "), item.PurConUnit), ", "), " Pur_Con_factor = "), item.PurConFactor), ", "), " Tax_At_Retail_Price = "), Interaction.IIf(item.TaxAtRetailPrice, 1, 0)), ", "), " Sale_Tax = "), item.SaleTax), ", "), " Barcode_Print = "), Interaction.IIf(item.BarcodePrint, 1, 0)), ", "), " vat = "), item.VAT), ", "), " sort_order = "), item.SortOrder), ", "), " vat_type = '"), item.VATType), "',"), " FloatingPrice = "), Interaction.IIf(item.FloatingPrice, 1, 0)), ", "), " CurrencyID = "), item.CurrencyID), ", "), " SalesTaxCodeID = "), item.SaleTaxCodeID), ","), "product_pic = '"), item.ProductPic), "',"), "product_thumbnail = '"), item.ProductThumbnail), "', "), " EditedBy = "), item.EditedBy), ","), " EditedDate  = '"), item.EditedDate.ToString("yyyy-MM-dd hh:mm:ss tt")), "' "), " , Allow_Below_Cost = "), Interaction.IIf(item.AllowBelowCost, 1, 0)), " "), " , Allow_Price_Change = "), Interaction.IIf(item.AllowPriceChange, 1, 0)), " "), " , iswebitem = "), Interaction.IIf(item.isWebItem, 1, 0)), " , RFIDProduct = "), Interaction.IIf(item.RFIDEnabled, 1, 0)), "  "), " , NotForDiscount = "), Interaction.IIf(item.ItemNotForDiscount, 1, 0)), "  "), " WHERE product_id = "), item.ProductID));
					string commandText = text;
					long RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
					item.ActivityLog.SQLType = "UPDATE";
					item.ActivityLog.TableName = "tblDefProducts";
					item.ActivityLog.SQL = text;
					item.ActivityLog.ShopID = -1;
					item.ActivityLog.Source = "Update Product info.";
					UtilityDAL.BuildSQLLog(item.ActivityLog, sqlTransaction);
					text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat("update tbldefproducts set  item_name = '" + item.ItemName.Replace("'", "\\'"), "', "), " category_id = "), Interaction.IIf(item.CategoryID == 0, "null", item.CategoryID)), ", "), " gender = "), item.Gender), ", "), " product_life_type = "), item.ProductLifeType), ","), " calendar_season_id = "), Interaction.IIf(item.CalendarSeasonID == 0, "null", item.CalendarSeasonID)), ", "), " technical_details = '"), item.TechnicalDetails.Replace("'", "\\'")), "', "), " supplier_id = "), Interaction.IIf(item.SupplierID == 0, "null", item.SupplierID)), ", "), " value_addition_by_id = "), Interaction.IIf(item.ValueAdditionByID == 0, "null", item.ValueAdditionByID)), ", "), " product_group_id = "), Interaction.IIf(item.ProductGroupID == 0, "null", item.ProductGroupID)), ", "), " acquire_type = "), Interaction.IIf(item.AcquireType == 0, "null", item.AcquireType)), ", "), " manufacture_type = "), Interaction.IIf(item.ManufactureType == 0, "null", item.ManufactureType)), ", "), " purchase_type = "), item.PurchaseType), ", "), " packaging_code_id = "), Interaction.IIf(item.PackagingCodeId == 0, "null", item.PackagingCodeId)), ", "), " age_groups_id = "), Interaction.IIf(item.AgeGroupsID == 0, "null", item.AgeGroupsID)), ", "), " subcategory_id = "), Interaction.IIf(item.SubCategoryID == 0, "null", item.SubCategoryID)), ", "), " cost_type = "), item.CostType), ", "), " isuserdefine = "), Interaction.IIf(item.IsUserDefine, 1, 0)), ", "), " other_code = '"), item.OtherCode), "', "), " pur_con_unit = "), item.PurConUnit), ", "), " pur_con_factor = "), item.PurConFactor), ", "), " tax_at_retail_price = "), Interaction.IIf(item.TaxAtRetailPrice, 1, 0)), ", "), " sale_tax = "), item.SaleTax), ", "), " barcode_print = "), Interaction.IIf(item.BarcodePrint, 1, 0)), ", "), " vat = "), item.VAT), ", "), " sort_order = "), item.SortOrder), ", "), " vat_type = '"), item.VATType), "',"), " floatingprice = "), Interaction.IIf(item.FloatingPrice, 1, 0)), ", "), " currencyid = "), item.CurrencyID), ", "), " salestaxcodeid = "), item.SaleTaxCodeID), ","), "product_pic = '"), item.ProductPic), "',"), "product_thumbnail = '"), item.ProductThumbnail), "', "), " editedby = "), item.EditedBy), ","), " editeddate  = '"), item.EditedDate.ToString("yyyy-MM-dd hh:mm:ss")), "', "), " iswebitem = "), Interaction.IIf(item.isWebItem, 1, 0)), " "), " NotForDiscount = "), Interaction.IIf(item.ItemNotForDiscount, 1, 0)), " "), " where product_id  = "), item.ProductID), " and  candela_client_id = "), global::Utility.Utility.gintWebStoreID));
					item.ActivityLog.SQLType = "UPDATE";
					item.ActivityLog.TableName = "tblDefProducts";
					item.ActivityLog.SQL = text;
					item.ActivityLog.ShopID = -1;
					item.ActivityLog.Source = "Update Product info.";
					UtilityDAL.BuildSQLLogForWebstore(item.ActivityLog, sqlTransaction);
					Application.DoEvents();
					Application.DoEvents();
					if (!blnAssortmentEnabled)
					{
						text = "UPDATE tblProductItem SET  WholeSalePrice = " + Conversions.ToString(item.WholeSalePrice) + "  WHERE product_item_id = " + Conversions.ToString(item.ProductItemId);
						string commandText2 = text;
						RecrodAffected = 0L;
						SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected);
						item.ActivityLog.SQLType = "UPDATE";
						item.ActivityLog.TableName = "tblProductItem";
						item.ActivityLog.SQL = text;
						item.ActivityLog.ShopID = -1;
						item.ActivityLog.Source = "Update Product info.";
						UtilityDAL.BuildSQLLogForWebstore(item.ActivityLog, sqlTransaction);
						Application.DoEvents();
						Application.DoEvents();
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(UpdateRetailPrice, "False", TextCompare: true) == 0)
						{
							string text2 = "";
							text2 = "UPDATE tblDefProductPrice SET  product_price = " + Conversions.ToString(item.Price) + " ,syncdate=getdate() WHERE product_item_id = " + Conversions.ToString(item.ProductItemId) + "  and end_date is null ";
							string commandText3 = text2;
							RecrodAffected = 0L;
							SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText3, null, ref RecrodAffected);
							item.ActivityLog.SQLType = "UPDATE";
							item.ActivityLog.TableName = "tblDefProductPrice";
							item.ActivityLog.SQL = text2;
							item.ActivityLog.ShopID = -1;
							item.ActivityLog.Source = "Update Product info.";
							UtilityDAL.BuildSQLLog(item.ActivityLog, sqlTransaction);
							text2 = "update tbldefproductprice set  product_price = " + Conversions.ToString(item.Price) + "  where product_item_id = " + Conversions.ToString(item.ProductItemId) + "  and end_date is null and candela_client_id = " + Conversions.ToString(global::Utility.Utility.gintWebStoreID);
							item.ActivityLog.SQLType = "UPDATE";
							item.ActivityLog.TableName = "tblDefProductPrice";
							item.ActivityLog.SQL = text2;
							item.ActivityLog.ShopID = -1;
							item.ActivityLog.Source = "Update Product info.";
							UtilityDAL.BuildSQLLogForWebstore(item.ActivityLog, sqlTransaction);
						}
					}
					Application.DoEvents();
					Application.DoEvents();
					item.ActivityLog.FormAction = "Update";
					item.ActivityLog.LogRef = Conversions.ToString(item.ProductID);
					item.ActivityLog.RefType = "Product ID";
					item.ActivityLog.Source = "Update Product info.";
					UtilityDAL.BuildActivityLog(item.ActivityLog, sqlTransaction);
					if (!item.isWebItem)
					{
						continue;
					}
					text = "  select   'replace into  tbldefproducts (product_id ,  line_item_id, item_name , sort_order,  category_id , gender,average_cost,product_life_type,product_code,product_number,calendar_season_id,technical_details,supplier_id,basic_designed,value_addition_by_id,product_group_id,acquire_type,manufacture_type,purchase_type,packaging_code_id,age_groups_id,status,isdefault,mem_discount_criteria,custom_discount, number_of_pieces, creation_date, product_thumbnail, product_pic,subcategory_id, cost_type, isuserdefine, other_code, pur_con_unit, pur_con_factor, tax_at_retail_price, sale_tax, barcode_print,vat,vat_type,floatingprice,currencyid,salestaxcodeid,enteredby,entereddate,editedby,editeddate,internalcomments,allow_below_cost,allow_price_change,iswebitem,hscode,candela_client_id )   values( '+  convert(varchar(30) , product_id) + ',' +   convert(varchar(30) , line_item_id)  + '     , '+    case when (item_name is null ) then   '  null '  else + ''''+ replace(convert(varchar(30) , item_name ),'''','\\''')+ '''' end + ' , ' + isnull(convert ( varchar (100) , sort_order ),'null') + ',' + isnull(convert ( varchar (100) , category_id ),'null') + ' ,'+    case when (gender is null ) then   '  null '  else + ''''+ convert(varchar(30) , gender )+ '''' end + ' , ' + isnull(convert ( varchar (100) , average_cost ),'null') + ','+    case when (product_life_type is null ) then   '  null '  else + ''''+ convert(varchar(30) , product_life_type )+ '''' end + ',''' + product_code + ''',''' + product_number + ''',' + isnull(convert ( varchar (100) , calendar_season_id ),'null') + '  , '+    case when (technical_details is null ) then   '  null '  else + ''''+ replace(convert(varchar(30) , technical_details ),'''','\\''')+ '''' end + ', ' + isnull(convert ( varchar (100) , supplier_id ),'null') + ','+    case when (basic_designed is null ) then   '  null '  else + ''''+ convert(varchar(30) , basic_designed )+ '''' end + '     ,' + isnull(convert ( varchar (100) , value_addition_by_id ),'null') + ',  ' + isnull(convert ( varchar (100) , product_group_id ),'null') + ' ,'+    case when (acquire_type is null ) then   '  null '  else + ''''+ convert(varchar(30) , acquire_type )+ '''' end + '  ,'+    case when (manufacture_type is null ) then   '  null '  else + ''''+ convert(varchar(30) , manufacture_type )+ '''' end + ','+    case when (purchase_type is null ) then   '  null '  else + ''''+ convert(varchar(30) , purchase_type )+ '''' end + '   , ' + isnull(convert ( varchar (100) , packaging_code_id ),'null') + ',' + isnull(convert ( varchar (100) , age_groups_id ),'null') + ',' + isnull(convert ( varchar (100) , status ),'null') + ',    ' + isnull(convert ( varchar (100) , isdefault ),'null') + ','+    case when (mem_discount_criteria is null ) then   '  null '  else + ''''+ convert(varchar(30) , mem_discount_criteria )+ '''' end + ',' + isnull(convert ( varchar (100) , custom_discount ),'null') + ',    ' + isnull(convert ( varchar (100) , number_of_pieces ),'null') + ','+    case when (creation_date is null ) then   '  null '  else + ''''+ convert(varchar(30) , creation_date,121 )+ '''' end + ', '+    case when (product_thumbnail is null ) then   '  null '  else + ''''+ convert(varchar(30) , product_thumbnail )+ '''' end + ',   '+    case when (product_pic is null ) then   '  null '  else + ''''+ convert(varchar(30) , product_pic )+ '''' end + ', ' + isnull(convert ( varchar (100) , subcategory_id ),'null') + ',     '+    case when (cost_type is null ) then   '  null '  else + ''''+ convert(varchar(30) , cost_type )+ '''' end + ',  '+    case when (isuserdefine is null ) then   '  null '   else  convert(varchar(30) , isuserdefine )  end + ','+    case when (other_code is null ) then   '  null '  else + ''''+ convert(varchar(30) , other_code )+ '''' end + ',' + isnull(convert ( varchar (100) , pur_con_unit ),'null') + ',   ' + isnull(convert ( varchar (100) , pur_con_factor ),'null') + ','+    case when (tax_at_retail_price is null ) then   '  null '   else  convert(varchar(30) , tax_at_retail_price )  end + ',' + isnull(convert ( varchar (100) , sale_tax ),'null') + ',  '+    case when (barcode_print is null ) then   '  null '   else  convert(varchar(30) , barcode_print )  end + ',' + isnull(convert ( varchar (100) , vat ),'null') + ','+    case when (vat_type is null ) then   '  null '  else + ''''+ convert(varchar(30) , vat_type )+ '''' end + ',   '+    case when (floatingprice is null ) then   '  null '   else  convert(varchar(30) , floatingprice )  end + ',' + isnull(convert ( varchar (100) , currencyid ),'null') + ', ' + isnull(convert ( varchar (100) , salestaxcodeid ),'null') + ', ' + isnull(convert ( varchar (100) , enteredby ),'null') + ','+    case when (entereddate is null ) then   '  null '  else + ''''+ convert(varchar(30) , entereddate,121 )+ '''' end + ', ' + isnull(convert ( varchar (100) , editedby ),'null') + ', '+    case when (editeddate is null ) then   '  null '  else + ''''+ convert(varchar(30) , editeddate,121 )+ '''' end + ' , '+    case when (internalcomments is null ) then   '  null '  else + ''''+ replace(convert(varchar(30) , internalcomments ),'''','\\''')+ '''' end + ', '+    case when (allow_below_cost is null ) then   '  null '   else  convert(varchar(30) , allow_below_cost )  end + ','+    case when (allow_price_change is null ) then   '  null '   else  convert(varchar(30) , allow_price_change )  end + ',  '+    case when (iswebitem is null ) then   '  null '   else  convert(varchar(30) , iswebitem )  end + ' ,'+    case when (hscode is null ) then   '  null '  else + ''''+ convert(varchar(30) , hscode )+ '''' end + '," + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + ") ' from tbldefproducts where product_id  =  " + Conversions.ToString(item.ProductID) + " ";
					DataTable dataTable2 = new DALReports().GetDataTable(text, sqlTransaction);
					item.ActivityLog.SQLType = "INSERT";
					item.ActivityLog.TableName = "tblDefProducts";
					item.ActivityLog.SQL = Conversions.ToString(dataTable2.Rows[0][0]);
					item.ActivityLog.ShopID = -1;
					item.ActivityLog.Source = "Update Product info.";
					UtilityDAL.BuildSQLLogForWebstore(item.ActivityLog, sqlTransaction);
					if (blnAssortmentEnabled)
					{
						continue;
					}
					text = "  select   'replace into tblproductitem (product_item_id ,  product_id, size_id , avg_cost_price , customerskucode,combinition_id,customerskucode2,customerskucode3,customerskucode4,customerskucode5,candela_client_id )   values('+  convert(varchar(30) , product_item_id) + ', '+  convert(varchar(30) , product_id) + ','+  convert(varchar(30) , size_id) + ' , ' + isnull(convert ( varchar (100) , avg_cost_price ),'null') + ','+    case when (customerskucode is null ) then   '  null '  else + ''''+ convert(varchar(30) , customerskucode )+ '''' end + ',' + isnull(convert ( varchar (100) , combinition_id ),'null') + ','+    case when (customerskucode2 is null ) then   '  null '  else + ''''+ convert(varchar(30) , customerskucode2 )+ '''' end + ','+    case when (customerskucode3 is null ) then   '  null '  else + ''''+ convert(varchar(30) , customerskucode3 )+ '''' end + ', '+    case when (customerskucode4 is null ) then   '  null '  else + ''''+ convert(varchar(30) , customerskucode4 )+ '''' end + ', '+    case when (customerskucode5 is null ) then   '  null '  else + ''''+ convert(varchar(30) , customerskucode5 )+ '''' end + ' ," + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + " ) ' from tblproductitem where product_item_id  =  " + Conversions.ToString(item.ProductItemId) + "";
					DataTable dataTable3 = new DALReports().GetDataTable(text, sqlTransaction);
					item.ActivityLog.SQLType = "INSERT";
					item.ActivityLog.TableName = "tblProductItem";
					item.ActivityLog.SQL = Conversions.ToString(dataTable3.Rows[0][0]);
					item.ActivityLog.ShopID = -1;
					item.ActivityLog.Source = "Update Product info.";
					UtilityDAL.BuildSQLLogForWebstore(item.ActivityLog, sqlTransaction);
					string strSql2 = " Select product_price_id FROM tblDefProductPrice where product_item_id = " + Conversions.ToString(item.ProductItemId) + " ";
					DataTable dataTable4 = new DALReports().GetDataTable(strSql2, sqlTransaction);
					foreach (DataRow row in dataTable4.Rows)
					{
						text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat("  select   'replace into tbldefproductprice (product_price_id ,  product_price,start_date,end_date,readonly , product_item_id,candela_client_id )   values('+  convert(varchar(30) , product_price_id) + ',  ' + isnull(convert ( varchar (100) , product_price ),'null') + ', '+    case when (start_date is null ) then   '  null '  else + ''''+ convert(varchar(30) , start_date,121 )+ '''' end + ', '+    case when (end_date is null ) then   '  null '  else + ''''+ convert(varchar(30) , end_date,121 )+ '''' end + ','+    case when (readonly is null ) then   '  null '  else + ''''+ convert(varchar(30) , readonly )+ '''' end + ' ,'+  convert(varchar(30) , product_item_id) + ' ," + Conversions.ToString(global::Utility.Utility.gintWebStoreID), " ) '"), " from tbldefproductprice where product_price_id  =  "), row["product_price_id"]), ""));
						DataTable dataTable5 = new DALReports().GetDataTable(text, sqlTransaction);
						if (dataTable5 != null && dataTable5.Rows.Count > 0)
						{
							item.ActivityLog.SQLType = "INSERT";
							item.ActivityLog.TableName = "tblDefProductPrice";
							item.ActivityLog.SQL = Conversions.ToString(dataTable5.Rows[0][0]);
							item.ActivityLog.ShopID = -1;
							item.ActivityLog.Source = "Update Product info.";
							UtilityDAL.BuildSQLLogForWebstore(item.ActivityLog, sqlTransaction);
						}
					}
					string strSql3 = " Select discount_product_id FROM tblDefDiscountProducts where product_item_id = " + Conversions.ToString(item.ProductItemId) + " ";
					DataTable dataTable6 = new DALReports().GetDataTable(strSql3, sqlTransaction);
					foreach (DataRow row2 in dataTable6.Rows)
					{
						text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat("  select   'replace into tbldefdiscountproducts (discount_product_id , discount_id,discount,discount_type,product_item_id,disccategory,candela_client_id)   values('+  convert(varchar(30) , discount_product_id) + ','+  convert(varchar(30) , discount_id) + ' , ' + isnull(convert ( varchar (100) , discount ),'null') + ', '+    case when (discount_type is null ) then   '  null '  else + ''''+ convert(varchar(30) , discount_type )+ '''' end + ' ,'+  convert(varchar(30) , product_item_id) + ' , '+    case when (disccategory is null ) then   '  null '  else + ''''+ convert(varchar(30) , disccategory )+ '''' end + ' ," + Conversions.ToString(global::Utility.Utility.gintWebStoreID), ") '"), " from tbldefdiscountproducts where discount_product_id  =  "), row2["discount_product_id"]), ""));
						DataTable dataTable7 = new DALReports().GetDataTable(text, sqlTransaction);
						if (dataTable7 != null && dataTable7.Rows.Count > 0)
						{
							item.ActivityLog.SQLType = "INSERT";
							item.ActivityLog.TableName = "tblDefDiscountProducts";
							item.ActivityLog.SQL = Conversions.ToString(dataTable7.Rows[0][0]);
							item.ActivityLog.ShopID = -1;
							item.ActivityLog.Source = "Update Product info.";
							UtilityDAL.BuildSQLLogForWebstore(item.ActivityLog, sqlTransaction);
						}
					}
					string strSql4 = " Select shop_inventory_id FROM tblShopProductInventory where product_item_id = " + Conversions.ToString(item.ProductItemId) + " ";
					DataTable dataTable8 = new DALReports().GetDataTable(strSql4, sqlTransaction);
					foreach (DataRow row3 in dataTable8.Rows)
					{
						text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat("  select   'replace into tblshopproductinventory (shop_inventory_id ,shop_id,quantity,product_item_id,closing_inv,candela_client_id)   values('+  convert(varchar(30) , shop_inventory_id) + ','+  convert(varchar(30) , shop_id) + ' , ' + isnull(convert ( varchar (100) , quantity ),'null') + ', '+  convert(varchar(30) , product_item_id) + ' , ' + isnull(convert ( varchar (100) , closing_inv ),'null') + ' ," + Conversions.ToString(global::Utility.Utility.gintWebStoreID), ") '"), " from tblshopproductinventory where shop_inventory_id  =  "), row3["shop_inventory_id"]), ""));
						DataTable dataTable9 = new DALReports().GetDataTable(text, sqlTransaction);
						if (dataTable9 != null && dataTable9.Rows.Count > 0)
						{
							item.ActivityLog.SQLType = "INSERT";
							item.ActivityLog.TableName = "tblShopProductInventory";
							item.ActivityLog.SQL = Conversions.ToString(dataTable9.Rows[0][0]);
							item.ActivityLog.ShopID = -1;
							item.ActivityLog.Source = "Update Product info.";
							UtilityDAL.BuildSQLLogForWebstore(item.ActivityLog, sqlTransaction);
						}
					}
				}
				frmProgressBar_Dynamic2.lblStatus.Text = "Grid Filing completed";
				frmProgressBar_Dynamic2.Dispose();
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

	public bool UpdateAttribute(Product objProduct)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string commandText = "UPDATE tblProductAttribute SET  Attribute1ID = " + ((objProduct.Attribute1ID == 0) ? "NULL" : objProduct.Attribute1ID.ToString()) + ",  Attribute2ID = " + ((objProduct.Attribute2ID == 0) ? "NULL" : objProduct.Attribute2ID.ToString()) + ",  Attribute3ID = " + ((objProduct.Attribute3ID == 0) ? "NULL" : objProduct.Attribute3ID.ToString()) + ",  Attribute4ID = " + ((objProduct.Attribute4ID == 0) ? "NULL" : objProduct.Attribute4ID.ToString()) + ",  Attribute5ID = " + ((objProduct.Attribute5ID == 0) ? "NULL" : objProduct.Attribute5ID.ToString()) + ",  Attribute6ID = " + ((objProduct.Attribute6ID == 0) ? "NULL" : objProduct.Attribute6ID.ToString()) + ",  Attribute7ID = " + ((objProduct.Attribute7ID == 0) ? "NULL" : objProduct.Attribute7ID.ToString()) + ",  Attribute8ID = " + ((objProduct.Attribute8ID == 0) ? "NULL" : objProduct.Attribute8ID.ToString()) + ",  Attribute9ID = " + ((objProduct.Attribute9ID == 0) ? "NULL" : objProduct.Attribute9ID.ToString()) + ",  Attribute10ID = " + ((objProduct.Attribute10ID == 0) ? "NULL" : objProduct.Attribute10ID.ToString()) + ",  Attribute11ID = " + ((objProduct.Attribute11ID == 0) ? "NULL" : objProduct.Attribute11ID.ToString()) + ",  Attribute12ID = " + ((objProduct.Attribute12ID == 0) ? "NULL" : objProduct.Attribute12ID.ToString()) + ",  Attribute13ID = " + ((objProduct.Attribute13ID == 0) ? "NULL" : objProduct.Attribute13ID.ToString()) + ",  Attribute14ID = " + ((objProduct.Attribute14ID == 0) ? "NULL" : objProduct.Attribute14ID.ToString()) + ",  Attribute15ID = " + ((objProduct.Attribute15ID == 0) ? "NULL" : objProduct.Attribute15ID.ToString()) + ",  Attribute16ID = " + ((objProduct.Attribute16ID == 0) ? "NULL" : objProduct.Attribute16ID.ToString()) + ",  Attribute17ID = " + ((objProduct.Attribute17ID == 0) ? "NULL" : objProduct.Attribute17ID.ToString()) + ",  Attribute18ID = " + ((objProduct.Attribute18ID == 0) ? "NULL" : objProduct.Attribute18ID.ToString()) + ",  Attribute19ID = " + ((objProduct.Attribute19ID == 0) ? "NULL" : objProduct.Attribute19ID.ToString()) + ",  Attribute20ID = " + ((objProduct.Attribute20ID == 0) ? "NULL" : objProduct.Attribute20ID.ToString()) + ",  Attribute21ID = " + ((objProduct.Attribute21ID == 0) ? "NULL" : objProduct.Attribute21ID.ToString()) + ",  Attribute22ID = " + ((objProduct.Attribute22ID == 0) ? "NULL" : objProduct.Attribute22ID.ToString()) + ",  Attribute23ID = " + ((objProduct.Attribute23ID == 0) ? "NULL" : objProduct.Attribute23ID.ToString()) + ",  Attribute24ID = " + ((objProduct.Attribute24ID == 0) ? "NULL" : objProduct.Attribute24ID.ToString()) + ",  Attribute25ID = " + ((objProduct.Attribute25ID == 0) ? "NULL" : objProduct.Attribute25ID.ToString()) + ",  Attribute26ID = " + ((objProduct.Attribute26ID == 0) ? "NULL" : objProduct.Attribute26ID.ToString()) + ",  Attribute27ID = " + ((objProduct.Attribute27ID == 0) ? "NULL" : objProduct.Attribute27ID.ToString()) + ",  Attribute28ID = " + ((objProduct.Attribute28ID == 0) ? "NULL" : objProduct.Attribute28ID.ToString()) + ",  Attribute29ID = " + ((objProduct.Attribute29ID == 0) ? "NULL" : objProduct.Attribute29ID.ToString()) + ",  Attribute30ID = " + ((objProduct.Attribute30ID == 0) ? "NULL" : objProduct.Attribute30ID.ToString()) + "  WHERE productid = " + Conversions.ToString(objProduct.ProductID);
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected));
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

	public bool InsertAttribute(Product objProduct)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string commandText = "INSERT INTO tblProductAttribute (ProductID, Attribute1ID, Attribute2ID, Attribute3ID, Attribute4ID, Attribute5ID, Attribute6ID, Attribute7ID, Attribute8ID, Attribute9ID, Attribute10ID, Attribute11ID, Attribute12ID, Attribute13ID, Attribute14ID, Attribute15ID, Attribute16ID, Attribute17ID, Attribute18ID, Attribute19ID, Attribute20ID, Attribute21ID, Attribute22ID, Attribute23ID, Attribute24ID, Attribute25ID, Attribute26ID, Attribute27ID, Attribute28ID, Attribute29ID, Attribute30ID) VALUES (" + Conversions.ToString(objProduct.ProductID) + ", " + ((objProduct.Attribute1ID == 0) ? "NULL" : objProduct.Attribute1ID.ToString()) + ", " + ((objProduct.Attribute2ID == 0) ? "NULL" : objProduct.Attribute2ID.ToString()) + ", " + ((objProduct.Attribute3ID == 0) ? "NULL" : objProduct.Attribute3ID.ToString()) + ", " + ((objProduct.Attribute4ID == 0) ? "NULL" : objProduct.Attribute4ID.ToString()) + ", " + ((objProduct.Attribute5ID == 0) ? "NULL" : objProduct.Attribute5ID.ToString()) + ", " + ((objProduct.Attribute6ID == 0) ? "NULL" : objProduct.Attribute6ID.ToString()) + ", " + ((objProduct.Attribute7ID == 0) ? "NULL" : objProduct.Attribute7ID.ToString()) + ", " + ((objProduct.Attribute8ID == 0) ? "NULL" : objProduct.Attribute8ID.ToString()) + ", " + ((objProduct.Attribute9ID == 0) ? "NULL" : objProduct.Attribute9ID.ToString()) + ", " + ((objProduct.Attribute10ID == 0) ? "NULL" : objProduct.Attribute10ID.ToString()) + ", " + ((objProduct.Attribute11ID == 0) ? "NULL" : objProduct.Attribute11ID.ToString()) + ", " + ((objProduct.Attribute12ID == 0) ? "NULL" : objProduct.Attribute12ID.ToString()) + ", " + ((objProduct.Attribute13ID == 0) ? "NULL" : objProduct.Attribute13ID.ToString()) + ", " + ((objProduct.Attribute14ID == 0) ? "NULL" : objProduct.Attribute14ID.ToString()) + ", " + ((objProduct.Attribute15ID == 0) ? "NULL" : objProduct.Attribute15ID.ToString()) + ", " + ((objProduct.Attribute16ID == 0) ? "NULL" : objProduct.Attribute16ID.ToString()) + ", " + ((objProduct.Attribute17ID == 0) ? "NULL" : objProduct.Attribute17ID.ToString()) + ", " + ((objProduct.Attribute18ID == 0) ? "NULL" : objProduct.Attribute18ID.ToString()) + ", " + ((objProduct.Attribute19ID == 0) ? "NULL" : objProduct.Attribute19ID.ToString()) + ", " + ((objProduct.Attribute20ID == 0) ? "NULL" : objProduct.Attribute20ID.ToString()) + ", " + ((objProduct.Attribute21ID == 0) ? "NULL" : objProduct.Attribute21ID.ToString()) + ", " + ((objProduct.Attribute22ID == 0) ? "NULL" : objProduct.Attribute22ID.ToString()) + ", " + ((objProduct.Attribute23ID == 0) ? "NULL" : objProduct.Attribute23ID.ToString()) + ", " + ((objProduct.Attribute24ID == 0) ? "NULL" : objProduct.Attribute24ID.ToString()) + ", " + ((objProduct.Attribute25ID == 0) ? "NULL" : objProduct.Attribute25ID.ToString()) + ", " + ((objProduct.Attribute26ID == 0) ? "NULL" : objProduct.Attribute26ID.ToString()) + ", " + ((objProduct.Attribute27ID == 0) ? "NULL" : objProduct.Attribute27ID.ToString()) + ", " + ((objProduct.Attribute28ID == 0) ? "NULL" : objProduct.Attribute28ID.ToString()) + ", " + ((objProduct.Attribute29ID == 0) ? "NULL" : objProduct.Attribute29ID.ToString()) + ", " + ((objProduct.Attribute30ID == 0) ? "NULL" : objProduct.Attribute30ID.ToString()) + ")";
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected));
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
