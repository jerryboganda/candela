using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace DAL;
public class GroupShopRightsDAL
{
	[DebuggerNonUserCode]
	public GroupShopRightsDAL()
	{
	}

	public bool Update(SecurityGroupShopRight objGroupShopRight)
	{
		try
		{
			if (objGroupShopRight == null)
			{
				return false;
			}
			if (objGroupShopRight.Shops == null)
			{
				return false;
			}
			SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
			sqlConnection.Open();
			SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
			try
			{
				string text = "Insert Into tblSecurityGroupShops ( Group_ID , Shop_ID)  Values(@GroupID , @ShopID) select ident_current('tblSecurityGroupShops') ";
				string text2 = "Delete From tblSecurityGroupShops  Where Group_ID = @GroupID";
				SqlParameter[] array = new SqlParameter[2]
				{
					SQLHelper.CreateParameter("@GroupID", SqlDbType.BigInt, objGroupShopRight.GroupInfo.GroupID),
					SQLHelper.CreateParameter("@ShopID", SqlDbType.BigInt, null)
				};
				string commandText = text2;
				long RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, array, ref RecrodAffected);
				objGroupShopRight.ActivityLog.SQLType = "DELETE";
				objGroupShopRight.ActivityLog.TableName = "tblSecurityGroupShops";
				objGroupShopRight.ActivityLog.SQL = text2;
				UtilityDAL.BuildSQLLog(objGroupShopRight.ActivityLog, sqlTransaction);
				text2 = "";
				text2 = "delete from tblsecuritygroupshops where group_id = @GroupID and candela_client_id = " + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + "";
				objGroupShopRight.ActivityLog.SQLType = "DELETE";
				objGroupShopRight.ActivityLog.TableName = "tblSecurityGroupShops";
				objGroupShopRight.ActivityLog.SQL = text2;
				UtilityDAL.BuildSQLLogForWebstore(objGroupShopRight.ActivityLog, sqlTransaction);
				string empty = string.Empty;
				foreach (Shop shop in objGroupShopRight.Shops)
				{
					array[1].Value = shop.ShopID;
					int num = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, array)));
					shop.ActivityLog.SQLType = "INSERT";
					shop.ActivityLog.TableName = "tblSecurityGroupShops";
					shop.ActivityLog.SQL = text;
					shop.ActivityLog.UserID = global::Utility.Utility.gobjUserID;
					UtilityDAL.BuildSQLLog(shop.ActivityLog, sqlTransaction);
					empty = "insert into tblsecuritygroupshops ( group_id , shop_id,candela_client_id)  values(@GroupID , @ShopID," + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + ")";
					shop.ActivityLog.SQLType = "INSERT";
					shop.ActivityLog.TableName = "tblSecurityGroupShops";
					shop.ActivityLog.SQL = empty;
					shop.ActivityLog.UserID = global::Utility.Utility.gobjUserID;
					UtilityDAL.BuildSQLLogForWebstore(shop.ActivityLog, sqlTransaction);
				}
				string text3 = " Update tblSecurityGroup set IsSelectedShop = " + Conversions.ToString(Convert.ToByte(objGroupShopRight.GroupInfo.IsSelectedShop)) + " Where Group_ID = " + Conversions.ToString(objGroupShopRight.GroupInfo.GroupID);
				string commandText2 = text3;
				RecrodAffected = 0L;
				Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected));
				objGroupShopRight.ActivityLog.SQLType = "UPDATE";
				objGroupShopRight.ActivityLog.TableName = "tblSecurityGroup";
				objGroupShopRight.ActivityLog.SQL = text3;
				UtilityDAL.BuildSQLLog(objGroupShopRight.ActivityLog, sqlTransaction);
				text3 = " update tblsecuritygroup set isselectedshop = " + Conversions.ToString(Convert.ToByte(objGroupShopRight.GroupInfo.IsSelectedShop)) + " where candela_client_id = " + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + " and group_id = " + Conversions.ToString(objGroupShopRight.GroupInfo.GroupID);
				objGroupShopRight.ActivityLog.SQLType = "UPDATE";
				objGroupShopRight.ActivityLog.TableName = "tblSecurityGroup";
				objGroupShopRight.ActivityLog.SQL = text3;
				UtilityDAL.BuildSQLLogForWebstore(objGroupShopRight.ActivityLog, sqlTransaction);
				objGroupShopRight.ActivityLog.FormAction = "Update";
				objGroupShopRight.ActivityLog.LogRef = Conversions.ToString(objGroupShopRight.GroupInfo.GroupID);
				objGroupShopRight.ActivityLog.RefType = "Group ID";
				UtilityDAL.BuildActivityLog(objGroupShopRight.ActivityLog, sqlTransaction);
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
		catch (SqlException ex5)
		{
			ProjectData.SetProjectError(ex5);
			SqlException ex6 = ex5;
			throw ex6;
		}
		catch (Exception ex7)
		{
			ProjectData.SetProjectError(ex7);
			Exception ex8 = ex7;
			throw ex8;
		}
	}

	/// <summary>
	/// </summary>
	public DataTable GetAll(int GroupID)
	{
		try
		{
			string selectCommandText = "SELECT     tblDefShops.shop_id AS [Shop ID], tblDefShops.shop_name AS Shop, tblSecurityGroupShops.Group_Id  as [Group ID] FROM         tblDefShops left outer join ( select * from tblSecurityGroupShops  where Group_Id = " + Conversions.ToString(GroupID) + ")as tblSecurityGroupShops ON tblSecurityGroupShops.Shop_Id = tblDefShops.shop_id where closing_date is null ORDER BY [Shop]  ";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable("GroupShopRights");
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
