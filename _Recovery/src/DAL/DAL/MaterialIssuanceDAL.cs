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
public class MaterialIssuanceDAL
{
	private DataTable MyCollection;

	private string strSQL;

	private string strSQLMaterials;

	private SqlDataAdapter objDA;

	private int intValueRound;

	private int intQtyRound;

	public MaterialIssuanceDAL()
	{
		strSQL = string.Empty;
		strSQLMaterials = string.Empty;
		intValueRound = Conversions.ToInteger(new ProductionConfigurationDAL().GetProductionConfigurationValue("DecimalPointsInValue"));
		intQtyRound = Conversions.ToInteger(new ProductionConfigurationDAL().GetProductionConfigurationValue("DecimalPointsInQty"));
	}

	public DataTable GetWorkOrders()
	{
		try
		{
			strSQL = "select tblmmworkordermaster.workorderid as [Work Order ID],  tblmmworkordermaster.wonoprefix+''+Convert(nvarchar(50),tblmmworkordermaster.WONo)+' '+ tblmmworkordermaster.RefNo  as [Work Order Name]  from tblmmworkordermaster  where wostatus in ('In Process', 'Ok To Go')";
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

	public string GetWorkOrderName(int WOID)
	{
		try
		{
			strSQL = "select  tblmmworkordermaster.wonoprefix+''+Convert(nvarchar(50),tblmmworkordermaster.WONo) as [Work Order Name]  from tblmmworkordermaster where tblmmworkordermaster.workorderid=" + Conversions.ToString(WOID);
			MyCollection = new DataTable();
			return Conversions.ToString(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null));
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

	public int GetWorkOrderID(string WONo)
	{
		try
		{
			strSQL = "select workorderid from tblmmworkordermaster where tblmmworkordermaster.wonoprefix+''+Convert(nvarchar(50),tblmmworkordermaster.WONo) = '" + WONo + "'";
			return Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null))), 0, RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null))));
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

	public DataTable GetWareHouses()
	{
		try
		{
			DataTable objDataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetUserShopList.ToString()]).Copy();
			DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(objDataTable, "[IsReplecatedShop] = 0 and closing_date is null ");
			MyCollection = new DataTable();
			MyCollection = filterDataFromDataTable.ToTable();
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

	public DataRow GetWorkOrderProduct(int WOID)
	{
		try
		{
			strSQL = " select tbldefproducts.item_name as [Product Name], tbldefproducts.product_id as [Product ID], woqty as [Work Order Qty]  from tblmmworkordermaster  inner Join  tbldefproducts on tbldefproducts.product_id = tblmmworkordermaster.productid  where workorderid = " + Conversions.ToString(WOID);
			MyCollection = new DataTable();
			objDA = new SqlDataAdapter(strSQL, SQLHelper.CON_STR);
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

	public DataTable GetWorkOrderColors(int WOID)
	{
		try
		{
			strSQL = " SELECT distinct tblDefCombinitions.field_name AS [Work Order Colors], tbldefcombinitions.combinition_id as [Color ID]  from tblmmWOQtyDetail  inner Join  tblDefCombinitions ON tblDefCombinitions.combinition_id = tblmmWOQtyDetail.ColorId  where workorderid = " + Conversions.ToString(WOID);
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

	public DataTable GetWorkOrderDepartments(int WOID)
	{
		try
		{
			strSQL = " SELECT tblmmDefDepartment.DeptName as [Work Order Departments], tblmmDefDepartment.deptid as [Department ID]  from tblmmwoseqdetail  inner Join  tblmmDefDepartment ON tblmmWOSeqDetail.DeptId = tblmmDefDepartment.DeptId  where workorderid = " + Conversions.ToString(WOID);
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

	public DataTable GetDepartmentUsers(int WOID)
	{
		try
		{
			strSQL = " SELECT tblDefCombinitions.field_name AS [Work Order Colors], tbldefcombinitions.combinition_id as [Color ID]  from tblmmWOQtyDetail  inner Join  tblDefCombinitions ON tblDefCombinitions.combinition_id = tblmmWOQtyDetail.ColorId  where workorderid = " + Conversions.ToString(WOID);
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

	public DataTable GetRawMaterialData(int WOID, string Colors, string deptIds, int shopId)
	{
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("SELECT MC.ColorId AS [Color ID],tblDefCombinitions.field_name AS Color, MC.DeptId AS [Department ID], tblmmDefDepartment.DeptName AS [Department Name],");
			stringBuilder.AppendLine(" MC.ItemId AS [Raw Material ID],tblDefProducts.item_name AS [Raw Material Name],tblDefProducts.Product_code + '-' + tblDefSizes.field_code + '-' + C.field_code AS [Raw Material Code],  ");
			stringBuilder.AppendLine(" ISNULL(MC.UnitQty, 0) AS [Unit Qty], dbo.cboProductLifeType.field_code as [UOM], ");
			stringBuilder.AppendLine(" ISNULL(MC.UnitQty, 0) * ISNULL ");
			stringBuilder.AppendLine(" ((SELECT     SUM(Quantity) AS Quantity ");
			stringBuilder.AppendLine(" FROM tblmmWOQtyDetail ");
			stringBuilder.AppendLine(" WHERE     (ColorId IN (MC.ColorId)) AND (WorkOrderId = " + Conversions.ToString(WOID) + ")), 0) AS [WO Qty],  ");
			stringBuilder.AppendLine(" ISNULL(tblmmDefDepartment.MIVariance, 0) AS [Extra %], ");
			stringBuilder.AppendLine(" round(ISNULL(tblmmDefDepartment.MIVariance, 0) * (ISNULL(MC.UnitQty, 0) * ISNULL ");
			stringBuilder.AppendLine(" ((SELECT     SUM(Quantity) AS Quantity ");
			stringBuilder.AppendLine(" FROM tblmmWOQtyDetail ");
			stringBuilder.AppendLine(" WHERE     (ColorId IN (MC.ColorId)) AND (WorkOrderId = " + Conversions.ToString(WOID) + ")), 0)) / 100, " + Conversions.ToString(intQtyRound) + ") AS [Extra Qty],  ");
			stringBuilder.AppendLine(" round(ISNULL(tblmmDefDepartment.MIVariance, 0) * (ISNULL(MC.UnitQty,  ");
			stringBuilder.AppendLine(" 0) * ISNULL ");
			stringBuilder.AppendLine(" ((SELECT     SUM(Quantity) AS Quantity ");
			stringBuilder.AppendLine(" FROM tblmmWOQtyDetail ");
			stringBuilder.AppendLine(" WHERE     (ColorId IN (MC.ColorId)) AND (WorkOrderId = " + Conversions.ToString(WOID) + ")), 0)) / 100, " + Conversions.ToString(intQtyRound) + ") + ISNULL(MC.UnitQty, 0) * ISNULL ");
			stringBuilder.AppendLine(" ((SELECT     SUM(Quantity) AS Quantity ");
			stringBuilder.AppendLine(" FROM tblmmWOQtyDetail ");
			stringBuilder.AppendLine(" WHERE     (ColorId IN (MC.ColorId)) AND (WorkOrderId = " + Conversions.ToString(WOID) + ")), 0) AS [Total Qty],  ");
			stringBuilder.AppendLine(" (SELECT     ISNULL(SUM(D.IssueQty), 0) AS Expr1 ");
			stringBuilder.AppendLine(" FROM         tblmmMaterialIssueDetail AS D INNER JOIN ");
			stringBuilder.AppendLine(" tblmmMaterialIssueMaster AS M ON M.MaterialIssueId = D.MaterialIssueId ");
			stringBuilder.AppendLine(" WHERE     (M.WorkOrderId = MC.WorkOrderId) AND (D.RawMaterialId = MC.ItemId) and (D.colorid = MC.colorid) and (D.deptid = MC.deptid)) AS [Already Issued Qty],isnull(PI.Quantity,0.0) as [Stock],  ");
			stringBuilder.AppendLine(" round(ISNULL(tblmmDefDepartment.MIVariance, 0)  ");
			stringBuilder.AppendLine(" * (ISNULL(MC.UnitQty, 0) * ISNULL ");
			stringBuilder.AppendLine(" ((SELECT     SUM(Quantity) AS Quantity ");
			stringBuilder.AppendLine(" FROM tblmmWOQtyDetail ");
			stringBuilder.AppendLine(" WHERE     (ColorId IN (MC.ColorId)) AND (WorkOrderId = " + Conversions.ToString(WOID) + ")), 0)) / 100, " + Conversions.ToString(intQtyRound) + ") + ISNULL(MC.UnitQty, 0) * ISNULL ");
			stringBuilder.AppendLine(" ((SELECT     SUM(Quantity) AS Quantity ");
			stringBuilder.AppendLine(" FROM tblmmWOQtyDetail ");
			stringBuilder.AppendLine(" WHERE     (ColorId IN (MC.ColorId)) AND (WorkOrderId = " + Conversions.ToString(WOID) + ")), 0) - ");
			stringBuilder.AppendLine(" (SELECT     ISNULL(SUM(D.IssueQty), 0) AS Expr1 ");
			stringBuilder.AppendLine(" FROM          tblmmMaterialIssueDetail AS D INNER JOIN ");
			stringBuilder.AppendLine(" tblmmMaterialIssueMaster AS M ON M.MaterialIssueId = D.MaterialIssueId ");
			stringBuilder.AppendLine(" WHERE      (M.WorkOrderId = MC.WorkOrderId) AND (D.RawMaterialId = MC.ItemId) and (D.colorid = MC.colorid) and (D.deptid = MC.deptid)) AS [Issue Qty],  ");
			stringBuilder.AppendLine(" round(ISNULL(MC.UnitRate, 0) , " + Conversions.ToString(intValueRound) + ") AS [Unit Cost],  ");
			stringBuilder.AppendLine(" (round(ISNULL(tblmmDefDepartment.MIVariance, 0)  ");
			stringBuilder.AppendLine(" * (ISNULL(MC.UnitQty, 0) * ISNULL ");
			stringBuilder.AppendLine(" ((SELECT     SUM(Quantity) AS Quantity ");
			stringBuilder.AppendLine(" FROM tblmmWOQtyDetail ");
			stringBuilder.AppendLine(" WHERE     (ColorId IN (MC.ColorId)) AND (WorkOrderId = " + Conversions.ToString(WOID) + ")), 0)) / 100, " + Conversions.ToString(intQtyRound) + ") + ISNULL(MC.UnitQty, 0) * ISNULL ");
			stringBuilder.AppendLine(" ((SELECT     SUM(Quantity) AS Quantity ");
			stringBuilder.AppendLine(" FROM tblmmWOQtyDetail ");
			stringBuilder.AppendLine(" WHERE     (ColorId IN (MC.ColorId)) AND (WorkOrderId = " + Conversions.ToString(WOID) + ")), 0) - ");
			stringBuilder.AppendLine(" (SELECT     ISNULL(SUM(D.IssueQty), 0) AS Expr1 ");
			stringBuilder.AppendLine(" FROM          tblmmMaterialIssueDetail AS D INNER JOIN ");
			stringBuilder.AppendLine(" tblmmMaterialIssueMaster AS M ON M.MaterialIssueId = D.MaterialIssueId ");
			stringBuilder.AppendLine(" WHERE      (M.WorkOrderId = MC.WorkOrderId) AND (D.RawMaterialId = MC.ItemId) and (D.colorid = MC.colorid) and (D.deptid = MC.deptid))) *  ");
			stringBuilder.AppendLine(" round(ISNULL(MC.UnitRate, 0) , " + Conversions.ToString(intValueRound) + ") AS [Total Cost],  ");
			stringBuilder.AppendLine(" '' AS [Delete], tbldefSizes.field_code as [Size] ");
			stringBuilder.AppendLine(" FROM         tblmmWOMaterialCost AS MC  ");
			stringBuilder.AppendLine(" INNER JOIN tblmmDefDepartment ON MC.DeptId = tblmmDefDepartment.DeptId  ");
			stringBuilder.AppendLine(" INNER JOIN tblDefCombinitions ON MC.ColorId = tblDefCombinitions.combinition_id  ");
			stringBuilder.AppendLine(" INNER JOIN tblProductItem ON MC.ItemId = tblProductItem.Product_Item_ID  ");
			stringBuilder.AppendLine(" LEFT OUTER JOIN tblshopProductInventory PI on PI.Product_Item_Id = tblProductItem.Product_Item_ID and PI.Shop_id = " + Conversions.ToString(shopId) + " ");
			stringBuilder.AppendLine(" INNER JOIN tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id  ");
			stringBuilder.AppendLine(" INNER JOIN tblDefCombinitions AS C ON tblProductItem.Combinition_id = C.combinition_id  ");
			stringBuilder.AppendLine(" INNER JOIN tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id  ");
			stringBuilder.AppendLine(" INNER JOIN tblmmWorkOrderMaster ON MC.WorkOrderId = tblmmWorkOrderMaster.WorkOrderId ");
			stringBuilder.AppendLine(" left outer join dbo.cboProductLifeType ON dbo.cboProductLifeType.Product_Life_Type_ID = tblDefProducts.product_life_type ");
			stringBuilder.AppendLine(" WHERE     (MC.WorkOrderId = " + Conversions.ToString(WOID) + ") AND (MC.ColorId IN (" + Colors + ")) and (MC.DeptID in (" + deptIds + ")) ");
			MyCollection = new DataTable();
			objDA = new SqlDataAdapter(stringBuilder.ToString(), SQLHelper.CON_STR);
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

	public int GetMaxMINo()
	{
		try
		{
			strSQL = "select Max(issueno+1) from tblmmmaterialissuemaster";
			int num = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null))), 0, RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null))));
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
			objDA = null;
		}
	}

	public bool Add(MaterialIssuance objMI, SuppPurchaseReturn objPR, GoodsTransferToDepartment objGTN)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			if (IsFirstMI(objMI.WorkOrderID))
			{
				UpdateWOStatus(objMI.WorkOrderID, objMI.IssueDate);
			}
			new PurchaseReturnDAL().Add(objPR, sqlTransaction);
			strSQL = " insert into tblmmmaterialissuemaster (MIPrefix, Issueno, RefNo, WorkOrderID, DeptUserID, IssueDate, Comments, ShopID, BatchNo, EnteredUserID, EnteredDate )  values ('" + objMI.MIPrefix.Replace("'", "''") + "', " + Conversions.ToString(objMI.MaterialIssueID) + " , '" + objMI.RefNo.Replace("'", "''") + "', " + Conversions.ToString(objMI.WorkOrderID) + ", " + Conversions.ToString(objMI.DeptUserID) + ", '" + objMI.IssueDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "', '" + objMI.Comments.Replace("'", "''") + "', '" + Conversions.ToString(objPR.shop_id) + "' , '" + Conversions.ToString(objPR.return_batchno) + "'  , " + Conversions.ToString(objMI.EnteredUserID) + ", '" + objMI.EnteredDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "') Select Ident_Current('tblmmmaterialissuemaster')";
			objMI.MaterialIssueID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, strSQL, null)));
			UpdateDetails(objMI, sqlTransaction, objMI.MaterialIssueID);
			if (IsFirstGTN(objMI.WorkOrderID))
			{
				new GoodsTransferToDepartmentDAL().Add(objGTN, null, sqlTransaction);
			}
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

	public bool UpdateDetails(MaterialIssuance objMI, SqlTransaction trans, int MIID = 0)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		try
		{
			if (objMI.ListOfMIDetail.Count > 0)
			{
				string commandText = "Delete from tblmmmaterialissuedetail where materialissueid = " + Conversions.ToString(MIID);
				long RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected);
				string empty = string.Empty;
				string empty2 = string.Empty;
				foreach (MaterialIssuanceDetail item in objMI.ListOfMIDetail)
				{
					empty = "insert into tblmmmaterialissuedetail (materialissueid, rawmaterialid, colorid, deptid, extrapercentage, unitqty, unitcost, issueqty) values(" + Conversions.ToString(MIID) + ", " + Conversions.ToString(item.RawMaterialID) + ", " + Conversions.ToString(item.ColorID) + ", " + Conversions.ToString(item.DepartmentID) + ",  " + Conversions.ToString(item.ExtraPercentage) + ", " + Conversions.ToString(item.UnitQty) + ", " + Conversions.ToString(item.UnitCost) + ", " + Conversions.ToString(item.IssueQty) + ") ";
					string commandText2 = empty;
					RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText2, null, ref RecrodAffected);
					empty2 = " if not exists (select materialcostid from tblmmwomaterialcost where itemid = " + Conversions.ToString(item.RawMaterialID) + " and colorid = " + Conversions.ToString(item.ColorID) + " and  workorderid = " + Conversions.ToString(objMI.WorkOrderID) + " and deptid = " + Conversions.ToString(item.DepartmentID) + ")  begin  insert into tblmmwomaterialcost (workorderid, colorid, deptid, itemid, unitrate, unitqty, remarks)  values(" + Conversions.ToString(objMI.WorkOrderID) + ", " + Conversions.ToString(item.ColorID) + ", " + Conversions.ToString(item.DepartmentID) + ", " + Conversions.ToString(item.RawMaterialID) + ",  " + Conversions.ToString(item.UnitCost) + ", " + Conversions.ToString(item.UnitQty) + ", 'Added after Planning' ) End ";
					string commandText3 = empty2;
					RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText3, null, ref RecrodAffected);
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

	public DataTable GetAll()
	{
		try
		{
			strSQL = " select tblmmMaterialIssueMaster.ShopID as [Shop ID], tblmmMaterialIssueMaster.BatchNo as [Batch No],  tblmmmaterialissuemaster.materialissueid as [Issue ID],  tblmmmaterialissuemaster.miprefix +Convert(nvarchar(50),tblmmmaterialissuemaster.issueno) as [Issue No],  tblmmmaterialissuemaster.refno as [Reference No],  tblmmmaterialissuemaster.workorderid as [Work Order ID],  tblmmworkordermaster.WONoPrefix + Convert(nvarchar(50),tblmmworkordermaster.WONo) As [Work Order No],  tblmmworkordermaster.RefNo As [WO Ref No],  tblDefShops.shop_name as [Warehouse],  tblmmworkordermaster.woqty as [Work Order Qty],  tblmmworkordermaster.productid as [Product ID],  tbldefproducts.item_name as [Work Order Product],tblDefCombinitions.field_name As Color,  tblmmmaterialissuemaster.deptuserid as [User ID],  isnull(tblmmdefdepartmentuser.username, '') as [Issued User],  tblmmmaterialissuemaster.issuedate as [Issue Date],  tblmmmaterialissuemaster.comments as [Comments],  isnull(A.user_name, '') as [Entered User],  isnull(tblmmmaterialissuemaster.entereddate, '') as [Entered Date],  isnull(B.user_name, '') as [Modified User],  tblmmmaterialissuemaster.editeddate as [Modified Date]  from tblmmmaterialissuemaster  inner Join  tblmmworkordermaster on tblmmworkordermaster.workorderid = tblmmmaterialissuemaster.workorderid  inner Join  tbldefproducts on tbldefproducts.product_id = tblmmworkordermaster.productid  left outer join tblmmdefdepartmentuser on tblmmdefdepartmentuser.deptuserid = tblmmmaterialissuemaster.deptuserid  inner Join  tblsecurityuser A on A.user_id = tblmmmaterialissuemaster.entereduserid  inner Join  tblDefShops ON tblmmMaterialIssueMaster.ShopID = tblDefShops.shop_id  left outer join  tblsecurityuser B on B.user_id = tblmmmaterialissuemaster.editeduserid  inner join  (select  MaterialIssueId,Min(ColorID) As ColorID  from  tblmmmaterialissueDetail group by  MaterialIssueId) tblmmmaterialissueDetail  On tblmmmaterialissueDetail.MaterialIssueId = tblmmmaterialissuemaster.MaterialIssueId  inner join tblDefCombinitions On tblDefCombinitions.combinition_id = tblmmmaterialissueDetail.ColorID  ORDER BY [Issue ID] DESC ";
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

	public DataTable RetrieveRecord(int MIID, int WOID)
	{
		try
		{
			strSQL = " SELECT      tblmmMaterialIssueDetail.ColorID AS [Color ID],  A.field_name AS Color,   tblmmMaterialIssueDetail.DeptID AS [Department ID],   tblmmDefDepartment.DeptName AS [Department Name],   tblmmMaterialIssueDetail.RawMaterialId AS [Raw Material ID],   tblDefProducts.item_name AS [Raw Material Name],   tblDefProducts.Product_code + '-' + tblDefSizes.field_code + '-' + C.field_code AS [Raw Material Code],   tblmmMaterialIssueDetail.UnitQty AS [Unit Qty],  dbo.cboProductLifeType.field_code as [UOM],  ISNULL((select sum(tblmmwoqtydetail.quantity) from tblmmwoqtydetail where tblmmwoqtydetail.workorderid = " + Conversions.ToString(WOID) + " and tblmmwoqtydetail.colorid = tblmmMaterialIssueDetail.ColorID), 0) * ISNULL(tblmmMaterialIssueDetail.UnitQty, 0) AS [WO Qty],  tblmmMaterialIssueDetail.ExtraPercentage AS [Extra %],   CASE   WHEN (tblmmMaterialIssueDetail.issueqty > 0) or (tblmmMaterialIssueDetail.issueqty = 0)    THEN (isnull(tblmmMaterialIssueDetail.extrapercentage, 0) * isnull(ISNULL((select sum(tblmmwoqtydetail.quantity) from tblmmwoqtydetail where tblmmwoqtydetail.workorderid = " + Conversions.ToString(WOID) + " and tblmmwoqtydetail.colorid = tblmmMaterialIssueDetail.ColorID), 0) *   ISNULL(tblmmMaterialIssueDetail.UnitQty, 0), 0)) / 100 ELSE 0 END AS [Extra Qty],  (ISNULL((select sum(tblmmwoqtydetail.quantity) from tblmmwoqtydetail where tblmmwoqtydetail.workorderid = " + Conversions.ToString(WOID) + " and tblmmwoqtydetail.colorid = tblmmMaterialIssueDetail.ColorID), 0) * ISNULL(tblmmMaterialIssueDetail.UnitQty, 0)) +  (CASE   WHEN (tblmmMaterialIssueDetail.issueqty > 0) or (tblmmMaterialIssueDetail.issueqty = 0)    THEN (isnull(tblmmMaterialIssueDetail.extrapercentage, 0) * isnull(ISNULL((select sum(tblmmwoqtydetail.quantity) from tblmmwoqtydetail where tblmmwoqtydetail.workorderid = " + Conversions.ToString(WOID) + " and tblmmwoqtydetail.colorid = tblmmMaterialIssueDetail.ColorID), 0) *   ISNULL(tblmmMaterialIssueDetail.UnitQty, 0), 0)) / 100 ELSE 0 END) as [Total Qty],  isnull((SELECT     SUM(D.IssueQty) AS Expr1  FROM          tblmmMaterialIssueDetail AS D INNER JOIN  tblmmMaterialIssueMaster AS M ON M.MaterialIssueId = D.MaterialIssueId  WHERE      (M.WorkOrderId = " + Conversions.ToString(WOID) + ") AND (D.RawMaterialId = tblmmMaterialIssueDetail.RawMaterialId) and (D.ColorID = tblmmMaterialIssueDetail.ColorID) and (D.deptid = tblmmMaterialIssueDetail.deptid)), 0) AS [Already Issued Qty], 0.00 as [Stock],  isnull((ISNULL((select sum(tblmmwoqtydetail.quantity) from tblmmwoqtydetail where tblmmwoqtydetail.workorderid = " + Conversions.ToString(WOID) + " and tblmmwoqtydetail.colorid = tblmmMaterialIssueDetail.ColorID), 0) * ISNULL(tblmmMaterialIssueDetail.UnitQty, 0)) +   (CASE   WHEN (tblmmMaterialIssueDetail.issueqty > 0) or (tblmmMaterialIssueDetail.issueqty = 0)    THEN (isnull(tblmmMaterialIssueDetail.extrapercentage, 0) * isnull(ISNULL((select sum(tblmmwoqtydetail.quantity) from tblmmwoqtydetail where tblmmwoqtydetail.workorderid = " + Conversions.ToString(WOID) + " and tblmmwoqtydetail.colorid = tblmmMaterialIssueDetail.ColorID), 0) *   ISNULL(tblmmMaterialIssueDetail.UnitQty, 0), 0)) / 100 ELSE 0 END) -  (SELECT     SUM(D.IssueQty) AS Expr1  FROM          tblmmMaterialIssueDetail AS D INNER JOIN  tblmmMaterialIssueMaster AS M ON M.MaterialIssueId = D.MaterialIssueId  WHERE      (M.WorkOrderId = " + Conversions.ToString(WOID) + ") AND (D.RawMaterialId = tblmmMaterialIssueDetail.RawMaterialId) and (D.ColorID = tblmmMaterialIssueDetail.ColorID) and (D.deptid = tblmmMaterialIssueDetail.deptid)), 0) AS [Issue Qty],   tblmmMaterialIssueDetail.UnitCost AS [Unit Cost],   round(ISNULL(tblmmMaterialIssueDetail.UnitCost, 0), " + Conversions.ToString(intValueRound) + ") * round(ISNULL(tblmmMaterialIssueDetail.IssueQty, 0), " + Conversions.ToString(intQtyRound) + ") AS [Total Cost],   '' AS [Delete], tbldefSizes.field_name as [Size]  FROM tblmmMaterialIssueMaster  INNER Join  tblmmMaterialIssueDetail ON tblmmMaterialIssueMaster.MaterialIssueId = tblmmMaterialIssueDetail.MaterialIssueId   INNER Join  tblDefProducts  INNER Join  tblProductItem ON tblDefProducts.product_id = tblProductItem.Product_ID   ON tblmmMaterialIssueDetail.RawMaterialId = tblProductItem.Product_Item_ID   INNER Join  tblDefCombinitions AS A ON A.combinition_id = tblmmMaterialIssueDetail.ColorID   INNER Join  tbldefcombinitions C on tblProductItem.combinition_id  = C.combinition_id   INNER Join  tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id   INNER Join  tblmmDefDepartment ON tblmmDefDepartment.DeptId = tblmmMaterialIssueDetail.DeptID   INNER Join  tblmmWorkOrderMaster  ON tblmmWorkOrderMaster.WorkOrderId = tblmmMaterialIssueMaster.WorkOrderId left outer join dbo.cboProductLifeType ON dbo.cboProductLifeType.Product_Life_Type_ID = tblDefProducts.product_life_type where tblmmMaterialIssueMaster.MaterialIssueId = " + Conversions.ToString(MIID);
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

	public string GetColors(int MIID)
	{
		checked
		{
			try
			{
				strSQL = " select distinct Colorid from tblmmmaterialissuedetail where materialissueid= " + Conversions.ToString(MIID);
				objDA = new SqlDataAdapter(strSQL, SQLHelper.CON_STR);
				MyCollection = new DataTable();
				objDA.Fill(MyCollection);
				string text = string.Empty;
				int count = MyCollection.Rows.Count;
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
					text = ((num2 == count - 1) ? Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text + "", MyCollection.Rows[num2][0])) : Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text + "", MyCollection.Rows[num2][0]), ",")));
					num2++;
				}
				return text;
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
	}

	public string GetDepartmeents(int MIID)
	{
		checked
		{
			try
			{
				strSQL = " select distinct deptid from tblmmmaterialissuedetail where materialissueid= " + Conversions.ToString(MIID);
				objDA = new SqlDataAdapter(strSQL, SQLHelper.CON_STR);
				MyCollection = new DataTable();
				objDA.Fill(MyCollection);
				string text = string.Empty;
				int count = MyCollection.Rows.Count;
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
					text = ((num2 == count - 1) ? Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text + "", MyCollection.Rows[num2][0])) : Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text + "", MyCollection.Rows[num2][0]), ",")));
					num2++;
				}
				return text;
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
	}

	public bool IsFirstGTN(int WOID)
	{
		try
		{
			strSQL = " select * from tblmmGoodsTransfer where workorderid = " + Conversions.ToString(WOID);
			MyCollection = new DataTable();
			objDA = new SqlDataAdapter(strSQL, SQLHelper.CON_STR);
			objDA.Fill(MyCollection);
			if (MyCollection.Rows.Count > 0)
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

	public bool IsFirstMI(int WOID)
	{
		try
		{
			strSQL = " select * from tblmmmaterialissuemaster where workorderid = " + Conversions.ToString(WOID);
			MyCollection = new DataTable();
			objDA = new SqlDataAdapter(strSQL, SQLHelper.CON_STR);
			objDA.Fill(MyCollection);
			if (MyCollection.Rows.Count > 0)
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

	public DataTable GetGTNdatafromWorkORder(int WOID)
	{
		try
		{
			strSQL = " select productitemid as [Product Item ID], colorid as [Color ID], sizeid as [Size ID], quantity as [Quantity]  from tblmmwoqtydetail where workorderid = " + Conversions.ToString(WOID);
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

	public int GetFirstDeptofWO(int WOID)
	{
		try
		{
			strSQL = " select deptid from tblmmWOSeqDetail where workorderid = " + Conversions.ToString(WOID) + " and sequenceno = 1";
			return Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null))), 0, RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null))));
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

	public int GetReturnID(int shopID, int batchNo)
	{
		try
		{
			strSQL = " select return_id from tblSuppPurchaseReturn where shop_id = " + Conversions.ToString(shopID) + " and return_batchno = " + Conversions.ToString(batchNo);
			return Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null))), 0, RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null))));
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

	public int GetColorQty(int WOID, string ColorID)
	{
		try
		{
			strSQL = " select sum(quantity) as Quantity from tblmmwoqtydetail where colorid in ( " + ColorID + " ) and workorderid = " + Conversions.ToString(WOID);
			return Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null))), 0, RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null))));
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

	public double GetItemIssueQty(int MIId, int rawmaterialid)
	{
		try
		{
			strSQL = " select sum(IssueQty) from tblmmmaterialissuedetail where RawMaterialId = " + Conversions.ToString(rawmaterialid) + "  and MaterialIssueId = " + Conversions.ToString(MIId);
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

	public double getIssueQty(int WOID, int ProdID, int ColorID, int DeptID)
	{
		try
		{
			strSQL = " select tblmmmaterialissuedetail.issueqty from tblmmmaterialissuedetail  INNER JOIN tblmmmaterialissuemaster on tblmmmaterialissuemaster.materialissueid = tblmmmaterialissuedetail.materialissueid  where tblmmmaterialissuedetail.rawmaterialid = " + Conversions.ToString(ProdID) + " and tblmmmaterialissuedetail.colorid = " + Conversions.ToString(ColorID) + "  and tblmmmaterialissuedetail.deptid = " + Conversions.ToString(DeptID) + " and tblmmmaterialissuemaster.workorderid = " + Conversions.ToString(WOID);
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

	/// <summary>
	///  CR # 8638
	///  </summary>
	/// <param name="ProductItemId"></param>
	/// <param name="ShopId"></param>
	/// <returns></returns>
	/// <remarks>Will return available stock</remarks>
	public double GetAvailStock(int ProductItemId, int ShopId)
	{
		try
		{
			strSQL = " select isnull(Quantity,0) from tblshopproductinventory where product_item_id  = " + Conversions.ToString(ProductItemId) + " and shop_id = " + Conversions.ToString(ShopId) + " ";
			object objectValue = RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, strSQL, null));
			return Conversions.ToDouble(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(objectValue)), 0, Convert.ToDouble(RuntimeHelpers.GetObjectValue(objectValue))));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw;
		}
	}

	public double GetMIVariance(int DeptID)
	{
		try
		{
			strSQL = " select mivariance from tblmmdefdepartment where deptid = " + Conversions.ToString(DeptID);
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

	public static int GetNextProductionInvoiceNo(int intShopID)
	{
		try
		{
			string strSql = " select isnull(max(convert(int,substring(return_no,3,len(return_no)))),0) + 1 from  tblSuppPurchaseReturn where  left(return_no,2) = 'PR' and shop_id = " + Conversions.ToString(intShopID);
			DataRow dataRow = new DALReports().ReturnDataRow(strSql);
			return Conversions.ToInteger(dataRow[0]);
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

	public bool Delete(int MIID, int WOID, SuppPurchaseReturn objPR)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string selectCommandText = "select * from tblmmmaterialissuemaster where workorderid = " + Conversions.ToString(WOID);
			MyCollection = new DataTable();
			objDA = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			objDA.Fill(MyCollection);
			long RecrodAffected;
			if (MyCollection.Rows.Count == 1)
			{
				string text = " select gtnid from tblmmgoodstransfer where dispatchdeptid = 0  and workorderid = " + Conversions.ToString(WOID);
				int num = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, text.ToString(), null))), 0, RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, text.ToString(), null))));
				string empty = string.Empty;
				empty = " Delete from tblmmgoodstransferdetail  where gtnid = " + Conversions.ToString(num);
				string commandText = empty;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
				string empty2 = string.Empty;
				empty2 = " Delete from tblmmgoodstransfer  where gtnid = " + Conversions.ToString(num);
				string commandText2 = empty2;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected);
				if (num > 0)
				{
					string commandText3 = " update tblmmworkordermaster set wostatus = 'Ok To Go', FirstMaterialIssueDate = NULL where workorderid = " + Conversions.ToString(WOID);
					RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText3, null, ref RecrodAffected);
				}
			}
			new PurchaseReturnDAL().Deleted(objPR, sqlTransaction);
			string empty3 = string.Empty;
			empty3 = " Delete from tblmmmaterialissuedetail  where materialissueid = " + Conversions.ToString(MIID);
			string commandText4 = empty3;
			RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText4, null, ref RecrodAffected);
			strSQL = " Delete from tblmmmaterialissuemaster  where materialissueid = " + Conversions.ToString(MIID);
			string commandText5 = strSQL;
			RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText5, null, ref RecrodAffected);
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

	public bool IsValidateForDeleteReturn(int WOID)
	{
		try
		{
			strSQL = " select * from tblmmreturnMaterial where workorderid= " + Conversions.ToString(WOID) + "";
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

	public bool IsValidateForDeleteGTN(int WOID)
	{
		try
		{
			strSQL = " select * from tblmmgoodstransfer where workorderid= " + Conversions.ToString(WOID) + " and DispatchDeptId <> 0 ";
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

	public bool UpdateWOStatus(int WOID, DateTime miDate)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			strSQL = " update tblmmworkordermaster  set wostatus = 'In Process',  FirstMaterialIssueDate = '" + miDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "'  where workorderid = " + Conversions.ToString(WOID);
			string commandText = strSQL;
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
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
}
