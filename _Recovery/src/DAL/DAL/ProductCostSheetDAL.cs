using System;
using System.Data;
using System.Data.SqlClient;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic.CompilerServices;
using Model;

namespace DAL;
public class ProductCostSheetDAL
{
	private DataTable MyCollection;

	private string strSQL;

	private string strSQLMaterials;

	private SqlDataAdapter objDA;

	public ProductCostSheetDAL()
	{
		strSQL = string.Empty;
		strSQLMaterials = string.Empty;
	}

	public DataTable GetProductColors(int ProductID)
	{
		try
		{
			strSQL = " select distinct tblproductitem.combinition_id as [Color ID],  tbldefcombinitions.field_name as [Color Name]  from tblproductitem  inner join tbldefcombinitions  on tbldefcombinitions.combinition_id = tblproductitem.combinition_id  where tblproductitem.product_id = " + Conversions.ToString(ProductID);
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

	public DataTable GetRawMaterialLienItem()
	{
		try
		{
			strSQL = "select field_name as [Line Item Name], line_item_id as [Line Item ID] from tbldeflineitems where israwmateriallineitem = 1";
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

	public bool Add(ProductCostSheet objCostSheet)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			strSQL = "insert into tblmmcostsheet (lineitemid, productid, colorid, createddate, createduserid, Comments)  values (" + Conversions.ToString(objCostSheet.LineItemID) + ", " + Conversions.ToString(objCostSheet.ProductID) + " , " + Conversions.ToString(objCostSheet.ColorID) + ", '" + objCostSheet.EnteredDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "', " + Conversions.ToString(objCostSheet.EnteredUserID) + ", '" + objCostSheet.Comments + "')  Select Ident_Current('tblmmcostsheet')";
			objCostSheet.CostSheetID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, strSQL, null)));
			int costSheetID = objCostSheet.CostSheetID;
			UpdateDetails(objCostSheet, sqlTransaction, objCostSheet.CostSheetID);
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

	public bool IsValidateForSave(int LineItemID, int ProductID, int ColorID)
	{
		try
		{
			strSQL = "Select * from tblmmcostSheet where lineitemid = " + Conversions.ToString(LineItemID) + " and productid = " + Conversions.ToString(ProductID) + " and colorid = " + Conversions.ToString(ColorID);
			MyCollection = new DataTable();
			objDA = new SqlDataAdapter(strSQL, SQLHelper.CON_STR);
			objDA.Fill(MyCollection);
			if (MyCollection.Rows.Count > 0)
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

	public bool isValidateForUpdate(int LineItemID, int ProductID, int ColorID, int CostSheetID)
	{
		try
		{
			strSQL = "Select * from tblmmcostSheet where lineitemid = " + Conversions.ToString(LineItemID) + " and productid = " + Conversions.ToString(ProductID) + " and colorid = " + Conversions.ToString(ColorID) + " and costsheetid <> " + Conversions.ToString(CostSheetID);
			MyCollection = new DataTable();
			objDA = new SqlDataAdapter(strSQL, SQLHelper.CON_STR);
			objDA.Fill(MyCollection);
			if (MyCollection.Rows.Count > 0)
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

	public bool IsValidateForDelete(int LineItemID, int ProductID, int ColorID, int CostSheetID)
	{
		try
		{
			strSQL = " select distinct tblmmworkordermaster.productid,  tblmmwoqtydetail.colorid  from tblmmworkordermaster  inner Join  tblmmwoqtydetail on tblmmworkordermaster.workorderid = tblmmwoqtydetail.workorderid  inner Join  tblmmcostsheet on tblmmworkordermaster.productid = tblmmcostsheet.productid  where tblmmwoqtydetail.colorid = " + Conversions.ToString(ColorID) + " And tblmmworkordermaster.productid = " + Conversions.ToString(ProductID) + " And  tblmmworkordermaster.lineitemid = " + Conversions.ToString(LineItemID);
			MyCollection = new DataTable();
			objDA = new SqlDataAdapter(strSQL, SQLHelper.CON_STR);
			objDA.Fill(MyCollection);
			if (MyCollection.Rows.Count > 0)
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

	public DataTable GetAll(int lineItemId)
	{
		try
		{
			strSQL = " select Convert(bit,0) as Export, costsheetid as [Cost Sheet ID], lineitem as [Line Item], productid as [Product ID], productname as [Product Name],  productcode as [Product Code], colorid as [Color ID], color as [Color], sum(unitcost) as [Total Cost], cuser as [Created User], convert(datetime ,  left(createddate , 11)) as [Created Date],   muser as [Modified User], convert(datetime ,  left(editeddate , 11)) as [Modified Date], Comments  from   (select Mc.costsheetId, li.field_name as lineitem, prd.product_id as productid, prd.item_name as productname,   prd.product_code as productcode, mcs.ColorId as Colorid, clr.field_name as color, A.user_name as cuser, B.user_name as muser,   sum(mc.unitcost * mc.quantity) as unitcost, mcs.createddate, mcs.editeddate, mcs.Comments  from tblmmmaterialcost mc   inner join tblmmcostsheet mcs on mcs.costsheetId=mc.costsheetId  inner join tblDefLineItems li ON li.line_item_id = mcs.lineitemid  inner join tblDefProducts prd ON prd.product_id = mcs.productid  inner join tblDefCombinitions clr ON clr.combinition_id = mcs.colorid  inner join TblSecurityUser AS A ON A.user_id = mcs.createduserid   left outer join TblSecurityUser AS B ON B.user_id = mcs.editeduserid  Group by Mc.costsheetId, li.field_name, prd.product_id, prd.item_name, prd.product_code, mcs.ColorId, clr.field_name,   A.user_name, B.user_name, mcs.createddate, mcs.editeddate,mcs.Comments  union  select opc.costsheetId, li.field_name as lineitem, prd.product_id as productid, prd.item_name as productname,   prd.product_code as productcode, mcs.ColorId as Colorid, clr.field_name as color, A.user_name as cuser, B.user_name as muser,   sum(opc.unitcost) as unitcost, mcs.createddate, mcs.editeddate, mcs.Comments   from tblmmoperationcost opc   inner join tblmmcostsheet mcs on mcs.costsheetId=opc.costsheetId  inner join tblDefLineItems li ON li.line_item_id = mcs.lineitemid  inner join tblDefProducts prd ON prd.product_id = mcs.productid  inner join tblDefCombinitions clr ON clr.combinition_id = mcs.colorid  inner join TblSecurityUser AS A ON A.user_id = mcs.createduserid   left outer join TblSecurityUser AS B ON B.user_id = mcs.editeduserid  Group by opc.costsheetId, li.field_name, prd.product_id, prd.item_name, prd.product_code, mcs.ColorId, clr.field_name,   A.user_name, B.user_name, mcs.createddate, mcs.editeddate, mcs.Comments)   as a  group by costsheetid, lineitem, productid, productname, productcode, colorid, color, cuser, muser, createddate, editeddate,Comments  ORDER BY [Cost Sheet ID] DESC ";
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

	public DataTable RetrieveRecord(int LineItemId, int ProductId, int ColorId, int CostSheetID)
	{
		try
		{
			strSQL = "SELECT     tblProductItem.product_item_id AS [Raw Material ID], tblDefProducts.item_name AS [Raw Material Name],  tbldefproducts.product_code + '-' + tbldefsizes.field_code +'-' + tbldefcombinitions.field_code as [Raw Material Code], tbldefsizes.field_name as [Size], tbldefcombinitions.field_name as [Color],  tblmmDefDepartment.Deptid AS [Department Name],   tblmmMaterialCost.Quantity, tblmmMaterialCost.UnitCost AS [Unit Cost], dbo.cboProductLifeType.field_code AS [UOM], tblmmMaterialCost.UnitCost * tblmmMaterialCost.Quantity AS [Total Cost],   tblmmMaterialCost.Remarks, '' AS [Delete]   FROM         tblProductItem INNER JOIN  tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN  tblmmMaterialCost INNER JOIN  tblmmCostSheet ON tblmmCostSheet.CostSheetId = tblmmMaterialCost.CostSheetId INNER JOIN  tblmmDefDepartment ON tblmmDefDepartment.DeptId = tblmmMaterialCost.DeptId ON tblProductItem.Product_Item_ID = tblmmMaterialCost.ItemId INNER JOIN  tblDefLineItems ON tblDefProducts.line_item_id = tblDefLineItems.line_item_id INNER JOIN  tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN  tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id left outer join dbo.cboProductLifeType ON dbo.cboProductLifeType.Product_Life_Type_ID = tblDefProducts.product_life_type  WHERE     (tblmmCostSheet.LineItemId = " + Conversions.ToString(LineItemId) + " ) AND (tblmmCostSheet.ProductId =  " + Conversions.ToString(ProductId) + " ) AND (tblmmCostSheet.ColorId =  " + Conversions.ToString(ColorId) + " ) and (tblmmCostSheet.costsheetid = " + Conversions.ToString(CostSheetID) + ")";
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

	public DataTable RetrieveOperationsRecord(int CostSheetID)
	{
		try
		{
			strSQL = "select tblmmDefDepartment.DeptId AS [Department ID], tblmmDefDepartment.Deptname AS [Department Name],  tblmmDefDepartmentJobs.DeptJobId AS [Dept. Job ID], tblmmDefDepartmentJobs.DeptJobname AS [Dept. Job Name] ,  tblmmoperationcost.unitcost as [Unit Cost], tblmmoperationcost.standardcost as [Standard Cost],  (tblmmoperationcost.unitcost-tblmmoperationcost.standardcost  ) as [Difference], tblmmoperationcost.remarks as [Remarks],  '' AS [Delete]  from tblmmoperationcost  inner join tblmmdefdepartment  on tblmmdefdepartment.deptid = tblmmoperationcost.deptid  inner join tblmmdefdepartmentjobs  on tblmmdefdepartmentjobs.deptjobid = tblmmoperationcost.deptjobid  WHERE tblmmoperationcost.costsheetid = " + Conversions.ToString(CostSheetID);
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

	public DataTable RefreshCost(int LineItemId, int ProductId, int ColorId, int CostSheetID)
	{
		try
		{
			strSQL = "SELECT     tblProductItem.Product_Item_ID AS [Raw Material ID], tblDefProducts.item_name AS [Raw Material Name],  tblDefProducts.Product_code + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code AS [Raw Material Code], tbldefsizes.field_name as [Size], tbldefcombinitions.field_name as [Color], tblmmDefDepartment.DeptId AS [Department Name], tblmmMaterialCost.Quantity, tblProductItem.Avg_Cost_Price AS [Unit Cost],dbo.cboProductLifeType.field_code AS [UOM],  tblProductItem.Avg_Cost_Price * tblmmMaterialCost.Quantity AS [Total Cost], tblmmMaterialCost.Remarks, '' AS [Delete]  FROM         tblProductItem INNER JOIN  tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN  tblmmMaterialCost INNER JOIN  tblmmCostSheet ON tblmmCostSheet.CostSheetId = tblmmMaterialCost.CostSheetId INNER JOIN  tblmmDefDepartment ON tblmmDefDepartment.DeptId = tblmmMaterialCost.DeptId ON tblProductItem.Product_Item_ID = tblmmMaterialCost.ItemId INNER JOIN  tblDefLineItems ON tblDefProducts.line_item_id = tblDefLineItems.line_item_id INNER JOIN  tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN  tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id left outer join dbo.cboProductLifeType ON dbo.cboProductLifeType.Product_Life_Type_ID = tblDefProducts.product_life_type  WHERE     (tblmmCostSheet.LineItemId = " + Conversions.ToString(LineItemId) + " ) AND (tblmmCostSheet.ProductId =  " + Conversions.ToString(ProductId) + " ) AND (tblmmCostSheet.ColorId =  " + Conversions.ToString(ColorId) + " ) and (tblmmCostSheet.costsheetid = " + Conversions.ToString(CostSheetID) + ")";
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

	public DataTable RefreshOperationCost(int CostSheetID)
	{
		try
		{
			strSQL = "select tblmmdefdepartment.deptid as [Department ID], tblmmdefdepartment.deptname as [Department Name], tblmmdefdepartmentjobs.deptjobid as [Dept. Job ID], tblmmdefdepartmentjobs.deptjobname as [Dept. Job Name],  tblmmdefdepartmentjobs.jobcost as [Unit Cost], tblmmdefdepartmentjobs.jobcost as [Standard Cost],  (tblmmdefdepartmentjobs.jobcost - tblmmdefdepartmentjobs.jobcost) as [Difference], tblmmoperationcost.remarks as [Remarks],  '' AS [Delete]  from tblmmoperationcost  inner join tblmmdefdepartment  on tblmmdefdepartment.deptid = tblmmoperationcost.deptid  inner join tblmmdefdepartmentjobs  on tblmmdefdepartmentjobs.deptjobid = tblmmoperationcost.deptjobid  WHERE tblmmoperationcost.costsheetid = " + Conversions.ToString(CostSheetID);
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

	public bool Update(ProductCostSheet objCostSheet, int CostSheetID)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			strSQL = " update tblmmcostsheet set  lineitemid = " + Conversions.ToString(objCostSheet.LineItemID) + ",  productid = " + Conversions.ToString(objCostSheet.ProductID) + ",  colorid = " + Conversions.ToString(objCostSheet.ColorID) + ",  editeddate =  getDate() ,  editeduserid = " + Conversions.ToString(objCostSheet.EditedUserID) + ",  Comments = '" + objCostSheet.Comments + "'  where costsheetid = " + Conversions.ToString(CostSheetID);
			string commandText = strSQL;
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
			UpdateDetails(objCostSheet, sqlTransaction, CostSheetID);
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

	public bool UpdateDetails(ProductCostSheet objCostSheet, SqlTransaction trans, int CostSheetID = 0)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		try
		{
			if (objCostSheet.ListOfMaterials.Count == 0)
			{
				string commandText = "Delete from tblmmmaterialcost where costsheetid = " + Conversions.ToString(CostSheetID);
				long RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected);
			}
			if (objCostSheet.ListOfMaterials.Count > 0)
			{
				string commandText2 = "Delete from tblmmmaterialcost where costsheetid = " + Conversions.ToString(CostSheetID);
				long RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText2, null, ref RecrodAffected);
				string empty = string.Empty;
				foreach (MaterialCost listOfMaterial in objCostSheet.ListOfMaterials)
				{
					empty = "insert into tblmmmaterialcost (costsheetid, itemid, deptid, unitcost, quantity, remarks) values(" + Conversions.ToString(CostSheetID) + ", " + Conversions.ToString(listOfMaterial.RawMaterialID) + ", " + Conversions.ToString(listOfMaterial.DepartmentID) + ",  " + Conversions.ToString(listOfMaterial.UnitCost) + ", " + Conversions.ToString(listOfMaterial.Qty) + ", '" + listOfMaterial.Remarks.Replace("'", "''") + "') ";
					string commandText3 = empty;
					RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText3, null, ref RecrodAffected);
				}
			}
			if (objCostSheet.ListOfOperations.Count == 0)
			{
				string commandText4 = "Delete from tblmmoperationcost where costsheetid = " + Conversions.ToString(CostSheetID);
				long RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText4, null, ref RecrodAffected);
			}
			if (objCostSheet.ListOfOperations.Count > 0)
			{
				string commandText5 = "Delete from tblmmoperationcost where costsheetid = " + Conversions.ToString(CostSheetID);
				long RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText5, null, ref RecrodAffected);
				foreach (OperationCost listOfOperation in objCostSheet.ListOfOperations)
				{
					string empty2 = string.Empty;
					empty2 = "insert into tblmmoperationcost (costsheetid, deptid, deptjobid, unitcost, standardcost, remarks) values(" + Conversions.ToString(CostSheetID) + ", " + Conversions.ToString(listOfOperation.DepartmentID) + ", " + Conversions.ToString(listOfOperation.DepartmentJobID) + ", " + Conversions.ToString(listOfOperation.UnitCost) + ", " + Conversions.ToString(listOfOperation.StandardCost) + ", '" + listOfOperation.Remarks.Replace("'", "''") + "') ";
					string commandText6 = empty2;
					RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText6, null, ref RecrodAffected);
				}
			}
			return true;
		}
		catch (SqlException ex)
		{
			ProjectData.SetProjectError(ex);
			SqlException ex2 = ex;
			trans.Rollback();
			throw ex2;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			trans.Rollback();
			throw ex4;
		}
		finally
		{
			sqlConnection.Close();
		}
	}

	public bool AddDetails(ProductCostSheet objCostSheet, SqlTransaction trans)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		try
		{
			if (objCostSheet.ListOfMaterials.Count > 0)
			{
				string empty = string.Empty;
				foreach (MaterialCost listOfMaterial in objCostSheet.ListOfMaterials)
				{
					empty = "insert into tblmmmaterialcost (itemid, deptid, unitcost, quantity, remarks) values(" + Conversions.ToString(listOfMaterial.RawMaterialID) + ", " + Conversions.ToString(listOfMaterial.DepartmentID) + ",  " + Conversions.ToString(listOfMaterial.UnitCost) + ", " + Conversions.ToString(listOfMaterial.Qty) + ", '" + listOfMaterial.Remarks + "') ";
					string commandText = empty;
					long RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected);
				}
			}
			if (objCostSheet.ListOfOperations.Count > 0)
			{
				string empty2 = string.Empty;
				foreach (OperationCost listOfOperation in objCostSheet.ListOfOperations)
				{
					empty2 = "insert into tblmmoperationcost (deptid, deptjobid, unitcost, standardcost, remarks) values( " + Conversions.ToString(listOfOperation.DepartmentID) + ", " + Conversions.ToString(listOfOperation.DepartmentJobID) + ", " + Conversions.ToString(listOfOperation.UnitCost) + ", " + Conversions.ToString(listOfOperation.StandardCost) + ", '" + listOfOperation.Remarks + "') ";
					string commandText2 = empty2;
					long RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText2, null, ref RecrodAffected);
				}
			}
			return true;
		}
		catch (SqlException ex)
		{
			ProjectData.SetProjectError(ex);
			SqlException ex2 = ex;
			trans.Rollback();
			throw ex2;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			trans.Rollback();
			throw ex4;
		}
		finally
		{
			sqlConnection.Close();
		}
	}

	public DataTable GetJobTemplates(int LineItemID)
	{
		try
		{
			strSQL = "select tempname as [Template Name], jobtempid as [Template ID] from tblmmDefJobTemplate  where lineitemid = " + Conversions.ToString(LineItemID);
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

	public DataTable GetDepartmentJobs(int DeptID)
	{
		try
		{
			strSQL = "select deptjobid as [Dept. Job ID], deptjobname as [Dept. Job Name]  from tblmmDefDepartmentJobs where deptid = " + Conversions.ToString(DeptID);
			objDA = new SqlDataAdapter(strSQL, SQLHelper.CON_STR);
			MyCollection = new DataTable();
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

	public DataTable GetDeptJobs(int DeptID)
	{
		try
		{
			strSQL = "select deptjobid as [Job ID], deptjobname as [Job Name]  from tblmmDefDepartmentJobs where deptid = " + Conversions.ToString(DeptID);
			objDA = new SqlDataAdapter(strSQL, SQLHelper.CON_STR);
			MyCollection = new DataTable();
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

	public DataRow GetData(int DeptID, int JobID)
	{
		try
		{
			strSQL = " SELECT  tblmmDefDepartment.DeptId as [Department ID],  tblmmDefDepartment.DeptName as [Department Name],   tblmmDefDepartmentJobs.deptjobid as [Dept. Job ID],  tblmmDefDepartmentJobs.DeptJobName as [Dept. Job Name],   isnull(tblmmDefDepartmentJobs.JobCost, 0) as [Unit Cost],   isnull(tblmmDefDepartmentJobs.JobCost, 0) as [Standard Cost],   (isnull(tblmmDefDepartmentJobs.JobCost, 0)) - (isnull(tblmmDefDepartmentJobs.JobCost, 0)) as [Difference],  '' as [Remarks],  '' as [Delete]  FROM tblmmDefDepartmentJobs  INNER JOIN tblmmDefDepartment   ON tblmmDefDepartmentJobs.DeptId = tblmmDefDepartment.DeptId  where tblmmDefDepartment.DeptId = " + Conversions.ToString(DeptID) + " and tblmmDefDepartmentJobs.deptjobid = " + Conversions.ToString(JobID);
			objDA = new SqlDataAdapter(strSQL, SQLHelper.CON_STR);
			MyCollection = new DataTable();
			objDA.Fill(MyCollection);
			return MyCollection.Rows[0];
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

	public DataTable GetAllJobs()
	{
		try
		{
			strSQL = "select deptjobid as [Dept. Job ID], deptjobname as [Dept. Job Name]  from tblmmDefDepartmentJobs";
			objDA = new SqlDataAdapter(strSQL, SQLHelper.CON_STR);
			MyCollection = new DataTable();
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

	public int GetJobCost(int JobId)
	{
		try
		{
			strSQL = "select JobCost  from tblmmdefdepartmentjobs where deptjobid = " + Conversions.ToString(JobId);
			return Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, strSQL, null)));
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

	public bool Delete(int CostSheetID)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string empty = string.Empty;
			empty = " Delete from tblmmmaterialcost  where costsheetid = " + Conversions.ToString(CostSheetID);
			string commandText = empty;
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
			string empty2 = string.Empty;
			empty2 = " Delete from tblmmoperationcost  where costsheetid = " + Conversions.ToString(CostSheetID);
			string commandText2 = empty2;
			RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected);
			strSQL = " Delete from tblmmcostsheet  where costsheetid = " + Conversions.ToString(CostSheetID);
			string commandText3 = strSQL;
			RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText3, null, ref RecrodAffected);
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

	public DataTable GetTemplateDetails(int TemplateID)
	{
		try
		{
			strSQL = " SELECT tblmmDefDepartment.deptid as [Department ID], tblmmDefDepartment.deptname as [Department Name], tblmmDefDepartmentJobs.DeptJobid as [Dept. Job ID], tblmmDefDepartmentJobs.DeptJobname as [Dept. Job Name], (isnull(tblmmDefJobTemplateDetail.JobCost, 0)) as [Unit Cost], (isnull(tblmmDefJobTemplateDetail.JobCost, 0)) as [Standard Cost],  (isnull(tblmmDefJobTemplateDetail.JobCost, 0)) - (isnull(tblmmDefJobTemplateDetail.JobCost, 0)) as [Difference], '' as [Remarks], '' as [Delete]  FROM         tblmmDefJobTemplateDetail INNER JOIN  tblmmDefDepartmentJobs ON tblmmDefJobTemplateDetail.JobId = tblmmDefDepartmentJobs.DeptJobId INNER JOIN  tblmmDefDepartment ON tblmmDefJobTemplateDetail.DeptId = tblmmDefDepartment.DeptId AND tblmmDefDepartmentJobs.DeptId = tblmmDefDepartment.DeptId   where jobtempid = " + Conversions.ToString(TemplateID);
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

	public int[] DatatableToArray(DataTable dtMaterial, int ColumnNumber)
	{
		checked
		{
			try
			{
				int count = dtMaterial.Rows.Count;
				int[] array = new int[count - 1 + 1];
				int num = count - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					array[num2] = Conversions.ToInteger(dtMaterial.Rows[num2][ColumnNumber]);
					num2++;
				}
				return array;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
		}
	}

	public DataTable GetPrices(int[] RawMaterialIDs)
	{
		try
		{
			int num = RawMaterialIDs.Length;
			int i = 0;
			DataTable dataTable = new DataTable();
			dataTable.Columns.Add("Unit Cost", typeof(double));
			for (; i < num; i = checked(i + 1))
			{
				strSQL = "select product_price from tbldefproductprice where product_item_id = " + Conversions.ToString(RawMaterialIDs[i]);
				double num2 = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, strSQL, null)));
				DataRow dataRow = dataTable.NewRow();
				dataRow["Unit Cost"] = num2;
				dataTable.Rows.Add(dataRow);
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
			objDA = null;
		}
	}

	public void CopyColumns(DataTable source, DataTable dest, string colname)
	{
		foreach (DataRow row in source.Rows)
		{
			DataRow dataRow2 = dest.NewRow();
			dataRow2[colname] = RuntimeHelpers.GetObjectValue(row[colname]);
			dest.Rows.Add(dataRow2);
		}
	}
}
