using System;
using System.Data;
using System.Data.SqlClient;
using Microsoft.VisualBasic.CompilerServices;
using Model;

namespace DAL;
public class GroupLineItemRightsDAL
{
	private DataTable MyCollection;

	private string strSQL;

	private SqlDataAdapter objDA;

	public GroupLineItemRightsDAL()
	{
		strSQL = string.Empty;
	}

	public DataTable GetAll(int GroupID)
	{
		try
		{
			strSQL = "SELECT tblDefLineItems.Line_Item_ID, tblDefLineItems.field_Name as [Line Item Name], tblDefLineItems.product_code as [Line Item Code],  ISNULL(tblSecurityGroupLineItems.Group_ID,0) AS [Group ID]  FROM tblDefLineItems LEFT OUTER JOIN (SELECT * FROM tblSecurityGroupLineItems WHERE Group_ID = " + Conversions.ToString(GroupID) + ") tblSecurityGroupLineItems ON tblDefLineItems.Line_Item_ID = tblSecurityGroupLineItems.Line_Item_ID ";
			objDA = new SqlDataAdapter(strSQL, SQLHelper.CON_STR);
			MyCollection = new DataTable("ALLLineItems");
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

	private bool Delete(SecurityGroupLineItemRights objModel, ref SqlTransaction trans)
	{
		try
		{
			strSQL = "DELETE FROM tblSecurityGroupLineItems WHERE Group_ID = " + Conversions.ToString(objModel.GroupID) + "";
			SqlTransaction trans2 = trans;
			string commandText = strSQL;
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(trans2, CommandType.Text, commandText, null, ref RecrodAffected);
			objModel.ActivityLog.SQL = strSQL;
			objModel.ActivityLog.SQLType = "DELETE";
			objModel.ActivityLog.TableName = "tblSecurityGroupLineItems";
			UtilityDAL.BuildSQLLog(objModel.ActivityLog, trans);
			return true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public bool Add(SecurityGroupLineItemRights objModel)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction trans = sqlConnection.BeginTransaction();
		try
		{
			if (Delete(objModel, ref trans))
			{
				foreach (LineItem item in objModel.LineItemID)
				{
					strSQL = "INSERT INTO tblSecurityGroupLineItems (Group_ID,Line_Item_ID)  VALUES(" + Conversions.ToString(objModel.GroupID) + ", " + Conversions.ToString(item.LineItemID) + ")";
					SqlTransaction trans2 = trans;
					string commandText = strSQL;
					long RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(trans2, CommandType.Text, commandText, null, ref RecrodAffected);
					objModel.ActivityLog.SQLType = "INSERT";
					objModel.ActivityLog.SQL = strSQL;
					objModel.ActivityLog.TableName = "tblSecurityGroupLineItems";
					UtilityDAL.BuildSQLLog(objModel.ActivityLog, trans);
				}
			}
			trans.Commit();
			return true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			trans.Rollback();
			throw ex2;
		}
		finally
		{
			sqlConnection.Close();
		}
	}

	public string LineItemIDs(int GroupID)
	{
		string text = string.Empty;
		try
		{
			strSQL = "SELECT Line_Item_ID FROM tblSecurityGroupLineItems WHERE Group_ID = " + Conversions.ToString(GroupID) + "";
			objDA = new SqlDataAdapter(strSQL, SQLHelper.CON_STR);
			MyCollection = new DataTable("LineItemIDs");
			objDA.Fill(MyCollection);
			if (MyCollection.Rows.Count <= 0)
			{
				return text;
			}
			foreach (DataRow row in MyCollection.Rows)
			{
				text = text + row["Line_Item_ID"].ToString() + ",";
			}
			return text.Remove(checked(text.Length - 1));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}
}
