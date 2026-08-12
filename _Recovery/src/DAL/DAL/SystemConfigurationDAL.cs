using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace DAL;
public class SystemConfigurationDAL
{
	[DebuggerNonUserCode]
	public SystemConfigurationDAL()
	{
	}

	public DataTable GetAll(string strCondition = "")
	{
		try
		{
			string selectCommandText = "  SELECT     config_no AS [Configuration No], config_name AS [Configuration Name], config_value AS [Configuration Value] FROM         tblRCMSConfiguration ORDER BY [Configuration No]";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetSystemConfigurationList.ToString());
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

	public DataTable GetBarCode(string strCondition = "")
	{
		try
		{
			string selectCommandText = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strCondition, "", TextCompare: true) != 0) ? " SELECT nd_id, ROW_NUMBER() OVER (ORDER BY nd_id ASC) AS [Sr No], nd_templateName [Barcode Name], '' AS image_name,   '' as rpt_file_name, '' as with_size_color, isNUll(isActive,0) as Active, 0 [Left Margin], 0 [Top Margin], 0 as [Max Product Code] FROM tblNeoDynamicBCTemplates " : "  SELECT template_product_barcode_id, ROW_NUMBER() OVER (ORDER BY template_product_barcode_id ASC) AS [Sr No], barcode_name [Barcode Name], image_name, rpt_file_name, with_size_color, is_active Active, left_margin [Left Margin], top_margin [Top Margin], max_Product_code as [Max Product Code]   FROM tblTemplateProductBarcode where barcode_name not in('Product code with supplier','40/Sheet with GRN Number','40/sheet with GRN Expiry Date') ");
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetSystemConfigurationList.ToString());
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

	public bool UpdateRCMSKey(string ConfigName, string ConfigValue)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "UPDATE tblRCMSConfiguration SET  config_value = N'" + ConfigValue + "'  WHERE config_name = '" + ConfigName + "'";
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected));
			ActivityLog activityLog = new ActivityLog();
			activityLog.SQLType = "Update";
			activityLog.TableName = "tblRCMSConfiguration";
			activityLog.SQL = text;
			activityLog.ShopID = -1;
			activityLog.UserID = global::Utility.Utility.gobjUserID;
			UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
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

	public bool UpdateRCMSKey(string ConfigName, string ConfigValue, SqlTransaction trans)
	{
		try
		{
			string text = "UPDATE tblRCMSConfiguration SET  config_value = N'" + ConfigValue + "'  WHERE config_name = '" + ConfigName + "'";
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(trans, CommandType.Text, text, null, ref RecrodAffected));
			ActivityLog activityLog = new ActivityLog();
			activityLog.SQLType = "Update";
			activityLog.TableName = "tblRCMSConfiguration";
			activityLog.SQL = text;
			activityLog.ShopID = -1;
			activityLog.UserID = global::Utility.Utility.gobjUserID;
			UtilityDAL.BuildSQLLog(activityLog, trans);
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
		}
	}

	public bool Update(SystemConfiguration SysConfig)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			bool flag = false;
			string text = default(string);
			string text2 = default(string);
			foreach (SystemConfiguration item in SysConfig.SELECTEDRECORD_ARRAYLIST)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(item.Saved_In, "RC", TextCompare: true) == 0)
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(item.Config_Name, "", TextCompare: true) == 0)
					{
						text = "";
					}
					text = "UPDATE tblRCMSConfiguration SET  config_value = N'" + item.Config_Value + "'  WHERE config_name = '" + item.Config_Name + "'";
					if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(item.Config_Name, "IsStandardTemplate", TextCompare: true) == 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(item.Config_Value, "False", TextCompare: true) == 0) ? true : false)
					{
						flag = true;
					}
					item.ActivityLog.SQLType = "Update";
					item.ActivityLog.TableName = "tblRCMSConfiguration";
					item.ActivityLog.SQL = text;
					item.ActivityLog.ShopID = -1;
					item.ActivityLog.UserID = global::Utility.Utility.gobjUserID;
					UtilityDAL.BuildSQLLog(item.ActivityLog, sqlTransaction);
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Left(item.Saved_In, 2), "PT", TextCompare: true) == 0)
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(item.Config_Name, "Left_Margin", TextCompare: true) == 0)
					{
						if (flag)
						{
							text = " Update tblNeoDynamicBCTemplates set isActive = 1  WHERE (nd_id = " + Strings.Mid(item.Saved_In, 4, Strings.Len(item.Saved_In)) + ")";
							item.ActivityLog.SQLType = "Update";
							item.ActivityLog.TableName = "tblNeoDynamicBCTemplates";
						}
						else
						{
							text = "update tblTemplateProductBarcode set is_active=1, Left_Margin='" + item.Config_Value + "'  WHERE (template_product_barcode_id = " + Strings.Mid(item.Saved_In, 4, Strings.Len(item.Saved_In)) + ")";
							item.ActivityLog.SQLType = "Update";
							item.ActivityLog.TableName = "tblTemplateProductBarcode";
						}
						item.ActivityLog.SQL = text;
						item.ActivityLog.ShopID = -1;
						item.ActivityLog.UserID = global::Utility.Utility.gobjUserID;
						UtilityDAL.BuildSQLLog(item.ActivityLog, sqlTransaction);
					}
					else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(item.Config_Name, "Top_Margin", TextCompare: true) == 0)
					{
						text = "update tblTemplateProductBarcode set Top_Margin='" + item.Config_Value + "'  WHERE (template_product_barcode_id = " + Strings.Mid(item.Saved_In, 4, Strings.Len(item.Saved_In)) + ")";
						item.ActivityLog.SQLType = "Update";
						item.ActivityLog.TableName = "tblTemplateProductBarcode";
						item.ActivityLog.SQL = text;
						item.ActivityLog.ShopID = -1;
						item.ActivityLog.UserID = global::Utility.Utility.gobjUserID;
						UtilityDAL.BuildSQLLog(item.ActivityLog, sqlTransaction);
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Mid(item.Saved_In, 4, Strings.Len(item.Saved_In)), "", TextCompare: true) != 0)
					{
						if (flag)
						{
							text2 = " Update tblNeoDynamicBCTemplates set isActive = 0  WHERE (nd_id <> " + Strings.Mid(item.Saved_In, 4, Strings.Len(item.Saved_In)) + ")";
							item.ActivityLog.SQLType = "Update";
							item.ActivityLog.TableName = "tblNeoDynamicBCTemplates";
						}
						else
						{
							text2 = "update tblTemplateProductBarcode set is_active =0   WHERE (template_product_barcode_id <> " + Strings.Mid(item.Saved_In, 4, Strings.Len(item.Saved_In)) + ")";
							item.ActivityLog.SQLType = "Update";
							item.ActivityLog.TableName = "tblTemplateProductBarcode";
						}
						item.ActivityLog.SQL = text2;
						item.ActivityLog.ShopID = -1;
						item.ActivityLog.UserID = global::Utility.Utility.gobjUserID;
						UtilityDAL.BuildSQLLog(item.ActivityLog, sqlTransaction);
					}
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(item.Saved_In, "MC", TextCompare: true) == 0)
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(item.Config_Name, "Membership_Fee", TextCompare: true) == 0)
					{
						text = "update tblMushroomCommon set membership_fee='" + item.Config_Value + "'";
						item.ActivityLog.SQLType = "Update";
						item.ActivityLog.TableName = "tblMushroomCommon";
						item.ActivityLog.SQL = text;
						item.ActivityLog.ShopID = -1;
						item.ActivityLog.UserID = global::Utility.Utility.gobjUserID;
						UtilityDAL.BuildSQLLog(item.ActivityLog, sqlTransaction);
					}
					else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(item.Config_Name, "Renewal_Fee", TextCompare: true) == 0)
					{
						text = "update tblMushroomCommon set renewal_fee='" + item.Config_Value + "'";
						item.ActivityLog.SQLType = "Update";
						item.ActivityLog.TableName = "tblMushroomCommon";
						item.ActivityLog.SQL = text;
						item.ActivityLog.ShopID = -1;
						item.ActivityLog.UserID = global::Utility.Utility.gobjUserID;
						UtilityDAL.BuildSQLLog(item.ActivityLog, sqlTransaction);
					}
					else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(item.Config_Name, "membership_card_expiry", TextCompare: true) == 0)
					{
						text = "update tblMushroomCommon set membership_card_expiry='" + item.Config_Value + "'";
						item.ActivityLog.SQLType = "Update";
						item.ActivityLog.TableName = "tblMushroomCommon";
						item.ActivityLog.SQL = text;
						item.ActivityLog.ShopID = -1;
						item.ActivityLog.UserID = global::Utility.Utility.gobjUserID;
						UtilityDAL.BuildSQLLog(item.ActivityLog, sqlTransaction);
					}
				}
				string commandText = text;
				long RecrodAffected = 0L;
				Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected));
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Left(item.Saved_In, 2), "PT", TextCompare: true) == 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Mid(item.Saved_In, 4, Strings.Len(item.Saved_In)), "", TextCompare: true) != 0)
				{
					string commandText2 = text2;
					RecrodAffected = 0L;
					Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected));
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

	public string getDetail_Code(string strDetail_ID)
	{
		try
		{
			string selectCommandText = "select detail_code from tblGlCOAMainSubSubDetail where coa_detail_id='" + strDetail_ID + "'";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable();
			sqlDataAdapter.Fill(dataTable);
			if (dataTable.Rows.Count > 0)
			{
				return dataTable.Rows[0]["Detail_Code"].ToString();
			}
			return "";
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

	public string getSubSub_Code(string strDetail_ID)
	{
		try
		{
			string selectCommandText = "select sub_sub_code from tblGlCOAMainSubSub where main_sub_sub_id='" + strDetail_ID + "'";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable();
			sqlDataAdapter.Fill(dataTable);
			if (dataTable.Rows.Count > 0)
			{
				return dataTable.Rows[0]["sub_sub_code"].ToString();
			}
			return "";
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

	public string getProduct_Code(int SKUID)
	{
		try
		{
			string selectCommandText = ((!Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("product_code_only"))) ? ("SELECT  tblDefProducts.product_code +'-'+ tblDefSizes.field_code + '-' + tblDefCombinitions.field_code as Product_Code   FROM   tblDefLineItems INNER JOIN   tblDefProducts ON tblDefLineItems.line_item_id = tblDefProducts.line_item_id INNER JOIN   tblProductItem AS tblProductItem_1 ON tblDefProducts.product_id = tblProductItem_1.Product_ID INNER JOIN   tblDefSizes ON tblProductItem_1.Size_ID = tblDefSizes.size_id INNER JOIN   tblDefCombinitions ON tblProductItem_1.Combinition_id = tblDefCombinitions.combinition_id INNER JOIN   tblDefProductPrice ON tblProductItem_1.Product_Item_ID = tblDefProductPrice.product_item_id  where tblProductItem_1.Product_Item_ID = " + Conversions.ToString(SKUID) + " ") : ("SELECT  tblDefProducts.product_code  as Product_Code   FROM   tblDefLineItems INNER JOIN   tblDefProducts ON tblDefLineItems.line_item_id = tblDefProducts.line_item_id INNER JOIN   tblProductItem AS tblProductItem_1 ON tblDefProducts.product_id = tblProductItem_1.Product_ID INNER JOIN   tblDefSizes ON tblProductItem_1.Size_ID = tblDefSizes.size_id INNER JOIN   tblDefCombinitions ON tblProductItem_1.Combinition_id = tblDefCombinitions.combinition_id INNER JOIN   tblDefProductPrice ON tblProductItem_1.Product_Item_ID = tblDefProductPrice.product_item_id  where tblProductItem_1.Product_Item_ID = " + Conversions.ToString(SKUID) + " "));
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable();
			sqlDataAdapter.Fill(dataTable);
			if (dataTable.Rows.Count > 0)
			{
				return dataTable.Rows[0]["Product_Code"].ToString();
			}
			return "";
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

	public bool Save_Customer_Signature(byte[] arrImage)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "Update tblMushroomCommon set Membership_Signature = (@Picture)";
			SqlCommand sqlCommand = new SqlCommand(text);
			SqlParameter[] commandParameters = new SqlParameter[1] { SQLHelper.CreateParameter("@Picture", SqlDbType.Image, arrImage) };
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, commandParameters, ref RecrodAffected));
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
	public string GetByKey(string strCondition = "")
	{
		try
		{
			string selectCommandText = "  SELECT     config_no AS [Configuration No], config_name AS [Configuration Name], config_value AS [Configuration Value] FROM         tblRCMSConfiguration where config_name='" + strCondition + "'ORDER BY [Configuration No]";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetSystemConfigurationList.ToString());
			sqlDataAdapter.Fill(dataTable);
			if (dataTable.Rows.Count > 0)
			{
				return dataTable.Rows[0]["Configuration Value"].ToString();
			}
			return "";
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

	public bool ValidateGLLicense(string strServerName)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		checked
		{
			try
			{
				DataTable dataTable = new DataTable();
				RegisterProductDAL registerProductDAL = new RegisterProductDAL();
				string selectCommandText = "SELECT config_name, config_value From tblGLConfiguration WHERE (config_name IN ('GL_ID', 'GL_ID1', 'GL_ID2','GL_ID3'))";
				SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
				sqlDataAdapter.Fill(dataTable);
				string text = "";
				string text2 = "";
				string text3 = "";
				string text4 = "";
				if (dataTable.Rows.Count > 0)
				{
					if (dataTable.Rows.Count == 1)
					{
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataTable.Rows[0]["config_value"].ToString(), "", TextCompare: true) != 0)
						{
							text = global::Utility.Utility.SymmetricEncryption.Decrypt(Conversions.ToString(dataTable.Rows[0]["config_value"]), "f");
						}
					}
					else
					{
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataTable.Rows[0]["config_value"].ToString(), "", TextCompare: true) != 0)
						{
							text = global::Utility.Utility.SymmetricEncryption.Decrypt(Conversions.ToString(dataTable.Rows[0]["config_value"]), "f");
						}
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataTable.Rows[1]["config_value"].ToString(), "", TextCompare: true) != 0)
						{
							text2 = global::Utility.Utility.SymmetricEncryption.Decrypt(Conversions.ToString(dataTable.Rows[1]["config_value"]), "f");
						}
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataTable.Rows[2]["config_value"].ToString(), "", TextCompare: true) != 0)
						{
							text3 = global::Utility.Utility.SymmetricEncryption.Decrypt(Conversions.ToString(dataTable.Rows[2]["config_value"]), "f");
						}
						if (dataTable.Rows.Count > 3)
						{
							if (dataTable.Rows[3] != null)
							{
								text4 = Conversions.ToString(dataTable.Rows[3]["config_value"]);
							}
						}
						else
						{
							text4 = "";
						}
					}
					if (text != null)
					{
						text = text.ToString().Trim();
					}
					if (text2 != null)
					{
						text2 = text2.ToString().Trim();
					}
					if (text3 != null)
					{
						text3 = text3.ToString().Trim();
					}
					if (text4 != null)
					{
						text4 = text4.ToString().Trim();
					}
					string[] mACAddress = registerProductDAL.GetMACAddress(strServerName);
					int num = mACAddress.Length - 1;
					int num2 = 0;
					string text5 = default(string);
					string left = default(string);
					while (true)
					{
						int num3 = num2;
						int num4 = num;
						if (num3 > num4 || num2 > 1)
						{
							break;
						}
						switch (num2)
						{
						case 0:
							text5 = Strings.Replace(mACAddress[num2], ":", "-", 1, -1, CompareMethod.Text);
							break;
						case 1:
							left = Strings.Replace(mACAddress[num2], ":", "-", 1, -1, CompareMethod.Text);
							break;
						}
						num2++;
					}
					string text6;
					try
					{
						text6 = registerProductDAL.GetMotherboardId();
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text6.Trim(), "", TextCompare: true) == 0)
						{
							text6 = registerProductDAL.GetMotherboardIdFromBIOS();
						}
					}
					catch (Exception ex)
					{
						ProjectData.SetProjectError(ex);
						Exception ex2 = ex;
						text6 = registerProductDAL.GetHardDiskID();
						ProjectData.ClearProjectError();
					}
					if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text6.Trim(), "", TextCompare: true) == 0) | (text6 == null))
					{
						text6 = registerProductDAL.GetHardDiskID();
					}
					text6 = text6.Trim();
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(text5), "", TextCompare: true) == 0)
					{
						text5 = "";
					}
					if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text5, "Error", TextCompare: true) == 0) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "", TextCompare: true) == 0) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text6, "", TextCompare: true) == 0))
					{
						return false;
					}
					if (Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.OrObject(Microsoft.VisualBasic.CompilerServices.Operators.OrObject(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, "", TextCompare: true) != 0, Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text5, text, TextCompare: true) == 0, false), Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text2, "", TextCompare: true) != 0, Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, text2, TextCompare: true) == 0, false)), Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text3, "", TextCompare: true) != 0, Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text6, text3, TextCompare: true) == 0, false))))
					{
						return true;
					}
					string text7 = "";
					text7 = ((!strServerName.Contains("\\")) ? strServerName : strServerName.Split('\\')[0]);
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text7.ToString().Trim().ToUpper(), registerProductDAL.GetComputerName().ToString().Trim()
						.ToUpper(), TextCompare: true) != 0)
					{
						if (Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text3, "", TextCompare: true) != 0, Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text4, text3, TextCompare: true) == 0, false)))
						{
							return true;
						}
						return false;
					}
					return false;
				}
				return false;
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
				SqlDataAdapter sqlDataAdapter = null;
			}
		}
	}

	public string NameToAddress(string strName)
	{
		return NameToAddr(strName);
	}

	private string NameToAddr(string strHost)
	{
		int try0001_dispatch = -1;
		int num2 = default(int);
		string text = default(string);
		string text2 = default(string);
		int num = default(int);
		while (true)
		{
			try
			{
				/*Note: ILSpy has introduced the following switch to emulate a goto from catch-block to try-block*/;
				switch (try0001_dispatch)
				{
				default:
				{
					ProjectData.ClearProjectError();
					num2 = 2;
					long hostByName = RegisterProductDAL.getHostByName(ref strHost);
					if (hostByName != 0)
					{
						text = Strings.Mid(text, 1, checked(Strings.Len(text) - 1));
						text2 = text;
					}
					break;
				}
				case 59:
					num = -1;
					switch (num2)
					{
					case 2:
						break;
					default:
						goto IL_0075;
					}
					break;
				}
			}
			catch (Exception obj) when ((obj is Exception) & (num2 != 0) & (num == 0))
			{
				ProjectData.SetProjectError((Exception)obj);
				try0001_dispatch = 59;
				continue;
			}
			break;
			IL_0075:
			throw ProjectData.CreateProjectError(-2146828237);
		}
		string result = text2;
		if (num != 0)
		{
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public bool ValidateIntegerationChange()
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("integrated_with_gl"), "f"), "1", TextCompare: true) == 0)
			{
				string selectCommandText = "select * from tblDefShopOpenBalance  where dated>=(Select top 1 isnull(config_value,getdate()) from  tblRCMSConfiguration where config_name='integeration_date')";
				SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
				DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetSystemConfigurationList.ToString());
				sqlDataAdapter.Fill(dataTable);
				if (dataTable.Rows.Count > 0)
				{
					return false;
				}
				return true;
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
		}
	}

	public DateTime getIntegerationDate()
	{
		DateTime result = default(DateTime);
		try
		{
			string selectCommandText = "select top 1 isnull(config_value,getdate()) as  config_value from tblRCMSConfiguration where config_name='integeration_date'";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable();
			sqlDataAdapter.Fill(dataTable);
			if (dataTable.Rows.Count > 0)
			{
				result = Conversions.ToDate(dataTable.Rows[0]["config_value"].ToString());
				return result;
			}
		}
		catch (SqlException ex)
		{
			ProjectData.SetProjectError(ex);
			SqlException ex2 = ex;
			throw ex2;
		}
		finally
		{
			SqlDataAdapter sqlDataAdapter = null;
		}
		return result;
	}

	public bool ChangeEncryption(ref string strMessageLog)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string commandText = "SELECT config_value FROM tblGlConfiguration WHERE config_name = 'IsEncryptionUpdated'";
			string left = Conversions.ToString(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null));
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "True", TextCompare: true) == 0)
			{
				strMessageLog = "";
			}
			else
			{
				strMessageLog += "Changing encryption for GL IDs ...\r\n";
				commandText = "SELECT * From tblGlConfiguration WHERE (config_name IN ('GL_ID', 'GL_ID1', 'GL_ID2'))";
				DataTable dataTable = new DataTable();
				dataTable = new DALReports().GetDataTable(commandText, sqlTransaction);
				string text = global::Utility.Utility.DecryptWithALP(dataTable.Rows[0]["config_value"].ToString());
				string text2 = global::Utility.Utility.DecryptWithALP(dataTable.Rows[1]["config_value"].ToString());
				string text3 = global::Utility.Utility.DecryptWithALP(dataTable.Rows[2]["config_value"].ToString());
				SystemConfiguration systemConfiguration = default(SystemConfiguration);
				bool num2;
				checked
				{
					long RecrodAffected;
					int num = default(int);
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, "", TextCompare: true) != 0)
					{
						text = global::Utility.Utility.SymmetricEncryption.Encrypt(text, "f");
						commandText = "UPDATE tblGlConfiguration SET  config_value = '" + text + "' WHERE config_name = 'GL_ID'";
						string commandText2 = commandText;
						RecrodAffected = num;
						SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected);
						num = (int)RecrodAffected;
						systemConfiguration.ActivityLog.SQLType = "Update";
						systemConfiguration.ActivityLog.TableName = "tblGlConfiguration";
						systemConfiguration.ActivityLog.SQL = commandText;
						UtilityDAL.BuildSQLLog(systemConfiguration.ActivityLog, sqlTransaction);
						if (num > 0)
						{
							strMessageLog += "GL_ID updated successfully\r\n";
						}
						else
						{
							strMessageLog += "Configuration value not found\r\n";
						}
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text2, "", TextCompare: true) != 0)
					{
						text2 = global::Utility.Utility.SymmetricEncryption.Encrypt(text2, "f");
						commandText = "UPDATE tblGlConfiguration SET  config_value = '" + text2 + "' WHERE config_name = 'GL_ID1'";
						string commandText3 = commandText;
						RecrodAffected = num;
						SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText3, null, ref RecrodAffected);
						num = (int)RecrodAffected;
						systemConfiguration.ActivityLog.SQLType = "Update";
						systemConfiguration.ActivityLog.TableName = "tblGlConfiguration";
						systemConfiguration.ActivityLog.SQL = commandText;
						UtilityDAL.BuildSQLLog(systemConfiguration.ActivityLog, sqlTransaction);
						if (num > 0)
						{
							strMessageLog += "GL_ID1 updated successfully\r\n";
						}
						else
						{
							strMessageLog += "Configuration value not found\r\n";
						}
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text3, "", TextCompare: true) != 0)
					{
						text3 = global::Utility.Utility.SymmetricEncryption.Encrypt(text3, "f");
						commandText = "UPDATE tblGlConfiguration SET  config_value = '" + text3 + "' WHERE config_name = 'GL_ID2'";
						string commandText4 = commandText;
						RecrodAffected = num;
						SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText4, null, ref RecrodAffected);
						num = (int)RecrodAffected;
						systemConfiguration.ActivityLog.SQLType = "Update";
						systemConfiguration.ActivityLog.TableName = "tblGlConfiguration";
						systemConfiguration.ActivityLog.SQL = commandText;
						UtilityDAL.BuildSQLLog(systemConfiguration.ActivityLog, sqlTransaction);
						if (num > 0)
						{
							strMessageLog += "GL_ID2 updated successfully\r\n";
						}
						else
						{
							strMessageLog += "Configuration value not found\r\n";
						}
					}
					strMessageLog += "Password encrytpion changed successfully\r\n";
					commandText = "INSERT INTO tblGlConfiguration (config_no, config_name, config_value)  VALUES (24,'IsEncryptionUpdated','True') Select Ident_Current('tblGlConfiguration')";
					string commandText5 = commandText;
					RecrodAffected = num;
					num2 = SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText5, null, ref RecrodAffected);
					num = (int)RecrodAffected;
				}
				int num3 = 0 - (num2 ? 1 : 0);
				commandText = "INSERT INTO tblGlConfiguration (config_id,config_no, config_name, config_value)  VALUES (" + Conversions.ToString(num3) + ",24,'IsEncryptionUpdated','True') ";
				systemConfiguration.ActivityLog.SQLType = "INSERT";
				systemConfiguration.ActivityLog.TableName = "tblGlConfiguration";
				systemConfiguration.ActivityLog.SQL = commandText;
				UtilityDAL.BuildSQLLog(systemConfiguration.ActivityLog, sqlTransaction);
				sqlTransaction.Commit();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			sqlTransaction.Rollback();
			strMessageLog += "Conversion aborted.";
			throw ex2;
		}
		bool result = default(bool);
		return result;
	}

	public bool UpdateAPILicense(int LicenseID, string LicenseValue, string LicenseDate)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "UPDATE tblMultiRowData SET  LicenseValue = N'" + LicenseValue + "', LicenseDate = '" + LicenseDate + "'  WHERE LicenseID = '" + Conversions.ToString(LicenseID) + "'";
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected));
			ActivityLog activityLog = new ActivityLog();
			activityLog.SQLType = "Update";
			activityLog.TableName = "tblMultiRowData";
			activityLog.SQL = text;
			activityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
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

	public bool ResetAPILicense()
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "UPDATE tblMultiRowData SET  LicenseValue = N'', LicenseDate = Null ";
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected));
			ActivityLog activityLog = new ActivityLog();
			activityLog.SQLType = "Update";
			activityLog.TableName = "tblMultiRowData";
			activityLog.SQL = text;
			activityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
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
