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
public class TableProcessingDAL
{
	[DebuggerNonUserCode]
	public TableProcessingDAL()
	{
	}

	public DataTable FetchFloor()
	{
		try
		{
			string selectCommandText = "SELECT GroupId, GroupName, GroupCode, IsActive, SortOrder FROM tblTableGroups WHERE IsActive=1";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable("DtFloors");
			sqlDataAdapter.Fill(dataTable);
			return dataTable;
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

	public DataTable FetchFloorTables(int intFloorId)
	{
		try
		{
			string text = "SELECT     dbo.tblTables.TableId, dbo.tblTables.TableGroupId, dbo.tblTables.TableCode, CASE WHEN dbo.tblSalesHolding.TableId IS NULL OR dbo.tblSalesHolding.TableId = 0 THEN dbo.tblTables.TableName ELSE dbo.tblSalesHolding.TableDesc END AS TableName, ISNULL(dbo.tblSalesHolding.TableStatus,'Vacant') AS Status,ISNULL(Ceiling(tblSalesHolding.NT_Amount), 0) As NetAmount, dbo.tblSalesHolding.Sale_id  ,dbo.tblTables.ParentId  FROM         dbo.tblSalesHolding RIGHT OUTER JOIN  dbo.tblTables ON dbo.tblSalesHolding.TableId = dbo.tblTables.TableId  WHERE     (dbo.tblTables.IsActive = 1) AND TABLEGROUPID= ' " + Conversions.ToString(intFloorId) + "' ";
			text += " order by tblTables.sortorder asc ";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(text, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable("DTTables");
			sqlDataAdapter.Fill(dataTable);
			return dataTable;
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

	public DataTable FetchBusyFloorTables(int intFloorId)
	{
		try
		{
			string text = "SELECT tblTables.TableId,tblTables.TableCode,tblTables.TableName  FROM tblTables  LEFT OUTER JOIN  tblTables AS tblTables_1 ON tblTables.TableId = tblTables_1.ParentId  where tblTables.TableId in(select TableId from tblSalesHolding where TableId <> 0) and  (dbo.tblTables.isActive = 1) and tblTables.TableId <> isnull(tblTables_1.ParentId,0) ";
			if (intFloorId > 0)
			{
				text = text + " and tblTables.TableGroupId= '" + Conversions.ToString(intFloorId) + "' ";
			}
			text += " GROUP BY tblTables.TableId,tblTables.TableCode,tblTables.TableName ";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(text, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable("DTTables");
			sqlDataAdapter.Fill(dataTable);
			return dataTable;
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

	public DataTable FetchFreeFloorTables(int intFloorId)
	{
		try
		{
			string text = "SELECT tblTables.TableId,tblTables.TableCode,tblTables.TableName  FROM tblTables  LEFT OUTER JOIN  tblTables AS tblTables_1 ON tblTables.TableId = tblTables_1.ParentId  where tblTables.TableId not in(select TableId from tblSalesHolding where TableId <> 0) and  (dbo.tblTables.isActive = 1) and tblTables.ParentId is null ";
			if (intFloorId > 0)
			{
				text = text + " and tblTables.TableGroupId= '" + Conversions.ToString(intFloorId) + "'  ";
			}
			text += " GROUP BY tblTables.TableId,tblTables.TableCode,tblTables.TableName ";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(text, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable("DTTables");
			sqlDataAdapter.Fill(dataTable);
			return dataTable;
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

	public DataTable GetAvailableFloorTables(int intFloorId, int intTableId)
	{
		try
		{
			string selectCommandText = "SELECT     dbo.tblTables.TableId, dbo.tblTables.TableName TableName FROM         dbo.tblSalesHolding RIGHT OUTER JOIN  dbo.tblTables ON dbo.tblSalesHolding.TableId = dbo.tblTables.TableId  WHERE     (dbo.tblTables.IsActive = 1) AND TABLEGROUPID= '" + Conversions.ToString(intFloorId) + "' AND (dbo.tblSalesHolding.TableStatus IS NULL OR tblSalesHolding.TableStatus='Vacant')  AND (dbo.tblTables.TableId <> " + Conversions.ToString(intTableId) + ")  AND (dbo.tblTables.ParentId IS NULL)";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable("DTTables");
			sqlDataAdapter.Fill(dataTable);
			return dataTable;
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

	public DataTable GetTablesToCombine(int intFloorId, int intParentId, string Type = "")
	{
		try
		{
			string selectCommandText;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Type, "ALL", TextCompare: true) != 0)
			{
				selectCommandText = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Type, "BUSY", TextCompare: true) != 0) ? ("SELECT     dbo.tblTables.TableId, dbo.tblTables.TableName TableName FROM         dbo.tblSalesHolding RIGHT OUTER JOIN  dbo.tblTables ON dbo.tblSalesHolding.TableId = dbo.tblTables.TableId  WHERE     (dbo.tblTables.IsActive = 1) AND TABLEGROUPID= '" + Conversions.ToString(intFloorId) + "' AND (dbo.tblSalesHolding.TableStatus IS NULL OR tblSalesHolding.TableStatus='Vacant') AND (dbo.tblTables.TableId <> 0)  AND (dbo.tblTables.ParentId IS NULL) AND dbo.tblTables.TableId <> " + Conversions.ToString(intParentId)) : ("SELECT     dbo.tblTables.TableId, dbo.tblTables.TableName TableName FROM         dbo.tblSalesHolding RIGHT OUTER JOIN  dbo.tblTables ON dbo.tblSalesHolding.TableId = dbo.tblTables.TableId  WHERE     (dbo.tblTables.IsActive = 1) AND TABLEGROUPID= '" + Conversions.ToString(intFloorId) + "' AND (dbo.tblSalesHolding.TableStatus IS NOT NULL) AND (dbo.tblTables.TableId <> 0)  AND (dbo.tblTables.ParentId IS NULL) AND (dbo.tblSalesHolding.TableId NOT IN (select ISNULL(ParentId,0) from dbo.tblTables)) AND dbo.tblTables.TableId <> " + Conversions.ToString(intParentId)));
			}
			else
			{
				selectCommandText = "SELECT     dbo.tblTables.TableId, dbo.tblTables.TableName TableName FROM         dbo.tblSalesHolding RIGHT OUTER JOIN  dbo.tblTables ON dbo.tblSalesHolding.TableId = dbo.tblTables.TableId  WHERE     (dbo.tblTables.IsActive = 1) AND TABLEGROUPID= '" + Conversions.ToString(intFloorId) + "' AND (dbo.tblSalesHolding.TableStatus IS NULL OR tblSalesHolding.TableStatus='Vacant') AND (dbo.tblTables.TableId <> 0)  AND (dbo.tblTables.ParentId IS NULL) AND dbo.tblTables.TableId <> " + Conversions.ToString(intParentId);
				selectCommandText += " UNION ";
				selectCommandText = selectCommandText + "SELECT     dbo.tblTables.TableId, dbo.tblTables.TableName TableName FROM         dbo.tblSalesHolding RIGHT OUTER JOIN  dbo.tblTables ON dbo.tblSalesHolding.TableId = dbo.tblTables.TableId  WHERE     (dbo.tblTables.IsActive = 1) AND TABLEGROUPID= '" + Conversions.ToString(intFloorId) + "' AND (dbo.tblSalesHolding.TableStatus IS NOT NULL) AND (dbo.tblTables.TableId <> 0)  AND (dbo.tblTables.ParentId IS NULL) AND (dbo.tblSalesHolding.TableId NOT IN (select ISNULL(ParentId,0) from dbo.tblTables)) AND dbo.tblTables.TableId <> " + Conversions.ToString(intParentId);
			}
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable("DTTables");
			sqlDataAdapter.Fill(dataTable);
			return dataTable;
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

	public object FetchTablesSummary()
	{
		try
		{
			string selectCommandText = " SELECT     COUNT(distinct tblTables.TableId) AS count,count(tblTables_1.parentID) as CombCount, tblSalesHolding.TableStatus  FROM         tblTables INNER JOIN  tblSalesHolding ON tblTables.TableId = tblSalesHolding.TableId LEFT OUTER JOIN  tblTables AS tblTables_1 ON tblTables.TableId = tblTables_1.ParentId  where (dbo.tblTables.isActive = 1)  GROUP BY tblSalesHolding.TableStatus  Union  SELECT Count(*) as count ,0,'Total' FROM dbo.tblTables WHERE isActive=1 ";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable("DTSummary");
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

	public string FetchTableStatus(int intTableId, int FloorId)
	{
		string result = string.Empty;
		try
		{
			string commandText = "SELECT     ISNULL(dbo.tblSalesHolding.TableStatus,'Vacant') AS Status FROM         dbo.tblSalesHolding RIGHT OUTER JOIN  dbo.tblTables ON dbo.tblSalesHolding.TableId = dbo.tblTables.TableId  WHERE(dbo.tblTables.IsActive = 1) And TABLEGROUPID = " + Conversions.ToString(FloorId) + "  AND dbo.tblTables.TableId=" + Conversions.ToString(intTableId);
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader.HasRows)
				{
					while (sqlDataReader.Read())
					{
						result = sqlDataReader["Status"].ToString();
					}
				}
				else
				{
					result = "";
				}
			}
			return result;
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

	public bool CombineTableTouch(SaleAndReturn objSaleAndReturn, bool CombineBusyTable = false)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("if not exists (select * from tblSalesHolding where shop_id = '" + Conversions.ToString(objSaleAndReturn.Shop.ShopID), "' and tableid = "), Conversions.ToString(objSaleAndReturn.TableId)), " ) begin "), " INSERT INTO tblSalesHolding ( shop_id, sale_date,User_id,Invoice_no, "), " TableId, TableDesc, TableStatus) "), " values ('"), Conversions.ToString(objSaleAndReturn.Shop.ShopID)), "','"), Strings.Format(objSaleAndReturn.SaleDateTime, "yyyy/MM/dd hh:m:ss tt")), "', "), Conversions.ToString(objSaleAndReturn.UserInfo.UserID)), ","), Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objSaleAndReturn.POSInvoiceNo, "", TextCompare: true) == 0, 0, objSaleAndReturn.POSInvoiceNo)), ", "), " "), objSaleAndReturn.TableId), ",'"), objSaleAndReturn.TableDesc), "','"), objSaleAndReturn.TableStatus), "') "), " Select Ident_Current('tblSalesHolding')  End"));
			objSaleAndReturn.HoldingSaleID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null)));
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objSaleAndReturn.AdditionalTables, string.Empty, TextCompare: true) != 0)
			{
				commandText = "UPDATE tblTables SET ParentId = " + Conversions.ToString(objSaleAndReturn.TableId) + " WHERE (TableId IN (" + objSaleAndReturn.AdditionalTables + "))";
				SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null);
			}
			if (CombineBusyTable)
			{
				string text = "0";
				text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(global::Utility.Utility.GetSystemConfigurationValue("ServiceChargesFeeItem", BackEnd: true)) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ServiceChargesFeeItem", BackEnd: true), "", TextCompare: true) == 0), "0", global::Utility.Utility.GetSystemConfigurationValue("ServiceChargesFeeItem", BackEnd: true)));
				commandText = "declare @Sale_id numeric(10, 0)  declare @Shop_id numeric(10, 0) set @Sale_id=0 set @Shop_id=0 select @Sale_id = Sale_id, @Shop_id = shop_id from tblSalesHolding where TableId in (" + Conversions.ToString(objSaleAndReturn.TableId) + ")  update tblSalesLineItemsHolding set sale_id = @Sale_id, shop_id = @Shop_id  where sale_id in (select Sale_id from tblSalesHolding where TableId in (" + objSaleAndReturn.AdditionalTables + ") and shop_id = @Shop_id) and shop_id = @Shop_id and product_item_id <> " + text + "  update tblSalesRestaurantDetail set sale_id = @Sale_id, shop_id = @Shop_id  where pk_id = 0 and sale_id in (select Sale_id from tblSalesHolding where TableId in (" + objSaleAndReturn.AdditionalTables + ") and shop_id = @Shop_id)  and shop_id = @Shop_id  delete from tblSalesLineItemsHolding where sale_id in (select Sale_id from tblSalesHolding where TableId in (" + objSaleAndReturn.AdditionalTables + ") and shop_id = @Shop_id) and shop_id = @Shop_id  delete from tblSalesRestaurant where pk_id = 0 and sale_id in (select Sale_id from tblSalesHolding where TableId in (" + objSaleAndReturn.AdditionalTables + ") and shop_id = @Shop_id) and shop_id = @Shop_id  delete from tblSalesHolding where TableId in (" + objSaleAndReturn.AdditionalTables + ") ";
				SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null);
			}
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
		}
	}

	public bool SaveReservation(SaleAndReturn objSaleAndReturn, int ReserveId = 0)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			bool flag = false;
			bool flag2 = false;
			string commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("if not exists (select * from tblSalesHolding where shop_id = '" + Conversions.ToString(objSaleAndReturn.Shop.ShopID), "' and tableid = "), Conversions.ToString(objSaleAndReturn.TableId)), " ) begin "), " INSERT INTO tblSalesHolding ( shop_id, sale_date,User_id,Invoice_no, employee_id ,Cust_name, "), " EmployeeRegNo, EmployeeName, DepartmentName, DepartmentId,"), " TableId, TableDesc, TableStatus) "), " values ('"), Conversions.ToString(objSaleAndReturn.Shop.ShopID)), "','"), Strings.Format(objSaleAndReturn.SaleDateTime, "yyyy/MM/dd hh:m:ss tt")), "', "), Conversions.ToString(objSaleAndReturn.UserInfo.UserID)), ","), Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objSaleAndReturn.POSInvoiceNo, "", TextCompare: true) == 0, 0, objSaleAndReturn.POSInvoiceNo)), ", "), Interaction.IIf(objSaleAndReturn.Employee.ShopEmployeeID == 0, "Null", objSaleAndReturn.Employee.ShopEmployeeID)), ",'"), objSaleAndReturn.Customer.MemberName.Replace("'", "''").ToString()), "' , "), " '"), objSaleAndReturn.CustomerEmployee.RegisterationNo), "','"), objSaleAndReturn.CustomerEmployee.EmployeeName), "' , '"), objSaleAndReturn.CustomerEmployee.Department.ShopDepartmentName), "' , '"), objSaleAndReturn.CustomerEmployee.Department.ShopDepartmentID), "',"), " "), objSaleAndReturn.TableId), ",'"), objSaleAndReturn.TableDesc), "','"), objSaleAndReturn.TableStatus), "') "), " Select Ident_Current('tblSalesHolding')  End"));
			objSaleAndReturn.HoldingSaleID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null)));
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objSaleAndReturn.AdditionalTables, string.Empty, TextCompare: true) != 0)
			{
				commandText = "UPDATE tblTables SET ParentId = " + Conversions.ToString(objSaleAndReturn.TableId) + " WHERE (TableId IN (" + objSaleAndReturn.AdditionalTables + "))";
				SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null);
			}
			commandText = "UPDATE tblTableReserved SET Status = 'Served', ServedBy = '" + Conversions.ToString(objSaleAndReturn.Employee.ShopEmployeeID) + "' WHERE (ReserveId = " + Conversions.ToString(ReserveId) + ")";
			SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null);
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
		}
	}

	public DataTable GetTableList(int GroupID)
	{
		try
		{
			string empty = string.Empty;
			empty = "SELECT     tblTables.TableName, tblTables.TableId, tblSalesHolding.TableStatus  FROM         tblSalesHolding inner JOIN  tblTables ON tblSalesHolding.TableId = tblTables.TableId  where tableGroupID= " + Conversions.ToString(GroupID) + " ";
			return new DALReports().GetDataTable(empty);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public bool SwapeCombineTables(int CurrTableID, int SwapTableID)
	{
		bool result = default(bool);
		try
		{
			string empty = string.Empty;
			empty = "select isnull(parentid,0) as parentID from tblTables ";
			using SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, empty, null);
			if (sqlDataReader.HasRows)
			{
				while (sqlDataReader.Read())
				{
					int num = Conversions.ToInteger(sqlDataReader["Parentid"].ToString());
					if (num == SwapTableID)
					{
						result = true;
						break;
					}
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			result = true;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public bool SwapeTables(int CurrTableID, int SwapTableID, string CurrTableName, string SwapTableName)
	{
		bool result;
		try
		{
			if (SwapTableID == 0)
			{
				result = false;
			}
			else
			{
				string empty = string.Empty;
				empty = "UPDATE tblsalesholding SET tableID = " + Conversions.ToString(CurrTableID) + ", TableDesc = '" + CurrTableName + "' WHERE tableID = " + Conversions.ToString(SwapTableID);
				SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, empty, null);
				empty = "UPDATE tblTables SET ParentId = " + Conversions.ToString(CurrTableID) + " WHERE ParentId = " + Conversions.ToString(SwapTableID);
				SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, empty, null);
				result = true;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			result = false;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public DataTable GetReservations(int TableId, DateTime RsvDate)
	{
		try
		{
			string selectCommandText = "SELECT    TR.ReserveId, TR.PersonName AS [Person Name], TR.PhoneMobile AS [Mobile No.], TR.ReserveStartTime AS [Start Time], TR.ReserveEndTime AS [End Time], TR.NoOfPersons AS [No. of Persons], TR.AdvancePayment AS [Adv Payment], TR.Remarks FROM         tblTableReserved TR INNER JOIN tblTableReservedDetail TRD ON TR.ReserveId = TRD.ReserveId WHERE     (TR.Status = 'Reserved') AND (TR.ReserveStartTime >= '" + RsvDate.ToString("yyyy-MM-dd") + "') AND (TRD.TableId = " + Conversions.ToString(TableId) + ") ORDER BY ReserveStartTime";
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

	public DataTable GetReservationDetail(int ReserveId, int TableId)
	{
		try
		{
			string selectCommandText = "SELECT     tblTableReservedDetail.TableId, tblTables.TableName FROM         tblTableReservedDetail INNER JOIN tblTables ON tblTableReservedDetail.TableId = tblTables.TableId WHERE     (tblTableReservedDetail.ReserveId = " + Conversions.ToString(ReserveId) + ") AND tblTableReservedDetail.TableId <> " + Conversions.ToString(TableId);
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

	public DataTable GetTableSummary(int FloorID)
	{
		try
		{
			string selectCommandText = " SELECT     COUNT(distinct tblTables.TableId) AS count,count(tblTables_1.parentID) as CombCount, tblSalesHolding.TableStatus  FROM         tblTables INNER JOIN  tblSalesHolding ON tblTables.TableId = tblSalesHolding.TableId LEFT OUTER JOIN  tblTables AS tblTables_1 ON tblTables.TableId = tblTables_1.ParentId  where (dbo.tblTables.isActive = 1) and tblTables.tableGroupID= " + Conversions.ToString(FloorID) + "  GROUP BY tblSalesHolding.TableStatus  Union  SELECT Count(*) as count ,0,'Total' FROM dbo.tblTables WHERE isActive=1 and tblTables.TableGroupID=" + Conversions.ToString(FloorID) + " ";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable("DTSummary");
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
