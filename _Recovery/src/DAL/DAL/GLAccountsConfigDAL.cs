using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace DAL;
public class GLAccountsConfigDAL
{
	[DebuggerNonUserCode]
	public GLAccountsConfigDAL()
	{
	}

	public DataTable GetListOfSuppliers(string WhereClause = "")
	{
		try
		{
			string text = "SELECT      ROW_NUMBER() OVER (ORDER BY  field_name)  as #,tblDefSuppliers.supplier_id, tblDefSuppliers.field_code,tblDefSuppliers.field_name as [Supplier Name (Candela)],  tblGlCOAMainSubSubDetail.coa_detail_id as GLSuppID,tblGlCOAMainSubSubDetail.detail_code as [GL Code], tblGlCOAMainSubSubDetail.detail_title as [Supplier Name (GL)]  FROM  tblDefSuppliers LEFT OUTER JOIN  tblGlCOAMainSubSubDetail ON tblDefSuppliers.gl_acc_supplier = tblGlCOAMainSubSubDetail.coa_detail_id";
			text += WhereClause;
			text += " ORDER BY tblDefSuppliers.field_name";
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

	public DataTable GetListOfCustomers(string WhereClause = "")
	{
		try
		{
			string text = "SELECT       ROW_NUMBER() OVER (ORDER BY  tblMemberInfo.member_name) as #,tblMemberInfo.shop_id, tblMemberInfo.member_id, tblDefShops.shop_name AS [Shop Name], RIGHT('000' + tblDefShops.ShopMembershipCode, 3)  + '-' + RIGHT('000000' + CONVERT(varchar(6), tblMemberInfo.member_no), 6) + '-' + CONVERT(varchar(2), tblDefMemberTypes.percentage_code)  + '-' + RIGHT('0' + CONVERT(varchar(2), tblMemberInfo.card_duplicate_no), 2) AS [Customer No], tblMemberInfo.member_no as [Member No],tblMemberInfo.member_name AS [Customer Name (Candela)],  tblGlCOAMainSubSubDetail.coa_detail_id AS GLCustID, tblGlCOAMainSubSubDetail.detail_code AS [GL Code],  tblGlCOAMainSubSubDetail.detail_title AS [Customer Name (GL)] FROM  tblMemberInfo INNER JOIN  tblDefShops ON tblMemberInfo.shop_id = tblDefShops.shop_id INNER JOIN  tblDefMemberTypes ON tblMemberInfo.member_type_id = tblDefMemberTypes.member_type_id LEFT OUTER JOIN  tblGlCOAMainSubSubDetail ON tblMemberInfo.gl_acc_member = tblGlCOAMainSubSubDetail.coa_detail_id ";
			text += WhereClause;
			text += " ORDER BY  tblMemberInfo.member_name";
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

	public bool SaveSuppMapping(Supplier objSupp)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "";
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("integrated_with_gl"), "f"), "1", TextCompare: true) == 0)
			{
				foreach (SuppAcList supp in objSupp.SuppList)
				{
					text = "UPDATE tblDefSuppliers SET ";
					text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text + " GL_Acc_Supplier = ", Interaction.IIf(supp.SuppGLID == 0, "NULL", supp.SuppGLID)), ""));
					text = text + " WHERE Supplier_ID = " + Conversions.ToString(supp.SuppCandelaID);
					SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null);
					supp.ActivityLog.SQLType = "UPDATE";
					supp.ActivityLog.TableName = "tblDefSuppliers";
					supp.ActivityLog.SQL = text;
					UtilityDAL.BuildSQLLog(supp.ActivityLog, sqlTransaction);
				}
				objSupp.ActivityLog.SQLType = "UPDATE";
				objSupp.ActivityLog.TableName = "tblDefSuppliers";
				objSupp.ActivityLog.SQL = text;
				UtilityDAL.BuildSQLLog(objSupp.ActivityLog, sqlTransaction);
			}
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

	public bool SaveCustMapping(Customer objCust)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "";
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("integrated_with_gl"), "f"), "1", TextCompare: true) == 0)
			{
				foreach (CustAccList cust in objCust.CustList)
				{
					text = "UPDATE tblMemberinfo SET ";
					text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text + " gl_acc_member=", Interaction.IIf(cust.CustGLID == 0, "NULL", cust.CustGLID)), ""));
					text = text + " WHERE shop_id = " + Conversions.ToString(cust.CustCShopID) + " and  member_no  = '" + cust.CustCNo + "' AND member_id = " + Conversions.ToString(cust.CustCID);
					SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null);
					cust.ActivityLog.SQLType = "UPDATE";
					cust.ActivityLog.TableName = "tblMemberinfo";
					cust.ActivityLog.SQL = text;
					UtilityDAL.BuildSQLLog(cust.ActivityLog, sqlTransaction);
					text = "update tblmemberinfo set ";
					text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text + " gl_acc_member=", Interaction.IIf(cust.CustGLID == 0, "NULL", cust.CustGLID)), ""));
					text = text + " where candela_client_id = " + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + " and shop_id = " + Conversions.ToString(cust.CustCShopID) + " and  member_no  = '" + cust.CustCNo + "' and member_id = " + Conversions.ToString(cust.CustCID);
					cust.ActivityLog.SQLType = "UPDATE";
					cust.ActivityLog.TableName = "tblMemberinfo";
					cust.ActivityLog.SQL = text;
					UtilityDAL.BuildSQLLogForWebstore(cust.ActivityLog, sqlTransaction);
				}
			}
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

	public DataTable GetDetailofAccCode(string DtlCode)
	{
		try
		{
			string selectCommandText = "SELECT COA_Detail_id [COA Dtl ID],detail_title [Dtl Title], detail_code  [Dtl Code] From tblGlCOAMainSubSubDetail  WHERE (detail_code = '" + Strings.Trim(DtlCode) + "')";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable("AccDtl");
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
}
