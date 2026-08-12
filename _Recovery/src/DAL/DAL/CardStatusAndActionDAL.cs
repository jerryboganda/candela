using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic.CompilerServices;

namespace DAL;
public class CardStatusAndActionDAL
{
	[DebuggerNonUserCode]
	public CardStatusAndActionDAL()
	{
	}

	public DataTable FillCardStatus()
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

	public DataTable GetAll(string WhereClause = "", string where = "")
	{
		try
		{
			string text = "GROUP BY dbo.tblMemberInfo.member_name,dbo.tblMemberInfo.start_date,dbo.tblMemberInfo.shop_id,dbo.tblMemberInfo.member_id, dbo.tblMemberInfo.member_type_id, dbo.tblMemberInfo.member_no, dbo.tblMemberInfo.expiry_date, dbo.tblMemberInfo.Cust_Address,dbo.tblMemberInfo.email,dbo.tblDefShops.shop_name, dbo.tblMemberInfo.family_code, dbo.tblDefShops.address,dbo.tblDefMemberTypes.field_name  ) t ";
			string text2 = "Select * from (SELECT      dbo.tblMemberInfo.member_name,dbo.tblMemberInfo.start_date, dbo.tblMemberInfo.shop_id, dbo.tblDefShops.shop_name, dbo.tblMemberInfo.family_code, dbo.tblDefShops.address, dbo.tblMemberInfo.member_id, dbo.tblMemberInfo.member_type_id, dbo.tblMemberInfo.member_no, dbo.tblMemberInfo.expiry_date, dbo.tblMemberInfo.Cust_Address,dbo.tblMemberInfo.email, SUM(dbo.tblMemberPointsEarnings.earned_points) AS NetPoints,dbo.tblDefMemberTypes.field_name AS [Card Group],  CONVERT(bit, 0) AS Checked FROM         dbo.tblMemberInfo INNER JOIN dbo.tblDefMemberTypes ON dbo.tblMemberInfo.member_type_id = dbo.tblDefMemberTypes.member_type_id INNER JOIN dbo.tblMemberPointsEarnings ON dbo.tblMemberInfo.member_id = dbo.tblMemberPointsEarnings.member_id INNER JOIN dbo.tblDefShops ON dbo.tblMemberInfo.shop_id = dbo.tblDefShops.shop_id ";
			text2 = text2 + where + text + WhereClause;
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(text2, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable("tblmemberinfo");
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

	public bool ValidateCard(int memberId, int shopId)
	{
		try
		{
			string commandText = "Select IsNull(tblMemberInfo.card_UP_approval,0) As [Card Approval]  from tblMemberInfo where member_id=" + Conversions.ToString(memberId) + " AND shop_id=" + Conversions.ToString(shopId) + "";
			SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			bool flag = default(bool);
			if (sqlDataReader.HasRows)
			{
				while (sqlDataReader.Read())
				{
					flag = Convert.ToBoolean(RuntimeHelpers.GetObjectValue(sqlDataReader[0]));
				}
			}
			if (flag)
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
