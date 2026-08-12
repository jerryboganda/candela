using System;
using System.Data;
using System.Data.SqlClient;
using System.Runtime.CompilerServices;
using System.Text;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace DAL;
public class GoodsTransferToDepartmentDAL
{
	private bool isAutoRcvOn;

	public GoodsTransferToDepartmentDAL()
	{
		isAutoRcvOn = Conversions.ToBoolean(new ProductionConfigurationDAL().GetProductionConfigurationValue("AutoReceiveGTN"));
	}

	public bool Add(GoodsTransferToDepartment objGTN, SupplierInvoice objSI, SqlTransaction trans)
	{
		try
		{
			if (objGTN.isLastDept && new GRNDAL().Add(objSI, trans))
			{
				objGTN.GRNID = checked((int)Math.Round(GetGTNID(objGTN.WareHouseId, trans)));
			}
			string text = " Update tblmmGoodsTransfer set IsDispatch = '" + Conversions.ToString(objGTN.IsDispatch) + "' where WorkOrderId = " + Conversions.ToString(objGTN.WorkOrderId) + "  AND  ReceiveDeptId = " + Conversions.ToString(objGTN.DispatchDeptId) + " AND GTNStatus = 'Receive'";
			string commandText = text;
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected);
			text = "INSERT INTO tblmmGoodsTransfer ( GTNPrefix, GTNNo, RefNo, WorkOrderId, TransferDate, DispatchDeptId, ReceiveDeptId, GTNStatus, GRNId, WareHouseId, isBPair,   Comments, EnteredUserId, EnteredDate)  VALUES ( '" + objGTN.GTNPrefix.Trim().Replace("'", "''") + "', " + Conversions.ToString(objGTN.GTNNo) + ", '" + objGTN.RefNo.Trim().Replace("'", "''") + "', " + Conversions.ToString(objGTN.WorkOrderId) + ",   '" + Strings.Format(objGTN.TransferDate, "yyyy/MM/dd hh:mm:ss tt") + "', " + Conversions.ToString(objGTN.DispatchDeptId) + " , " + Conversions.ToString(objGTN.ReceiveDeptId) + " , N'" + objGTN.GTNStatus.Trim().Replace("'", "''") + "',  " + Conversions.ToString(objGTN.GRNID) + ", " + Conversions.ToString(objGTN.WareHouseId) + ", '" + Conversions.ToString(objGTN.isBPair) + "', N'" + objGTN.Comments.Trim().Replace("'", "''") + "',  " + Conversions.ToString(objGTN.EnteredUserId) + ", '" + Strings.Format(objGTN.EnteredDate, "yyyy/MM/dd hh:mm:ss tt") + "')  Select Ident_Current('tblmmGoodsTransfer')";
			objGTN.GTNId = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(trans, CommandType.Text, text, null)));
			text = "INSERT INTO tblmmGoodsTransfer ( GTNID, GTNPrefix, GTNNo, RefNo, WorkOrderId, TransferDate, DispatchDeptId, ReceiveDeptId, GTNStatus, Comments, EnteredUserId, EnteredDate, EditedUserId, EditedDate )  VALUES (" + Conversions.ToString(objGTN.GTNId) + " ,'" + objGTN.GTNPrefix.Trim().Replace("'", "''") + "', " + Conversions.ToString(objGTN.GTNNo) + ", '" + objGTN.RefNo.Trim().Replace("'", "''") + "', " + Conversions.ToString(objGTN.WorkOrderId) + ",   '" + Strings.Format(objGTN.TransferDate, "yyyy/MM/dd hh:mm:ss tt") + "', " + Conversions.ToString(objGTN.DispatchDeptId) + " , " + Conversions.ToString(objGTN.ReceiveDeptId) + " , N'" + objGTN.GTNStatus.Trim().Replace("'", "''") + "', N'" + objGTN.Comments.Trim().Replace("'", "''") + "',  " + Conversions.ToString(objGTN.EnteredUserId) + ", '" + Strings.Format(objGTN.EnteredDate, "yyyy/MM/dd hh:mm:ss tt") + "') ";
			objGTN.ActivityLog.SQLType = "INSERT";
			objGTN.ActivityLog.TableName = "tblmmGoodsTransfer";
			objGTN.ActivityLog.SQL = text;
			UtilityDAL.BuildSQLLog(objGTN.ActivityLog, trans);
			AddDetail(objGTN, trans);
			objGTN.ActivityLog.FormAction = "Save";
			objGTN.ActivityLog.RefType = "GTN ID";
			objGTN.ActivityLog.LogRef = Conversions.ToString(objGTN.GTNId);
			UtilityDAL.BuildActivityLog(objGTN.ActivityLog, trans);
			UpdateWOStatus(objGTN.WorkOrderId, trans);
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

	private bool AddDetail(GoodsTransferToDepartment objGTN, SqlTransaction trans)
	{
		try
		{
			foreach (GoodsTransferToDepartmentDetails gTDetail in objGTN.GTDetailList)
			{
				string commandText = "INSERT INTO tblmmGoodsTransferDetail (GTNId,ProductItemId, ColorId, SizeId, ColorQty, AlreadyTransferQty, QtyToTransfer) Values (" + Conversions.ToString(objGTN.GTNId) + "," + Conversions.ToString(gTDetail.ProductItemId) + " ," + Conversions.ToString(gTDetail.ColorId) + "," + Conversions.ToString(gTDetail.SizeId) + " ," + Conversions.ToString(gTDetail.ColorQty) + ", " + Conversions.ToString(gTDetail.AlreadyTransferQty) + "  , " + Conversions.ToString(gTDetail.QtyToTransfer) + ") Select Ident_Current('tblmmGoodsTransferDetail')";
				gTDetail.GTNDetailId = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(trans, CommandType.Text, commandText, null)));
				commandText = "INSERT INTO tblmmGoodsTransferDetail ( GTNDetailId,  GTNId, ProductItemId, ColorId, SizeId, ColorQty, AlreadyTransferQty, QtyToTransfer) Values ( " + Conversions.ToString(gTDetail.GTNDetailId) + " ," + Conversions.ToString(objGTN.GTNId) + "," + Conversions.ToString(gTDetail.ProductItemId) + " ," + Conversions.ToString(gTDetail.ColorId) + "," + Conversions.ToString(gTDetail.SizeId) + " ," + Conversions.ToString(gTDetail.ColorQty) + ", " + Conversions.ToString(gTDetail.AlreadyTransferQty) + "  ," + Conversions.ToString(gTDetail.QtyToTransfer) + ")";
				gTDetail.ActivityLog.SQLType = "INSERT";
				gTDetail.ActivityLog.TableName = "tblmmDefJobTemplateDetail";
				gTDetail.ActivityLog.SQL = commandText;
				UtilityDAL.BuildSQLLog(gTDetail.ActivityLog, trans);
			}
			if (objGTN.HasWastage)
			{
				foreach (GoodsWastageDetails gWDetail in objGTN.GWDetailList)
				{
					string commandText = "INSERT INTO tblmmGoodsWastage (GTNId, ProductItemId, ColorId, SizeId, AlreadyWastedQty, WastageQty, WastageTypeId, WastageReason) Values (" + Conversions.ToString(objGTN.GTNId) + "," + Conversions.ToString(gWDetail.ProductItemId) + "," + Conversions.ToString(gWDetail.ColorId) + "," + Conversions.ToString(gWDetail.SizeId) + ", " + Conversions.ToString(gWDetail.AlreadyWastedQty) + " ," + Conversions.ToString(gWDetail.WastageQty) + "," + Conversions.ToString(gWDetail.WastageTypeId) + ",N'" + gWDetail.WastageReason.Trim().Replace("'", "''") + "') Select Ident_Current('tblmmGoodsWastage')";
					gWDetail.WastageId = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(trans, CommandType.Text, commandText, null)));
					commandText = "INSERT INTO tblmmGoodsWastage (WastageId, GTNId,ProductItemId, ColorId, SizeId, AlreadyWastedQty, WastageQty, WastageTypeId, WastageReason) Values (" + Conversions.ToString(gWDetail.WastageId) + " " + Conversions.ToString(objGTN.GTNId) + ", " + Conversions.ToString(gWDetail.ProductItemId) + ", " + Conversions.ToString(gWDetail.ColorId) + "," + Conversions.ToString(gWDetail.SizeId) + ", " + Conversions.ToString(gWDetail.AlreadyWastedQty) + " ," + Conversions.ToString(gWDetail.WastageQty) + "," + Conversions.ToString(gWDetail.WastageTypeId) + ",N'" + gWDetail.WastageReason.Trim().Replace("'", "''") + "')";
					gWDetail.ActivityLog.SQLType = "INSERT";
					gWDetail.ActivityLog.TableName = "tblmmGoodsWastage";
					gWDetail.ActivityLog.SQL = commandText;
					UtilityDAL.BuildSQLLog(gWDetail.ActivityLog, trans);
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		bool result = default(bool);
		return result;
	}

	private bool UpdateGTNStatus(GoodsTransferToDepartment objGTN, SqlTransaction trans)
	{
		try
		{
			string text = "Update tblmmGoodsTransfer set GTNStatus = '" + objGTN.GTNStatus + "' where GTNId = " + Conversions.ToString(objGTN.GTNId) + " ";
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(trans, CommandType.Text, text, null, ref RecrodAffected);
			objGTN.ActivityLog.SQLType = "Update";
			objGTN.ActivityLog.TableName = "tblmmGoodsTransfer";
			objGTN.ActivityLog.SQL = text;
			UtilityDAL.BuildSQLLog(objGTN.ActivityLog, trans);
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

	public bool Update(GoodsTransferToDepartment objGTN, SupplierInvoice objSI, SqlTransaction trans)
	{
		try
		{
			if (!objGTN.isLastDept || new GRNDAL().Update(objSI))
			{
			}
			string text = " Update tblmmGoodsTransfer set IsDispatch = '" + Conversions.ToString(objGTN.IsDispatch) + "' where WorkOrderId = " + Conversions.ToString(objGTN.WorkOrderId) + "  AND  ReceiveDeptId = " + Conversions.ToString(objGTN.DispatchDeptId) + " AND GTNStatus = 'Receive'";
			string commandText = text;
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected);
			text = "UPDATE tblmmGoodsTransfer SET  RefNo = N'" + objGTN.RefNo.Trim().Replace("'", "''") + "',  Comments = N'" + objGTN.Comments.Trim().Replace("'", "''") + "',   WareHouseId = " + Conversions.ToString(objGTN.WareHouseId) + ",  isBPair = '" + Conversions.ToString(objGTN.isBPair) + "',  GTNStatus = '" + objGTN.GTNStatus + "',  EditedUserId = " + Conversions.ToString(objGTN.EditedUserId) + ",   EditedDate = '" + Strings.Format(objGTN.EnteredDate, "yyyy/MM/dd hh:mm:ss tt") + "'   WHERE GTNId = " + Conversions.ToString(objGTN.GTNId);
			string commandText2 = text;
			RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText2, null, ref RecrodAffected));
			objGTN.ActivityLog.SQLType = "UPDATE";
			objGTN.ActivityLog.TableName = "tblmmGoodsTransfer";
			objGTN.ActivityLog.SQL = text;
			UtilityDAL.BuildSQLLog(objGTN.ActivityLog, trans);
			text = "Delete from tblmmGoodsTransferDetail where GTNId = " + Conversions.ToString(objGTN.GTNId) + " ";
			string commandText3 = text;
			RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText3, null, ref RecrodAffected);
			text = "Delete from tblmmGoodsWastage where GTNId = " + Conversions.ToString(objGTN.GTNId) + " ";
			string commandText4 = text;
			RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText4, null, ref RecrodAffected);
			AddDetail(objGTN, trans);
			objGTN.ActivityLog.FormAction = "UPDATE";
			objGTN.ActivityLog.RefType = "GTN Id";
			objGTN.ActivityLog.LogRef = Conversions.ToString(objGTN.GTNId);
			UtilityDAL.BuildActivityLog(objGTN.ActivityLog, trans);
			UpdateWOStatus(objGTN.WorkOrderId, trans);
			return true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public double GetGTNID(int ShopID, SqlTransaction trans)
	{
		try
		{
			string text = "Select MAX(isNull(Invoice_id,0)) [InvoiceId]  from tblsupplierinvoice where shop_id = " + Conversions.ToString(ShopID) + "";
			return Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(trans, CommandType.Text, text.ToString(), null)));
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

	public DataTable GetWONo(int DeptId, string Status)
	{
		try
		{
			string selectCommandText = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Status, "Dispatch", TextCompare: true) != 0) ? ("Select Distinct G.WorkOrderId, WO.WONoPRefix+''+Convert(nvarchar(50),WONo) [WO No]   from tblmmGoodsTransfer G  Inner Join tblmmWorkOrderMaster WO On G.WorkOrderId = WO.WorkOrderId  Where G.ReceiveDeptId = " + Conversions.ToString(DeptId) + " AND G.GTNStatus = 'Dispatch' and wo.wostatus <> 'Closed' ") : ("Select Distinct G.WorkOrderId, WO.WONoPRefix+''+Convert(nvarchar(50),WONo) [WO No]   from tblmmGoodsTransfer G  Inner Join tblmmWorkOrderMaster WO On G.WorkOrderId = WO.WorkOrderId  Where G.ReceiveDeptId = " + Conversions.ToString(DeptId) + " AND IsNull(G.IsDispatch,0) <> 1 AND G.GTNStatus = 'Receive' and wo.wostatus <> 'Closed' "));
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

	public DataTable GetSeqNextDepartment(int DeptId, int WOId)
	{
		try
		{
			string selectCommandText = "select Top 1 S.SequenceNo, S.DeptId, D.DeptName, (Select SequenceNo from tblmmWOSeqDetail where deptId = " + Conversions.ToString(DeptId) + " AND WorkOrderId = " + Conversions.ToString(WOId) + ") [CurrentSeq] from tblmmWOSeqDetail S Inner Join  tblmmDefDepartment D on S.DeptId = D.DeptId  where S.SequenceNo > (Select SequenceNo from tblmmWOSeqDetail where deptId = " + Conversions.ToString(DeptId) + " AND WorkOrderId = " + Conversions.ToString(WOId) + ") AND WorkOrderId = " + Conversions.ToString(WOId) + " Order BY SequenceNo";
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

	public DataTable GetGoodsToTransferDispatch(int WOID, int DeptId, bool isBPair)
	{
		try
		{
			string selectCommandText = ((!isBPair) ? ("select   GTD.ProductItemId,P.Item_Name [Product], GTD.ColorId, C.Field_name [Color],GTD.SizeId,S.Field_Name [Size], sum(GTD.QtyTOTransfer) [Color Qty], (Select ISNULL(SUM(QtyToTransfer),0) from tblmmGoodsTransferDetail D Inner Join tblmmGoodsTransfer G ON D.GTNId = G.GTNID   Where D.ColorId = GTD.ColorId AND D.sizeId = GTD.SizeId   AND G.WorkOrderId = GT.WorkOrderId AND G.DispatchDeptId = " + Conversions.ToString(DeptId) + " ) as  [Already Transferred],  0  AS [QtyTOTransfer],  '' [Delete] from tblmmGoodsTransfer GT Inner Join tblmmGoodsTransferDetail GTD On GT.GTNId = GTD.GTNID Inner Join  tblmmWorkOrderMaster WO ON GT.WorkOrderId = WO.WorkOrderId INNER JOIN tblDefCombinitions C ON C.combinition_id =    GTD.ColorId INNER JOIN tblDefSizes S ON S.size_id = GTD.SizeId Inner Join   tblDefProducts P on P.Product_id = WO.ProductId Where GT.ReceiveDeptId = " + Conversions.ToString(DeptId) + " AND GT.GTNStatus = 'Receive' And GT.GTNID in (Select GTNID from tblmmGoodsTransfer Where WorkOrderId = " + Conversions.ToString(WOID) + ")  group by P.Item_Name, GTD.ColorId, C.Field_name,GTD.SizeId ,GT.WorkOrderId, S.Field_Name,GTD.ProductItemId  ") : ("SELECT     (Select Product_Item_id from tblProductItem Where Combinition_id =GTD.ColorId And Size_id = GTD.SizeId And Product_id = P.product_id )  [ProductItemId], P.item_name AS Product, GTD.ColorId, C.field_name AS Color, GTD.SizeId, S.field_name AS Size, SUM(GTD.QtyToTransfer) AS [Color Qty],    (SELECT     ISNULL(SUM(D.QtyToTransfer), 0) AS Expr1 FROM          tblmmGoodsTransferDetail AS D INNER JOIN  tblmmGoodsTransfer AS G ON D.GTNId = G.GTNId  WHERE      (D.ColorId = GTD.ColorId) AND (D.SizeId = GTD.SizeId) AND (G.WorkOrderId = GT.WorkOrderId) AND (G.DispatchDeptId = " + Conversions.ToString(DeptId) + ")) AS [Already Transferred],  0 AS QtyTOTransfer, '' AS [Delete]  FROM         tblmmGoodsTransfer AS GT INNER JOIN  tblmmGoodsTransferDetail AS GTD ON GT.GTNId = GTD.GTNId INNER JOIN  tblmmWorkOrderMaster AS WO ON GT.WorkOrderId = WO.WorkOrderId INNER JOIN  tblDefCombinitions AS C ON C.combinition_id = GTD.ColorId INNER JOIN  tblDefSizes AS S ON S.size_id = GTD.SizeId INNER JOIN  tblDefProducts AS P ON P.product_id = WO.BPairProductId  WHERE     (GT.ReceiveDeptId = " + Conversions.ToString(DeptId) + ") AND (GT.GTNStatus = 'Receive') AND (GT.GTNId IN  (SELECT     GTNId             FROM tblmmGoodsTransfer  WHERE      (WorkOrderId = " + Conversions.ToString(WOID) + ")))  GROUP BY P.item_name, GTD.ColorId, C.field_name, GTD.SizeId, GT.WorkOrderId, S.field_name, P.product_id"));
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

	public DataTable GetGoodsToReceive(int GTNId)
	{
		try
		{
			string selectCommandText = "select  0 [ProductItemId] ,'' [Product], D.ColorId, C.Field_Name [Color], D.SizeId, S.Field_Name [Size], 0 [WO Qty], 0 [Already Transfered], D.QtyToTransfer [Qty To Receive], '' [Delete]   from tblmmGoodsTransferDetail D  Inner join tblmmGoodsTransfer GT on GT.GTNId = D.GTNId  inner Join tblmmWorkOrderMaster WO On GT.WorkorderId = WO.WorkorderId Inner jOin tblDefCombinitions C on D.ColorId = C.Combinition_Id  Inner Join tblDefSizes S On S.Size_Id = D.SizeId Where GT.GTNID = " + Conversions.ToString(GTNId) + " Group By [ProductItemId] , D.ColorId, C.Field_Name , D.SizeId, S.Field_Name , D.QtyToTransfer  Having(SUM(D.QtyToTransfer) > 0) ";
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

	public DataTable GetProductDetails(int WOID)
	{
		try
		{
			string selectCommandText = "Select Product_Id, isnull(Pur_Con_Unit,1) as Pur_Con_Unit, isnull(Pur_con_Factor,1) as Pur_con_Factor, isnull(Sale_Tax,0) as Sale_Tax, isnull(Tax_At_Retail_Price,0) as Tax_At_Retail_Price, Average_cost [Cost]  From tblDefProducts where Product_Id =  (Select ProductId from tblmmWorkOrderMaster Where WorkORderId = " + Conversions.ToString(WOID) + ")";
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

	public double GetProductPrice(int ProductItemId)
	{
		try
		{
			string text = "Select ISNULL(Product_Price,0) [Product_Price] from tblDefProductPrice Where Product_Item_Id = " + Conversions.ToString(ProductItemId) + " and end_date is null";
			return Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, text.ToString(), null)));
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

	public int GetSupplierId(int GRNId, int WareHouseId)
	{
		try
		{
			string text = "Select ISNULL(Supplier_Id,0) [GRNId] from tblSupplierInvoice Where Invoice_Id = " + Conversions.ToString(GRNId) + " and shop_id =" + Conversions.ToString(WareHouseId) + "";
			return Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, text.ToString(), null)));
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

	public DataTable GetWOProfit(int WOID)
	{
		try
		{
			string selectCommandText = "select m.ProfitType,m.ProfitMargin, Sum(Q.Quantity) WOQty from tblmmworkordermaster m inner join tblmmWOQtyDetail Q on m.WorkORderId = Q.WorkORderId where m.workorderid = " + Conversions.ToString(WOID) + "     Group By m.ProfitType,m.ProfitMargin ";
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

	public double GetProductCost(int ProductItemId, int workorderid)
	{
		try
		{
			string text = "select (select isnull(sum(o.rate),0) from tblmmwooperationcost as o inner join tblmmwoqtydetail as q  on q.workorderid=o.workorderid and q.colorid = o.colorid  where q.ProductItemId=" + Conversions.ToString(ProductItemId) + "  and q.workorderid=" + Conversions.ToString(workorderid) + " )+(select isnull(sum(m.Unitrate * m.UnitQty),0) from tblmmwomaterialcost as m inner join tblmmwoqtydetail as q  on q.workorderid=m.workorderid and q.colorid = m.colorid  where q.ProductItemId=" + Conversions.ToString(ProductItemId) + "  and q.workorderid=" + Conversions.ToString(workorderid) + " )+(select isnull((wooverheadcost+woadditionalcost),0) / WOQty from tblmmworkordermaster where workorderid=" + Conversions.ToString(workorderid) + " )  from  tblmmwoqtydetail ";
			return Convert.ToDouble(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, text.ToString(), null)));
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

	public DataTable GetReceiveGTN(int WOID, int DeptId)
	{
		try
		{
			string selectCommandText = "With GTN as (  Select P.Item_Name [Product], GT.GTNId, GT.GTNPrefix+''+Convert(nvarchar(50),GT.GTNNo) [GTN No],  (Select SUM(D.QtyToTransfer) [Total] from tblmmGoodsTransferDetail D iNNer join tblmmGoodsTransfer G On D.GTNId = G.GTNID  Where G.WorkOrderId = GT.WorkOrderId AND G.GTNStatus = GT.GTNStatus   And G.ReceiveDeptId = GT.ReceiveDeptId AND G.GTNID = GT.GTNId) [Total]  from tblmmGoodsTransfer GT  Inner JOin tblmmWorkOrderMaster WO ON GT.WorkOrderId = WO.WorkOrderId Inner JOin tblDefProducts P on P.Product_id = WO.ProductId  Where GT.WorkOrderId = " + Conversions.ToString(WOID) + " AND GT.GTNStatus = 'Dispatch'   And GT.ReceiveDeptId = " + Conversions.ToString(DeptId) + "  ) Select [Product], [GTNId], [GTN No], [Total] From GTN Where [Total] > 0 ";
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

	public DataTable GetGoodsWastage(int WOID, int DeptId)
	{
		try
		{
			string selectCommandText = " Select GTD.ProductItemId, GTD.ColorId, C.Field_name [Color], GTD.SizeId,S.Field_Name [Size],  (Select isnull(SUM(WastageQty),0) from tblmmGoodsWastage W Inner Join tblmmGoodsTransfer G ON W.GTNID = G.GTNID  Where ColorId = GTD.ColorId AND SizeId = GTD.SizeId AND G.WorkOrderId = GT.WorkOrderId AND G.DispatchDeptId = " + Conversions.ToString(DeptId) + ") [Already Wasted],  0 [Wastage Qty], '' [Wastage Type],  '' [Reason] from tblmmGoodsTransferDetail GTD  Inner join tblmmGoodsTransfer GT On GT.GTNID = GTD.GTNID   Inner Join tblDefCombinitions C On C.Combinition_id = GTD.ColorId  Inner Join tblDefSizes S On S.Size_id = GTD.SizeId  Where GT.GTNID in (Select GTNID from tblmmGoodsTransfer Where WorkOrderId = " + Conversions.ToString(WOID) + ") AND IsNull(GT.isBpair,0) = 0  Group by GTD.ProductItemId,GTD.ColorId,GTD.SizeId,C.Field_name,S.Field_Name,WorkOrderId ";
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

	public int GetSeqNo(int WOId, int DeptId)
	{
		try
		{
			string text = "select ISNULL(SequenceNo,0) from tblmmWOSeqDetail where WorkOrderId = " + Conversions.ToString(WOId) + " AND DeptId = " + Conversions.ToString(DeptId) + " ";
			return Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, text.ToString(), null)));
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

	public int GetMaxSeqNo(int WOId)
	{
		try
		{
			string text = "select ISNULL(MAX(SequenceNo),0) [MaxSeqNo] from tblmmWOSeqDetail where WorkOrderId = " + Conversions.ToString(WOId) + " ";
			return Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, text.ToString(), null)));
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

	public int GetDeptDispatchQty(int WOId, int DispatchDeptId)
	{
		try
		{
			string text = "Select ISNull(SUM(Qty),0) [Qty] From  ( Select Sum(W.WastageQty) [Qty] from tblmmGoodsWastage W Inner join tblmmGoodsTRansfer G On G.GTNID = W.GTNID  Where G.DispatchDeptId = " + Conversions.ToString(DispatchDeptId) + " And G.WorkOrderId = " + Conversions.ToString(WOId) + " Union all  Select Sum(W.QtyToTransfer) [Qty] from tblmmGoodsTRansferDetail W Inner join tblmmGoodsTRansfer G On G.GTNID = W.GTNID  Where(G.DispatchDeptId = " + Conversions.ToString(DispatchDeptId) + " And G.WorkOrderId = " + Conversions.ToString(WOId) + ") ) ab;";
			return Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, text.ToString(), null)));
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

	public bool UpdateWoMaterialQty(int WOID)
	{
		try
		{
			string commandText = " Delete from tblmmWOCost where workorderid = " + Conversions.ToString(WOID);
			int num = Convert.ToInt32(SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, commandText, null));
			string commandText2 = " INSERT INTO tblmmWOCost  SELECT     WorkOrderId, RawMaterialId, ColorID, DeptID, qtyused, UnitCost  FROM         (SELECT     tblmmMaterialIssueMaster.WorkOrderId, tblmmMaterialIssueDetail.RawMaterialId, tblmmMaterialIssueDetail.ColorID, tblmmMaterialIssueDetail.DeptID,  ISNULL(SUM(tblmmMaterialIssueDetail.IssueQty) -  (SELECT     ISNULL(SUM(tblmmMaterialReturnDetail.ReturnQty), 0) AS Expr1  FROM          tblmmMaterialReturnDetail INNER JOIN  tblmmReturnMaterial ON tblmmReturnMaterial.ReturnId = tblmmMaterialReturnDetail.ReturnId  WHERE      (tblmmMaterialReturnDetail.Deptid = tblmmMaterialIssueDetail.DeptID) AND   (tblmmMaterialReturnDetail.MaterialId = tblmmMaterialIssueDetail.RawMaterialId) AND   (tblmmMaterialReturnDetail.ColorId = tblmmMaterialIssueDetail.ColorID) AND (tblmmReturnMaterial.WorkOrderId = " + Conversions.ToString(WOID) + " )), 0) AS qtyused,   tblmmMaterialIssueDetail.UnitCost  FROM          tblmmMaterialIssueDetail INNER JOIN  tblmmMaterialIssueMaster ON tblmmMaterialIssueMaster.MaterialIssueId = tblmmMaterialIssueDetail.MaterialIssueId  WHERE      (tblmmMaterialIssueMaster.WorkOrderId = " + Conversions.ToString(WOID) + ")  GROUP BY tblmmMaterialIssueMaster.WorkOrderId, tblmmMaterialIssueDetail.RawMaterialId, tblmmMaterialIssueDetail.ColorID, tblmmMaterialIssueDetail.DeptID,   tblmmMaterialIssueDetail.UnitCost) AS q ";
			int num2 = Convert.ToInt32(SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, commandText2, null));
			if (num2 == 1)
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

	public int GetMaxGTNNo()
	{
		try
		{
			string text = "select Max(GTNNo+1) from tblmmGoodsTransfer";
			int num = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, text.ToString(), null))), 0, RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, text.ToString(), null))));
			if (num == 0)
			{
				return 1;
			}
			return num;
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

	public int GetGRNBatchNo(int InvoiceId, int ShopId)
	{
		try
		{
			string text = "select Batch_No from tblsupplierinvoice where invoice_id = " + Conversions.ToString(InvoiceId) + " and shop_id = " + Conversions.ToString(ShopId) + " ";
			return Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, text.ToString(), null)));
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

	public bool Add(GoodsTransferToDepartment objGTN, SupplierInvoice objSI)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objGTN.GTNStatus, "Dispatch", TextCompare: true) == 0)
			{
				if (isAutoRcvOn | objGTN.isLastDept)
				{
					objGTN.GTNStatus = "Receive";
				}
				Add(objGTN, objSI, sqlTransaction);
			}
			else
			{
				UpdateGTNStatus(objGTN, sqlTransaction);
			}
			updateGTNCompletionDate(objGTN.DispatchDeptId, objGTN.WorkOrderId, sqlTransaction, objGTN.TransferDate);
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

	public bool Deleted(GoodsTransferToDepartment objGTN, SupplierInvoice objSI, string Status)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Status, "Receive", TextCompare: true) == 0 && objGTN.GRNID == 0) ? true : false)
			{
				objGTN.GTNStatus = "Dispatch";
				UpdateGTNStatus(objGTN, sqlTransaction);
			}
			else
			{
				if (!objGTN.isLastDept || new GRNDAL().Deleted(objSI, sqlTransaction))
				{
				}
				string text = " Update tblmmGoodsTransfer set IsDispatch = 'False' where WorkOrderId = " + Conversions.ToString(objGTN.WorkOrderId) + "  AND  ReceiveDeptId = " + Conversions.ToString(objGTN.DispatchDeptId) + " ";
				string commandText = text;
				long RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
				text = "Delete from tblmmGoodsTransferDetail where GTNId = " + Conversions.ToString(objGTN.GTNId) + " ";
				string commandText2 = text;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected);
				objGTN.ActivityLog.SQLType = "DELETE";
				objGTN.ActivityLog.TableName = "tblmmGoodsTransferDetail";
				objGTN.ActivityLog.SQL = text;
				UtilityDAL.BuildSQLLog(objGTN.ActivityLog, sqlTransaction);
				text = "Delete from tblmmGoodsWastage where GTNId = " + Conversions.ToString(objGTN.GTNId) + " ";
				string commandText3 = text;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText3, null, ref RecrodAffected);
				objGTN.ActivityLog.SQLType = "DELETE";
				objGTN.ActivityLog.TableName = "tblmmGoodsWastage";
				objGTN.ActivityLog.SQL = text;
				UtilityDAL.BuildSQLLog(objGTN.ActivityLog, sqlTransaction);
				text = "Delete from tblmmGoodsTransfer where GTNId = " + Conversions.ToString(objGTN.GTNId) + " ";
				string commandText4 = text;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText4, null, ref RecrodAffected);
				objGTN.ActivityLog.SQLType = "DELETE";
				objGTN.ActivityLog.TableName = "tblmmGoodsTransfer";
				objGTN.ActivityLog.SQL = text;
				UtilityDAL.BuildSQLLog(objGTN.ActivityLog, sqlTransaction);
				objGTN.ActivityLog.FormAction = "Delete";
				objGTN.ActivityLog.RefType = "GTN Id";
				objGTN.ActivityLog.LogRef = Conversions.ToString(objGTN.GTNId);
				UtilityDAL.BuildActivityLog(objGTN.ActivityLog, sqlTransaction);
				UpdateWOStatus(objGTN.WorkOrderId, sqlTransaction);
			}
			updateGTNCompletionDate(objGTN.DispatchDeptId, objGTN.WorkOrderId, sqlTransaction, objGTN.TransferDate, "Delete");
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

	public bool Update(GoodsTransferToDepartment objGTN, SupplierInvoice objSI)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			if (isAutoRcvOn | objGTN.isLastDept)
			{
				objGTN.GTNStatus = "Receive";
			}
			Update(objGTN, objSI, sqlTransaction);
			updateGTNCompletionDate(objGTN.DispatchDeptId, objGTN.WorkOrderId, sqlTransaction, objGTN.TransferDate);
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
			string selectCommandText = "Select G.GTNID, G.GTNPrefix+''+Convert(nvarchar(50),G.GTNNo) [GTN No], G.RefNo [Reference No],G.WorkOrderId, WO.WONoPrefix+''+Convert(nvarchar(50), WO.WONo) [WO No],WO.RefNo [WO Ref No], Case When G.isBPair = 1 Then P1.Item_Name Else P.item_name End As [Product], tblDefCombinitions.field_name As Color,  tblmmGoodsTransferDetail.Quantity, G.TransferDate [Transfer Date], G.DispatchDeptId, D.DeptName [Dispatch Dept.], G.ReceiveDeptId, Case When G.ReceiveDeptId = 0 Then S.shop_name Else DR.DeptName End As [Receive Dept.], G.GTNStatus [GTN Status], G.IsDispatch,G.GRNId,G.WareHouseId,isBPair,G.Comments,  G.EnteredUserId, U.User_Name [Entered User], G.EnteredDate [Entered Date], G.EditedUserId, U1.User_Name [Edited User], G.EditedDate [Edited Date]  from tblmmGoodsTransfer G Inner Join tblmmWorkOrderMaster WO on G.WorkOrderId = WO.WorkOrderId  Inner Join tblmmDefDepartment D On D.DeptId = G.DispatchDeptId Inner Join  tblDefProducts P on P.Product_id = WO.ProductId LEFT OUTER JOIN   tblDefProducts AS P1 ON P1.product_id = WO.BPairProductId  LEFT OUTER JOIN tblmmDefDepartment DR On DR.DeptId = G.ReceiveDeptId  Inner Join tblSecurityUser U ON U.User_Id = G.EnteredUserId   Left Outer Join tblSecurityUser U1 ON U1.User_Id = G.EditedUserId  left outer join tblDefShops As S On S.shop_id = G.WarehouseId   inner join  (select  GTNId,Min(ColorId) As ColorId, sum(QtyToTransfer) as Quantity from  tblmmGoodsTransferDetail group by GTNId) tblmmGoodsTransferDetail  On tblmmGoodsTransferDetail.GTNId = G.GTNId   inner join tblDefCombinitions On tblDefCombinitions.combinition_id = tblmmGoodsTransferDetail.ColorId  " + strCondition + " Order By G.TransferDate Desc ";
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

	public DataTable GetWarehouse(string strCondition = "")
	{
		try
		{
			DataTable dataTable = new DataTable();
			DataTable objDataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetUserShopList.ToString()]).Copy();
			DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(objDataTable, "[IsReplecatedShop] = 0 and closing_date is null ");
			return filterDataFromDataTable.ToTable();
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

	public DataTable GetDispatchDetails(int GTNId, int DeptId)
	{
		try
		{
			string selectCommandText = "With GTN AS (  select GTD.ProductItemId, P.Item_Name [Product], GTD.ColorId, C.field_Name [Color],GTD.SizeId, S.field_Name [Size],GTD.ColorQty [Color Qty],  (Select ISNULL(SUM(QtyToTransfer),0) from tblmmGoodsTransferDetail D Inner Join tblmmGoodsTransfer G ON D.GTNId = G.GTNID  Where D.ColorId = GTD.COlorId AND D.SizeId =  GTD.SizeId AND G.WorkOrderId = GT.WorkOrderId AND G.DispatchDeptId = " + Conversions.ToString(DeptId) + " ) as   [Already Transfered] ,GTD.QtyToTransfer [Qty To Transfer],'' [Delete] from tblmmGoodsTransferDetail GTD  Inner Join tblDefCombinitions C on  C.Combinition_id = GTD.ColorId  Inner Join tblDefSizes S On S.Size_Id = GTD.SizeId  Inner Join tblmmGoodsTransfer GT On GT.GTNID = GTD.GTNID Inner JOin tblmmWorkOrderMaster WO ON GT.WorkOrderId = WO.WorkOrderId Inner JOin  tblDefProducts P on P.Product_id = WO.ProductId  Where GT.GTNId = " + Conversions.ToString(GTNId) + " ) Select ProductItemId, Product, ColorId, Color, SizeId, Size, [Color Qty], [Already Transfered] - [Qty To Transfer] AS [Already Transfered],[Qty To Transfer], [Delete] from GTN ";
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

	public DataTable GetWastageDetails(int GTNId, int DeptId)
	{
		try
		{
			string selectCommandText = "  With GW as ( Select GTD.ProductItemId, GTD.ColorId, C.Field_Name [Color], GTD.SizeId, S.Field_name [Size],  (Select isnull(SUM(WastageQty),0) from tblmmGoodsWastage W Inner Join tblmmGoodsTransfer G ON W.GTNID = G.GTNID  Where ColorId =   GTD.ColorId AND SizeId = GTD.SizeId AND G.WorkOrderId = GT.WorkOrderId AND G.DispatchDeptId = " + Conversions.ToString(DeptId) + ") [Already Wasted] ,  IsNull(GW.WastageQty,0) [Wastage Qty],  GW.WastageTypeId [Wastage Type], IsNUll(GW.WastageReason, '') [Reason] from  tblmmGoodsTransferDetail GTD  Left outer JOin tblmmGoodsWastage GW On GTD.GTNID = GW.GTNId  and GW.ColorID = GTD.colorID And  GW.SizeId = GTD.SizeId  Inner Join tblDefCombinitions C On C.Combinition_Id = GTD.ColorId  Inner Join tblDefSizes S On S.Size_id = GTD.SizeId  Inner Join tblmmGoodsTransfer GT on GT.GTNID = GTD.GTNID  WHere GT.GTNId = " + Conversions.ToString(GTNId) + "   ) Select ProductItemId, ColorId, Color, SizeId, Size, [Already Wasted] - [Wastage Qty] As [Already Wasted],[Wastage Qty], [Wastage Type], [Reason] from GW ";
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

	public string GetDeptCode(int DeptId)
	{
		try
		{
			string text = "Select isNull(DeptName, '') as DeptName from tblmmDefDepartment where deptId =" + Conversions.ToString(DeptId) + " ";
			return Conversions.ToString(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, text.ToString(), null));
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

	private bool UpdateWOStatus(int WoId, SqlTransaction trans)
	{
		try
		{
			string strSql = "Select * from tblmmGoodsTransfer where IsNull(isDispatch,0) <> 1 And ReceiveDeptId <> 0 AND WorkOrderID = " + Conversions.ToString(WoId) + " ";
			DataTable dataTable = new DataTable();
			dataTable = new DALReports().GetDataTable(strSql, trans);
			if (dataTable.Rows.Count <= 0)
			{
				if (UpdateWoMaterialQty(WoId))
				{
					strSql = "Update tblmmWorkOrderMaster set WOStatus = 'Closed', ActualCompletionDate = '" + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "' where WorkOrderId = " + Conversions.ToString(WoId) + " ";
					string commandText = strSql;
					long RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected);
				}
			}
			else
			{
				strSql = "Update tblmmWorkOrderMaster set WOStatus = 'In Process', ActualCompletionDate = Null where WorkOrderId = " + Conversions.ToString(WoId) + " ";
				string commandText2 = strSql;
				long RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText2, null, ref RecrodAffected);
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
	}

	private void updateGTNCompletionDate(int deptId, int workorderId, SqlTransaction trans, DateTime TransferDate, string calledFrom = "")
	{
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine(" select m.woqty - SUM(d.qtytotransfer) as DispatchedQty from tblmmGoodsTransfer G   ");
			stringBuilder.AppendLine(" inner join tblmmworkordermaster m on m.workorderid = g.workorderid inner join tblmmGoodsTransferdetail  D on g.gtnid = d.gtnid ");
			stringBuilder.AppendLine(" where g.dispatchDeptId = " + Conversions.ToString(deptId) + " and g.workorderid = " + Conversions.ToString(workorderId) + " and g.gtnstatus = 'Receive'  group by g.workorderid,m.woqty ");
			double num = Conversions.ToDouble(SQLHelper.ExecuteScaler(trans, CommandType.Text, stringBuilder.ToString(), null));
			stringBuilder = new StringBuilder();
			stringBuilder.AppendLine(" select SUM(WastageQty) as WQty from tblmmGoodsWastage ws inner join tblmmGoodsTransfer gd on ws.gtnid = gd.gtnid ");
			stringBuilder.AppendLine(" where gd.workorderid = " + Conversions.ToString(workorderId) + " group by gd.workorderid");
			double num2 = Conversions.ToDouble(SQLHelper.ExecuteScaler(trans, CommandType.Text, stringBuilder.ToString(), null));
			if ((num - num2 <= 0.0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(calledFrom, "Delete", TextCompare: true) != 0) ? true : false)
			{
				stringBuilder = new StringBuilder();
				stringBuilder.AppendLine(" select deptId from tblmmWOSeqDetail where workorderid = " + Conversions.ToString(workorderId) + " and sequenceNo in (select min(sequenceNo) from tblmmWOSeqDetail where workorderid = " + Conversions.ToString(workorderId) + ") ");
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(SQLHelper.ExecuteScaler(trans, CommandType.Text, stringBuilder.ToString(), null), deptId, TextCompare: true))
				{
					stringBuilder = new StringBuilder();
					stringBuilder.AppendLine(" update tblmmGoodsTransfer set CompletionDate = '" + Conversions.ToString(TransferDate) + "' where (dispatchDeptId = " + Conversions.ToString(deptId) + " or dispatchDeptId = 0) and workorderid = " + Conversions.ToString(workorderId) + " ");
				}
				else
				{
					stringBuilder = new StringBuilder();
					stringBuilder.AppendLine(" update tblmmGoodsTransfer set CompletionDate = '" + Conversions.ToString(TransferDate) + "' where dispatchDeptId = " + Conversions.ToString(deptId) + " and workorderid = " + Conversions.ToString(workorderId) + " ");
				}
				string commandText = stringBuilder.ToString();
				long RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected);
			}
			else
			{
				stringBuilder = new StringBuilder();
				stringBuilder.AppendLine(" select deptId from tblmmWOSeqDetail where workorderid = " + Conversions.ToString(workorderId) + " and sequenceNo in (select min(sequenceNo) from tblmmWOSeqDetail where workorderid = " + Conversions.ToString(workorderId) + ") ");
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(SQLHelper.ExecuteScaler(trans, CommandType.Text, stringBuilder.ToString(), null), deptId, TextCompare: true))
				{
					stringBuilder = new StringBuilder();
					stringBuilder.AppendLine(" update tblmmGoodsTransfer set CompletionDate = NULL where (dispatchDeptId = " + Conversions.ToString(deptId) + " or dispatchDeptId = 0) and workorderid = " + Conversions.ToString(workorderId) + " ");
				}
				else
				{
					stringBuilder = new StringBuilder();
					stringBuilder.AppendLine(" update tblmmGoodsTransfer set CompletionDate = NULL where dispatchDeptId = " + Conversions.ToString(deptId) + " and workorderid = " + Conversions.ToString(workorderId) + " ");
				}
				string commandText2 = stringBuilder.ToString();
				long RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText2, null, ref RecrodAffected);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}
}
