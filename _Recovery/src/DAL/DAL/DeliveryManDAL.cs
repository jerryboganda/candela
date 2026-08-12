using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;

namespace DAL;
public class DeliveryManDAL
{
	[DebuggerNonUserCode]
	public DeliveryManDAL()
	{
	}

	public bool Add(DeliveryMan objDMan)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string commandText = "INSERT INTO tbldefDeliveryMan  ( FirstName, LastName, Mobile1, Mobile2, Description, ShopID,EnteredDate, EnteredBy)  VALUES ( N'" + objDMan.FirstName.Trim().Replace("'", "''") + "', N'" + objDMan.LastName.Trim().Replace("'", "''") + "',  N'" + objDMan.Mobile1.Trim().Replace("'", "''") + "', N'" + objDMan.Mobile2.Trim().Replace("'", "''") + "', N'" + objDMan.Description.Trim().Replace("'", "''") + "', '" + Conversions.ToString(objDMan.ShopID) + "', GetDate(), " + Conversions.ToString(objDMan.EnteredBy) + ")  Select Ident_Current('tbldefDeliveryMan')";
			objDMan.DeliveryManID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null)));
			commandText = "INSERT INTO tbldefDeliveryMan  (DeliveryManID, FirstName, LastName, Mobile1, Mobile2, Description, ShopID, EnteredDate, EnteredBy)  VALUES ( " + Conversions.ToString(objDMan.DeliveryManID) + ", N'" + objDMan.FirstName.Trim().Replace("'", "''") + "', N'" + objDMan.LastName.Trim().Replace("'", "''") + "',  N'" + objDMan.Mobile1.Trim().Replace("'", "''") + "', N'" + objDMan.Mobile2.Trim().Replace("'", "''") + "', N'" + objDMan.Description.Trim().Replace("'", "''") + "', " + Conversions.ToString(objDMan.ShopID) + ", GetDate(), " + Conversions.ToString(objDMan.EnteredBy) + ") ";
			objDMan.ActivityLog.SQLType = "INSERT";
			objDMan.ActivityLog.TableName = "tbldefDeliveryMan";
			objDMan.ActivityLog.SQL = commandText;
			if (objDMan.ShopID == 0)
			{
				objDMan.ActivityLog.ShopID = -1;
			}
			else
			{
				objDMan.ActivityLog.ShopID = objDMan.ShopID;
			}
			UtilityDAL.BuildSQLLog(objDMan.ActivityLog, sqlTransaction);
			objDMan.ActivityLog.FormAction = "Save";
			objDMan.ActivityLog.LogRef = Conversions.ToString(objDMan.DeliveryManID);
			objDMan.ActivityLog.RefType = "DeliveryMan ID";
			UtilityDAL.BuildActivityLog(objDMan.ActivityLog, sqlTransaction);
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

	public bool Update(DeliveryMan objDMan)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "UPDATE tbldefDeliveryMan  SET  FirstName = N'" + objDMan.FirstName.Trim().Replace("'", "''") + "',  LastName = N'" + objDMan.LastName.Trim().Replace("'", "''") + "',  Mobile1 = N'" + objDMan.Mobile1.Trim().Replace("'", "''") + "',  Mobile2= N'" + objDMan.Mobile2.Trim().Replace("'", "''") + "',  Description= N'" + objDMan.Description.Trim().Replace("'", "''") + "',  ShopID= " + Conversions.ToString(objDMan.ShopID) + ",  EditedBy= " + Conversions.ToString(objDMan.EditedBy) + ",  EditedDate= GetDate() WHERE DeliveryManID = " + Conversions.ToString(objDMan.DeliveryManID);
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected));
			objDMan.ActivityLog.SQLType = "UPDATE";
			objDMan.ActivityLog.TableName = "tbldefDeliveryMan";
			objDMan.ActivityLog.SQL = text;
			if (objDMan.ShopID == 0)
			{
				objDMan.ActivityLog.ShopID = -1;
			}
			else
			{
				objDMan.ActivityLog.ShopID = objDMan.ShopID;
			}
			UtilityDAL.BuildSQLLog(objDMan.ActivityLog, sqlTransaction);
			objDMan.ActivityLog.FormAction = "Update";
			objDMan.ActivityLog.LogRef = Conversions.ToString(objDMan.DeliveryManID);
			objDMan.ActivityLog.RefType = "DeliveryMan ID";
			UtilityDAL.BuildActivityLog(objDMan.ActivityLog, sqlTransaction);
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

	public bool Deleted(DeliveryMan objDMan)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "DELETE FROM tbldefDeliveryMan   WHERE DeliveryManID = " + Conversions.ToString(objDMan.DeliveryManID);
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected));
			objDMan.ActivityLog.SQLType = "DELETE";
			objDMan.ActivityLog.TableName = "tbldefDeliveryMan";
			objDMan.ActivityLog.SQL = text;
			if (objDMan.ShopID == 0)
			{
				objDMan.ActivityLog.ShopID = -1;
			}
			else
			{
				objDMan.ActivityLog.ShopID = objDMan.ShopID;
			}
			UtilityDAL.BuildSQLLog(objDMan.ActivityLog, sqlTransaction);
			objDMan.ActivityLog.FormAction = "Delete";
			objDMan.ActivityLog.LogRef = Conversions.ToString(objDMan.DeliveryManID);
			objDMan.ActivityLog.RefType = "DeliveryMan ID";
			UtilityDAL.BuildActivityLog(objDMan.ActivityLog, sqlTransaction);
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
			string selectCommandText = " select DeliveryManID,FirstName as [FirstName],LastName as [LastName],Mobile1 as [Mobile1],Mobile2 as [Mobile2],Description,ShopID,tbldefshops.shop_name as [ShopName],  D.EnteredDate,D.EnteredBy, S.User_Name [Entered By],D.EditedDate, D.EditedBy, SE.User_Name [Edited By] from tbldefDeliveryMan D inner join tblSecurityUser S on D.EnteredBy = S.User_Id  left outer join tblSecurityUser SE on D.EditedBy = SE.User_Id left outer join tbldefshops on tbldefshops.shop_id = ShopID order by DeliveryManID desc ";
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

	public DataTable GetShops(string strCondition = "")
	{
		try
		{
			string selectCommandText = " select shop_id as ShopID, shop_name as ShopName from tbldefshops";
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

	public static bool GetAttrVaueCountForDelete(int DeliveryManId)
	{
		try
		{
			string commandText = "select count(Orderid) from tblHomeDeliveryMaster where DeliveryManID = " + Conversions.ToString(DeliveryManId) + "";
			if (Conversion.Val(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null))) > 0.0)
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
}
