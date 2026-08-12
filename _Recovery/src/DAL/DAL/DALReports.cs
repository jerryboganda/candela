using System;
using System.Data;
using System.Data.SqlClient;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace DAL;
public class DALReports : IDisposable
{
	private bool disposedValue;

	public DALReports()
	{
		disposedValue = false;
	}

	public bool ExecuteQuery(string strSql, string strCondition = "")
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, strSql, null, ref RecrodAffected));
			sqlTransaction.Commit();
			return true;
		}
		catch (SqlException ex)
		{
			ProjectData.SetProjectError(ex);
			SqlException ex2 = ex;
			sqlTransaction.Rollback();
			UtilityDAL.BuildExceptionLog(ex2.Message, ex2.GetType().ToString(), ex2.ToString(), "");
			throw ex2;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			sqlTransaction.Rollback();
			UtilityDAL.BuildExceptionLog(ex4.Message, ex4.GetType().ToString(), ex4.ToString(), "");
			throw ex4;
		}
		finally
		{
			sqlConnection.Close();
		}
	}

	public DataTable GetDataTable(string strSql, SqlTransaction trans = null, CommandType cmdtype = CommandType.Text)
	{
		SqlConnection sqlConnection = ((trans != null) ? trans.Connection : new SqlConnection(SQLHelper.CON_STR));
		try
		{
			using SqlCommand sqlCommand = new SqlCommand(strSql);
			sqlCommand.CommandType = cmdtype;
			sqlCommand.CommandTimeout = 9000;
			sqlCommand.Connection = sqlConnection;
			sqlCommand.Transaction = trans;
			using SqlDataAdapter sqlDataAdapter = new SqlDataAdapter();
			sqlDataAdapter.SelectCommand = sqlCommand;
			DataTable dataTable = new DataTable();
			sqlDataAdapter.Fill(dataTable);
			return dataTable;
		}
		catch (SqlException ex)
		{
			ProjectData.SetProjectError(ex);
			SqlException ex2 = ex;
			UtilityDAL.BuildExceptionLog(ex2.Message, ex2.GetType().ToString(), ex2.ToString(), "");
			throw ex2;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			UtilityDAL.BuildExceptionLog(ex4.Message, ex4.GetType().ToString(), ex4.ToString(), "");
			throw ex4;
		}
		finally
		{
			if (trans == null)
			{
				if (sqlConnection.State == ConnectionState.Open)
				{
					sqlConnection.Close();
				}
				sqlConnection.Dispose();
			}
		}
	}

	public DataTable GetDataTableWithExternalConnection(string strSql, SqlConnection Source, CommandType cmdtype = CommandType.Text)
	{
		try
		{
			using SqlCommand sqlCommand = new SqlCommand(strSql);
			sqlCommand.CommandType = cmdtype;
			sqlCommand.CommandTimeout = 9000;
			sqlCommand.Connection = Source;
			using SqlDataAdapter sqlDataAdapter = new SqlDataAdapter();
			sqlDataAdapter.SelectCommand = sqlCommand;
			DataTable dataTable = new DataTable();
			sqlDataAdapter.Fill(dataTable);
			return dataTable;
		}
		catch (SqlException ex)
		{
			ProjectData.SetProjectError(ex);
			SqlException ex2 = ex;
			UtilityDAL.BuildExceptionLog(ex2.Message, ex2.GetType().ToString(), ex2.ToString(), "");
			throw ex2;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			UtilityDAL.BuildExceptionLog(ex4.Message, ex4.GetType().ToString(), ex4.ToString(), "");
			throw ex4;
		}
		finally
		{
		}
	}

	public DataRow ReturnDataRow(string strSql, SqlTransaction trans = null)
	{
		SqlDataAdapter sqlDataAdapter = new SqlDataAdapter();
		DataSet dataSet = new DataSet();
		SqlConnection sqlConnection = ((trans != null) ? trans.Connection : new SqlConnection(SQLHelper.CON_STR));
		SqlCommand sqlCommand = new SqlCommand(strSql);
		try
		{
			sqlCommand.Connection = sqlConnection;
			sqlCommand.CommandTimeout = 9000;
			sqlCommand.CommandType = CommandType.Text;
			sqlCommand.CommandText = strSql;
			sqlCommand.Transaction = trans;
			sqlDataAdapter.SelectCommand = sqlCommand;
			sqlDataAdapter.Fill(dataSet);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return dataSet.Tables[0].Rows[0];
			}
			return null;
		}
		catch (SqlException ex)
		{
			ProjectData.SetProjectError(ex);
			SqlException ex2 = ex;
			UtilityDAL.BuildExceptionLog(ex2.Message, ex2.GetType().ToString(), ex2.ToString(), "");
			throw ex2;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			UtilityDAL.BuildExceptionLog(ex4.Message, ex4.GetType().ToString(), ex4.ToString(), "");
			throw ex4;
		}
		finally
		{
			sqlDataAdapter = null;
			if (trans == null)
			{
				if (sqlConnection.State == ConnectionState.Open)
				{
					sqlConnection.Close();
				}
				sqlConnection.Dispose();
			}
		}
	}

	public int GetMaxID(string TableName, string ColumnName, int Shop_ID, SqlTransaction trans)
	{
		try
		{
			string text = "";
			text = "Select isnull(Max(" + ColumnName + "),0) + 1 as MaxID from " + TableName + " where Shop_ID = " + Conversions.ToString(Shop_ID);
			DataRow dataRow = ReturnDataRow(text, trans);
			if (dataRow != null)
			{
				return checked((int)Convert.ToInt64(RuntimeHelpers.GetObjectValue(dataRow[0])));
			}
			throw new Exception("Error occured while retrieving new " + TableName);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			UtilityDAL.BuildExceptionLog(ex2.Message, ex2.GetType().ToString(), ex2.ToString(), "");
			throw ex2;
		}
	}

	public DataTable MakeSizeAsColumn(DataTable objDT, string Size_ColName, int Size_ColPosition, string Prod_Code_ColName, string Color_ColName = "", string Size_QtyColName = "", string Size_ValueColName = "", bool Show_Color = true, bool ShowSize_QtyAndValue = true, bool TotalQty = true, bool TotalValue = true, int ExcludeLastCol = 0)
	{
		checked
		{
			int num = objDT.Rows.Count - 1;
			int num2 = 0;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 > num4)
				{
					break;
				}
				if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only").ToUpper(), "TRUE", TextCompare: true) != 0)
				{
					DataColumn dataColumn = new DataColumn();
					dataColumn.DataType = typeof(double);
					DataColumn dataColumn2 = new DataColumn();
					dataColumn2.DataType = typeof(double);
					if (ShowSize_QtyAndValue)
					{
						dataColumn.ColumnName = "" + objDT.Rows[num2][Size_ColName].ToString() + "-SL";
						dataColumn2.ColumnName = "" + objDT.Rows[num2][Size_ColName].ToString() + "-ST";
						if (!objDT.Columns.Contains("" + objDT.Rows[num2][Size_ColName].ToString() + "-SL"))
						{
							objDT.Columns.Add(dataColumn);
						}
						if (!objDT.Columns.Contains("" + objDT.Rows[num2][Size_ColName].ToString() + "-ST"))
						{
							objDT.Columns.Add(dataColumn2);
						}
					}
					else
					{
						dataColumn.ColumnName = "" + objDT.Rows[num2][Size_ColName].ToString();
						if (!objDT.Columns.Contains("" + objDT.Rows[num2][Size_ColName].ToString()))
						{
							objDT.Columns.Add(dataColumn);
						}
					}
				}
				num2++;
			}
			string text = "";
			string left = "";
			string left2 = "";
			DataColumn dataColumn3 = new DataColumn();
			DataColumn dataColumn4 = new DataColumn();
			dataColumn3.DataType = typeof(double);
			dataColumn4.DataType = typeof(double);
			dataColumn3.ColumnName = "Total Sales";
			dataColumn4.ColumnName = "Total Qty";
			if (TotalValue && !objDT.Columns.Contains("Total Sales"))
			{
				objDT.Columns.Add(dataColumn3);
			}
			if (TotalQty && !objDT.Columns.Contains("Total Qty"))
			{
				objDT.Columns.Add(dataColumn4);
			}
			int num5 = objDT.Rows.Count - 1;
			num2 = 0;
			double num7 = default(double);
			double num8 = default(double);
			while (true)
			{
				int num6 = num2;
				int num4 = num5;
				if (num6 > num4)
				{
					break;
				}
				if (Show_Color)
				{
					if (!((Operators.CompareString(left, objDT.Rows[num2][Prod_Code_ColName].ToString(), TextCompare: true) == 0) & (Operators.CompareString(left2, objDT.Rows[num2][Color_ColName].ToString(), TextCompare: true) == 0)))
					{
						text = Conversions.ToString(num2);
						left = objDT.Rows[num2][Prod_Code_ColName].ToString();
						left2 = objDT.Rows[num2][Color_ColName].ToString();
						num7 = 0.0;
						num8 = 0.0;
					}
				}
				else if (Operators.CompareString(left, objDT.Rows[num2][Prod_Code_ColName].ToString(), TextCompare: true) != 0)
				{
					text = Conversions.ToString(num2);
					left = objDT.Rows[num2][Prod_Code_ColName].ToString();
					num7 = 0.0;
					num8 = 0.0;
				}
				int num9 = objDT.Columns.Count - (1 + ExcludeLastCol);
				int num10 = Size_ColPosition;
				while (true)
				{
					int num11 = num10;
					num4 = num9;
					if (num11 > num4)
					{
						break;
					}
					if (ShowSize_QtyAndValue)
					{
						if (Operators.CompareString(objDT.Rows[num2][Size_ColName].ToString(), Strings.Mid(objDT.Columns[num10].ColumnName, 1, Strings.Len(objDT.Columns[num10].ColumnName) - 3), TextCompare: true) == 0)
						{
							if (Operators.CompareString(Strings.Right(objDT.Columns[num10].ColumnName, 2), "SL", TextCompare: true) == 0)
							{
								objDT.Rows[(int)Math.Round(Conversion.Val(text + ""))][num10] = RuntimeHelpers.GetObjectValue(objDT.Rows[num2][Size_ValueColName]);
								num7 += Conversions.ToDouble(objDT.Rows[num2][Size_ValueColName].ToString());
							}
							else if (Operators.CompareString(Strings.Right(objDT.Columns[num10].ColumnName, 2), "ST", TextCompare: true) == 0)
							{
								objDT.Rows[(int)Math.Round(Conversion.Val(text + ""))][num10] = RuntimeHelpers.GetObjectValue(objDT.Rows[num2][Size_QtyColName]);
								num8 = Conversions.ToDouble(Operators.AddObject(num8, objDT.Rows[num2][Size_QtyColName]));
							}
						}
					}
					else if (Operators.CompareString(objDT.Rows[num2][Size_ColName].ToString(), objDT.Columns[num10].ColumnName, TextCompare: true) == 0)
					{
						objDT.Rows[Conversions.ToInteger(text)][num10] = RuntimeHelpers.GetObjectValue(objDT.Rows[num2][Size_ValueColName]);
						num7 = Conversions.ToDouble(Operators.AddObject(num7, objDT.Rows[num2][Size_ValueColName]));
					}
					num10++;
				}
				if (TotalValue)
				{
					objDT.Rows[(int)Math.Round(Conversion.Val(text + ""))]["Total Sales"] = num7;
				}
				if (TotalQty)
				{
					objDT.Rows[(int)Math.Round(Conversion.Val(text + ""))]["Total Qty"] = num8;
				}
				num2++;
			}
			objDT.Columns.Remove(Size_ColName);
			objDT.Columns.Remove(Size_ValueColName);
			objDT.Columns.Remove(Size_QtyColName);
			return objDT;
		}
	}

	public DataTable GetProductAttributes(string strCondition = "")
	{
		try
		{
			string selectCommandText = " SELECT dbo.tblProductItem.Product_Item_ID, dbo.cboProductGender.field_name AS [" + global::Utility.Utility.GetSystemConfigurationValue("Product Gender") + "], dbo.cboProductLifeType.field_name AS [" + global::Utility.Utility.GetSystemConfigurationValue("Life Type") + "],  dbo.tblDefCalendarSeasons.field_name AS [Calender Season], dbo.tblDefCategory.field_name AS Category,   dbo.tblDefDefects.field_name AS [Sub Category], dbo.tblDefProductValueAdditionBy.Field_Name AS [" + global::Utility.Utility.GetSystemConfigurationValue("Value Addition") + "],   dbo.tblDefPackagingCodes.field_name AS [" + global::Utility.Utility.GetSystemConfigurationValue("Packaging Type") + "], dbo.tblDefAgeGroups.field_name AS [" + global::Utility.Utility.GetSystemConfigurationValue("Age Group") + "],   dbo.tblDefProductGroups.field_name AS [Product Group], cboAcquire.[Acquire Type],    cboManufactureType.[Manufacture Type],  cboCostType.[Cost Type],   cboPurchaseType.[Purchase Type], tblDefLineItems.field_Name [Line Item], tblDefSuppliers.field_name As [Supplier],tblDefProducts.Pur_Con_Factor as [Conversion Factor], tblDefProducts.HSCode as [HS Code]   FROM         dbo.tblDefProducts Inner JOIN  dbo.tblProductItem ON dbo.tblDefProducts.product_id = dbo.tblProductItem.Product_ID   Inner join tblDefLineItems on tblDefLineItems.Line_Item_ID = tblDefProducts.Line_Item_ID LEFT OUTER JOIN dbo.tblDefCalendarSeasons ON dbo.tblDefProducts.calendar_season_id = dbo.tblDefCalendarSeasons.calendar_season_id LEFT OUTER JOIN  dbo.tblDefDefects ON dbo.tblDefProducts.subcategory_id = dbo.tblDefDefects.defect_id LEFT OUTER JOIN  dbo.tblDefAgeGroups ON dbo.tblDefProducts.Age_groups_id = dbo.tblDefAgeGroups.age_group_id LEFT OUTER JOIN  dbo.cboProductLifeType ON dbo.tblDefProducts.product_life_type = dbo.cboProductLifeType.Product_Life_Type_ID LEFT OUTER JOIN  dbo.tblDefPackagingCodes ON dbo.tblDefProducts.Packaging_code_id = dbo.tblDefPackagingCodes.packaging_code_id LEFT OUTER JOIN  dbo.tblDefProductValueAdditionBy ON   dbo.tblDefProducts.Value_addition_by_ID = dbo.tblDefProductValueAdditionBy.Value_Addition_By_ID LEFT OUTER JOIN  dbo.tblDefCategory ON dbo.tblDefProducts.category_id = dbo.tblDefCategory.category_id LEFT OUTER JOIN  dbo.tblDefProductGroups ON dbo.tblDefProducts.Product_group_id = dbo.tblDefProductGroups.product_group_id LEFT OUTER JOIN  dbo.cboProductGender ON dbo.tblDefProducts.Gender = dbo.cboProductGender.Product_Gender_ID LEFT OUTER JOIN      (SELECT     CboID, [" + global::Utility.Utility.gstrSystemLanguage + "] AS [Manufacture Type]         FROM          dbo.cboTableCollection AS cboManuType        WHERE      (CboTableName = 'cboProductManufacturedBy')) AS cboManufactureType ON   dbo.tblDefProducts.Manufacture_type = cboManufactureType.CboID LEFT OUTER JOIN     (SELECT     CboID, [" + global::Utility.Utility.gstrSystemLanguage + "] AS [Acquire Type]        FROM          dbo.cboTableCollection AS cboAcq        WHERE      (CboTableName = 'cboProductAcquireType')) AS cboAcquire ON dbo.tblDefProducts.Acquire_type = cboAcquire.CboID LEFT OUTER JOIN      (SELECT     CboID, [" + global::Utility.Utility.gstrSystemLanguage + "] AS [Purchase Type]        FROM          dbo.cboTableCollection AS cboPurType        WHERE      (CboTableName = 'cboProductPurchaseType')) AS cboPurchaseType ON   dbo.tblDefProducts.Purchase_type = cboPurchaseType.CboID LEFT OUTER JOIN      (SELECT     CboID, [" + global::Utility.Utility.gstrSystemLanguage + "] AS [Cost Type]        FROM          dbo.cboTableCollection AS cboCost        WHERE      (CboTableName = 'cboCostType')) AS cboCostType ON dbo.tblDefProducts.Cost_Type = cboCostType.CboID Left Outer Join tblDefSuppliers On tblDefProducts.Supplier_id = tblDefSuppliers.supplier_id";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetProductAttributeList.ToString());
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

	public DataTable GetProductBasedAttributes(string strCondition = "")
	{
		try
		{
			string selectCommandText = " SELECT tblDefProducts.Product_ID, dbo.cboProductGender.field_name AS [" + global::Utility.Utility.GetSystemConfigurationValue("Product Gender") + "] , dbo.cboProductLifeType.field_name AS [" + global::Utility.Utility.GetSystemConfigurationValue("Life Type") + "],  dbo.tblDefCalendarSeasons.field_name AS [Calender Season], dbo.tblDefCategory.field_name AS Category,   dbo.tblDefDefects.field_name AS [Sub Category], dbo.tblDefProductValueAdditionBy.Field_Name AS [" + global::Utility.Utility.GetSystemConfigurationValue("Value Addition") + "],   dbo.tblDefPackagingCodes.field_name AS [" + global::Utility.Utility.GetSystemConfigurationValue("Packaging Type") + "], dbo.tblDefAgeGroups.field_name AS [" + global::Utility.Utility.GetSystemConfigurationValue("Age Group") + "],   dbo.tblDefProductGroups.field_name AS [Product Group], cboAcquire.[Acquire Type],    cboManufactureType.[Manufacture Type],  cboCostType.[Cost Type],   cboPurchaseType.[Purchase Type], tblDefLineItems.field_Name [Line Item], tblDefSuppliers.field_name As [Supplier],tblDefProducts.Pur_Con_Factor as [Conversion Factor], tblDefProducts.HSCode as [HS Code]   FROM         dbo.tblDefProducts Inner JOIN  tblDefLineItems on tblDefLineItems.Line_Item_ID = tblDefProducts.Line_Item_ID LEFT OUTER JOIN dbo.tblDefCalendarSeasons ON dbo.tblDefProducts.calendar_season_id = dbo.tblDefCalendarSeasons.calendar_season_id LEFT OUTER JOIN  dbo.tblDefDefects ON dbo.tblDefProducts.subcategory_id = dbo.tblDefDefects.defect_id LEFT OUTER JOIN  dbo.tblDefAgeGroups ON dbo.tblDefProducts.Age_groups_id = dbo.tblDefAgeGroups.age_group_id LEFT OUTER JOIN  dbo.cboProductLifeType ON dbo.tblDefProducts.product_life_type = dbo.cboProductLifeType.Product_Life_Type_ID LEFT OUTER JOIN  dbo.tblDefPackagingCodes ON dbo.tblDefProducts.Packaging_code_id = dbo.tblDefPackagingCodes.packaging_code_id LEFT OUTER JOIN  dbo.tblDefProductValueAdditionBy ON   dbo.tblDefProducts.Value_addition_by_ID = dbo.tblDefProductValueAdditionBy.Value_Addition_By_ID LEFT OUTER JOIN  dbo.tblDefCategory ON dbo.tblDefProducts.category_id = dbo.tblDefCategory.category_id LEFT OUTER JOIN  dbo.tblDefProductGroups ON dbo.tblDefProducts.Product_group_id = dbo.tblDefProductGroups.product_group_id LEFT OUTER JOIN  dbo.cboProductGender ON dbo.tblDefProducts.Gender = dbo.cboProductGender.Product_Gender_ID LEFT OUTER JOIN      (SELECT     CboID, [" + global::Utility.Utility.gstrSystemLanguage + "] AS [Manufacture Type]         FROM          dbo.cboTableCollection AS cboManuType        WHERE      (CboTableName = 'cboProductManufacturedBy')) AS cboManufactureType ON   dbo.tblDefProducts.Manufacture_type = cboManufactureType.CboID LEFT OUTER JOIN     (SELECT     CboID, [" + global::Utility.Utility.gstrSystemLanguage + "] AS [Acquire Type]        FROM          dbo.cboTableCollection AS cboAcq        WHERE      (CboTableName = 'cboProductAcquireType')) AS cboAcquire ON dbo.tblDefProducts.Acquire_type = cboAcquire.CboID LEFT OUTER JOIN      (SELECT     CboID, [" + global::Utility.Utility.gstrSystemLanguage + "] AS [Purchase Type]        FROM          dbo.cboTableCollection AS cboPurType        WHERE      (CboTableName = 'cboProductPurchaseType')) AS cboPurchaseType ON   dbo.tblDefProducts.Purchase_type = cboPurchaseType.CboID LEFT OUTER JOIN      (SELECT     CboID, [" + global::Utility.Utility.gstrSystemLanguage + "] AS [Cost Type]        FROM          dbo.cboTableCollection AS cboCost        WHERE      (CboTableName = 'cboCostType')) AS cboCostType ON dbo.tblDefProducts.Cost_Type = cboCostType.CboID Left Outer Join tblDefSuppliers On tblDefProducts.Supplier_id = tblDefSuppliers.supplier_id";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetProductBasedAttributeList.ToString());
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

	protected virtual void Dispose(bool disposing)
	{
		if (disposedValue || disposing)
		{
		}
		disposedValue = true;
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	void IDisposable.Dispose()
	{
		//ILSpy generated this explicit interface implementation from .override directive in Dispose
		this.Dispose();
	}
}
