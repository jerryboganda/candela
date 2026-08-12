using System;
using System.Data;
using System.Data.SqlClient;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace DAL;
public class LineItemDAL
{
	private bool strPOSLineItem_in_Personal;

	public LineItemDAL()
	{
		strPOSLineItem_in_Personal = false;
	}

	public bool IsValidateForSave(LineItem objLineItem)
	{
		try
		{
			string commandText = "SELECT  line_item_id, field_name, field_code, product_code, sort_order, comments, readonly FROM   tblDefLineItems  WHERE field_name = N'" + objLineItem.LineItemName.Replace("'", "''") + "' AND line_item_id <> '" + Conversions.ToString(objLineItem.LineItemID) + "'";
			using SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			if (!sqlDataReader.HasRows)
			{
				commandText = "SELECT   line_item_id, field_name, field_code, product_code, sort_order, comments, readonly FROM   tblDefLineItems  WHERE Product_code = N'" + objLineItem.ProductCode.Replace("'", "''") + "'  AND line_item_id <> '" + Conversions.ToString(objLineItem.LineItemID) + "'";
				using SqlDataReader sqlDataReader2 = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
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

	/// <summary>
	/// </summary>
	/// <param name="objLineItem"></param>
	/// <returns></returns>
	/// <remarks></remarks>
	public bool IsValidateForDelete(LineItem objLineItem)
	{
		try
		{
			string commandText = "SELECT     *   FROM   tblDefAgeGroups  WHERE line_item_id = '" + Conversions.ToString(objLineItem.LineItemID) + "'";
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader.HasRows)
				{
					throw new Exception(global::Utility.Utility.gstrMsgDependentRecordExist + " (tblDefAgeGroups)");
				}
			}
			commandText = "SELECT     *   FROM  tblDefCategory  WHERE line_item_id = '" + Conversions.ToString(objLineItem.LineItemID) + "'";
			using (SqlDataReader sqlDataReader2 = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader2.HasRows)
				{
					throw new Exception(global::Utility.Utility.gstrMsgDependentRecordExist + " (tblDefCategory)");
				}
			}
			commandText = "SELECT     *   FROM tblDefCombinitions  WHERE line_item_id = '" + Conversions.ToString(objLineItem.LineItemID) + "' AND sort_order <> 999";
			using (SqlDataReader sqlDataReader3 = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader3.HasRows)
				{
					throw new Exception(global::Utility.Utility.gstrMsgDependentRecordExist + " (tblDefCombinations)");
				}
			}
			commandText = "SELECT     *   FROM tblDefPackagingCodes  WHERE line_item_id = '" + Conversions.ToString(objLineItem.LineItemID) + "'";
			using (SqlDataReader sqlDataReader4 = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader4.HasRows)
				{
					throw new Exception(global::Utility.Utility.gstrMsgDependentRecordExist + " (tblDefPackagingCodes)");
				}
			}
			commandText = "SELECT     *   FROM tblDefProductGroups  WHERE line_item_id = '" + Conversions.ToString(objLineItem.LineItemID) + "'";
			using (SqlDataReader sqlDataReader5 = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader5.HasRows)
				{
					throw new Exception(global::Utility.Utility.gstrMsgDependentRecordExist + " (tblDefProductGroups)");
				}
			}
			commandText = "SELECT     *   FROM tblDefProducts  WHERE line_item_id = '" + Conversions.ToString(objLineItem.LineItemID) + "'";
			using (SqlDataReader sqlDataReader6 = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader6.HasRows)
				{
					throw new Exception(global::Utility.Utility.gstrMsgDependentRecordExist + " (tblDefProducts)");
				}
			}
			commandText = "SELECT     *   FROM tblDefSizes  WHERE line_item_id = '" + Conversions.ToString(objLineItem.LineItemID) + "' AND sort_order <> 999";
			using (SqlDataReader sqlDataReader7 = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader7.HasRows)
				{
					throw new Exception(global::Utility.Utility.gstrMsgDependentRecordExist + " (tblDefSizes)");
				}
			}
			commandText = "SELECT     *   FROM tblGLvoucherDetail  WHERE coa_detail_id = " + Conversions.ToString(objLineItem.GLAccountID);
			using (SqlDataReader sqlDataReader8 = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader8.HasRows)
				{
					throw new Exception(global::Utility.Utility.gstrMsgDependentRecordExist + " (tblGLvoucherDetail)");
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

	public bool IsValidateForUpdate(LineItem objLineItem)
	{
		try
		{
			string commandText = "SELECT     *   FROM tblGLvoucherDetail  WHERE coa_detail_id = " + Conversions.ToString(objLineItem.GLAccountID);
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader.HasRows)
				{
					throw new Exception(global::Utility.Utility.gstrMsgDependentRecordExist);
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

	public bool Add(LineItem objLineItem, SqlTransaction transaction = null, bool Auto = false)
	{
		SqlConnection sqlConnection;
		SqlTransaction sqlTransaction;
		if (transaction == null)
		{
			sqlConnection = new SqlConnection(SQLHelper.CON_STR);
			sqlConnection.Open();
			sqlTransaction = sqlConnection.BeginTransaction();
		}
		else
		{
			sqlConnection = transaction.Connection;
			sqlTransaction = transaction;
		}
		try
		{
			string empty = string.Empty;
			string empty2 = string.Empty;
			if (Auto)
			{
				empty = global::Utility.Utility.GetSystemConfigurationValue("integrated_with_gl", BackEnd: true);
				empty2 = global::Utility.Utility.GetSystemConfigurationValue("POS_Based_LineItem", BackEnd: true);
			}
			else
			{
				empty = global::Utility.Utility.GetSystemConfigurationValue("integrated_with_gl");
				empty2 = global::Utility.Utility.GetSystemConfigurationValue("POS_Based_LineItem");
			}
			string commandText = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(empty, "f"), "1", TextCompare: true) != 0) ? Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("INSERT INTO TblDefLineItems ( field_name, field_code, product_code, sort_order, comments, readonly, isAssortmentEnabled,IsOneLoadLineItem ,IsLoyalityClubItem, EnteredBy, EnteredDate, IsAllowDecimal,IsJewelleryDepertment,IsServiceLineItem)  VALUES ( N'" + objLineItem.LineItemName.Trim().Replace("'", "''"), "', N'"), objLineItem.LineItemCode.Trim().Replace("'", "''")), "', '"), objLineItem.ProductCode.Trim().Replace("'", "''")), "', '"), Conversions.ToString(objLineItem.SortOrder)), "', N'"), objLineItem.Comments.Trim().Replace("'", "''")), "', '"), Interaction.IIf(objLineItem.IsReadOnly != null, "ReadOnly", "")), "',"), Interaction.IIf(objLineItem.WithSizeAndColor, 1, 0)), ","), Interaction.IIf(objLineItem.isOneLoadLineItem, 1, 0)), " ,'True',"), objLineItem.EnteredBy), ", GetDate(), "), Interaction.IIf(objLineItem.AllowDecimal, 1, 0)), ","), Interaction.IIf(objLineItem.IsJewelleryDepertment, 1, 0)), ","), Interaction.IIf(objLineItem.IsServiceLineItem, 1, 0)), ") Select Ident_Current('TblDefLineItems')")) : Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("INSERT INTO TblDefLineItems ( field_name, field_code, product_code, sort_order, comments, readonly, gl_acc_lineitem, isAssortmentEnabled, IsOneLoadLineItem ,IsLoyalityClubItem, EnteredBy, EnteredDate, IsAllowDecimal,IsJewelleryDepertment,IsServiceLineItem)  VALUES ( N'" + objLineItem.LineItemName.Trim().Replace("'", "''"), "', N'"), objLineItem.LineItemCode.Trim().Replace("'", "''")), "', '"), objLineItem.ProductCode.Trim().Replace("'", "''")), "', '"), Conversions.ToString(objLineItem.SortOrder)), "', N'"), objLineItem.Comments.Trim().Replace("'", "''")), "', '"), Interaction.IIf(objLineItem.IsReadOnly != null, "ReadOnly", "")), "',"), objLineItem.GLAccountID), ","), Interaction.IIf(objLineItem.WithSizeAndColor, 1, 0)), ","), Interaction.IIf(objLineItem.isOneLoadLineItem, 1, 0)), " ,'True',"), objLineItem.EnteredBy), ", GetDate(), "), Interaction.IIf(objLineItem.AllowDecimal, 1, 0)), ","), Interaction.IIf(objLineItem.IsJewelleryDepertment, 1, 0)), ","), Interaction.IIf(objLineItem.IsServiceLineItem, 1, 0)), ") Select Ident_Current('TblDefLineItems')")));
			objLineItem.LineItemID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null)));
			commandText = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(empty, "f"), "1", TextCompare: true) != 0) ? Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("INSERT INTO TblDefLineItems (line_item_id, field_name, field_code, product_code, sort_order, comments, readonly, isAssortmentEnabled,IsOneLoadLineItem,IsLoyalityClubItem, EnteredBy, EnteredDate, IsAllowDecimal,IsJewelleryDepertment,IsServiceLineItem)  VALUES (" + Conversions.ToString(objLineItem.LineItemID), ", N'"), objLineItem.LineItemName.Trim().Replace("'", "''")), "', N'"), objLineItem.LineItemCode.Trim().Replace("'", "''")), "', '"), objLineItem.ProductCode.Trim().Replace("'", "''")), "', '"), Conversions.ToString(objLineItem.SortOrder)), "', N'"), objLineItem.Comments.Trim().Replace("'", "''")), "', '"), Interaction.IIf(objLineItem.IsReadOnly != null, "ReadOnly", "")), "',"), Interaction.IIf(objLineItem.WithSizeAndColor, 1, 0)), ","), Interaction.IIf(objLineItem.isOneLoadLineItem, 1, 0)), ",'True',"), objLineItem.EnteredBy), ", GetDate(), "), Interaction.IIf(objLineItem.AllowDecimal, 1, 0)), ","), Interaction.IIf(objLineItem.IsJewelleryDepertment, 1, 0)), ","), Interaction.IIf(objLineItem.IsServiceLineItem, 1, 0)), ")")) : Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("INSERT INTO TblDefLineItems ( line_item_id,field_name, field_code, product_code, sort_order, comments, readonly, gl_acc_lineitem, isAssortmentEnabled,IsOneLoadLineItem,IsLoyalityClubItem, EnteredBy, EnteredDate, IsAllowDecimal,IsJewelleryDepertment,IsServiceLineItem)  VALUES (" + Conversions.ToString(objLineItem.LineItemID), ", N'"), objLineItem.LineItemName.Trim().Replace("'", "''")), "', N'"), objLineItem.LineItemCode.Trim().Replace("'", "''")), "', '"), objLineItem.ProductCode.Trim().Replace("'", "''")), "', '"), Conversions.ToString(objLineItem.SortOrder)), "', N'"), objLineItem.Comments.Trim().Replace("'", "''")), "', '"), Interaction.IIf(objLineItem.IsReadOnly != null, "ReadOnly", "")), "',"), objLineItem.GLAccountID), ","), Interaction.IIf(objLineItem.WithSizeAndColor, 1, 0)), ","), Interaction.IIf(objLineItem.isOneLoadLineItem, 1, 0)), ",'True',"), objLineItem.EnteredBy), ", GetDate(), "), Interaction.IIf(objLineItem.AllowDecimal, 1, 0)), ","), Interaction.IIf(objLineItem.IsJewelleryDepertment, 1, 0)), ","), Interaction.IIf(objLineItem.IsServiceLineItem, 1, 0)), ")")));
			objLineItem.ActivityLog.SQLType = "INSERT";
			objLineItem.ActivityLog.TableName = "TblDefLineItems";
			objLineItem.ActivityLog.SQL = commandText;
			objLineItem.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objLineItem.ActivityLog, sqlTransaction);
			commandText = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(empty, "f"), "1", TextCompare: true) != 0) ? Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("insert into tbldeflineitems (line_item_id, field_name, field_code, product_code, sort_order, comments, readonly, isassortmentEnabled,candela_client_id,IsJewelleryDepertment,IsServiceLineItem)  VALUES (" + Conversions.ToString(objLineItem.LineItemID), ", '"), objLineItem.LineItemName.Trim().Replace("'", "\\'")), "', '"), objLineItem.LineItemCode.Trim().Replace("'", "\\'")), "', '"), objLineItem.ProductCode.Trim().Replace("'", "\\'")), "', '"), Conversions.ToString(objLineItem.SortOrder)), "', '"), objLineItem.Comments.Trim().Replace("'", "\\'")), "', '"), Interaction.IIf(objLineItem.IsReadOnly != null, "ReadOnly", "")), "',"), Interaction.IIf(objLineItem.WithSizeAndColor, 1, 0)), ","), global::Utility.Utility.gintWebStoreID), ","), Interaction.IIf(objLineItem.IsJewelleryDepertment, 1, 0)), ","), Interaction.IIf(objLineItem.IsServiceLineItem, 1, 0)), " )")) : Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("insert into tbldeflineitems ( line_item_id,field_name, field_code, product_code, sort_order, comments, readonly, gl_acc_lineitem, isassortmentenabled,isoneloadlineitem,isloyalityclubitem, enteredby, entereddate, candela_client_id,IsJewelleryDepertment,IsServiceLineItem)  values (" + Conversions.ToString(objLineItem.LineItemID), ", '"), objLineItem.LineItemName.Trim().Replace("'", "\\'")), "', '"), objLineItem.LineItemCode.Trim().Replace("'", "\\'")), "', '"), objLineItem.ProductCode.Trim().Replace("'", "\\'")), "', '"), Conversions.ToString(objLineItem.SortOrder)), "', '"), objLineItem.Comments.Trim().Replace("'", "\\'")), "', '"), Interaction.IIf(objLineItem.IsReadOnly != null, "readonly", "")), "',"), objLineItem.GLAccountID), ","), Interaction.IIf(objLineItem.WithSizeAndColor, 1, 0)), ","), Interaction.IIf(objLineItem.isOneLoadLineItem, 1, 0)), ",'true',"), objLineItem.EnteredBy), ",now(),"), global::Utility.Utility.gintWebStoreID), ","), Interaction.IIf(objLineItem.IsJewelleryDepertment, 1, 0)), ","), Interaction.IIf(objLineItem.IsServiceLineItem, 1, 0)), ")")));
			objLineItem.ActivityLog.SQLType = "INSERT";
			objLineItem.ActivityLog.TableName = "TblDefLineItems";
			objLineItem.ActivityLog.SQL = commandText;
			objLineItem.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLogForWebstore(objLineItem.ActivityLog, sqlTransaction);
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(empty2, "True", TextCompare: true) == 0)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(empty, "f"), "1", TextCompare: true) != 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objLineItem.Comments, "", TextCompare: true) != 0)
				{
					objLineItem.Comments = Strings.Replace(objLineItem.Comments, objLineItem.Comments.Substring(0, 2), Conversions.ToString(objLineItem.LineItemID), 1, -1, CompareMethod.Text);
				}
				string text = "UPDATE TblDefLineItems SET  comments = N'" + objLineItem.Comments.Trim().Replace("'", "''") + "'   Where line_item_id = " + Conversions.ToString(objLineItem.LineItemID) + " ";
				SqlTransaction trans = sqlTransaction;
				string commandText2 = text;
				long RecrodAffected = 0L;
				Convert.ToInt32(SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText2, null, ref RecrodAffected));
				objLineItem.ActivityLog.SQLType = "UPDATE";
				objLineItem.ActivityLog.TableName = "TblDefLineItems";
				objLineItem.ActivityLog.SQL = text;
				objLineItem.ActivityLog.ShopID = -1;
				UtilityDAL.BuildSQLLog(objLineItem.ActivityLog, sqlTransaction);
				text = "update tbldeflineitems set  comments = '" + objLineItem.Comments.Trim().Replace("'", "\\'") + "'   where line_item_id = " + Conversions.ToString(objLineItem.LineItemID) + " and candela_client_id = " + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + "  ";
				objLineItem.ActivityLog.SQLType = "UPDATE";
				objLineItem.ActivityLog.TableName = "TblDefLineItems";
				objLineItem.ActivityLog.SQL = text;
				objLineItem.ActivityLog.ShopID = -1;
				UtilityDAL.BuildSQLLogForWebstore(objLineItem.ActivityLog, sqlTransaction);
			}
			commandText = "INSERT INTO tblDefSizes(line_item_id, field_name, field_code, sort_order, comments, readonly)VALUES(" + Conversions.ToString(objLineItem.LineItemID) + ", 'Default', '999', '999', '', 'READONLY') Select Ident_Current('tblDefSizes')";
			int num = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null)));
			commandText = "INSERT INTO tblDefSizes(size_id,line_item_id, field_name, field_code, sort_order, comments, readonly)VALUES(" + Conversions.ToString(num) + "," + Conversions.ToString(objLineItem.LineItemID) + ", 'Default', '999', '999', '', 'READONLY')";
			objLineItem.ActivityLog.SQLType = "INSERT";
			objLineItem.ActivityLog.TableName = "tblDefSizes";
			objLineItem.ActivityLog.SQL = commandText;
			objLineItem.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objLineItem.ActivityLog, sqlTransaction);
			commandText = "insert into tbldefsizes(size_id,line_item_id, field_name, field_code, sort_order, comments, readonly,candela_client_id)values(" + Conversions.ToString(num) + "," + Conversions.ToString(objLineItem.LineItemID) + ", 'Default', '999', '999', '', 'READONLY'," + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + ")";
			objLineItem.ActivityLog.SQLType = "INSERT";
			objLineItem.ActivityLog.TableName = "tblDefSizes";
			objLineItem.ActivityLog.SQL = commandText;
			objLineItem.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLogForWebstore(objLineItem.ActivityLog, sqlTransaction);
			commandText = "INSERT INTO tblDefCombinitions(line_item_id, field_name, field_code, sort_order, comments, readonly)VALUES(" + Conversions.ToString(objLineItem.LineItemID) + ", 'Default', '999', '999', '', 'READONLY') Select Ident_Current('tblDefCombinitions')";
			int num2 = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null)));
			commandText = "INSERT INTO tblDefCombinitions(combinition_id,line_item_id, field_name, field_code, sort_order, comments, readonly)VALUES(" + Conversions.ToString(num2) + "," + Conversions.ToString(objLineItem.LineItemID) + ", 'Default', '999', '999', '', 'READONLY')";
			objLineItem.ActivityLog.SQLType = "INSERT";
			objLineItem.ActivityLog.TableName = "tblDefCombinitions";
			objLineItem.ActivityLog.SQL = commandText;
			objLineItem.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objLineItem.ActivityLog, sqlTransaction);
			commandText = "insert into tbldefcombinitions(combinition_id,line_item_id, field_name, field_code, sort_order, comments, readonly,candela_client_id)values(" + Conversions.ToString(num2) + "," + Conversions.ToString(objLineItem.LineItemID) + ", 'Default', '999', '999', '', 'READONLY'," + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + ")";
			objLineItem.ActivityLog.SQLType = "INSERT";
			objLineItem.ActivityLog.TableName = "tblDefCombinitions";
			objLineItem.ActivityLog.SQL = commandText;
			objLineItem.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLogForWebstore(objLineItem.ActivityLog, sqlTransaction);
			objLineItem.ActivityLog.FormAction = "Save";
			objLineItem.ActivityLog.LogRef = Conversions.ToString(objLineItem.LineItemID);
			objLineItem.ActivityLog.RefType = "Line Item ID";
			UtilityDAL.BuildActivityLog(objLineItem.ActivityLog, sqlTransaction);
			if (transaction == null)
			{
				sqlTransaction.Commit();
			}
			return true;
		}
		catch (SqlException ex)
		{
			ProjectData.SetProjectError(ex);
			SqlException ex2 = ex;
			if (transaction == null)
			{
				sqlTransaction.Rollback();
			}
			throw ex2;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			if (transaction == null)
			{
				sqlTransaction.Rollback();
			}
			throw ex4;
		}
		finally
		{
			if (transaction == null)
			{
				sqlConnection.Close();
			}
		}
	}

	public bool Update(LineItem objLineItem, SqlTransaction transaction = null)
	{
		SqlConnection sqlConnection;
		SqlTransaction sqlTransaction;
		if (transaction == null)
		{
			sqlConnection = new SqlConnection(SQLHelper.CON_STR);
			sqlConnection.Open();
			sqlTransaction = sqlConnection.BeginTransaction();
		}
		else
		{
			sqlConnection = transaction.Connection;
			sqlTransaction = transaction;
		}
		try
		{
			string text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("UPDATE TblDefLineItems SET  field_name = N'" + objLineItem.LineItemName.Trim().Replace("'", "''"), "', "), " field_code = N'"), objLineItem.LineItemCode.Trim().Replace("'", "''")), "', "), " product_code = '"), objLineItem.ProductCode.Trim().Replace("'", "''")), "', "), " sort_order = '"), Conversions.ToString(objLineItem.SortOrder)), "',  "), " comments = N'"), objLineItem.Comments.Trim().Replace("'", "''")), "',  "), " readonly = '"), Interaction.IIf(objLineItem.IsReadOnly != null, "ReadOnly", "")), "', "), " IsAssortmentEnabled = "), Interaction.IIf(objLineItem.WithSizeAndColor, 1, 0)), ","), " EditedBy= "), objLineItem.EditedBy), ", "), " EditedDate= GetDate(), "), " IsAllowDecimal= "), Interaction.IIf(objLineItem.AllowDecimal, 1, 0)), ","), " IsJewelleryDepertment= "), Interaction.IIf(objLineItem.IsJewelleryDepertment, 1, 0)), " "), " ,IsServiceLineItem= "), Interaction.IIf(objLineItem.IsServiceLineItem, 1, 0)), " "));
			text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text + " , IsOneLoadLineItem = ", Interaction.IIf(objLineItem.isOneLoadLineItem, 1, 0)), " "));
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("integrated_with_gl"), "f"), "1", TextCompare: true) == 0)
			{
				text = text + ",  gl_acc_lineitem = " + Conversions.ToString(objLineItem.GLAccountID);
			}
			text = text + " WHERE line_item_id = " + Conversions.ToString(objLineItem.LineItemID);
			SqlTransaction trans = sqlTransaction;
			string commandText = text;
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected));
			objLineItem.ActivityLog.SQLType = "UPDATE";
			objLineItem.ActivityLog.TableName = "TblDefLineItems";
			objLineItem.ActivityLog.SQL = text;
			objLineItem.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objLineItem.ActivityLog, sqlTransaction);
			text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("update tbldeflineitems set  field_name = '" + objLineItem.LineItemName.Trim().Replace("'", "\\'"), "', "), " field_code = '"), objLineItem.LineItemCode.Trim().Replace("'", "\\'")), "', "), " product_code = '"), objLineItem.ProductCode.Trim().Replace("'", "\\'")), "', "), " sort_order = '"), Conversions.ToString(objLineItem.SortOrder)), "',  "), " comments = '"), objLineItem.Comments.Trim().Replace("'", "\\'")), "',  "), " readonly = '"), Interaction.IIf(objLineItem.IsReadOnly != null, "ReadOnly", "")), "', "), " isassortmentenabled = "), Interaction.IIf(objLineItem.WithSizeAndColor, 1, 0)), ","), " IsJewelleryDepertment= "), Interaction.IIf(objLineItem.IsJewelleryDepertment, 1, 0)), " "), " ,IsServiceLineItem= "), Interaction.IIf(objLineItem.IsServiceLineItem, 1, 0)), " "));
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("integrated_with_gl"), "f"), "1", TextCompare: true) == 0)
			{
				text = text + ",  gl_acc_lineitem = " + Conversions.ToString(objLineItem.GLAccountID);
			}
			text = text + " where line_item_id = " + Conversions.ToString(objLineItem.LineItemID) + " and candela_client_id = " + Conversions.ToString(global::Utility.Utility.gintWebStoreID);
			objLineItem.ActivityLog.SQLType = "UPDATE";
			objLineItem.ActivityLog.TableName = "TblDefLineItems";
			objLineItem.ActivityLog.SQL = text;
			objLineItem.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLogForWebstore(objLineItem.ActivityLog, sqlTransaction);
			objLineItem.ActivityLog.FormAction = "Update";
			objLineItem.ActivityLog.LogRef = Conversions.ToString(objLineItem.LineItemID);
			objLineItem.ActivityLog.RefType = "Line Item ID";
			UtilityDAL.BuildActivityLog(objLineItem.ActivityLog, sqlTransaction);
			if (transaction == null)
			{
				sqlTransaction.Commit();
			}
			return true;
		}
		catch (SqlException ex)
		{
			ProjectData.SetProjectError(ex);
			SqlException ex2 = ex;
			if (transaction == null)
			{
				sqlTransaction.Rollback();
			}
			throw ex2;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			if (transaction == null)
			{
				sqlTransaction.Rollback();
			}
			throw ex4;
		}
		finally
		{
			if (transaction == null)
			{
				sqlConnection.Close();
			}
		}
	}

	public bool Deleted(LineItem objLineItem)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "DELETE FROM TblDefSizes  WHERE line_item_id = " + Conversions.ToString(objLineItem.LineItemID);
			string commandText = text;
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected));
			objLineItem.ActivityLog.SQLType = "DELETE";
			objLineItem.ActivityLog.TableName = "TblDefSizes";
			objLineItem.ActivityLog.SQL = text;
			objLineItem.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objLineItem.ActivityLog, sqlTransaction);
			text = "delete from tbldefsizes  where line_item_id = " + Conversions.ToString(objLineItem.LineItemID) + " and  candela_client_id = " + Conversions.ToString(global::Utility.Utility.gintWebStoreID);
			objLineItem.ActivityLog.SQLType = "DELETE";
			objLineItem.ActivityLog.TableName = "TblDefSizes";
			objLineItem.ActivityLog.SQL = text;
			objLineItem.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLogForWebstore(objLineItem.ActivityLog, sqlTransaction);
			text = "DELETE FROM TblDefCombinitions  WHERE line_item_id = " + Conversions.ToString(objLineItem.LineItemID);
			string commandText2 = text;
			RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected));
			objLineItem.ActivityLog.SQLType = "DELETE";
			objLineItem.ActivityLog.TableName = "TblDefCombinitions";
			objLineItem.ActivityLog.SQL = text;
			objLineItem.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objLineItem.ActivityLog, sqlTransaction);
			text = "delete from tbldefcombinitions  where line_item_id = " + Conversions.ToString(objLineItem.LineItemID) + " and  candela_client_id=" + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + " ";
			objLineItem.ActivityLog.SQLType = "DELETE";
			objLineItem.ActivityLog.TableName = "TblDefCombinitions";
			objLineItem.ActivityLog.SQL = text;
			objLineItem.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLogForWebstore(objLineItem.ActivityLog, sqlTransaction);
			text = "DELETE FROM TblDefLineItems  WHERE line_item_id = " + Conversions.ToString(objLineItem.LineItemID);
			string commandText3 = text;
			RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText3, null, ref RecrodAffected));
			objLineItem.ActivityLog.SQLType = "DELETE";
			objLineItem.ActivityLog.TableName = "TblDefLineItems";
			objLineItem.ActivityLog.SQL = text;
			objLineItem.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objLineItem.ActivityLog, sqlTransaction);
			text = "delete from tbldeflineitems  where line_item_id = " + Conversions.ToString(objLineItem.LineItemID) + " and  candela_client_id = " + Conversions.ToString(global::Utility.Utility.gintWebStoreID);
			objLineItem.ActivityLog.SQLType = "DELETE";
			objLineItem.ActivityLog.TableName = "TblDefLineItems";
			objLineItem.ActivityLog.SQL = text;
			objLineItem.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLogForWebstore(objLineItem.ActivityLog, sqlTransaction);
			objLineItem.ActivityLog.FormAction = "Delete";
			objLineItem.ActivityLog.LogRef = Conversions.ToString(objLineItem.LineItemID);
			objLineItem.ActivityLog.RefType = "Line Item ID";
			UtilityDAL.BuildActivityLog(objLineItem.ActivityLog, sqlTransaction);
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

	/// <summary>
	/// </summary>
	/// <returns></returns>
	/// <remarks></remarks>
	private string GetPOSBaseLineItemIDs()
	{
		string text = "";
		text = " Declare @POSID varchar(10)";
		text += " declare @LineItemIDs varchar(500) ";
		text += " Declare @comments varchar(500) ";
		text += " declare @lineitemid numeric(10,0) ";
		text += " declare @idx numeric(10,0) ";
		text += " set @Idx = 0 ";
		text += " set @LineItemIDs = '' ";
		text = text + " set @POSID = '," + Conversions.ToString(global::Utility.Utility.gObjComputerID) + ",' ";
		text += " declare myC cursor for ";
		text += " select line_item_id, comments from tbldeflineitems ";
		text += " open myc";
		text += " fetch next from myc into @lineitemid, @Comments ";
		text += " while @@Fetch_status = 0";
		text += " begin ";
		text += " if len(@comments) > 0";
		text += " Begin ";
		text += "\t select @idx = charindex(@POSID, @Comments)";
		text += "\tIF @Idx <> 0";
		text += " Begin ";
		text += "\tset @LineItemIDs = @LineItemIDs + ',' + convert(varchar, @LineItemID)";
		text += " End";
		text += " End";
		text += " fetch next from myc into @lineitemid, @Comments ";
		text += "  End ";
		text += " close myc";
		text += " deallocate myc";
		text += " select substring(@LineItemIDs,2, len(@LineItemIDs))";
		DataRow dataRow = new DALReports().ReturnDataRow(text);
		return dataRow[0].ToString();
	}

	public DataTable GetAll(string strCondition = "", int intShopID = 0, string LoggedInUserType = "1", string strLineItemIDCriteria = "")
	{
		try
		{
			string text = "0";
			try
			{
				string systemConfigurationValue = global::Utility.Utility.GetSystemConfigurationValue("OnlineRegistrationKey");
				string str = global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("POSBaseLineItem"), "f");
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Right(str, 5), Strings.Right(systemConfigurationValue, 5), TextCompare: true) == 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Left(str, 1), "1", TextCompare: true) == 0)
				{
					strPOSLineItem_in_Personal = true;
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				strPOSLineItem_in_Personal = false;
				ProjectData.ClearProjectError();
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("POS_Based_LineItem"), "True", TextCompare: true) == 0)
			{
				string value = global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f");
				if ((Conversions.ToDouble(value) != 1.0) | strPOSLineItem_in_Personal)
				{
					global::Utility.Utility.strPOSLineItemIDs = GetPOSBaseLineItemIDs();
				}
			}
			string commandText;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(LoggedInUserType, "1", TextCompare: true) != 0)
			{
				commandText = "select config_value from tblShopConfiguration where config_name = 'Shop_Line_Items' and shop_id = " + Conversions.ToString(intShopID);
				text = Conversions.ToString(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null));
			}
			text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text, Interaction.IIf(Information.IsNothing(text) | Information.IsDBNull(text) | Information.IsNothing(global::Utility.Utility.strPOSLineItemIDs) | Information.IsDBNull(global::Utility.Utility.strPOSLineItemIDs) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.strPOSLineItemIDs, "", TextCompare: true) == 0), "", ",")), global::Utility.Utility.strPOSLineItemIDs));
			commandText = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("integrated_with_gl"), "f"), "1", TextCompare: true) != 0) ? Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("SELECT  line_item_id AS [Line Item ID] , field_name AS [Line Item Name], field_code AS [Line Item Code], product_code AS [Product Code], sort_order AS [Sort Order], tblDefLineItems.comments AS Comments, readonly AS [Read Only], 0 AS [GL Account ID], '' AS [GL Account Code], '' AS [GL Account Title], isAssortmentEnabled as [With Size color],isnull(IsOneLoadLineItem,0) as [OneLoad Line Item],  IsAllowDecimal as [Allow Decimal],  EnteredUser.user_name AS [Entered By],EnteredDate,EditedUser.user_name AS [Edited By],EditedDate,IsJewelleryDepertment, isnull(IsServiceLineItem,0) as IsServiceLineItem  FROM  tblDefLineItems  LEFT OUTER JOIN tblsecurityuser EnteredUser on EnteredUser.user_id = tblDefLineItems.enteredby  LEFT OUTER JOIN tblsecurityuser EditedUser on EditedUser.user_id = tblDefLineItems.editedby  Where 1=1 ", Interaction.IIf(strLineItemIDCriteria.Length > 0, " AND line_item_id IN (" + strLineItemIDCriteria + ")", "")), ""), Interaction.IIf(Information.IsNothing(text) | Information.IsDBNull(text) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, "", TextCompare: true) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, "0", TextCompare: true) == 0), "", Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" and line_item_id in (", Interaction.IIf(Information.IsNothing(text) | Information.IsDBNull(text), 0, text)), ")"))), " ORDER BY  [Sort Order] , [Line Item Name]")) : Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("SELECT  line_item_id AS [Line Item ID] , field_name AS [Line Item Name], field_code AS [Line Item Code], product_code AS [Product Code], sort_order AS [Sort Order], tblDefLineItems.comments AS Comments, readonly AS [Read Only], coa_detail_id AS [GL Account ID], detail_code AS [GL Account Code], detail_title AS [GL Account Title], isAssortmentEnabled as [With Size color],isnull(IsOneLoadLineItem,0) as [OneLoad Line Item],  IsAllowDecimal as [Allow Decimal],  EnteredUser.user_name AS [Entered By],EnteredDate,EditedUser.user_name AS [Edited By],EditedDate,IsJewelleryDepertment,isnull(IsServiceLineItem,0) as IsServiceLineItem  FROM  tblDefLineItems LEFT OUTER JOIN tblGlCOAMainSubSubDetail ON tblDefLineItems.gl_acc_LineItem = tblGlCOAMainSubSubDetail.coa_detail_id  LEFT OUTER JOIN tblsecurityuser EnteredUser on EnteredUser.user_id = tblDefLineItems.enteredby  LEFT OUTER JOIN tblsecurityuser EditedUser on EditedUser.user_id = tblDefLineItems.editedby  WHERE 1=1", Interaction.IIf(strLineItemIDCriteria.Length > 0, " AND line_item_id IN (" + strLineItemIDCriteria + ")", "")), ""), Interaction.IIf(Information.IsNothing(text) | Information.IsDBNull(text) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, "0", TextCompare: true) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, "", TextCompare: true) == 0), "", Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" and line_item_id in (", Interaction.IIf(Information.IsNothing(text) | Information.IsDBNull(text), 0, text)), ")"))), " ORDER BY  [Sort Order] , [Line Item Name]")));
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(commandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetLineItemList.ToString());
			sqlDataAdapter.Fill(dataTable);
			return dataTable;
		}
		catch (SqlException ex3)
		{
			ProjectData.SetProjectError(ex3);
			SqlException ex4 = ex3;
			throw ex4;
		}
		catch (Exception ex5)
		{
			ProjectData.SetProjectError(ex5);
			Exception ex6 = ex5;
			throw ex6;
		}
		finally
		{
			SqlDataAdapter sqlDataAdapter = null;
		}
	}

	public static bool LineItemTypeCanbeChanged(int intLineItemID)
	{
		try
		{
			string selectCommandText = "SELECT product_Id FROM tblDefProducts WHERE Line_item_id = " + Conversions.ToString(intLineItemID);
			string selectCommandText2 = "SELECT COUNT(*) AS SizeCount FROM tblDefSizes WHERE Line_item_id = " + Conversions.ToString(intLineItemID);
			string selectCommandText3 = "SELECT COUNT(*) AS CombinationCount FROM tblDefCombinitions WHERE Line_item_id = " + Conversions.ToString(intLineItemID);
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			SqlDataAdapter sqlDataAdapter2 = new SqlDataAdapter(selectCommandText2, SQLHelper.CON_STR);
			SqlDataAdapter sqlDataAdapter3 = new SqlDataAdapter(selectCommandText3, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetLineItemList.ToString());
			DataTable dataTable2 = new DataTable();
			DataTable dataTable3 = new DataTable();
			sqlDataAdapter.Fill(dataTable);
			sqlDataAdapter2.Fill(dataTable2);
			sqlDataAdapter3.Fill(dataTable3);
			int num = Conversions.ToInteger(dataTable2.Rows[0]["SizeCount"]);
			int num2 = Conversions.ToInteger(dataTable3.Rows[0]["CombinationCount"]);
			if ((dataTable.Rows.Count > 0) | Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("Product_Code_Only")))
			{
				return false;
			}
			if ((num > 1) | (num2 > 1))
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
			SqlDataAdapter sqlDataAdapter = null;
			SqlDataAdapter sqlDataAdapter2 = null;
			SqlDataAdapter sqlDataAdapter3 = null;
		}
	}

	public bool DeleteLineItemcomments()
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		LineItem lineItem = new LineItem();
		try
		{
			string text = "UPDATE tblDefLineItems SET comments = N'' where comments is not Null or comments <> '' ";
			string commandText = text;
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected));
			lineItem.ActivityLog.SQLType = "UPDATE";
			lineItem.ActivityLog.TableName = "TblDefLineItems";
			lineItem.ActivityLog.SQL = text;
			lineItem.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(lineItem.ActivityLog, sqlTransaction);
			text = "update tbldeflineitems set comments = '' where comments is not Null or comments <> '' and candela_client_id = " + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + "  ";
			lineItem.ActivityLog.SQLType = "UPDATE";
			lineItem.ActivityLog.TableName = "TblDefLineItems";
			lineItem.ActivityLog.SQL = text;
			lineItem.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLogForWebstore(lineItem.ActivityLog, sqlTransaction);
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

	public object IsvalidOneLoadLineitem(LineItem objLineItem)
	{
		try
		{
			string commandText = "select * from tbldeflineitems  WHERE isoneloadlineitem = 1 AND line_item_id <> '" + Conversions.ToString(objLineItem.LineItemID) + "'";
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader.HasRows)
				{
					return false;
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
