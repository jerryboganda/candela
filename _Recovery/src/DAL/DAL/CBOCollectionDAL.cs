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
public class CBOCollectionDAL
{
	[DebuggerNonUserCode]
	public CBOCollectionDAL()
	{
	}

	public static DateTime GetServerDate()
	{
		try
		{
			string commandText = "Select DATEADD(dd, 0, DATEDIFF(dd, 0, getdate()))";
			using SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			sqlDataReader.Read();
			return sqlDataReader.GetDateTime(0);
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

	public static DateTime GetServerDateTime()
	{
		try
		{
			string commandText = "Select GetDate()";
			using SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			sqlDataReader.Read();
			return sqlDataReader.GetDateTime(0);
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

	public static DateTime GetCurrentDateTime(SqlTransaction trans)
	{
		try
		{
			string commandText = "Select GetDate()";
			using SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(trans, CommandType.Text, commandText, null);
			sqlDataReader.Read();
			return sqlDataReader.GetDateTime(0);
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

	public DataTable GetMemberShipGroups(string strCondition = "")
	{
		try
		{
			string selectCommandText = " SELECT     cboID AS [Member Ship Group ID], " + global::Utility.Utility.gstrInputLanguage + "  AS [Member Ship Group Name], sortorder AS [Sort Order], comments AS Comments, readonly AS [Read Only]  FROM         cboTableCollection  where cboTableName = 'tblDefMamberShipGroups' ORDER BY [Sort Order] , [Member Ship Group Name]";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetMemberShipGroupList.ToString());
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

	public DataTable GetDesigns(string strCondition = "")
	{
		try
		{
			string selectCommandText = " SELECT cboID AS [Design ID], " + global::Utility.Utility.gstrInputLanguage + "  AS [Design Name], sortorder AS [Sort Order], comments AS Comments, readonly AS [Read Only]  FROM         cboTableCollection  where cboTableName = 'cboDesign' ORDER BY [Sort Order] , [Design Name]";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetDeginList.ToString());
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

	public DataTable GetCostTypes(string strCondition = "")
	{
		try
		{
			string selectCommandText = " SELECT cboID AS [Cost Type ID], " + global::Utility.Utility.gstrInputLanguage + "  AS [Cost Type Name], sortorder AS [Sort Order], comments AS Comments, readonly AS [Read Only]  FROM         cboTableCollection  where cboTableName = 'cboCostType' ORDER BY [Sort Order] , [Cost Type Name]";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetCostTypeList.ToString());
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

	public DataTable GetPOStatusList(string strCondition = "")
	{
		try
		{
			string selectCommandText = " SELECT cboID AS [PO Status ID], " + global::Utility.Utility.gstrInputLanguage + "  AS [PO Status Name], sortorder AS [Sort Order], comments AS Comments, readonly AS [Read Only]  FROM         cboTableCollection  where cboTableName = 'cboPOStatus' ORDER BY [Sort Order] , [PO Status Name]";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetPOStatusList.ToString());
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

	public DataTable GetDiscountTypeList(string strCondition = "")
	{
		try
		{
			string selectCommandText = " SELECT cboID AS [Discount Type ID], " + global::Utility.Utility.gstrInputLanguage + "  AS [Discount Type Name], sortorder AS [Sort Order], comments AS Comments, readonly AS [Read Only]  FROM         cboTableCollection  where cboTableName = 'cboPOStatus' ORDER BY [Sort Order] , [Discount Type Name]";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetDiscountTypeList.ToString());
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

	public DataTable GetDiscountChargeToList(string strCondition = "")
	{
		try
		{
			string selectCommandText = " SELECT cboID AS [Charge To ID], " + global::Utility.Utility.gstrInputLanguage + "  AS [Charge To Name], sortorder AS [Sort Order], comments AS Comments, readonly AS [Read Only]  FROM         cboTableCollection  where cboTableName = 'cboPOStatus' ORDER BY [Sort Order] , [Charge To Name]";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetDiscountChargeToList.ToString());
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

	public DataTable GetOrderStatus(string strCondition = "")
	{
		try
		{
			string selectCommandText = " SELECT cboID AS [Status ID], " + global::Utility.Utility.gstrInputLanguage + "  AS [Status Name], sortorder AS [Sort Order], comments AS Comments, readonly AS [Read Only]  FROM         cboTableCollection  where cboTableName = 'CboOrderStatus' ORDER BY [Sort Order] ,[Status Name]";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetOrderStatus.ToString());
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

	public DataTable GetDiscountSharingList(string strCondition = "")
	{
		try
		{
			string selectCommandText = " SELECT cboID AS [Discount Sharing ID], " + global::Utility.Utility.gstrInputLanguage + "  AS [Discount Sharing Name], sortorder AS [Sort Order], comments AS Comments, readonly AS [Read Only]  FROM         cboTableCollection  where cboTableName = 'cboDiscountSharing' ORDER BY [Sort Order] , [Discount Sharing Name]";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetDiscountSharingList.ToString());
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

	public DataTable GetSecurityGroupTypeList(string strCondition = "")
	{
		try
		{
			string selectCommandText = " SELECT cboID AS [Security  Group Type ID], " + global::Utility.Utility.gstrInputLanguage + "  AS [Security Group Type Name], sortorder AS [Sort Order], comments AS Comments, readonly AS [Read Only]  FROM         cboTableCollection  where cboTableName = 'cboSecurityGoupType' ORDER BY [Sort Order] , [Security Group Type Name]";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetSecurityGroupTypeList.ToString());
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

	public DataTable GetGenderList(string strCondition = "")
	{
		try
		{
			string selectCommandText = " SELECT cboID AS [Gender ID], " + global::Utility.Utility.gstrInputLanguage + "  AS [Gender Title], sortorder AS [Sort Order], comments AS Comments, readonly AS [Read Only]  FROM         cboTableCollection  where cboTableName = 'cboGender' ORDER BY [Sort Order] , [Gender Title]";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetGenderList.ToString());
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

	public DataTable GetComputerList(string strCondition = "")
	{
		try
		{
			string selectCommandText = " SELECT [computer_name] as [Computer Name] ,[POS_code] as [POS Code],cast(posid as nvarchar) as POSID,[ISHeadOfficeComputer] as [Is Head Office Computer] ,[computer_Type] as [Computer Type],  CASE NP_Till WHEN 1 THEN 'Yes' ELSE 'No' END AS [Non-Payment Till]  FROM tblComputerList ORDER BY [Computer Name]";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetComputerList.ToString());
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

	public DataTable GetStrPrintOptionsList(string strCondition = "")
	{
		try
		{
			string selectCommandText = " SELECT cboID AS [Str Print Option ID], " + global::Utility.Utility.gstrInputLanguage + "  AS [Str Print Option Title], sortorder AS [Sort Order], comments AS Comments, readonly AS [Read Only]  FROM         cboTableCollection  where cboTableName = 'cboStrPrintOption' ORDER BY [Sort Order] , [Str Print Option Title]";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetStrPrintOptionList.ToString());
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

	public DataTable GetProductHelpScreenList(string strCondition = "")
	{
		try
		{
			string selectCommandText = " SELECT cboID AS [Product Help Screen ID], " + global::Utility.Utility.gstrInputLanguage + "  AS [Product Help Screen Title], sortorder AS [Sort Order], comments AS Comments, readonly AS [Read Only]  FROM         cboTableCollection  where cboTableName = 'cboProductHelp' ORDER BY [Sort Order] , [Product Help Screen Title]";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetProductHelpScreenList.ToString());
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

	public DataTable GetEntrySequenceList(string strCondition = "")
	{
		try
		{
			string selectCommandText = " SELECT cboID AS [Entry Sequence ID], " + global::Utility.Utility.gstrInputLanguage + "  AS [Entry Sequence Title], sortorder AS [Sort Order], comments AS Comments, readonly AS [Read Only]  FROM         cboTableCollection  where cboTableName = 'cboEntrySequence' ORDER BY [Sort Order] , [Entry Sequence Title]";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetEntrySequenceList.ToString());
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

	public DataTable GetShopAccountTypeList(string strCondition = "")
	{
		try
		{
			string selectCommandText = " SELECT cboID AS [Shop Account Type ID], " + global::Utility.Utility.gstrInputLanguage + "  AS [Shop Account Type Title], sortorder AS [Sort Order], comments AS Comments, readonly AS [Read Only]  FROM         cboTableCollection  where cboTableName = 'cboShopAccountType' ORDER BY [Sort Order] , [Shop Account Type Title]";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetShopAccountTypeList.ToString());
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

	public DataTable GetProductCodeDataTypeList(string strCondition = "")
	{
		try
		{
			string selectCommandText = " SELECT cboID AS [Product Code Data Type ID], " + global::Utility.Utility.gstrInputLanguage + "  AS [Product Code Data Type Title], sortorder AS [Sort Order], comments AS Comments, readonly AS [Read Only]  FROM         cboTableCollection  where cboTableName = 'cboProductCodeDataType' ORDER BY [Sort Order] , [Product Code Data Type Title]";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetProductCodeDataTypeList.ToString());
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

	public DataTable GetMushroomCommonList(string strCondition = "")
	{
		try
		{
			string selectCommandText = " SELECT [mushroom_common_id] [Mushroom Common ID],[expiry_service] [Expiry Service], [membership_fee] [MemberShip Fee],[renewal_fee] [Renewal Fee],[membership_card_expiry]  [Member Ship Card Expiry] ,[psr_expiry] [PSR Expiry],[shop_priority_date] [Shop Priority Date],[shop_priority_validity] [Shop Priority Validity], [membership_duration] [Member Ship Duration],[Membership_Signature] [Member Ship Signature], LM ,TM ,[label_type] [Label Type],[production_product_detail] [Production Product Detail], [STR_product_name_report] [STR Product Name Report],[replication_status] [Replication Status]  FROM tblMushroomCommon ORDER BY [Mushroom Common ID] DESC";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetMushroomCommonList.ToString());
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

	public DataTable GetGLLocationList(string strCondition = "")
	{
		try
		{
			string selectCommandText = " SELECT [location_id] [Location ID] ,[location_code] [Location Code] FROM [tblGlDefLocation] Order By [sort_order]";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetGLLocationList.ToString());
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

	public DataTable GetPaymentTypeList()
	{
		try
		{
			string selectCommandText = " SELECT     cboID AS [Payment Type ID], " + global::Utility.Utility.gstrInputLanguage + "  AS [Payment Type Name], sortorder AS [Sort Order], comments AS Comments, readonly AS [Read Only]  FROM         cboTableCollection  where cboTableName = 'tblPaymentType' ORDER BY [Sort Order] , [Payment Type Name]";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetPaymentTypeList.ToString());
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

	public DataTable AddChargeToList()
	{
		try
		{
			string selectCommandText = " SELECT     cboID AS [Charge To ID], " + global::Utility.Utility.gstrInputLanguage + "  AS [Charge To Name], sortorder AS [Sort Order], comments AS Comments, readonly AS [Read Only]  FROM         cboTableCollection  where cboTableName = 'CboDiscountChargeTo' ORDER BY [Sort Order] , [Charge To Name]";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetChargeToList.ToString());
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

	public DataTable AddDiscountTypeList()
	{
		try
		{
			string selectCommandText = "SELECT     cboID AS [Discount Type ID], " + global::Utility.Utility.gstrInputLanguage + "  AS [Discount Type Name], sortorder AS [Sort Order], comments AS Comments, readonly AS [Read Only]  FROM         cboTableCollection  where cboTableName = 'cboDiscountType' ORDER BY [Sort Order] , [Discount Type Name]";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetDiscountTypeList.ToString());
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

	public DataTable GetProductPriceActions()
	{
		try
		{
			string selectCommandText = "SELECT     cboID AS [Action ID], " + global::Utility.Utility.gstrInputLanguage + "  AS [Action Name], sortorder AS [Sort Order], comments AS Comments, readonly AS [Read Only]  FROM         cboTableCollection  where cboTableName = 'CboProdPriceActions' ORDER BY [Sort Order] , [Action Name]";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.AddProdPriceActions.ToString());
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

	public DataTable GetSupplierPaymentTypeList()
	{
		try
		{
			string selectCommandText = " SELECT     cboID AS [Payment Type ID], " + global::Utility.Utility.gstrInputLanguage + "  AS [Payment Type Name], sortorder AS [Sort Order], comments AS Comments, readonly AS [Read Only]  FROM         cboTableCollection  where cboTableName = 'tblSuppPaymentType' ORDER BY [Sort Order] , [Payment Type Name]";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetSupplierPaymentTypeList.ToString());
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

	public static bool AddConfigurationValue(string strTableName, string strFieldCode, string strFieldName, int intLineItemID, string cboTableName = "", int isSizeandColor = 0, int EnteredBy = 0)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		ActivityLog activityLog = new ActivityLog();
		string text = "";
		if (strTableName.Equals("tbldeftemplate", StringComparison.CurrentCultureIgnoreCase))
		{
			text = "template_id";
		}
		else if (strTableName.Equals("tblDefCalendarSeasons", StringComparison.CurrentCultureIgnoreCase))
		{
			text = "calendar_season_id";
		}
		else if (strTableName.Equals("cboProductGender", StringComparison.CurrentCultureIgnoreCase))
		{
			text = "Product_Gender_ID";
		}
		else if (strTableName.Equals("tblDefProductValueadditionby", StringComparison.CurrentCultureIgnoreCase))
		{
			text = "Value_Addition_By_ID";
		}
		else if (strTableName.Equals("cboProductLifeType", StringComparison.CurrentCultureIgnoreCase))
		{
			text = "Product_Life_Type_ID";
		}
		else if (strTableName.Equals("tblDefCategory", StringComparison.CurrentCultureIgnoreCase))
		{
			text = "category_id";
		}
		else if (strTableName.Equals("tbldefDefects", StringComparison.CurrentCultureIgnoreCase))
		{
			text = "defect_id";
		}
		else if (strTableName.Equals("tbldefProductGroups", StringComparison.CurrentCultureIgnoreCase))
		{
			text = "product_group_id";
		}
		else if (strTableName.Equals("tbldefAgeGroups", StringComparison.CurrentCultureIgnoreCase))
		{
			text = "age_group_id";
		}
		else if (strTableName.Equals("tblDefPackagingCodes", StringComparison.CurrentCultureIgnoreCase))
		{
			text = "packaging_code_id";
		}
		else if (strTableName.Equals("tbldefSizes", StringComparison.CurrentCultureIgnoreCase))
		{
			text = "size_id";
		}
		else if (strTableName.Equals("tblDefCombinitions", StringComparison.CurrentCultureIgnoreCase))
		{
			text = "combinition_id";
		}
		checked
		{
			bool result;
			try
			{
				string text2;
				if (intLineItemID == 0)
				{
					if (strTableName.Equals("tblDefLineItems", StringComparison.CurrentCultureIgnoreCase))
					{
						text2 = "INSERT INTO " + strTableName + "(field_name, field_code,product_code,IsAssortmentEnabled, EnteredBy, EnteredDate)  VALUES('" + strFieldName.Replace("'", "''") + "','" + strFieldCode.Replace("'", "''") + "','" + strFieldCode.Replace("'", "''") + "'," + Conversions.ToString(isSizeandColor) + ", " + Conversions.ToString(EnteredBy) + ", GetDate()) Select Ident_Current('tblDefLineItems')";
					}
					else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strTableName, "cboTableCollection", TextCompare: true) == 0)
					{
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboTableName, "Add Acquire Type", TextCompare: true) == 0)
						{
							cboTableName = "cboProductAcquireType";
							strFieldCode = Conversions.ToString(new AcquireTypeDAL().GetMaxCboID());
						}
						else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboTableName, "Add Purchase Type", TextCompare: true) == 0)
						{
							cboTableName = "cboProductPurchaseType";
							strFieldCode = Conversions.ToString(new PurchaseTypeDAL().GetMaxCboID());
						}
						else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboTableName, "Add Manufactured By", TextCompare: true) == 0)
						{
							cboTableName = "cboProductManufacturedBy";
							strFieldCode = Conversions.ToString(new ManufacturerDAL().GetMaxCboID());
						}
						text2 = "INSERT INTO " + strTableName + "(CboTableName,CboID,ENGL_US,Urdu_PK,SortOrder,EnteredBy, EnteredDate)  VALUES('" + cboTableName.Replace("'", "''") + "', '" + strFieldCode.Replace("'", "''") + "','" + strFieldName.Replace("'", "''") + "','',0 ," + Conversions.ToString(EnteredBy) + ", GetDate())";
					}
					else
					{
						text2 = "INSERT INTO " + strTableName + "(field_name, field_code,EnteredBy, EnteredDate)  VALUES('" + strFieldName.Replace("'", "''") + "', '" + strFieldCode.Replace("'", "''") + "'," + Conversions.ToString(EnteredBy) + ", GetDate())  select Ident_Current('" + strTableName + "')";
					}
				}
				else
				{
					text2 = "INSERT INTO " + strTableName + "(line_item_id, field_name, field_code,EnteredBy, EnteredDate)  VALUES(" + Conversions.ToString(intLineItemID) + ", '" + strFieldName.Replace("'", "''") + "', '" + strFieldCode.Replace("'", "''") + "'," + Conversions.ToString(EnteredBy) + ", GetDate())  select Ident_Current('" + strTableName + "')";
				}
				if (strTableName.Equals("tblDefLineItems", StringComparison.CurrentCultureIgnoreCase))
				{
					int num = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text2, null)));
					text2 = "INSERT INTO " + strTableName + "(line_item_id,field_name, field_code,product_code,IsAssortmentEnabled, EnteredBy, EnteredDate)  VALUES(" + Conversions.ToString(num) + ",'" + strFieldName.Replace("'", "''") + "','" + strFieldCode.Replace("'", "''") + "','" + strFieldCode.Replace("'", "''") + "'," + Conversions.ToString(isSizeandColor) + ", " + Conversions.ToString(EnteredBy) + ", GetDate())";
					activityLog.SQLType = "INSERT";
					activityLog.TableName = strTableName;
					activityLog.SQL = text2;
					activityLog.UserID = EnteredBy;
					UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
					text2 = "insert into " + strTableName.ToLower() + "(line_item_id,field_name, field_code,product_code,isassortmentenabled, enteredby, entereddate, candela_client_id)  values(" + Conversions.ToString(num) + ",'" + strFieldName.Replace("'", "\\'") + "','" + strFieldCode.Replace("'", "\\'") + "','" + strFieldCode.Replace("'", "\\'") + "'," + Conversions.ToString(isSizeandColor) + ", " + Conversions.ToString(EnteredBy) + ", now() ," + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + ")";
					activityLog.SQLType = "INSERT";
					activityLog.TableName = strTableName;
					activityLog.SQL = text2;
					activityLog.UserID = EnteredBy;
					UtilityDAL.BuildSQLLogForWebstore(activityLog, sqlTransaction);
					text2 = "Insert Into tblDefSizes (line_item_id,field_name,field_code,sort_order,comments,readonly, EnteredBy, EnteredDate)VALUES(" + Conversions.ToString(num) + ",'Default','999','999','','READONLY', " + Conversions.ToString(EnteredBy) + ", GetDate())Select Ident_Current('tblDefSizes')";
					int num2 = (int)Convert.ToInt64(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text2, null)));
					text2 = "Insert Into tblDefSizes (size_id,line_item_id,field_name,field_code,sort_order,comments,readonly, EnteredBy, EnteredDate)VALUES(" + Conversions.ToString(num2) + "," + Conversions.ToString(num) + ",'Default','999','999','','READONLY', " + Conversions.ToString(EnteredBy) + ", GetDate())";
					activityLog.SQLType = "INSERT";
					activityLog.TableName = "tblDefSizes";
					activityLog.SQL = text2;
					activityLog.UserID = EnteredBy;
					UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
					text2 = "insert into tbldefsizes (size_id,line_item_id,field_name,field_code,sort_order,comments,readonly,enteredby, entereddate, candela_client_id)values(" + Conversions.ToString(num2) + "," + Conversions.ToString(num) + ",'default','999','999','','readonly'," + Conversions.ToString(EnteredBy) + ", now() , " + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + ")";
					activityLog.SQLType = "INSERT";
					activityLog.TableName = "tblDefSizes";
					activityLog.SQL = text2;
					activityLog.UserID = EnteredBy;
					UtilityDAL.BuildSQLLogForWebstore(activityLog, sqlTransaction);
					text2 = "INSERT INTO tblDefCombinitions(line_item_id, field_name, field_code, sort_order, comments, readonly, EnteredBy, EnteredDate)VALUES(" + Conversions.ToString(num) + ", 'Default', '999', '999', '', 'READONLY', " + Conversions.ToString(EnteredBy) + ", GetDate()) select Ident_Current('tblDefCombinitions')";
					int num3 = (int)Convert.ToInt64(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text2, null)));
					text2 = "INSERT INTO tblDefCombinitions(combinition_id,line_item_id, field_name, field_code, sort_order, comments, readonly, EnteredBy, EnteredDate)VALUES(" + Conversions.ToString(num3) + "," + Conversions.ToString(num) + ", 'Default', '999', '999', '', 'READONLY', " + Conversions.ToString(EnteredBy) + ", GetDate())";
					activityLog.SQLType = "INSERT";
					activityLog.TableName = "tblDefCombinitions";
					activityLog.SQL = text2;
					activityLog.UserID = EnteredBy;
					UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
					text2 = "insert into tbldefcombinitions(combinition_id,line_item_id, field_name, field_code, sort_order, comments, readonly,enteredby, entereddate, candela_client_id)values(" + Conversions.ToString(num3) + "," + Conversions.ToString(num) + ", 'default', '999', '999', '', 'readonly'," + Conversions.ToString(EnteredBy) + ",now()," + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + ") ";
					activityLog.SQLType = "INSERT";
					activityLog.TableName = "tblDefCombinitions";
					activityLog.SQL = text2;
					activityLog.UserID = EnteredBy;
					UtilityDAL.BuildSQLLogForWebstore(activityLog, sqlTransaction);
				}
				else
				{
					int num4 = (int)Convert.ToInt64(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text2, null)));
					if (intLineItemID == 0)
					{
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strTableName, "cboTableCollection", TextCompare: true) != 0)
						{
							text2 = "INSERT INTO " + strTableName + "(" + text + ",field_name, field_code, EnteredBy, EnteredDate)  VALUES(" + Conversions.ToString(num4) + ",'" + strFieldName.Replace("'", "''") + "', '" + strFieldCode.Replace("'", "''") + "', " + Conversions.ToString(EnteredBy) + ", GetDate())  ";
						}
					}
					else
					{
						text2 = "INSERT INTO " + strTableName + "(" + text + ",line_item_id, field_name, field_code, EnteredBy, EnteredDate)  VALUES(" + Conversions.ToString(num4) + "," + Conversions.ToString(intLineItemID) + ", '" + strFieldName.Replace("'", "''") + "', '" + strFieldCode.Replace("'", "''") + "', " + Conversions.ToString(EnteredBy) + ", GetDate())  ";
					}
					activityLog.SQLType = "INSERT";
					activityLog.TableName = strTableName;
					activityLog.SQL = text2;
					activityLog.UserID = EnteredBy;
					UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
					text2 = ((!((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strTableName, "tblDefCalendarSeasons", TextCompare: true) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strTableName, "cboProductGender", TextCompare: true) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strTableName, "tblDefProductValueAdditionBy", TextCompare: true) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strTableName, "cboProductLifeType", TextCompare: true) == 0))) ? ("insert into " + strTableName.ToLower() + "(" + text.ToLower() + ",line_item_id, field_name, field_code,enteredby, entereddate, candela_client_id)  values(" + Conversions.ToString(num4) + "," + Conversions.ToString(intLineItemID) + ", '" + strFieldName.Replace("'", "\\'") + "', '" + strFieldCode.Replace("'", "\\'") + "', " + Conversions.ToString(EnteredBy) + ", now()," + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + ") ") : ("insert into " + strTableName.ToLower() + "(" + text.ToLower() + ",field_name, field_code,enteredby, entereddate, candela_client_id)  values(" + Conversions.ToString(num4) + ",'" + strFieldName.Replace("'", "\\'") + "', '" + strFieldCode.Replace("'", "\\'") + "', " + Conversions.ToString(EnteredBy) + ", now()," + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + ") "));
					activityLog.SQLType = "INSERT";
					activityLog.TableName = strTableName;
					activityLog.SQL = text2;
					activityLog.UserID = EnteredBy;
					UtilityDAL.BuildSQLLogForWebstore(activityLog, sqlTransaction);
				}
				sqlTransaction.Commit();
				result = true;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				sqlTransaction.Rollback();
				result = false;
				ProjectData.ClearProjectError();
			}
			return result;
		}
	}

	public static bool ValidateConfigurationNameValue(string strTableName, string strFieldName, int intLineItemId, string cboTableName = "")
	{
		try
		{
			string text = "";
			DataTable dataTable = new DataTable();
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strTableName, "cboTableCollection", TextCompare: true) == 0)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboTableName, "Add Acquire Type", TextCompare: true) == 0)
				{
					cboTableName = "cboProductAcquireType";
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboTableName, "Add Purchase Type", TextCompare: true) == 0)
				{
					cboTableName = "cboProductPurchaseType";
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboTableName, "Add Manufactured By", TextCompare: true) == 0)
				{
					cboTableName = "cboProductManufacturedBy";
				}
				text = "SELECT COUNT(*) FROM " + strTableName + " WHERE cboTableName = '" + cboTableName.Replace("'", "''") + "'  AND ENGL_US = '" + strFieldName.Replace("'", "''") + "'";
			}
			else
			{
				text = "SELECT COUNT(*) FROM " + strTableName + " WHERE field_name = '" + strFieldName.Replace("'", "''") + "'";
				if (intLineItemId != 0)
				{
					text = text + " AND line_item_id = " + Conversions.ToString(intLineItemId);
				}
			}
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(text, SQLHelper.CON_STR);
			sqlDataAdapter.Fill(dataTable);
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataTable.Rows[0][0], 0, TextCompare: true))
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
			SqlDataAdapter sqlDataAdapter = null;
		}
	}

	public static bool ValidateConfigurationCodeValue(string strTableName, string strFieldCode, int intLineItemId, string cboTableName = "")
	{
		try
		{
			DataTable dataTable = new DataTable();
			string text;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strTableName, "cboTableCollection", TextCompare: true) == 0)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboTableName, "Add Acquire Type", TextCompare: true) == 0)
				{
					cboTableName = "cboProductAcquireType";
					strFieldCode = Conversions.ToString(new AcquireTypeDAL().GetMaxCboID());
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboTableName, "Add Purchase Type", TextCompare: true) == 0)
				{
					cboTableName = "cboProductPurchaseType";
					strFieldCode = Conversions.ToString(new PurchaseTypeDAL().GetMaxCboID());
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboTableName, "Add Manufactured By", TextCompare: true) == 0)
				{
					cboTableName = "cboProductManufacturedBy";
					strFieldCode = Conversions.ToString(new ManufacturerDAL().GetMaxCboID());
				}
				text = "SELECT COUNT(*) FROM " + strTableName + " WHERE cboTableName = '" + cboTableName.Replace("'", "''") + "'  AND cboID = '" + strFieldCode.Replace("'", "''") + "'";
			}
			else
			{
				text = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strTableName, "tblDefLineItems", TextCompare: true) != 0) ? ("SELECT COUNT(*) FROM " + strTableName + " WHERE field_code = '" + strFieldCode.Replace("'", "''") + "'") : ("SELECT COUNT(*) FROM " + strTableName + " WHERE Product_code = '" + strFieldCode.Replace("'", "''") + "'"));
				if (intLineItemId != 0)
				{
					text = text + " AND line_item_id = " + Conversions.ToString(intLineItemId);
				}
			}
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(text, SQLHelper.CON_STR);
			sqlDataAdapter.Fill(dataTable);
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataTable.Rows[0][0], 0, TextCompare: true))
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
			SqlDataAdapter sqlDataAdapter = null;
		}
	}

	public DataTable GetSMSConfigurationList(string strCondition = "")
	{
		try
		{
			string selectCommandText = " SELECT  SMS_Code As [SMS Code] , Screen_Name as [Screen Name] , Mode as [Mode] , SMS_Recipient as [SMS Recipient] , Send_SMS as [Send SMS] , IsBranded as [Is Branded] , SMS as [SMS] , PhoneNumber as [Phone Number]     FROM         tblSMSConfiguration   where Send_SMS  = 'true'    ORDER BY [SMS Code]  ";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetSMSConfigurationList.ToString());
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

	public DataTable GetCutPieceDiscount(string strCondition = "")
	{
		checked
		{
			try
			{
				string commandText = " select config_value from tblRCMSConfiguration  where config_Name = 'CutPiece_Discount'";
				SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
				DataTable dataTable = new DataTable("dtCustPieceDiscounts");
				DataColumn column = new DataColumn("Sr#", Type.GetType("System.Int32"));
				dataTable.Columns.Add(column);
				column = new DataColumn("FromQty", Type.GetType("System.Double"));
				dataTable.Columns.Add(column);
				column = new DataColumn("ToQty", Type.GetType("System.Double"));
				dataTable.Columns.Add(column);
				column = new DataColumn("DistPercentage", Type.GetType("System.Double"));
				dataTable.Columns.Add(column);
				if (!Information.IsNothing(sqlDataReader) && sqlDataReader.HasRows)
				{
					sqlDataReader.Read();
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(sqlDataReader["config_value"].ToString(), "", TextCompare: true) != 0)
					{
						string[] array = sqlDataReader["config_value"].ToString().Split('|');
						int num = array.Length - 1;
						int num2 = 0;
						while (true)
						{
							int num3 = num2;
							int num4 = num;
							if (num3 > num4)
							{
								break;
							}
							string[] array2 = array[num2].Split(',');
							int num5 = array2.Length - 1;
							int num6 = 0;
							while (true)
							{
								int num7 = num6;
								num4 = num5;
								if (num7 > num4)
								{
									break;
								}
								DataRow dataRow = dataTable.NewRow();
								dataRow["SR#"] = RuntimeHelpers.GetObjectValue(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(array2[0].ToString(), "", TextCompare: true) == 0, 0, array2[0].ToString()));
								dataRow["FromQty"] = RuntimeHelpers.GetObjectValue(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(array2[1].ToString(), "", TextCompare: true) == 0, 0, array2[1].ToString()));
								dataRow["ToQty"] = RuntimeHelpers.GetObjectValue(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(array2[2].ToString(), "", TextCompare: true) == 0, 0, array2[2].ToString()));
								dataRow["DistPercentage"] = RuntimeHelpers.GetObjectValue(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(array2[3].ToString(), "", TextCompare: true) == 0, 0, array2[3].ToString()));
								dataTable.Rows.Add(dataRow);
								num6++;
							}
							num2++;
						}
					}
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
			}
		}
	}

	public DataTable GetRetailPriceMethodologyList(string strCondition = "")
	{
		try
		{
			string selectCommandText = " SELECT cboID AS [Retail Price Methodology ID], " + global::Utility.Utility.gstrInputLanguage + "  AS [Retail Price Methodology Title], sortorder AS [Sort Order], comments AS Comments, readonly AS [Read Only]  FROM         cboTableCollection  where cboTableName = 'cboRetailPriceMethodology' ORDER BY [Sort Order] , [Retail Price Methodology Title]";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetProductCodeDataTypeList.ToString());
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

	public DataTable GetScanningModes(string strCondition = "")
	{
		try
		{
			string selectCommandText = " SELECT     cboID AS [Scanning Mode ID], " + global::Utility.Utility.gstrInputLanguage + "  AS [Scanning Mode Name], sortorder AS [Sort Order], comments AS Comments, readonly AS [Read Only]  FROM         cboTableCollection  where cboTableName = 'Defualt_Scanning_Mode' ORDER BY [Sort Order] , [Scanning Mode Name]";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetScanningModesList.ToString());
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

	public DataTable GetShopBasedInventory(string strCondition = "")
	{
		try
		{
			string selectCommandText = " SELECT cboID AS [Negative Inventory ID], " + global::Utility.Utility.gstrInputLanguage + "  AS [Negative Inventory Title], sortorder AS [Sort Order], comments AS Comments, readonly AS [Read Only]  FROM         cboTableCollection  where cboTableName = 'cboNegativeInventoryForShop' ORDER BY [Sort Order] , [Negative Inventory Title]";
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

	public DataTable GetLineItemBasedInventory(string strCondition = "")
	{
		try
		{
			string selectCommandText = " SELECT cboID AS [Negative Inventory ID], " + global::Utility.Utility.gstrInputLanguage + "  AS [Negative Inventory Title], sortorder AS [Sort Order], comments AS Comments, readonly AS [Read Only]  FROM         cboTableCollection  where cboTableName = 'cboNegativeInventoryForLineItem' ORDER BY [Sort Order] , [Negative Inventory Title]";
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

	public static DataTable GetCustomerTypeDiscList()
	{
		try
		{
			string selectCommandText = "SELECT     cboID AS [Customer Type Discount ID], isnull(Engl_us,'')  AS [Customer Type Discount Name], Sortorder [Sort Order]  FROM         cboTableCollection  where cboTableName = 'cboCustomerTypeDisc' ORDER BY [Sort Order]";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetDiscountTypeList.ToString());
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
}
