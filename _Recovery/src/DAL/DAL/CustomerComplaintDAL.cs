using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic.CompilerServices;
using Model;

namespace DAL;
public class CustomerComplaintDAL
{
	[DebuggerNonUserCode]
	public CustomerComplaintDAL()
	{
	}

	public DataTable FillcardStatus()
	{
		try
		{
			string selectCommandText = "SELECT     ID, Description  FROM tblMemberCardStatus";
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

	public DataTable FillcmbCustomerComplaint()
	{
		try
		{
			string selectCommandText = "SELECT     ID, Description  FROM tblMemberComplaintStatus";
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

	public DataTable SelectComplaintNO()
	{
		try
		{
			string selectCommandText = "select isnull(MAX(Complaint_Number),0) AS MaxNO From tblMemberComplaint";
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

	public DataTable SelectCardType(int shopId, int customerID)
	{
		try
		{
			string selectCommandText = "SELECT     dbo.tblDefMemberTypes.field_name AS card_type, dbo.tblDefShops.shop_name, RIGHT('000' + tblDefShops.ShopMembershipCode, 3) + '-' + RIGHT('000000' + CONVERT(varchar(6), tblMemberInfo.member_no), 6) + '-' + RIGHT('00' + CONVERT(varchar(2), tblMemberInfo.card_duplicate_no), 2) AS [Card No] FROM         dbo.tblDefMemberTypes INNER JOIN dbo.tblMemberInfo ON dbo.tblDefMemberTypes.member_type_id = dbo.tblMemberInfo.member_type_id INNER JOIN dbo.tblDefShops ON dbo.tblMemberInfo.shop_id = dbo.tblDefShops.shop_id WHERE     (dbo.tblMemberInfo.member_id = " + Conversions.ToString(customerID) + ") AND (dbo.tblMemberInfo.shop_id = " + Conversions.ToString(shopId) + ") ";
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

	public bool Add(CustomerComplaintModel objCustomerComplaint, int shopID)
	{
		bool result = default(bool);
		try
		{
			SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
			sqlConnection.Open();
			SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
			try
			{
				string commandText = "INSERT INTO tblMemberComplaint(member_card_no,Complaint_Number,Complaint_Date,Shop_Id,Complaint_Status_Id,Customer_Id) VALUES('" + objCustomerComplaint.memberCardNo + "','" + Conversions.ToString(objCustomerComplaint.complaintNO) + "','" + Conversions.ToString(objCustomerComplaint.complaintDate) + "','" + Conversions.ToString(shopID) + "','" + Conversions.ToString(objCustomerComplaint.complaintStatus) + "','" + Conversions.ToString(objCustomerComplaint.customerID) + "')  Select Ident_Current('tblMemberComplaint')";
				objCustomerComplaint.complaintID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null)));
				commandText = "INSERT INTO tblMemberComplaint(Complaint_Id,Complaint_Number,Complaint_Date,Shop_Id,Complaint_Status_Id,Customer_Id) VALUES('" + Conversions.ToString(objCustomerComplaint.complaintID) + "','" + Conversions.ToString(objCustomerComplaint.complaintNO) + "','" + Conversions.ToString(objCustomerComplaint.complaintDate) + "','" + Conversions.ToString(shopID) + "','" + Conversions.ToString(objCustomerComplaint.complaintStatus) + "','" + Conversions.ToString(objCustomerComplaint.customerID) + "') ";
				if (AddDetail(objCustomerComplaint, shopID))
				{
					objCustomerComplaint.ActivityLog.SQLType = "INSERT";
					objCustomerComplaint.ActivityLog.TableName = "tblMemberComplaint";
					objCustomerComplaint.ActivityLog.SQL = commandText;
					UtilityDAL.BuildSQLLog(objCustomerComplaint.ActivityLog, sqlTransaction);
					objCustomerComplaint.ActivityLog.FormAction = "Save";
					objCustomerComplaint.ActivityLog.LogRef = Conversions.ToString(objCustomerComplaint.complaintID);
					objCustomerComplaint.ActivityLog.RefType = "Complaint_ID";
					UtilityDAL.BuildActivityLog(objCustomerComplaint.ActivityLog, sqlTransaction);
					sqlTransaction.Commit();
					result = true;
					return result;
				}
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
		catch (Exception ex5)
		{
			ProjectData.SetProjectError(ex5);
			Exception ex6 = ex5;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public bool AddDetail(CustomerComplaintModel objCustomerComplaint, int shopID)
	{
		bool result = default(bool);
		try
		{
			SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
			sqlConnection.Open();
			SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
			try
			{
				string commandText = "INSERT INTO tblMemberComplaintDtl(Card_Status_Id,Complaint_Id,Customer_Comments,Remarks) VALUES('" + Conversions.ToString(objCustomerComplaint.cardStatus) + "','" + Conversions.ToString(objCustomerComplaint.complaintID) + "','" + objCustomerComplaint.comments + "','" + objCustomerComplaint.remarks + "')  Select Ident_Current('tblMemberComplaintDtl')";
				int num = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null)));
				commandText = "INSERT INTO tblMemberComplaintDtl(Id,Card_Status_Id,Complaint_Id,Customer_Comments,Remarks) VALUES('" + Conversions.ToString(num) + "','" + Conversions.ToString(objCustomerComplaint.cardStatus) + "','" + Conversions.ToString(objCustomerComplaint.complaintID) + "','" + objCustomerComplaint.comments + "','" + objCustomerComplaint.remarks + "') ";
				objCustomerComplaint.ActivityLog.SQLType = "INSERT";
				objCustomerComplaint.ActivityLog.TableName = "tblMemberComplaintDtl";
				objCustomerComplaint.ActivityLog.SQL = commandText;
				UtilityDAL.BuildSQLLog(objCustomerComplaint.ActivityLog, sqlTransaction);
				objCustomerComplaint.ActivityLog.FormAction = "Save";
				objCustomerComplaint.ActivityLog.LogRef = Conversions.ToString(objCustomerComplaint.complaintID);
				objCustomerComplaint.ActivityLog.RefType = "Id";
				UtilityDAL.BuildActivityLog(objCustomerComplaint.ActivityLog, sqlTransaction);
				sqlTransaction.Commit();
				result = true;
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
		catch (Exception ex5)
		{
			ProjectData.SetProjectError(ex5);
			Exception ex6 = ex5;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public bool Update(CustomerComplaintModel objCustomerCmplant, int shopID, bool resolved)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		bool result = default(bool);
		try
		{
			string text = "UPDATE tblMemberComplaint SET  member_card_no ='" + objCustomerCmplant.memberCardNo + "',Complaint_Number= '" + Conversions.ToString(objCustomerCmplant.complaintNO) + "',Complaint_Date='" + Conversions.ToString(objCustomerCmplant.complaintDate) + "' ,Shop_Id='" + Conversions.ToString(shopID) + "',Complaint_Status_Id='" + Conversions.ToString(objCustomerCmplant.complaintStatus) + "',Customer_Id='" + Conversions.ToString(objCustomerCmplant.customerID) + "' WHERE Complaint_Id='" + Conversions.ToString(objCustomerCmplant.complaintID) + "'";
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected));
			if (UpdateDetail(objCustomerCmplant, resolved))
			{
				objCustomerCmplant.ActivityLog.SQLType = "UPDATE";
				objCustomerCmplant.ActivityLog.TableName = "tblMemberComplaint";
				objCustomerCmplant.ActivityLog.SQL = text;
				UtilityDAL.BuildSQLLog(objCustomerCmplant.ActivityLog, sqlTransaction);
				objCustomerCmplant.ActivityLog.FormAction = "Update";
				objCustomerCmplant.ActivityLog.LogRef = Conversions.ToString(objCustomerCmplant.complaintID);
				objCustomerCmplant.ActivityLog.RefType = "Complaint_ID";
				UtilityDAL.BuildActivityLog(objCustomerCmplant.ActivityLog, sqlTransaction);
				sqlTransaction.Commit();
				result = true;
				return result;
			}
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
		return result;
	}

	public bool UpdateDetail(CustomerComplaintModel objCustomerComplaint, bool resolved)
	{
		bool result = default(bool);
		try
		{
			SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
			sqlConnection.Open();
			SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
			try
			{
				string text = ((!resolved) ? ("UPDATE tblMemberComplaintDtl SET  Card_Status_Id='" + Conversions.ToString(objCustomerComplaint.cardStatus) + "',Customer_Comments='" + objCustomerComplaint.comments + "',Remarks='" + objCustomerComplaint.remarks + "'WHERE Complaint_Id='" + Conversions.ToString(objCustomerComplaint.complaintID) + "'") : ("UPDATE tblMemberComplaintDtl SET  Card_Status_Id='" + Conversions.ToString(objCustomerComplaint.cardStatus) + "',Customer_Comments='" + objCustomerComplaint.comments + "',Remarks='" + objCustomerComplaint.remarks + "',Resolved_Date='" + Conversions.ToString(objCustomerComplaint.resolvedDate) + "'WHERE Complaint_Id='" + Conversions.ToString(objCustomerComplaint.complaintID) + "'"));
				long RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected);
				objCustomerComplaint.ActivityLog.SQLType = "UPDATE";
				objCustomerComplaint.ActivityLog.TableName = "tblMemberComplaintDtl";
				objCustomerComplaint.ActivityLog.SQL = text;
				UtilityDAL.BuildSQLLog(objCustomerComplaint.ActivityLog, sqlTransaction);
				objCustomerComplaint.ActivityLog.FormAction = "Update";
				objCustomerComplaint.ActivityLog.LogRef = Conversions.ToString(objCustomerComplaint.complaintID);
				objCustomerComplaint.ActivityLog.RefType = "Id";
				UtilityDAL.BuildActivityLog(objCustomerComplaint.ActivityLog, sqlTransaction);
				sqlTransaction.Commit();
				result = true;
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
		catch (Exception ex5)
		{
			ProjectData.SetProjectError(ex5);
			Exception ex6 = ex5;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public bool Deleted(CustomerComplaintModel objCustomerComplant)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		bool result = default(bool);
		try
		{
			string text = "DELETE FROM tblMemberComplaint  WHERE Complaint_Id = '" + Conversions.ToString(objCustomerComplant.complaintID) + "'";
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected));
			if (DeleteDetail(objCustomerComplant))
			{
				objCustomerComplant.ActivityLog.SQLType = "DELETE";
				objCustomerComplant.ActivityLog.TableName = "tblMemberComplaint";
				objCustomerComplant.ActivityLog.SQL = text;
				UtilityDAL.BuildSQLLog(objCustomerComplant.ActivityLog, sqlTransaction);
				objCustomerComplant.ActivityLog.FormAction = "Delete";
				objCustomerComplant.ActivityLog.LogRef = Conversions.ToString(objCustomerComplant.complaintID);
				objCustomerComplant.ActivityLog.RefType = "Complaint_ID";
				UtilityDAL.BuildActivityLog(objCustomerComplant.ActivityLog, sqlTransaction);
				sqlTransaction.Commit();
				result = true;
				return result;
			}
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
		return result;
	}

	public bool DeleteDetail(CustomerComplaintModel objCustomerComplant)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "DELETE FROM tblMemberComplaintDtl  WHERE Complaint_Id = '" + Conversions.ToString(objCustomerComplant.complaintID) + "'";
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected));
			objCustomerComplant.ActivityLog.SQLType = "DELETE";
			objCustomerComplant.ActivityLog.TableName = "tblMemberComplaintDtl";
			objCustomerComplant.ActivityLog.SQL = text;
			UtilityDAL.BuildSQLLog(objCustomerComplant.ActivityLog, sqlTransaction);
			objCustomerComplant.ActivityLog.FormAction = "Delete";
			objCustomerComplant.ActivityLog.LogRef = Conversions.ToString(objCustomerComplant.complaintID);
			objCustomerComplant.ActivityLog.RefType = "Id";
			UtilityDAL.BuildActivityLog(objCustomerComplant.ActivityLog, sqlTransaction);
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

	public DataTable GetRecordCardstats(string WhereClause)
	{
		try
		{
			string text = "ORDER BY dbo.tblMemberComplaint.Complaint_Number";
			string text2 = "SELECT     tblMemberComplaint.Complaint_Id, tblMemberComplaint.Complaint_Number, tblMemberComplaint.Complaint_Date, tblMemberComplaintDtl.Resolved_Date, tblMemberComplaint.Complaint_Status_Id,tblMemberComplaintStatus.Description as [Complaint Status], tblMemberInfo.member_name AS [Customer Name], tblDefShops.shop_name , RIGHT('000' + tblDefShops.ShopMembershipCode, 3) + '-' + RIGHT('000000' + CONVERT(varchar(6), tblMemberInfo.member_no), 6) + '-' + RIGHT('00' + CONVERT(varchar(2), tblMemberInfo.card_duplicate_no), 2) AS [Customer No],tblDefMemberTypes.field_name AS [Card Type], tblMemberCardStatus.Description AS [Card Status],tblMemberComplaintDtl.Remarks, tblMemberComplaintDtl.Card_Status_Id,    tblMemberComplaintDtl.Customer_Comments, tblMemberInfo.member_id, tblMemberComplaint.Shop_Id,  tblMemberComplaint.member_card_no    FROM         tblMemberComplaint INNER JOIN tblMemberComplaintDtl ON tblMemberComplaint.Complaint_Id = tblMemberComplaintDtl.Complaint_Id INNER JOIN tblMemberInfo ON tblMemberComplaint.Shop_Id = tblMemberInfo.shop_id AND tblMemberComplaint.Customer_Id = tblMemberInfo.member_id INNER JOIN tblDefMemberTypes ON tblMemberInfo.member_type_id = tblDefMemberTypes.member_type_id INNER JOIN tblMemberCardStatus ON tblMemberComplaintDtl.Card_Status_Id = tblMemberCardStatus.Id INNER JOIN tblDefShops ON tblMemberInfo.shop_id = tblDefShops.shop_id INNER JOIN tblMemberComplaintStatus ON tblMemberComplaint.Complaint_Status_Id = tblMemberComplaintStatus.Id ";
			text2 = text2 + WhereClause + text;
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(text2, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable("tblMemberComplaint");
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

	public DataTable ComplaintNumber()
	{
		try
		{
			string selectCommandText = "select Complaint_Id,Complaint_Number from tblMemberComplaint";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable("tblMemberComplaint");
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

	public DataTable CustomerNumber()
	{
		try
		{
			string selectCommandText = " SELECT     dbo.tblMemberInfo.member_id,RIGHT('000' + tblDefShops.ShopMembershipCode, 3) + '-' + RIGHT('000000' + CONVERT(varchar(6), tblMemberInfo.member_no), 6) + '-' + RIGHT('00' + CONVERT(varchar(2), tblMemberInfo.card_duplicate_no), 2) AS [Card No]  FROM         dbo.tblDefMemberTypes INNER JOIN dbo.tblMemberInfo ON dbo.tblDefMemberTypes.member_type_id =  dbo.tblMemberInfo.member_type_id INNER JOIN dbo.tblDefShops ON dbo.tblMemberInfo.shop_id = dbo.tblDefShops.shop_id  ";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable("tblMemberComplaint");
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

	public DataTable GetIsResolved(int ComplaintNo)
	{
		try
		{
			string empty = string.Empty;
			empty = "Select Is_resolved from tblmemberComplaintstatus where id=" + Conversions.ToString(ComplaintNo) + "";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(empty, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable("tblmemberComplaintstatus");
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

	public DataTable GetComplaintDate(int complaintNum)
	{
		try
		{
			string empty = string.Empty;
			empty = "select complaint_date from tblmembercomplaint where complaint_number=" + Conversions.ToString(complaintNum) + "";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(empty, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable("tblMemberComplaint");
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
}
