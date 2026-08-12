using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace DAL;
public class ChangePorductNoDal
{
	[DebuggerNonUserCode]
	public ChangePorductNoDal()
	{
	}

	public bool IsValidateForSave(ChangeProductNo objChangeProductNo)
	{
		checked
		{
			try
			{
				string text = objChangeProductNo.OldProductIdFrom;
				int num = 0;
				string commandText;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objChangeProductNo.ChangeType, "Single", TextCompare: true) == 0)
				{
					commandText = "select product_number from tblDefProducts WHERE (Product_number ='" + objChangeProductNo.OldProductIdFrom + "') order by product_number asc";
					using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
					{
						if (!sqlDataReader.HasRows)
						{
							throw new Exception("Source code does not exist");
						}
					}
					commandText = "select item_name from tblDefProducts WHERE (Product_number ='" + objChangeProductNo.NewProductIdFrom + "')";
					using (SqlDataReader sqlDataReader2 = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
					{
						if (sqlDataReader2.HasRows)
						{
							throw new Exception(global::Utility.Utility.gstrMsgDuplicateCode);
						}
					}
					return true;
				}
				commandText = "select product_number from tblDefProducts WHERE (Product_number BETWEEN '" + objChangeProductNo.OldProductIdFrom + "' AND '" + objChangeProductNo.OldProductIdTo + "') order by product_number asc";
				using (SqlDataReader sqlDataReader3 = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
				{
					if (!sqlDataReader3.HasRows)
					{
						throw new Exception("Source Range does not exist");
					}
					SystemConfigurationDAL systemConfigurationDAL = new SystemConfigurationDAL();
					if (Conversions.ToDouble(systemConfigurationDAL.GetByKey("product_code_datatype").ToString()) != 1.0)
					{
						while (sqlDataReader3.Read())
						{
							if (Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.NotObject(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(sqlDataReader3[0], text.PadLeft(objChangeProductNo.CodeLength, '0'), TextCompare: true))))
							{
								throw new Exception("Some codes do not exist in given range");
							}
							text = Conversions.ToString(Conversions.ToDouble(text) + 1.0);
							num++;
						}
						if ((double)(num - 1) != Conversion.Val(objChangeProductNo.OldProductIdTo) - Conversion.Val(objChangeProductNo.OldProductIdFrom))
						{
							throw new Exception("Some codes do not exist in given range");
						}
					}
				}
				commandText = "select item_name from tblDefProducts WHERE (Product_number BETWEEN '" + objChangeProductNo.NewProductIdFrom + "' AND '" + objChangeProductNo.NewProductIdTo + "')";
				using (SqlDataReader sqlDataReader4 = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
				{
					if (sqlDataReader4.HasRows)
					{
						throw new Exception(global::Utility.Utility.gstrMsgDuplicateCode);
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
	}

	/// <summary>
	/// </summary>
	/// <param name="objChangeProductNo"></param>
	/// <returns></returns>
	/// <remarks></remarks>
	public bool IsValidateForDelete(ChangeProductNo objChangeProductNo)
	{
		bool result = default(bool);
		return result;
	}

	public bool Add(ChangeProductNo objChangeProductNo)
	{
		bool result = default(bool);
		return result;
	}

	/// <summary>
	/// </summary>
	/// <param name="objChangeProductNo"></param>
	/// <returns></returns>
	/// <remarks></remarks>
	public bool Update(ChangeProductNo objChangeProductNo)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objChangeProductNo.OldProductIdFrom.ToUpper(), global::Utility.Utility.GetSystemConfigurationValue("FBRPOSServiceFeeItem").ToUpper(), TextCompare: true) == 0)
			{
				string text = "UPDATE tblRCMSConfiguration SET  config_value = '" + objChangeProductNo.NewProductIdFrom + "'  WHERE config_name = 'FBRPOSServiceFeeItem'";
				long RecrodAffected = 0L;
				Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected));
				objChangeProductNo.ActivityLog.SQLType = "Update";
				objChangeProductNo.ActivityLog.TableName = "tblRCMSConfiguration";
				objChangeProductNo.ActivityLog.SQL = text;
				objChangeProductNo.ActivityLog.ShopID = -1;
				UtilityDAL.BuildSQLLog(objChangeProductNo.ActivityLog, sqlTransaction);
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objChangeProductNo.ChangeType, "Single", TextCompare: true) == 0)
			{
				string text2 = "Update tblDefProducts set  product_Number='" + objChangeProductNo.NewProductIdFrom + "' , Product_code='" + objChangeProductNo.NewProductIdFrom + "' where product_number='" + objChangeProductNo.OldProductIdFrom + "'";
				string commandText = text2;
				long RecrodAffected = 0L;
				Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected));
				objChangeProductNo.ActivityLog.SQLType = "UPDATE";
				objChangeProductNo.ActivityLog.TableName = "TblDefProducts";
				objChangeProductNo.ActivityLog.SQL = text2;
				UtilityDAL.BuildSQLLog(objChangeProductNo.ActivityLog, sqlTransaction);
				objChangeProductNo.ActivityLog.FormAction = "Update";
				objChangeProductNo.ActivityLog.RefType = "Product No";
				objChangeProductNo.ActivityLog.LogRef = objChangeProductNo.OldProductIdFrom;
				UtilityDAL.BuildActivityLog(objChangeProductNo.ActivityLog, sqlTransaction);
				text2 = "update tbldefproducts set  product_number='" + objChangeProductNo.NewProductIdFrom + "' , product_code='" + objChangeProductNo.NewProductIdFrom + "' where product_id=" + Conversions.ToString(objChangeProductNo.ProductID) + " and candela_client_id = " + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + "";
				objChangeProductNo.ActivityLog.SQLType = "Update";
				objChangeProductNo.ActivityLog.TableName = "tblDefProducts";
				objChangeProductNo.ActivityLog.SQL = text2;
				objChangeProductNo.ActivityLog.ShopID = -1;
				UtilityDAL.BuildSQLLogForWebstore(objChangeProductNo.ActivityLog, sqlTransaction);
			}
			else
			{
				string text3 = objChangeProductNo.OldProductIdFrom;
				string text4 = objChangeProductNo.NewProductIdFrom;
				while (Conversion.Val(text3) <= Conversion.Val(objChangeProductNo.OldProductIdTo))
				{
					string text5 = "Update tblDefProducts set  product_Number='" + text4.PadLeft(objChangeProductNo.CodeLength, '0') + "' , Product_code='" + text4.PadLeft(objChangeProductNo.CodeLength, '0') + "' where product_number='" + text3.PadLeft(objChangeProductNo.CodeLength, '0') + "'";
					string commandText2 = text5;
					long RecrodAffected = 0L;
					Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected));
					objChangeProductNo.ActivityLog.SQLType = "UPDATE";
					objChangeProductNo.ActivityLog.TableName = "TblDefProducts";
					objChangeProductNo.ActivityLog.SQL = text5;
					UtilityDAL.BuildSQLLog(objChangeProductNo.ActivityLog, sqlTransaction);
					objChangeProductNo.ActivityLog.FormAction = "Update";
					objChangeProductNo.ActivityLog.RefType = "Product No";
					objChangeProductNo.ActivityLog.LogRef = text3.PadLeft(objChangeProductNo.CodeLength, '0');
					UtilityDAL.BuildActivityLog(objChangeProductNo.ActivityLog, sqlTransaction);
					text5 = "update tbldefproducts set  product_number='" + text4.PadLeft(objChangeProductNo.CodeLength, '0') + "' , Product_code='" + text4.PadLeft(objChangeProductNo.CodeLength, '0') + "' where product_number='" + text3.PadLeft(objChangeProductNo.CodeLength, '0') + "' and candela_client_id = " + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + "";
					objChangeProductNo.ActivityLog.SQLType = "Update";
					objChangeProductNo.ActivityLog.TableName = "tblDefProducts";
					objChangeProductNo.ActivityLog.SQL = text5;
					objChangeProductNo.ActivityLog.ShopID = -1;
					UtilityDAL.BuildSQLLogForWebstore(objChangeProductNo.ActivityLog, sqlTransaction);
					text3 = Conversions.ToString(Conversions.ToDouble(text3) + 1.0);
					text4 = Conversions.ToString(Conversions.ToDouble(text4) + 1.0);
				}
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

	public bool Deleted(ChangeProductNo objChangeProductNo)
	{
		bool result = default(bool);
		return result;
	}

	/// <summary>
	/// </summary>
	/// <returns></returns>
	/// <remarks></remarks>
	public DataTable GetAll(string strCondition = "")
	{
		DataTable result = default(DataTable);
		return result;
	}
}
