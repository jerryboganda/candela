using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;

namespace DAL;
public class DispatchManagmentDAL
{
	[DebuggerNonUserCode]
	public DispatchManagmentDAL()
	{
	}

	public DataTable GetAll(string strCondition = "")
	{
		try
		{
			string text = "SELECT     dbo.tblDispatchManagment.Dispatch_id, dbo.tblDispatchManagment.Batch_id, dbo.tblDispatchManagment.Gate_pass_no,dbo.tblMemberTransType.Description, dbo.tblDispatchManagment.Quantity, dbo.tblDispatchManagment.Date, dbo.tblDispatchManagment.Remarks,  dbo.tblDispatchManagment.Trans_Type_id FROM         dbo.tblDispatchManagment INNER JOIN dbo.tblMemberTransType ON dbo.tblDispatchManagment.Trans_Type_id = dbo.tblMemberTransType.Id ";
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strCondition, string.Empty, TextCompare: true) != 0)
			{
				text += strCondition;
			}
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(text, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable("tblDispatchManagment");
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

	public DataTable FillTransType()
	{
		try
		{
			string selectCommandText = "SELECT     Id, Description  FROM         tblMemberTransType";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable("tblMemberTransType");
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

	public bool Add(DispatchManagmentModel objMbrDispatchMang)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string commandText = "INSERT INTO tblDispatchManagment (Batch_id , Gate_pass_no, Quantity, Date, Trans_Type_id, Remarks)  VALUES ( " + objMbrDispatchMang.BatchNO + ", N'" + objMbrDispatchMang.GatePassNO + "', N'" + objMbrDispatchMang.Quantity + "', Convert(datetime,'" + Strings.Format(objMbrDispatchMang.DispatchDate, "dd-MMM-yyyy") + "',108), N'" + Conversions.ToString(objMbrDispatchMang.TransType) + "', '" + objMbrDispatchMang.Remarks + "')  Select Ident_Current('tblDispatchManagment')";
			objMbrDispatchMang.DispatchID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null)));
			commandText = "INSERT INTO tblDispatchManagment (Dispatch_id,Batch_id , Gate_pass_no, Quantity, Date, Trans_Type_id, Remarks)  VALUES ( " + Conversions.ToString(objMbrDispatchMang.DispatchID) + "," + objMbrDispatchMang.BatchNO + ", N'" + objMbrDispatchMang.GatePassNO + "', N'" + objMbrDispatchMang.Quantity + "', Convert(datetime,'" + Strings.Format(objMbrDispatchMang.DispatchDate, "dd-MMM-yyyy") + "',108), N'" + Conversions.ToString(objMbrDispatchMang.TransType) + "', '" + objMbrDispatchMang.Remarks + "') ";
			objMbrDispatchMang.ActivityLog.SQLType = "INSERT";
			objMbrDispatchMang.ActivityLog.TableName = "tblDispatchManagment";
			objMbrDispatchMang.ActivityLog.SQL = commandText;
			UtilityDAL.BuildSQLLog(objMbrDispatchMang.ActivityLog, sqlTransaction);
			objMbrDispatchMang.ActivityLog.FormAction = "Insert";
			objMbrDispatchMang.ActivityLog.LogRef = Conversions.ToString(objMbrDispatchMang.DispatchID);
			objMbrDispatchMang.ActivityLog.RefType = "Dispatch_id";
			UtilityDAL.BuildActivityLog(objMbrDispatchMang.ActivityLog, sqlTransaction);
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

	public bool Update(DispatchManagmentModel objMbrDispatchMang, bool isdispatch)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			if (isdispatch)
			{
				string text = "UPDATE tblDispatchManagment SET  Batch_id = '" + objMbrDispatchMang.BatchNO + "',  Gate_pass_no = N'" + objMbrDispatchMang.GatePassNO + "',  Quantity = N'" + objMbrDispatchMang.Quantity + "',  Date = '" + Conversions.ToString(objMbrDispatchMang.DispatchDate) + "',   Trans_Type_id = N'" + Conversions.ToString(objMbrDispatchMang.TransType) + "',   Remarks = N'" + objMbrDispatchMang.Remarks + "'  WHERE Dispatch_id = '" + Conversions.ToString(objMbrDispatchMang.DispatchID) + "'";
				string commandText = text;
				long RecrodAffected = 0L;
				Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected));
				objMbrDispatchMang.ActivityLog.SQLType = "Update";
				objMbrDispatchMang.ActivityLog.TableName = "tblDispatchManagment";
				objMbrDispatchMang.ActivityLog.SQL = text;
				UtilityDAL.BuildSQLLog(objMbrDispatchMang.ActivityLog, sqlTransaction);
				objMbrDispatchMang.ActivityLog.FormAction = "Update";
				objMbrDispatchMang.ActivityLog.LogRef = Conversions.ToString(objMbrDispatchMang.DispatchID);
				objMbrDispatchMang.ActivityLog.RefType = "Dispatch_id";
				UtilityDAL.BuildActivityLog(objMbrDispatchMang.ActivityLog, sqlTransaction);
				text = "Select * from tblCardDispatchDtl where Batch_id = '" + objMbrDispatchMang.BatchNO + "'";
				SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, text, null);
				if (sqlDataReader.HasRows)
				{
					text = "Update tblCardDispatchDtl set CN_no='" + objMbrDispatchMang.CNno + "', shop_id=N'" + Conversions.ToString(objMbrDispatchMang.Shop) + "', Received_by=N'" + objMbrDispatchMang.receiveBy + "', Date='" + Conversions.ToString(objMbrDispatchMang.DateDispatch) + "',weight='" + Conversions.ToString(objMbrDispatchMang.Weight) + "' where Batch_id=" + objMbrDispatchMang.BatchNO + "";
					SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null);
					objMbrDispatchMang.ActivityLog.SQLType = "Update";
					objMbrDispatchMang.ActivityLog.TableName = "tblCardDispatchDtl";
					objMbrDispatchMang.ActivityLog.SQL = text;
					UtilityDAL.BuildSQLLog(objMbrDispatchMang.ActivityLog, sqlTransaction);
					objMbrDispatchMang.ActivityLog.FormAction = "Update";
					objMbrDispatchMang.ActivityLog.LogRef = Conversions.ToString(objMbrDispatchMang.DispatchID);
					objMbrDispatchMang.ActivityLog.RefType = "card_dispatchdtl_id";
					UtilityDAL.BuildActivityLog(objMbrDispatchMang.ActivityLog, sqlTransaction);
				}
				else
				{
					text = "INSERT INTO tblCardDispatchDtl (Batch_id ,CN_no, shop_id, Received_by, Date,weight)  VALUES ( " + objMbrDispatchMang.BatchNO + ",'" + objMbrDispatchMang.CNno + "', N'" + Conversions.ToString(objMbrDispatchMang.Shop) + "', N'" + objMbrDispatchMang.receiveBy + "', '" + Conversions.ToString(objMbrDispatchMang.DateDispatch) + "','" + Conversions.ToString(objMbrDispatchMang.Weight) + "')  select ident_current('tblCardDispatchDtl')";
					int num = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null)));
					text = "INSERT INTO tblCardDispatchDtl (card_dispatchdtl_id,Batch_id ,CN_no, shop_id, Received_by, Date,weight)  VALUES ( " + Conversions.ToString(num) + "," + objMbrDispatchMang.BatchNO + ",'" + objMbrDispatchMang.CNno + "', N'" + Conversions.ToString(objMbrDispatchMang.Shop) + "', N'" + objMbrDispatchMang.receiveBy + "', '" + Conversions.ToString(objMbrDispatchMang.DateDispatch) + "','" + Conversions.ToString(objMbrDispatchMang.Weight) + "') ";
					objMbrDispatchMang.ActivityLog.SQLType = "insert";
					objMbrDispatchMang.ActivityLog.TableName = "tblCardDispatchDtl";
					objMbrDispatchMang.ActivityLog.SQL = text;
					UtilityDAL.BuildSQLLog(objMbrDispatchMang.ActivityLog, sqlTransaction);
					objMbrDispatchMang.ActivityLog.FormAction = "insert";
					objMbrDispatchMang.ActivityLog.LogRef = Conversions.ToString(objMbrDispatchMang.DispatchID);
					objMbrDispatchMang.ActivityLog.RefType = "card_dispatchdtl_id";
					UtilityDAL.BuildActivityLog(objMbrDispatchMang.ActivityLog, sqlTransaction);
				}
			}
			else
			{
				string text = "UPDATE tblDispatchManagment SET  Batch_id = '" + objMbrDispatchMang.BatchNO + "',  Gate_pass_no = N'" + objMbrDispatchMang.GatePassNO + "',  Quantity = N'" + objMbrDispatchMang.Quantity + "',  Date = '" + Conversions.ToString(objMbrDispatchMang.DispatchDate) + "',   Trans_Type_id = N'" + Conversions.ToString(objMbrDispatchMang.TransType) + "',   Remarks = N'" + objMbrDispatchMang.Remarks + "'  WHERE Dispatch_id = '" + Conversions.ToString(objMbrDispatchMang.DispatchID) + "'";
				string commandText2 = text;
				long RecrodAffected = 0L;
				Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected));
				objMbrDispatchMang.ActivityLog.SQLType = "Update";
				objMbrDispatchMang.ActivityLog.TableName = "tblDispatchManagment";
				objMbrDispatchMang.ActivityLog.SQL = text;
				UtilityDAL.BuildSQLLog(objMbrDispatchMang.ActivityLog, sqlTransaction);
				objMbrDispatchMang.ActivityLog.FormAction = "Update";
				objMbrDispatchMang.ActivityLog.LogRef = Conversions.ToString(objMbrDispatchMang.DispatchID);
				objMbrDispatchMang.ActivityLog.RefType = "Dispatch_id";
				UtilityDAL.BuildActivityLog(objMbrDispatchMang.ActivityLog, sqlTransaction);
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

	public bool Deleted(DispatchManagmentModel objMbrDispatchMang)
	{
		bool flag = false;
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "DELETE FROM tblDispatchManagment  WHERE Dispatch_id = '" + Conversions.ToString(objMbrDispatchMang.DispatchID) + "'";
			string commandText = text;
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected));
			objMbrDispatchMang.ActivityLog.SQLType = "DELETE";
			objMbrDispatchMang.ActivityLog.TableName = "tblDispatchManagment";
			objMbrDispatchMang.ActivityLog.SQL = text;
			UtilityDAL.BuildSQLLog(objMbrDispatchMang.ActivityLog, sqlTransaction);
			objMbrDispatchMang.ActivityLog.FormAction = "Delete";
			objMbrDispatchMang.ActivityLog.LogRef = Conversions.ToString(objMbrDispatchMang.DispatchID);
			objMbrDispatchMang.ActivityLog.RefType = "Group_policyID";
			UtilityDAL.BuildActivityLog(objMbrDispatchMang.ActivityLog, sqlTransaction);
			if (GetDispatchVal(objMbrDispatchMang.TransType))
			{
				text = "DELETE FROM tblcarddispatchdtl  WHERE Batch_id = '" + objMbrDispatchMang.BatchNO + "'";
				SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null);
				objMbrDispatchMang.ActivityLog.SQLType = "DELETE";
				objMbrDispatchMang.ActivityLog.TableName = "tblcarddispatchdtl";
				objMbrDispatchMang.ActivityLog.SQL = text;
				UtilityDAL.BuildSQLLog(objMbrDispatchMang.ActivityLog, sqlTransaction);
				objMbrDispatchMang.ActivityLog.FormAction = "Delete";
				objMbrDispatchMang.ActivityLog.LogRef = Conversions.ToString(objMbrDispatchMang.DispatchID);
				objMbrDispatchMang.ActivityLog.RefType = "Card_dispatchdtl_id";
				UtilityDAL.BuildActivityLog(objMbrDispatchMang.ActivityLog, sqlTransaction);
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

	public bool GetDispatchVal(int DispatchVal)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		try
		{
			string commandText = "Select isnull(IsDispatchOut,0) as IsDispatchOut FROM tblMemberTransType Where Id='" + Conversions.ToString(DispatchVal) + "'";
			SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			bool result = default(bool);
			if (sqlDataReader.HasRows)
			{
				while (sqlDataReader.Read())
				{
					result = Convert.ToBoolean(RuntimeHelpers.GetObjectValue(sqlDataReader["IsDispatchOut"]));
				}
			}
			else
			{
				result = false;
			}
			return result;
		}
		catch (SqlException ex)
		{
			ProjectData.SetProjectError(ex);
			SqlException ex2 = ex;
			throw ex2;
		}
		finally
		{
			sqlConnection.Close();
		}
	}

	public bool AddDispatch(DispatchManagmentModel objMbrDispatchMang)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string commandText = "INSERT INTO tblCardDispatchDtl (Batch_id ,CN_no, shop_id, Received_by, Date,weight)  VALUES ( " + objMbrDispatchMang.BatchNO + ",'" + objMbrDispatchMang.CNno + "', N'" + Conversions.ToString(objMbrDispatchMang.Shop) + "', N'" + objMbrDispatchMang.receiveBy + "', Convert(datetime,'" + Strings.Format(objMbrDispatchMang.DateDispatch, "dd-MMM-yyyy") + "',108),'" + Conversions.ToString(objMbrDispatchMang.Weight) + "')  Select Ident_Current('tblDispatchManagment')";
			objMbrDispatchMang.DispatchID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null)));
			commandText = "INSERT INTO tblCardDispatchDtl (card_dispatchdtl_id,Batch_id ,CN_no, shop_id, Received_by, Date,weight)  VALUES ( " + Conversions.ToString(objMbrDispatchMang.DispatchID) + "," + objMbrDispatchMang.BatchNO + ",'" + objMbrDispatchMang.CNno + "', N'" + Conversions.ToString(objMbrDispatchMang.Shop) + "', N'" + objMbrDispatchMang.receiveBy + "', Convert(datetime,'" + Strings.Format(objMbrDispatchMang.DateDispatch, "dd-MMM-yyyy") + "',108),'" + Conversions.ToString(objMbrDispatchMang.Weight) + "') ";
			objMbrDispatchMang.ActivityLog.SQLType = "INSERT";
			objMbrDispatchMang.ActivityLog.TableName = "tblCardDispatchDtl";
			objMbrDispatchMang.ActivityLog.SQL = commandText;
			UtilityDAL.BuildSQLLog(objMbrDispatchMang.ActivityLog, sqlTransaction);
			objMbrDispatchMang.ActivityLog.FormAction = "Insert";
			objMbrDispatchMang.ActivityLog.LogRef = Conversions.ToString(objMbrDispatchMang.DispatchID);
			objMbrDispatchMang.ActivityLog.RefType = "card_dispatchdtl_id";
			UtilityDAL.BuildActivityLog(objMbrDispatchMang.ActivityLog, sqlTransaction);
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

	public DataTable SelectBatchNO()
	{
		try
		{
			string selectCommandText = "select isnull(MAX(Batch_id),0) AS MaxNO From tblDispatchManagment";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable("tblDispatchManagment");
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

	public bool SelectBatchNO1(string val)
	{
		bool result = default(bool);
		try
		{
			string commandText = "Select Batch_id From tblDispatchManagment";
			SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			if (sqlDataReader.HasRows)
			{
				while (sqlDataReader.Read())
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(sqlDataReader[0], val, TextCompare: true))
					{
						result = true;
						return result;
					}
				}
				result = false;
				return result;
			}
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
		return result;
	}

	public bool IsBatchNoExists(int paramId, string paramBatchNO)
	{
		try
		{
			string commandText = "Select count(*) from tblDispatchManagment where Batch_id='" + paramBatchNO + "' and Dispatch_id<>" + Conversions.ToString(paramId) + "";
			SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			if (sqlDataReader.HasRows)
			{
				short num = default(short);
				while (sqlDataReader.Read())
				{
					num = checked((short)Conversions.ToInteger(sqlDataReader[0]));
				}
				if (num > 0)
				{
					return true;
				}
				return false;
			}
			return false;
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

	public bool AddCustomerInfo(List<CustomerInfoModel> customerInfo)
	{
		try
		{
			SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
			sqlConnection.Open();
			SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
			foreach (CustomerInfoModel item in customerInfo)
			{
				string commandText = "insert into tblCardDispatchMemberDetail Values(" + Conversions.ToString(item.BatchID) + "," + Conversions.ToString(item.CardNO) + "," + Conversions.ToString(item.CustomerCNIC) + ",'" + item.Remarks + "')";
				long RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
			}
			sqlTransaction.Commit();
			return true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public DataTable GetDispatchDetail(int BatchID)
	{
		try
		{
			string selectCommandText = "select card_dispatchdtl_id,Batch_id,CN_no,shop_id,Received_by,weight,Date from tblcarddispatchdtl where Batch_id=" + Conversions.ToString(BatchID) + " ";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable("tblDispatchManagment");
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

	public int GetBatchNo()
	{
		try
		{
			string empty = string.Empty;
			empty = "select isnull(Max(Batch_id),0) as batch_no from tblDispatchManagment";
			SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, empty, null);
			if (sqlDataReader.HasRows)
			{
				sqlDataReader.Read();
				return Conversions.ToInteger(sqlDataReader["batch_no"]);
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
}
