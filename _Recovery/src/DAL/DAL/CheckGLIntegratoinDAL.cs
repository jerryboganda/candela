using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using Microsoft.VisualBasic.CompilerServices;

namespace DAL;
public class CheckGLIntegratoinDAL
{
	private DataTable MyCollection;

	private SqlDataAdapter objDA;

	private string strSQL;

	[DebuggerNonUserCode]
	public CheckGLIntegratoinDAL()
	{
	}

	public DataTable GLIntegratedShops()
	{
		strSQL = string.Empty;
		try
		{
			strSQL = "SELECT     tblDefShops.shop_id [Shop ID], '['+ tblDefShops.shop_code + '] ' + tblDefShops.shop_name [Shop Name], tblShopConfiguration.config_value [Config Value]  FROM         tblDefShops INNER JOIN tblShopConfiguration ON tblDefShops.shop_id = tblShopConfiguration.shop_id  WHERE tblShopConfiguration.config_name = 'isGLIntegratedforShop' and config_value = 'TRUE' order by tblDefShops.shop_id ";
			objDA = new SqlDataAdapter(strSQL, SQLHelper.CON_STR);
			MyCollection = new DataTable("GLIntegratedShops");
			objDA.Fill(MyCollection);
			return MyCollection;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		finally
		{
			objDA = null;
		}
	}

	public DataTable GLNonIntegratedShops()
	{
		strSQL = string.Empty;
		try
		{
			strSQL = "SELECT     tblDefShops.shop_id [Shop ID], '['+ tblDefShops.shop_code + '] ' + tblDefShops.shop_name [Shop Name], tblShopConfiguration.config_value [Config Value]  FROM         tblDefShops INNER JOIN tblShopConfiguration ON tblDefShops.shop_id = tblShopConfiguration.shop_id  WHERE tblShopConfiguration.config_name = 'isGLIntegratedforShop' and config_value = 'FALSE' order by tblDefShops.shop_id ";
			objDA = new SqlDataAdapter(strSQL, SQLHelper.CON_STR);
			MyCollection = new DataTable("GLNonIntegratedShops");
			objDA.Fill(MyCollection);
			return MyCollection;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		finally
		{
			objDA = null;
		}
	}

	public string ALLSupplierAccountsMapped()
	{
		strSQL = string.Empty;
		try
		{
			strSQL = "SELECT * FROM tblDefSuppliers WHERE gl_acc_supplier is null";
			objDA = new SqlDataAdapter(strSQL, SQLHelper.CON_STR);
			MyCollection = new DataTable("SupplierAccounts");
			objDA.Fill(MyCollection);
			if (MyCollection.Rows.Count > 0)
			{
				return "Problem Found";
			}
			return "Yes";
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		finally
		{
			objDA = null;
		}
	}

	public string ALLCustomersAccountsMapped()
	{
		strSQL = string.Empty;
		try
		{
			strSQL = "SELECT * FROM tblMemberInfo WHERE gl_acc_member is null";
			objDA = new SqlDataAdapter(strSQL, SQLHelper.CON_STR);
			MyCollection = new DataTable("CustomerAccounts");
			objDA.Fill(MyCollection);
			if (MyCollection.Rows.Count > 0)
			{
				return "Problem Found";
			}
			return "Yes";
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		finally
		{
			objDA = null;
		}
	}

	public DataTable ShopIntegration(int ShopID)
	{
		strSQL = string.Empty;
		try
		{
			strSQL = "SELECT * FROM tblShopConfiguration WHERE shop_id = " + Conversions.ToString(ShopID) + " AND Config_Name LIKE '%gl_%' AND config_name <> 'gl_acc_phy_audit_expense'";
			objDA = new SqlDataAdapter(strSQL, SQLHelper.CON_STR);
			MyCollection = new DataTable("ShopConfiguration");
			objDA.Fill(MyCollection);
			return MyCollection;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		finally
		{
			objDA = null;
		}
	}

	public string FinancialYearExist()
	{
		strSQL = string.Empty;
		try
		{
			strSQL = "SELECT * FROM tblGLDefFinancialYear WHERE getdate() >= start_date and getdate() <= end_date";
			objDA = new SqlDataAdapter(strSQL, SQLHelper.CON_STR);
			MyCollection = new DataTable("FinancialYear");
			objDA.Fill(MyCollection);
			if (MyCollection.Rows.Count == 1)
			{
				return "Yes";
			}
			if (MyCollection.Rows.Count > 1)
			{
				return "Duplicate";
			}
			return "Problem Found";
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public string FinancialYearStatus(int ShopID, string InvoiceNo)
	{
		strSQL = string.Empty;
		try
		{
			strSQL = "select status from tblGLDefFinancialYearStatus where financial_year_id =  (select TOP(1) Finiancial_Year_Id FROM tblGLVoucher where voucher_code COLLATE Arabic_CI_AS =   (SELECT  Voucher_Code1 FROM tblSupplierInvoice WHERE shop_id = '" + Conversions.ToString(ShopID) + "' AND Invoice_no = '" + InvoiceNo + "' ) )  AND location_id = (SELECT config_value from tblRCMSConfiguration where config_name = 'gl_location_code') ";
			objDA = new SqlDataAdapter(strSQL, SQLHelper.CON_STR);
			MyCollection = new DataTable("FinancialYearStatus");
			objDA.Fill(MyCollection);
			if (MyCollection.Rows.Count == 1)
			{
				return MyCollection.Rows[0]["status"].ToString();
			}
			if (MyCollection.Rows.Count >= 1)
			{
				return "Duplicate";
			}
			return "Not Exist";
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public string IsDuplicateVouchers(int ShopID, string InvoiceNo)
	{
		strSQL = string.Empty;
		try
		{
			strSQL = "select * from tblGLVoucher where voucher_code COLLATE Arabic_CI_AS =   (SELECT  Voucher_Code1 FROM tblSupplierInvoice WHERE shop_id = '" + Conversions.ToString(ShopID) + "' AND Invoice_no = '" + InvoiceNo + "') ";
			objDA = new SqlDataAdapter(strSQL, SQLHelper.CON_STR);
			MyCollection = new DataTable("FinancialYearStatus");
			objDA.Fill(MyCollection);
			if (MyCollection.Rows.Count == 1)
			{
				strSQL = string.Empty;
				strSQL = "select * from tblGLVoucher where voucher_code COLLATE Arabic_CI_AS =   (SELECT  Voucher_Code2 FROM tblSupplierInvoice WHERE shop_id = '" + Conversions.ToString(ShopID) + "' AND Invoice_no = '" + InvoiceNo + "') ";
				objDA = new SqlDataAdapter(strSQL, SQLHelper.CON_STR);
				MyCollection = new DataTable("FinancialYearStatus");
				objDA.Fill(MyCollection);
				if (MyCollection.Rows.Count < 2)
				{
					return "No";
				}
				return "Yes";
			}
			if (MyCollection.Rows.Count > 1)
			{
				return "Yes";
			}
			return "Not Exist";
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public string GetSupplierID(int ShopID, string InvoiceNo)
	{
		strSQL = string.Empty;
		try
		{
			strSQL = "select Supplier_Id from tblSupplierInvoice where invoice_no = '" + InvoiceNo + "' and shop_id = '" + Conversions.ToString(ShopID) + "'";
			objDA = new SqlDataAdapter(strSQL, SQLHelper.CON_STR);
			MyCollection = new DataTable("FinancialYearStatus");
			objDA.Fill(MyCollection);
			if (MyCollection.Rows.Count == 1)
			{
				return MyCollection.Rows[0]["Supplier_Id"].ToString();
			}
			return "Error";
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public string LineItemsIntegration()
	{
		strSQL = string.Empty;
		try
		{
			strSQL = "SELECT * FROM tblDefLineItems WHERE (gl_acc_LineItem IS NULL) OR  (gl_acc_LineItem = '0')";
			objDA = new SqlDataAdapter(strSQL, SQLHelper.CON_STR);
			MyCollection = new DataTable("FinancialYearStatus");
			objDA.Fill(MyCollection);
			if (MyCollection.Rows.Count > 0)
			{
				return "Problem Found";
			}
			return "Yes";
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}
}
