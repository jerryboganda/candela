using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace DAL;
public class KitchenDAL
{
	[DebuggerNonUserCode]
	public KitchenDAL()
	{
	}

	public bool Delete(Kitchens objModel)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			DeleteDetail(objModel, sqlTransaction);
			string commandText = "Delete from tblDefKitchens where KitchenID = @KitchenID";
			SqlParameter[] commandParameters = new SqlParameter[1] { SQLHelper.CreateParameter("@KitchenID", SqlDbType.Int, objModel.KitchenId) };
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, commandParameters, ref RecrodAffected);
			objModel.ActivityLog.FormAction = "Delete";
			objModel.ActivityLog.LogRef = Conversions.ToString(objModel.KitchenId);
			objModel.ActivityLog.RefType = "Kitchen ID";
			objModel.ActivityLog.SQLType = "Delete";
			objModel.ActivityLog.TableName = "tblDefKitchens";
			objModel.ActivityLog.SQL = "Delete from tblDefKitchens where KitchenID = " + Conversions.ToString(objModel.KitchenId);
			UtilityDAL.BuildSQLLog(objModel.ActivityLog, sqlTransaction);
			UtilityDAL.BuildActivityLog(objModel.ActivityLog, sqlTransaction);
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

	public DataTable GetAll()
	{
		try
		{
			string strSql = "SELECT [KitchenId] ,[KitchenCode] [Code],[KitchenName] [Name] ,[IsActive] [Is Active] ,[SortOrder] [Sort Order] ,[PrinterName] [Printer] ,[NoofCopies] [No of Copies] FROM tbldefKitchens order by sortorder";
			return new DALReports().GetDataTable(strSql);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public DataTable GetDetail(int KitchenID)
	{
		try
		{
			string strSql = "SELECT [KitchenItemId],[KitchenId],[ItemId], Product_code [Product Code], Item_Name [Product Name], [IsActive] [Is Active],[SortOrder] [Sort Order], 'Delete' [Delete] FROM [tblDefKitchenItems] inner join tblProductItem on [tblDefKitchenItems].ItemID = tblProductItem.Product_Item_ID inner join tbldefProducts on tblProductItem.Product_Id = tbldefProducts.Product_ID where KitchenID = " + Conversions.ToString(KitchenID) + " Order by sortorder";
			return new DALReports().GetDataTable(strSql);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public object IsValidateForDelete(Kitchens objModel)
	{
		object result = default(object);
		return result;
	}

	public object IsValidateForSave(Kitchens objModel)
	{
		try
		{
			string commandText = "SELECT     KitchenID FROM         tblDefKitchens  WHERE KitchenName = @KitchenName  AND KitchenId <> @KitchenId";
			SqlParameter[] array = new SqlParameter[2]
			{
				SQLHelper.CreateParameter("@KitchenName", SqlDbType.NVarChar, objModel.KitchenName),
				SQLHelper.CreateParameter("@KitchenId", SqlDbType.Int, objModel.KitchenId)
			};
			using SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, array);
			if (!sqlDataReader.HasRows)
			{
				commandText = "SELECT    KitchenID  FROM         tblDefKitchens  WHERE KitchenCode = @KitchenCode  AND KitchenId <> @KitchenId";
				array[0] = SQLHelper.CreateParameter("@KitchenCode", SqlDbType.NVarChar, objModel.KitchenCode);
				array[1] = SQLHelper.CreateParameter("@KitchenId", SqlDbType.Int, objModel.KitchenId);
				using SqlDataReader sqlDataReader2 = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, array);
				if (sqlDataReader2.HasRows)
				{
					throw new Exception(global::Utility.Utility.gstrMsgDuplicateCode);
				}
			}
			else if (sqlDataReader.HasRows)
			{
				throw new Exception(global::Utility.Utility.gstrMsgDuplicateName);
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

	public void SaveDetail(Kitchens objmodel, SqlTransaction trans)
	{
		try
		{
			string commandText = "Insert into tblDefKitchenItems ([KitchenId], [ItemId], [IsActive],[SortOrder]) Values (@KitchenId, @ItemId, @IsActive, @SortOrder)";
			SqlParameter[] array = new SqlParameter[4]
			{
				SQLHelper.CreateParameter("@KitchenId", SqlDbType.Int, objmodel.KitchenId),
				SQLHelper.CreateParameter("@ItemId", SqlDbType.Int, null),
				SQLHelper.CreateParameter("@IsActive", SqlDbType.Bit, null),
				SQLHelper.CreateParameter("@SortOrder", SqlDbType.Int, null)
			};
			objmodel.ActivityLog.FormAction = "Save";
			objmodel.ActivityLog.LogRef = Conversions.ToString(objmodel.KitchenId);
			objmodel.ActivityLog.RefType = "Kitchen ID";
			objmodel.ActivityLog.SQLType = "Insert";
			objmodel.ActivityLog.TableName = "tblDefKitchenItems";
			foreach (KitchenItems kitchenItem in objmodel.KitchenItems)
			{
				array[1].Value = kitchenItem.ItemId;
				array[2].Value = Convert.ToByte(kitchenItem.IsActive);
				array[3].Value = kitchenItem.SortOrder;
				long RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, array, ref RecrodAffected);
				objmodel.ActivityLog.SQL = "Insert into tblDefKitchenItems ([KitchenId], [ItemId], [IsActive],[SortOrder]) Values (" + Conversions.ToString(objmodel.KitchenId) + "," + Conversions.ToString(kitchenItem.ItemId) + " ," + Conversions.ToString(Convert.ToByte(kitchenItem.IsActive)) + " ," + Conversions.ToString(kitchenItem.SortOrder) + " )";
				UtilityDAL.BuildSQLLog(objmodel.ActivityLog, trans);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public bool Update(Kitchens objModel)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string commandText = "UPDATE [tblDefKitchens] SET KitchenCode = @KitchenCode   ,KitchenName = @KitchenName     ,IsActive =@IsActive     ,SortOrder = @SortOrder     ,PrinterName = @PrinterName  ,NoOfCopies = @NoOfCopies WHERE KitchenID = @KitchID";
			SqlParameter[] commandParameters = new SqlParameter[7]
			{
				SQLHelper.CreateParameter("@KitchenCode", SqlDbType.NVarChar, objModel.KitchenCode),
				SQLHelper.CreateParameter("@KitchenName", SqlDbType.NVarChar, objModel.KitchenName),
				SQLHelper.CreateParameter("@IsActive", SqlDbType.Bit, Convert.ToByte(objModel.IsActive)),
				SQLHelper.CreateParameter("@SortOrder", SqlDbType.Int, objModel.SortOrder),
				SQLHelper.CreateParameter("@PrinterName", SqlDbType.NVarChar, objModel.PrinterName),
				SQLHelper.CreateParameter("@KitchID", SqlDbType.Int, objModel.KitchenId),
				SQLHelper.CreateParameter("@NoOfCopies", SqlDbType.Int, objModel.NoOfCopiesForKitchen)
			};
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, commandParameters, ref RecrodAffected);
			DeleteDetail(objModel, sqlTransaction);
			SaveDetail(objModel, sqlTransaction);
			objModel.ActivityLog.FormAction = "Update";
			objModel.ActivityLog.LogRef = Conversions.ToString(objModel.KitchenId);
			objModel.ActivityLog.RefType = "Kitchen ID";
			objModel.ActivityLog.SQLType = "Update";
			objModel.ActivityLog.TableName = "tblDefKitchens";
			objModel.ActivityLog.SQL = "UPDATE [tblDefKitchens] SET KitchenCode = '" + objModel.KitchenCode + "'   ,KitchenName = '" + objModel.KitchenName + "'     ,IsActive = " + Conversions.ToString(Convert.ToByte(objModel.IsActive)) + "   ,SortOrder = " + Conversions.ToString(objModel.SortOrder) + "    ,PrinterName = '" + objModel.PrinterName + "'     ,NoOfCopies = '" + Conversions.ToString(objModel.NoOfCopiesForKitchen) + "'  WHERE KitchID = " + Conversions.ToString(objModel.KitchenId) + "";
			UtilityDAL.BuildSQLLog(objModel.ActivityLog, sqlTransaction);
			UtilityDAL.BuildActivityLog(objModel.ActivityLog, sqlTransaction);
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

	private void DeleteDetail(Kitchens objModel, SqlTransaction trans)
	{
		try
		{
			string commandText = "Delete from tblDefKitchenItems where KitchenID = @KitchenID";
			SqlParameter[] commandParameters = new SqlParameter[1] { SQLHelper.CreateParameter("@KitchenID", SqlDbType.Int, objModel.KitchenId) };
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, commandParameters, ref RecrodAffected);
			objModel.ActivityLog.FormAction = "Delete";
			objModel.ActivityLog.LogRef = Conversions.ToString(objModel.KitchenId);
			objModel.ActivityLog.RefType = "Kitchen ID";
			objModel.ActivityLog.SQLType = "Delete";
			objModel.ActivityLog.TableName = "tblDefKitchenItems";
			objModel.ActivityLog.SQL = "Delete from tblDefKitchenItems where KitchenID = " + Conversions.ToString(objModel.KitchenId);
			UtilityDAL.BuildSQLLog(objModel.ActivityLog, trans);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public bool Add(Kitchens objModel)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string commandText = "Insert into tblDefKitchens (KitchenCode,KitchenName,IsActive,SortOrder,PrinterName,NoofCopies) Values (@KitchenCode, @KitchenName, @IsActive, @SortOrder, @PrinterName,@NoofCopies) Select Ident_Current('tblDefKitchens')";
			objModel.KitchenId = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, new SqlParameter[6]
			{
				SQLHelper.CreateParameter("@KitchenCode", SqlDbType.NVarChar, objModel.KitchenCode),
				SQLHelper.CreateParameter("@KitchenName", SqlDbType.NVarChar, objModel.KitchenName),
				SQLHelper.CreateParameter("@IsActive", SqlDbType.Bit, Convert.ToByte(objModel.IsActive)),
				SQLHelper.CreateParameter("@SortOrder", SqlDbType.Int, objModel.SortOrder),
				SQLHelper.CreateParameter("@PrinterName", SqlDbType.NVarChar, objModel.PrinterName),
				SQLHelper.CreateParameter("@NoofCopies", SqlDbType.NVarChar, objModel.NoOfCopiesForKitchen)
			}));
			if (objModel.KitchenItems.Count > 0)
			{
				SaveDetail(objModel, sqlTransaction);
			}
			objModel.ActivityLog.FormAction = "Add";
			objModel.ActivityLog.LogRef = Conversions.ToString(objModel.KitchenId);
			objModel.ActivityLog.RefType = "Kitchen ID";
			objModel.ActivityLog.SQLType = "Insert";
			objModel.ActivityLog.TableName = "tblDefKitchens";
			objModel.ActivityLog.SQL = "Insert into tblDefKitchens (KitchenCode,KitchenName,IsActive,SortOrder,PrinterName) Values ('" + objModel.KitchenCode + "','" + objModel.KitchenName + "'," + Conversions.ToString(Convert.ToByte(objModel.IsActive)) + "," + Conversions.ToString(objModel.SortOrder) + " , '" + objModel.PrinterName + "')";
			UtilityDAL.BuildSQLLog(objModel.ActivityLog, sqlTransaction);
			UtilityDAL.BuildActivityLog(objModel.ActivityLog, sqlTransaction);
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
}
