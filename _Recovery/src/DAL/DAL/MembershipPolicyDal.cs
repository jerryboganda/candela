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
public class MembershipPolicyDal
{
	[DebuggerNonUserCode]
	public MembershipPolicyDal()
	{
	}

	public int GetMemberTypeID(string memberTypeName)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string commandText = "SELECT member_type_id FROM tblDefMemberTypes WHERE field_name='" + memberTypeName + "'";
			return Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null));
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

	public bool Add(MembershipPolicyModel objMbrshppolicy)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string commandText = "INSERT INTO tblDefGroupPolicy (member_type_id , Policy_Name, Min_pointOf_Redemption, One_Point_equal)  VALUES ( " + Conversions.ToString(objMbrshppolicy.membertypeid) + ", N'" + objMbrshppolicy.policyName + "', " + Conversions.ToString(objMbrshppolicy.minPointredemtion) + ", " + Conversions.ToString(objMbrshppolicy.onePointEqual) + ")  Select Ident_Current('tblDefGroupPolicy')";
			objMbrshppolicy.policyID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null)));
			commandText = "INSERT INTO tblDefGroupPolicy (Group_policyID,member_type_id , Policy_Name, Min_pointOf_Redemption, One_Point_equal)  VALUES ( " + Conversions.ToString(objMbrshppolicy.policyID) + "," + Conversions.ToString(objMbrshppolicy.membertypeid) + ", N'" + objMbrshppolicy.policyName + "', " + Conversions.ToString(objMbrshppolicy.minPointredemtion) + ", " + Conversions.ToString(objMbrshppolicy.onePointEqual) + ") ";
			objMbrshppolicy.ActivityLog.SQLType = "INSERT";
			objMbrshppolicy.ActivityLog.TableName = "tblDefGroupPolicy";
			objMbrshppolicy.ActivityLog.SQL = commandText;
			UtilityDAL.BuildSQLLog(objMbrshppolicy.ActivityLog, sqlTransaction);
			commandText = "insert into tbldefgrouppolicy (group_policyid,member_type_id , policy_name, min_pointof_redemption, one_point_equal, candela_client_id)  values ( " + Conversions.ToString(objMbrshppolicy.policyID) + "," + Conversions.ToString(objMbrshppolicy.membertypeid) + ", '" + objMbrshppolicy.policyName + "', " + Conversions.ToString(objMbrshppolicy.minPointredemtion) + ", " + Conversions.ToString(objMbrshppolicy.onePointEqual) + ", " + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + ") ";
			objMbrshppolicy.ActivityLog.SQLType = "Insert";
			objMbrshppolicy.ActivityLog.TableName = "tbldefgrouppolicy";
			objMbrshppolicy.ActivityLog.SQL = commandText;
			objMbrshppolicy.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLogForWebstore(objMbrshppolicy.ActivityLog, sqlTransaction);
			int num = 0;
			foreach (DataRow row in objMbrshppolicy.dtLineItems.Rows)
			{
				commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(" insert into tbldefGroupPolicyDetail (Group_policyID , Cash_Discount ,Cash_Dis_During_Sales, Points_Dis_During_Sales, Points , Line_Item_ID) Values  (" + Conversions.ToString(objMbrshppolicy.policyID), " , "), row["Cash Discount %"]), ", "), row["Cash Dis During Sales %"]), ", "), row["Points Dis During Sales %"]), ", "), row["Points %"]), " ,"), row["line_Item_Id"]), ") Select Ident_Current('tbldefGroupPolicyDetail')"));
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null));
				objMbrshppolicy.ActivityLog.SQLType = "INSERT";
				objMbrshppolicy.ActivityLog.TableName = "tbldefGroupPolicyDetail";
				objMbrshppolicy.ActivityLog.SQL = commandText;
				UtilityDAL.BuildSQLLog(objMbrshppolicy.ActivityLog, sqlTransaction);
				commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(" insert into tbldefgrouppolicydetail (pk_id, group_policyid , cash_discount ,cash_dis_during_sales, points_dis_during_sales, points , line_item_id, candela_client_id) values  ( " + Conversions.ToString(num), " ,"), Conversions.ToString(objMbrshppolicy.policyID)), " , "), row["Cash Discount %"]), ", "), row["Cash Dis During Sales %"]), ", "), row["Points Dis During Sales %"]), ", "), row["Points %"]), " ,"), row["line_Item_Id"]), ", "), global::Utility.Utility.gintWebStoreID), ")"));
				objMbrshppolicy.ActivityLog.SQLType = "Insert";
				objMbrshppolicy.ActivityLog.TableName = "tbldefgrouppolicydetail";
				objMbrshppolicy.ActivityLog.SQL = commandText;
				objMbrshppolicy.ActivityLog.ShopID = -1;
				UtilityDAL.BuildSQLLogForWebstore(objMbrshppolicy.ActivityLog, sqlTransaction);
			}
			objMbrshppolicy.ActivityLog.FormAction = "Insert";
			objMbrshppolicy.ActivityLog.LogRef = Conversions.ToString(objMbrshppolicy.policyID);
			objMbrshppolicy.ActivityLog.RefType = "Group_policyID";
			UtilityDAL.BuildActivityLog(objMbrshppolicy.ActivityLog, sqlTransaction);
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

	public bool AddBDPoints(MembershipPolicyModel objBDPolicy)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat("INSERT INTO tblDefBirthdayPolicy (member_type_id , Points, Double_Points)  VALUES ( " + Conversions.ToString(objBDPolicy.BdMemberTypeID), ", '"), Conversions.ToString(objBDPolicy.BirthdayPoints)), "', "), Interaction.IIf(objBDPolicy.DoubleLoyaltyPoints, 1, 0)), ") "), " Select Ident_Current('tblDefBirthdayPolicy')"));
			objBDPolicy.BirthdayID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null)));
			commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("INSERT INTO tblDefBirthdayPolicy (Group_policyID,member_type_id , Points, Double_Points)  VALUES ( " + Conversions.ToString(objBDPolicy.BirthdayID), ","), Conversions.ToString(objBDPolicy.BdMemberTypeID)), ", "), Conversions.ToString(objBDPolicy.BirthdayPoints)), ", "), Interaction.IIf(objBDPolicy.DoubleLoyaltyPoints, 1, 0)), ") "));
			objBDPolicy.ActivityLog.SQLType = "INSERT";
			objBDPolicy.ActivityLog.TableName = "tblDefBirthdayPolicy";
			objBDPolicy.ActivityLog.SQL = commandText;
			UtilityDAL.BuildSQLLog(objBDPolicy.ActivityLog, sqlTransaction);
			objBDPolicy.ActivityLog.FormAction = "Insert";
			objBDPolicy.ActivityLog.LogRef = Conversions.ToString(objBDPolicy.BirthdayID);
			objBDPolicy.ActivityLog.RefType = "Group_policyID";
			UtilityDAL.BuildActivityLog(objBDPolicy.ActivityLog, sqlTransaction);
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

	public DataTable GetAllBDRecords(string strCondition = "")
	{
		try
		{
			string selectCommandText = "SELECT   tblDefBirthdayPolicy.Group_policyID as [Group Policy Id],  tblDefMemberTypes.field_name as [Customer Type  Name],  tblDefBirthdayPolicy.Points as [Birthday Points],ISNULL(tblDefBirthdayPolicy.[Double_Points],0) as [DoublePoints]  FROM  tblDefBirthdayPolicy JOIN  tblDefMemberTypes ON tblDefMemberTypes.member_type_id = tblDefBirthdayPolicy.member_type_id ";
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

	public bool UpdateBDPoints(MembershipPolicyModel objBirthdaypoints)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("UPDATE tblDefBirthdayPolicy SET  member_type_id = " + Conversions.ToString(objBirthdaypoints.BdMemberTypeID), ", "), "Points = "), Conversions.ToString(objBirthdaypoints.BirthdayPoints)), ", "), " Double_Points = "), Interaction.IIf(objBirthdaypoints.DoubleLoyaltyPoints, 1, 0)), " "), "  WHERE Group_policyID = "), objBirthdaypoints.BirthdayID));
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected);
			objBirthdaypoints.ActivityLog.SQLType = "UPDATE";
			objBirthdaypoints.ActivityLog.TableName = "tblDefBirthdayPolicy";
			objBirthdaypoints.ActivityLog.SQL = text;
			UtilityDAL.BuildSQLLog(objBirthdaypoints.ActivityLog, sqlTransaction);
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

	public bool DeleteBDPoints(MembershipPolicyModel objBirthdaypoints)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "DELETE FROM tblDefBirthdayPolicy  WHERE Group_policyID = " + Conversions.ToString(objBirthdaypoints.BirthdayID);
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected));
			objBirthdaypoints.ActivityLog.SQLType = "DELETE";
			objBirthdaypoints.ActivityLog.TableName = "tblDefGroupPolicy";
			objBirthdaypoints.ActivityLog.SQL = text;
			UtilityDAL.BuildSQLLog(objBirthdaypoints.ActivityLog, sqlTransaction);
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
			string selectCommandText = "Select     tblDefGroupPolicy.Group_policyID, tblDefGroupPolicy.member_type_id, tblDefGroupPolicy.Policy_Name, tblDefGroupPolicy.Cash_Discount,   tblDefGroupPolicy.Points,tblDefMemberTypes.field_name , tblDefGroupPolicy.Switch_after_points, tblDefGroupPolicy.One_point_equal, tblDefGroupPolicy.Min_pointOf_Redemption,   tblDefGroupPolicy.Nearto_Expire, tblDefMemberTypes.field_name As MembertypeName, tblDefGroupPolicy.SwitchTo  FROM         tblDefGroupPolicy INNER JOIN                    tblDefMemberTypes On tblDefGroupPolicy.member_type_id = tblDefMemberTypes.member_type_id ";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable("tblDefGroupPolicy");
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

	public DataTable FillcOmbo()
	{
		try
		{
			string selectCommandText = "Select     member_type_id, field_name  FROM         tblDefMemberTypes";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable("tblDefMemberTypes");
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

	public bool Update(MembershipPolicyModel objMbrshpPolicy)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "UPDATE tblDefGroupPolicy Set  member_type_id = " + Conversions.ToString(objMbrshpPolicy.membertypeid) + ",  Policy_Name = N'" + objMbrshpPolicy.policyName + "',  Min_pointOf_Redemption = " + Conversions.ToString(objMbrshpPolicy.minPointredemtion) + ", One_Point_equal = " + Conversions.ToString(objMbrshpPolicy.onePointEqual) + " WHERE Group_policyID = " + Conversions.ToString(objMbrshpPolicy.policyID);
			string commandText = text;
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected));
			objMbrshpPolicy.ActivityLog.SQLType = "UPDATE";
			objMbrshpPolicy.ActivityLog.TableName = "tblDefGroupPolicy";
			objMbrshpPolicy.ActivityLog.SQL = text;
			UtilityDAL.BuildSQLLog(objMbrshpPolicy.ActivityLog, sqlTransaction);
			text = "update tbldefgrouppolicy set  member_type_id = " + Conversions.ToString(objMbrshpPolicy.membertypeid) + ",  policy_name = '" + objMbrshpPolicy.policyName + "',  min_pointof_redemption = " + Conversions.ToString(objMbrshpPolicy.minPointredemtion) + ", one_point_equal = " + Conversions.ToString(objMbrshpPolicy.onePointEqual) + " where group_policyid = " + Conversions.ToString(objMbrshpPolicy.policyID) + " and candela_client_id =  " + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + " ";
			objMbrshpPolicy.ActivityLog.SQLType = "Update";
			objMbrshpPolicy.ActivityLog.TableName = "tblDefGroupPolicy";
			objMbrshpPolicy.ActivityLog.SQL = text;
			objMbrshpPolicy.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLogForWebstore(objMbrshpPolicy.ActivityLog, sqlTransaction);
			text = "delete from tbldefGroupPolicyDetail WHERE Group_policyID = " + Conversions.ToString(objMbrshpPolicy.policyID);
			string commandText2 = text;
			RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected);
			objMbrshpPolicy.ActivityLog.SQLType = "Delete";
			objMbrshpPolicy.ActivityLog.TableName = "tbldefGroupPolicyDetail";
			objMbrshpPolicy.ActivityLog.SQL = text;
			UtilityDAL.BuildSQLLog(objMbrshpPolicy.ActivityLog, sqlTransaction);
			text = "delete from tbldefgrouppolicydetail where group_policyid = " + Conversions.ToString(objMbrshpPolicy.policyID) + " and candela_client_id =  " + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + " ";
			objMbrshpPolicy.ActivityLog.SQLType = "Delete";
			objMbrshpPolicy.ActivityLog.TableName = "tbldefgrouppolicydetail";
			objMbrshpPolicy.ActivityLog.SQL = text;
			objMbrshpPolicy.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLogForWebstore(objMbrshpPolicy.ActivityLog, sqlTransaction);
			int num = 0;
			foreach (DataRow row in objMbrshpPolicy.dtLineItems.Rows)
			{
				text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(" insert into tbldefGroupPolicyDetail (Group_policyID , Cash_Discount , Cash_Dis_During_Sales ,Points_Dis_During_Sales, Points ,  Line_Item_ID) Values  (" + Conversions.ToString(objMbrshpPolicy.policyID), " , "), row["Cash Discount %"]), ", "), row["Cash Dis During Sales %"]), ", "), row["Points Dis During Sales %"]), ", "), row["Points %"]), " ,"), row["line_Item_Id"]), ") Select Ident_Current('tbldefGroupPolicyDetail')"));
				num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null));
				objMbrshpPolicy.ActivityLog.SQLType = "INSERT";
				objMbrshpPolicy.ActivityLog.TableName = "tbldefGroupPolicyDetail";
				objMbrshpPolicy.ActivityLog.SQL = text;
				UtilityDAL.BuildSQLLog(objMbrshpPolicy.ActivityLog, sqlTransaction);
				text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(" insert into tbldefgrouppolicydetail (pk_id, group_policyid , cash_discount , cash_dis_during_sales ,points_dis_during_sales, points ,  line_item_id, candela_client_id) values  (" + Conversions.ToString(num), ","), Conversions.ToString(objMbrshpPolicy.policyID)), " , "), row["Cash Discount %"]), ", "), row["Cash Dis During Sales %"]), ", "), row["Points Dis During Sales %"]), ", "), row["Points %"]), " ,"), row["line_Item_Id"]), ", "), global::Utility.Utility.gintWebStoreID), ")"));
				objMbrshpPolicy.ActivityLog.SQLType = "Insert";
				objMbrshpPolicy.ActivityLog.TableName = "tbldefgrouppolicydetail";
				objMbrshpPolicy.ActivityLog.SQL = text;
				objMbrshpPolicy.ActivityLog.ShopID = -1;
				UtilityDAL.BuildSQLLogForWebstore(objMbrshpPolicy.ActivityLog, sqlTransaction);
			}
			objMbrshpPolicy.ActivityLog.FormAction = "Update";
			objMbrshpPolicy.ActivityLog.LogRef = Conversions.ToString(objMbrshpPolicy.policyID);
			objMbrshpPolicy.ActivityLog.RefType = "Group_policyID";
			UtilityDAL.BuildActivityLog(objMbrshpPolicy.ActivityLog, sqlTransaction);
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

	public bool Deleted(MembershipPolicyModel objMbrshpPolicy)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "DELETE FROM tblDefGroupPolicy  WHERE Group_policyID = " + Conversions.ToString(objMbrshpPolicy.policyID);
			string commandText = text;
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected));
			objMbrshpPolicy.ActivityLog.SQLType = "DELETE";
			objMbrshpPolicy.ActivityLog.TableName = "tblDefGroupPolicy";
			objMbrshpPolicy.ActivityLog.SQL = text;
			UtilityDAL.BuildSQLLog(objMbrshpPolicy.ActivityLog, sqlTransaction);
			text = "delete from tbldefgrouppolicy  where group_policyid = " + Conversions.ToString(objMbrshpPolicy.policyID) + " and candela_client_id = " + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + " ";
			objMbrshpPolicy.ActivityLog.SQLType = "Delete";
			objMbrshpPolicy.ActivityLog.TableName = "tbldefgrouppolicy";
			objMbrshpPolicy.ActivityLog.SQL = text;
			objMbrshpPolicy.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLogForWebstore(objMbrshpPolicy.ActivityLog, sqlTransaction);
			text = "delete from tbldefGroupPolicyDetail WHERE Group_policyID = " + Conversions.ToString(objMbrshpPolicy.policyID);
			string commandText2 = text;
			RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected);
			objMbrshpPolicy.ActivityLog.SQLType = "Delete";
			objMbrshpPolicy.ActivityLog.TableName = "tbldefGroupPolicyDetail";
			objMbrshpPolicy.ActivityLog.SQL = text;
			UtilityDAL.BuildSQLLog(objMbrshpPolicy.ActivityLog, sqlTransaction);
			text = "delete from tbldefgrouppolicydetail where group_policyid = " + Conversions.ToString(objMbrshpPolicy.policyID) + " and candela_client_id = " + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + " ";
			objMbrshpPolicy.ActivityLog.SQLType = "Delete";
			objMbrshpPolicy.ActivityLog.TableName = "tbldefgrouppolicydetail";
			objMbrshpPolicy.ActivityLog.SQL = text;
			objMbrshpPolicy.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLogForWebstore(objMbrshpPolicy.ActivityLog, sqlTransaction);
			objMbrshpPolicy.ActivityLog.FormAction = "Delete";
			objMbrshpPolicy.ActivityLog.LogRef = Conversions.ToString(objMbrshpPolicy.policyID);
			objMbrshpPolicy.ActivityLog.RefType = "Group_policyID";
			UtilityDAL.BuildActivityLog(objMbrshpPolicy.ActivityLog, sqlTransaction);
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

	public DataTable GetGroupPolicyDetail(int GroupPolicyID)
	{
		DataTable dataTable = default(DataTable);
		try
		{
			string strSql = "select tbldefLineItems.line_Item_Id , Field_code as [Line Item] , isnull(Cash_Discount,0) as [Cash Discount %] , isnull(Points , 0) as [Points %],isnull(Cash_Dis_During_Sales,0) as [Cash Dis During Sales %],isnull(Points_Dis_During_Sales,0) as [Points Dis During Sales %]  from tbldefLineItems left outer join ( \tselect Line_Item_ID ,  Cash_Discount , Points , Cash_Dis_During_Sales, Points_Dis_During_Sales  from tbldefGroupPolicyDetail where(tbldefGroupPolicyDetail.Group_policyID = " + Conversions.ToString(GroupPolicyID) + ") ) as tbldefGroupPolicyDetail on tbldefLineItems.Line_Item_ID = tbldefGroupPolicyDetail.Line_Item_ID order by sort_order , field_name";
			dataTable = new DALReports().GetDataTable(strSql);
			return dataTable;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
		return dataTable;
	}

	public bool IsValidCardType(int memberTypeID, int GroupID = 0)
	{
		try
		{
			string text = "select * from tblDefGroupPolicy where member_type_id=" + Conversions.ToString(memberTypeID) + "";
			if (GroupID > 0)
			{
				text = text + " and Group_PolicyID <> " + Conversions.ToString(GroupID) + "";
			}
			DataRow dataRow = new DALReports().ReturnDataRow(text);
			if (dataRow == null)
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

	public bool IsValidCardTypeForBirthDay(int BdMemberTypeID, int GroupID = 0)
	{
		try
		{
			string text = "select * from tblDefBirthdayPolicy where member_type_id=" + Conversions.ToString(BdMemberTypeID) + "";
			if (GroupID > 0)
			{
				text = text + " and Group_PolicyID <> " + Conversions.ToString(GroupID) + "";
			}
			DataRow dataRow = new DALReports().ReturnDataRow(text);
			if (dataRow == null)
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
