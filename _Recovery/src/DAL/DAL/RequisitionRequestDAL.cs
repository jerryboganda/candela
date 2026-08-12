using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;

namespace DAL;
public class RequisitionRequestDAL
{
	[DebuggerNonUserCode]
	public RequisitionRequestDAL()
	{
	}

	public bool Add(RequisitionRequest objRO)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			Add(objRO, sqlTransaction);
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

	private bool Add(RequisitionRequest objRO, SqlTransaction trans)
	{
		try
		{
			if (objRO.ro_id == 0)
			{
				objRO.ro_id = checked((int)Math.Round(GetRoIdNo((short)objRO.shop_id)));
				string text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("DECLARE @ro_ref_no int  select @ro_ref_no=(isNull(max(ro_ref_no), 0) + 1) from tblRequisitionRequest where shop_id= " + Conversions.ToString(objRO.shop_id), "Insert into tblRequisitionRequest "), "   (ro_id, ro_date,rq_status, approved_status, comments, ro_ref_no, shop_id, UserId , is_consolidate,EnteredDateTime,EnteredUserID,ro_inv_level,Requisition_Source) "), "Values("), Conversions.ToString(objRO.ro_id)), ", '"), Strings.Format(objRO.ro_date, "yyyy/MM/dd hh:mm:ss tt")), "', '"), objRO.rq_status), "', '"), objRO.approved_status), "', '"), objRO.comments.Trim().Replace("'", "''")), "', @ro_ref_no, '"), Conversions.ToString(objRO.shop_id)), "',"), Conversions.ToString(objRO.UserId)), ","), Interaction.IIf(objRO.is_consolidate, 1, 0)), ", GetDate(),"), objRO.UserId), ",'"), objRO.ro_inv_level), "','"), objRO.RequisitonSource), "')"));
				Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(trans, CommandType.Text, text, null)));
				objRO.ActivityLog.SQLType = "INSERT";
				objRO.ActivityLog.TableName = "tblRequisitionRequest";
				objRO.ActivityLog.SQL = text;
				objRO.ActivityLog.FormAction = "Save";
				objRO.ActivityLog.UserID = objRO.UserId;
				objRO.ActivityLog.ShopID = objRO.shop_id;
				UtilityDAL.BuildSQLLog(objRO.ActivityLog, trans);
			}
			AddDetail(objRO, trans);
			objRO.ActivityLog.RefType = "RO No.";
			objRO.ActivityLog.LogRef = Conversions.ToString(objRO.ro_id);
			UtilityDAL.BuildActivityLog(objRO.ActivityLog, trans);
			return true;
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
	}

	public bool AddDetail(RequisitionRequest objRO, SqlTransaction trans)
	{
		checked
		{
			try
			{
				int num = (int)Math.Round(GetRoDetailIdNo((short)objRO.shop_id));
				foreach (RequisitionRequestDetail item in objRO.RequisitionRequestDetail)
				{
					num = (item.ro_detail_id = num + 1);
					string text = "insert into tblRequisitionRequestDetail (ro_detail_id,ro_id,product_item_id,row_qty,approved_qty,shop_id, comments,EnteredDateTime,EnteredUserID)  values(" + Conversions.ToString(item.ro_detail_id) + "," + Conversions.ToString(objRO.ro_id) + "," + Conversions.ToString(item.product_item_id) + ", " + Conversions.ToString(item.row_qty) + " , " + Conversions.ToString(item.approved_qty) + "," + Conversions.ToString(item.shop_id) + ", N'" + item.comments.Trim().Replace("'", "''") + "', GetDate()," + Conversions.ToString(objRO.UserId) + ") Select Ident_Current('tblpurchaseorderdetail')";
					Convert.ToInt64(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(trans, CommandType.Text, text, null)));
					item.ActivityLog.SQLType = "INSERT";
					item.ActivityLog.TableName = "tblRequisitionRequestDetail";
					item.ActivityLog.ShopID = item.shop_id;
					item.ActivityLog.SQL = text;
					item.ActivityLog.UserID = objRO.UserId;
					UtilityDAL.BuildSQLLog(item.ActivityLog, trans);
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objRO.RequisitonSource, "4", TextCompare: true) == 0)
					{
						string text2 = "update tblmissedsale set requisition_id=" + Conversions.ToString(item.ro_detail_id) + " where shop_id=" + Conversions.ToString(objRO.shop_id) + " and tblmissedsale.MissedSaleId=" + Conversions.ToString(item.missed_sale_id) + "";
						Convert.ToInt64(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(trans, CommandType.Text, text2, null)));
						ActivityLog activityLog = new ActivityLog();
						activityLog.SQLType = "update";
						activityLog.TableName = "tblmissedsale";
						activityLog.SQL = text2;
						activityLog.ShopID = objRO.shop_id;
						UtilityDAL.BuildSQLLog(activityLog, trans);
					}
				}
				bool result = default(bool);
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

	public static double GetRoIdNo(short ShopID = 0)
	{
		try
		{
			string commandText = "Select (isNull(max(ro_id), 0) + 1) As RoId from tblRequisitionRequest where shop_id= " + Conversions.ToString((int)ShopID);
			return Conversions.ToDouble(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null));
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
	}

	public static double GetRoDetailIdNo(short ShopID = 0)
	{
		try
		{
			string commandText = "Select (isNull(max(ro_detail_id), 0) + 1) As RoId from tblRequisitionRequestDetail where shop_id= " + Conversions.ToString((int)ShopID);
			return Conversions.ToDouble(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null));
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
	}

	public DataTable GetAll(string strCondition = "")
	{
		try
		{
			string text = "select  tblRequisitionRequest.ro_id As [RO Id],tblRequisitionRequest.ro_ref_no As [Requisition No.],tblRequisitionRequest.ro_date As [Requisition Date],sum(tblRequisitionRequestDetail.row_qty) AS [Request Qty] ,tblRequisitionRequest.shop_id AS [Shop Id] , case  when tblRequisitionRequest.approved_status = 'Approved' then sum(   tblRequisitionRequestDetail.approved_qty )  else  0 end AS [Approved Qty],sum(tblRequisitionRequestDetail.STR_qty) AS [STR Qty],ISNULL((sum(tblRequisitionRequestDetail.approved_qty) - sum(tblRequisitionRequestDetail.STR_qty)),'0') as [Balance Qty], tblRequisitionRequest.rq_status AS [Requisition Status],tblRequisitionRequest.approved_status AS [Approval Status],tblRequisitionRequest.ro_inv_level AS [InvLevel]  , isnull(tblRequisitionRequest.requisition_source,'5') as [Requisition Source]  FROM tblRequisitionRequest  inner JOIN tblRequisitionRequestDetail ON tblRequisitionRequest.ro_id = tblRequisitionRequestDetail.ro_id AND  tblRequisitionRequest.shop_id = tblRequisitionRequestDetail.shop_id  Where " + strCondition + " GROUP BY tblRequisitionRequest.ro_id, tblRequisitionRequest.ro_date, tblRequisitionRequest.ro_ref_no ,tblRequisitionRequest.shop_id,tblRequisitionRequest.rq_status,tblRequisitionRequest.approved_status,tblRequisitionRequest.ro_inv_level,tblRequisitionRequest.requisition_source";
			text += "  ORDER BY  tblRequisitionRequest.ro_id desc , tblRequisitionRequest.ro_date";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(text, SQLHelper.CON_STR);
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

	public bool ApproveRequisition(DataTable dt, string Status, int ReqID, int ShopID, string Remarks)
	{
		checked
		{
			SqlTransaction sqlTransaction = default(SqlTransaction);
			bool result;
			try
			{
				SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
				sqlConnection.Open();
				sqlTransaction = sqlConnection.BeginTransaction();
				string empty = string.Empty;
				string empty2 = string.Empty;
				ActivityLog activityLog = new ActivityLog();
				empty = "Update tblRequisitionRequest set approved_status='" + Status + "',Comments='" + Remarks + "' where ro_id=" + Conversions.ToString(ReqID) + " and shop_id=" + Conversions.ToString(ShopID) + "";
				SqlTransaction trans = sqlTransaction;
				string commandText = empty;
				long RecrodAffected = 0L;
				Convert.ToInt32(SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected));
				activityLog.SQLType = "UPDATE";
				activityLog.TableName = "tblRequisitionRequest";
				activityLog.SQL = empty;
				activityLog.ShopID = ShopID;
				UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
				if (dt != null)
				{
					int num = dt.Rows.Count - 1;
					int num2 = 0;
					while (true)
					{
						int num3 = num2;
						int num4 = num;
						if (num3 > num4)
						{
							break;
						}
						if ((Convert.ToInt32(RuntimeHelpers.GetObjectValue(dt.Rows[num2][3])) == 0) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Status, "Rejected", TextCompare: true) != 0))
						{
							empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat("delete from tblRequisitionRequestDetail where ro_id=" + Conversions.ToString(ReqID), " and shop_id="), Conversions.ToString(ShopID)), " and Product_item_id="), dt.Rows[num2]["product_item_id"]), ""));
							SqlTransaction trans2 = sqlTransaction;
							string commandText2 = empty;
							RecrodAffected = 0L;
							Convert.ToInt32(SQLHelper.ExecuteNonQuery(trans2, CommandType.Text, commandText2, null, ref RecrodAffected));
							activityLog.SQLType = "DELETE";
							activityLog.TableName = "tblRequisitionRequestDetail";
							activityLog.ShopID = ShopID;
							activityLog.SQL = empty;
							UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
						}
						else
						{
							empty2 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("Select ro_detail_id, row_qty, Product_item_id FROM tblRequisitionRequestDetail  where Product_item_id = ", dt.Rows[num2]["product_item_id"]), " and shop_id="), ShopID), " and ro_id ="), ReqID), ""));
							DataTable dataTable = new DALReports().GetDataTable(empty2, sqlTransaction);
							int num5 = Convert.ToInt32(RuntimeHelpers.GetObjectValue(dt.Rows[num2][3]));
							int num6 = dataTable.Rows.Count - 1;
							int num7 = 0;
							while (true)
							{
								int num8 = num7;
								num4 = num6;
								if (num8 > num4)
								{
									break;
								}
								if ((Convert.ToInt32(RuntimeHelpers.GetObjectValue(dataTable.Rows[num7][1])) < num5) & (num7 != dataTable.Rows.Count - 1))
								{
									int num9 = Convert.ToInt32(RuntimeHelpers.GetObjectValue(dataTable.Rows[num7][1]));
									num5 -= num9;
								}
								else if ((num7 == dataTable.Rows.Count - 1) & (num5 != 0))
								{
									dataTable.Rows[num7][1] = num5;
								}
								else if ((num5 == 0) & (num7 != dataTable.Rows.Count - 1))
								{
									dataTable.Rows[num7][1] = 0;
								}
								else if ((num5 == 0) & (num7 == dataTable.Rows.Count - 1))
								{
									dataTable.Rows[num7][1] = 0;
								}
								else if (Convert.ToInt32(RuntimeHelpers.GetObjectValue(dataTable.Rows[num7][1])) > num5)
								{
									dataTable.Rows[num7][0] = num5;
									num5 = 0;
								}
								else
								{
									dataTable.Rows[num7][1] = num5;
								}
								empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("Update tblRequisitionRequestDetail set approved_Qty=", dataTable.Rows[num7][1]), " where ro_id="), ReqID), " and shop_id="), ShopID), " and Product_item_id="), dt.Rows[num2]["product_item_id"]), " and ro_detail_id="), dataTable.Rows[num7][0]), ""));
								SqlTransaction trans3 = sqlTransaction;
								string commandText3 = empty;
								RecrodAffected = 0L;
								Convert.ToInt32(SQLHelper.ExecuteNonQuery(trans3, CommandType.Text, commandText3, null, ref RecrodAffected));
								activityLog.SQLType = "UPDATE";
								activityLog.TableName = "tblRequisitionRequestDetail";
								activityLog.ShopID = ShopID;
								activityLog.SQL = empty;
								UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
								num7++;
							}
						}
						num2++;
					}
				}
				sqlTransaction.Commit();
				result = true;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				sqlTransaction.Rollback();
				result = false;
				ProjectData.ClearProjectError();
			}
			return result;
		}
	}

	public static double GetRequisitionNo(short ShopID = 0)
	{
		try
		{
			string commandText = "Select (isNull(max(ro_ref_no), 0) + 1) As RequisitionNo from tblRequisitionRequest where shop_id= " + Conversions.ToString((int)ShopID);
			string value = Conversions.ToString(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null));
			return Conversions.ToDouble(value);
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
	}
}
