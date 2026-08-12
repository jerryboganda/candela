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
public class SupplierDAL
{
	[DebuggerNonUserCode]
	public SupplierDAL()
	{
	}

	public bool IsValidateForSave(Supplier objSupplier)
	{
		try
		{
			string commandText = "SELECT     supplier_id  , field_name FROM         tblDefSuppliers  WHERE field_name = N'" + objSupplier.SupplierName.Replace("'", "''") + "' AND supplier_id <> '" + Conversions.ToString(objSupplier.SupplierID) + "'";
			using SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			if (!sqlDataReader.HasRows)
			{
				commandText = "SELECT     field_name, field_code FROM         tblDefSuppliers  WHERE field_code = N'" + objSupplier.SupplierCode.Replace("'", "''") + "'  AND supplier_id <> '" + Conversions.ToString(objSupplier.SupplierID) + "'";
				using SqlDataReader sqlDataReader2 = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
				if (sqlDataReader2.HasRows)
				{
					throw new Exception(global::Utility.Utility.gstrMsgDuplicateCode);
				}
			}
			else if (sqlDataReader.HasRows)
			{
				throw new Exception(global::Utility.Utility.gstrMsgDuplicateName);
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

	public bool IsValidateForDelete(Supplier objSupplier)
	{
		try
		{
			string commandText = "SELECT     *   FROM         tblDefProducts  WHERE supplier_id = '" + Conversions.ToString(objSupplier.SupplierID) + "'";
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader.HasRows)
				{
					throw new Exception(global::Utility.Utility.gstrMsgDependentRecordExist + " (tblDefProducts)");
				}
			}
			if (!CommonDAL.CheckDefaultValueForLineItem("supplier_id", objSupplier.SupplierID))
			{
				throw new Exception(global::Utility.Utility.gstrMsgDefaultValueForLineItem);
			}
			commandText = "SELECT     *   FROM         tblPurchaseOrders  WHERE supplier_id = '" + Conversions.ToString(objSupplier.SupplierID) + "'";
			using (SqlDataReader sqlDataReader2 = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader2.HasRows)
				{
					throw new Exception(global::Utility.Utility.gstrMsgDependentRecordExist + " (tblPurchaseOrders)");
				}
			}
			commandText = "SELECT     *   FROM         tblPurchaseOrdersHold  WHERE supplier_id = '" + Conversions.ToString(objSupplier.SupplierID) + "'";
			using (SqlDataReader sqlDataReader3 = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader3.HasRows)
				{
					throw new Exception(global::Utility.Utility.gstrMsgDependentRecordExist + " (tblPurchaseOrdersHold)");
				}
			}
			commandText = "SELECT     *   FROM         tblSupplierInvoiceHold  WHERE supplier_id = '" + Conversions.ToString(objSupplier.SupplierID) + "'";
			using (SqlDataReader sqlDataReader4 = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader4.HasRows)
				{
					throw new Exception(global::Utility.Utility.gstrMsgDependentRecordExist + " (tblSupplierInvoiceHold)");
				}
			}
			commandText = "SELECT     *   FROM         tblSupplierAccounts  WHERE supplier_id = '" + Conversions.ToString(objSupplier.SupplierID) + "'";
			using (SqlDataReader sqlDataReader5 = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader5.HasRows)
				{
					throw new Exception(global::Utility.Utility.gstrMsgDependentRecordExist + " (tblSupplierAccounts)");
				}
			}
			commandText = "SELECT     *   FROM         tblSuppPurchaseReturn  WHERE supplier_id = '" + Conversions.ToString(objSupplier.SupplierID) + "'";
			using (SqlDataReader sqlDataReader6 = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader6.HasRows)
				{
					throw new Exception(global::Utility.Utility.gstrMsgDependentRecordExist + " (tblSuppPurchaseReturn)");
				}
			}
			commandText = "SELECT     *   FROM         tblSupplierPayments  WHERE supplier_id = '" + Conversions.ToString(objSupplier.SupplierID) + "'";
			using (SqlDataReader sqlDataReader7 = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader7.HasRows)
				{
					throw new Exception(global::Utility.Utility.gstrMsgDependentRecordExist + " (tblSupplierPayments)");
				}
			}
			commandText = "SELECT     *   FROM         tblSupplierProductPrices  WHERE supplier_id = '" + Conversions.ToString(objSupplier.SupplierID) + "'";
			using (SqlDataReader sqlDataReader8 = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader8.HasRows)
				{
					throw new Exception(global::Utility.Utility.gstrMsgDependentRecordExist + " (blSupplierProductsPrice)");
				}
			}
			commandText = "SELECT     *   FROM         tblSupplierReceipt  WHERE supplier_id = '" + Conversions.ToString(objSupplier.SupplierID) + "'";
			using (SqlDataReader sqlDataReader9 = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader9.HasRows)
				{
					throw new Exception(global::Utility.Utility.gstrMsgDependentRecordExist + " (tblSupplierReceipt)");
				}
			}
			commandText = "SELECT     *   FROM         tblSupplierInvoice  WHERE supplier_id = '" + Conversions.ToString(objSupplier.SupplierID) + "' AND invoice_no <> 'ClosingInv'";
			using (SqlDataReader sqlDataReader10 = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader10.HasRows)
				{
					throw new Exception(global::Utility.Utility.gstrMsgDependentRecordExist + " (tblSupplierInvoice)");
				}
			}
			commandText = "SELECT * FROM tblDefSuppliers where  main_supp =" + Conversions.ToString(objSupplier.SupplierID);
			using (SqlDataReader sqlDataReader11 = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader11.HasRows)
				{
					throw new Exception("This supplier cannot be deleted because it is used as main supplier aganist a sub supplier.");
				}
			}
			commandText = "select config_value from tblrcmsconfiguration where config_name in ('AssemblySupplierID') and config_value = " + Conversions.ToString(objSupplier.SupplierID);
			using (SqlDataReader sqlDataReader12 = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader12.HasRows)
				{
					throw new Exception("This record cannot be deleted because it is mapped as assembly supplier on system configuration");
				}
			}
			commandText = "select config_value from tblrcmsconfiguration where config_name in ('OpeningStockSupplier') and config_value = " + Conversions.ToString(objSupplier.SupplierID);
			using (SqlDataReader sqlDataReader13 = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader13.HasRows)
				{
					throw new Exception("This record cannot be deleted because it is mapped as opening stock supplier on system configuration");
				}
			}
			commandText = "select config_value from tblrcmsconfiguration where config_name in ('Talk_Time_Supplier') and config_value = " + Conversions.ToString(objSupplier.SupplierID);
			using (SqlDataReader sqlDataReader14 = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader14.HasRows)
				{
					throw new Exception("This record cannot be deleted because it is mapped as talk-time supplier on system configuration");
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

	public bool Add(Supplier objSupplier, DataTable Dt = null)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(" Insert Into [tblDefSuppliers]([field_name],[field_code],[phone1],[phone2],[mobile] ,[EMail] ,[fax] ,[address],[sort_order] ,[comments],[READONLY],[Contact_Person],[Supplier_NTN],[supplier_City],[gl_acc_supplier],[ThirdPrtyIntg],[end_date], EnteredBy, EnteredDate,GST_Reg_No,Company_Name,Supp_Region,Buss_Reg_No,Lead_Time,Credit_limit,MOA,Terms,Remarks,Return_Policy,Is_Sub_Supp,Cmb_Po_To_Main,main_supp,Credit_Days,AdvanceTax_Acc_Supplier,Shop_ID,WithHoldingTax_Perc) VALUES ( N'" + objSupplier.SupplierName.Trim().Replace("'", "''"), "', N'"), objSupplier.SupplierCode.Trim().Replace("'", "''")), "', '"), objSupplier.Phone1.Trim().Replace("'", "''")), "', '"), objSupplier.Phone2.Trim().Replace("'", "''")), "', "), "'"), objSupplier.Mobile.Trim().Replace("'", "''")), "',N'"), objSupplier.EMail.Trim().Replace("'", "''")), "', '"), objSupplier.Fax.Trim().Replace("'", "''")), "', N'"), objSupplier.Address.Trim().Replace("'", "''")), "', "), "NULL,N'"), objSupplier.Comments.Trim().Replace("'", "''")), "' ,  '"), Interaction.IIf(objSupplier.IsReadOnly, "ReadOnly", "")), "'"), ", N'"), objSupplier.ContactPerson.Trim().Replace("'", "''")), "', '"), objSupplier.SupplierNTN.Trim().Replace("'", "''")), "', "), "N'"), objSupplier.SupplierCity.CityName.Trim().Replace("'", "''")), "', "), Interaction.IIf(objSupplier.SupplierGLAccount.ID == 0, "Null", objSupplier.SupplierGLAccount.ID)), ",N'"), objSupplier.ThirdPartyIntg.Trim().Replace("'", "''")), "',"));
			text = (objSupplier.EndDate.HasValue ? (text + "'" + objSupplier.EndDate.Value.ToString("yyyy-MM-dd") + "'") : (text + "NULL"));
			text = text + "," + Conversions.ToString(objSupplier.EnteredBy) + ", GetDate() ";
			text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(text, Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(",'" + objSupplier.GST_Reg_No.Trim().Replace("'", "''"), "','"), objSupplier.Company_Name.Trim().Replace("'", "''")), "','"), Conversions.ToString(objSupplier.Supp_Region)), "','"), objSupplier.Buss_Reg_No.Trim().Replace("'", "''")), "','"), objSupplier.Lead_Time.Trim().Replace("'", "''")), "',"), Conversions.ToString(objSupplier.Credit_limit)), ","), Conversions.ToString(objSupplier.MOA)), ",'"), objSupplier.Terms.Trim().Replace("'", "''")), "','"), objSupplier.Remarks.Trim().Replace("'", "''")), "','"), objSupplier.Return_Policy.Trim().Replace("'", "''")), "','"), Conversions.ToString(objSupplier.Is_Sub_Supp)), "','"), Conversions.ToString(objSupplier.Cmb_Po_To_Main)), "',"), Conversions.ToString(objSupplier.main_supp)), ","), Conversions.ToString(objSupplier.Credit_Days)), ","), Interaction.IIf(objSupplier.AdvanceTaxGLAccount.ID == 0, "Null", objSupplier.AdvanceTaxGLAccount.ID)), ","), objSupplier.ShopID), ","), objSupplier.HoldingTaxPerc), "")));
			text += " ) Select Ident_Current('tblDefSuppliers')";
			objSupplier.SupplierID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null)));
			text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(" Insert Into [tblDefSuppliers]([Supplier_ID],[field_name],[field_code],[phone1],[phone2],[mobile] ,[EMail] ,[fax] ,[address],[sort_order] ,[comments],[READONLY],[Contact_Person],[Supplier_NTN],[supplier_City],[gl_acc_supplier],[ThirdPrtyIntg],[end_date], EnteredBy, EnteredDate,GST_Reg_No,Company_Name,Supp_Region,Buss_Reg_No,Lead_Time,Credit_limit,MOA,Terms,Remarks,Return_Policy,Is_Sub_Supp,Cmb_Po_To_Main,main_supp,Credit_Days,AdvanceTax_Acc_Supplier,Shop_ID,WithHoldingTax_Perc) VALUES (" + Conversions.ToString(objSupplier.SupplierID), ", N'"), objSupplier.SupplierName.Trim().Replace("'", "''")), "', N'"), objSupplier.SupplierCode.Trim().Replace("'", "''")), "', '"), objSupplier.Phone1.Trim().Replace("'", "''")), "', '"), objSupplier.Phone2.Trim().Replace("'", "''")), "', "), "'"), objSupplier.Mobile.Trim().Replace("'", "''")), "',N'"), objSupplier.EMail.Trim().Replace("'", "''")), "', '"), objSupplier.Fax.Trim().Replace("'", "''")), "', N'"), objSupplier.Address.Trim().Replace("'", "''")), "', "), "NULL,N'"), objSupplier.Comments.Trim().Replace("'", "''")), "' ,  '"), Interaction.IIf(objSupplier.IsReadOnly, "ReadOnly", "")), "'"), ", N'"), objSupplier.ContactPerson.Trim().Replace("'", "''")), "', '"), objSupplier.SupplierNTN.Trim().Replace("'", "''")), "', "), "N'"), objSupplier.SupplierCity.CityName.Trim().Replace("'", "''")), "', "), Interaction.IIf(objSupplier.SupplierGLAccount.ID == 0, "Null", objSupplier.SupplierGLAccount.ID)), ",N'"), objSupplier.ThirdPartyIntg.Trim().Replace("'", "''")), "',"));
			text = (objSupplier.EndDate.HasValue ? (text + "'" + objSupplier.EndDate.Value.ToString("yyyy-MM-dd") + "'") : (text + "NULL"));
			text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(text, Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("," + Conversions.ToString(objSupplier.EnteredBy), ", GetDate(),'"), objSupplier.GST_Reg_No.Trim().Replace("'", "''")), "','"), objSupplier.Company_Name.Trim().Replace("'", "''")), "','"), Conversions.ToString(objSupplier.Supp_Region)), "','"), objSupplier.Buss_Reg_No.Trim().Replace("'", "''")), "','"), objSupplier.Lead_Time.Trim().Replace("'", "''")), "',"), Conversions.ToString(objSupplier.Credit_limit)), ","), Conversions.ToString(objSupplier.MOA)), ",'"), objSupplier.Terms.Trim().Replace("'", "''")), "','"), objSupplier.Remarks.Trim().Replace("'", "''")), "','"), objSupplier.Return_Policy.Trim().Replace("'", "''")), "','"), Conversions.ToString(objSupplier.Is_Sub_Supp)), "','"), Conversions.ToString(objSupplier.Cmb_Po_To_Main)), "',"), Conversions.ToString(objSupplier.main_supp)), ","), Conversions.ToString(objSupplier.Credit_Days)), ","), Interaction.IIf(objSupplier.AdvanceTaxGLAccount.ID == 0, "Null", objSupplier.AdvanceTaxGLAccount.ID)), ","), objSupplier.ShopID), ","), objSupplier.HoldingTaxPerc), ")")));
			objSupplier.ActivityLog.SQLType = "INSERT";
			objSupplier.ActivityLog.TableName = "tblDefSuppliers";
			objSupplier.ActivityLog.SQL = text;
			objSupplier.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objSupplier.ActivityLog, sqlTransaction);
			DateTime dateTime = Conversions.ToDate(objSupplier.OpeningDate.ToString("yyyy-MM-dd"));
			text = "insert into tblSupplierClosingBalance (supplier_id, closing_date, closing_balance,user_id ) values (" + Conversions.ToString(objSupplier.SupplierID) + ",'" + Strings.Format(dateTime, "yyyy-MM-dd") + "' ," + Conversions.ToString(objSupplier.OpeningBalance) + ",'" + Conversions.ToString(objSupplier.ActivityLog.UserID) + "') Select Ident_Current('tblSupplierClosingBalance')";
			int num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null));
			text = "insert into tblSupplierClosingBalance (closing_id,supplier_id, closing_date, closing_balance,user_id ) values (" + Conversions.ToString(num) + "," + Conversions.ToString(objSupplier.SupplierID) + ",'" + Strings.Format(dateTime, "yyyy-MM-dd") + "' ," + Conversions.ToString(objSupplier.OpeningBalance) + ",'" + Conversions.ToString(objSupplier.ActivityLog.UserID) + "') ";
			objSupplier.ActivityLog.SQLType = "INSERT";
			objSupplier.ActivityLog.TableName = "tblSupplierClosingBalance";
			objSupplier.ActivityLog.SQL = text;
			objSupplier.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objSupplier.ActivityLog, sqlTransaction);
			text = "SELECT  closing_date From tblSupplierClosingBalance WHERE (supplier_id = '" + Conversions.ToString(objSupplier.SupplierID) + "')";
			if (new DALReports().GetDataTable(text, sqlTransaction).Rows.Count == 1)
			{
				new SupplierAccountClosingDAL().SaveDummyInvoice(dateTime, global::Utility.Utility.gintFirstWareHouseShopID, objSupplier.SupplierID, objSupplier.OpeningBalance, objSupplier.ActivityLog, sqlTransaction);
			}
			if (Conversions.ToBoolean(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("integrated_with_gl"), "f")) && Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("IsAutoCreateCusSuppinGL")))
			{
				SaveSupplierInGL(ref objSupplier, sqlTransaction);
				MapSupplier(ref objSupplier, sqlTransaction);
			}
			if (Dt != null)
			{
				SavePersonInCharge(sqlTransaction, Dt, objSupplier.SupplierID);
			}
			objSupplier.ActivityLog.FormAction = "Save";
			objSupplier.ActivityLog.LogRef = Conversions.ToString(objSupplier.SupplierID);
			objSupplier.ActivityLog.RefType = "Supplier ID";
			UtilityDAL.BuildActivityLog(objSupplier.ActivityLog, sqlTransaction);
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

	public bool Update(Supplier objSupplier, DataTable dt = null)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("UPDATE tblDefSuppliers SET  field_name = N'" + objSupplier.SupplierName.Trim().Replace("'", "''"), "', "), " field_code = N'"), objSupplier.SupplierCode.Trim().Replace("'", "''")), "', "), " Mobile = '"), objSupplier.Mobile.Trim().Replace("'", "''")), "' , "), " EMail = N'"), objSupplier.EMail.Trim().Replace("'", "''")), "' , "), " Fax = '"), objSupplier.Fax.Trim().Replace("'", "''")), "' , "), " Address = N'"), objSupplier.Address.Trim().Replace("'", "''")), "' , "), " sort_order =  NULL ,  "), " comments = N'"), objSupplier.Comments.Trim().Replace("'", "''")), "',  "), " readonly = '"), Interaction.IIf(objSupplier.IsReadOnly, "ReadOnly", "")), "' , "), " Contact_Person = N'"), objSupplier.ContactPerson.Trim().Replace("'", "''")), "',  "), " Supplier_NTN =  '"), objSupplier.SupplierNTN.Trim().Replace("'", "''")), "',  "), " Supplier_City = N'"), objSupplier.SupplierCity.CityName.Trim().Replace("'", "''")), "',  "), " Phone1 = '"), objSupplier.Phone1.Trim().Replace("'", "''")), "',  "), " Phone2 = '"), objSupplier.Phone2.Trim().Replace("'", "''")), "' , "), " ThirdPrtyIntg ='"), objSupplier.ThirdPartyIntg.Trim().Replace("'", "''")), "',"), " Shop_ID ='"), objSupplier.ShopID), "',"), " WithHoldingTax_Perc ='"), objSupplier.HoldingTaxPerc), "',"));
			text = (objSupplier.EndDate.HasValue ? (text + "end_date = '" + objSupplier.EndDate.Value.ToString("yyyy-MM-dd") + "'") : (text + "end_date =NULL "));
			text = text + ",GST_Reg_No='" + objSupplier.GST_Reg_No.Trim().Replace("'", "''") + "' ";
			text = text + ",Company_Name='" + objSupplier.Company_Name.Trim().Replace("'", "''") + "' ";
			text = text + ",Supp_Region='" + Conversions.ToString(objSupplier.Supp_Region) + "'";
			text = text + ",Buss_Reg_No='" + objSupplier.Buss_Reg_No.Trim().Replace("'", "''") + "'";
			text = text + ",Lead_Time='" + objSupplier.Lead_Time.Trim().Replace("'", "''") + "'";
			text = text + ",Credit_limit='" + Conversions.ToString(objSupplier.Credit_limit) + "'";
			text = text + ",MOA='" + Conversions.ToString(objSupplier.MOA) + "'";
			text = text + ",Terms='" + objSupplier.Terms.Trim().Replace("'", "''") + "'";
			text = text + ",Remarks='" + objSupplier.Remarks.Trim().Replace("'", "''") + "'";
			text = text + ",Return_Policy='" + objSupplier.Return_Policy.Trim().Replace("'", "''") + "'";
			text = text + ",Is_Sub_Supp='" + Conversions.ToString(objSupplier.Is_Sub_Supp) + "'";
			text = text + ",Cmb_Po_To_Main='" + Conversions.ToString(objSupplier.Cmb_Po_To_Main) + "'";
			text = text + ",main_supp='" + Conversions.ToString(objSupplier.main_supp) + "'";
			if (dt != null)
			{
				SavePersonInCharge(sqlTransaction, dt, objSupplier.SupplierID);
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("integrated_with_gl"), "f"), "1", TextCompare: true) == 0)
			{
				text = text + ", GL_Acc_Supplier = " + Conversions.ToString(objSupplier.SupplierGLAccount.ID) + "";
			}
			text = text + ", EditedBy= " + Conversions.ToString(objSupplier.EditedBy) + " , EditedDate= GetDate()";
			text = text + ", Credit_Days=" + Conversions.ToString(objSupplier.Credit_Days) + "";
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("integrated_with_gl"), "f"), "1", TextCompare: true) == 0)
			{
				text = text + ", AdvanceTax_Acc_Supplier = " + Conversions.ToString(objSupplier.AdvanceTaxGLAccount.ID) + "";
			}
			text = text + " WHERE Supplier_ID = " + Conversions.ToString(objSupplier.SupplierID);
			string commandText = text;
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected));
			objSupplier.ActivityLog.SQLType = "UPDATE";
			objSupplier.ActivityLog.TableName = "tblDefSuppliers";
			objSupplier.ActivityLog.SQL = text;
			objSupplier.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objSupplier.ActivityLog, sqlTransaction);
			if (Conversions.ToBoolean(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("integrated_with_gl"), "f")) && Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("IsAutoCreateCusSuppinGL")))
			{
				UpdateSupplierInGL(ref objSupplier, sqlTransaction);
			}
			objSupplier.ActivityLog.FormAction = "Update";
			objSupplier.ActivityLog.LogRef = Conversions.ToString(objSupplier.SupplierID);
			objSupplier.ActivityLog.RefType = "Supplier ID";
			UtilityDAL.BuildActivityLog(objSupplier.ActivityLog, sqlTransaction);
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

	public bool Deleted(Supplier objSupplier)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			if (Conversions.ToBoolean(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("integrated_with_gl"), "f")) && Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("IsAutoCreateCusSuppinGL")))
			{
				DeleteSupplierFromGL(ref objSupplier, sqlTransaction);
			}
			string text = "DELETE FROM tblSupplierClosingBalance  WHERE  Supplier_ID = " + Conversions.ToString(objSupplier.SupplierID);
			string commandText = text;
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
			objSupplier.ActivityLog.SQLType = "DELETE";
			objSupplier.ActivityLog.TableName = "tblSupplierClosingBalance";
			objSupplier.ActivityLog.SQL = text;
			objSupplier.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objSupplier.ActivityLog, sqlTransaction);
			text = "DELETE FROM tblSupplierInvoice  WHERE invoice_no = 'ClosingInv' AND Supplier_ID = " + Conversions.ToString(objSupplier.SupplierID);
			string commandText2 = text;
			RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected);
			objSupplier.ActivityLog.SQLType = "DELETE";
			objSupplier.ActivityLog.TableName = "tblSupplierInvoice";
			objSupplier.ActivityLog.SQL = text;
			objSupplier.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objSupplier.ActivityLog, sqlTransaction);
			text = "DELETE FROM tblpersonInCharge  WHERE  SupplierID = " + Conversions.ToString(objSupplier.SupplierID);
			string commandText3 = text;
			RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText3, null, ref RecrodAffected);
			objSupplier.ActivityLog.SQLType = "DELETE";
			objSupplier.ActivityLog.TableName = "tblpersonInCharge";
			objSupplier.ActivityLog.SQL = text;
			objSupplier.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objSupplier.ActivityLog, sqlTransaction);
			objSupplier.ActivityLog.SQLType = "DELETE";
			objSupplier.ActivityLog.TableName = "tblpersonInCharge";
			objSupplier.ActivityLog.SQL = text;
			objSupplier.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objSupplier.ActivityLog, sqlTransaction);
			text = "DELETE FROM tblDefSuppliers  WHERE Supplier_ID = " + Conversions.ToString(objSupplier.SupplierID);
			string commandText4 = text;
			RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText4, null, ref RecrodAffected));
			objSupplier.ActivityLog.SQLType = "DELETE";
			objSupplier.ActivityLog.TableName = "tblDefSuppliers";
			objSupplier.ActivityLog.SQL = text;
			objSupplier.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objSupplier.ActivityLog, sqlTransaction);
			objSupplier.ActivityLog.FormAction = "Delete";
			objSupplier.ActivityLog.LogRef = Conversions.ToString(objSupplier.SupplierID);
			objSupplier.ActivityLog.RefType = "Supplier ID";
			UtilityDAL.BuildActivityLog(objSupplier.ActivityLog, sqlTransaction);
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

	public DataTable GetAll(string strCondition = "")
	{
		try
		{
			string text = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("integrated_with_gl"), "f"), "1", TextCompare: true) != 0) ? " SELECT     a.supplier_id AS [Supplier ID], a.field_name AS [Supplier Name], a.field_code AS [Supplier Code], a.phone1 AS [Phone 1], a.phone2 AS [Phone 2], a.mobile AS Mobile, a.EMail as EMail, a.fax AS Fax, a.address AS Address, a.READONLY AS [Read Only], a.sort_order AS [Sort Order], a.comments AS Comments, a.Contact_Person AS [Contact Person], a.Supplier_NTN AS [Supplier NTN], a.gl_acc_supplier [Supplier GL Account ID], a.supplier_City AS [Supplier City], a.end_date, a.ThirdPrtyIntg,   '' AS [Supplier GL Account Code],  isnull(a.Credit_Days,0) [Credit Days],  EnteredUser.user_name AS [Entered By], a.EnteredDate, EditedUser.user_name AS [Edited By], a.EditedDate,a.GST_Reg_No,a.Company_Name,a.Supp_Region,a.Buss_Reg_No,a.Lead_Time,a.Credit_limit,a.MOA,a.Terms,a.Remarks,a.Return_Policy,isnull(a.Is_Sub_Supp,0) as [Is Sub Supplier],a.Cmb_Po_To_Main,a.main_supp   ,'' AS [Supplier Advance Tax GL Account Code] , a.AdvanceTax_Acc_Supplier AS [Supplier Advance Tax GL Account ID],a.Shop_ID AS [Shop_ID],d.shop_name AS [Shop],a.WithHoldingTax_Perc AS [Withholding Tax (%)] FROM         tblDefSuppliers a   LEFT OUTER JOIN tblsecurityuser EnteredUser on EnteredUser.user_id = a.enteredby  LEFT OUTER JOIN tblsecurityuser EditedUser on EditedUser.user_id = a.editedby  LEFT OUTER JOIN dbo.tblDefShops AS d ON a.Shop_ID = d.Shop_id " : "SELECT     TOP (100) PERCENT a.supplier_id AS [Supplier ID], a.field_name AS [Supplier Name], a.field_code AS [Supplier Code], a.phone1 AS [Phone 1],  a.phone2 AS [Phone 2], a.mobile AS Mobile, a.EMail, a.fax AS Fax, a.address AS Address, a.READONLY AS [Read Only], a.sort_order AS [Sort Order],  a.comments AS Comments, a.Contact_Person AS [Contact Person], a.Supplier_NTN AS [Supplier NTN], a.gl_acc_supplier AS [Supplier GL Account ID],  a.supplier_City AS [Supplier City], a.end_date,a.ThirdPrtyIntg, b.detail_code AS [Supplier GL Account Code],  isnull(a.Credit_Days,0) AS [Credit Days],  EnteredUser.user_name AS [Entered By],a.EnteredDate, EditedUser.user_name AS [Edited By],a.EditedDate,a.GST_Reg_No,a.Company_Name,a.Supp_Region,a.Buss_Reg_No,a.Lead_Time,a.Credit_limit,a.MOA,a.Terms,a.Remarks,a.Return_Policy,isnull(a.Is_Sub_Supp,0) as [Is Sub Supplier] ,a.Cmb_Po_To_Main,a.main_supp, c.detail_code AS [Supplier Advance Tax GL Account Code] , a.AdvanceTax_Acc_Supplier AS [Supplier Advance Tax GL Account ID],a.Shop_ID AS [Shop_ID],d.shop_name AS [Shop],a.WithHoldingTax_Perc AS [Withholding Tax (%)]  FROM         dbo.tblDefSuppliers AS a LEFT OUTER JOIN  dbo.tblGlCOAMainSubSubDetail AS b ON a.gl_acc_supplier = b.coa_detail_id  LEFT OUTER JOIN tblsecurityuser EnteredUser on EnteredUser.user_id = a.enteredby  LEFT OUTER JOIN tblsecurityuser EditedUser on EditedUser.user_id = a.editedby  LEFT OUTER JOIN dbo.tblDefShops AS d ON a.Shop_ID = d.Shop_id  LEFT OUTER JOIN dbo.tblGlCOAMainSubSubDetail AS c ON a.AdvanceTax_Acc_Supplier = c.coa_detail_id ");
			if (Conversions.ToDouble(global::Utility.Utility.gobjUserGroup) == 3.0)
			{
				string strSql = "Select supplier_id from tbldefsuppliers where isnull(shop_id,0) = " + Conversions.ToString(global::Utility.Utility.gobjUserShopID);
				DataRow dataRow = new DALReports().ReturnDataRow(strSql);
				if (dataRow != null)
				{
					text = text + " Where a.shop_id = " + Conversions.ToString(global::Utility.Utility.gobjUserShopID);
				}
			}
			text += " ORDER BY [Sort Order], [Supplier Name] ";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(text, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetSupplierList.ToString());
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

	public DataTable GetAllSub(string strCondition = "")
	{
		try
		{
			string text = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("integrated_with_gl"), "f"), "1", TextCompare: true) != 0) ? " SELECT     a.supplier_id AS [Supplier ID], a.field_name AS [Supplier Name], a.field_code AS [Supplier Code], a.phone1 AS [Phone 1], a.phone2 AS [Phone 2], a.mobile AS Mobile, a.EMail as EMail, a.fax AS Fax, a.address AS Address, a.READONLY AS [Read Only], a.sort_order AS [Sort Order], a.comments AS Comments, a.Contact_Person AS [Contact Person], a.Supplier_NTN AS [Supplier NTN], a.gl_acc_supplier [Supplier GL Account ID], a.supplier_City AS [Supplier City], a.end_date, a.ThirdPrtyIntg,   '' AS [Supplier GL Account Code],  EnteredUser.user_name AS [Entered By],EnteredDate, EditedUser.user_name AS [Edited By],EditedDate,a.GST_Reg_No,a.Company_Name,a.Supp_Region,a.Buss_Reg_No,a.Lead_Time,a.Credit_limit,a.MOA,a.Terms,a.Remarks,a.Return_Policy,isnull(a.Is_Sub_Supp,0) as [Is Sub Supplier],a.Cmb_Po_To_Main,a.main_supp   FROM         tblDefSuppliers a   LEFT OUTER JOIN tblsecurityuser EnteredUser on EnteredUser.user_id = a.enteredby  LEFT OUTER JOIN tblsecurityuser EditedUser on EditedUser.user_id = a.editedby " : "SELECT     TOP (100) PERCENT a.supplier_id AS [Supplier ID], a.field_name AS [Supplier Name], a.field_code AS [Supplier Code], a.phone1 AS [Phone 1],  a.phone2 AS [Phone 2], a.mobile AS Mobile, a.EMail, a.fax AS Fax, a.address AS Address, a.READONLY AS [Read Only], a.sort_order AS [Sort Order],  a.comments AS Comments, a.Contact_Person AS [Contact Person], a.Supplier_NTN AS [Supplier NTN], a.gl_acc_supplier AS [Supplier GL Account ID],  a.supplier_City AS [Supplier City], a.end_date,a.ThirdPrtyIntg, b.detail_code AS [Supplier GL Account Code],  EnteredUser.user_name AS [Entered By],a.EnteredDate, EditedUser.user_name AS [Edited By],a.EditedDate,a.GST_Reg_No,a.Company_Name,a.Supp_Region,a.Buss_Reg_No,a.Lead_Time,a.Credit_limit,a.MOA,a.Terms,a.Remarks,a.Return_Policy,isnull(a.Is_Sub_Supp,0) as [Is Sub Supplier] ,a.Cmb_Po_To_Main,a.main_supp  FROM         dbo.tblDefSuppliers AS a LEFT OUTER JOIN  dbo.tblGlCOAMainSubSubDetail AS b ON a.gl_acc_supplier = b.coa_detail_id  LEFT OUTER JOIN tblsecurityuser EnteredUser on EnteredUser.user_id = a.enteredby  LEFT OUTER JOIN tblsecurityuser EditedUser on EditedUser.user_id = a.editedby ");
			text += " where a.is_sub_supp = 1 ";
			text += " ORDER BY [Sort Order], [Supplier Name] ";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(text, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetSupplierList.ToString());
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

	private bool SaveSupplierInGL(ref Supplier ObjSuppplier, SqlTransaction Trans)
	{
		string text = "";
		string text2 = "";
		DataTable dataTable = new DataTable();
		DataView dataView = new DataView();
		string empty = string.Empty;
		try
		{
			text2 = GetNewAccountCode(Conversions.ToInteger(global::Utility.Utility.GetSystemConfigurationValue("SupplierSubSubAccHead")));
			empty = GetMainSubSubCode(Conversions.ToInteger(global::Utility.Utility.GetSystemConfigurationValue("SupplierSubSubAccHead")));
			text2 = empty + "-" + text2;
			int num = Conversions.ToInteger(global::Utility.Utility.GetSystemConfigurationValue("SupplierSubSubAccHead"));
			text = " Insert into tblGlCOAMainSubSubDetail (main_sub_sub_id, detail_code, detail_title,end_date) Values(" + Conversions.ToString(num) + ", '" + text2 + "','" + ObjSuppplier.SupplierName + "',NULL)  Select Ident_Current('tblGlCOAMainSubSubDetail')";
			ObjSuppplier.SupplierGLAccount.ID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(Trans, CommandType.Text, text, null)));
			text = " Insert into tblGlCOAMainSubSubDetail (coa_detail_id, main_sub_sub_id, detail_code, detail_title,end_date) Values(" + Conversions.ToString(ObjSuppplier.SupplierGLAccount.ID) + "," + Conversions.ToString(num) + ", '" + text2 + "','" + ObjSuppplier.SupplierName + "',NULL) ";
			ObjSuppplier.ActivityLog.SQLType = "INSERT";
			ObjSuppplier.ActivityLog.TableName = "tblGlCOAMainSubSubDetail";
			ObjSuppplier.ActivityLog.SQL = text;
			ObjSuppplier.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(ObjSuppplier.ActivityLog, Trans);
			return true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public string GetNewAccountCode(int MainSubSubId)
	{
		try
		{
			string text = "";
			text = " SELECT MAX(detail_code) AS NewCode FROM tblGlCOAMainSubSubDetail GROUP BY main_sub_sub_id HAVING (main_sub_sub_id = " + Conversions.ToString(MainSubSubId) + " ) ";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(text, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable("AccountSubSubData");
			sqlDataAdapter.Fill(dataTable);
			if ((dataTable.Rows.Count != 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataTable.Rows[0]["NewCode"].ToString(), "", TextCompare: true) != 0) ? true : false)
			{
				return (Conversion.Val(Strings.Right(dataTable.Rows[0]["NewCode"].ToString(), 5)) + 1.0).ToString().PadLeft(5, '0');
			}
			return Conversion.Val("1").ToString().PadLeft(5, '0');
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

	public string GetMainSubSubCode(int GLSubSubId)
	{
		try
		{
			string text = "";
			text = " Select sub_sub_code from tblGlCOAMainSubSub where main_sub_sub_id=" + Conversions.ToString(GLSubSubId) + " ";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(text, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable("AccountSubSubData");
			sqlDataAdapter.Fill(dataTable);
			if ((dataTable.Rows.Count != 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataTable.Rows[0]["sub_sub_code"].ToString(), "", TextCompare: true) != 0) ? true : false)
			{
				return dataTable.Rows[0]["sub_sub_code"].ToString();
			}
			return "";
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

	private bool MapSupplier(ref Supplier ObjSupplier, SqlTransaction Trans)
	{
		string text = "";
		try
		{
			text = "UPDATE tblDefSuppliers SET GL_Acc_Supplier = " + Conversions.ToString(ObjSupplier.SupplierGLAccount.ID) + "";
			text = text + " WHERE Supplier_ID = " + Conversions.ToString(ObjSupplier.SupplierID);
			SQLHelper.ExecuteScaler(Trans, CommandType.Text, text, null);
			ObjSupplier.ActivityLog.SQLType = "UPDATE";
			ObjSupplier.ActivityLog.TableName = "tblDefSuppliers";
			ObjSupplier.ActivityLog.SQL = text;
			ObjSupplier.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(ObjSupplier.ActivityLog, Trans);
			return true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private bool UpdateSupplierInGL(ref Supplier ObjSupplier, SqlTransaction Trans)
	{
		string text = "";
		string text2 = "";
		DataTable dataTable = new DataTable();
		DataView dataView = new DataView();
		try
		{
			text = "Update tblGlCOAMainSubSubDetail Set detail_title ='" + ObjSupplier.SupplierName + "' where coa_detail_id = " + Conversions.ToString(ObjSupplier.SupplierGLAccount.ID);
			SQLHelper.ExecuteScaler(Trans, CommandType.Text, text, null);
			ObjSupplier.ActivityLog.SQLType = "Update";
			ObjSupplier.ActivityLog.TableName = "tblGlCOAMainSubSubDetail";
			ObjSupplier.ActivityLog.SQL = text;
			UtilityDAL.BuildSQLLog(ObjSupplier.ActivityLog, Trans);
			return true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private bool DeleteSupplierFromGL(ref Supplier ObjSupplier, SqlTransaction Trans)
	{
		string text = "";
		string text2 = "";
		DataTable dataTable = new DataTable();
		DataView dataView = new DataView();
		bool result = default(bool);
		try
		{
			text = "Delete from tblGlCOAMainSubSubDetail where coa_detail_id = " + Conversions.ToString(ObjSupplier.SupplierGLAccount.ID);
			string commandText = text;
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(Trans, CommandType.Text, commandText, null, ref RecrodAffected));
			ObjSupplier.ActivityLog.SQLType = "DELETE";
			ObjSupplier.ActivityLog.SQL = text;
			ObjSupplier.ActivityLog.TableName = "tblGlCOAMainSubSubDetail";
			UtilityDAL.BuildSQLLog(ObjSupplier.ActivityLog, Trans);
			SQLHelper.ExecuteScaler(Trans, CommandType.Text, text, null);
			result = true;
			return result;
		}
		catch (SqlException ex)
		{
			ProjectData.SetProjectError(ex);
			SqlException ex2 = ex;
			if (ex2.ErrorCode == -2146232060)
			{
				throw new Exception("Transactions against selected Supplier exist in GL,please delete Transaction from GL first");
			}
			ProjectData.ClearProjectError();
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			throw ex4;
		}
		return result;
	}

	protected virtual void Finalize()
	{
	}

	public bool CheckDeactiveSupplier(int SupplierID)
	{
		string empty = string.Empty;
		try
		{
			if (SupplierID <= 0)
			{
				return false;
			}
			empty = "Select * from tblDefSuppliers where end_date < '" + CBOCollectionDAL.GetServerDateTime().ToString("yyyy-MM-dd") + "' and supplier_id = '" + Conversions.ToString(SupplierID) + "'";
			DataTable dataTable = new DALReports().GetDataTable(empty);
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

	public DataTable GetAllPersonInCharge(int SupplierID = 0)
	{
		try
		{
			string selectCommandText = "select cboID,ENGL_US as Title,a.Name,a.Designation,a.Phone, a.Email, isnull(a.Area,0) as Area, a.Remarks from cbotablecollection left outer join(SELECT     tblPersonInCharge.Name, tblPersonInCharge.Designation, tblPersonInCharge.Phone, tblPersonInCharge.Email, tblPersonInCharge.Area, tblPersonInCharge.Remarks,  tblPersonInCharge.PrsnInChargeId  FROM         tblDefSuppliers INNER JOIN  tblPersonInCharge ON tblDefSuppliers.supplier_id = tblPersonInCharge.SupplierID  where tbldefsuppliers.supplier_id = " + Conversions.ToString(SupplierID) + "  ) as a on cbotablecollection.cboID=a.PrsnInChargeId where cboTableName='cboPersonInCharge'";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetSupplierList.ToString());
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

	public bool SavePersonInCharge(SqlTransaction Trans, DataTable dt = null, int SupplierID = 0)
	{
		checked
		{
			try
			{
				ActivityLog activityLog = new ActivityLog();
				if (SupplierID > 0)
				{
					string text = "delete from tblPersonInCharge where supplierID=" + Conversions.ToString(SupplierID) + "";
					string commandText = text;
					long RecrodAffected = 0L;
					Convert.ToInt32(SQLHelper.ExecuteNonQuery(Trans, CommandType.Text, commandText, null, ref RecrodAffected));
					activityLog.SQLType = "DELETE";
					activityLog.SQL = text;
					activityLog.TableName = "tblPersonInCharge";
					UtilityDAL.BuildSQLLog(activityLog, Trans);
				}
				int num = dt.Rows.Count - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					string text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat("insert into tblpersonIncharge(SupplierID,PrsnInChargeID,Name,Designation,Phone,Email,Area,Remarks)  Values(" + Conversions.ToString(SupplierID), ","), dt.Rows[num2][0]), ",'"), dt.Rows[num2][2].ToString().Trim().Replace("'", "''")), "','"), dt.Rows[num2][3].ToString().Trim().Replace("'", "''")), "','"), dt.Rows[num2][4].ToString().Trim().Replace("'", "''")), "','"), dt.Rows[num2][5].ToString().Trim().Replace("'", "''")), "','"), dt.Rows[num2][6]), "','"), dt.Rows[num2][7].ToString().Trim().Replace("'", "''")), "') Select Ident_Current('tblPersonInCharge')"));
					string commandText2 = text;
					long RecrodAffected = 0L;
					int num5 = Convert.ToInt32(SQLHelper.ExecuteNonQuery(Trans, CommandType.Text, commandText2, null, ref RecrodAffected));
					activityLog.SQLType = "INSERT";
					activityLog.TableName = "tblDefSuppliers";
					activityLog.SQL = text;
					activityLog.ShopID = -1;
					UtilityDAL.BuildSQLLog(activityLog, Trans);
					num2++;
				}
				activityLog.FormAction = "Save";
				activityLog.LogRef = Conversions.ToString(SupplierID);
				activityLog.RefType = "Supplier ID";
				UtilityDAL.BuildActivityLog(activityLog, Trans);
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
	}

	public DataTable GetSuppliers(string strCondition = "")
	{
		try
		{
			string text = "SELECT   distinct  TOP (100) PERCENT supplier_id AS [Supplier ID], field_name AS [Supplier Name], field_code AS [Supplier Code]  From tblDefSuppliers  where isnull(main_supp,0)  <> 0 Or Supplier_id not in (select distinct isnull(main_supp,0) from tblDefSuppliers )";
			text += " ORDER BY [Supplier Name] ";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(text, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetSupplierList.ToString());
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

	public string GetPhoneNumber(string SupplierId)
	{
		try
		{
			string commandText = "Select mobile from tblDefSuppliers where supplier_id = " + SupplierId + "";
			return Convert.ToString(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null)));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}
}
