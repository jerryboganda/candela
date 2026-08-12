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
public class MemberConfigurationDAL
{
	[DebuggerNonUserCode]
	public MemberConfigurationDAL()
	{
	}

	public bool Add(MemberConfigurationModel objMemberConfg)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string commandText = "Insert INTO tblMemberCardStatus(Code,Description,Remarks) Values('" + objMemberConfg.Code + "','" + objMemberConfg.Description + "','" + objMemberConfg.Remarks + "') Select Ident_Current('tblMemberCardStatus')";
			objMemberConfg.ID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null)));
			commandText = "Insert INTO tblMemberCardStatus(Id,Code,Description,Remarks) Values('" + Conversions.ToString(objMemberConfg.ID) + "','" + objMemberConfg.Code + "','" + objMemberConfg.Description + "','" + objMemberConfg.Remarks + "')";
			objMemberConfg.ActivityLog.SQLType = "INSERT";
			objMemberConfg.ActivityLog.TableName = "tblMemberCardStatus";
			objMemberConfg.ActivityLog.SQL = commandText;
			objMemberConfg.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objMemberConfg.ActivityLog, sqlTransaction);
			objMemberConfg.ActivityLog.FormAction = "Save";
			objMemberConfg.ActivityLog.LogRef = Conversions.ToString(objMemberConfg.ID);
			objMemberConfg.ActivityLog.RefType = "ID";
			UtilityDAL.BuildActivityLog(objMemberConfg.ActivityLog, sqlTransaction);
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

	public bool AddComplaint(MemberConfigurationModel objMemberConfg, bool Is_Resolved)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string empty = string.Empty;
			if (Is_Resolved)
			{
				empty = "select count(*) from tblMemberComplaintStatus where Is_Resolved='True'";
				SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, empty, null);
				if (sqlDataReader.HasRows)
				{
					empty = "Update tblMemberComplaintStatus set Is_Resolved='False' where Is_Resolved='True'";
					SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, empty, null);
					objMemberConfg.ActivityLog.SQLType = "UPDATE";
					objMemberConfg.ActivityLog.TableName = "tblMemberComplaintStatus";
					objMemberConfg.ActivityLog.SQL = empty;
					objMemberConfg.ActivityLog.ShopID = -1;
					UtilityDAL.BuildSQLLog(objMemberConfg.ActivityLog, sqlTransaction);
					objMemberConfg.ActivityLog.FormAction = "UPDATE";
					objMemberConfg.ActivityLog.LogRef = Conversions.ToString(objMemberConfg.ID);
					objMemberConfg.ActivityLog.RefType = "ID";
					UtilityDAL.BuildActivityLog(objMemberConfg.ActivityLog, sqlTransaction);
				}
			}
			empty = "Insert INTO tblMemberComplaintStatus(Code,Description,Remarks,Is_Resolved) Values('" + objMemberConfg.Code + "','" + objMemberConfg.Description + "','" + objMemberConfg.Remarks + "','" + Conversions.ToString(Is_Resolved) + "') Select Ident_Current('tblMemberComplaintStatus')";
			objMemberConfg.ID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null)));
			empty = "Insert INTO tblMemberComplaintStatus(Id,Code,Description,Remarks,Is_Resolved) Values('" + Conversions.ToString(objMemberConfg.ID) + "','" + objMemberConfg.Code + "','" + objMemberConfg.Description + "','" + objMemberConfg.Remarks + "','" + Conversions.ToString(Is_Resolved) + "')";
			objMemberConfg.ActivityLog.SQLType = "INSERT";
			objMemberConfg.ActivityLog.TableName = "tblMemberComplaintStatus";
			objMemberConfg.ActivityLog.SQL = empty;
			objMemberConfg.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objMemberConfg.ActivityLog, sqlTransaction);
			objMemberConfg.ActivityLog.FormAction = "Save";
			objMemberConfg.ActivityLog.LogRef = Conversions.ToString(objMemberConfg.ID);
			objMemberConfg.ActivityLog.RefType = "ID";
			UtilityDAL.BuildActivityLog(objMemberConfg.ActivityLog, sqlTransaction);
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

	public bool AddTransactionType(MemberConfigurationModel objMemberConfg, bool Dispatch)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string commandText;
			if (Dispatch)
			{
				commandText = "select count(*) from tblMemberTransType where IsDispatchOut='True'";
				SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
				if (sqlDataReader.HasRows)
				{
					commandText = "Update tblMemberTransType set IsDispatchOut='False' where IsDispatchOut='True'";
					SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, commandText, null);
					objMemberConfg.ActivityLog.SQLType = "UPDATE";
					objMemberConfg.ActivityLog.TableName = "tblMemberTransType";
					objMemberConfg.ActivityLog.SQL = commandText;
					objMemberConfg.ActivityLog.ShopID = -1;
					UtilityDAL.BuildSQLLog(objMemberConfg.ActivityLog, sqlTransaction);
					objMemberConfg.ActivityLog.FormAction = "UPDATE";
					objMemberConfg.ActivityLog.LogRef = Conversions.ToString(objMemberConfg.ID);
					objMemberConfg.ActivityLog.RefType = "ID";
					UtilityDAL.BuildActivityLog(objMemberConfg.ActivityLog, sqlTransaction);
				}
			}
			commandText = "Insert INTO tblMemberTransType(Code,Description,IsDispatchOut,Remarks) Values('" + objMemberConfg.Code + "','" + objMemberConfg.Description + "','" + Conversions.ToString(Dispatch) + "','" + objMemberConfg.Remarks + "')Select Ident_Current('tblMemberTransType')";
			objMemberConfg.ID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null)));
			commandText = "Insert INTO tblMemberTransType(Id,Code,Description,IsDispatchOut,Remarks) Values('" + Conversions.ToString(objMemberConfg.ID) + "','" + objMemberConfg.Code + "','" + objMemberConfg.Description + "','" + Conversions.ToString(Dispatch) + "','" + objMemberConfg.Remarks + "')";
			objMemberConfg.ActivityLog.SQLType = "INSERT";
			objMemberConfg.ActivityLog.TableName = "tblMemberTransType";
			objMemberConfg.ActivityLog.SQL = commandText;
			objMemberConfg.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objMemberConfg.ActivityLog, sqlTransaction);
			objMemberConfg.ActivityLog.FormAction = "Save";
			objMemberConfg.ActivityLog.LogRef = Conversions.ToString(objMemberConfg.ID);
			objMemberConfg.ActivityLog.RefType = "ID";
			UtilityDAL.BuildActivityLog(objMemberConfg.ActivityLog, sqlTransaction);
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
			string selectCommandText = "Select ID,Code,Description,Remarks from tblMemberCardStatus";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable("tblMemberCardStatus");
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

	public DataTable GetAllComplaint(string strCondition = "")
	{
		try
		{
			string selectCommandText = "Select ID,Code,Description,Remarks,Is_Resolved from tblMemberComplaintStatus";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable("tblMemberComplaintStatus");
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

	public DataTable GetAllTransType(string strCondition = "")
	{
		try
		{
			string selectCommandText = "Select ID,Code,Description,Remarks,isDispatchOut from tblMemberTransType";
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

	public bool Deleted(MemberConfigurationModel objMembrConfg)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "DELETE FROM tblMemberCardStatus  WHERE id = '" + Conversions.ToString(objMembrConfg.ID) + "'";
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected));
			objMembrConfg.ActivityLog.SQLType = "DELETE";
			objMembrConfg.ActivityLog.TableName = "tblMemberCardStatus";
			objMembrConfg.ActivityLog.SQL = text;
			objMembrConfg.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objMembrConfg.ActivityLog, sqlTransaction);
			objMembrConfg.ActivityLog.FormAction = "Delete";
			objMembrConfg.ActivityLog.LogRef = Conversions.ToString(objMembrConfg.ID);
			objMembrConfg.ActivityLog.RefType = "id";
			UtilityDAL.BuildActivityLog(objMembrConfg.ActivityLog, sqlTransaction);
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

	public bool DeleteComplaint(MemberConfigurationModel objMembrConfg)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "DELETE FROM tblMemberComplaintStatus  WHERE id = '" + Conversions.ToString(objMembrConfg.ID) + "'";
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected));
			objMembrConfg.ActivityLog.SQLType = "DELETE";
			objMembrConfg.ActivityLog.TableName = "tblMemberComplaintStatus";
			objMembrConfg.ActivityLog.SQL = text;
			objMembrConfg.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objMembrConfg.ActivityLog, sqlTransaction);
			objMembrConfg.ActivityLog.FormAction = "Delete";
			objMembrConfg.ActivityLog.LogRef = Conversions.ToString(objMembrConfg.ID);
			objMembrConfg.ActivityLog.RefType = "id";
			UtilityDAL.BuildActivityLog(objMembrConfg.ActivityLog, sqlTransaction);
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

	public bool DeleteTransType(MemberConfigurationModel objMembrConfg)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "DELETE FROM tblMemberTransType  WHERE id = '" + Conversions.ToString(objMembrConfg.ID) + "'";
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected));
			objMembrConfg.ActivityLog.SQLType = "DELETE";
			objMembrConfg.ActivityLog.TableName = "tblMemberTransType";
			objMembrConfg.ActivityLog.SQL = text;
			objMembrConfg.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objMembrConfg.ActivityLog, sqlTransaction);
			objMembrConfg.ActivityLog.FormAction = "Delete";
			objMembrConfg.ActivityLog.LogRef = Conversions.ToString(objMembrConfg.ID);
			objMembrConfg.ActivityLog.RefType = "id";
			UtilityDAL.BuildActivityLog(objMembrConfg.ActivityLog, sqlTransaction);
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

	public bool Update(MemberConfigurationModel objMemberConfg)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "UPDATE tblMemberCardStatus SET  Code = '" + objMemberConfg.Code + "' ,  Description = '" + objMemberConfg.Description + "' ,  Remarks = '" + objMemberConfg.Remarks + "'  WHERE id = '" + Conversions.ToString(objMemberConfg.ID) + "'";
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected);
			objMemberConfg.ActivityLog.SQLType = "UPDATE";
			objMemberConfg.ActivityLog.TableName = "tblMemberCardStatus";
			objMemberConfg.ActivityLog.SQL = text;
			objMemberConfg.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objMemberConfg.ActivityLog, sqlTransaction);
			objMemberConfg.ActivityLog.FormAction = "Update";
			objMemberConfg.ActivityLog.LogRef = Conversions.ToString(objMemberConfg.ID);
			objMemberConfg.ActivityLog.RefType = "id";
			UtilityDAL.BuildActivityLog(objMemberConfg.ActivityLog, sqlTransaction);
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

	public bool UpdateComplaint(MemberConfigurationModel objMemberConfg)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "UPDATE tblMemberComplaintStatus SET  Code = '" + objMemberConfg.Code + "',  Description = '" + objMemberConfg.Description + "',  Remarks = '" + objMemberConfg.Remarks + "'  WHERE id = '" + Conversions.ToString(objMemberConfg.ID) + "'";
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected);
			objMemberConfg.ActivityLog.SQLType = "UPDATE";
			objMemberConfg.ActivityLog.TableName = "tblMemberComplaintStatus";
			objMemberConfg.ActivityLog.SQL = text;
			objMemberConfg.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objMemberConfg.ActivityLog, sqlTransaction);
			objMemberConfg.ActivityLog.FormAction = "Update";
			objMemberConfg.ActivityLog.LogRef = Conversions.ToString(objMemberConfg.ID);
			objMemberConfg.ActivityLog.RefType = "id";
			UtilityDAL.BuildActivityLog(objMemberConfg.ActivityLog, sqlTransaction);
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

	public bool UpdateTransactionType(MemberConfigurationModel objMemberConfg)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "UPDATE tblMemberTransType SET  Code = '" + objMemberConfg.Code + "',  Description = '" + objMemberConfg.Description + "',  Remarks = '" + objMemberConfg.Remarks + "'  WHERE id = '" + Conversions.ToString(objMemberConfg.ID) + "'";
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected);
			objMemberConfg.ActivityLog.SQLType = "UPDATE";
			objMemberConfg.ActivityLog.TableName = "tblMemberTransType";
			objMemberConfg.ActivityLog.SQL = text;
			objMemberConfg.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objMemberConfg.ActivityLog, sqlTransaction);
			objMemberConfg.ActivityLog.FormAction = "Update";
			objMemberConfg.ActivityLog.LogRef = Conversions.ToString(objMemberConfg.ID);
			objMemberConfg.ActivityLog.RefType = "id";
			UtilityDAL.BuildActivityLog(objMemberConfg.ActivityLog, sqlTransaction);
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

	public bool AddDispatchCategory(MemberConfigurationModel objMemberConfg)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string commandText = "INSERT INTO tblCardDispatchCategory (Name , Remarks)  VALUES ( '" + objMemberConfg.Description + "', N'" + objMemberConfg.Remarks + "') Select Ident_Current('tblCardDispatchCategory')";
			objMemberConfg.ID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null)));
			commandText = "INSERT INTO tblCardDispatchCategory (id,Name , Remarks)  VALUES ( '" + Conversions.ToString(objMemberConfg.ID) + "','" + objMemberConfg.Description + "', N'" + objMemberConfg.Remarks + "') ";
			objMemberConfg.ActivityLog.SQLType = "INSERT";
			objMemberConfg.ActivityLog.TableName = "tblCardDispatchCategory";
			objMemberConfg.ActivityLog.SQL = commandText;
			objMemberConfg.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objMemberConfg.ActivityLog, sqlTransaction);
			objMemberConfg.ActivityLog.FormAction = "Insert";
			objMemberConfg.ActivityLog.LogRef = Conversions.ToString(objMemberConfg.ID);
			objMemberConfg.ActivityLog.RefType = "id";
			UtilityDAL.BuildActivityLog(objMemberConfg.ActivityLog, sqlTransaction);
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

	public DataTable GetAllCardDispatch(string strCondition = "")
	{
		try
		{
			string selectCommandText = "SELECT id,Name as [Title],Remarks FROM tblCardDispatchCategory";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable("tblCardDispatchCategory");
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

	public bool UpdateCardDispatch(MemberConfigurationModel objMemberConfig)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "UPDATE tblCardDispatchCategory SET  Name = '" + objMemberConfig.Description + "',  Remarks = '" + objMemberConfig.Remarks + "'  WHERE id = '" + Conversions.ToString(objMemberConfig.ID) + "'";
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected));
			objMemberConfig.ActivityLog.SQLType = "UPDATE";
			objMemberConfig.ActivityLog.TableName = "tblCardDispatchCategory";
			objMemberConfig.ActivityLog.SQL = text;
			objMemberConfig.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objMemberConfig.ActivityLog, sqlTransaction);
			objMemberConfig.ActivityLog.FormAction = "Update";
			objMemberConfig.ActivityLog.LogRef = Conversions.ToString(objMemberConfig.ID);
			objMemberConfig.ActivityLog.RefType = "id";
			UtilityDAL.BuildActivityLog(objMemberConfig.ActivityLog, sqlTransaction);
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

	public bool DeleteCardDispatch(MemberConfigurationModel mobjMemberConfg)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "DELETE FROM tblCardDispatchCategory  WHERE id = '" + Conversions.ToString(mobjMemberConfg.ID) + "'";
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected));
			mobjMemberConfg.ActivityLog.SQLType = "DELETE";
			mobjMemberConfg.ActivityLog.TableName = "tblCardDispatchCategory";
			mobjMemberConfg.ActivityLog.SQL = text;
			mobjMemberConfg.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(mobjMemberConfg.ActivityLog, sqlTransaction);
			mobjMemberConfg.ActivityLog.FormAction = "Delete";
			mobjMemberConfg.ActivityLog.LogRef = Conversions.ToString(mobjMemberConfg.ID);
			mobjMemberConfg.ActivityLog.RefType = "id";
			UtilityDAL.BuildActivityLog(mobjMemberConfg.ActivityLog, sqlTransaction);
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

	public bool SelectcardCode(string val)
	{
		bool result = default(bool);
		try
		{
			string commandText = "Select Code From tblMemberCardStatus";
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

	public bool SelectComplaintCode(string val)
	{
		bool result = default(bool);
		try
		{
			string commandText = "Select Code From tblMemberComplaintStatus";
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

	public bool SelectTransCode(string val)
	{
		bool result = default(bool);
		try
		{
			string commandText = "Select Code From tblMemberTransType";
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

	public bool IsCardCodeExists(int paramId, string paramCode)
	{
		try
		{
			string commandText = "Select count(*) from tblMemberCardStatus where Code='" + paramCode + "' and Id<>" + Conversions.ToString(paramId) + "";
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

	public bool IsComplaintCodeExists(int paramId, string paramCode)
	{
		try
		{
			string commandText = "Select count(*) from tblMemberComplaintStatus where Code='" + paramCode + "' and Id<>" + Conversions.ToString(paramId) + "";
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

	public bool IsTransCodeExists(int paramId, string paramCode)
	{
		try
		{
			string commandText = "Select count(*) from tblMemberTransType where Code='" + paramCode + "' and Id<>" + Conversions.ToString(paramId) + "";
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

	public DataTable GetAllLCConfgiration(string strCondition = "")
	{
		try
		{
			string selectCommandText = "  SELECT     lc_config_no AS [Configuration No], lc_config_name AS [Configuration Name], lc_config_value AS [Configuration Value] FROM         tblLoyatyClubConfiguration where lc_config_name='Terms_Conditions'ORDER BY [Configuration No]";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetLoyaltyClubConfigurationList.ToString());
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

	public bool AddLoyaltyClubConfigurations(LoyaltyClubConfig ArrLoyaltyClubConfig)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			LoyaltyClubConfig loyaltyClubConfig = default(LoyaltyClubConfig);
			string text = default(string);
			foreach (LoyaltyClubConfig item in ArrLoyaltyClubConfig.LoyaltyClubConfig_ARRAYLIST)
			{
				loyaltyClubConfig = item;
				long RecrodAffected;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(loyaltyClubConfig.lc_config_name, "Customers_Benifits", TextCompare: true) == 0)
				{
					DataRow dataRow = new DALReports().ReturnDataRow("Select * from tblLoyatyClubConfiguration where lc_config_name='Customers_Benifits' and  lc_CardType_ID=" + Conversions.ToString(loyaltyClubConfig.lc_CardType_ID) + "", sqlTransaction);
					if (dataRow == null)
					{
						text = "Insert into tblLoyatyClubConfiguration(lc_config_no,lc_config_name,lc_config_value,lc_cardType_ID) Values(1,'Customers_Benifits',''," + Conversions.ToString(loyaltyClubConfig.lc_CardType_ID) + ") ";
						string commandText = text;
						RecrodAffected = 0L;
						SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
					}
				}
				text = " UPDATE tblLoyatyClubConfiguration SET  lc_config_value = '" + loyaltyClubConfig.lc_config_value + "'  WHERE lc_config_name = '" + loyaltyClubConfig.lc_config_name + "'";
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(loyaltyClubConfig.lc_config_name, "Customers_Benifits", TextCompare: true) == 0)
				{
					text = text + " And lc_cardType_ID=" + Conversions.ToString(loyaltyClubConfig.lc_CardType_ID) + " ";
				}
				string commandText2 = text;
				RecrodAffected = 0L;
				Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected));
			}
			loyaltyClubConfig.ActivityLog.SQLType = "UPDATE";
			loyaltyClubConfig.ActivityLog.TableName = "tblLoyatyClubConfiguration";
			loyaltyClubConfig.ActivityLog.SQL = text;
			loyaltyClubConfig.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(loyaltyClubConfig.ActivityLog, sqlTransaction);
			loyaltyClubConfig.ActivityLog.FormAction = "Update";
			UtilityDAL.BuildActivityLog(loyaltyClubConfig.ActivityLog, sqlTransaction);
			sqlTransaction.Commit();
			bool result = default(bool);
			return result;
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

	public string GetLoyaltyClubConfigurationValue(string Key)
	{
		string result = "";
		try
		{
			string commandText = " SELECT     lc_config_no AS [Configuration No], lc_config_name AS [Configuration Name], IsNull(lc_config_value,'') AS [Configuration Value] FROM         tblLoyatyClubConfiguration where lc_config_name='" + Key + "'ORDER BY [Configuration No]";
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader.HasRows)
				{
					while (sqlDataReader.Read())
					{
						result = Conversions.ToString(sqlDataReader["Configuration Value"]);
					}
				}
			}
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public string GetPinCode(int memberID, int membershopID)
	{
		string result = string.Empty;
		try
		{
			string commandText = "Select card_pin_code from tblmemberinfo where member_id=" + Conversions.ToString(memberID) + " and Shop_id=" + Conversions.ToString(membershopID) + "";
			SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			if (sqlDataReader.HasRows)
			{
				sqlDataReader.Read();
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(sqlDataReader[0])))
				{
					result = global::Utility.Utility.SymmetricEncryption.Decrypt(Conversions.ToString(sqlDataReader[0]), "f");
				}
			}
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
