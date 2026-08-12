using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;

namespace DAL;
public class MaterialReturnDAL
{
	private string strSQL;

	private SqlDataAdapter objDA;

	public MaterialReturnDAL()
	{
		strSQL = string.Empty;
	}

	public bool Add(MaterialReturn objMaterialReturn, SupplierInvoice objSI)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			if (new GRNDAL().Add(objSI, sqlTransaction))
			{
				objMaterialReturn.GRNId = checked((int)Math.Round(GetGRNID(objMaterialReturn.ShopId, sqlTransaction)));
			}
			string commandText = "INSERT INTO tblmmreturnmaterial ( ReturnPrefix, ReturnNo, RefNo, WorkOrderId, ProductId, DeptUserID,ReturnDate,ShopId,GRNId,Comments, EnteredUserId, EnteredDate)  VALUES ( '" + objMaterialReturn.ReturnPrefix + "', N'" + Conversions.ToString(objMaterialReturn.ReturnNo) + "', N'" + objMaterialReturn.RefNo.Trim().Replace("'", "''") + "', N'" + Conversions.ToString(objMaterialReturn.WorkOrderId) + "', " + Conversions.ToString(objMaterialReturn.ProductId) + "," + Conversions.ToString(objMaterialReturn.DeptUserId) + ",'" + objMaterialReturn.ReturnDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "', " + Conversions.ToString(objSI.shop_id) + "," + Conversions.ToString(objSI.invoice_id) + ",N'" + objMaterialReturn.Comments.Trim().Replace("'", "''") + "',  " + Conversions.ToString(objMaterialReturn.EnteredUserId) + ", '" + objMaterialReturn.EnteredDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "')  Select Ident_Current('tblmmreturnmaterial')";
			objMaterialReturn.ReturnId = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null)));
			commandText = "INSERT INTO tblmmreturnmaterial ( ReturnPrefix, ReturnNo, RefNo, WorkOrderId, ProductId, DeptUserID,ReturnDate,ShopId,GRNId,Comments, EnteredUserId, EnteredDate)  VALUES ( '" + objMaterialReturn.ReturnPrefix + "', N'" + Conversions.ToString(objMaterialReturn.ReturnNo) + "', N'" + objMaterialReturn.RefNo.Trim().Replace("'", "''") + "', N'" + Conversions.ToString(objMaterialReturn.WorkOrderId) + "', " + Conversions.ToString(objMaterialReturn.ProductId) + "," + Conversions.ToString(objMaterialReturn.DeptUserId) + ",'" + Conversions.ToString(objMaterialReturn.ReturnDate) + "', " + Conversions.ToString(objSI.shop_id) + "," + Conversions.ToString(objSI.invoice_id) + ",N'" + objMaterialReturn.Comments.Trim().Replace("'", "''") + "',  " + Conversions.ToString(objMaterialReturn.EnteredUserId) + ", '" + Conversions.ToString(objMaterialReturn.EnteredDate) + "') ";
			objMaterialReturn.ActivityLog.SQLType = "INSERT";
			objMaterialReturn.ActivityLog.TableName = "tblmmreturnmaterial";
			objMaterialReturn.ActivityLog.SQL = commandText;
			objMaterialReturn.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objMaterialReturn.ActivityLog, sqlTransaction);
			AddMaterialDetail(objMaterialReturn, sqlTransaction);
			objMaterialReturn.ActivityLog.FormAction = "Save";
			objMaterialReturn.ActivityLog.LogRef = Conversions.ToString(objMaterialReturn.ReturnId);
			objMaterialReturn.ActivityLog.RefType = "Return ID";
			UtilityDAL.BuildActivityLog(objMaterialReturn.ActivityLog, sqlTransaction);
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

	private bool AddMaterialDetail(MaterialReturn objMaterialReturn, SqlTransaction trans)
	{
		try
		{
			foreach (MaterialReturnDetail returnDetail in objMaterialReturn.ReturnDetailList)
			{
				string commandText = "Insert into tblmmmaterialreturndetail (ReturnId,DeptId,MaterialId,Rate,ReturnQty, ColorId)  Values (N'" + Conversions.ToString(objMaterialReturn.ReturnId) + "', N'" + Conversions.ToString(returnDetail.DeptId) + "', N'" + Conversions.ToString(returnDetail.MaterialId) + "', N'" + Conversions.ToString(returnDetail.Rate) + "', N'" + Conversions.ToString(returnDetail.ReturnQty) + "', " + Conversions.ToString(returnDetail.ColorId) + ") Select Ident_Current('tblmmmaterialreturndetail')";
				returnDetail.ReturnDetailId = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(trans, CommandType.Text, commandText, null)));
				commandText = "Insert into tblmmmaterialreturndetail (ReturnId,MaterialId,Rate,ReturnQty, ColorId)  Values (N'" + Conversions.ToString(objMaterialReturn.ReturnId) + "', N'" + Conversions.ToString(returnDetail.MaterialId) + "', N'" + Conversions.ToString(returnDetail.Rate) + "', N'" + Conversions.ToString(returnDetail.ReturnQty) + "', " + Conversions.ToString(returnDetail.ColorId) + ")";
				returnDetail.ActivityLog.SQLType = "INSERT";
				returnDetail.ActivityLog.TableName = "tblmmmaterialreturndetail";
				returnDetail.ActivityLog.SQL = commandText;
				returnDetail.ActivityLog.ShopID = -1;
				UtilityDAL.BuildSQLLog(returnDetail.ActivityLog, trans);
				returnDetail.ActivityLog.FormAction = "Save";
				returnDetail.ActivityLog.LogRef = Conversions.ToString(returnDetail.ReturnId);
				returnDetail.ActivityLog.RefType = "Return detail Id";
				UtilityDAL.BuildActivityLog(returnDetail.ActivityLog, trans);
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

	public bool Update(MaterialReturn objMaterialReturn, SupplierInvoice objSI)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			if (new GRNDAL().Update(objSI))
			{
			}
			string text = "DELETE FROM tblmmmaterialreturndetail WHERE returnid = " + Conversions.ToString(objMaterialReturn.ReturnId);
			Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null)));
			objMaterialReturn.ActivityLog.SQLType = "Delete";
			objMaterialReturn.ActivityLog.TableName = "tblmmmaterialreturndetail";
			objMaterialReturn.ActivityLog.SQL = text;
			objMaterialReturn.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objMaterialReturn.ActivityLog, sqlTransaction);
			objMaterialReturn.ActivityLog.FormAction = "Delete";
			objMaterialReturn.ActivityLog.LogRef = Conversions.ToString(objMaterialReturn.ReturnId);
			objMaterialReturn.ActivityLog.RefType = "return detail Id";
			UtilityDAL.BuildActivityLog(objMaterialReturn.ActivityLog, sqlTransaction);
			if (AddMaterialDetail(objMaterialReturn, sqlTransaction))
			{
				string text2 = "UPDATE tblmmreturnmaterial SET  refNo = N'" + objMaterialReturn.RefNo.Trim().Replace("'", "''") + "',  workorderid = " + Conversions.ToString(objMaterialReturn.WorkOrderId) + ",  Productid = " + Conversions.ToString(objMaterialReturn.ProductId) + ",  DeptUserId = " + Conversions.ToString(objMaterialReturn.DeptUserId) + ",  ReturnDate =  '" + objMaterialReturn.ReturnDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "',  Comments = N'" + objMaterialReturn.Comments.Trim().Replace("'", "''") + "',   EditedUserId = " + Conversions.ToString(objMaterialReturn.EditedUserId) + ",  EditedDate= '" + objMaterialReturn.EditedDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "'  WHERE returnid = " + Conversions.ToString(objMaterialReturn.ReturnId);
				long RecrodAffected = 0L;
				Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text2, null, ref RecrodAffected));
				objMaterialReturn.ActivityLog.SQLType = "UPDATE";
				objMaterialReturn.ActivityLog.TableName = "tblmmreturnmaterial";
				objMaterialReturn.ActivityLog.SQL = text2;
				objMaterialReturn.ActivityLog.ShopID = -1;
				UtilityDAL.BuildSQLLog(objMaterialReturn.ActivityLog, sqlTransaction);
				objMaterialReturn.ActivityLog.FormAction = "Update";
				objMaterialReturn.ActivityLog.LogRef = Conversions.ToString(objMaterialReturn.ReturnId);
				objMaterialReturn.ActivityLog.RefType = "return Id";
				UtilityDAL.BuildActivityLog(objMaterialReturn.ActivityLog, sqlTransaction);
				sqlTransaction.Commit();
				return true;
			}
			sqlTransaction.Rollback();
			return false;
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

	public bool Delete(MaterialReturn objMaterialReturn, SupplierInvoice objSI, int Id = 0)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			if (new GRNDAL().Deleted(objSI, sqlTransaction))
			{
			}
			string text = "DELETE FROM tblmmmaterialreturndetail  WHERE returnid = " + Conversions.ToString(objMaterialReturn.ReturnId);
			Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null)));
			objMaterialReturn.ActivityLog.SQLType = "Delete";
			objMaterialReturn.ActivityLog.TableName = "tblmmmaterialreturndetail";
			objMaterialReturn.ActivityLog.SQL = text;
			objMaterialReturn.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objMaterialReturn.ActivityLog, sqlTransaction);
			objMaterialReturn.ActivityLog.FormAction = "Delete";
			objMaterialReturn.ActivityLog.LogRef = Conversions.ToString(objMaterialReturn.ReturnId);
			objMaterialReturn.ActivityLog.RefType = "Return Detail";
			UtilityDAL.BuildActivityLog(objMaterialReturn.ActivityLog, sqlTransaction);
			string text2 = "DELETE FROM tblmmreturnmaterial  WHERE returnid = " + Conversions.ToString(objMaterialReturn.ReturnId);
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text2, null, ref RecrodAffected));
			objMaterialReturn.ActivityLog.SQLType = "Delete";
			objMaterialReturn.ActivityLog.TableName = "tblmmreturnmaterial";
			objMaterialReturn.ActivityLog.SQL = text2;
			objMaterialReturn.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objMaterialReturn.ActivityLog, sqlTransaction);
			objMaterialReturn.ActivityLog.FormAction = "Delete";
			objMaterialReturn.ActivityLog.LogRef = Conversions.ToString(objMaterialReturn.ReturnId);
			objMaterialReturn.ActivityLog.RefType = "Return Id";
			UtilityDAL.BuildActivityLog(objMaterialReturn.ActivityLog, sqlTransaction);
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
			string selectCommandText = "select distinct a.ReturnId,a.ReturnPrefix+''+Convert(nvarchar(50),A.returnNo) As [Return No],a.RefNo,a.Workorderid,e.WONoPrefix+''+Convert(nvarchar(50),e.WONo) As [WO No],a.shopId,(select  shop_name from tbldefshops where shop_id=a.shopid) as [shop], a.grnid as [GRN ID],a.Productid,c.item_name as [Product Name],tblDefCombinitions.field_name As Color,a.DeptUserId,d.UserName,a.ReturnDate,a.Comments,SC.User_Name as [Entered User],a.EnteredDate,S.User_name as [Edited User],a.EditedDate  from tblmmreturnMaterial as a  inner join tbldefproducts as c on c.product_id=a.Productid  inner join tblmmdefDepartmentuser as d on a.deptuserid=d.deptuserid  inner join tblmmworkordermaster as e on e.workorderid=a.workorderid  inner join TblSecurityUser AS SC ON A.EnteredUserId = SC.User_id LEFT OUTER JOIN  TblSecurityUser AS S ON A.EditedUserId = S.User_id  inner join (select ReturnId,Min(ColorId) As ColorId from tblmmMaterialReturnDetail group by ReturnId) tblmmMaterialReturnDetail On tblmmMaterialReturnDetail.ReturnId = a.ReturnId  inner join tblDefCombinitions On tblDefCombinitions.combinition_id = tblmmMaterialReturnDetail.ColorId  order by A.ReturnId desc ";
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

	public DataTable GetAllDetail(int ReturnId)
	{
		try
		{
			int num = Getworkorderid(ReturnId);
			string selectCommandText = "SELECT  a.Deptid, dd.DeptName, a.MaterialId AS Product_Item_Id, c.item_name AS RawMaterialName,a.ColorID AS [ColorID], tblDefCombinitions.field_name AS Color, D.IssueQty AS IssuedQty,   a.ReturnQty, E.field_code as [UOM], a.Rate, a.ReturnQty * a.Rate AS TotalReturnCost, 'Delete' AS [Delete]   FROM   tblmmMaterialReturnDetail AS a INNER JOIN  tblProductItem AS b ON a.MaterialId = b.Product_Item_ID INNER JOIN   tblDefProducts AS c ON b.Product_ID = c.product_id INNER JOIN   tblmmDefDepartment AS dd ON a.Deptid = dd.DeptId INNER JOIN   tblmmReturnMaterial AS rm ON rm.ReturnId = a.ReturnId INNER JOIN   tblmmMaterialIssueMaster AS M ON M.WorkOrderId = rm.WorkOrderId INNER JOIN    tblmmMaterialIssueDetail AS D ON D.MaterialIssueId = M.MaterialIssueId    AND a.Deptid = D.DeptID  AND a.ColorId = D.ColorID and a.materialid=d.rawmaterialid  INNER Join tblDefCombinitions ON tblDefCombinitions.combinition_id = a.ColorId left outer join dbo.cboProductLifeType as E ON E.Product_Life_Type_ID = c.product_life_type  WHERE a.returnid='" + Conversions.ToString(ReturnId) + "'";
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

	public double GetItemReturnQty(int RId, int rawmaterialid)
	{
		try
		{
			strSQL = " select sum(ReturnQty) from tblmmMaterialReturnDetail where Materialid = " + Conversions.ToString(rawmaterialid) + "  and returnid = " + Conversions.ToString(RId);
			return Conversions.ToDouble(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null))), 0, RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null))));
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

	public int Getworkorderid(int ReturnId)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string commandText = "select workorderid from tblmmreturnmaterial where returnid= " + Conversions.ToString(ReturnId) + " ";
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

	public int GetDepartmentid(int userid)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string commandText = "select deptid,username from tblmmdefdepartmentuser where deptuserid= " + Conversions.ToString(userid) + " ";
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

	public double GetGRNID(int ShopID, SqlTransaction trans)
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

	public int Getmatrialrate(int materialid, int WOId)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string commandText = "select b.unitcost from tblmmmaterialissuemaster as a  inner join tblmmmaterialissuedetail as b on a.materialissueid=b.materialissueid  where b.rawmaterialid='" + Conversions.ToString(materialid) + "' and a.workorderid='" + Conversions.ToString(WOId) + "'";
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

	public DataTable GetWorkOrders(string strCondition = "")
	{
		try
		{
			string selectCommandText = "select workorderid, WONoPrefix+''+Convert(nvarchar(50),WONo) As [WO No] from tblmmworkordermaster  where WOStatus='In Process' or WOStatus='Closed' ";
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

	public DataTable GetWORawMaterials(int WOId)
	{
		try
		{
			string selectCommandText = "select distinct A.RawMaterialId,C.item_name +' (' +  C.product_code + '-' + tbldefsizes.field_code +'-' + tbldefcombinitions.field_code +')'  as [Raw Material Name]  from tblmmmaterialissuedetail as A   inner join tblproductitem as B on A.RawMaterialId=B.Product_item_id  inner join tbldefproducts as C on B.Product_id=C.product_id  inner join tblDefSizes ON B.Size_ID = tblDefSizes.size_id  INNER JOIN tblDefCombinitions ON B.Combinition_id = tblDefCombinitions.combinition_id  inner join tblmmmaterialissuemaster as MI on MI.materialIssueId=A.MaterialIssueId  where MI.workorderid='" + Conversions.ToString(WOId) + "' ";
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

	public DataTable GetRawMaterialDepartments(int RawMaterialId, int WOId)
	{
		try
		{
			string selectCommandText = "select distinct A.DeptId,B.DeptName as [Department Name] from tblmmmaterialissuedetail as A  inner join tblmmdefdepartment as B on A.DeptId=B.DeptId  inner join tblmmmaterialissuemaster as C on c.materialissueid=a.materialissueid   where rawmaterialid='" + Conversions.ToString(RawMaterialId) + "' and workorderid=" + Conversions.ToString(WOId) + "";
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

	public DataTable GetRawMaterialDepartmentColors(int RawMaterialId, int WOId, int Deptid)
	{
		try
		{
			string selectCommandText = "select distinct A.Colorid,B.field_name as [Color Name] from tblmmmaterialissuedetail as A  inner join tbldefcombinitions as B on A.Colorid=B.Combinition_Id    inner join tblmmmaterialissuemaster as C on c.materialissueid=a.materialissueid    where rawmaterialid='" + Conversions.ToString(RawMaterialId) + "' and workorderid=" + Conversions.ToString(WOId) + " and DeptID=" + Conversions.ToString(Deptid) + "";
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

	public DataTable GetDepartmentUsers(List<int> ListDeptId)
	{
		try
		{
			DataTable dataTable = new DataTable();
			foreach (int item in ListDeptId)
			{
				string selectCommandText = "select distinct Deptuserid,username as [User Name] from tblmmdefdepartmentuser  where deptid='" + Conversions.ToString(item) + "' ";
				SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
				sqlDataAdapter.Fill(dataTable);
			}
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

	public DataTable GetDepartments(string strCondition = "")
	{
		try
		{
			string selectCommandText = "select deptid,deptname from tblmmdefdepartment ";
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

	public DataTable GetWorkorderProduct(int woid)
	{
		try
		{
			string selectCommandText = "select A.Productid,B.item_Name from tblmmworkordermaster as a inner join tbldefproducts as b on A.productid=B.product_id  where(workorderid = '" + Conversions.ToString(woid) + "')";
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

	public int GetshopId(int WOId)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string commandText = "select shopId from tblmmmaterialissuemaster  where workorderid='" + Conversions.ToString(WOId) + "'";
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

	public DataTable GetProductDetails(int MaterailId)
	{
		try
		{
			string selectCommandText = "Select a.Product_Id,a.Pur_Con_Unit, a.Pur_con_Factor,a.Sale_Tax, a.Tax_At_Retail_Price, b.Avg_cost_Price [Cost] From tblDefProducts as a inner join tblproductitem as b on a.product_id = b.product_id  where Product_Item_Id = " + Conversions.ToString(MaterailId) + "";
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
			string text = "Select ISNULL(Avg_Cost_Price,0) [Product_Price] from tblproductitem Where Product_Item_Id = " + Conversions.ToString(ProductItemId) + " ";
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

	public double GetProductRetailPrice(int ProductItemId)
	{
		try
		{
			string text = "Select Top(1) ISNULL(product_Price,0) [Product_Retail_Price] from tblDefProductPrice Where product_item_id = " + Conversions.ToString(ProductItemId) + " And End_Date is null ";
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

	public double Getworate(int workorderid, int ProductItemId)
	{
		try
		{
			string text = "Select ISNULL(unitrate,0) [Product_Price]  from tblmmwomaterialcost where workorderid= " + Conversions.ToString(workorderid) + " and itemid = " + Conversions.ToString(ProductItemId) + "";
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

	public string GetLineItem(int Productid)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string commandText = "select field_name from tbldeflineitems where line_item_id=(  select line_item_id from tbldefproducts   where product_id='" + Conversions.ToString(Productid) + "') ";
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

	public int GetMaxMRNo()
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string commandText = "select Max(ReturnNo+1) from tblmmreturnmaterial ";
			int num = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null)));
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

	public bool MIexists(int WOId)
	{
		try
		{
			string selectCommandText = "select distinct Materialissueid from tblmmmaterialissuemaster where workorderid= " + Conversions.ToString(WOId) + "";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable();
			sqlDataAdapter.Fill(dataTable);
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
		finally
		{
		}
	}
}
