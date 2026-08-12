using System;
using System.Data;
using System.Data.SqlClient;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;

namespace DAL;
public class WorkOrderDAL
{
	private DataTable MyCollection;

	private string strSQL;

	private SqlDataAdapter objDA;

	public WorkOrderDAL()
	{
		strSQL = string.Empty;
	}

	public bool GetProductSizes(int ProductId, int BProductId)
	{
		try
		{
			strSQL = "SELECT  distinct   Size_Id  FROM         tblProductitem  WHERE Product_Id = N'" + Conversions.ToString(ProductId) + "'";
			objDA = new SqlDataAdapter(strSQL, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable();
			objDA.Fill(dataTable);
			string text = "SELECT  sidtinct    Size_Id  FROM         tblProductitem  WHERE Product_Id = N'" + Conversions.ToString(BProductId) + "'";
			objDA = new SqlDataAdapter(strSQL, SQLHelper.CON_STR);
			DataTable dataTable2 = new DataTable();
			objDA.Fill(dataTable2);
			if (dataTable.Rows.Count > 0)
			{
				foreach (DataRow row in dataTable.Rows)
				{
					DataRow[] array = dataTable2.Select("Size_Id = " + row[0].ToString());
					if (array.Length <= 0)
					{
						return false;
					}
				}
				foreach (DataRow row2 in dataTable2.Rows)
				{
					DataRow[] array2 = dataTable.Select("Size_Id = " + row2[0].ToString());
					if (array2.Length <= 0)
					{
						return false;
					}
				}
			}
			return true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public DataTable GetProductColors1(int ProductID)
	{
		try
		{
			strSQL = "SELECT DISTINCT  tblDefCombinitions.field_name as [Color Name], tblDefCombinitions.combinition_id as [Color ID]  FROM tblProductItem INNER JOIN  tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id  WHERE tblProductItem.Product_ID = " + Conversions.ToString(ProductID);
			objDA = new SqlDataAdapter(strSQL, SQLHelper.CON_STR);
			MyCollection = new DataTable();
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

	public bool GetProductColors(int ProductId, int BProductId)
	{
		try
		{
			strSQL = "SELECT  distinct   combinition_Id  FROM         tblProductitem  WHERE Product_Id = N'" + Conversions.ToString(ProductId) + "'";
			objDA = new SqlDataAdapter(strSQL, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable();
			objDA.Fill(dataTable);
			string selectCommandText = "SELECT  distinct    combinition_Id  FROM         tblProductitem  WHERE Product_Id = N'" + Conversions.ToString(BProductId) + "'";
			objDA = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable2 = new DataTable();
			objDA.Fill(dataTable2);
			if (dataTable.Rows.Count > 0)
			{
				foreach (DataRow row in dataTable.Rows)
				{
					DataRow[] array = dataTable2.Select("combinition_Id = " + row[0].ToString());
					if (array.Length <= 0)
					{
						return false;
					}
				}
				foreach (DataRow row2 in dataTable2.Rows)
				{
					DataRow[] array2 = dataTable.Select("combinition_Id = " + row2[0].ToString());
					if (array2.Length <= 0)
					{
						return false;
					}
				}
			}
			return true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public string GetProductName(int ProductId)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string commandText = "select item_name from tbldefproducts where Product_Id='" + Conversions.ToString(ProductId) + "' ";
			string result = Convert.ToString(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null)));
			sqlTransaction.Commit();
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			sqlTransaction.Rollback();
			throw ex2;
		}
		finally
		{
			sqlConnection.Close();
		}
	}

	public string GetProductCode(int ProductId)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string commandText = "select Product_code from tbldefproducts where Product_Id='" + Conversions.ToString(ProductId) + "' ";
			string result = Convert.ToString(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null)));
			sqlTransaction.Commit();
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			sqlTransaction.Rollback();
			throw ex2;
		}
		finally
		{
			sqlConnection.Close();
		}
	}

	public int GetCostSheetId(int ProductId, int colorid)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string commandText = "select costsheetid from tblmmcostsheet where ProductId=" + Conversions.ToString(ProductId) + " and ColorId= " + Conversions.ToString(colorid) + " ";
			int result = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null)));
			sqlTransaction.Commit();
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			sqlTransaction.Rollback();
			throw ex2;
		}
		finally
		{
			sqlConnection.Close();
		}
	}

	public double GetWOOpetationCost(int WOId)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string commandText = "select  sum(quantity * rate) from tblmmWoOperationCost c  inner join tblmmWOQtyDetail Q on c.Workorderid= Q.workorderid  and c.colorid=q.colorid  where c.workorderid =" + Conversions.ToString(WOId) + "";
			double result = Convert.ToDouble(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null)));
			sqlTransaction.Commit();
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			sqlTransaction.Rollback();
			throw ex2;
		}
		finally
		{
			sqlConnection.Close();
		}
	}

	public double GetWOMaterialCost(int WOId)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string commandText = "  select sum(q.quantity * (c.UnitRate * C.UnitQty)) from tblmmwomaterialcost c  inner join tblmmWOQtyDetail q on c.workorderid=q.workorderid and c.colorid=q.colorid         where c.workorderid = " + Conversions.ToString(WOId) + "";
			double result = Convert.ToDouble(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null)));
			sqlTransaction.Commit();
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			sqlTransaction.Rollback();
			throw ex2;
		}
		finally
		{
			sqlConnection.Close();
		}
	}

	public double GetWOMaterialCostFinal(int WOId)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string selectCommandText = "select qtyused, unitcost from tblmmwocost where workorderid = " + Conversions.ToString(WOId);
			DataTable dataTable = new DataTable();
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			sqlDataAdapter.Fill(dataTable);
			double num = 0.0;
			foreach (DataRow row in dataTable.Rows)
			{
				num = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(num, Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(row[0], row[1])));
			}
			return num;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			sqlTransaction.Rollback();
			throw ex2;
		}
		finally
		{
			sqlConnection.Close();
		}
	}

	public double GetWOOverHeadCost(int WOId)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string commandText = "select WOOverHeadCost from tblmmworkorderMaster Where workorderId= " + Conversions.ToString(WOId) + " ";
			double result = Convert.ToDouble(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null)));
			sqlTransaction.Commit();
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			sqlTransaction.Rollback();
			throw ex2;
		}
		finally
		{
			sqlConnection.Close();
		}
	}

	public double GetWOAdditionalCost(int WOId)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string commandText = "select WOAdditionalCost from tblmmworkorderMaster Where workorderId= " + Conversions.ToString(WOId) + " ";
			double result = Convert.ToDouble(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null)));
			sqlTransaction.Commit();
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			sqlTransaction.Rollback();
			throw ex2;
		}
		finally
		{
			sqlConnection.Close();
		}
	}

	public double GetWOQty(int WOId)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string commandText = "select sum(Quantity) from tblmmwoqtydetail where workorderid=" + Conversions.ToString(WOId) + " ";
			double result = Convert.ToDouble(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null)));
			sqlTransaction.Commit();
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			sqlTransaction.Rollback();
			throw ex2;
		}
		finally
		{
			sqlConnection.Close();
		}
	}

	public double GetWOMaterialCostfromCopyTable(int WOId)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string commandText = "  select sum(q.quantity * (c.UnitRate * C.UnitQty)) from tblmmWOMaterialCostCopy c  inner join tblmmWOQtyDetail q on c.workorderid=q.workorderid and c.colorid=q.colorid         where c.workorderid = " + Conversions.ToString(WOId) + "";
			double result = Convert.ToDouble(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null)));
			sqlTransaction.Commit();
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			sqlTransaction.Rollback();
			throw ex2;
		}
		finally
		{
			sqlConnection.Close();
		}
	}

	public int GetMaxWONo()
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "select Max(WONo+1) from tblmmWorkOrderMaster ";
			int num = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null)));
			Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, text.ToString(), null))), 0, RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, text.ToString(), null)));
			sqlTransaction.Commit();
			if (num == 0)
			{
				return 1;
			}
			return num;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			sqlTransaction.Rollback();
			throw ex2;
		}
		finally
		{
			sqlConnection.Close();
		}
	}

	public bool Add(WorkOrder objWorkOrder)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string commandText = "INSERT INTO tblmmWorkOrderMaster(WONoPrefix,WONo,RefNo,ProductionLineId,LineItemId,ProductId,CompletionDate,WOStatus,WOType,ProfitMargin,ProfitType,WOQty,BPairProductId,WOOverHeadCost,WOAdditionalCost,Comments,EnteredUserId,EnteredDate)  VALUES (  N'" + objWorkOrder.WONoPrefix + "', N'" + Conversions.ToString(objWorkOrder.WONo) + "','" + objWorkOrder.RefNo.Trim().Replace("'", "''") + "', N'" + Conversions.ToString(objWorkOrder.ProductionLineId) + "','" + Conversions.ToString(objWorkOrder.LineItemId) + "', '" + Conversions.ToString(objWorkOrder.ProductId) + "', '" + objWorkOrder.CompletionDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "', '" + objWorkOrder.WOStatus + "', '" + objWorkOrder.WOType + "', '" + Conversions.ToString(objWorkOrder.ProfitMargin) + "', '" + objWorkOrder.ProfitType + "','" + Conversions.ToString(objWorkOrder.WOQty) + "', '" + Conversions.ToString(objWorkOrder.BPairProductId) + "', '" + Conversions.ToString(objWorkOrder.WOOverheadCost) + "', '" + Conversions.ToString(objWorkOrder.WOAdditionalCost) + "', '" + objWorkOrder.Comments.Trim().Replace("'", "''") + "', N'" + Conversions.ToString(objWorkOrder.EnteredUserId) + "', N'" + objWorkOrder.EnteredDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "')  Select Ident_Current('tblmmWorkOrderMaster')";
			objWorkOrder.WorkOrderId = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null)));
			commandText = "INSERT INTO tblmmWorkOrderMaster(WONoPrefix,WONo,RefNo,ProductionLineId,LineItemId,ProductId,CompletionDate,WOStatus,WOType,ProfitMargin,ProfitType,BPairProductId,WOOverHeadCost,WOAdditionalCost,Comments,EnteredUserId,EnteredDate)  VALUES (  N'" + objWorkOrder.WONoPrefix + "', N'" + Conversions.ToString(objWorkOrder.WONo) + "','" + objWorkOrder.RefNo.Trim().Replace("'", "''") + "', N'" + Conversions.ToString(objWorkOrder.ProductionLineId) + "', '" + Conversions.ToString(objWorkOrder.ProductId) + "', '" + objWorkOrder.CompletionDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "', '" + objWorkOrder.WOStatus + "', '" + objWorkOrder.WOType + "', '" + Conversions.ToString(objWorkOrder.ProfitMargin) + "', '" + objWorkOrder.ProfitType + "', '" + Conversions.ToString(objWorkOrder.BPairProductId) + "', '" + Conversions.ToString(objWorkOrder.WOOverheadCost) + "', '" + Conversions.ToString(objWorkOrder.WOAdditionalCost) + "', '" + objWorkOrder.Comments.Trim().Replace("'", "''") + "', N'" + Conversions.ToString(objWorkOrder.EnteredUserId) + "', N'" + objWorkOrder.EnteredDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "') ";
			objWorkOrder.ActivityLog.SQLType = "INSERT";
			objWorkOrder.ActivityLog.TableName = "tblmmWorkOrderMaster";
			objWorkOrder.ActivityLog.SQL = commandText;
			objWorkOrder.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objWorkOrder.ActivityLog, sqlTransaction);
			AddDetail(objWorkOrder, sqlTransaction, save: true);
			objWorkOrder.ActivityLog.FormAction = "Save";
			objWorkOrder.ActivityLog.LogRef = Conversions.ToString(objWorkOrder.WorkOrderId);
			objWorkOrder.ActivityLog.RefType = "Work Order Id";
			UtilityDAL.BuildActivityLog(objWorkOrder.ActivityLog, sqlTransaction);
			sqlTransaction.Commit();
			sqlConnection.Close();
			AddCostSheet(objWorkOrder, save: true);
			return true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			sqlTransaction.Rollback();
			throw ex2;
		}
		finally
		{
		}
	}

	private bool AddCostSheet(WorkOrder objWorkOrder, bool save = false)
	{
		try
		{
			string selectCommandText = "select distinct colorid from tblmmwoqtydetail where workorderid='" + Conversions.ToString(objWorkOrder.WorkOrderId) + "'";
			objDA = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable();
			objDA.Fill(dataTable);
			string selectCommandText2 = "select distinct colorid from tblmmwomaterialcost where workorderid='" + Conversions.ToString(objWorkOrder.WorkOrderId) + "'";
			objDA = new SqlDataAdapter(selectCommandText2, SQLHelper.CON_STR);
			DataTable dataTable2 = new DataTable();
			objDA.Fill(dataTable2);
			string selectCommandText3 = "select distinct colorid from tblmmwooperationcost where workorderid='" + Conversions.ToString(objWorkOrder.WorkOrderId) + "'";
			objDA = new SqlDataAdapter(selectCommandText3, SQLHelper.CON_STR);
			DataTable dataTable3 = new DataTable();
			objDA.Fill(dataTable3);
			foreach (DataRow row in dataTable.Rows)
			{
				int num = checked((int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(row[0]))));
				DataRow[] array = dataTable2.Select("(colorid) = " + Conversions.ToString(num));
				if (array.Length > 0)
				{
					continue;
				}
				DataRow[] array2 = dataTable3.Select("(colorid) = " + Conversions.ToString(num));
				if (array2.Length <= 0)
				{
					int costSheetId = GetCostSheetId(objWorkOrder.ProductId, num);
					string commandText = "INSERT INTO tblmmwooperationcost  (WorkOrderId,ColorId,DeptId, JobId, Rate, StandardRate, Remarks) SELECT '" + Conversions.ToString(objWorkOrder.WorkOrderId) + "' as [WorkOrderId],'" + Conversions.ToString(num) + "' as [ColorId],DeptId,DeptJobId,UnitCost,StandardCost,Remarks  FROM tblmmoperationcost where costsheetid='" + Conversions.ToString(costSheetId) + "' Select Ident_Current('tblmmwooperationcost')";
					int num2 = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null)));
					commandText = "INSERT INTO tblmmwomaterialcost  (WorkOrderId,ColorId,DeptId,ItemId,UnitRate,UnitQty,Remarks) SELECT '" + Conversions.ToString(objWorkOrder.WorkOrderId) + "' as [WorkOrderId],'" + Conversions.ToString(num) + "' as [ColorId],DeptId,ItemId,UnitCost,Quantity,Remarks  FROM tblmmMaterialcost where costsheetid='" + Conversions.ToString(costSheetId) + "' Select Ident_Current('tblmmwomaterialcost')";
					if (save)
					{
						string commandText2 = "INSERT INTO tblmmWOMaterialCostCopy  (WorkOrderId,ColorId,DeptId,ItemId,UnitRate,UnitQty,Remarks,PlannedUnitRate,PlannedUnitQty) SELECT '" + Conversions.ToString(objWorkOrder.WorkOrderId) + "' as [WorkOrderId],'" + Conversions.ToString(num) + "' as [ColorId],DeptId,ItemId,UnitCost,Quantity,Remarks,UnitCost,Quantity  FROM tblmmMaterialcost where costsheetid='" + Conversions.ToString(costSheetId) + "'";
						Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText2, null)));
					}
					int num3 = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null)));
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

	private bool DeleteCostSheet(int workorderid, int colorid)
	{
		try
		{
			string commandText = "Delete from tblmmWoOperationCost where WorkOrderId = " + Conversions.ToString(workorderid) + " and colorId='" + Conversions.ToString(colorid) + "'";
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, commandText, null));
			string commandText2 = "Delete from tblmmwoMaterialCost where WorkOrderId = " + Conversions.ToString(workorderid) + " and colorId='" + Conversions.ToString(colorid) + "' ";
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, commandText2, null));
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

	private bool AddDetail(WorkOrder objWorkOrder, SqlTransaction trans, bool save = false)
	{
		checked
		{
			try
			{
				foreach (WorkOrderQtyDetail workOrderQtyDetail in objWorkOrder.WorkOrderQtyDetailList)
				{
					int num = workOrderQtyDetail.SizeQtyDetailList.Count - 1;
					int num2 = 0;
					while (true)
					{
						int num3 = num2;
						int num4 = num;
						if (num3 > num4)
						{
							break;
						}
						string commandText = "select product_item_id from tblproductitem where product_id=" + Conversions.ToString(objWorkOrder.ProductId) + " and combinition_id=" + Conversions.ToString(workOrderQtyDetail.ColorId) + " and size_id=" + Conversions.ToString(workOrderQtyDetail.SizeQtyDetailList[num2].SizeId) + "";
						int num5 = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(trans, CommandType.Text, commandText, null)));
						string commandText2 = "INSERT INTO tblmmWOQtyDetail(WorkOrderId,ProductItemId,ColorId,SizeId,Quantity) Values (" + Conversions.ToString(objWorkOrder.WorkOrderId) + "," + Conversions.ToString(num5) + "," + Conversions.ToString(workOrderQtyDetail.ColorId) + "," + Conversions.ToString(workOrderQtyDetail.SizeQtyDetailList[num2].SizeId) + ",N'" + Conversions.ToString(workOrderQtyDetail.SizeQtyDetailList[num2].Quantity) + "') Select Ident_Current('tblmmWOQtyDetail')";
						workOrderQtyDetail.WOQtyId = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(trans, CommandType.Text, commandText2, null)));
						if (save)
						{
							string commandText3 = "INSERT INTO tblmmWOQtyDetailCopy(WorkOrderId,ProductItemId,ColorId,SizeId,Quantity,PlannedQty) Values (" + Conversions.ToString(objWorkOrder.WorkOrderId) + "," + Conversions.ToString(num5) + "," + Conversions.ToString(workOrderQtyDetail.ColorId) + "," + Conversions.ToString(workOrderQtyDetail.SizeQtyDetailList[num2].SizeId) + ",N'" + Conversions.ToString(workOrderQtyDetail.SizeQtyDetailList[num2].Quantity) + "',N'" + Conversions.ToString(workOrderQtyDetail.SizeQtyDetailList[num2].Quantity) + "')";
							long RecrodAffected = 0L;
							Convert.ToInt32(SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText3, null, ref RecrodAffected));
						}
						commandText2 = "INSERT INTO tblmmWOQtyDetail(WorkOrderId,ProductItemId,ColorId,SizeId,Quantity) Values (" + Conversions.ToString(objWorkOrder.WorkOrderId) + "," + Conversions.ToString(workOrderQtyDetail.ProductItemId) + "," + Conversions.ToString(workOrderQtyDetail.ColorId) + "," + Conversions.ToString(workOrderQtyDetail.SizeQtyDetailList[num2].SizeId) + ",N'" + Conversions.ToString(workOrderQtyDetail.SizeQtyDetailList[num2].Quantity) + "')";
						workOrderQtyDetail.ActivityLog.SQLType = "INSERT";
						workOrderQtyDetail.ActivityLog.TableName = "tblmmWOQtyDetail";
						workOrderQtyDetail.ActivityLog.SQL = commandText2;
						UtilityDAL.BuildSQLLog(workOrderQtyDetail.ActivityLog, trans);
						num2++;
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

	private bool AddSequenceDetail(WorkOrder objWorkOrder, SqlTransaction trans)
	{
		try
		{
			foreach (WorkOrderSequenceDetail workOrderSequenceDetail in objWorkOrder.WorkOrderSequenceDetailList)
			{
				string commandText = "Insert into tblmmWOSeqDetail (WorkOrderId,DeptId,SequenceNo,DeptType)  Values (N'" + Conversions.ToString(objWorkOrder.WorkOrderId) + "', N'" + Conversions.ToString(workOrderSequenceDetail.DeptId) + "', N'" + Conversions.ToString(workOrderSequenceDetail.SequenceNo) + "', '" + workOrderSequenceDetail.DeptType + "') Select Ident_Current('tblmmWOSeqDetail')";
				workOrderSequenceDetail.SequenceId = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(trans, CommandType.Text, commandText, null)));
				commandText = "Insert into tblmmWOSeqDetail (WorkOrderId,DeptId,SequenceNo,DeptType)  Values (N'" + Conversions.ToString(objWorkOrder.WorkOrderId) + "', N'" + Conversions.ToString(workOrderSequenceDetail.DeptId) + "', N'" + Conversions.ToString(workOrderSequenceDetail.SequenceNo) + "', '" + workOrderSequenceDetail.DeptType + "')";
				workOrderSequenceDetail.ActivityLog.SQLType = "INSERT";
				workOrderSequenceDetail.ActivityLog.TableName = "tblmmWOSeDetail";
				workOrderSequenceDetail.ActivityLog.SQL = commandText;
				workOrderSequenceDetail.ActivityLog.ShopID = -1;
				UtilityDAL.BuildSQLLog(workOrderSequenceDetail.ActivityLog, trans);
				workOrderSequenceDetail.ActivityLog.FormAction = "Save";
				workOrderSequenceDetail.ActivityLog.LogRef = Conversions.ToString(workOrderSequenceDetail.SequenceId);
				workOrderSequenceDetail.ActivityLog.RefType = "Department Sequence Id";
				UtilityDAL.BuildActivityLog(workOrderSequenceDetail.ActivityLog, trans);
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

	private bool AddMaterialDetail(WorkOrder objWorkOrder, SqlTransaction trans, int colorid)
	{
		try
		{
			foreach (WorkOrderMaterialDetail wOMaterialDetail in objWorkOrder.WOMaterialDetailList)
			{
				if (colorid == wOMaterialDetail.ColorId)
				{
					string commandText = "Insert into tblmmWOMaterialCost (WorkOrderId,ColorId,DeptId,ItemId,UnitRate,UnitQty,Remarks)  Values (N'" + Conversions.ToString(objWorkOrder.WorkOrderId) + "', N'" + Conversions.ToString(wOMaterialDetail.ColorId) + "', N'" + Conversions.ToString(wOMaterialDetail.DeptId) + "', N'" + Conversions.ToString(wOMaterialDetail.ItemId) + "', '" + Conversions.ToString(wOMaterialDetail.UnitRate) + "', '" + Conversions.ToString(wOMaterialDetail.UnitQty) + "', '" + wOMaterialDetail.Remarks.Trim().Replace("'", "''") + "') Select Ident_Current('tblmmWOMaterialCost')";
					wOMaterialDetail.MaterialCostId = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(trans, CommandType.Text, commandText, null)));
					commandText = "Insert into tblmmWOMaterialCost (WorkOrderId,DeptId,ItemId,UnitRate,UnitQty,Remarks)  Values (N'" + Conversions.ToString(objWorkOrder.WorkOrderId) + "', N'" + Conversions.ToString(wOMaterialDetail.DeptId) + "', N'" + Conversions.ToString(wOMaterialDetail.ItemId) + "', '" + Conversions.ToString(wOMaterialDetail.UnitRate) + "', '" + Conversions.ToString(wOMaterialDetail.UnitQty) + "', '" + wOMaterialDetail.Remarks.Trim().Replace("'", "''") + "')";
					wOMaterialDetail.ActivityLog.SQLType = "INSERT";
					wOMaterialDetail.ActivityLog.TableName = "tblmmWOSeDetail";
					wOMaterialDetail.ActivityLog.SQL = commandText;
					wOMaterialDetail.ActivityLog.ShopID = -1;
					UtilityDAL.BuildSQLLog(wOMaterialDetail.ActivityLog, trans);
					wOMaterialDetail.ActivityLog.FormAction = "Save";
					wOMaterialDetail.ActivityLog.LogRef = Conversions.ToString(wOMaterialDetail.MaterialCostId);
					wOMaterialDetail.ActivityLog.RefType = "Department Sequence Id";
					UtilityDAL.BuildActivityLog(wOMaterialDetail.ActivityLog, trans);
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

	private bool AddOperationDetail(WorkOrder objWorkOrder, SqlTransaction trans, int colorid)
	{
		try
		{
			foreach (WorkOrderOperationDetail wOOperationDetail in objWorkOrder.WOOperationDetailList)
			{
				if (colorid == wOOperationDetail.ColorId)
				{
					string commandText = "Insert into tblmmWoOperationCost (WorkOrderId,ColorId,DeptId,JobId,Rate,StandardRate,Remarks)  Values (N'" + Conversions.ToString(objWorkOrder.WorkOrderId) + "', N'" + Conversions.ToString(wOOperationDetail.ColorId) + "', N'" + Conversions.ToString(wOOperationDetail.DeptId) + "', N'" + Conversions.ToString(wOOperationDetail.JobId) + "', '" + Conversions.ToString(wOOperationDetail.Rate) + "', '" + Conversions.ToString(wOOperationDetail.StandardRate) + "', '" + wOOperationDetail.Remarks.Trim().Replace("'", "''") + "') Select Ident_Current('tblmmWoOperationCost')";
					wOOperationDetail.WoOperationCostId = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(trans, CommandType.Text, commandText, null)));
					commandText = "Insert into tblmmWoOperationCost (WorkOrderId,ColorId,DeptId,JobId,Rate,StandardRate,Remarks)  Values (N'" + Conversions.ToString(objWorkOrder.WorkOrderId) + "', N'" + Conversions.ToString(wOOperationDetail.ColorId) + "', N'" + Conversions.ToString(wOOperationDetail.DeptId) + "', N'" + Conversions.ToString(wOOperationDetail.JobId) + "', '" + Conversions.ToString(wOOperationDetail.Rate) + "', '" + Conversions.ToString(wOOperationDetail.StandardRate) + "', '" + wOOperationDetail.Remarks.Trim().Replace("'", "''") + "')";
					wOOperationDetail.ActivityLog.SQLType = "INSERT";
					wOOperationDetail.ActivityLog.TableName = "tblmmWOSeDetail";
					wOOperationDetail.ActivityLog.SQL = commandText;
					wOOperationDetail.ActivityLog.ShopID = -1;
					UtilityDAL.BuildSQLLog(wOOperationDetail.ActivityLog, trans);
					wOOperationDetail.ActivityLog.FormAction = "Save";
					wOOperationDetail.ActivityLog.LogRef = Conversions.ToString(wOOperationDetail.WoOperationCostId);
					wOOperationDetail.ActivityLog.RefType = "Department Sequence Id";
					UtilityDAL.BuildActivityLog(wOOperationDetail.ActivityLog, trans);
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

	public bool AddWorkOrderDetails(int WOID)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		SqlCommand sqlCommand = new SqlCommand();
		try
		{
			sqlCommand.CommandText = "sp_mmrptWorkOrder";
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.Parameters.Add("@WorkOrderId", SqlDbType.Int).Value = WOID;
			sqlCommand.Connection = sqlConnection;
			sqlConnection.Open();
			sqlCommand.ExecuteNonQuery();
			return true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		finally
		{
			sqlConnection.Close();
		}
	}

	public bool SaveColorCost(WorkOrder objWorkOrder, int colorId)
	{
		//Discarded unreachable code: IL_0125, IL_0126
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "Delete from tblmmWoOperationCost where WorkOrderId = " + Conversions.ToString(objWorkOrder.WorkOrderId) + " and colorId='" + Conversions.ToString(colorId) + "'";
			string commandText = text;
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected));
			text = "Delete from tblmmwoMaterialCost where WorkOrderId = " + Conversions.ToString(objWorkOrder.WorkOrderId) + " and colorId='" + Conversions.ToString(colorId) + "' ";
			string commandText2 = text;
			RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected));
			int num = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null)));
			sqlTransaction.Commit();
			return num != 0;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			sqlTransaction.Rollback();
			throw ex2;
		}
		finally
		{
			sqlConnection.Close();
		}
	}

	public DataTable GetSizes(int ProductId = 0)
	{
		try
		{
			string selectCommandText = "select distinct A.size_id,field_name,sort_order from tblproductitem As A  inner join tbldefsizes as c on C.size_id=A.size_id where product_id='" + Conversions.ToString(ProductId) + "' order by c.sort_order";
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

	public DataTable GetColors(int ProductID, int BProductID)
	{
		try
		{
			string selectCommandText = "select distinct Combinition_id from tblproductitem where product_id =15788";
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

	public DataTable GetWOColors(int WorkOrderId)
	{
		try
		{
			string selectCommandText = "select distinct A.colorId as [Color Id],b.field_name as [Color Name]  from tblmmwoqtydetail as A inner join tbldefcombinitions as B on B.combinition_id=A.colorId  where workOrderId=" + Conversions.ToString(WorkOrderId) + "";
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

	public DataTable GetWOQtyColors(int WorkOrderId)
	{
		try
		{
			string selectCommandText = "select distinct colorid from tblmmwoqtydetail where workOrderId=" + Conversions.ToString(WorkOrderId) + "";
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

	public bool Update(WorkOrder objworkorder, int colorid)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "UPDATE tblmmWorkOrderMaster SET  RefNo = N'" + objworkorder.RefNo.Trim().Replace("'", "''") + "',  ProductionLineId = N'" + Conversions.ToString(objworkorder.ProductionLineId) + "',  LineItemId = " + Conversions.ToString(objworkorder.LineItemId) + " ,  ProductId = N'" + Conversions.ToString(objworkorder.ProductId) + "',   CompletionDate = N'" + objworkorder.CompletionDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "',   WOStatus = N'" + objworkorder.WOStatus + "',   WOType = N'" + objworkorder.WOType + "',   WOQty = N'" + Conversions.ToString(objworkorder.WOQty) + "',   ProfitMargin = N'" + Conversions.ToString(objworkorder.ProfitMargin) + "',   ProfitType = N'" + objworkorder.ProfitType + "',   BPairProductId = N'" + Conversions.ToString(objworkorder.BPairProductId) + "',   WOOverHeadCost = N'" + Conversions.ToString(objworkorder.WOOverheadCost) + "',   WOAdditionalCost = N'" + Conversions.ToString(objworkorder.WOAdditionalCost) + "',   Comments = N'" + objworkorder.Comments.Trim().Replace("'", "''") + "',   EditedUserId = " + Conversions.ToString(objworkorder.EditedUserId) + ",   EditedDate = '" + Strings.Format(objworkorder.EnteredDate, "yyyy/MM/dd hh:mm:ss tt") + "'   WHERE WorkOrderId = " + Conversions.ToString(objworkorder.WorkOrderId);
			string commandText = text;
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected));
			objworkorder.ActivityLog.SQLType = "UPDATE";
			objworkorder.ActivityLog.TableName = "tblmmWorkOrderMaster";
			objworkorder.ActivityLog.SQL = text;
			UtilityDAL.BuildSQLLog(objworkorder.ActivityLog, sqlTransaction);
			DataTable wOQtyColors = GetWOQtyColors(objworkorder.WorkOrderId);
			text = "Delete from tblmmWOQtyDetail where WorkOrderId = " + Conversions.ToString(objworkorder.WorkOrderId) + " ";
			string commandText2 = text;
			RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected));
			AddDetail(objworkorder, sqlTransaction);
			if (colorid > 0)
			{
				text = "Delete from tblmmWoOperationCost where WorkOrderId = " + Conversions.ToString(objworkorder.WorkOrderId) + " and colorId='" + Conversions.ToString(colorid) + "'";
				string commandText3 = text;
				RecrodAffected = 0L;
				Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText3, null, ref RecrodAffected));
				AddOperationDetail(objworkorder, sqlTransaction, colorid);
				text = "Delete from tblmmwoMaterialCost where WorkOrderId = " + Conversions.ToString(objworkorder.WorkOrderId) + " and colorId='" + Conversions.ToString(colorid) + "' ";
				string commandText4 = text;
				RecrodAffected = 0L;
				Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText4, null, ref RecrodAffected));
				AddMaterialDetail(objworkorder, sqlTransaction, colorid);
			}
			text = "Delete from tblmmWOSeqDetail where WorkOrderId = " + Conversions.ToString(objworkorder.WorkOrderId) + " ";
			string commandText5 = text;
			RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText5, null, ref RecrodAffected));
			AddSequenceDetail(objworkorder, sqlTransaction);
			objworkorder.ActivityLog.FormAction = "UPDATE";
			objworkorder.ActivityLog.RefType = "Work Order Id";
			objworkorder.ActivityLog.LogRef = Conversions.ToString(objworkorder.WorkOrderId);
			UtilityDAL.BuildActivityLog(objworkorder.ActivityLog, sqlTransaction);
			sqlTransaction.Commit();
			AddCostSheet(objworkorder);
			int count = objworkorder.WorkOrderQtyDetailList.Count;
			if (count < wOQtyColors.Rows.Count)
			{
				DataTable wOQtyColors2 = GetWOQtyColors(objworkorder.WorkOrderId);
				foreach (DataRow row in wOQtyColors.Rows)
				{
					int num = checked((int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(row["colorid"]))));
					DataRow[] array = wOQtyColors2.Select("(colorid) = " + Conversions.ToString(num));
					if (array.Length <= 0)
					{
						DeleteCostSheet(objworkorder.WorkOrderId, num);
					}
				}
			}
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

	private bool CheckGTN(int workorderid)
	{
		try
		{
			string selectCommandText = "select GTNId from tblmmgoodstransfer where workorderid=" + Conversions.ToString(workorderid) + " ";
			objDA = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable();
			objDA.Fill(dataTable);
			if (dataTable.Rows.Count == 0)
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

	public bool Deleted(WorkOrder objworkorder, int Id = 0)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			if (!CheckGTN(objworkorder.WorkOrderId))
			{
				throw new Exception("Work order can't be deleted , GTN or material issuance against this work order exists");
			}
			string text = "DELETE FROM tblmmWOQtyDetail  WHERE WorkOrderId = " + Conversions.ToString(objworkorder.WorkOrderId);
			Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null)));
			objworkorder.ActivityLog.SQLType = "Delete";
			objworkorder.ActivityLog.TableName = "tblmmWOQtyDetail";
			objworkorder.ActivityLog.SQL = text;
			objworkorder.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objworkorder.ActivityLog, sqlTransaction);
			objworkorder.ActivityLog.FormAction = "Delete";
			objworkorder.ActivityLog.LogRef = Conversions.ToString(objworkorder.WorkOrderId);
			objworkorder.ActivityLog.RefType = "WorkOrder Quantity Detail";
			UtilityDAL.BuildActivityLog(objworkorder.ActivityLog, sqlTransaction);
			string text2 = "DELETE FROM tblmmWoOperationCost  WHERE WorkOrderId = " + Conversions.ToString(objworkorder.WorkOrderId);
			Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text2, null)));
			objworkorder.ActivityLog.SQLType = "Delete";
			objworkorder.ActivityLog.TableName = "tblmmWoOperationCost";
			objworkorder.ActivityLog.SQL = text2;
			objworkorder.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objworkorder.ActivityLog, sqlTransaction);
			objworkorder.ActivityLog.FormAction = "Delete";
			objworkorder.ActivityLog.LogRef = Conversions.ToString(objworkorder.WorkOrderId);
			objworkorder.ActivityLog.RefType = "WorkOrder Operation Detail";
			UtilityDAL.BuildActivityLog(objworkorder.ActivityLog, sqlTransaction);
			string text3 = "DELETE FROM tblmmWOMaterialCost  WHERE WorkOrderId = " + Conversions.ToString(objworkorder.WorkOrderId);
			Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null)));
			objworkorder.ActivityLog.SQLType = "Delete";
			objworkorder.ActivityLog.TableName = "tblmmWOMaterialCost";
			objworkorder.ActivityLog.SQL = text3;
			objworkorder.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objworkorder.ActivityLog, sqlTransaction);
			objworkorder.ActivityLog.FormAction = "Delete";
			objworkorder.ActivityLog.LogRef = Conversions.ToString(objworkorder.WorkOrderId);
			objworkorder.ActivityLog.RefType = "WorkOrder Material Detail";
			UtilityDAL.BuildActivityLog(objworkorder.ActivityLog, sqlTransaction);
			string text4 = "DELETE FROM tblmmWOSeqDetail  WHERE WorkOrderId = " + Conversions.ToString(objworkorder.WorkOrderId);
			Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text4, null)));
			objworkorder.ActivityLog.SQLType = "Delete";
			objworkorder.ActivityLog.TableName = "tblmmWOSeqDetail";
			objworkorder.ActivityLog.SQL = text4;
			objworkorder.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objworkorder.ActivityLog, sqlTransaction);
			objworkorder.ActivityLog.FormAction = "Delete";
			objworkorder.ActivityLog.LogRef = Conversions.ToString(objworkorder.WorkOrderId);
			objworkorder.ActivityLog.RefType = "WorkOrder Sequence Detail";
			UtilityDAL.BuildActivityLog(objworkorder.ActivityLog, sqlTransaction);
			string text5 = "DELETE FROM tblmmWorkOrderMaster  WHERE WorkOrderId = " + Conversions.ToString(objworkorder.WorkOrderId);
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text5, null, ref RecrodAffected));
			objworkorder.ActivityLog.SQLType = "Delete";
			objworkorder.ActivityLog.TableName = "tblmmWorkOrderMaster";
			objworkorder.ActivityLog.SQL = text5;
			objworkorder.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objworkorder.ActivityLog, sqlTransaction);
			objworkorder.ActivityLog.FormAction = "Delete";
			objworkorder.ActivityLog.LogRef = Conversions.ToString(objworkorder.WorkOrderId);
			objworkorder.ActivityLog.RefType = "Sequence Template Id";
			UtilityDAL.BuildActivityLog(objworkorder.ActivityLog, sqlTransaction);
			sqlTransaction.Commit();
			return true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			sqlTransaction.Rollback();
			throw ex2;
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
			string selectCommandText = "SELECT     A.WorkOrderId, A.WONoPrefix+''+Convert(nvarchar(50),A.WONo) As [WO No], A.RefNo as [Ref No], A.ProductionLineId,PL.ProductionLineName, A.LineItemId,LI.field_name As [Line Item], A.ProductId,P.item_name As [Product],tbldefcombinitions.field_name As Color, isnull(A.WOQty,0) As [WO Qty],  A.WOStatus As [WO Status], A.WOType As [WO Type], A.ProfitMargin As [Profit Margin],A.ProfitType as [Profit Type],  A.BPairProductId,(select item_name from tbldefproducts where Product_id=A.BPairProductId) as [B-Pair Product] , A.WOOverheadCost as [WO Overhead Cost], A.WOAdditionalCost as [WO Additional Cost],A.CompletionDate as [Completion Date], A.Comments, B.User_name AS [Entered User], A.EnteredDate AS [Entered Date],  C.User_name AS [Edited User], A.EditedDate AS [Edited Date], 'Close' as [Close]  FROM tblmmWorkOrderMaster AS A INNER JOIN  tblmmdefProductionLine As PL on A.ProductionLineId=PL.ProductionLineId Inner JOin  tbldefLineItems As LI on A.LineItemId=LI.line_Item_id inner join  tbldefproducts As P on A.ProductId=P.Product_id inner Join  TblSecurityUser AS B ON A.EnteredUserId = B.User_id LEFT OUTER JOIN  TblSecurityUser AS C ON A.EditedUserId = C.User_id  Inner Join (select Distinct workorderid, min(ColorId) As ColorId from tblmmwoqtydetail group by workorderid )  As tblmmwoqtydetail On tblmmwoqtydetail.WorkOrderId = A.WorkOrderId  Inner Join  tbldefcombinitions On tbldefcombinitions.combinition_id = tblmmwoqtydetail.colorId  order by A.workorderid desc ";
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

	public DataTable GetAllDetail(string strCondition = "")
	{
		try
		{
			string selectCommandText = "select A.WOQtyId,A.ProductItemId,A.ColorId,B.field_name As [Color Name],A.SizeId,A.Quantity As [Quantity],'0' As [Total Quantity],'delete' As [Delete]  from tblmmWOQtyDetail As A inner Join tbldefCombinitions As B on A.ColorId=B.Combinition_Id  Where WorkOrderId='" + strCondition + "'";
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

	public DataTable GetAllOperaionDetail(int colorid = 0, string strCondition = "")
	{
		try
		{
			string selectCommandText = " with q1 as (select A.DeptId,B.DeptName,A.JobId As [DeptJobId],C.DeptJobName,A.Rate,A.StandardRate,A.Remarks   from tblmmWoOperationCost As A inner Join tblmmdefdepartment As B on A.Deptid=B.Deptid   inner join tblmmDefDepartmentJobs As C on A.JobId=C.DeptJobId   where(A.workorderid = '" + strCondition + "' And A.colorId = '" + Conversions.ToString(colorid) + "')   ),   q2 as (select sum(Quantity) as [WO Qty] from tblmmwoqtydetail where workorderid='" + strCondition + "' and colorid='" + Conversions.ToString(colorid) + "')   select DeptId,DeptName,DeptJobId,DeptJobName,Rate,StandardRate,[WO Qty],Rate * [WO Qty] As [WO Cost],Remarks,'Delete' As [Delete]   from q1,q2 ";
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

	public DataTable GetAllMaterialDetail(int colorid = 0, string strCondition = "")
	{
		try
		{
			string selectCommandText = "with q1 as (  select A.DeptId,B.DeptName as [Dept Name],A.ItemId,D.Item_name as [Material Name],  A.UnitRate As [Rate],A.UnitQty As [Unit Qty],A.Remarks,'Delete'  as [Delete],  E.field_code as [UOM] from tblmmwoMaterialcost as A inner join tblmmdefdepartment As B on A.DeptId=B.DeptId  inner join tblproductitem as C on A.ItemId=C.product_item_id   inner join tbldefproducts as D on D.product_id = C.Product_id left outer join dbo.cboProductLifeType as E ON E.Product_Life_Type_ID = D.product_life_type  where workorderid='" + strCondition + "' and colorid = '" + Conversions.ToString(colorid) + "'),  q2 as(select sum(Quantity) as [WO Qty] from tblmmWOQtyDetail where workorderid='" + strCondition + "' and colorid='" + Conversions.ToString(colorid) + "')   select DeptId,[Dept Name],ItemId AS [RawMaterialID],[Material Name],  [Rate],[Unit Qty],[UOM], [Rate] * [Unit Qty] as [Unit Cost],[WO Qty],[WO Qty] * [Unit Qty] * [Rate] as [WO Cost],Remarks,'Delete'  as [Delete]   from q1,q2 ";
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

	public DataTable GetAllMaterialDetail1(int WOId)
	{
		try
		{
			string selectCommandText = "select colorid,deptid,itemid,unitrate,unitqty,remarks from tblmmwomaterialcost where workorderid='" + Conversions.ToString(WOId) + "' ";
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

	public DataTable GetAllOperationDetail1(int WOId)
	{
		try
		{
			string selectCommandText = "select colorid,Deptid,jobid,Rate,StandardRate, remarks from tblmmwoOperationcost where workorderid='" + Conversions.ToString(WOId) + "' ";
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

	public bool InsertRefreshed(DataTable data, int WOId)
	{
		try
		{
			string commandText = "DELETE FROM tblmmwomaterialcost  WHERE WorkOrderId = " + Conversions.ToString(WOId);
			Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null)));
			if (data.Rows.Count > 0)
			{
				foreach (DataRow row in data.Rows)
				{
					string commandText2 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("Insert into tblmmwomaterialcost (workorderid,Colorid,Deptid,ItemId,UnitRate,UnitQty,Remarks ) values('" + Conversions.ToString(WOId), "','"), Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(row[0])))), "','"), Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(row[1])))), "','"), Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(row[2])))), "','"), Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(row[3])))), "','"), Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(row[4])))), "','"), Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(row[5], null, "Trim", new object[0], null, null, null), null, "Replace", new object[2] { "'", "''" }, null, null, null))), "", RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(row[5], null, "Trim", new object[0], null, null, null), null, "Replace", new object[2] { "'", "''" }, null, null, null)))), "' )"), " Select Ident_Current('tblmmwomaterialcost')"));
					int num = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText2, null)));
				}
			}
			return true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		finally
		{
			SqlDataAdapter sqlDataAdapter = null;
		}
	}

	public bool InsertRefreshedOperations(DataTable data, int WOId)
	{
		try
		{
			string commandText = "DELETE FROM tblmmwooperationcost  WHERE WorkOrderId = " + Conversions.ToString(WOId);
			Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null)));
			if (data.Rows.Count > 0)
			{
				foreach (DataRow row in data.Rows)
				{
					string commandText2 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("Insert into tblmmwooperationcost (workorderid,Colorid,Deptid,JobId,Rate,StandardRate,Remarks ) values('" + Conversions.ToString(WOId), "','"), Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(row[0])))), "','"), Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(row[1])))), "','"), Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(row[2])))), "','"), Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(row[3])))), "','"), Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(row[4])))), "','"), Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(row[5], null, "Trim", new object[0], null, null, null), null, "Replace", new object[2] { "'", "''" }, null, null, null))), "", RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(row[5], null, "Trim", new object[0], null, null, null), null, "Replace", new object[2] { "'", "''" }, null, null, null)))), "' )"), " Select Ident_Current('tblmmwooperationcost')"));
					int num = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText2, null)));
				}
			}
			return true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		finally
		{
			SqlDataAdapter sqlDataAdapter = null;
		}
	}

	public DataTable GetAllSequenceDetail(string strCondition = "")
	{
		try
		{
			string selectCommandText = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strCondition, "", TextCompare: true) != 0) ? ("select A.DeptId,B.DeptName,A.SequenceNo,A.DeptType As [DepartmentType],'delete' As [Delete]  from tblmmWOSeqDetail As A inner Join tblmmdefdepartment As B on A.DeptId=B.DeptId  where WorkOrderId = '" + strCondition + "' ORDER BY A.SequenceNo ") : "select A.WorkOrderId,A.DeptId,B.DeptName,A.SequenceNo,A.DeptType As [DepartmentType],'delete' As [Delete]  from tblmmWOSeqDetail As A inner Join tblmmdefdepartment As B on A.DeptId=B.DeptId ORDER BY A.SequenceNo");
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

	public DataTable RefreshMaterialCost(int WOId)
	{
		try
		{
			string selectCommandText = "  select Itemid from tblmmwoMaterialcost where workorderid='" + Conversions.ToString(WOId) + "'";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable();
			sqlDataAdapter.Fill(dataTable);
			DataTable dataTable2 = new DataTable();
			DataColumn dataColumn = new DataColumn();
			dataColumn.DataType = typeof(double);
			dataColumn.ColumnName = "r";
			dataTable2.Columns.Add(dataColumn);
			foreach (DataRow row in dataTable.Rows)
			{
				DataRow dataRow2 = dataTable2.NewRow();
				int num = Conversions.ToInteger(row[0]);
				string commandText = "select Avg_Cost_Price from tblproductitem  where Product_item_id ='" + Conversions.ToString(num) + "'";
				double num2 = Convert.ToDouble(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null)));
				dataRow2[0] = num2;
				dataTable2.Rows.Add(dataRow2);
				dataTable2.AcceptChanges();
			}
			return dataTable2;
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

	public DataTable RefreshOperationCost(int WOId)
	{
		try
		{
			string selectCommandText = "select jobId from tblmmwooperationcost where workorderid='" + Conversions.ToString(WOId) + "'";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable();
			sqlDataAdapter.Fill(dataTable);
			DataTable dataTable2 = new DataTable();
			DataColumn dataColumn = new DataColumn();
			dataColumn.DataType = typeof(double);
			dataColumn.ColumnName = "r";
			dataTable2.Columns.Add(dataColumn);
			foreach (DataRow row in dataTable.Rows)
			{
				DataRow dataRow2 = dataTable2.NewRow();
				int num = Conversions.ToInteger(row[0]);
				string commandText = "select jobCost from tblmmdefdepartmentjobs  where DeptJobId ='" + Conversions.ToString(num) + "'";
				double num2 = Convert.ToDouble(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null)));
				dataRow2[0] = num2;
				dataTable2.Rows.Add(dataRow2);
				dataTable2.AcceptChanges();
			}
			return dataTable2;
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
			objDA = null;
		}
	}

	public DataTable GetCostColors(int WOId)
	{
		try
		{
			strSQL = "select distinct C.field_name from  tblmmwomaterialcost as A   inner join tblDefCombinitions As C on A.colorid=C.combinition_id  where(A.workorderid = '" + Conversions.ToString(WOId) + "')  union select distinct C.field_name from  tblmmwooperationcost as A   inner join tblDefCombinitions As C on A.colorid=C.combinition_id  where(A.workorderid = '" + Conversions.ToString(WOId) + "') ";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(strSQL, SQLHelper.CON_STR);
			MyCollection = new DataTable();
			sqlDataAdapter.Fill(MyCollection);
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
			SqlDataAdapter sqlDataAdapter = null;
		}
	}

	public DataTable RetrieveRecord(int WOId, int LineItemId, int ProductId, int ColorId, int CostSheetID)
	{
		try
		{
			strSQL = " with q1 As(  select distinct CS.ColorId,A.DeptId,B.DeptName As [Dept Name],A.ItemId,D.item_name[Material Name],A.UnitCost As [Rate],A.Quantity As [Unit Qty],A.UnitCost * A.Quantity As [Unit Cost],A.CostSheetId,A.Remarks, E.field_code as [UOM]  from  tblmmcostsheet AS CS  inner join tblmmmaterialcost As A on A.costsheetid=CS.costsheetid inner join   tblProductItem AS C on A.ItemId=C.Product_Item_ID  inner join  tblDefProducts AS D ON D.product_id = C.Product_ID INNER JOIN  tblmmDefDepartment AS B ON A.DeptId = B.DeptId left outer join dbo.cboProductLifeType as E ON E.Product_Life_Type_ID = D.product_life_type  where(A.costsheetid = '" + Conversions.ToString(CostSheetID) + "')  ),  q2 as (select sum(Quantity) as [WO Qty] from tblmmwoqtydetail where workorderid='" + Conversions.ToString(WOId) + "' and colorid='" + Conversions.ToString(ColorId) + "')  select DeptId,[Dept Name],ItemId As [RawMaterialID],[Material Name],[Rate],[Unit Qty],[UOM],[Unit Cost],[WO Qty],[WO Qty] * [Unit Cost] As [WO Cost],Remarks,'Delete' As [Delete] from q1,q2 ";
			MyCollection = new DataTable();
			objDA = new SqlDataAdapter(strSQL, SQLHelper.CON_STR);
			objDA.Fill(MyCollection);
			return MyCollection;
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
			objDA = null;
		}
	}

	public DataTable RetrieveOperationRecord(int WOId, int LineItemId, int ProductId, int ColorId, int CostSheetID)
	{
		try
		{
			strSQL = " with q1 as (select A.DeptId,B.DeptName,A.DeptJobId,C.DeptJobName,A.UnitCost As [Rate],A.StandardCost As [StandardRate],A.Remarks  from tblmmoperationcost As A inner Join tblmmdefdepartment As B on A.Deptid=B.Deptid  inner join tblmmDefDepartmentJobs As C on A.DeptJobId=C.DeptJobId  where(A.CostSheetId = '" + Conversions.ToString(CostSheetID) + "')),  q2 as (select sum(Quantity) as [WO Qty] from tblmmwoqtydetail where workorderid='" + Conversions.ToString(WOId) + "' and colorid='" + Conversions.ToString(ColorId) + "')  select DeptId,DeptName,DeptJobId,DeptJobName,Rate,StandardRate,[WO Qty],Rate * [WO Qty] As [WO Cost],Remarks,'Delete' As [Delete]  from q1,q2 ";
			MyCollection = new DataTable();
			objDA = new SqlDataAdapter(strSQL, SQLHelper.CON_STR);
			objDA.Fill(MyCollection);
			return MyCollection;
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
			objDA = null;
		}
	}

	public bool DeleteRecords(int WOId)
	{
		bool result = default(bool);
		try
		{
			string text = "";
			text = "Delete from tblmmWoOperationCost where WorkOrderId = " + Conversions.ToString(WOId) + " ";
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, text, null));
			text = "Delete from tblmmwoMaterialCost where WorkOrderId = " + Conversions.ToString(WOId) + " ";
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, text, null));
			result = true;
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public bool CheckWO(int WOId)
	{
		try
		{
			strSQL = "select GTNID from tblmmGoodsTransfer where workorderid='" + Conversions.ToString(WOId) + "' and warehouseid > 0 ";
			MyCollection = new DataTable();
			objDA = new SqlDataAdapter(strSQL, SQLHelper.CON_STR);
			objDA.Fill(MyCollection);
			if (MyCollection.Rows != null && MyCollection.Rows.Count > 0)
			{
				return false;
			}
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
		finally
		{
			objDA = null;
		}
	}

	public DataTable GetReceiveDepts(int WOId)
	{
		try
		{
			strSQL = "select ReceiveDeptId from tblmmGoodsTransfer where workorderid=" + Conversions.ToString(WOId);
			MyCollection = new DataTable();
			objDA = new SqlDataAdapter(strSQL, SQLHelper.CON_STR);
			objDA.Fill(MyCollection);
			return MyCollection;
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
			objDA = null;
		}
	}

	public bool CloseWorkOrder(int WOID, string status, string comments, int userId)
	{
		try
		{
			string commandText = " update tblmmworkordermaster set wostatus = '" + status + "', comments = '" + comments + "' , editeddate = getdate(), editeduserid = " + Conversions.ToString(userId) + ", actualcompletiondate = getdate() where workorderid = " + Conversions.ToString(WOID) + " ";
			SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			return true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}
}
