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
public class AllowShopToSearchProductDAL
{
	[DebuggerNonUserCode]
	public AllowShopToSearchProductDAL()
	{
	}

	public DataTable GetAll(string strCondition = "")
	{
		try
		{
			string text = "   select  a.AlowedShopID [AlowedShopID] , a.Shop_ID [Shop ID] ,'[' + b.Shop_code + '] '  + b.Shop_Name [Shop Name] ,a.AllowedShopIds [Allowed Shop Ids] , ''  [Allowed Shop Name] ,a.ISReadOnly [Read Only]  from  tblAllowShopstoSearchProducts  a  inner join tbldefshops b  on   a.shop_id = b.shop_id  ";
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strCondition, "", TextCompare: true) != 0)
			{
				text = text + " where a.Shop_ID  =  " + strCondition.ToString();
			}
			text += " ORDER BY [Shop Name] ";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(text, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetAreaList.ToString());
			sqlDataAdapter.Fill(dataTable);
			text = "";
			foreach (DataRow row in dataTable.Rows)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row[3].ToString(), "", TextCompare: true) != 0)
				{
					text = "  DECLARE @ShopName VARCHAR(4000)      SET @ShopName = ''  SELECT @ShopName = ISNULL(@ShopName,'') + shop_name + '  |  '   FROM (SELECT DISTINCT shop_name FROM tbldefshops where shop_id in ( " + row[3].ToString() + " )) x  SELECT @ShopName ";
					DataTable dataTable2 = new DALReports().GetDataTable(text);
					if (dataTable2.Rows.Count > 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataTable2.Rows[0][0].ToString(), "", TextCompare: true) != 0)
					{
						row[4] = dataTable2.Rows[0][0].ToString().Substring(0, checked(dataTable2.Rows[0][0].ToString().Length - 1));
					}
				}
			}
			dataTable.AcceptChanges();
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

	public DataTable GetShopList(string strCondition = "", string includ = "A")
	{
		try
		{
			string text = "SELECT shop_id , shop_name FROM tblDefShops  ";
			text += " where closing_date is null  ";
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(includ, "NA", TextCompare: true) == 0)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strCondition, "", TextCompare: true) != 0)
				{
					text = text + " and Shop_id not in ( " + strCondition + " ) ";
				}
				text += " and closing_date is null ";
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(includ, "SOT", TextCompare: true) == 0)
			{
				text = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strCondition, "", TextCompare: true) == 0) ? (text + " and 1= 2  ") : (text + " and  Shop_id  in ( " + strCondition + " ) "));
			}
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(text, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetShopList.ToString());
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

	public bool Add(AllowShopToSearchProduct objAllowShopToSearchProduct)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(" if not exists ( select * from  tblAllowShopstoSearchProducts where   Shop_ID = '" + Conversions.ToString(objAllowShopToSearchProduct.ShopID), "' ) "), " begin   "), " insert into tblAllowShopstoSearchProducts (     Shop_ID    ,AllowedShopIds  ,ISReadOnly ) "), " VALUES ( "), Conversions.ToString(objAllowShopToSearchProduct.ShopID)), " , N'"), objAllowShopToSearchProduct.AllowedShopsIds.Trim().Replace("'", "''")), "',   '"), Interaction.IIf(objAllowShopToSearchProduct.IsReadOnly, "ReadOnly", "")), "') "), " Select Ident_Current('tblAllowShopstoSearchProducts')"), " End "), " Else "), " Begin "), " update tblAllowShopstoSearchProducts set AllowedShopIds = '"), objAllowShopToSearchProduct.AllowedShopsIds.Trim().Replace("'", "''")), "'         where Shop_ID = '"), objAllowShopToSearchProduct.ShopID), "'    End "));
			objAllowShopToSearchProduct.AllowShopID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null)));
			commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(" if not exists ( select * from  tblAllowShopstoSearchProducts where   Shop_ID = '" + Conversions.ToString(objAllowShopToSearchProduct.ShopID), "' ) "), " begin   "), " insert into tblAllowShopstoSearchProducts (  AlowedShopID ,   Shop_ID   ,AllowedShopIds   ,ISReadOnly ) "), " VALUES ( "), Conversions.ToString(objAllowShopToSearchProduct.AllowShopID)), ","), Conversions.ToString(objAllowShopToSearchProduct.ShopID)), " ,  N'"), objAllowShopToSearchProduct.AllowedShopsIds.Trim().Replace("'", "''")), "' ,  '"), Interaction.IIf(objAllowShopToSearchProduct.IsReadOnly, "ReadOnly", "")), "') "), "          "), " End "), " Else "), " Begin "), " update tblAllowShopstoSearchProducts set AllowedShopIds = '"), objAllowShopToSearchProduct.AllowedShopsIds.Trim().Replace("'", "''")), "'   where Shop_ID = '"), objAllowShopToSearchProduct.ShopID), "'   End "));
			objAllowShopToSearchProduct.ActivityLog.SQLType = "INSERT";
			objAllowShopToSearchProduct.ActivityLog.TableName = "tblAllowShopstoSearchProducts";
			objAllowShopToSearchProduct.ActivityLog.SQL = commandText;
			objAllowShopToSearchProduct.ActivityLog.ShopID = objAllowShopToSearchProduct.ShopID;
			UtilityDAL.BuildSQLLog(objAllowShopToSearchProduct.ActivityLog, sqlTransaction);
			objAllowShopToSearchProduct.ActivityLog.FormAction = "SavUpd";
			objAllowShopToSearchProduct.ActivityLog.LogRef = Conversions.ToString(objAllowShopToSearchProduct.AllowShopID);
			objAllowShopToSearchProduct.ActivityLog.RefType = "Alowed Shop ID";
			UtilityDAL.BuildActivityLog(objAllowShopToSearchProduct.ActivityLog, sqlTransaction);
			commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(" if not exists ( select * from  tblAllowShopstoSearchProducts where   Shop_ID = '" + Conversions.ToString(objAllowShopToSearchProduct.ShopID), "'   ) "), " begin   "), " insert into tblAllowShopstoSearchProducts (  AlowedShopID ,   Shop_ID       ,AllowedShopIds     ,ISReadOnly , candela_client_id  ) "), " VALUES ( "), Conversions.ToString(objAllowShopToSearchProduct.AllowShopID)), ","), Conversions.ToString(objAllowShopToSearchProduct.ShopID)), ", N'"), objAllowShopToSearchProduct.AllowedShopsIds.Trim().Replace("'", "\\'")), "',   '"), Interaction.IIf(objAllowShopToSearchProduct.IsReadOnly, "ReadOnly", "")), "' , "), global::Utility.Utility.gintWebStoreID), " ) "), "          "), " End "), " Else "), " Begin "), " update tblAllowShopstoSearchProducts set AllowedShopIds = '"), objAllowShopToSearchProduct.AllowedShopsIds.Trim().Replace("'", "\\'")), "'  where Shop_ID = '"), objAllowShopToSearchProduct.ShopID), "'   End "));
			objAllowShopToSearchProduct.ActivityLog.SQLType = "INSERT";
			objAllowShopToSearchProduct.ActivityLog.TableName = "tblAllowShopstoSearchProducts";
			objAllowShopToSearchProduct.ActivityLog.SQL = commandText;
			objAllowShopToSearchProduct.ActivityLog.ShopID = objAllowShopToSearchProduct.ShopID;
			UtilityDAL.BuildSQLLogForWebstore(objAllowShopToSearchProduct.ActivityLog, sqlTransaction);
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
}
