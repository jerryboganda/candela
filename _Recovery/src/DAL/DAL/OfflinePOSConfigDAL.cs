using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace DAL;
public class OfflinePOSConfigDAL
{
	public enum OfflineSessionType
	{
		Manual,
		Auto
	}

	private int Id;

	private string TransType;

	private SaleAndReturn mobjModel;

	private POSCashFlowManagementDAL objDAL;

	public OfflinePOSConfigDAL()
	{
		Id = 0;
		TransType = string.Empty;
		objDAL = new POSCashFlowManagementDAL();
	}

	public bool importConfiguration(string destination, string source, ref frmProgressBar_Dynamic frmPrgBar, int shopID, string PushDiffPriceOfflineTill, string PushDiscountToOfflinetill, string posCode, string condition = "")
	{
		SqlConnection sqlConnection = new SqlConnection(destination);
		string database = sqlConnection.Database;
		SqlConnection sqlConnection2 = new SqlConnection(source);
		string dataSource = sqlConnection2.DataSource;
		string database2 = sqlConnection2.Database;
		string[] array = new string[5];
		if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(sqlConnection2.DataSource.ToUpper(), sqlConnection.DataSource.ToUpper(), TextCompare: true) == 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(sqlConnection2.Database.ToUpper(), sqlConnection.Database.ToUpper(), TextCompare: true) == 0) ? true : false)
		{
			if (frmPrgBar != null)
			{
				frmPrgBar.Close();
			}
			throw new Exception("Shop server and offline till can not be same.");
		}
		sqlConnection.Open();
		string text = "";
		SqlDataReader sqlDataReader = null;
		string commandText = "select *  from tblComputerList where computer_name = Host_Name()    ";
		sqlDataReader = SQLHelper.ExecuteReader(destination, CommandType.Text, commandText, null);
		if (sqlDataReader.HasRows)
		{
			sqlDataReader.Read();
			text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(" InvoicePrinterName = '" + sqlDataReader["InvoicePrinterName"].ToString(), "' , InvoiceType= '"), sqlDataReader["InvoiceType"].ToString()), "' , TopMargin= "), Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(sqlDataReader["TopMargin"].ToString(), "", TextCompare: true) == 0, 0.0, RuntimeHelpers.GetObjectValue(sqlDataReader["TopMargin"]))), " , RightMargin= "), Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(sqlDataReader["RightMargin"].ToString(), "", TextCompare: true) == 0, 0.0, RuntimeHelpers.GetObjectValue(sqlDataReader["RightMargin"]))), " , LeftMargin= "), Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(sqlDataReader["LeftMargin"].ToString(), "", TextCompare: true) == 0, 0.0, RuntimeHelpers.GetObjectValue(sqlDataReader["LeftMargin"]))), " , InvoiceHeight= "), Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(sqlDataReader["InvoiceHeight"].ToString(), "", TextCompare: true) == 0, 0.0, RuntimeHelpers.GetObjectValue(sqlDataReader["InvoiceHeight"]))), " , InvoiceWidth= "), Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(sqlDataReader["InvoiceWidth"].ToString(), "", TextCompare: true) == 0, 0.0, RuntimeHelpers.GetObjectValue(sqlDataReader["InvoiceWidth"]))), " , BottomMargin= "), Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(sqlDataReader["BottomMargin"].ToString(), "", TextCompare: true) == 0, 0.0, RuntimeHelpers.GetObjectValue(sqlDataReader["BottomMargin"]))), " , PortInfo= '"), sqlDataReader["PortInfo"].ToString()), "' "), " ,Sec_InvoicePrinterName = '"), sqlDataReader["Sec_InvoicePrinterName"].ToString()), "' , Sec_InvoiceType= '"), sqlDataReader["Sec_InvoiceType"].ToString()), "' , Sec_TopMargin= "), Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(sqlDataReader["Sec_TopMargin"].ToString(), "", TextCompare: true) == 0, 0.0, RuntimeHelpers.GetObjectValue(sqlDataReader["Sec_TopMargin"]))), " , Sec_RightMargin= "), Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(sqlDataReader["Sec_RightMargin"].ToString(), "", TextCompare: true) == 0, 0.0, RuntimeHelpers.GetObjectValue(sqlDataReader["Sec_RightMargin"]))), " , Sec_LeftMargin= "), Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(sqlDataReader["Sec_LeftMargin"].ToString(), "", TextCompare: true) == 0, 0.0, RuntimeHelpers.GetObjectValue(sqlDataReader["Sec_LeftMargin"]))), " , Sec_InvoiceHeight= "), Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(sqlDataReader["Sec_InvoiceHeight"].ToString(), "", TextCompare: true) == 0, 0.0, RuntimeHelpers.GetObjectValue(sqlDataReader["Sec_InvoiceHeight"]))), " , Sec_InvoiceWidth= "), Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(sqlDataReader["Sec_InvoiceWidth"].ToString(), "", TextCompare: true) == 0, 0.0, RuntimeHelpers.GetObjectValue(sqlDataReader["Sec_InvoiceWidth"]))), " , Sec_BottomMargin= "), Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(sqlDataReader["Sec_BottomMargin"].ToString(), "", TextCompare: true) == 0, 0.0, RuntimeHelpers.GetObjectValue(sqlDataReader["Sec_BottomMargin"]))));
		}
		sqlDataReader.Close();
		int num = 0;
		if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(PushDiffPriceOfflineTill.ToUpper(), "TRUE", TextCompare: true) == 0)
		{
			try
			{
				SqlDataReader sqlDataReader2 = null;
				string commandText2 = "select Count(OfflineSyncId) as count  from tblOfflineSync where TableName='tblDefProductPrice' and OfflinePOSCode='" + posCode.ToString() + "'";
				sqlDataReader2 = SQLHelper.ExecuteReader(source, CommandType.Text, commandText2, null);
				if (sqlDataReader2.HasRows)
				{
					sqlDataReader2.Read();
					num = Conversions.ToInteger(sqlDataReader2["count"]);
				}
				sqlDataReader2.Close();
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
		}
		int num2 = 0;
		if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(PushDiffPriceOfflineTill.ToUpper(), "TRUE", TextCompare: true) == 0)
		{
			try
			{
				SqlDataReader sqlDataReader3 = null;
				string commandText2 = "select Count(OfflineSyncId) as count  from tblOfflineSync where TableName='tblDefProductPriceShopBased' and OfflinePOSCode='" + posCode.ToString() + "'";
				sqlDataReader3 = SQLHelper.ExecuteReader(source, CommandType.Text, commandText2, null);
				if (sqlDataReader3.HasRows)
				{
					sqlDataReader3.Read();
					num2 = Conversions.ToInteger(sqlDataReader3["count"]);
				}
				sqlDataReader3.Close();
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				throw ex4;
			}
		}
		int num3 = 0;
		if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(PushDiffPriceOfflineTill.ToUpper(), "TRUE", TextCompare: true) == 0) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(PushDiscountToOfflinetill.ToUpper(), "TRUE", TextCompare: true) == 0))
		{
			try
			{
				SqlDataReader sqlDataReader4 = null;
				string commandText2 = "select Count(OfflineSyncId) as count  from tblOfflineSync where TableName='tblDefDiscounts' and OfflinePOSCode='" + posCode.ToString() + "'";
				sqlDataReader4 = SQLHelper.ExecuteReader(source, CommandType.Text, commandText2, null);
				if (sqlDataReader4.HasRows)
				{
					sqlDataReader4.Read();
					num3 = Conversions.ToInteger(sqlDataReader4["count"]);
				}
				sqlDataReader4.Close();
			}
			catch (Exception ex5)
			{
				ProjectData.SetProjectError(ex5);
				Exception ex6 = ex5;
				throw ex6;
			}
		}
		SqlTransaction trans = sqlConnection.BeginTransaction();
		checked
		{
			try
			{
				frmPrgBar.PB.Maximum = 122;
				frmPrgBar.lblStatus.Text = "Creating link server\"";
				Application.DoEvents();
				string empty = string.Empty;
				string empty2 = string.Empty;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataSource.ToUpper(), sqlConnection.DataSource.ToUpper(), TextCompare: true) != 0)
				{
					empty = "use master; SELECT * FROM sysservers where srvname='" + dataSource.Split('\\')[0] + "' and datasource  = N'" + dataSource + "'";
					DataRow dataRow = new DALReports().ReturnDataRow(empty, trans);
					if (dataRow == null)
					{
						string commandText3 = "use master; if exists (SELECT * FROM sysservers where srvname='" + dataSource.Split('\\')[0] + "') begin EXEC sp_dropserver @server=N'" + dataSource.Split('\\')[0] + "' end;";
						SQLHelper.ExecuteNonQuery(destination, CommandType.Text, commandText3, null);
						empty = "EXEC sp_addlinkedserver @server=N'" + dataSource.Split('\\')[0] + "',@srvproduct=N'',@provider=N'SQLNCLI',@datasrc=N'" + dataSource + "';";
						SQLHelper.ExecuteNonQuery(destination, CommandType.Text, empty, null);
					}
					empty2 = "[" + dataSource.Split('\\')[0] + "].[" + database2 + "]";
					trans.Connection.ChangeDatabase(database);
				}
				else
				{
					empty2 = "[" + database2 + "]";
				}
				Application.DoEvents();
				frmPrgBar.PB.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "Adding Shop Server Information at Offline Till";
				AddShopServerInfo(source, ref trans);
				Application.DoEvents();
				frmPrgBar.PB.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "Removing Constraints";
				empty = " SELECT OBJECT_NAME(OBJECT_ID) AS NameofConstraint,  SCHEMA_NAME(schema_id) AS SchemaName,  OBJECT_NAME(parent_object_id) AS TableName,  type_desc AS ConstraintType, type,  'Alter table ' + OBJECT_NAME(parent_object_id) + ' DRop Constraint ' + OBJECT_NAME(OBJECT_ID) as constraints FROM sys.objects  WHERE type in ('F','D') and OBJECT_NAME(OBJECT_ID) not in ('DF_tblSalesNPTill_IsScanned','DF_tblSalesHolding_CreditAmount','DF_tblSalesHolding_IsMultiplePayment')   order by tablename ";
				string text2 = string.Empty;
				DataTable dataTable = new DALReports().GetDataTable(empty, trans);
				long RecrodAffected;
				foreach (DataRow row in dataTable.Rows)
				{
					try
					{
						SqlTransaction trans2 = trans;
						string commandText4 = Conversions.ToString(row["constraints"]);
						RecrodAffected = 0L;
						SQLHelper.ExecuteNonQuery(trans2, CommandType.Text, commandText4, null, ref RecrodAffected);
					}
					catch (Exception ex7)
					{
						ProjectData.SetProjectError(ex7);
						Exception ex8 = ex7;
						text2 = ((text2.Length != 0) ? Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text2, Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" , ", row["constraints"]))) : Conversions.ToString(row["constraints"]));
						ProjectData.ClearProjectError();
					}
				}
				if (text2.Length > 0)
				{
					throw new Exception("Remove these constraints manually " + text2);
				}
				Application.DoEvents();
				frmPrgBar.PB.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "tbldefTaxCodes";
				empty = " truncate table tbldefTaxCodes ; insert into tbldefTaxCodes  (ID,Name,Code,IsSelected,DefaultValue,ApplicableFor,Description)  select ID,Name,Code,IsSelected,DefaultValue,ApplicableFor,Description  from " + empty2 + ".dbo.tbldefTaxCodes";
				SqlTransaction trans3 = trans;
				string commandText5 = empty;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans3, CommandType.Text, commandText5, null, ref RecrodAffected);
				Application.DoEvents();
				frmPrgBar.PB.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "tbldefreturnreasons";
				empty = " truncate table tbldefreturnreasons ; set identity_insert tbldefreturnreasons on  insert into tbldefreturnreasons  (ReasonID, ReasonDescription, EnteredDate, EnteredBy, EditedDate, EditedBy, sort_order)  select ReasonID, ReasonDescription, EnteredDate, EnteredBy, EditedDate, EditedBy, sort_order  from " + empty2 + ".dbo.tbldefreturnreasons set identity_insert tbldefreturnreasons off ";
				SqlTransaction trans4 = trans;
				string commandText6 = empty;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans4, CommandType.Text, commandText6, null, ref RecrodAffected);
				Application.DoEvents();
				frmPrgBar.PB.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "tblDefLoyaltyClubThershold";
				empty = " truncate table tblDefLoyaltyClubThershold ; set identity_insert tblDefLoyaltyClubThershold on  insert into tblDefLoyaltyClubThershold  (ThersholdID, member_type_id, UpgradationPoints, UpgradeToType, BonusPointPer, CardDuplicationPoints, Description, CreationDate, ModificationDate)  select ThersholdID, member_type_id, UpgradationPoints, UpgradeToType, BonusPointPer, CardDuplicationPoints, Description, CreationDate, ModificationDate  from " + empty2 + ".dbo.tblDefLoyaltyClubThershold set identity_insert tblDefLoyaltyClubThershold off ";
				SqlTransaction trans5 = trans;
				string commandText7 = empty;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans5, CommandType.Text, commandText7, null, ref RecrodAffected);
				Application.DoEvents();
				frmPrgBar.PB.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "tblProductRFID";
				empty = " truncate table tblProductRFID ; set identity_insert tblProductRFID on  insert into tblProductRFID  (ProductRFID,ProductItemID,RFID,BatchNo,ExpiryDate,ShopID,DocumentID,DocumentRef,EnteredDateTime)  select ProductRFID,ProductItemID,RFID,BatchNo,ExpiryDate,ShopID,DocumentID,DocumentRef,EnteredDateTime  from " + empty2 + ".dbo.tblProductRFID set identity_insert tblProductRFID off ";
				SqlTransaction trans6 = trans;
				string commandText8 = empty;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans6, CommandType.Text, commandText8, null, ref RecrodAffected);
				Application.DoEvents();
				frmPrgBar.PB.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "tblDefDoctors";
				empty = " truncate table tblDefDoctors ; set identity_insert tblDefDoctors on  insert into tblDefDoctors  (DoctorID, Salutation,FirstName, LastName, Specialization, Education, Mobile1, Mobile2, Landline, Description, EnteredDate, EnteredBy, EditedDate, EditedBy)  select DoctorID, Salutation,FirstName, LastName, Specialization, Education, Mobile1, Mobile2, Landline, Description, EnteredDate, EnteredBy, EditedDate, EditedBy  from " + empty2 + ".dbo.tblDefDoctors set identity_insert tblDefDoctors off ";
				SqlTransaction trans7 = trans;
				string commandText9 = empty;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans7, CommandType.Text, commandText9, null, ref RecrodAffected);
				Application.DoEvents();
				frmPrgBar.PB.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "tblDefDeliveryMan";
				empty = " truncate table tblDefDeliveryMan ; set identity_insert tblDefDeliveryMan on  insert into tblDefDeliveryMan  (DeliveryManID, FirstName, LastName, Mobile1, Mobile2, Description, EnteredDate, EnteredBy, EditedDate, EditedBy, ShopID)  select DeliveryManID, FirstName, LastName, Mobile1, Mobile2, Description, EnteredDate, EnteredBy, EditedDate, EditedBy, ShopID  from " + empty2 + ".dbo.tblDefDeliveryMan set identity_insert tblDefDeliveryMan off ";
				SqlTransaction trans8 = trans;
				string commandText10 = empty;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans8, CommandType.Text, commandText10, null, ref RecrodAffected);
				Application.DoEvents();
				frmPrgBar.PB.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "tblDefLoyaltyClubPromoPoints";
				empty = " truncate table tblDefLoyaltyClubPromoPoints ; set identity_insert tblDefLoyaltyClubPromoPoints on  insert into tblDefLoyaltyClubPromoPoints  (PromoID, EventID, EventName,ValidFrom,ValidTo,IsHOPromoPoints,HoPromoPoints,SMS)  select PromoID, EventID, EventName,ValidFrom,ValidTo,IsHOPromoPoints,HoPromoPoints,SMS  from " + empty2 + ".dbo.tblDefLoyaltyClubPromoPoints set identity_insert tblDefLoyaltyClubPromoPoints off ";
				SqlTransaction trans9 = trans;
				string commandText11 = empty;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans9, CommandType.Text, commandText11, null, ref RecrodAffected);
				Application.DoEvents();
				frmPrgBar.PB.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "tblDefLoyaltyClubPromoPointsDetail";
				empty = " truncate table tblDefLoyaltyClubPromoPointsDetail ; set identity_insert tblDefLoyaltyClubPromoPointsDetail on  insert into tblDefLoyaltyClubPromoPointsDetail  (PromoDtlID, PromoID, LineItemID,PromoPoints)  select PromoDtlID, PromoID, LineItemID,PromoPoints  from " + empty2 + ".dbo.tblDefLoyaltyClubPromoPointsDetail set identity_insert tblDefLoyaltyClubPromoPointsDetail off ";
				SqlTransaction trans10 = trans;
				string commandText12 = empty;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans10, CommandType.Text, commandText12, null, ref RecrodAffected);
				Application.DoEvents();
				frmPrgBar.PB.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "tblPersonInCharge";
				empty = " truncate table tblPersonInCharge ; set identity_insert tblPersonInCharge ON insert into tblPersonInCharge  (ID,SupplierID,PrsnInChargeId,Name,Designation,Phone,Email,Area,Remarks)  select ID,SupplierID,PrsnInChargeId,Name,Designation,Phone,Email,Area,Remarks  from " + empty2 + ".dbo.tblPersonInCharge set identity_insert tblPersonInCharge OFF ";
				SqlTransaction trans11 = trans;
				string commandText13 = empty;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans11, CommandType.Text, commandText13, null, ref RecrodAffected);
				Application.DoEvents();
				frmPrgBar.PB.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "tblBlockPrdctsForSale";
				empty = " truncate table tblBlockPrdctsForSale ; set identity_insert tblBlockPrdctsForSale ON insert into tblBlockPrdctsForSale  (Block_Product_Id,Product_Item_Id,Blocked_Time,User_Id,ShopID)  select Block_Product_Id,Product_Item_Id,Blocked_Time,User_Id,ShopID  from " + empty2 + ".dbo.tblBlockPrdctsForSale set identity_insert tblBlockPrdctsForSale OFF ";
				SqlTransaction trans12 = trans;
				string commandText14 = empty;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans12, CommandType.Text, commandText14, null, ref RecrodAffected);
				Application.DoEvents();
				frmPrgBar.PB.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "tblRequisitionRequestDetail";
				empty = " truncate table tblRequisitionRequestDetail ; insert into tblRequisitionRequestDetail  (ro_detail_id,ro_id,product_item_id,row_qty,approved_qty,comments,shop_id,EnteredDateTime,EnteredUserID)  select ro_detail_id,ro_id,product_item_id,row_qty,approved_qty,comments,shop_id,EnteredDateTime,EnteredUserID  from " + empty2 + ".dbo.tblRequisitionRequestDetail";
				SqlTransaction trans13 = trans;
				string commandText15 = empty;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans13, CommandType.Text, commandText15, null, ref RecrodAffected);
				Application.DoEvents();
				frmPrgBar.PB.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "tblRequisitionRequest";
				empty = " truncate table tblRequisitionRequest ; insert into tblRequisitionRequest  (ro_id,ro_date,rq_status,approved_status,comments,ro_ref_no,shop_id,UserId,EnteredDateTime,EnteredUserID,is_consolidate_by,is_consolidate,consolidate_date,Requisition_Source )  select ro_id,ro_date,rq_status,approved_status,comments,ro_ref_no,shop_id,UserId,EnteredDateTime,EnteredUserID,is_consolidate_by,is_consolidate,consolidate_date,Requisition_Source   from " + empty2 + ".dbo.tblRequisitionRequest";
				SqlTransaction trans14 = trans;
				string commandText16 = empty;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans14, CommandType.Text, commandText16, null, ref RecrodAffected);
				Application.DoEvents();
				frmPrgBar.PB.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "tblTemplate";
				empty = " truncate table tblTemplate ; set identity_insert tblTemplate ON insert into tblTemplate  (Id,TemplateCode,TemplateName,SupplierId,StartDate)  select Id,TemplateCode,TemplateName,SupplierId,StartDate  from " + empty2 + ".dbo.tblTemplate set identity_insert tblTemplate OFF ";
				SqlTransaction trans15 = trans;
				string commandText17 = empty;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans15, CommandType.Text, commandText17, null, ref RecrodAffected);
				Application.DoEvents();
				frmPrgBar.PB.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "tblDetailTemplate";
				empty = " truncate table tblDetailTemplate ; set identity_insert tblDetailTemplate ON insert into tblDetailTemplate  (id,P_Id,ProductItemId,MinQuantity,MaxQuantity,DiscountPrice,Sampling,Scheme,FOC,Vendor_Code)  select id,P_Id,ProductItemId,MinQuantity,MaxQuantity,DiscountPrice,Sampling,Scheme,FOC,Vendor_Code  from " + empty2 + ".dbo.tblDetailTemplate set identity_insert tblDetailTemplate OFF ";
				SqlTransaction trans16 = trans;
				string commandText18 = empty;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans16, CommandType.Text, commandText18, null, ref RecrodAffected);
				Application.DoEvents();
				frmPrgBar.PB.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "tblCouponMaster";
				empty = " truncate table tblCouponMaster ; set identity_insert tblCouponMaster on  insert into tblCouponMaster  (CouponID, CouponCode, Disc_Amt_limit,Validfrom,ValidTo,EnteredDateTime,EnteredID,IsLoyaltyCoupan)  select CouponID, CouponCode, Disc_Amt_limit,Validfrom,ValidTo,EnteredDateTime,EnteredID,IsLoyaltyCoupan  from " + empty2 + ".dbo.tblCouponMaster set identity_insert tblCouponMaster off ";
				SqlTransaction trans17 = trans;
				string commandText19 = empty;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans17, CommandType.Text, commandText19, null, ref RecrodAffected);
				Application.DoEvents();
				frmPrgBar.PB.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "tblCouponLineItemDtl";
				empty = " truncate table tblCouponLineItemDtl ; set identity_insert tblCouponLineItemDtl on  insert into tblCouponLineItemDtl  (CouponLineItemID, CoupnID, LineItemID,Disc_Per)  select CouponLineItemID, CoupnID, LineItemID,Disc_Per  from " + empty2 + ".dbo.tblCouponLineItemDtl set identity_insert tblCouponLineItemDtl off ";
				SqlTransaction trans18 = trans;
				string commandText20 = empty;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans18, CommandType.Text, commandText20, null, ref RecrodAffected);
				Application.DoEvents();
				frmPrgBar.PB.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "tblCouponDtl";
				empty = " truncate table tblCouponDtl ; set identity_insert tblCouponDtl on  insert into tblCouponDtl  (CouponDtlID, CouponID, CouponNo,Status,shop_id)  select CouponDtlID, CouponID, CouponNo,Status,shop_id  from " + empty2 + ".dbo.tblCouponDtl set identity_insert tblCouponDtl off ";
				SqlTransaction trans19 = trans;
				string commandText21 = empty;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans19, CommandType.Text, commandText21, null, ref RecrodAffected);
				Application.DoEvents();
				frmPrgBar.PB.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "tbldefCustomerPatients";
				empty = " truncate table tbldefCustomerPatients ; set identity_insert tbldefCustomerPatients on  insert into tbldefCustomerPatients  (patientid, customerid, firstname, lastname, mobile1, mobile2, description, customershopid,enteredby, entereddate, editedby, editeddate)  select patientid, customerid, firstname, lastname, mobile1, mobile2, description, customershopid,enteredby, entereddate, editedby, editeddate  from " + empty2 + ".dbo.tbldefCustomerPatients set identity_insert tbldefCustomerPatients off ";
				SqlTransaction trans20 = trans;
				string commandText22 = empty;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans20, CommandType.Text, commandText22, null, ref RecrodAffected);
				Application.DoEvents();
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PB.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "tblOfflinePosInfo";
				empty = " truncate table tblOfflinePosInfo ; insert into tblOfflinePosInfo  (POSCode,ConnectionInfo,DefaultConnectionMode)  select POSCode,ConnectionInfo,DefaultConnectionMode  from " + empty2 + ".dbo.tblOfflinePosInfo";
				SqlTransaction trans21 = trans;
				string commandText23 = empty;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans21, CommandType.Text, commandText23, null, ref RecrodAffected);
				Application.DoEvents();
				frmPrgBar.PB.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "cboProductAcquireType";
				empty = "truncate table cboProductAcquireType; set identity_insert cboProductAcquireType on;  insert into cboProductAcquireType  (Product_Acquire_Type_ID,field_name,field_code,sort_order,comments,  readonly)   select Product_Acquire_Type_ID,field_name,field_code,sort_order,comments,  readonly  from " + empty2 + ".dbo.cboProductAcquireType; set identity_insert cboProductAcquireType off";
				SqlTransaction trans22 = trans;
				string commandText24 = empty;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans22, CommandType.Text, commandText24, null, ref RecrodAffected);
				Application.DoEvents();
				frmPrgBar.PB.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "cboProductGender";
				empty = " truncate table cboProductGender;  set identity_insert cboProductGender on;  insert into cboProductGender   (Product_Gender_ID, field_name,  field_code,  sort_order,  comments,  readonly,   EnteredDate, EnteredBy, EditedDate, EditedBy)  select Product_Gender_ID,  field_name,  field_code,  sort_order,  comments,  readonly,  EnteredDate, EnteredBy, EditedDate, EditedBy  from  " + empty2 + ".dbo.cboProductGender ; set identity_insert cboProductGender off;";
				SqlTransaction trans23 = trans;
				string commandText25 = empty;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans23, CommandType.Text, commandText25, null, ref RecrodAffected);
				Application.DoEvents();
				frmPrgBar.PB.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "cboProductLifeType";
				empty = " truncate table cboProductLifeType; set identity_insert cboProductLifeType on;  insert into cboProductLifeType   (Product_Life_Type_ID,  field_name,  field_code,  sort_order,  comments,  readonly,     EnteredDate, EnteredBy, EditedDate, EditedBy)  select Product_Life_Type_ID,  field_name,  field_code,  sort_order,  comments,  readonly,  EnteredDate, EnteredBy, EditedDate, EditedBy  from  " + empty2 + ".dbo.cboProductLifeType ;  set identity_insert cboProductLifeType off;";
				SqlTransaction trans24 = trans;
				string commandText26 = empty;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans24, CommandType.Text, commandText26, null, ref RecrodAffected);
				Application.DoEvents();
				frmPrgBar.PB.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "tblDefTemplate";
				empty = " truncate table tblDefTemplate; set identity_insert tblDefTemplate on; insert into tblDefTemplate   (template_id,  field_name,  field_code,  sort_order, line_item_id,   EnteredDate, EnteredBy, EditedDate, EditedBy)  select template_id,  field_name,  field_code,  sort_order,  line_item_id,  EnteredDate, EnteredBy, EditedDate, EditedBy  from  " + empty2 + ".dbo.tblDefTemplate ;  set identity_insert tblDefTemplate off;";
				SqlTransaction trans25 = trans;
				string commandText27 = empty;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans25, CommandType.Text, commandText27, null, ref RecrodAffected);
				if (num2 <= 0)
				{
					Application.DoEvents();
					frmPrgBar.PB.Value++;
					Application.DoEvents();
					frmPrgBar.lblStatus.Text = "tblDefProductPriceShopBased";
					empty = " truncate table tblDefProductPriceShopBased; set identity_insert tblDefProductPriceShopBased on; insert into tblDefProductPriceShopBased  (Shop_product_price_id,Shop_id,Item_id,Price,Last_updated)  select Shop_product_price_id,Shop_id,Item_id,Price,Last_updated  from " + empty2 + ".dbo.tblDefProductPriceShopBased  set identity_insert tblDefProductPriceShopBased off;";
					SqlTransaction trans26 = trans;
					string commandText28 = empty;
					RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(trans26, CommandType.Text, commandText28, null, ref RecrodAffected);
				}
				Application.DoEvents();
				frmPrgBar.PB.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "tblDefProductPriceCustomerBased";
				empty = " truncate table tblDefProductPriceCustomerBased; set identity_insert tblDefProductPriceCustomerBased on; insert into tblDefProductPriceCustomerBased   (customer_product_price_id,  customer_id,  shop_id,  Item_id,  Price,  Last_updated)   select customer_product_price_id,  customer_id, shop_id,  Item_id,  Price,  Last_updated  from  " + empty2 + ".dbo.tblDefProductPriceCustomerBased ;  set identity_insert tblDefProductPriceCustomerBased off;";
				SqlTransaction trans27 = trans;
				string commandText29 = empty;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans27, CommandType.Text, commandText29, null, ref RecrodAffected);
				Application.DoEvents();
				frmPrgBar.PB.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "tblDefProductAssembly";
				empty = " truncate table tblDefProductAssembly; set identity_insert tblDefProductAssembly on; insert into tblDefProductAssembly   (Product_Assembly_ID,  Product_Item_ID_Assembly,  Product_Item_ID_Part,  Quantity,  Start_Date, AssemblyConsumptionLevel)   select Product_Assembly_ID,  Product_Item_ID_Assembly,  Product_Item_ID_Part,  Quantity,  Start_Date, AssemblyConsumptionLevel  from  " + empty2 + ".dbo.tblDefProductAssembly ;  set identity_insert tblDefProductAssembly off;";
				SqlTransaction trans28 = trans;
				string commandText30 = empty;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans28, CommandType.Text, commandText30, null, ref RecrodAffected);
				Application.DoEvents();
				frmPrgBar.PB.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "cboBudgetPeriod";
				empty = " truncate table cboBudgetPeriod; set identity_insert cboBudgetPeriod on; insert into cboBudgetPeriod   (budget_period_id,  field_name,  field_code,  sort_order,  comments,  read_only)   select budget_period_id,  field_name,  field_code,  sort_order,  comments,  read_only from  " + empty2 + ".dbo.cboBudgetPeriod ;  set identity_insert cboBudgetPeriod off;";
				SqlTransaction trans29 = trans;
				string commandText31 = empty;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans29, CommandType.Text, commandText31, null, ref RecrodAffected);
				Application.DoEvents();
				frmPrgBar.PB.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "tblRCMSConfiguration";
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(condition, "OfflineTill", TextCompare: true) == 0)
				{
					SqlDataReader sqlDataReader5 = null;
					empty = "select isnull(config_value,'') as config_value  from tblRCMSConfiguration where config_name in('CANDELA_ID','CANDELA_ID1','CANDELA_ID2','CANDELA_ID3','schema_version')";
					sqlDataReader5 = SQLHelper.ExecuteReader(destination, CommandType.Text, empty, null);
					if (sqlDataReader5.HasRows)
					{
						sqlDataReader5.Read();
						array[0] = sqlDataReader5["config_value"].ToString();
						sqlDataReader5.Read();
						array[1] = sqlDataReader5["config_value"].ToString();
						sqlDataReader5.Read();
						array[2] = sqlDataReader5["config_value"].ToString();
						sqlDataReader5.Read();
						array[3] = sqlDataReader5["config_value"].ToString();
						sqlDataReader5.Read();
						array[4] = sqlDataReader5["config_value"].ToString();
					}
					sqlDataReader5.Close();
				}
				empty = " truncate table tblRCMSConfiguration; set identity_insert tblRCMSConfiguration on; insert into tblRCMSConfiguration   (config_id,  config_no,  config_name,  config_value)   select config_id,  config_no,  config_name,  config_value  from  " + empty2 + ".dbo.tblRCMSConfiguration ;  set identity_insert tblRCMSConfiguration off;";
				SqlTransaction trans30 = trans;
				string commandText32 = empty;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans30, CommandType.Text, commandText32, null, ref RecrodAffected);
				Application.DoEvents();
				frmPrgBar.PB.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "tblconfigCreditCardMachine";
				empty = " truncate table tblconfigCreditCardMachine; insert into tblconfigCreditCardMachine   (id,DeviceName,BaudRate )   select id,DeviceName,BaudRate  from  " + empty2 + ".dbo.tblconfigCreditCardMachine ; ";
				Application.DoEvents();
				frmPrgBar.PB.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "tblComputerList";
				empty = " truncate table tblComputerList; set identity_insert tblComputerList on; insert into tblComputerList   (computer_id,  computer_name,  POS_code,  ISHeadOfficeComputer,  computer_Type,  InvoicePrinterName,  InvoiceType,  TopMargin,  BottomMargin,  LeftMargin,  RightMargin,  InvoiceHeight,  InvoiceWidth,  Sec_InvoicePrinterName,  Sec_InvoiceType,  Sec_TopMargin,  Sec_BottomMargin,  Sec_LeftMargin,  Sec_RightMargin,  Sec_InvoiceHeight,  Sec_InvoiceWidth,  NP_Till,  PortInfo, shop_id ,IsOfflineTill,CCMachineName,ServerName,CCDeviceID,MerchantId,POSID, InActive,FBRLineItemID)   select computer_id,  computer_name,  POS_code,  ISHeadOfficeComputer,  computer_Type,  InvoicePrinterName,  InvoiceType,  TopMargin,  BottomMargin,  LeftMargin,  RightMargin,  InvoiceHeight,  InvoiceWidth,  Sec_InvoicePrinterName,  Sec_InvoiceType,  Sec_TopMargin,  Sec_BottomMargin,  Sec_LeftMargin,  Sec_RightMargin,  Sec_InvoiceHeight,  Sec_InvoiceWidth,  NP_Till,  PortInfo,shop_id, IsOfflineTill,CCMachineName,ServerName,CCDeviceID,MerchantId,POSID, InActive,FBRLineItemID  from  " + empty2 + ".dbo.tblComputerList ;  set identity_insert tblComputerList off;";
				SqlTransaction trans31 = trans;
				string commandText33 = empty;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans31, CommandType.Text, commandText33, null, ref RecrodAffected);
				Application.DoEvents();
				frmPrgBar.PB.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "tblDefAgeGroups";
				empty = " truncate table tblDefAgeGroups; set identity_insert tblDefAgeGroups on; insert into tblDefAgeGroups   (age_group_id,  line_item_id,  field_name,  field_code,  sort_order,  comments,  readonly,   EnteredDate, EnteredBy, EditedDate, EditedBy)  select age_group_id,  line_item_id,  field_name,  field_code,  sort_order,  comments,  readonly,  EnteredDate, EnteredBy, EditedDate, EditedBy  from  " + empty2 + ".dbo.tblDefAgeGroups ;  set identity_insert tblDefAgeGroups off;";
				SqlTransaction trans32 = trans;
				string commandText34 = empty;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans32, CommandType.Text, commandText34, null, ref RecrodAffected);
				Application.DoEvents();
				frmPrgBar.PB.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "tblDefCalendarSeasons";
				empty = " truncate table tblDefCalendarSeasons; set identity_insert tblDefCalendarSeasons on; insert into tblDefCalendarSeasons  (calendar_season_id,field_name,field_code,start_season,end_season,sort_order,  comments,readonly,  EnteredDate, EnteredBy, EditedDate, EditedBy)  select calendar_season_id,field_name,field_code,start_season,end_season,sort_order, comments,readonly,  EnteredDate, EnteredBy, EditedDate, EditedBy  from  " + empty2 + ".dbo.tblDefCalendarSeasons ;  set identity_insert tblDefCalendarSeasons off;";
				SqlTransaction trans33 = trans;
				string commandText35 = empty;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans33, CommandType.Text, commandText35, null, ref RecrodAffected);
				Application.DoEvents();
				frmPrgBar.PB.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "tblDefCategory";
				empty = " truncate table tblDefCategory; set identity_insert tblDefCategory on; insert into tblDefCategory   (category_id,  line_item_id,  field_name,  field_code,  sort_order,  comments,  readonly,   EnteredDate, EnteredBy, EditedDate, EditedBy)  select category_id,  line_item_id,  field_name,  field_code,  sort_order,  comments,  readonly,  EnteredDate, EnteredBy, EditedDate, EditedBy  from  " + empty2 + ".dbo.tblDefCategory ;  set identity_insert tblDefCategory off;";
				SqlTransaction trans34 = trans;
				string commandText36 = empty;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans34, CommandType.Text, commandText36, null, ref RecrodAffected);
				Application.DoEvents();
				frmPrgBar.PB.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "tblSerializedInventory";
				empty = "  truncate table tblSerializedInventory; insert into tblSerializedInventory   (SerializedItemID, ProductItemID, SerialNumber, BatchNo, ShopID, Stock)  select SerializedItemID, ProductItemID, SerialNumber, BatchNo, ShopID, Stock  from  " + empty2 + ".dbo.tblSerializedInventory ; ";
				SqlTransaction trans35 = trans;
				string commandText37 = empty;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans35, CommandType.Text, commandText37, null, ref RecrodAffected);
				Application.DoEvents();
				frmPrgBar.PB.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "tblDefCities";
				empty = " truncate table tblDefCities; set identity_insert tblDefCities on; insert into tblDefCities   (city_id,  field_name,  field_code,  city_preference,  sort_order,  comments,  readonly,   EnteredDate, EnteredBy, EditedDate, EditedBy)  select city_id,  field_name,  field_code,  city_preference,  sort_order,  comments,  readonly,  EnteredDate, EnteredBy, EditedDate, EditedBy  from  " + empty2 + ".dbo.tblDefCities ;  set identity_insert tblDefCities off;";
				SqlTransaction trans36 = trans;
				string commandText38 = empty;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans36, CommandType.Text, commandText38, null, ref RecrodAffected);
				Application.DoEvents();
				frmPrgBar.PB.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "tbldefCustomerOrderCustomFields";
				empty = " truncate table tbldefCustomerOrderCustomFields; set identity_insert tbldefCustomerOrderCustomFields on; insert into tbldefCustomerOrderCustomFields   (customfieldid,  labelname,  sortorder,   LabelGroup)  select customfieldid,  labelname,  sortorder,  LabelGroup from  " + empty2 + ".dbo.tbldefCustomerOrderCustomFields ;  set identity_insert tbldefCustomerOrderCustomFields off;";
				SqlTransaction trans37 = trans;
				string commandText39 = empty;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans37, CommandType.Text, commandText39, null, ref RecrodAffected);
				Application.DoEvents();
				frmPrgBar.PB.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "tblDefCityAreas";
				empty = " truncate table tblDefCityAreas; set identity_insert tblDefCityAreas on; insert into tblDefCityAreas   (city_area_id,  city_id,  field_name,  field_code,  sort_order,  comments,  readonly,   EnteredDate, EnteredBy, EditedDate, EditedBy)  select city_area_id,    city_id,  field_name,  field_code,  sort_order,  comments,  readonly,  EnteredDate, EnteredBy, EditedDate, EditedBy  from  " + empty2 + ".dbo.tblDefCityAreas ;  set identity_insert tblDefCityAreas off;";
				SqlTransaction trans38 = trans;
				string commandText40 = empty;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans38, CommandType.Text, commandText40, null, ref RecrodAffected);
				Application.DoEvents();
				frmPrgBar.PB.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "itionsitions";
				empty = "TRUNCATE TABLE tblDefCombinitions;\r\nSET IDENTITY_INSERT tblDefCombinitions ON;\r\nINSERT INTO tblDefCombinitions \r\n    (combinition_id, \r\n     line_item_id, \r\n     field_name, \r\n     field_code, \r\n     sort_order, \r\n     comments, \r\n     readonly, \r\n     Inactive, \r\n     EnteredDate, \r\n     EnteredBy, \r\n     EditedDate, \r\n     EditedBy) \r\nSELECT combinition_id, \r\n       line_item_id, \r\n       field_name, \r\n       field_code, \r\n       sort_order, \r\n       comments, \r\n       readonly, \r\n       Inactive, \r\n       EnteredDate, \r\n       EnteredBy, \r\n       EditedDate, \r\n       EditedBy \r\nFROM " + empty2 + ".dbo.tblDefCombinitions;\r\nSET IDENTITY_INSERT tblDefCombinitions OFF;";
				SqlTransaction trans39 = trans;
				string commandText41 = empty;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans39, CommandType.Text, commandText41, null, ref RecrodAffected);
				Application.DoEvents();
				frmPrgBar.PB.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "tblDefCreditCards";
				empty = " truncate table tblDefCreditCards; set identity_insert tblDefCreditCards on; insert into tblDefCreditCards   (credit_card_id,  field_name,  field_code,  sort_order,  comments,  readonly, ThirdPartyAccount,   EnteredDate,  EnteredBy,  EditedDate,  EditedBy,  CardType,   FinjaCard )  select credit_card_id,  field_name,  field_code,  sort_order,  comments,  readonly,  ThirdPartyAccount,  EnteredDate,  EnteredBy,  EditedDate,  EditedBy,   CardType,   FinjaCard   from  " + empty2 + ".dbo.tblDefCreditCards ;  set identity_insert tblDefCreditCards off;";
				SqlTransaction trans40 = trans;
				string commandText42 = empty;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans40, CommandType.Text, commandText42, null, ref RecrodAffected);
				Application.DoEvents();
				frmPrgBar.PB.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "tblDefDefects";
				empty = " truncate table tblDefDefects; set identity_insert tblDefDefects on; insert into tblDefDefects   (defect_id,  line_item_id,  field_name,  field_code,  sort_order,  comments,  readonly,   EnteredDate,  EnteredBy,  EditedDate,  EditedBy )  select defect_id,  line_item_id,  field_name,  field_code,  sort_order,  comments,  readonly,  EnteredDate,  EnteredBy,  EditedDate,  EditedBy   from  " + empty2 + ".dbo.tblDefDefects ;  set identity_insert tblDefDefects off;";
				SqlTransaction trans41 = trans;
				string commandText43 = empty;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans41, CommandType.Text, commandText43, null, ref RecrodAffected);
				Application.DoEvents();
				frmPrgBar.PB.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "tblDefEmployeeType";
				empty = " truncate table tblDefEmployeeType; set identity_insert tblDefEmployeeType on; insert into tblDefEmployeeType   (employee_type_id,  field_name,  field_code,  sort_order,  comments,  readonly,   EnteredDate, EnteredBy, EditedDate, EditedBy)  select employee_type_id,  field_name,  field_code,  sort_order,  comments,  readonly,  EnteredDate, EnteredBy, EditedDate, EditedBy  from  " + empty2 + ".dbo.tblDefEmployeeType ;  set identity_insert tblDefEmployeeType off;";
				SqlTransaction trans42 = trans;
				string commandText44 = empty;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans42, CommandType.Text, commandText44, null, ref RecrodAffected);
				Application.DoEvents();
				frmPrgBar.PB.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "tblDefLineItems";
				empty = " truncate table tblDefLineItems; set identity_insert tblDefLineItems on; insert into tblDefLineItems   (line_item_id,  field_name,  field_code,  product_code,  sort_order,  comments,  readonly,  gl_acc_LineItem,  IsAssortmentEnabled,IsLoyalityClubItem,IsOneLoadLineItem,   EnteredDate,  EnteredBy,  EditedDate,  EditedBy, IsAllowDecimal,IsJewelleryDepertment,ShopifyCollectionId,IsServiceLineItem)  select line_item_id,  field_name,  field_code,  product_code,  sort_order,  comments,  readonly,  gl_acc_LineItem,  IsAssortmentEnabled,IsLoyalityClubItem,IsOneLoadLineItem,  EnteredDate,  EnteredBy,  EditedDate,  EditedBy , IsAllowDecimal,  IsJewelleryDepertment ,ShopifyCollectionId,IsServiceLineItem from  " + empty2 + ".dbo.tblDefLineItems ;  set identity_insert tblDefLineItems off;";
				SqlTransaction trans43 = trans;
				string commandText45 = empty;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans43, CommandType.Text, commandText45, null, ref RecrodAffected);
				Application.DoEvents();
				frmPrgBar.PB.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "tblDefLocations";
				empty = " truncate table tblDefLocations; set identity_insert tblDefLocations on; insert into tblDefLocations   (location_id,  parent_location_id,  shop_id,  field_name,  field_code,  sort_order,   comments)   select location_id,  parent_location_id,  shop_id,  field_name,  field_code,  sort_order,  comments  from  " + empty2 + ".dbo.tblDefLocations ; set identity_insert tblDefLocations off;";
				SqlTransaction trans44 = trans;
				string commandText46 = empty;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans44, CommandType.Text, commandText46, null, ref RecrodAffected);
				Application.DoEvents();
				frmPrgBar.PB.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "tblDefMemberTypes";
				empty = " truncate table tblDefMemberTypes; set identity_insert tblDefMemberTypes on; insert into tblDefMemberTypes   (member_type_id,  field_name,  field_code,  discount_percentage,  percentage_code,  comments,  readonly,  sort_order,  default_type,  EarningPointsPercentage, TypeCategoryID, IsActive, IsAutoActivate, IsVisibleOnAllShops, IsSecurityOn, IsRedCardType,   EnteredDate, EnteredBy, EditedDate, EditedBy,  IsEmployeeDiscOn, PurchaseLimit, DiscountDuration, QtyLimit, DurationMonths,WholeSale)  select member_type_id,  field_name,  field_code,  discount_percentage,  percentage_code,  comments,  readonly,  sort_order,  default_type,  EarningPointsPercentage, TypeCategoryID, IsActive, IsAutoActivate, IsVisibleOnAllShops, IsSecurityOn, IsRedCardType,  EnteredDate, EnteredBy, EditedDate, EditedBy  ,IsEmployeeDiscOn, PurchaseLimit, DiscountDuration, QtyLimit, DurationMonths,WholeSale from  " + empty2 + ".dbo.tblDefMemberTypes ;  set identity_insert tblDefMemberTypes off;";
				SqlTransaction trans45 = trans;
				string commandText47 = empty;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans45, CommandType.Text, commandText47, null, ref RecrodAffected);
				Application.DoEvents();
				frmPrgBar.PB.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "tblDefPackagingCodes";
				empty = " truncate table tblDefPackagingCodes; set identity_insert tblDefPackagingCodes on; insert into tblDefPackagingCodes  (packaging_code_id,  line_item_id,  field_name,  field_code,  sort_order,  comments,  readonly,  EnteredDate, EnteredBy, EditedDate, EditedBy)  select packaging_code_id,  line_item_id,  field_name,  field_code,  sort_order,  comments,  readonly,  EnteredDate, EnteredBy, EditedDate, EditedBy  from  " + empty2 + ".dbo.tblDefPackagingCodes ;  set identity_insert tblDefPackagingCodes off;";
				SqlTransaction trans46 = trans;
				string commandText48 = empty;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans46, CommandType.Text, commandText48, null, ref RecrodAffected);
				Application.DoEvents();
				frmPrgBar.PB.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "tblDefProductGroups";
				empty = " truncate table tblDefProductGroups; set identity_insert tblDefProductGroups on; insert into tblDefProductGroups  (product_group_id,  line_item_id,  field_name,  field_code,  sort_order,  comments,  readonly,  EnteredDate,  EnteredBy,  EditedDate,  EditedBy )  select product_group_id,  line_item_id,  field_name,  field_code,  sort_order,  comments,  readonly,  EnteredDate,  EnteredBy,  EditedDate,  EditedBy   from  " + empty2 + ".dbo.tblDefProductGroups ;  set identity_insert tblDefProductGroups off;";
				SqlTransaction trans47 = trans;
				string commandText49 = empty;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans47, CommandType.Text, commandText49, null, ref RecrodAffected);
				Application.DoEvents();
				frmPrgBar.PB.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "tblDefProductValueAdditionBy";
				empty = " truncate table tblDefProductValueAdditionBy; set identity_insert tblDefProductValueAdditionBy on; insert into tblDefProductValueAdditionBy  (Value_Addition_By_ID,  Field_Name,  field_code,  sort_order,  comments,  readonly,  EnteredDate, EnteredBy, EditedDate, EditedBy)  select Value_Addition_By_ID,  Field_Name,  field_code,  sort_order,  comments,  readonly,  EnteredDate, EnteredBy, EditedDate, EditedBy  from  " + empty2 + ".dbo.tblDefProductValueAdditionBy ;  set identity_insert tblDefProductValueAdditionBy off;";
				SqlTransaction trans48 = trans;
				string commandText50 = empty;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans48, CommandType.Text, commandText50, null, ref RecrodAffected);
				Application.DoEvents();
				frmPrgBar.PB.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "tblDefSeasons";
				empty = " truncate table tblDefSeasons; set identity_insert tblDefSeasons on; insert into tblDefSeasons  (season_id,  top_season,  field_name,  field_code,  sort_order,  comments,  readonly)  select season_id,  top_season,  field_name,  field_code,  sort_order,  comments,  readonly  from  " + empty2 + ".dbo.tblDefSeasons ;  set identity_insert tblDefSeasons off;";
				SqlTransaction trans49 = trans;
				string commandText51 = empty;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans49, CommandType.Text, commandText51, null, ref RecrodAffected);
				Application.DoEvents();
				frmPrgBar.PB.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "tblDefShopCreditCards";
				empty = " truncate table tblDefShopCreditCards; set identity_insert tblDefShopCreditCards on; insert into tblDefShopCreditCards  (shop_credit_card_id,  shop_id,  credit_card_id,  credit_card_commission,  comments,  sort_order,  readonly,GL_CreditCard_Acc_Id,  EnteredDate, EnteredBy, EditedDate, EditedBy , DiscountMaxLimit, DiscountPercentage )  select shop_credit_card_id, shop_id,  credit_card_id,  credit_card_commission,  comments,  sort_order,  readonly,GL_CreditCard_Acc_Id,  EnteredDate, EnteredBy, EditedDate, EditedBy , DiscountMaxLimit, DiscountPercentage   from  " + empty2 + ".dbo.tblDefShopCreditCards ;  set identity_insert tblDefShopCreditCards off;";
				SqlTransaction trans50 = trans;
				string commandText52 = empty;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans50, CommandType.Text, commandText52, null, ref RecrodAffected);
				Application.DoEvents();
				frmPrgBar.PB.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "tblDefShopEmployees";
				empty = " truncate table tblDefShopEmployees; set identity_insert tblDefShopEmployees on; insert into tblDefShopEmployees  (shop_employee_id,  shop_id,  field_name,  field_Code,  employee_type_id,  salary,  start_date,  end_date,  sort_order,  readonly,  IsSalesperson,  EnteredDate, EnteredBy, EditedDate, EditedBy,SPCommission)  select shop_employee_id,  shop_id,  field_name,  field_Code,  employee_type_id,  salary,  start_date,  end_date,  sort_order,  readonly,  IsSalesperson,  EnteredDate, EnteredBy, EditedDate, EditedBy,SPCommission  from  " + empty2 + ".dbo.tblDefShopEmployees ;  set identity_insert tblDefShopEmployees off;";
				SqlTransaction trans51 = trans;
				string commandText53 = empty;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans51, CommandType.Text, commandText53, null, ref RecrodAffected);
				Application.DoEvents();
				frmPrgBar.PB.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "tblEmployeeLicenseInfo";
				empty = " truncate table tblEmployeeLicenseInfo; set identity_insert tblEmployeeLicenseInfo on; insert into tblEmployeeLicenseInfo  (id,  ShopID,  EmployeeID,  StartDate,  EndDate,  LicenseNo )  select id,  ShopID,  EmployeeID,  StartDate,  EndDate,  LicenseNo  from  " + empty2 + ".dbo.tblEmployeeLicenseInfo ;  set identity_insert tblEmployeeLicenseInfo off;";
				SqlTransaction trans52 = trans;
				string commandText54 = empty;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans52, CommandType.Text, commandText54, null, ref RecrodAffected);
				Application.DoEvents();
				frmPrgBar.PB.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "tblPromotionProducts ";
				empty = " truncate table tblPromotionProducts ; set identity_insert tblPromotionProducts on; insert into tblPromotionProducts  (PromotionId,  ProductItemId,  Fromdate,  ToDate,  PromotionMessage,  PromotedProductItemId )  select PromotionId,  ProductItemId,  Fromdate,  ToDate,  PromotionMessage,  PromotedProductItemId  from  " + empty2 + ".dbo.tblPromotionProducts ;  set identity_insert tblPromotionProducts off;";
				SqlTransaction trans53 = trans;
				string commandText55 = empty;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans53, CommandType.Text, commandText55, null, ref RecrodAffected);
				Application.DoEvents();
				frmPrgBar.PB.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "tblDefShopGroups";
				empty = " truncate table tblDefShopGroups; set identity_insert tblDefShopGroups on; insert into tblDefShopGroups  (shop_group_id,  field_name,  field_code,  sort_order,  comments,  readonly)  select shop_group_id,  field_name,  field_code,  sort_order,  comments,  readonly  from  " + empty2 + ".dbo.tblDefShopGroups ;  set identity_insert tblDefShopGroups off;";
				SqlTransaction trans54 = trans;
				string commandText56 = empty;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans54, CommandType.Text, commandText56, null, ref RecrodAffected);
				Application.DoEvents();
				frmPrgBar.PB.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "tblDefShops";
				empty = " truncate table tblDefShops; set identity_insert tblDefShops on; insert into tblDefShops  (shop_id,  shop_name,  shop_code,  shop_priority,  ownership,  shop_group_id,  shop_type,  opening_date,  closing_date,  city_id,  membership_from,  membership_to,  sort_order,  shop_email,  address,  phone1,  phone2, comments, last_membership_no,  member_fee_exemption,  fee_exempt_sdate,  fee_exempt_edate,  last_Invoice,  STN_no,  NTN_no,  Print_STN,  print_NTN,  STPercentage,  STApplicable,  IsReplecatedShop,  new_item_in_str_dispatch, physical_audit_implement,  isWholeSales,  IsMembershipSecurity,  isInvoiceHolding,   ITPercentage,  ShopMembershipCode,  gl_acc_sale,  gl_acc_expense,  gl_acc_phy_audit_expense, gl_acc_cash_in_hand,  gl_acc_COGS,  gl_acc_cr_card_rec,  gl_shop_code, IsDisableDataSync, industrycode,  EnteredDate, EnteredBy, EditedDate, EditedBy,setting_Type,RFIDShop,TaxInfo )  select shop_id,  shop_name,  shop_code,   shop_priority,  ownership,  shop_group_id,  shop_type,  opening_date,  closing_date,  city_id,  membership_from,  membership_to,  sort_order,  shop_email,  address,  phone1,  phone2,  comments,  last_membership_no,  member_fee_exemption,  fee_exempt_sdate,  fee_exempt_edate,  last_Invoice,  STN_no,  NTN_no,  Print_STN,  print_NTN,  STPercentage, STApplicable,  IsReplecatedShop,  new_item_in_str_dispatch,  physical_audit_implement,  isWholeSales,  IsMembershipSecurity,  isInvoiceHolding,  ITPercentage,  ShopMembershipCode,  gl_acc_sale,  gl_acc_expense,  gl_acc_phy_audit_expense,  gl_acc_cash_in_hand,  gl_acc_COGS,  gl_acc_cr_card_rec,  gl_shop_code, IsDisableDataSync, industrycode,  EnteredDate, EnteredBy, EditedDate, EditedBy ,setting_Type,RFIDShop,TaxInfo  from  " + empty2 + ".dbo.tblDefShops ;  set identity_insert tblDefShops off;";
				SqlTransaction trans55 = trans;
				string commandText57 = empty;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans55, CommandType.Text, commandText57, null, ref RecrodAffected);
				Application.DoEvents();
				frmPrgBar.PB.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "tblDefShopSeasons";
				empty = " truncate table tblDefShopSeasons; set identity_insert tblDefShopSeasons on; insert into tblDefShopSeasons  (shop_season_id,  season_id,  shop_id,  sort_order,  readonly,  comments,  start_date_day,  start_date_month,  end_date_day,  end_date_month)  select shop_season_id,  season_id,  shop_id,  sort_order, readonly,  comments,  start_date_day,  start_date_month,  end_date_day,  end_date_month  from  " + empty2 + ".dbo.tblDefShopSeasons ;  set identity_insert tblDefShopSeasons off;";
				SqlTransaction trans56 = trans;
				string commandText58 = empty;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans56, CommandType.Text, commandText58, null, ref RecrodAffected);
				Application.DoEvents();
				frmPrgBar.PB.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "tblMemberInfo";
				empty = " truncate table tblMemberInfo;";
				if (!global::Utility.Utility.gblnDataLogEntry)
				{
					empty += " set identity_insert tblMemberInfo on;";
				}
				empty = empty + "  insert into tblMemberInfo  (member_id,shop_id,member_no,member_ref_no,fee_exemption,  member_type_id,start_date,expiry_date,member_name,member_occupation,  spouse_name,spouse_occupation,house_address,block_address,street_address,  city_ID,City_Area_ID,country,email,phone_Res,phone_Off,phone_Mobile,  status,mailing_status,group_id,card_duplicate_no,comments,member_dob,  member_anni,nic_no,gender,end_date,Member_Security_Code,credit_limit,  allow_credit,Cust_Address,member_redemption_shop_id,gl_acc_member,Card_Approval, alternate_card_no, family_code, Card_Pin_Code,GST_Reg_No,ThirdPrtyIntg, CustomerTitle, DefaultBranch,Mobile_Network,Marital_Status,InvoiceNo, customerwebid,external_security_code,external_reference,Source)  select member_id,shop_id,member_no,member_ref_no,fee_exemption,  member_type_id,start_date,expiry_date,member_name,member_occupation,  spouse_name,spouse_occupation,house_address,block_address,street_address,  city_ID,City_Area_ID,country,email,phone_Res,phone_Off,phone_Mobile,  status,mailing_status,group_id,card_duplicate_no,comments,member_dob,  member_anni,nic_no,gender,end_date,Member_Security_Code,credit_limit,  allow_credit, Cust_Address, member_redemption_shop_id, gl_acc_member,Card_Approval, alternate_card_no, family_code, Card_Pin_Code,GST_Reg_No,ThirdPrtyIntg, CustomerTitle, DefaultBranch,Mobile_Network,  Marital_Status,InvoiceNo, customerwebid,external_security_code,external_reference,Source  from  " + empty2 + ".dbo.tblMemberInfo ; ";
				if (!global::Utility.Utility.gblnDataLogEntry)
				{
					empty += "set identity_insert tblMemberInfo off;";
				}
				SqlTransaction trans57 = trans;
				string commandText59 = empty;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans57, CommandType.Text, commandText59, null, ref RecrodAffected);
				Application.DoEvents();
				frmPrgBar.PB.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "tblPaymentType";
				empty = " truncate table tblPaymentType; set identity_insert tblPaymentType on; insert into tblPaymentType  (payment_type_id,  payment_type)  select payment_type_id,  payment_type  from  " + empty2 + ".dbo.tblPaymentType ;  set identity_insert tblPaymentType off;";
				SqlTransaction trans58 = trans;
				string commandText60 = empty;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans58, CommandType.Text, commandText60, null, ref RecrodAffected);
				Application.DoEvents();
				frmPrgBar.PB.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "tblSecurityGroupShops";
				empty = " truncate table tblSecurityGroupShops; set identity_insert tblSecurityGroupShops on; insert into tblSecurityGroupShops  (Region_Group_Id,  Group_Id,  Shop_Id)  select Region_Group_Id,  Group_Id,  Shop_Id  from  " + empty2 + ".dbo.tblSecurityGroupShops ;  set identity_insert tblSecurityGroupShops off;";
				SqlTransaction trans59 = trans;
				string commandText61 = empty;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans59, CommandType.Text, commandText61, null, ref RecrodAffected);
				Application.DoEvents();
				frmPrgBar.PB.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "tblSecurityForm";
				empty = " truncate table tblSecurityForm; set identity_insert tblSecurityForm on; insert into tblSecurityForm (FORM_ID,FORM_NAME,FORM_LABEL,FORM_CATEGORY,IsInUse,SortOrder,  Form_Name_New,EmailAlertsON, VisibleAt)  select FORM_ID,FORM_NAME,FORM_LABEL,FORM_CATEGORY,IsInUse,SortOrder,  Form_Name_New, EmailAlertsON, VisibleAt  from  " + empty2 + ".dbo.tblSecurityForm ;  set identity_insert tblSecurityForm off;";
				SqlTransaction trans60 = trans;
				string commandText62 = empty;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans60, CommandType.Text, commandText62, null, ref RecrodAffected);
				Application.DoEvents();
				frmPrgBar.PB.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "tblSecurityFormControl";
				empty = " truncate table tblSecurityFormControl; set identity_insert tblSecurityFormControl on; insert into tblSecurityFormControl (ControlID,FormID,ControlCaption,ControlName)  select ControlID,FormID,ControlCaption,ControlName  from  " + empty2 + ".dbo.tblSecurityFormControl ;  set identity_insert tblSecurityFormControl off;";
				SqlTransaction trans61 = trans;
				string commandText63 = empty;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans61, CommandType.Text, commandText63, null, ref RecrodAffected);
				Application.DoEvents();
				frmPrgBar.PB.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "tblSecurityGroup";
				empty = " truncate table tblSecurityGroup; set identity_insert tblSecurityGroup on; insert into tblSecurityGroup (GROUP_ID,SHOP_ID,GROUP_NAME,GROUP_TYPE,GROUP_COMMENTS,IsSelectedShop,SaleReturnLimit,DataViewLimitation)  select GROUP_ID,SHOP_ID,GROUP_NAME,GROUP_TYPE,GROUP_COMMENTS,IsSelectedShop,SaleReturnLimit,DataViewLimitation  from  " + empty2 + ".dbo.tblSecurityGroup ;  set identity_insert tblSecurityGroup off;";
				SqlTransaction trans62 = trans;
				string commandText64 = empty;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans62, CommandType.Text, commandText64, null, ref RecrodAffected);
				Application.DoEvents();
				frmPrgBar.PB.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "TblSecurityUser";
				empty = " truncate table TblSecurityUser; set identity_insert TblSecurityUser on; insert into TblSecurityUser  (User_id,GROUP_ID,User_name,user_log_id,User_log_Password,USER_EMAIL,  USER_COMMENTS,Shop_id,end_date,isCostUser,SystemLanguage,IsRightToLeft,  IsWebUser,ApplyAdjustment,ApplyOpenAdjustment,AllowPOSDiscountEditing,  AllowPOSPriceEditing,RestrictPOSCustomerEntry,RestrictPOSProductEntry,Po_Approval_Limit,IsByPassBudgetValidation,ByPassRFIDRestriction,GlobalUser)  select User_id,GROUP_ID,User_name,user_log_id,User_log_Password,USER_EMAIL,  USER_COMMENTS,Shop_id,end_date,isCostUser,SystemLanguage,IsRightToLeft,  IsWebUser,ApplyAdjustment,ApplyOpenAdjustment,AllowPOSDiscountEditing,  AllowPOSPriceEditing, RestrictPOSCustomerEntry, RestrictPOSProductEntry, Po_Approval_Limit,IsByPassBudgetValidation,ByPassRFIDRestriction,GlobalUser  from  " + empty2 + ".dbo.TblSecurityUser ;  set identity_insert TblSecurityUser off;";
				SqlTransaction trans63 = trans;
				string commandText65 = empty;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans63, CommandType.Text, commandText65, null, ref RecrodAffected);
				Application.DoEvents();
				frmPrgBar.PB.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "tblSecurityControlRight";
				empty = " truncate table tblSecurityControlRight; set identity_insert tblSecurityControlRight on; insert into tblSecurityControlRight  (RightsID,GroupID,ControlID)  select RightsID,GroupID,ControlID  from  " + empty2 + ".dbo.tblSecurityControlRight ;  set identity_insert tblSecurityControlRight off;";
				SqlTransaction trans64 = trans;
				string commandText66 = empty;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans64, CommandType.Text, commandText66, null, ref RecrodAffected);
				Application.DoEvents();
				frmPrgBar.PB.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "tblShopConfiguration";
				empty = " truncate table tblShopConfiguration; set identity_insert tblShopConfiguration on; insert into tblShopConfiguration  (config_id,config_no,shop_id,config_name,config_value)  select config_id,config_no,shop_id,config_name,config_value  from  " + empty2 + ".dbo.tblShopConfiguration ;  set identity_insert tblShopConfiguration off;";
				SqlTransaction trans65 = trans;
				string commandText67 = empty;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans65, CommandType.Text, commandText67, null, ref RecrodAffected);
				Application.DoEvents();
				frmPrgBar.PB.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "tblShopConfiguration";
				empty = " truncate table tblShopConfiguration; set identity_insert tblShopConfiguration on; insert into tblShopConfiguration  (config_id,config_no,shop_id,config_name,config_value)  select config_id,config_no,shop_id,config_name,config_value  from  " + empty2 + ".dbo.tblShopConfiguration ;  set identity_insert tblShopConfiguration off;";
				SqlTransaction trans66 = trans;
				string commandText68 = empty;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans66, CommandType.Text, commandText68, null, ref RecrodAffected);
				Application.DoEvents();
				frmPrgBar.PB.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "tblSalesInvoices";
				empty = " truncate table tblSalesInvoices; set identity_insert tblSalesInvoices on; insert into tblSalesInvoices  (PKID,Size,Name,IsFullName,IsFBR,isLoyalty,isCustomerLedger,isTagPrice,isWholeSale,isTenders,isUrdu,isArabic,IsNpTill)  select PKID,Size,Name,IsFullName,IsFBR,isLoyalty,isCustomerLedger,isTagPrice,isWholeSale,isTenders,isUrdu,isArabic,IsNpTill  from  " + empty2 + ".dbo.tblSalesInvoices ;  set identity_insert tblSalesInvoices off;";
				SqlTransaction trans67 = trans;
				string commandText69 = empty;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans67, CommandType.Text, commandText69, null, ref RecrodAffected);
				Application.DoEvents();
				frmPrgBar.PB.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "tblDefProducts";
				empty = " truncate table tblDefProducts; set identity_insert tblDefProducts on; insert into tblDefProducts  (product_id,line_item_id,item_name,sort_order,category_id,Gender,  Average_cost,product_life_type,Product_code,Product_number,calendar_season_id,  Technical_details,supplier_id,Basic_designed,Value_addition_by_ID,Product_group_id,  Acquire_type,Manufacture_type,Purchase_type,Packaging_code_id,Age_groups_id,  status,IsDefault,mem_discount_criteria,custom_discount,number_of_pieces,  Creation_Date,Product_Thumbnail,Product_Pic,subcategory_id,Cost_Type,IsUserDefine,  Other_Code,Pur_Con_Unit,Pur_Con_factor,Tax_At_Retail_Price,Sale_Tax,Barcode_Print,  vat,vat_type,FloatingPrice,CurrencyID, SalesTaxCodeID, EnteredBy, EnteredDate, EditedBy, EditedDate, InternalComments, Allow_Below_Cost, Allow_Price_Change,HSCode,RFIDProduct,OnlineProductId)  select product_id,line_item_id,item_name,sort_order,category_id,Gender,  Average_cost,product_life_type,Product_code,Product_number,calendar_season_id,  Technical_details,supplier_id,Basic_designed,Value_addition_by_ID,Product_group_id,  Acquire_type,Manufacture_type,Purchase_type,Packaging_code_id,Age_groups_id,  status,IsDefault,mem_discount_criteria,custom_discount,number_of_pieces,  Creation_Date,Product_Thumbnail,Product_Pic,subcategory_id,Cost_Type,IsUserDefine,  Other_Code,Pur_Con_Unit,Pur_Con_factor,Tax_At_Retail_Price,Sale_Tax,Barcode_Print,  vat, vat_type,FloatingPrice,CurrencyID, SalesTaxCodeID, EnteredBy, EnteredDate, EditedBy, EditedDate, InternalComments, Allow_Below_Cost, Allow_Price_Change,HSCode,RFIDProduct,OnlineProductId  from  " + empty2 + ".dbo.tblDefProducts ;  set identity_insert tblDefProducts off;";
				SqlTransaction trans68 = trans;
				string commandText70 = empty;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans68, CommandType.Text, commandText70, null, ref RecrodAffected);
				Application.DoEvents();
				frmPrgBar.PB.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "tblProductItem";
				empty = " truncate table tblProductItem; set identity_insert tblProductItem on; insert into tblProductItem  (Product_Item_ID,Product_ID,Size_ID,Product_Combinition_ID,Avg_Cost_Price,  CustomerSKUCode,Combinition_id,CustomerSKUCode2,CustomerSKUCode3,  CustomerSKUCode4,CustomerSKUCode5,SPCommission,SPCommissionType,OnlineVariantId,ShopifyInventoryItemId,WholeSalePrice ) select Product_Item_ID,Product_ID,Size_ID,Product_Combinition_ID,Avg_Cost_Price,  CustomerSKUCode, Combinition_id,CustomerSKUCode2,CustomerSKUCode3,  CustomerSKUCode4,CustomerSKUCode5,  SPCommission,SPCommissionType,OnlineVariantId,ShopifyInventoryItemId,WholeSalePrice  from  " + empty2 + ".dbo.tblProductItem ;  set identity_insert tblProductItem off;";
				SqlTransaction trans69 = trans;
				string commandText71 = empty;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans69, CommandType.Text, commandText71, null, ref RecrodAffected);
				if (num <= 0)
				{
					Application.DoEvents();
					frmPrgBar.PB.Value++;
					Application.DoEvents();
					frmPrgBar.lblStatus.Text = "tblDefProductPrice";
					empty = " truncate table tblDefProductPrice; set identity_insert tblDefProductPrice on; insert into tblDefProductPrice  (product_price_id,product_price,start_date,end_date,readonly,product_item_id,SyncDate,RRP)  select product_price_id,product_price,start_date,end_date,readonly,product_item_id,SyncDate,RRP  from  " + empty2 + ".dbo.tblDefProductPrice ;  set identity_insert tblDefProductPrice off;";
					SqlTransaction trans70 = trans;
					string commandText72 = empty;
					RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(trans70, CommandType.Text, commandText72, null, ref RecrodAffected);
				}
				Application.DoEvents();
				frmPrgBar.PB.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "tblDefDiscountShops";
				empty = " truncate table tblDefDiscountShops ; set identity_insert tblDefDiscountShops on  insert into tblDefDiscountShops  (discount_shop_id,  discount_id, shop_id)  select discount_shop_id,discount_id,shop_id  from " + empty2 + ".dbo.tblDefDiscountShops set identity_insert tblDefDiscountShops off ";
				SqlTransaction trans71 = trans;
				string commandText73 = empty;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans71, CommandType.Text, commandText73, null, ref RecrodAffected);
				Application.DoEvents();
				frmPrgBar.PB.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "tblDefDiscounts";
				empty = " truncate table tblDefDiscounts; set identity_insert tblDefDiscounts on; insert into tblDefDiscounts  (discount_id,discount_name,discount_code,discount_duration,discount_start_date,  discount_end_date,sort_order,discount,discount_type,charged_to,which_products,  comments,discount_category,which_shops,readonly,mkt_applicable_for,discount_start_time,  discount_end_time,Is_All_Time,Is_All_Days,Days_of_Weeks,Membership_Type,Is_Campaign,Exchange_Rate,which_customer_type,  EnteredDate, EnteredBy, EditedDate, EditedBy, IsShopBasedPrice )  select discount_id,discount_name,discount_code,discount_duration,discount_start_date,  discount_end_date,sort_order,discount,discount_type,charged_to,which_products,  comments,discount_category,which_shops,readonly,mkt_applicable_for,discount_start_time,  discount_end_time, Is_All_Time, Is_All_Days, Days_of_Weeks,Membership_Type,Is_Campaign,Exchange_Rate,which_customer_type,  EnteredDate, EnteredBy, EditedDate, EditedBy, IsShopBasedPrice  from  " + empty2 + ".dbo.tblDefDiscounts ;  set identity_insert tblDefDiscounts off;";
				SqlTransaction trans72 = trans;
				string commandText74 = empty;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans72, CommandType.Text, commandText74, null, ref RecrodAffected);
				Application.DoEvents();
				frmPrgBar.PB.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "tblDefDiscountProducts";
				empty = " truncate table tblDefDiscountProducts; set identity_insert tblDefDiscountProducts on; insert into tblDefDiscountProducts  (discount_product_id,discount_id,discount,discount_type,Product_Item_ID,DiscCategory) select discount_product_id,discount_id,discount,discount_type,Product_Item_ID,DiscCategory from  " + empty2 + ".dbo.tblDefDiscountProducts ;  set identity_insert tblDefDiscountProducts off;";
				SqlTransaction trans73 = trans;
				string commandText75 = empty;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans73, CommandType.Text, commandText75, null, ref RecrodAffected);
				Application.DoEvents();
				frmPrgBar.PB.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "tbldefdiscountProductsTier";
				empty = " truncate table tbldefdiscountProductsTier; set identity_insert tbldefdiscountProductsTier on; insert into tbldefdiscountProductsTier  (Tier_ID, Discount_ID, Product_Item_ID, From_Qty, To_Qty, Price) select Tier_ID, Discount_ID, Product_Item_ID, From_Qty, To_Qty, Price from  " + empty2 + ".dbo.tbldefdiscountProductsTier ;  set identity_insert tbldefdiscountProductsTier off;";
				SqlTransaction trans74 = trans;
				string commandText76 = empty;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans74, CommandType.Text, commandText76, null, ref RecrodAffected);
				Application.DoEvents();
				frmPrgBar.PB.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "tblDefsizes";
				empty = "TRUNCATE TABLE tblDefsizes;\r\nSET IDENTITY_INSERT tblDefsizes ON;\r\nINSERT INTO tblDefsizes \r\n    (size_id, \r\n     line_item_id, \r\n     field_name, \r\n     field_code, \r\n     sort_order, \r\n     comments, \r\n     readonly, \r\n     EnteredDate, \r\n     EnteredBy, \r\n     EditedDate, \r\n     EditedBy, \r\n     Inactive) \r\nSELECT size_id, \r\n       line_item_id, \r\n       field_name, \r\n       field_code, \r\n       sort_order, \r\n       comments, \r\n       readonly, \r\n       EnteredDate, \r\n       EnteredBy, \r\n       EditedDate, \r\n       EditedBy, \r\n       Inactive \r\nFROM " + empty2 + ".dbo.tblDefsizes;\r\nSET IDENTITY_INSERT tblDefsizes OFF;";
				SqlTransaction trans75 = trans;
				string commandText77 = empty;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans75, CommandType.Text, commandText77, null, ref RecrodAffected);
				Application.DoEvents();
				frmPrgBar.PB.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "tbldefCombinitions";
				empty = "TRUNCATE TABLE tbldefCombinitions;\r\nSET IDENTITY_INSERT tbldefCombinitions ON;\r\nINSERT INTO tbldefCombinitions \r\n    (combinition_id, \r\n     line_item_id, \r\n     field_name, \r\n     field_code, \r\n     sort_order, \r\n     comments, \r\n     readonly, \r\n     Inactive) \r\nSELECT combinition_id, \r\n       line_item_id, \r\n       field_name, \r\n       field_code, \r\n       sort_order, \r\n       comments, \r\n       readonly, \r\n       Inactive \r\nFROM " + empty2 + ".dbo.tbldefCombinitions;\r\nSET IDENTITY_INSERT tbldefCombinitions OFF;";
				SqlTransaction trans76 = trans;
				string commandText78 = empty;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans76, CommandType.Text, commandText78, null, ref RecrodAffected);
				Application.DoEvents();
				frmPrgBar.PB.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "tblDispatchManagment";
				empty = " truncate table tblDispatchManagment;";
				empty = empty + " set identity_insert tblDispatchManagment ON insert into  tblDispatchManagment (Dispatch_id,Batch_id,Gate_pass_no,Quantity,Date,Trans_Type_id,Remarks,Creation_date,Modification_date)  select Dispatch_id,Batch_id,Gate_pass_no,Quantity,Date,Trans_Type_id,Remarks,Creation_date,Modification_date  from " + empty2 + ".dbo.tblDispatchManagment   set identity_insert tblDispatchManagment  OFF ";
				SqlTransaction trans77 = trans;
				string commandText79 = empty;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans77, CommandType.Text, commandText79, null, ref RecrodAffected);
				Application.DoEvents();
				frmPrgBar.PB.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "tblDefGroupPolicy";
				empty = " truncate table tblDefGroupPolicy;";
				empty = empty + " set identity_insert tblDefGroupPolicy ON insert into  tblDefGroupPolicy (Group_policyID,member_type_id,Policy_Name,SwitchTo,Switch_after_points,Cash_Discount,Points,One_point_equal,Min_pointOf_Redemption,Nearto_Expire,Creation_date,Modification_date)  select Group_policyID,member_type_id,Policy_Name,SwitchTo,Switch_after_points,Cash_Discount,Points,One_point_equal,Min_pointOf_Redemption,Nearto_Expire,Creation_date,Modification_date  from " + empty2 + ".dbo.tblDefGroupPolicy   set identity_insert tblDefGroupPolicy  OFF ";
				SqlTransaction trans78 = trans;
				string commandText80 = empty;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans78, CommandType.Text, commandText80, null, ref RecrodAffected);
				Application.DoEvents();
				frmPrgBar.PB.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "tbldefGroupPolicyDetail";
				empty = " truncate table tbldefGroupPolicyDetail;";
				empty = empty + " set identity_insert tbldefGroupPolicyDetail ON insert into  tbldefGroupPolicyDetail ([PK_ID],[Group_policyID],[Cash_Discount],[Points],[Line_Item_ID],[Cash_Dis_During_Sales],[Points_Dis_During_Sales])  select [PK_ID],[Group_policyID],[Cash_Discount],[Points],[Line_Item_ID],[Cash_Dis_During_Sales],[Points_Dis_During_Sales] from " + empty2 + ".dbo.tbldefGroupPolicyDetail   set identity_insert tbldefGroupPolicyDetail  OFF ";
				SqlTransaction trans79 = trans;
				string commandText81 = empty;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans79, CommandType.Text, commandText81, null, ref RecrodAffected);
				Application.DoEvents();
				frmPrgBar.PB.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "tblDefBirthdayPolicy";
				empty = " truncate table tblDefBirthdayPolicy;";
				empty = empty + " set identity_insert tblDefBirthdayPolicy ON insert into  tblDefBirthdayPolicy (Group_policyID, member_type_id, Points, Double_Points, Creation_date, Modification_date)  select Group_policyID, member_type_id, Points, Double_Points, Creation_date, Modification_date  from " + empty2 + ".dbo.tblDefBirthdayPolicy   set identity_insert tblDefBirthdayPolicy  OFF ";
				SqlTransaction trans80 = trans;
				string commandText82 = empty;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans80, CommandType.Text, commandText82, null, ref RecrodAffected);
				Application.DoEvents();
				frmPrgBar.PB.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "tblCardDispatchCategory";
				empty = " truncate table tblCardDispatchCategory;";
				empty = empty + " set identity_insert tblCardDispatchCategory ON insert into  tblCardDispatchCategory (id,Name,Remarks,Creation_Date,Modification_Date)  select id,Name,Remarks,Creation_Date,Modification_Date  from " + empty2 + ".dbo.tblCardDispatchCategory   set identity_insert tblCardDispatchCategory  OFF ";
				SqlTransaction trans81 = trans;
				string commandText83 = empty;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans81, CommandType.Text, commandText83, null, ref RecrodAffected);
				Application.DoEvents();
				frmPrgBar.PB.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "tblcampaignmembers";
				empty = " truncate table tblcampaignmembers;";
				empty = empty + " set identity_insert tblcampaignmembers ON insert into  tblcampaignmembers (Campaign_member_id,member_type_id,member_id,Date,shop_id,Creation_date,Modification_date)  select Campaign_member_id,member_type_id,member_id,Date,shop_id,Creation_date,Modification_date  from " + empty2 + ".dbo.tblcampaignmembers   set identity_insert tblcampaignmembers  OFF ";
				SqlTransaction trans82 = trans;
				string commandText84 = empty;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans82, CommandType.Text, commandText84, null, ref RecrodAffected);
				Application.DoEvents();
				frmPrgBar.PB.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "tbldefmembercardrenewal";
				empty = " truncate table tbldefmembercardrenewal;";
				empty = empty + " set identity_insert tbldefmembercardrenewal ON insert into  tbldefmembercardrenewal (membercard_renewal_id,member_id,shop_id,Prev_card_status_id,PrevCard_id,Renewal_Date,Remarks,Creation_date,Modification_date)  select membercard_renewal_id,member_id,shop_id,Prev_card_status_id,PrevCard_id,Renewal_Date,Remarks,Creation_date,Modification_date  from " + empty2 + ".dbo.tbldefmembercardrenewal   set identity_insert tbldefmembercardrenewal  OFF ";
				SqlTransaction trans83 = trans;
				string commandText85 = empty;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans83, CommandType.Text, commandText85, null, ref RecrodAffected);
				Application.DoEvents();
				frmPrgBar.PB.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "tblCardDispatchDtl";
				empty = " truncate table tblCardDispatchDtl;";
				empty = empty + " set identity_insert tblCardDispatchDtl ON insert into  tblCardDispatchDtl (card_dispatchdtl_id,Batch_id,CN_no,shop_id,Received_by,weight,Creation_date,Modification_date, Date)  select card_dispatchdtl_id,Batch_id,CN_no,shop_id,Received_by,weight,Creation_date,Modification_date, Date  from " + empty2 + ".dbo.tblCardDispatchDtl   set identity_insert tblCardDispatchDtl  OFF ";
				SqlTransaction trans84 = trans;
				string commandText86 = empty;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans84, CommandType.Text, commandText86, null, ref RecrodAffected);
				Application.DoEvents();
				frmPrgBar.PB.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "tblmemberpointsearnings";
				empty = " truncate table tblmemberpointsearnings;";
				empty = empty + " insert into  tblmemberpointsearnings (Earnings_id,sale_id,shop_id,earned_points,earned_points_value,earning_DateTime,Creation_date,Modification_date,Member_Shop_Id, Member_Id,remarks,TransactionId,Points_Type)  select Earnings_id,sale_id,shop_id,earned_points,earned_points_value,earning_DateTime,Creation_date,Modification_date,Member_Shop_Id, Member_Id,remarks,TransactionId,Points_Type  from " + empty2 + ".dbo.tblmemberpointsearnings  ";
				SqlTransaction trans85 = trans;
				string commandText87 = empty;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans85, CommandType.Text, commandText87, null, ref RecrodAffected);
				Application.DoEvents();
				frmPrgBar.PB.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "tblmemberpointsredeemed";
				empty = " truncate table tblmemberpointsredeemed;";
				empty = empty + " insert into  tblmemberpointsredeemed (Redeemed_id,member_id,sale_id,shop_id,Redeemed_points,Redeemed_Points_value,Redeemed_DateTime,Creation_date,Modification_date,Member_Shop_Id,OrderId,Points_Type)  select Redeemed_id,member_id,sale_id,shop_id,Redeemed_points,Redeemed_Points_value,Redeemed_DateTime,Creation_date,Modification_date,Member_Shop_Id,OrderId,Points_Type  from " + empty2 + ".dbo.tblmemberpointsredeemed  ";
				SqlTransaction trans86 = trans;
				string commandText88 = empty;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans86, CommandType.Text, commandText88, null, ref RecrodAffected);
				Application.DoEvents();
				frmPrgBar.PB.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "tblmembercomplaint";
				empty = " truncate table tblmembercomplaint;";
				empty = empty + " set identity_insert tblmembercomplaint ON insert into  tblmembercomplaint (Complaint_Id,Complaint_Number,Complaint_Date,Customer_Id,Shop_Id,Complaint_Status_Id,Creation_Date,Created_By,Update_Date,Updated_By, member_card_no)  select Complaint_Id,Complaint_Number,Complaint_Date,Customer_Id,Shop_Id,Complaint_Status_Id,Creation_Date,Created_By,Update_Date,Updated_By, member_card_no  from " + empty2 + ".dbo.tblmembercomplaint   set identity_insert tblmembercomplaint  OFF ";
				SqlTransaction trans87 = trans;
				string commandText89 = empty;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans87, CommandType.Text, commandText89, null, ref RecrodAffected);
				Application.DoEvents();
				frmPrgBar.PB.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "tblmembercomplaintdtl";
				empty = " truncate table tblmembercomplaintdtl;";
				empty = empty + " set identity_insert tblmembercomplaintdtl ON insert into  tblmembercomplaintdtl (Id,Complaint_Id,Card_Status_Id,Resolved_Date,Customer_Comments,Remarks,Creation_Date,Created_By,Updation_Date,Updated_By)  select Id,Complaint_Id,Card_Status_Id,Resolved_Date,Customer_Comments,Remarks,Creation_Date,Created_By,Updation_Date,Updated_By  from " + empty2 + ".dbo.tblmembercomplaintdtl   set identity_insert tblmembercomplaintdtl  OFF ";
				SqlTransaction trans88 = trans;
				string commandText90 = empty;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans88, CommandType.Text, commandText90, null, ref RecrodAffected);
				Application.DoEvents();
				frmPrgBar.PB.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "tblDefShopArea";
				empty = "truncate table tblDefShopArea;";
				empty = empty + " set identity_insert tblDefShopArea ON insert into tblDefShopArea  (shop_area_id,  shop_id,  line_item_id,  area,  max_quantity,  max_value,  for_complete_shop,  EnteredDate, EnteredBy, EditedDate, EditedBy)  select  shop_area_id,  shop_id,  line_item_id,  area,  max_quantity,  max_value,  for_complete_shop,  EnteredDate, EnteredBy, EditedDate, EditedBy  from  " + empty2 + ".dbo.tblDefShopArea  set identity_insert tblDefShopArea OFF";
				SqlTransaction trans89 = trans;
				string commandText91 = empty;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans89, CommandType.Text, commandText91, null, ref RecrodAffected);
				Application.DoEvents();
				frmPrgBar.PB.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "tblSMSConfiguration";
				empty = "truncate table tblSMSConfiguration;";
				empty = empty + " set identity_insert tblSMSConfiguration ON insert into tblSMSConfiguration  ([SMSConfig_id] ,  [SMS_Code] ,  [Screen_Name] ,  [Mode] ,  [SMS_recipient] ,  [Send_SMS] ,  [IsBranded] ,  [SMS] ,  [PhoneNumber] , [defaultsms]  ) select  SMSConfig_id,  SMS_Code,  Screen_Name,  Mode,  SMS_recipient,  Send_SMS,  IsBranded , SMS , PhoneNumber, defaultsms   from  " + empty2 + ".dbo.tblSMSConfiguration  set identity_insert tblSMSConfiguration OFF";
				SqlTransaction trans90 = trans;
				string commandText92 = empty;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans90, CommandType.Text, commandText92, null, ref RecrodAffected);
				Application.DoEvents();
				frmPrgBar.PB.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "tblDefShopDepartment";
				empty = "truncate table tblDefShopDepartment;";
				empty = empty + " set identity_insert tblDefShopDepartment ON insert into tblDefShopDepartment  ([Dept_Id] ,  [Shop_id] ,  [dept_Code] ,  [dept_Name] ,  [Description] ,  [IsReadOnly] ,  [EnteredDate],  [EnteredBy] ,  [EditedDate] ,  [EditedBy]    ) select  Dept_Id,  Shop_id,  dept_Code,  dept_Name,  Description,  IsReadOnly,  EnteredDate,  EnteredBy,  EditedDate,  EditedBy   from  " + empty2 + ".dbo.tblDefShopDepartment  set identity_insert tblDefShopDepartment OFF";
				SqlTransaction trans91 = trans;
				string commandText93 = empty;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans91, CommandType.Text, commandText93, null, ref RecrodAffected);
				Application.DoEvents();
				frmPrgBar.PB.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "tblDefAccountHeads";
				empty = "truncate table tblDefAccountHeads;";
				empty = empty + " set identity_insert tblDefAccountHeads ON insert into tblDefAccountHeads  (account_id,  field_name,  account_type,  field_code,  sort_order,  comments,  readonly,  GL_Account_num,  EnteredDate,  EnteredBy,  EditedDate,  EditedBy )  select  account_id,  field_name,  account_type,  field_code,  sort_order,  comments,  readonly,  GL_Account_num,  EnteredDate,  EnteredBy,  EditedDate,  EditedBy   from  " + empty2 + ".dbo.tblDefAccountHeads  set identity_insert tblDefAccountHeads OFF";
				SqlTransaction trans92 = trans;
				string commandText94 = empty;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans92, CommandType.Text, commandText94, null, ref RecrodAffected);
				Application.DoEvents();
				frmPrgBar.PB.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "tbldefProductAlternateBarcode";
				empty = "truncate table tbldefProductAlternateBarcode;";
				empty = empty + " set identity_insert tbldefProductAlternateBarcode ON insert into tbldefProductAlternateBarcode  ([AlternateBarcode_ID], [Barcode], [Qty],  [Product_item_id],  [Unit] ) SELECT    [AlternateBarcode_ID], [Barcode], [Qty],  [Product_item_id],  [Unit] from  " + empty2 + ".dbo.tbldefProductAlternateBarcode  set identity_insert tbldefProductAlternateBarcode OFF";
				SqlTransaction trans93 = trans;
				string commandText95 = empty;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans93, CommandType.Text, commandText95, null, ref RecrodAffected);
				Application.DoEvents();
				frmPrgBar.PB.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "tblDefproductAlternateBarcodePrice";
				empty = "truncate table tblDefproductAlternateBarcodePrice;";
				empty = empty + " set identity_insert tblDefproductAlternateBarcodePrice ON insert into tblDefproductAlternateBarcodePrice  ([AlternateBarcodePrice_id] ,   [AlternateBarcode_ID] ,   [Start_date] ,   [End_date] ,   [Price])  SELECT       [AlternateBarcodePrice_id] ,   [AlternateBarcode_ID] ,   [Start_date] ,   [End_date] ,   [Price]  from  " + empty2 + ".dbo.tblDefproductAlternateBarcodePrice  set identity_insert tblDefproductAlternateBarcodePrice OFF";
				SqlTransaction trans94 = trans;
				string commandText96 = empty;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans94, CommandType.Text, commandText96, null, ref RecrodAffected);
				Application.DoEvents();
				frmPrgBar.PB.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "tblDefNestedProductPriceShopBased";
				empty = "truncate table tblDefNestedProductPriceShopBased;";
				empty = empty + " set identity_insert tblDefNestedProductPriceShopBased ON insert into tblDefNestedProductPriceShopBased  ([Shop_product_price_id] ,   [Shop_id] ,   [Item_id] ,   [Nested_ID] ,   [Price] ,  [Last_updated]  )  SELECT       [Shop_product_price_id] ,   [Shop_id] ,   [Item_id] ,   [Nested_ID] ,   [Price] ,  [Last_updated]  from  " + empty2 + ".dbo.tblDefNestedProductPriceShopBased  set identity_insert tblDefNestedProductPriceShopBased OFF";
				SqlTransaction trans95 = trans;
				string commandText97 = empty;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans95, CommandType.Text, commandText97, null, ref RecrodAffected);
				Application.DoEvents();
				frmPrgBar.PB.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "tblDefNestedProductPriceCustomerBased";
				empty = "truncate table tblDefNestedProductPriceCustomerBased;";
				empty = empty + " set identity_insert tblDefNestedProductPriceCustomerBased ON insert into tblDefNestedProductPriceCustomerBased  ([customer_product_price_id] ,   [customer_id] ,   [item_id] ,   [Nested_ID] ,   [Price] ,  [Last_updated]  )  SELECT       [customer_product_price_id] ,   [customer_id] ,   [item_id] ,   [Nested_ID] ,   [Price] ,  [Last_updated]  from  " + empty2 + ".dbo.tblDefNestedProductPriceCustomerBased  set identity_insert tblDefNestedProductPriceCustomerBased OFF";
				SqlTransaction trans96 = trans;
				string commandText98 = empty;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans96, CommandType.Text, commandText98, null, ref RecrodAffected);
				Application.DoEvents();
				frmPrgBar.PB.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "tbldefcardtype";
				empty = "truncate table tbldefcardtype;";
				empty = empty + " set identity_insert tbldefcardtype ON insert into tbldefcardtype  ([ID] ,   [Name] ,   [Code] ,   [Comments],created_by,created_date,modified_by,modified_date,ExpireAfterDays    )  SELECT       [ID] ,   [Name] ,   [Code] ,   [Comments],created_by,created_date,modified_by,modified_date,ExpireAfterDays     from  " + empty2 + ".dbo.tbldefcardtype  set identity_insert tbldefcardtype OFF";
				SqlTransaction trans97 = trans;
				string commandText99 = empty;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans97, CommandType.Text, commandText99, null, ref RecrodAffected);
				Application.DoEvents();
				frmPrgBar.PB.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "tblGiftCardRegions";
				empty = "truncate table tblGiftCardRegions;";
				empty = empty + " set identity_insert tblGiftCardRegions ON insert into tblGiftCardRegions  ([ID] ,   [GiftCardType_Id] ,   [Region_Id]    )  SELECT       [ID] ,   [GiftCardType_Id] ,   [Region_Id]  from  " + empty2 + ".dbo.tblGiftCardRegions  set identity_insert tblGiftCardRegions OFF";
				SqlTransaction trans98 = trans;
				string commandText100 = empty;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans98, CommandType.Text, commandText100, null, ref RecrodAffected);
				Application.DoEvents();
				frmPrgBar.PB.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "tbldefCards";
				empty = "truncate table tbldefCards;";
				empty = empty + " set identity_insert tbldefCards ON insert into tbldefCards  ([id] ,   [Card_no] ,   [Alternate_card_no] ,   [Batch_no],Shop_id,current_Loc,Card_Type_id,No_of_gift_card,is_Fixed_den,amount,Ref_no,Card_Gen_Date,Card_Status,created_by,creation_date,modified_by,modified_date,IsActive,PhoneMobile,MemberName    )  SELECT       [id] ,   [Card_no] ,   [Alternate_card_no] ,   [Batch_no],Shop_id,current_Loc,Card_Type_id,No_of_gift_card,is_Fixed_den,amount,Ref_no,Card_Gen_Date,Card_Status,created_by,creation_date,modified_by,modified_date,IsActive,PhoneMobile,MemberName    from  " + empty2 + ".dbo.tbldefCards  set identity_insert tbldefCards OFF";
				SqlTransaction trans99 = trans;
				string commandText101 = empty;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans99, CommandType.Text, commandText101, null, ref RecrodAffected);
				Application.DoEvents();
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "tblLineItemShopBasedInventoryConfiguration";
				empty = "truncate table tblLineItemShopBasedInventoryConfiguration;";
				empty = empty + " set identity_insert tblLineItemShopBasedInventoryConfiguration ON insert into tblLineItemShopBasedInventoryConfiguration  ([config_id], [shop_id], [lineitem_id],  [config_value] )  SELECT    [config_id], [shop_id], [lineitem_id],  [config_value]  from  " + empty2 + ".dbo.tblLineItemShopBasedInventoryConfiguration  set identity_insert tblLineItemShopBasedInventoryConfiguration OFF";
				SqlTransaction trans100 = trans;
				string commandText102 = empty;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans100, CommandType.Text, commandText102, null, ref RecrodAffected);
				Application.DoEvents();
				frmPrgBar.PB.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "tblshopProductInventory";
				empty = "truncate table tblshopProductInventory;";
				empty = empty + "  insert into tblshopProductInventory  ([shop_inventory_id], [shop_id], [quantity],  [Product_Item_ID] , closing_inv , [TimeStamp] )  SELECT    [shop_inventory_id], [shop_id], [quantity],  [Product_Item_ID], closing_inv , [TimeStamp]  from  " + empty2 + ".dbo.tblshopProductInventory ";
				SqlTransaction trans101 = trans;
				string commandText103 = empty;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans101, CommandType.Text, commandText103, null, ref RecrodAffected);
				Application.DoEvents();
				frmPrgBar.PB.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "tblRackAllocation";
				empty = "truncate table tblRackAllocation;";
				empty = empty + "  insert into tblRackAllocation  ([Rack_id], [ShopID], [ProductItemID],  [EnteredDate] , [EnteredBy] , [EditedDate] , [EditedBy] )  SELECT    [Rack_id], [ShopID], [ProductItemID],  [EnteredDate], [EnteredBy] , [EditedDate] , [EditedBy]  from  " + empty2 + ".dbo.tblRackAllocation ";
				SqlTransaction trans102 = trans;
				string commandText104 = empty;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans102, CommandType.Text, commandText104, null, ref RecrodAffected);
				Application.DoEvents();
				frmPrgBar.PB.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "tblVendorCost ";
				empty = " truncate table tblVendorCost ; set identity_insert tblVendorCost on; insert into tblVendorCost  (id,  ProductItemId,  VendorCost,  DiscountPercentage,  Discount,  PurchasQty,  FOC )  select id,  ProductItemId,  VendorCost,  DiscountPercentage,  Discount,  PurchasQty,  FOC  from  " + empty2 + ".dbo.tblVendorCost ;  set identity_insert tblVendorCost off;";
				SqlTransaction trans103 = trans;
				string commandText105 = empty;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans103, CommandType.Text, commandText105, null, ref RecrodAffected);
				Application.DoEvents();
				frmPrgBar.PB.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "tblDefRacks";
				empty = " truncate table tblDefRacks; set identity_insert tblDefRacks on; insert into tblDefRacks   (Rack_id,  Shop_ID,  Rack_name,  EnteredDate, EnteredBy, EditedDate, EditedBy)  select Rack_id,    Shop_ID,  Rack_name,  EnteredDate, EnteredBy, EditedDate, EditedBy  from  " + empty2 + ".dbo.tblDefRacks ;  set identity_insert tblDefRacks off;";
				SqlTransaction trans104 = trans;
				string commandText106 = empty;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans104, CommandType.Text, commandText106, null, ref RecrodAffected);
				Application.DoEvents();
				frmPrgBar.PB.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "tblSalesDeletedLog";
				empty = " truncate table tblSalesDeletedLog; set identity_insert tblSalesDeletedLog on; insert into tblSalesDeletedLog   (PKID,  SalesDate,  Shop_ID,  UserID,  POSCode, ProductItemId, Quantity, Price, Cost, Discount, Total,TransactionTimeStamp)  select PKID,    SalesDate,  Shop_ID,  UserID,  POSCode, ProductItemId, Quantity, Price, Cost, Discount, Total,TransactionTimeStamp  from  " + empty2 + ".dbo.tblSalesDeletedLog ;  set identity_insert tblSalesDeletedLog off;";
				SqlTransaction trans105 = trans;
				string commandText107 = empty;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans105, CommandType.Text, commandText107, null, ref RecrodAffected);
				Application.DoEvents();
				frmPrgBar.PB.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "tblDefAdjustmentReason";
				empty = " truncate table tblSalespersonCommission; set identity_insert tblSalespersonCommission on; insert into tblSalespersonCommission   (ID,  Salespersonid,  shop_id,  sale_id, commissionpercentage)  select ID,    Salespersonid,  shop_id,  sale_id, commissionpercentage  from  " + empty2 + ".dbo.tblSalespersonCommission ;  set identity_insert tblSalespersonCommission off;";
				SqlTransaction trans106 = trans;
				string commandText108 = empty;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans106, CommandType.Text, commandText108, null, ref RecrodAffected);
				Application.DoEvents();
				frmPrgBar.PB.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "tblSalespersonCommission";
				empty = "truncate table tblDefAdjustmentReason;";
				empty = empty + "  SET IDENTITY_INSERT tblDefAdjustmentReason ON  insert into tblDefAdjustmentReason  ([ReasonID], [ReasonDescription],[EnteredDate],  [EnteredBy] ,[EditedDate],[EditedBy],[sort_order])  SELECT    [ReasonID], [ReasonDescription],[EnteredDate], [EnteredBy],[EditedDate],[EditedBy],[sort_order] from  " + empty2 + ".dbo.tblDefAdjustmentReason  SET IDENTITY_INSERT tblDefAdjustmentReason OFF ";
				SqlTransaction trans107 = trans;
				string commandText109 = empty;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans107, CommandType.Text, commandText109, null, ref RecrodAffected);
				Application.DoEvents();
				frmPrgBar.PB.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "tblMushroomCommon";
				empty = "truncate table tblMushroomCommon;";
				empty = empty + "  SET IDENTITY_INSERT tblMushroomCommon ON  insert into tblMushroomCommon  ([mushroom_common_id], [expiry_service],[membership_fee],  [renewal_fee] ,[membership_card_expiry],[psr_expiry],[shop_priority_date],[shop_priority_validity],[membership_duration],[Membership_Signature],[LM],[TM],[label_type],[production_product_detail],[STR_product_name_report],[replication_status])  SELECT    [mushroom_common_id], [expiry_service],[membership_fee], [renewal_fee] ,[membership_card_expiry],[psr_expiry],[shop_priority_date],[shop_priority_validity],[membership_duration],[Membership_Signature],[LM],[TM],[label_type],[production_product_detail],[STR_product_name_report],[replication_status] from  " + empty2 + ".dbo.tblMushroomCommon  SET IDENTITY_INSERT tblMushroomCommon OFF ";
				SqlTransaction trans108 = trans;
				string commandText110 = empty;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans108, CommandType.Text, commandText110, null, ref RecrodAffected);
				Application.DoEvents();
				frmPrgBar.PB.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "tblDefCustomerFeedback";
				empty = " truncate table tblDefCustomerFeedback; set identity_insert tblDefCustomerFeedback on; insert into tblDefCustomerFeedback   (Feedback_id,  Shop_ID,  Feedback_value,  EnteredDate)  select Feedback_id,    Shop_ID,  Feedback_value,  EnteredDate  from  " + empty2 + ".dbo.tblDefCustomerFeedback ;  set identity_insert tblDefCustomerFeedback off;";
				SqlTransaction trans109 = trans;
				string commandText111 = empty;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans109, CommandType.Text, commandText111, null, ref RecrodAffected);
				Application.DoEvents();
				frmPrgBar.PB.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "tblDefOrderType";
				empty = " truncate table tblDefOrderType; set identity_insert tblDefOrderType on; insert into tblDefOrderType   (Order_Type_id,  Order_Type_code,  sort_order,  Description,  readonly,   EnteredDate, EnteredBy, EditedDate, EditedBy)  select Order_Type_id,  Order_Type_code,  sort_order,  Description,  readonly,  EnteredDate, EnteredBy, EditedDate, EditedBy  from  " + empty2 + ".dbo.tblDefOrderType ;  set identity_insert tblDefOrderType off;";
				SqlTransaction trans110 = trans;
				string commandText112 = empty;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans110, CommandType.Text, commandText112, null, ref RecrodAffected);
				Application.DoEvents();
				frmPrgBar.PB.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "tblDefBuyingpurpose";
				empty = " truncate table tblDefBuyingpurpose; set identity_insert tblDefBuyingpurpose on; insert into tblDefBuyingpurpose   (Buying_purpose_id,  Buying_purpose_code,  sort_order,  Description,  readonly,   EnteredDate, EnteredBy, EditedDate, EditedBy)  select Buying_purpose_id,  Buying_purpose_code,  sort_order,  Description,  readonly,  EnteredDate, EnteredBy, EditedDate, EditedBy  from  " + empty2 + ".dbo.tblDefBuyingpurpose ;  set identity_insert tblDefBuyingpurpose off;";
				SqlTransaction trans111 = trans;
				string commandText113 = empty;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans111, CommandType.Text, commandText113, null, ref RecrodAffected);
				Application.DoEvents();
				frmPrgBar.PB.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "tblSalespersonPayments";
				empty = " truncate table tblSalespersonPayments; insert into tblSalespersonPayments   (pk_id,  shop_id,  salesperson_id,  receipt_no, transaction_date, amount, bank_name, cheque_no, payment_type_id, transaction_type, comments, CreditCard_ID, Exchange_Rate, SyncDate, Cash_Amount)  select pk_id,    shop_id,  salesperson_id,  receipt_no, transaction_date, amount, bank_name, cheque_no, payment_type_id, transaction_type, comments, CreditCard_ID, Exchange_Rate, SyncDate, Cash_Amount  from  " + empty2 + ".dbo.tblSalespersonPayments ; ";
				SqlTransaction trans112 = trans;
				string commandText114 = empty;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans112, CommandType.Text, commandText114, null, ref RecrodAffected);
				Application.DoEvents();
				frmPrgBar.PB.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "tblsalestemp";
				empty = " truncate table tblsalestemp; insert into tblsalestemp   (sale_id, shop_id, member_id, sale_date, credit_card_id, invoice_no, invoice_type, adjustment_amount, GT_amount, Mark_Discount, NT_amount, adjustment_comments, user_id, pos_code, book_no, member_no, sale_ref_no, employee_id, cust_cash, cust_bal, Cust_name, isCreditSale, isMixSale, Cash_amt, Card_amt, vat, PointsEarned, PointsEarnedValue, PointsRedeemed, PointsRedeemedValue, memberShopID, external_ref_id, external_ref_type, Exchange_Rate, EmployeeRegNo, EmployeeName, DepartmentName, DepartmentId, IsMultiplePayments, CreditAmount, OfflineTillSaleID, CustomerReceipt, CustomerPrevBalance, TableDesc, TableId, TableStatus, SaleReturningNo, DMNO, DNO, IsWebSale, CouponNo, Override_UserId, ShowTagPrice, TransactionId, IsManual, Vendor, Gift_Card_amt, TransactionTime, SerialNumber, SyncDate, UpdatedSyncDate, Tender_Cash_Amount, Additional_Comments, MobileNumber, Email, IsVoided, POSID, FBRInvoiceNo, FBRResponseCode, ResCode_543Pay, ResMsg_543Pay, PaymentID_543Pay, RefNum_543Pay, SaleReturnShopID, TourID, TouristID, Nationality, City, AdjustmentReasonId, MAKGlobalSyncStatus, ESD_INV_Code, ESD_INV_No, ESD_TPIN, ESD_FiscalCode, ESD_TerminalID, ESD_QRCode, OrderTypeID, BuyingPurposeID, CityName, AdvanceOrder_Id, LPONumber, NTNNumber, PrivilegedPerson, RegisterName, TaxAccountName, Currency_id, Currency_denomination, Status, CurrencyCode, StoreCode, MajentoId,OriginalCurrencyPoints) select     sale_id, shop_id, member_id, sale_date, credit_card_id, invoice_no, invoice_type, adjustment_amount, GT_amount, Mark_Discount, NT_amount, adjustment_comments, user_id, pos_code, book_no, member_no, sale_ref_no, employee_id, cust_cash, cust_bal, Cust_name, isCreditSale, isMixSale, Cash_amt, Card_amt, vat, PointsEarned, PointsEarnedValue, PointsRedeemed, PointsRedeemedValue, memberShopID, external_ref_id, external_ref_type, Exchange_Rate, EmployeeRegNo, EmployeeName, DepartmentName, DepartmentId, IsMultiplePayments, CreditAmount, OfflineTillSaleID, CustomerReceipt, CustomerPrevBalance, TableDesc, TableId, TableStatus, SaleReturningNo, DMNO, DNO, IsWebSale, CouponNo, Override_UserId, ShowTagPrice, TransactionId, IsManual, Vendor, Gift_Card_amt, TransactionTime, SerialNumber, SyncDate, UpdatedSyncDate, Tender_Cash_Amount, Additional_Comments, MobileNumber, Email, IsVoided, POSID, FBRInvoiceNo, FBRResponseCode, ResCode_543Pay, ResMsg_543Pay, PaymentID_543Pay, RefNum_543Pay, SaleReturnShopID, TourID, TouristID, Nationality, City, AdjustmentReasonId, MAKGlobalSyncStatus, ESD_INV_Code, ESD_INV_No, ESD_TPIN, ESD_FiscalCode, ESD_TerminalID, ESD_QRCode, OrderTypeID, BuyingPurposeID, CityName, AdvanceOrder_Id, LPONumber, NTNNumber, PrivilegedPerson, RegisterName, TaxAccountName, Currency_id, Currency_denomination, Status, CurrencyCode, StoreCode, MajentoId,OriginalCurrencyPoints  from  " + empty2 + ".dbo.tblsalestemp ; ";
				SqlTransaction trans113 = trans;
				string commandText115 = empty;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans113, CommandType.Text, commandText115, null, ref RecrodAffected);
				Application.DoEvents();
				frmPrgBar.PB.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "tblSalesLineItemsTemp";
				empty = " truncate table tblSalesLineItemsTemp; insert into tblSalesLineItemsTemp   (sale_line_item_id, shop_id, sale_id, Unit_price, discount_ID, product_discount_amount, mem_discount_amount, qty, is_return_item, Product_Item_ID, avg_Cost, product_adj_Discount, product_mkt_Discount, pro_vat, pro_weight, product_batch_no, Taged_Price, additional_tax_percent, additional_tax, Exchange_Rate, VatFactor, PriceIncludeVat, DiscountFromTagPrice, VatOnRetailPrice, PriceForDiscount, PriceAfterDiscount, VatChargedPerUnit, employee_id, VendorId, Vat_Type, Loyality_CashDiscount, Loyality_EarnedPoints, DiscountCategory, Product_code, NestedItemId, Con_Unit, PackSize, CustomerDiscount, ShopShare, TaxCode, TaxCodeID, BarcodeType, CouponDisc, ReasonID, ReturnReason, GRNDate, BatchNo, SPCommValue, RRP) select     sale_line_item_id, shop_id, sale_id, Unit_price, discount_ID, product_discount_amount, mem_discount_amount, qty, is_return_item, Product_Item_ID, avg_Cost, product_adj_Discount, product_mkt_Discount, pro_vat, pro_weight, product_batch_no, Taged_Price, additional_tax_percent, additional_tax, Exchange_Rate, VatFactor, PriceIncludeVat, DiscountFromTagPrice, VatOnRetailPrice, PriceForDiscount, PriceAfterDiscount, VatChargedPerUnit, employee_id, VendorId, Vat_Type, Loyality_CashDiscount, Loyality_EarnedPoints, DiscountCategory, Product_code, NestedItemId, Con_Unit, PackSize, CustomerDiscount, ShopShare, TaxCode, TaxCodeID, BarcodeType, CouponDisc, ReasonID, ReturnReason, GRNDate, BatchNo, SPCommValue, RRP  from  " + empty2 + ".dbo.tblSalesLineItemsTemp ; ";
				SqlTransaction trans114 = trans;
				string commandText116 = empty;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans114, CommandType.Text, commandText116, null, ref RecrodAffected);
				Application.DoEvents();
				frmPrgBar.PB.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "tblTables";
				empty = " truncate table tblTables; set identity_insert tblTables on; insert into tblTables   (TableId,  TableGroupId,  TableCode,  TableName,  IsActive,   SortOrder, ParentId,No_Of_Persons)  select TableId,  TableGroupId,  TableCode,  TableName,  IsActive,  SortOrder, ParentId, No_Of_Persons from  " + empty2 + ".dbo.tblTables ;  set identity_insert tblTables off;";
				SqlTransaction trans115 = trans;
				string commandText117 = empty;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans115, CommandType.Text, commandText117, null, ref RecrodAffected);
				Application.DoEvents();
				frmPrgBar.PB.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "tblTableGroups";
				empty = " truncate table tblTableGroups; set identity_insert tblTableGroups on; insert into tblTableGroups   (GroupId,  GroupName,  GroupCode,  IsActive,   SortOrder)  select GroupId,  GroupName,  GroupCode,  IsActive,  SortOrder  from  " + empty2 + ".dbo.tblTableGroups ;  set identity_insert tblTableGroups off;";
				SqlTransaction trans116 = trans;
				string commandText118 = empty;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans116, CommandType.Text, commandText118, null, ref RecrodAffected);
				Application.DoEvents();
				frmPrgBar.PB.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "tblSalespersonCommissionSlab";
				empty = " truncate table tblSalespersonCommissionSlab; insert into tblSalespersonCommissionSlab   (Slab_id,  Slab_code,  Start_Range,  End_Range,  Commission_Percentage,   EnteredDate, EnteredBy, EditedDate, EditedBy)  select Slab_id,  Slab_code,  Start_Range,  End_Range,  Commission_Percentage,  EnteredDate, EnteredBy, EditedDate, EditedBy  from  " + empty2 + ".dbo.tblSalespersonCommissionSlab ; ";
				SqlTransaction trans117 = trans;
				string commandText119 = empty;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans117, CommandType.Text, commandText119, null, ref RecrodAffected);
				Application.DoEvents();
				frmPrgBar.PB.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "tblsalespersoncommissionslabdetail";
				empty = " truncate table tblsalespersoncommissionslabdetail; insert into tblsalespersoncommissionslabdetail   (pk_id,  Slab_id,  Salesperson_id,  EnteredDate, EnteredBy, EditedDate, EditedBy)  select pk_id,  Salesperson_id,  Slab_id,  EnteredDate, EnteredBy, EditedDate, EditedBy  from  " + empty2 + ".dbo.tblsalespersoncommissionslabdetail ; ";
				SqlTransaction trans118 = trans;
				string commandText120 = empty;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans118, CommandType.Text, commandText120, null, ref RecrodAffected);
				Application.DoEvents();
				frmPrgBar.PB.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "tblDefCurrency";
				empty = " truncate table tblDefCurrency; set identity_insert tblDefCurrency on  insert into tblDefCurrency   (Currency_id,  Currency,  Currency_Name,  Iso_Currency_Code,  Currency_Symbol,   Culture_Identifier, Base_Currency, Secondary_Currency)  select Currency_id,  Currency,  Currency_Name,  Iso_Currency_Code,  Currency_Symbol,   Culture_Identifier, Base_Currency, Secondary_Currency  from  " + empty2 + ".dbo.tblDefCurrency ;  set identity_insert tblDefCurrency off; ";
				SqlTransaction trans119 = trans;
				string commandText121 = empty;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans119, CommandType.Text, commandText121, null, ref RecrodAffected);
				Application.DoEvents();
				frmPrgBar.PB.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "tblCurrencyRates";
				empty = " truncate table tblCurrencyRates; set identity_insert tblCurrencyRates on  insert into tblCurrencyRates   (Currency_Rate_Id,  Currency_Id,  Base_to_Currency,  Exchange_Rate, Start_Date, End_date, last_updated)  select Currency_Rate_Id,  Currency_Id,  Base_to_Currency,  Exchange_Rate, Start_Date, End_date, last_updated  from  " + empty2 + ".dbo.tblCurrencyRates ;  set identity_insert tblCurrencyRates off; ";
				SqlTransaction trans120 = trans;
				string commandText122 = empty;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans120, CommandType.Text, commandText122, null, ref RecrodAffected);
				Application.DoEvents();
				frmPrgBar.PB.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "tblLicense";
				empty = " truncate table tblmultirowdata; set identity_insert tblmultirowdata on; insert into tblmultirowdata   (PKID,  LicenseID,  APIName,  APIDescription, LicenseValue, LicenseDate)   select PKID,  LicenseID,  APIName,  APIDescription, LicenseValue, LicenseDate  from  " + empty2 + ".dbo.tblmultirowdata ;  set identity_insert tblmultirowdata off;";
				SqlTransaction trans121 = trans;
				string commandText123 = empty;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans121, CommandType.Text, commandText123, null, ref RecrodAffected);
				Application.DoEvents();
				frmPrgBar.PB.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "tblProductGroups";
				empty = " truncate table tblProductGroups; set identity_insert tblProductGroups on  insert into tblProductGroups   (PkId,  ProductItemId,  EnteredDateTime,  GroupName)  select PkId,  ProductItemId,  EnteredDateTime,  GroupName  from  " + empty2 + ".dbo.tblProductGroups ;  set identity_insert tblProductGroups off; ";
				SqlTransaction trans122 = trans;
				string commandText124 = empty;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans122, CommandType.Text, commandText124, null, ref RecrodAffected);
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(condition, "OfflineTill", TextCompare: true) == 0)
				{
					SystemConfigurationDAL systemConfigurationDAL = new SystemConfigurationDAL();
					systemConfigurationDAL.UpdateRCMSKey("CANDELA_ID", array[0], trans);
					systemConfigurationDAL.UpdateRCMSKey("CANDELA_ID1", array[1], trans);
					systemConfigurationDAL.UpdateRCMSKey("CANDELA_ID2", array[2], trans);
					systemConfigurationDAL.UpdateRCMSKey("CANDELA_ID3", array[4], trans);
					systemConfigurationDAL.UpdateRCMSKey("schema_version", array[3], trans);
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text.ToString(), "", TextCompare: true) != 0)
				{
					empty = string.Empty;
					empty = " update tblcomputerlist set " + text.ToString() + " where  computer_name = Host_Name()      ";
					SqlTransaction trans123 = trans;
					string commandText125 = empty;
					RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(trans123, CommandType.Text, commandText125, null, ref RecrodAffected);
				}
				trans.Commit();
				try
				{
					if ((num <= 0) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(PushDiffPriceOfflineTill.ToUpper(), "TRUE", TextCompare: true) == 0))
					{
						DataTable dataTable2 = new DataTable();
						dataTable2 = new DALReports().GetDataTable("SELECT CONVERT(DATETIME, CONVERT(VARCHAR(19),max(syncdate), 120)) from tbldefproductprice");
						DateTime dateTime = default(DateTime);
						if (dataTable2.Rows.Count > 0)
						{
							dateTime = Conversions.ToDate(dataTable2.Rows[0][0]);
						}
						empty = "Insert into tblOfflineSync(OfflinePOSCode,TableName,LastSyncTime) values('" + posCode.ToString() + "','tblDefProductPrice','" + dateTime.ToString("yyyy-MM-dd HH:mm:ss") + "')";
						SQLHelper.ExecuteNonQuery(source, CommandType.Text, empty, null);
					}
				}
				catch (Exception ex9)
				{
					ProjectData.SetProjectError(ex9);
					Exception ex10 = ex9;
					throw ex10;
				}
				try
				{
					if ((num2 <= 0) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(PushDiffPriceOfflineTill.ToUpper(), "TRUE", TextCompare: true) == 0))
					{
						DataTable dataTable3 = new DataTable();
						dataTable3 = new DALReports().GetDataTable("SELECT CONVERT(DATETIME, CONVERT(VARCHAR(19),max(last_updated), 120)) from tbldefproductpriceshopbased");
						if (dataTable3.Rows.Count > 0)
						{
							if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable3.Rows[0][0])))
							{
								DateTime dateTime2 = Conversions.ToDate(dataTable3.Rows[0][0]);
								empty = "Insert into tblOfflineSync(OfflinePOSCode,TableName,LastSyncTime) values('" + posCode.ToString() + "','tbldefproductpriceshopbased','" + dateTime2.ToString("yyyy-MM-dd HH:mm:ss") + "')";
								SQLHelper.ExecuteNonQuery(source, CommandType.Text, empty, null);
							}
							else
							{
								empty = "Insert into tblOfflineSync(OfflinePOSCode,TableName,LastSyncTime) values('" + posCode.ToString() + "','tbldefproductpriceshopbased',getdate())";
								SQLHelper.ExecuteNonQuery(source, CommandType.Text, empty, null);
							}
						}
						else
						{
							empty = "Insert into tblOfflineSync(OfflinePOSCode,TableName,LastSyncTime) values('" + posCode.ToString() + "','tbldefproductpriceshopbased',getdate())";
							SQLHelper.ExecuteNonQuery(source, CommandType.Text, empty, null);
						}
					}
				}
				catch (Exception ex11)
				{
					ProjectData.SetProjectError(ex11);
					Exception ex12 = ex11;
					throw ex12;
				}
				try
				{
					if ((num3 <= 0) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(PushDiffPriceOfflineTill.ToUpper(), "TRUE", TextCompare: true) == 0) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(PushDiscountToOfflinetill.ToUpper(), "TRUE", TextCompare: true) == 0))
					{
						DataTable dataTable4 = new DataTable();
						empty = "Insert into tblOfflineSync(OfflinePOSCode,TableName,LastSyncTime) values('" + posCode.ToString() + "','tblDefDiscounts',getdate())";
						SQLHelper.ExecuteNonQuery(source, CommandType.Text, empty, null);
					}
					else if ((num3 > 0) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(PushDiffPriceOfflineTill.ToUpper(), "TRUE", TextCompare: true) == 0) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(PushDiscountToOfflinetill.ToUpper(), "TRUE", TextCompare: true) == 0))
					{
						bool flag = false;
						SqlConnection source2 = new SqlConnection(source);
						DataTable dataTable5 = new DataTable();
						dataTable5 = new DALReports().GetDataTableWithExternalConnection("select case when CONVERT(DATETIME, CONVERT(VARCHAR(19),entereddate, 120)) > CONVERT(DATETIME, CONVERT(VARCHAR(19),editeddate, 120))  then CONVERT(DATETIME, CONVERT(VARCHAR(19),entereddate, 120))  else CONVERT(DATETIME, CONVERT(VARCHAR(19),editeddate, 120))  end as maxdate from(select CONVERT(DATETIME, CONVERT(VARCHAR(19),max(entereddate), 120))  as entereddate,CONVERT(DATETIME, CONVERT(VARCHAR(19),isnull(max(editeddate),max(entereddate)), 120))  as editeddate from tbldefdiscounts) b", source2);
						DateTime dateTime3 = default(DateTime);
						if (dataTable5.Rows.Count > 0 && !Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable5.Rows[0][0])))
						{
							dateTime3 = Conversions.ToDate(dataTable5.Rows[0][0]);
						}
						empty = "Update tblOfflineSync set LastSyncTime='" + dateTime3.ToString("yyyy-MM-dd HH:mm:ss") + "' where tablename='tblDefDiscounts' and OfflinePOSCode='" + posCode.ToString() + "';";
						SQLHelper.ExecuteNonQuery(source, CommandType.Text, empty, null);
					}
				}
				catch (Exception ex13)
				{
					ProjectData.SetProjectError(ex13);
					Exception ex14 = ex13;
					throw ex14;
				}
				empty = string.Empty;
				empty = " insert into tblConfigurationTransferHistory (transferDate,ShopId,SourceDB, DestinationDB) values('" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "'," + Conversions.ToString(shopID) + " , '" + dataSource.ToUpper() + "-" + database2.ToUpper() + "', '" + sqlConnection.DataSource.ToString().ToUpper() + "-" + sqlConnection.Database.ToString().ToUpper() + "') ";
				try
				{
					SQLHelper.ExecuteNonQuery(destination, CommandType.Text, empty, null);
					Configuration configuration = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
					configuration.AppSettings.Settings.Remove("ShopServerInfo");
					configuration.AppSettings.Settings.Add("ShopServerInfo", dataSource + "," + database2);
					configuration.Save(ConfigurationSaveMode.Modified);
					ConfigurationManager.RefreshSection("appSettings");
				}
				catch (SqlException ex15)
				{
					ProjectData.SetProjectError(ex15);
					SqlException ex16 = ex15;
					throw ex16;
				}
				catch (Exception ex17)
				{
					ProjectData.SetProjectError(ex17);
					Exception ex18 = ex17;
					throw ex18;
				}
				empty = string.Empty;
				empty = "DECLARE @SQLCmd nvarchar(1000)  DECLARE @Trig varchar(500)  DECLARE @sch varchar(500)  DECLARE TGCursor CURSOR FOR  SELECT ISNULL(tbl.name, '') AS [schemaName]  , trg.name AS triggerName  FROM sys.triggers trg  LEFT OUTER JOIN (SELECT tparent.object_id, ts.name  FROM sys.tables tparent  INNER JOIN sys.schemas ts ON TS.schema_id = tparent.SCHEMA_ID)  AS tbl ON tbl.OBJECT_ID = trg.parent_id  OPEN TGCursor  FETCH NEXT FROM TGCursor INTO @sch,@Trig  WHILE @@FETCH_STATUS = 0  BEGIN  if (@Trig <> 'tr_tblsalesupdate' ) and (@trig <> 'tr_tblsupplierinvoiceupdate') Begin  SET @SQLCmd = N'DROP TRIGGER [' + @sch + '].[' + @Trig + ']'  EXEC sp_executesql @SQLCmd  END  FETCH next FROM TGCursor INTO @sch,@Trig  End CLOSE TGCursor  DEALLOCATE TGCursor ";
				try
				{
					SQLHelper.ExecuteNonQuery(destination, CommandType.Text, empty, null);
				}
				catch (Exception ex19)
				{
					ProjectData.SetProjectError(ex19);
					Exception ex20 = ex19;
					throw ex20;
				}
				return true;
			}
			catch (Exception ex21)
			{
				ProjectData.SetProjectError(ex21);
				Exception ex22 = ex21;
				throw ex22;
			}
			finally
			{
				sqlConnection.Close();
				if (frmPrgBar != null)
				{
					frmPrgBar.Close();
				}
			}
		}
	}

	public bool ImportProductPriceTable(string destination, string source, int shopID, string posCode, bool IsAlreadyAdded, string TableName, int ProductPriceId = 0)
	{
		SqlConnection sqlConnection = new SqlConnection(destination);
		string database = sqlConnection.Database;
		SqlConnection sqlConnection2 = new SqlConnection(source);
		string dataSource = sqlConnection2.DataSource;
		string database2 = sqlConnection2.Database;
		if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(sqlConnection2.DataSource.ToUpper(), sqlConnection.DataSource.ToUpper(), TextCompare: true) == 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(sqlConnection2.Database.ToUpper(), sqlConnection.Database.ToUpper(), TextCompare: true) == 0) ? true : false)
		{
			throw new Exception("Shop server and offline till can not be same.");
		}
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string empty = string.Empty;
			string empty2 = string.Empty;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataSource.ToUpper(), sqlConnection.DataSource.ToUpper(), TextCompare: true) != 0)
			{
				empty = "use master; SELECT * FROM sysservers where srvname='" + dataSource.Split('\\')[0] + "' and datasource  = N'" + dataSource + "'";
				DataRow dataRow = new DALReports().ReturnDataRow(empty, sqlTransaction);
				if (dataRow == null)
				{
					string commandText = "use master; if exists (SELECT * FROM sysservers where srvname='" + dataSource.Split('\\')[0] + "') begin EXEC sp_dropserver @server=N'" + dataSource.Split('\\')[0] + "' end;";
					SQLHelper.ExecuteNonQuery(destination, CommandType.Text, commandText, null);
					empty = "EXEC sp_addlinkedserver @server=N'" + dataSource.Split('\\')[0] + "',@srvproduct=N'',@provider=N'SQLNCLI',@datasrc=N'" + dataSource + "';";
					SQLHelper.ExecuteNonQuery(destination, CommandType.Text, empty, null);
				}
				empty2 = "[" + dataSource.Split('\\')[0] + "].[" + database2 + "]";
				sqlTransaction.Connection.ChangeDatabase(database);
			}
			else
			{
				empty2 = "[" + database2 + "]";
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(TableName, "tbldefproductpriceshopbased", TextCompare: true) == 0)
			{
				if (!IsAlreadyAdded)
				{
					empty = " truncate table tblDefProductPriceShopBased; set identity_insert tblDefProductPriceShopBased on; insert into tblDefProductPriceShopBased  (Shop_product_price_id,Shop_id,Item_id,Price,Last_updated)  select Shop_product_price_id,Shop_id,Item_id,Price,Last_updated  from " + empty2 + ".dbo.tblDefProductPriceShopBased  set identity_insert tblDefProductPriceShopBased off;";
					string commandText2 = empty;
					long RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected);
				}
				else
				{
					empty = string.Empty;
					empty = "if not exists(select * from tbldefproductpriceshopbased where shop_product_price_id=" + Conversions.ToString(ProductPriceId) + ") Begin  set identity_insert tbldefproductpriceshopbased on;  insert into tbldefproductpriceshopbased  (Shop_product_price_id,Shop_id,Item_id,Price,Last_updated)  select Shop_product_price_id,Shop_id,Item_id,Price,Last_updated  from  " + empty2 + ".dbo.tbldefproductpriceshopbased where shop_product_price_id=" + Conversions.ToString(ProductPriceId) + " ;  set identity_insert tbldefproductpriceshopbased off; End else Begin Update tbldefproductpriceshopbased set Shop_id=t2.Shop_id,Item_id=t2.Item_id,Price=t2.Price,Last_updated=t2.Last_updated from tbldefproductpriceshopbased t1 inner join " + empty2 + ".dbo.tbldefproductpriceshopbased t2 on t1.Shop_product_price_id = t2.Shop_product_price_id where t2.Shop_product_price_id=" + Conversions.ToString(ProductPriceId) + "; END ";
					string commandText3 = empty;
					long RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText3, null, ref RecrodAffected);
				}
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(TableName, "tblDefDiscounts", TextCompare: true) == 0)
			{
				if (!IsAlreadyAdded)
				{
					empty = " truncate table tblDefDiscounts; set identity_insert tblDefDiscounts on; insert into tblDefDiscounts  (discount_id,discount_name,discount_code,discount_duration,discount_start_date,  discount_end_date,sort_order,discount,discount_type,charged_to,which_products,  comments,discount_category,which_shops,readonly,mkt_applicable_for,discount_start_time,  discount_end_time,Is_All_Time,Is_All_Days,Days_of_Weeks,Membership_Type,Is_Campaign,Exchange_Rate,which_customer_type,  EnteredDate, EnteredBy, EditedDate, EditedBy,IsShopBasedPrice )  select discount_id,discount_name,discount_code,discount_duration,discount_start_date,  discount_end_date,sort_order,discount,discount_type,charged_to,which_products,  comments,discount_category,which_shops,readonly,mkt_applicable_for,discount_start_time,  discount_end_time, Is_All_Time, Is_All_Days, Days_of_Weeks,Membership_Type,Is_Campaign,Exchange_Rate,which_customer_type,  EnteredDate, EnteredBy, EditedDate, EditedBy,IsShopBasedPrice  from  " + empty2 + ".dbo.tblDefDiscounts ;  set identity_insert tblDefDiscounts off;";
					string commandText4 = empty;
					long RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText4, null, ref RecrodAffected);
				}
				else
				{
					empty = string.Empty;
					empty = "if not exists(select * from tblDefDiscounts where discount_id=" + Conversions.ToString(ProductPriceId) + ") Begin  set identity_insert tblDefDiscounts on;  insert into tblDefDiscounts  (discount_id,discount_name,discount_code,discount_duration,discount_start_date,discount_end_date,sort_order,discount,discount_type,charged_to,which_products,comments,discount_category,which_shops,readonly,mkt_applicable_for,discount_start_time,discount_end_time,Is_All_Time,Is_All_Days,Days_of_Weeks,Membership_Type,Is_Campaign,Exchange_Rate,which_Customer_Type,EnteredDate,EnteredBy,EditedDate,EditedBy,IsShopBasedPrice)  select discount_id,discount_name,discount_code,discount_duration,discount_start_date,discount_end_date,sort_order,discount,discount_type,charged_to,which_products,comments,discount_category,which_shops,readonly,mkt_applicable_for,discount_start_time,discount_end_time,Is_All_Time,Is_All_Days,Days_of_Weeks,Membership_Type,Is_Campaign,Exchange_Rate,which_Customer_Type,EnteredDate,EnteredBy,EditedDate,EditedBy,IsShopBasedPrice  from  " + empty2 + ".dbo.tblDefDiscounts where discount_id=" + Conversions.ToString(ProductPriceId) + " ;  set identity_insert tblDefDiscounts off; End else Begin Update tblDefDiscounts set discount_name=t2.discount_name,discount_code=t2.discount_code,discount_duration=t2.discount_duration,discount_start_date=t2.discount_start_date,discount_end_date=t2.discount_end_date,sort_order=t2.sort_order,discount=t2.discount,discount_type=t2.discount_type,charged_to=t2.charged_to,which_products=t2.which_products,comments=t2.comments,discount_category=t2.discount_category,which_shops=t2.which_shops,readonly=t2.readonly,mkt_applicable_for=t2.mkt_applicable_for,discount_start_time=t2.discount_start_time,discount_end_time=t2.discount_end_time,Is_All_Time=t2.Is_All_Time,Is_All_Days=t2.Is_All_Days,Days_of_Weeks=t2.Days_of_Weeks,Membership_Type=t2.Membership_Type,Is_Campaign=t2.Is_Campaign,Exchange_Rate=t2.Exchange_Rate,which_Customer_Type=t2.which_Customer_Type,EnteredDate=t2.EnteredDate,EnteredBy=t2.EnteredBy,EditedDate=t2.EditedDate,EditedBy=t2.EditedBy,IsShopBasedPrice=t2.IsShopBasedPrice from tblDefDiscounts t1 inner join " + empty2 + ".dbo.tblDefDiscounts t2 on t1.discount_id = t2.discount_id where t2.discount_id=" + Conversions.ToString(ProductPriceId) + "; END ";
					string commandText5 = empty;
					long RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText5, null, ref RecrodAffected);
				}
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(TableName, "tblDefDiscountProducts", TextCompare: true) == 0)
			{
				if (!IsAlreadyAdded)
				{
					empty = " truncate table tblDefDiscountProducts; set identity_insert tblDefDiscountProducts on; insert into tblDefDiscountProducts  (discount_product_id,discount_id,discount,discount_type,Product_Item_ID,DiscCategory) select discount_product_id,discount_id,discount,discount_type,Product_Item_ID,DiscCategory from  " + empty2 + ".dbo.tblDefDiscountProducts ;  set identity_insert tblDefDiscountProducts off;";
					string commandText6 = empty;
					long RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText6, null, ref RecrodAffected);
				}
				else
				{
					empty = "if not exists(select * from tblDefDiscountProducts where discount_product_id=" + Conversions.ToString(ProductPriceId) + ") Begin  set identity_insert tblDefDiscountProducts on;  insert into tblDefDiscountProducts  (discount_product_id,discount_id,discount,discount_type,Product_Item_ID,DiscCategory)  select discount_product_id,discount_id,discount,discount_type,Product_Item_ID,DiscCategory  from  " + empty2 + ".dbo.tblDefDiscountProducts where discount_product_id=" + Conversions.ToString(ProductPriceId) + " ;  set identity_insert tblDefDiscountProducts off; End else Begin Update tblDefDiscountProducts set discount_id=t2.discount_id,discount=t2.discount,discount_type=t2.discount_type,Product_Item_ID=t2.Product_Item_ID,DiscCategory=t2.DiscCategory from tblDefDiscountProducts t1 inner join " + empty2 + ".dbo.tblDefDiscountProducts t2 on t1.discount_product_id = t2.discount_product_id where t2.discount_product_id=" + Conversions.ToString(ProductPriceId) + "; END ";
					string commandText7 = empty;
					long RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText7, null, ref RecrodAffected);
				}
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(TableName, "tblDefDiscountShops", TextCompare: true) == 0)
			{
				if (!IsAlreadyAdded)
				{
					empty = " truncate table tblDefDiscountShops ; set identity_insert tblDefDiscountShops on  insert into tblDefDiscountShops  (discount_shop_id,  discount_id, shop_id)  select discount_shop_id,discount_id,shop_id  from " + empty2 + ".dbo.tblDefDiscountShops set identity_insert tblDefDiscountShops off ";
					string commandText8 = empty;
					long RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText8, null, ref RecrodAffected);
				}
				else
				{
					empty = "if not exists(select * from tblDefDiscountShops where discount_shop_id=" + Conversions.ToString(ProductPriceId) + ") Begin  set identity_insert tblDefDiscountShops on;  insert into tblDefDiscountShops  (discount_shop_id,discount_id,shop_id)  select discount_shop_id,discount_id,shop_id  from  " + empty2 + ".dbo.tblDefDiscountShops where discount_shop_id=" + Conversions.ToString(ProductPriceId) + " ;  set identity_insert tblDefDiscountShops off; End else Begin Update tblDefDiscountShops set discount_id=t2.discount_id,shop_id=t2.shop_id  from tblDefDiscountShops t1 inner join " + empty2 + ".dbo.tblDefDiscountShops t2 on t1.discount_shop_id = t2.discount_shop_id where t2.discount_shop_id=" + Conversions.ToString(ProductPriceId) + "; END ";
					string commandText9 = empty;
					long RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText9, null, ref RecrodAffected);
				}
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(TableName, "tbldefdiscountProductsTier", TextCompare: true) == 0)
			{
				if (!IsAlreadyAdded)
				{
					empty = " truncate table tbldefdiscountProductsTier; set identity_insert tbldefdiscountProductsTier on; insert into tbldefdiscountProductsTier  (Tier_ID, Discount_ID, Product_Item_ID, From_Qty, To_Qty, Price) select Tier_ID, Discount_ID, Product_Item_ID, From_Qty, To_Qty, Price from  " + empty2 + ".dbo.tbldefdiscountProductsTier ;  set identity_insert tbldefdiscountProductsTier off;";
					string commandText10 = empty;
					long RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText10, null, ref RecrodAffected);
				}
				else
				{
					empty = "if not exists(select * from tbldefdiscountProductsTier where Tier_ID=" + Conversions.ToString(ProductPriceId) + ") Begin  set identity_insert tbldefdiscountProductsTier on;  insert into tbldefdiscountProductsTier  (Tier_ID,Discount_ID,Product_Item_ID,From_Qty,To_Qty,Price)  select Tier_ID,Discount_ID,Product_Item_ID,From_Qty,To_Qty,Price  from  " + empty2 + ".dbo.tbldefdiscountProductsTier where Tier_ID=" + Conversions.ToString(ProductPriceId) + " ;  set identity_insert tbldefdiscountProductsTier off; End else Begin Update tbldefdiscountProductsTier set Discount_ID=t2.Discount_ID,Product_Item_ID=t2.Product_Item_ID,From_Qty=t2.From_Qty,To_Qty=t2.To_Qty,Price=t2.Price  from tbldefdiscountProductsTier t1 inner join " + empty2 + ".dbo.tbldefdiscountProductsTier t2 on t1.Tier_ID = t2.Tier_ID where t2.Tier_ID=" + Conversions.ToString(ProductPriceId) + "; END ";
					string commandText11 = empty;
					long RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText11, null, ref RecrodAffected);
				}
			}
			else if (!IsAlreadyAdded)
			{
				empty = " truncate table tblDefProductPrice; set identity_insert tblDefProductPrice on; insert into tblDefProductPrice  (product_price_id,product_price,start_date,end_date,readonly,product_item_id,SyncDate,RRP)  select product_price_id,product_price,start_date,end_date,readonly,product_item_id,SyncDate,RRP  from  " + empty2 + ".dbo.tblDefProductPrice ;  set identity_insert tblDefProductPrice off;";
				string commandText12 = empty;
				long RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText12, null, ref RecrodAffected);
			}
			else
			{
				empty = string.Empty;
				empty = "if not exists(select * from tbldefproductprice where product_price_id=" + Conversions.ToString(ProductPriceId) + ") Begin  set identity_insert tblDefProductPrice on;  insert into tblDefProductPrice  (product_price_id,product_price,start_date,end_date,readonly,product_item_id,SyncDate,RRP)  select product_price_id,product_price,start_date,end_date,readonly,product_item_id,SyncDate,RRP  from  " + empty2 + ".dbo.tblDefProductPrice where product_price_id=" + Conversions.ToString(ProductPriceId) + " ;  set identity_insert tblDefProductPrice off; End else Begin Update tblDefProductPrice set product_price=t2.product_price,start_date=t2.start_date,end_date=t2.end_date,readonly=t2.readonly,product_item_id=t2.product_item_id,syncdate=t2.syncdate, RRP=t2.RRP  from tblDefProductPrice t1 inner join " + empty2 + ".dbo.tblDefProductPrice t2 on t1.product_price_id = t2.product_price_id where t2.product_price_id=" + Conversions.ToString(ProductPriceId) + "; END ";
				string commandText13 = empty;
				long RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText13, null, ref RecrodAffected);
			}
			sqlTransaction.Commit();
			try
			{
				bool result = default(bool);
				return result;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			throw ex4;
		}
		finally
		{
			sqlConnection.Close();
		}
	}

	public bool DeleteRecords(string destination, string source, int shopID, string posCode, int DeletedRecordId, string tablename)
	{
		SqlConnection sqlConnection = new SqlConnection(destination);
		string database = sqlConnection.Database;
		SqlConnection sqlConnection2 = new SqlConnection(source);
		string dataSource = sqlConnection2.DataSource;
		string database2 = sqlConnection2.Database;
		if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(sqlConnection2.DataSource.ToUpper(), sqlConnection.DataSource.ToUpper(), TextCompare: true) == 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(sqlConnection2.Database.ToUpper(), sqlConnection.Database.ToUpper(), TextCompare: true) == 0) ? true : false)
		{
			throw new Exception("Shop server and offline till can not be same.");
		}
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string empty = string.Empty;
			string empty2 = string.Empty;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataSource.ToUpper(), sqlConnection.DataSource.ToUpper(), TextCompare: true) != 0)
			{
				empty = "use master; SELECT * FROM sysservers where srvname='" + dataSource.Split('\\')[0] + "' and datasource  = N'" + dataSource + "'";
				DataRow dataRow = new DALReports().ReturnDataRow(empty, sqlTransaction);
				if (dataRow == null)
				{
					string commandText = "use master; if exists (SELECT * FROM sysservers where srvname='" + dataSource.Split('\\')[0] + "') begin EXEC sp_dropserver @server=N'" + dataSource.Split('\\')[0] + "' end;";
					SQLHelper.ExecuteNonQuery(destination, CommandType.Text, commandText, null);
					empty = "EXEC sp_addlinkedserver @server=N'" + dataSource.Split('\\')[0] + "',@srvproduct=N'',@provider=N'SQLNCLI',@datasrc=N'" + dataSource + "';";
					SQLHelper.ExecuteNonQuery(destination, CommandType.Text, empty, null);
				}
				empty2 = "[" + dataSource.Split('\\')[0] + "].[" + database2 + "]";
				sqlTransaction.Connection.ChangeDatabase(database);
			}
			else
			{
				empty2 = "[" + database2 + "]";
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(tablename.ToUpper(), "tblDefProductPriceshopbased".ToUpper(), TextCompare: true) == 0)
			{
				empty = "Delete from tblDefProductPriceshopbased where shop_Product_Price_Id='" + Conversions.ToString(DeletedRecordId) + "'";
				string commandText2 = empty;
				long RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected);
			}
			else
			{
				empty = "Delete from tblDefProductPrice where Product_Price_Id='" + Conversions.ToString(DeletedRecordId) + "'";
				string commandText3 = empty;
				long RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText3, null, ref RecrodAffected);
			}
			sqlTransaction.Commit();
			bool result = default(bool);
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
			sqlConnection.Close();
		}
	}

	public bool DeleteRecordsAll(string destination, string source, int shopID, string posCode, string tablename)
	{
		SqlConnection sqlConnection = new SqlConnection(destination);
		string database = sqlConnection.Database;
		SqlConnection sqlConnection2 = new SqlConnection(source);
		string dataSource = sqlConnection2.DataSource;
		string database2 = sqlConnection2.Database;
		if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(sqlConnection2.DataSource.ToUpper(), sqlConnection.DataSource.ToUpper(), TextCompare: true) == 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(sqlConnection2.Database.ToUpper(), sqlConnection.Database.ToUpper(), TextCompare: true) == 0) ? true : false)
		{
			throw new Exception("Shop server and offline till can not be same.");
		}
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string empty = string.Empty;
			string empty2 = string.Empty;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataSource.ToUpper(), sqlConnection.DataSource.ToUpper(), TextCompare: true) != 0)
			{
				empty = "use master; SELECT * FROM sysservers where srvname='" + dataSource.Split('\\')[0] + "' and datasource  = N'" + dataSource + "'";
				DataRow dataRow = new DALReports().ReturnDataRow(empty, sqlTransaction);
				if (dataRow == null)
				{
					string commandText = "use master; if exists (SELECT * FROM sysservers where srvname='" + dataSource.Split('\\')[0] + "') begin EXEC sp_dropserver @server=N'" + dataSource.Split('\\')[0] + "' end;";
					SQLHelper.ExecuteNonQuery(destination, CommandType.Text, commandText, null);
					empty = "EXEC sp_addlinkedserver @server=N'" + dataSource.Split('\\')[0] + "',@srvproduct=N'',@provider=N'SQLNCLI',@datasrc=N'" + dataSource + "';";
					SQLHelper.ExecuteNonQuery(destination, CommandType.Text, empty, null);
				}
				empty2 = "[" + dataSource.Split('\\')[0] + "].[" + database2 + "]";
				sqlTransaction.Connection.ChangeDatabase(database);
			}
			else
			{
				empty2 = "[" + database2 + "]";
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(tablename.ToUpper(), "tblDefProductPriceshopbased".ToUpper(), TextCompare: true) == 0)
			{
				empty = "Delete from tblDefProductPriceshopbased ";
				string commandText2 = empty;
				long RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected);
			}
			sqlTransaction.Commit();
			bool result = default(bool);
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
			sqlConnection.Close();
		}
	}

	public bool TransferSales(string destination, string source, ref frmProgressBar_Dynamic frmPrgBar, int shopID, int UserID, OfflineSessionType TransferType = OfflineSessionType.Manual)
	{
		SqlConnection sqlConnection = new SqlConnection(source);
		SqlConnection sqlConnection2 = new SqlConnection(destination);
		string empty = string.Empty;
		SqlCommand sqlCommand = new SqlCommand();
		checked
		{
			try
			{
				if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(sqlConnection2.DataSource.ToUpper(), sqlConnection.DataSource.ToUpper(), TextCompare: true) == 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(sqlConnection2.Database.ToUpper(), sqlConnection.Database.ToUpper(), TextCompare: true) == 0) ? true : false)
				{
					if (frmPrgBar != null)
					{
						frmPrgBar.Close();
					}
					throw new Exception("Shop server and offline till can not be same.");
				}
				if (frmPrgBar != null)
				{
					frmPrgBar.lblStatus.Text = "Executing OfflineTillSessions SP";
					Application.DoEvents();
				}
				int num;
				try
				{
					sqlCommand.Parameters.Add("@ShopID", SqlDbType.NVarChar).Value = shopID.ToString();
					sqlCommand.Parameters.Add("@UserID", SqlDbType.NVarChar).Value = UserID.ToString();
					sqlCommand.Parameters.Add("@SourceDB", SqlDbType.NVarChar).Value = sqlConnection.DataSource.ToString().ToUpper() + "-" + sqlConnection.Database.ToString().ToUpper();
					sqlCommand.Parameters.Add("@DestinationDB", SqlDbType.NVarChar).Value = sqlConnection2.DataSource.ToString().ToUpper() + "-" + sqlConnection2.Database.ToString().ToUpper();
					sqlCommand.Parameters.Add("@SessionStartedBy", SqlDbType.NVarChar).Value = TransferType.ToString();
					sqlCommand.Parameters.Add("@SessionID", SqlDbType.Int);
					sqlCommand.Parameters["@SessionID"].Direction = ParameterDirection.Output;
					sqlCommand.CommandText = "SP_OfflineTillSessions";
					sqlCommand.CommandType = CommandType.StoredProcedure;
					sqlCommand.CommandTimeout = 500;
					sqlCommand.Connection = sqlConnection;
					sqlConnection.Open();
					sqlCommand.ExecuteNonQuery();
					num = Conversions.ToInteger(sqlCommand.Parameters["@SessionID"].Value);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					throw new Exception("Error on execution of SP OfflineTillSessions");
				}
				finally
				{
					sqlConnection.Close();
				}
				DataTable dataTable = new DataTable();
				empty = string.Empty;
				empty = "select top(500)  *, (CASE When tblSales.isMixSale = 'True' then 'Cash and CC' WHEN isnull(tblSales.credit_card_id, 0) > 0 THEN 'Credit Card' when isnull(tblsales.isCreditSale,0) > 0 then 'Credit Sales' else 'Cash Sales'  END) AS MOP, '' as [Transfer Status] from tblSales  INNER JOIN tblsalesTransferHistory ON tblSales.Sale_id = tblSalesTransferHistory.salesid  WHERE tblSalesTransferHistory.session_id = " + Conversions.ToString(num) + " AND tblSalesTransferHistory.status = 'InProgress'   ";
				dataTable = new DALReports().GetDataTableWithExternalConnection(empty, sqlConnection);
				if (frmPrgBar != null)
				{
					frmPrgBar.lblStatus.Text = "Calculating data";
				}
				Application.DoEvents();
				if (dataTable.Rows.Count > 0)
				{
					if (frmPrgBar != null)
					{
						frmPrgBar.PB.Maximum = dataTable.Rows.Count;
						frmPrgBar.lblStatus.Text = "Transferring sales";
					}
					Application.DoEvents();
					SqlConnection sqlConnection3 = new SqlConnection(source);
					SqlTransaction sqlTransaction = default(SqlTransaction);
					foreach (DataRow row in dataTable.Rows)
					{
						Id = (int)Math.Round(Conversion.Val(row["Sale_id"].ToString()));
						if (frmPrgBar != null)
						{
							frmPrgBar.lblStatus.Text = "Transfering sales no: " + Conversions.ToString(Id);
						}
						Application.DoEvents();
						TransType = row["MOP"].ToString();
						try
						{
							sqlConnection3.Open();
							sqlTransaction = sqlConnection3.BeginTransaction();
							empty = string.Empty;
							empty = "Update tblSalesTransferHistory SET status = 'Transfered', transferDate=getdate() where salesid = " + Conversions.ToString(Id) + " and session_id = " + Conversions.ToString(num) + "";
							AddTransferHistory(empty, sqlTransaction);
							if (Save(sqlConnection2.ConnectionString, source))
							{
								sqlTransaction.Commit();
							}
							else
							{
								sqlTransaction.Rollback();
								empty = "select isnull(count(*), 0) from tblsales where pos_code = '" + row["pos_code"].ToString() + "' and shop_id = " + Conversions.ToString(Conversion.Val(row["shop_id"].ToString())) + " and sale_date = '" + Strings.Format(RuntimeHelpers.GetObjectValue(row["sale_date"]), "yyyy/MM/dd hh:mm:ss tt") + "' and OfflineTillSaleID = " + Conversions.ToString(Id) + " and nt_amount = " + Conversions.ToString(Conversion.Val(row["nt_amount"].ToString())) + "";
								int num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(destination, CommandType.Text, empty.ToString(), null));
								if (num2 > 0)
								{
									empty = "Update tblSalesTransferHistory SET status = 'Duplicate', transferDate=getdate() where salesid = " + Conversions.ToString(Id) + " and session_id = " + Conversions.ToString(num) + "";
									SQLHelper.ExecuteNonQuery(source, CommandType.Text, empty, null);
								}
							}
						}
						catch (Exception ex3)
						{
							ProjectData.SetProjectError(ex3);
							Exception ex4 = ex3;
							if (frmPrgBar != null)
							{
								frmPrgBar.lblStatus.Text = "Error transfering sales no (" + Conversions.ToString(Id) + ") " + ex4.Message;
							}
							Application.DoEvents();
							sqlTransaction.Rollback();
							UpdateSession(num, dataTable.Rows.Count, "Error", source);
							throw ex4;
						}
						finally
						{
							if (sqlConnection3.State == ConnectionState.Open)
							{
								sqlConnection3.Close();
							}
						}
						if (frmPrgBar != null && frmPrgBar.PB.Maximum > frmPrgBar.PB.Value)
						{
							frmPrgBar.PB.Value = frmPrgBar.PB.Value + 1;
						}
						Application.DoEvents();
					}
					if (frmPrgBar != null)
					{
						frmPrgBar.lblStatus.Text = "Updating OfflineTillSessions Table";
					}
					Application.DoEvents();
					UpdateSession(num, dataTable.Rows.Count, "Completed", source);
					if (frmPrgBar != null)
					{
						frmPrgBar.lblStatus.Text = "Sales transfer process completed successfully";
					}
					Application.DoEvents();
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("POS_Enhance_Closing").ToString().ToUpper(), "TRUE", TextCompare: true) != 0 && TransferType == OfflineSessionType.Manual)
					{
						FillModelforPOCashFlowReport(sqlConnection2.ConnectionString);
					}
					return true;
				}
				UpdateSession(num, dataTable.Rows.Count, "Completed", source);
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("POS_Enhance_Closing").ToString().ToUpper(), "TRUE", TextCompare: true) != 0 && TransferType == OfflineSessionType.Manual)
				{
					FillModelforPOCashFlowReport(sqlConnection2.ConnectionString);
				}
				return false;
			}
			catch (Exception ex5)
			{
				ProjectData.SetProjectError(ex5);
				Exception ex6 = ex5;
				throw ex6;
			}
			finally
			{
				if (frmPrgBar != null)
				{
					frmPrgBar.Close();
				}
			}
		}
	}

	public bool TransferSales(string destination, string source, int shopId, ref frmProgressBar_Dynamic frmPrgBar, string condition = "")
	{
		SqlConnection sqlConnection = new SqlConnection(source);
		SqlConnection sqlConnection2 = new SqlConnection(destination);
		string empty = string.Empty;
		checked
		{
			try
			{
				if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(sqlConnection2.DataSource.ToUpper(), sqlConnection.DataSource.ToUpper(), TextCompare: true) == 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(sqlConnection2.Database.ToUpper(), sqlConnection.Database.ToUpper(), TextCompare: true) == 0) ? true : false)
				{
					if (frmPrgBar != null)
					{
						frmPrgBar.Close();
					}
					throw new Exception("Shop server and webstore can not be same.");
				}
				DataTable dataTable = new DataTable();
				empty = string.Empty;
				empty = "select * from (select *, (CASE When tblSales.isMixSale = 'True' then 'Cash and CC' WHEN isnull(tblSales.credit_card_id, 0) > 0 THEN 'Credit Card' when isnull(tblsales.isCreditSale,0) > 0 then 'Credit Sales' else 'Cash Sales'  END) AS MOP, '' as [Transfer Status] from tblSales where 1=1  and sale_id not in (select salesid from tblwebordershistory) and shop_id=" + Conversions.ToString(shopId) + " ) Sales  order by 1 ";
				dataTable = new DALReports().GetDataTable(empty);
				frmPrgBar.lblStatus.Text = "Calculating data";
				Application.DoEvents();
				if (dataTable.Rows.Count > 0)
				{
					frmPrgBar.PB.Maximum = dataTable.Rows.Count;
					frmPrgBar.lblStatus.Text = "Transferring sales";
					Application.DoEvents();
					SqlTransaction sqlTransaction = default(SqlTransaction);
					foreach (DataRow row in dataTable.Rows)
					{
						Id = (int)Math.Round(Conversion.Val(row[0].ToString()));
						frmPrgBar.lblStatus.Text = "Transfering sales no: " + Conversions.ToString(Id);
						Application.DoEvents();
						TransType = row[4].ToString();
						SqlConnection sqlConnection3 = new SqlConnection(sqlConnection.ConnectionString);
						try
						{
							sqlConnection3.Open();
							sqlTransaction = sqlConnection3.BeginTransaction();
							empty = string.Empty;
							empty = " insert into tblwebordershistory (transferDate,SalesId,SourceDB, DestinationDB) values('" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "'," + Conversions.ToString(Id) + " , '" + sqlConnection.DataSource.ToString().ToUpper() + "-" + sqlConnection.Database.ToString().ToUpper() + "', '" + sqlConnection2.DataSource.ToString().ToUpper() + "-" + sqlConnection2.Database.ToString().ToUpper() + "') ";
							AddTransferHistory(empty, sqlTransaction);
							if (Save(sqlConnection2.ConnectionString, source))
							{
								sqlTransaction.Commit();
							}
							else
							{
								sqlTransaction.Rollback();
							}
						}
						catch (Exception ex)
						{
							ProjectData.SetProjectError(ex);
							Exception ex2 = ex;
							frmPrgBar.lblStatus.Text = "Error transfering sales no (" + Conversions.ToString(Id) + ") " + ex2.Message;
							Application.DoEvents();
							sqlTransaction.Rollback();
							throw ex2;
						}
						finally
						{
							if (sqlConnection3.State == ConnectionState.Open)
							{
								sqlConnection3.Close();
							}
						}
						if (frmPrgBar.PB.Maximum > frmPrgBar.PB.Value)
						{
							frmPrgBar.PB.Value = frmPrgBar.PB.Value + 1;
						}
						Application.DoEvents();
					}
					frmPrgBar.lblStatus.Text = "Sales transfer process completed successfully";
					Application.DoEvents();
					return true;
				}
				return false;
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				throw ex4;
			}
			finally
			{
				if (frmPrgBar != null)
				{
					frmPrgBar.Close();
				}
			}
		}
	}

	public bool Save(string destination, string source, string Condition = "")
	{
		try
		{
			string strMsgIfPhyAuditExists = "";
			FillModel(Id, 0, source);
			SaleAndReturnDAL saleAndReturnDAL = new SaleAndReturnDAL();
			bool flag = true;
			if (!saleAndReturnDAL.Add(mobjModel, global::Utility.Utility.EnumActions.Save, ref strMsgIfPhyAuditExists, destination))
			{
				return false;
			}
			if (mobjModel.IsVoided)
			{
				string commandText = "Update tblSales set IsVoided=1 where sale_id=" + Conversions.ToString(mobjModel.SaleID) + " AND Shop_id=" + Conversions.ToString(mobjModel.Shop.ShopID) + " ";
				SQLHelper.ExecuteNonQuery(destination, CommandType.Text, commandText, null);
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
	///  Function to transfer sales
	///  </summary>
	/// <param name="destination"></param>
	/// <param name="SaleId"></param>
	/// <param name="ShopId"></param>
	/// <returns></returns>
	/// <remarks>05-Aug-2014    R@! Shahid      Cr # 5994   Sales transfer utility to transfer sales on backup server</remarks>
	public bool TransferSalesToDestination(string destination, int SaleId, int ShopId)
	{
		try
		{
			string strMsgIfPhyAuditExists = "";
			FillModel(SaleId, ShopId, SQLHelper.CON_STR);
			SaleAndReturnDAL saleAndReturnDAL = new SaleAndReturnDAL();
			bool flag = true;
			if (!saleAndReturnDAL.Add(mobjModel, global::Utility.Utility.EnumActions.Save, ref strMsgIfPhyAuditExists, destination))
			{
				return false;
			}
			if (mobjModel.IsVoided)
			{
				string commandText = "Update tblSales set IsVoided=1 where sale_id=" + Conversions.ToString(mobjModel.SaleID) + " AND Shop_id=" + Conversions.ToString(mobjModel.Shop.ShopID) + " ";
				SQLHelper.ExecuteNonQuery(destination, CommandType.Text, commandText, null);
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

	public string funGetPOSCode(int ShopId, string PosCode, string Con_Str)
	{
		SqlConnection sqlConnection = new SqlConnection(Con_Str);
		SqlTransaction sqlTransaction = default(SqlTransaction);
		try
		{
			sqlConnection.Open();
			sqlTransaction = sqlConnection.BeginTransaction();
			string strSql = " SELECT MAX (SDR_ID) + 1  FROM tblPosCashFlowReport  WHERE  (Shop_id = '" + Conversions.ToString(ShopId) + "') AND (Pos_Name = '" + PosCode + "') ";
			DALReports dALReports = new DALReports();
			DataRow dataRow = dALReports.ReturnDataRow(strSql, sqlTransaction);
			if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
			{
				return Conversions.ToString(1);
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataRow[0], 0, TextCompare: true))
			{
				return Conversions.ToString(1);
			}
			return Strings.Format(RuntimeHelpers.GetObjectValue(dataRow[0]), "00000");
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			sqlTransaction?.Rollback();
			throw ex2;
		}
		finally
		{
			if (sqlConnection.State == ConnectionState.Open)
			{
				sqlConnection.Close();
			}
		}
	}

	public void FillModel(int SaleId, int ShopId, string source, string Condition = "")
	{
		checked
		{
			try
			{
				DataTable dataTable = new DataTable();
				DALReports dALReports = new DALReports();
				dataTable = ((ShopId <= 0) ? dALReports.GetDataTableWithExternalConnection("select *, (CASE When tblSales.isMixSale = 'True' then 'Cash and CC' WHEN isnull(tblSales.credit_card_id, 0) > 0 THEN 'Credit Card' when isnull(tblsales.isCreditSale,0) > 0 then 'Credit Sales' else 'Cash Sales'  END) AS MOP from tblSales where sale_id=" + Conversions.ToString(SaleId), new SqlConnection(source)) : dALReports.GetDataTableWithExternalConnection("select *, (CASE When tblSales.isMixSale = 'True' then 'Cash and CC' WHEN isnull(tblSales.credit_card_id, 0) > 0 THEN 'Credit Card' when isnull(tblsales.isCreditSale,0) > 0 then 'Credit Sales' else 'Cash Sales'  END) AS MOP from tblSales where sale_id=" + Conversions.ToString(SaleId) + " and shop_id=" + Conversions.ToString(ShopId), new SqlConnection(source)));
				mobjModel = new SaleAndReturn();
				SaleAndReturn saleAndReturn = mobjModel;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "Delete", TextCompare: true) == 0)
				{
					saleAndReturn.SaleID = SaleId;
				}
				else
				{
					saleAndReturn.SaleID = 0;
				}
				saleAndReturn.CustomerEmployee = new CustomerEmployees();
				saleAndReturn.CustomerEmployee.Department.ShopDepartmentID = (int)Math.Round(Conversion.Val(dataTable.Rows[0]["DepartmentId"].ToString()));
				saleAndReturn.CustomerEmployee.Department.ShopDepartmentName = dataTable.Rows[0]["DepartmentName"].ToString();
				saleAndReturn.CustomerEmployee.EmployeeName = dataTable.Rows[0]["EmployeeName"].ToString();
				saleAndReturn.CustomerEmployee.RegisterationNo = dataTable.Rows[0]["EmployeeRegNo"].ToString();
				saleAndReturn.POSInvoiceNo = string.Empty;
				saleAndReturn.Shop.ShopID = (int)Math.Round(Conversion.Val(dataTable.Rows[0]["shop_id"].ToString()));
				saleAndReturn.SaleDateTime = Conversions.ToDate(dataTable.Rows[0]["sale_date"].ToString());
				saleAndReturn.Customer.MemberID = (int)Math.Round(Conversion.Val(dataTable.Rows[0]["member_id"].ToString()));
				saleAndReturn.Customer.MemberName = dataTable.Rows[0]["Cust_name"].ToString();
				saleAndReturn.OfflineFBRInvoiceNo = dataTable.Rows[0]["FBRInvoiceNo"].ToString();
				saleAndReturn.IsWebSale = false;
				saleAndReturn.GrossTotal = Conversion.Val(dataTable.Rows[0]["Gt_Amount"].ToString());
				saleAndReturn.MarketingDiscount = Conversion.Val(dataTable.Rows[0]["Mark_Discount"].ToString());
				saleAndReturn.AdjustmentAmount = Conversion.Val(dataTable.Rows[0]["Adjustment_Amount"].ToString());
				saleAndReturn.VATAmount = Conversion.Val(dataTable.Rows[0]["Vat"].ToString());
				saleAndReturn.CreditCard.CreditCardID = (int)Math.Round(Conversion.Val(dataTable.Rows[0]["credit_card_id"].ToString()));
				saleAndReturn.NetTotal = Conversion.Val(dataTable.Rows[0]["nt_amount"].ToString());
				saleAndReturn.UserInfo.UserID = (int)Math.Round(Conversion.Val(dataTable.Rows[0]["user_id"].ToString()));
				saleAndReturn.UserInfo.POSCode = dataTable.Rows[0]["pos_code"].ToString();
				saleAndReturn.HoldingSaleID = 0;
				saleAndReturn.Employee.ShopEmployeeID = (int)Math.Round(Conversion.Val(dataTable.Rows[0]["employee_id"].ToString()));
				saleAndReturn.OfflineTillSaleID = (int)Math.Round(Conversion.Val(dataTable.Rows[0]["sale_id"].ToString()));
				saleAndReturn.AdjustmentReasonId = (int)Math.Round(Conversion.Val(dataTable.Rows[0]["AdjustmentReasonId"].ToString()));
				saleAndReturn.TransactionId = Conversions.ToString(Interaction.IIf(Information.IsDBNull(dataTable.Rows[0]["TransactionId"].ToString()), "NULL", Conversion.Val(dataTable.Rows[0]["TransactionId"].ToString())));
				saleAndReturn.IsManual = Conversions.ToBoolean(Interaction.IIf(Information.IsDBNull(dataTable.Rows[0]["IsManual"].ToString()), false, RuntimeHelpers.GetObjectValue(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataTable.Rows[0]["IsManual"].ToString(), "True", TextCompare: true) == 0, true, false))));
				saleAndReturn.Vendor = Conversions.ToString(Interaction.IIf(Information.IsDBNull(dataTable.Rows[0]["Vendor"].ToString()), "", dataTable.Rows[0]["Vendor"].ToString()));
				SaleAndReturn saleAndReturn2 = saleAndReturn;
				object obj = Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["MAKGlobalSyncStatus"])), null, RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["MAKGlobalSyncStatus"]));
				int? num = default(int?);
				saleAndReturn2.MAKSyncStatus = ((obj != null) ? ((int?)obj) : num);
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataTable.Rows[0]["MOP"].ToString(), "Cash Sales", TextCompare: true) == 0)
				{
					saleAndReturn.TransactionType = global::Utility.Utility.EnumSaleTransactionType.Cash;
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataTable.Rows[0]["MOP"].ToString(), "Credit Card", TextCompare: true) == 0)
				{
					saleAndReturn.TransactionType = global::Utility.Utility.EnumSaleTransactionType.CreditCard;
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataTable.Rows[0]["MOP"].ToString(), "Credit Sales", TextCompare: true) == 0)
				{
					saleAndReturn.TransactionType = global::Utility.Utility.EnumSaleTransactionType.Credit;
				}
				else
				{
					saleAndReturn.TransactionType = global::Utility.Utility.EnumSaleTransactionType.Mixed;
				}
				saleAndReturn.CustomerEmailAddress = dataTable.Rows[0]["Email"].ToString();
				if (Conversion.Val(dataTable.Rows[0]["MobileNumber"].ToString()) != 0.0)
				{
					saleAndReturn.CustomerMobileNo = Conversions.ToString(Conversion.Val(dataTable.Rows[0]["MobileNumber"].ToString()));
				}
				saleAndReturn.BalanceAmount = Conversion.Val(dataTable.Rows[0]["cust_bal"].ToString());
				saleAndReturn.CreditCardAmount = Conversion.Val(dataTable.Rows[0]["card_amt"].ToString());
				saleAndReturn.CashAmount = Conversion.Val(dataTable.Rows[0]["cust_cash"].ToString());
				if (global::Utility.Utility.gblnMultiCurrencyON)
				{
					saleAndReturn.ExchangeRate = Conversion.Val(dataTable.Rows[0]["Exchange_Rate"].ToString());
				}
				saleAndReturn.IsMultiplePyaments = Conversion.Val(dataTable.Rows[0]["IsMultiplePayments"].ToString()) != 0.0;
				saleAndReturn.CreditAmount = new decimal(Conversion.Val(dataTable.Rows[0]["CreditAmount"].ToString()));
				saleAndReturn.Comments = dataTable.Rows[0]["adjustment_comments"].ToString();
				saleAndReturn.ActivityLog.LogGroup = "Shop Activities";
				saleAndReturn.ActivityLog.ScreenTitle = "Sales and Return";
				saleAndReturn.ActivityLog.UserID = (int)Math.Round(Conversion.Val(dataTable.Rows[0]["user_id"].ToString()));
				saleAndReturn.ActivityLog.ShopID = (int)Math.Round(Conversion.Val(dataTable.Rows[0]["shop_id"].ToString()));
				saleAndReturn.CustomerShopID = (int)Math.Round(Conversion.Val(dataTable.Rows[0]["membershopid"].ToString()));
				saleAndReturn.NoOfCopies = 0;
				saleAndReturn.IsVoided = Conversions.ToBoolean(Interaction.IIf(Information.IsDBNull(dataTable.Rows[0]["IsVoided"].ToString()), false, RuntimeHelpers.GetObjectValue(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataTable.Rows[0]["IsVoided"].ToString(), "True", TextCompare: true) == 0, true, false))));
				DataTable dataTable2 = new DataTable();
				dataTable2 = ((ShopId <= 0) ? dALReports.GetDataTableWithExternalConnection("select * from tblSalesLineItems where sale_id=" + Conversions.ToString(Id) + " and shop_id=" + Conversions.ToString(saleAndReturn.ActivityLog.ShopID), new SqlConnection(source)) : dALReports.GetDataTableWithExternalConnection("select * from tblSalesLineItems where sale_id=" + Conversions.ToString(SaleId) + " and shop_id=" + Conversions.ToString(ShopId), new SqlConnection(source)));
				saleAndReturn.ExternalRefID = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["External_Ref_ID"])), string.Empty, RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["External_Ref_ID"])));
				saleAndReturn.ExternalRefType = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["External_Ref_type"])), string.Empty, RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["External_Ref_type"])));
				saleAndReturn.IsMultiplePyaments = Conversions.ToBoolean(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["IsMultiplePayments"])), string.Empty, RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["IsMultiplePayments"])));
				saleAndReturn.CurrencyId = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["Currency_id"])), 0, RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["Currency_id"])));
				saleAndReturn.Denomination = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["Currency_denomination"])), 0, RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["Currency_denomination"])));
				saleAndReturn.OriginalCurrencyPoints = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["OriginalCurrencyPoints"])), 0, RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["OriginalCurrencyPoints"])));
				saleAndReturn.FBRPOSID = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["POSID"])), 0, RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["POSID"])));
				saleAndReturn.ShowTagPrice = Conversions.ToBoolean(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["ShowTagPrice"])), 0, RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["ShowTagPrice"])));
				saleAndReturn.POSID = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["POSID"])), 0, RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["POSID"])));
				foreach (DataRow row in dataTable2.Rows)
				{
					SaleAndReturnItems saleAndReturnItems = new SaleAndReturnItems(0, (int)Math.Round(Conversion.Val(row["product_item_id"].ToString())), Conversion.Val(row["Qty"].ToString()), Conversion.Val(row["Unit_Price"].ToString()), Conversion.Val(row["Taged_Price"].ToString()));
					double num2 = 0.0;
					SaleAndReturnItems saleAndReturnItems2 = saleAndReturnItems;
					saleAndReturnItems2.ReasonID = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(row["ReasonID"])), 0, RuntimeHelpers.GetObjectValue(row["ReasonID"])));
					saleAndReturnItems2.ReasonDescription = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(row["ReturnReason"])), string.Empty, RuntimeHelpers.GetObjectValue(row["ReturnReason"])));
					num2 = 0.0;
					saleAndReturnItems2.ProductUnitDiscount = Conversion.Val(row["product_discount_amount"].ToString());
					saleAndReturnItems2.VATValue = Conversion.Val(row["pro_vat"].ToString());
					saleAndReturnItems2.AvgCost = Conversion.Val(row["avg_cost"].ToString());
					saleAndReturnItems2.ProductDiscountID = Conversion.Val(row["discount_id"].ToString());
					saleAndReturnItems2.CustomerDiscountPerUnit = Conversion.Val(row["mem_discount_amount"].ToString());
					saleAndReturnItems2.MarketingDiscountOnProduct = Conversion.Val(row["product_mkt_discount"].ToString());
					saleAndReturnItems2.AdjustmentOnProduct = Conversion.Val(row["product_adj_discount"].ToString());
					saleAndReturnItems2.ProductBatchNo = row["product_batch_no"].ToString();
					saleAndReturnItems2.Con_Factor = Conversion.Val(row["pro_weight"].ToString());
					if (global::Utility.Utility.gblnMultiCurrencyON)
					{
						saleAndReturnItems2.ExchangeRate = Conversion.Val(row["Exchange_Rate"].ToString());
					}
					saleAndReturnItems2.VatFactor = Math.Round(Conversion.Val(row["VatFactor"].ToString()), global::Utility.Utility.gintAmountRound);
					saleAndReturnItems2.PriceIncludeVat = Conversions.ToBoolean(row["PriceIncludeVat"].ToString());
					saleAndReturnItems2.DiscountFromTagPrice = Conversions.ToBoolean(row["DiscountFromTagPrice"].ToString());
					saleAndReturnItems2.VatOnRetailPrice = Math.Round(Conversion.Val(row["VatOnRetailPrice"].ToString()), global::Utility.Utility.gintAmountRound);
					saleAndReturnItems2.PriceForDiscount = Math.Round(Conversion.Val(row["PriceForDiscount"].ToString()), global::Utility.Utility.gintAmountRound);
					saleAndReturnItems2.PriceAfterDiscount = Math.Round(Conversion.Val(row["PriceAfterDiscount"].ToString()), global::Utility.Utility.gintAmountRound);
					saleAndReturnItems2.VatChargedPerUnit = Math.Round(Conversion.Val(row["VatChargedPerUnit"].ToString()), global::Utility.Utility.gintAmountRound);
					saleAndReturnItems2.Employee.ShopEmployeeID = (int)Math.Round(Math.Round(Conversion.Val(row["employee_id"].ToString()), global::Utility.Utility.gintAmountRound));
					saleAndReturnItems2.VendorId = (int)Math.Round(Math.Round(Conversion.Val(row["VendorId"].ToString()), global::Utility.Utility.gintAmountRound));
					saleAndReturnItems2.VatType = row["Vat_Type"].ToString();
					saleAndReturnItems2.ProductCode = row["Product_Code"].ToString();
					saleAndReturnItems2.NestedItemId = (int)Math.Round(Conversion.Val(row["NestedItemId"].ToString()));
					if ((global::Utility.Utility.blnIsLoyaltyClubOn && mobjModel.Customer.MemberID > 0) ? true : false)
					{
						saleAndReturnItems2.LoyalityCashDiscount = Conversion.Val(row["loyality_cashdiscount"].ToString());
						saleAndReturnItems2.CustomerDiscount = Conversion.Val(row["CustomerDiscount"].ToString());
						saleAndReturnItems2.LoyalityEarnedPoints = Conversion.Val(row["Loyality_EarnedPoints"].ToString());
					}
					saleAndReturnItems2 = null;
					if (saleAndReturnItems.Qty != 0.0)
					{
						saleAndReturn.ListOfSaleItems.Add(saleAndReturnItems);
					}
					else if ((saleAndReturnItems.Qty == 0.0 && saleAndReturn.IsVoided) ? true : false)
					{
						saleAndReturn.ListOfSaleItems.Add(saleAndReturnItems);
					}
				}
				DataTable dataTable3 = new DataTable();
				string text = "";
				int shopId;
				if (ShopId > 0)
				{
					text = "select * from tblSalesCashTenders where SaleID=" + Conversions.ToString(SaleId) + " and ShopId=" + Conversions.ToString(ShopId);
					shopId = ShopId;
				}
				else
				{
					text = "select * from tblSalesCashTenders where SaleID=" + Conversions.ToString(SaleId) + " and ShopId=" + Conversions.ToString(saleAndReturn.ActivityLog.ShopID);
					shopId = saleAndReturn.ActivityLog.ShopID;
				}
				dataTable3 = dALReports.GetDataTableWithExternalConnection(text, new SqlConnection(source));
				if (dataTable3 != null)
				{
					foreach (DataRow row2 in dataTable3.Rows)
					{
						TenderPaymentDetails tenderPaymentDetails = new TenderPaymentDetails();
						TenderPaymentDetails tenderPaymentDetails2 = tenderPaymentDetails;
						tenderPaymentDetails2.SaleId = SaleId;
						tenderPaymentDetails2.ShopId = shopId;
						tenderPaymentDetails2.TenderId = Convert.ToInt32(RuntimeHelpers.GetObjectValue(row2["TenderID"]));
						tenderPaymentDetails2.TenderAmount = Convert.ToDouble(RuntimeHelpers.GetObjectValue(row2["TenderAmount"]));
						tenderPaymentDetails2 = null;
						saleAndReturn.ListOfTenderPaymentDetails.Add(tenderPaymentDetails);
					}
				}
				DataTable dataTable4 = new DataTable();
				shopId = 0;
				if (ShopId > 0)
				{
					text = "select * from tblCreditCardInfo where Sale_ID=" + Conversions.ToString(SaleId) + " and Shop_Id=" + Conversions.ToString(ShopId);
					shopId = ShopId;
				}
				else
				{
					text = "select * from tblCreditCardInfo where Sale_ID=" + Conversions.ToString(SaleId) + " and Shop_Id=" + Conversions.ToString(saleAndReturn.ActivityLog.ShopID);
					shopId = saleAndReturn.ActivityLog.ShopID;
				}
				dataTable4 = dALReports.GetDataTableWithExternalConnection(text, new SqlConnection(source));
				foreach (DataRow row3 in dataTable4.Rows)
				{
					CreditCardInfo creditCardInfo = new CreditCardInfo();
					CreditCardInfo creditCardInfo2 = creditCardInfo;
					creditCardInfo2.Shop_Id = Conversions.ToString(shopId);
					creditCardInfo2.MsgTypeIdentifier = row3["Msg_Type_identfr"].ToString();
					creditCardInfo2.TransSeqNo = row3["Trans_Seq_No"].ToString();
					creditCardInfo2.CardNo = row3["Card_No"].ToString();
					creditCardInfo2.cardExpDate = row3["Card_exp_date"].ToString();
					creditCardInfo2.CardHolderName = row3["Card_Holder_name"].ToString();
					creditCardInfo2.Amount = row3["Amount"].ToString();
					creditCardInfo2.CardRespncCode = row3["Respnc_code"].ToString();
					creditCardInfo2.TerminalID = row3["Terminal_ID"].ToString();
					creditCardInfo2.MerchantID = row3["Merchant_ID"].ToString();
					creditCardInfo2.ApprovalCode = row3["Approval_code"].ToString();
					creditCardInfo2.TransRefNo = row3["Trans_Ref_no"].ToString();
					creditCardInfo2.InvoiceNo = row3["Trans_Invc_No"].ToString();
					creditCardInfo2.BatchNo = row3["Trans_Batch_No"].ToString();
					creditCardInfo2.AdditionalDataField = row3["Additional_Data_Field"].ToString();
					creditCardInfo2.ManualCharged = Convert.ToBoolean(RuntimeHelpers.GetObjectValue(row3["ManualCharged"]));
					creditCardInfo2.TestTransaction = Convert.ToBoolean(RuntimeHelpers.GetObjectValue(row3["ManualCharged"]));
					creditCardInfo2.integratedMachine = Conversions.ToInteger(row3["integrated_machine_id"]);
					creditCardInfo2.TransDate = Conversions.ToDate(row3["Trans_date"]);
					creditCardInfo2.creditcardID = Conversions.ToInteger(row3["credit_card_id"]);
					creditCardInfo2 = null;
					saleAndReturn.CreditCardinfo = creditCardInfo;
				}
				MemberEarnedPoints memberEarnedPoints = new MemberEarnedPoints();
				DataTable dataTable5 = new DataTable();
				if (global::Utility.Utility.blnIsLoyaltyClubOn)
				{
					if (saleAndReturn.Customer.MemberID > 0)
					{
						string text2 = "";
						double num3 = 0.0;
						text = ((ShopId <= 0) ? ("select * from tblMemberPointsEarnings where Sale_ID=" + Conversions.ToString(SaleId) + " and Shop_Id=" + Conversions.ToString(saleAndReturn.ActivityLog.ShopID)) : ("select * from tblMemberPointsEarnings where Sale_ID=" + Conversions.ToString(SaleId) + " and Shop_Id=" + Conversions.ToString(ShopId)));
						dataTable5 = dALReports.GetDataTableWithExternalConnection(text, new SqlConnection(source));
						if (dataTable5 != null)
						{
							foreach (DataRow row4 in dataTable5.Rows)
							{
								MemberEarnedPoints memberEarnedPoints2 = memberEarnedPoints;
								memberEarnedPoints2.Shop.ShopID = Conversions.ToInteger(row4["shop_id"].ToString());
								memberEarnedPoints2.MemberID = Conversions.ToInteger(row4["Member_Id"].ToString());
								memberEarnedPoints2.CustomerShopID = Conversions.ToInteger(row4["Member_Shop_Id"].ToString());
								memberEarnedPoints2.EarnedPoints = Conversions.ToInteger(row4["earned_points"].ToString());
								memberEarnedPoints2.EarnedPointsValue = Conversions.ToDecimal(row4["earned_points_value"].ToString());
								memberEarnedPoints2.EarningDateTime = Conversions.ToDate(row4["earning_DateTime"].ToString());
								if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("LoyaltyClubUpgradation").ToString().ToUpper(), "TRUE", TextCompare: true) == 0)
								{
									num3 = new MemberEarnedPointsDAL().GetBonusPointsPercentage(0, Conversions.ToInteger(row4["Member_Id"].ToString()), Conversions.ToInteger(row4["Member_Shop_Id"].ToString()));
									memberEarnedPoints2.EarnedBonusPoints = (int)Math.Round(Math.Round((double)memberEarnedPoints2.EarnedPoints * num3 / 100.0, global::Utility.Utility.gintAmountRound, MidpointRounding.AwayFromZero));
									memberEarnedPoints2.EarnedBonusPointsValue = Conversions.ToDecimal(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(memberEarnedPoints2.EarnedBonusPoints, Interaction.IIf(memberEarnedPoints2.EarnedPoints == 0, decimal.Divide(memberEarnedPoints2.EarnedPointsValue, 1m), decimal.Divide(memberEarnedPoints2.EarnedPointsValue, new decimal(memberEarnedPoints2.EarnedPoints)))));
								}
								else
								{
									memberEarnedPoints2.EarnedBonusPoints = 0;
									memberEarnedPoints2.EarnedBonusPointsValue = 0m;
								}
								memberEarnedPoints2 = null;
							}
						}
						saleAndReturn.MemberPoints = memberEarnedPoints;
					}
					else
					{
						MemberEarnedPoints memberEarnedPoints3 = new MemberEarnedPoints();
						MemberEarnedPoints memberEarnedPoints4 = memberEarnedPoints3;
						memberEarnedPoints4.Shop.ShopID = memberEarnedPoints4.Shop.ShopID;
						memberEarnedPoints4.EarnedPoints = 0;
						memberEarnedPoints4.EarnedPointsValue = 0m;
						memberEarnedPoints4.EarnedBonusPoints = 0;
						memberEarnedPoints4.EarnedBonusPointsValue = 0m;
						memberEarnedPoints4.EarnedPromoPoints = 0;
						memberEarnedPoints4.EarnedPromoPointsValue = 0m;
						memberEarnedPoints4 = null;
						saleAndReturn.MemberPoints = memberEarnedPoints3;
					}
				}
				text = ((ShopId <= 0) ? ("select * from tblMemberPointsRedeemed where Sale_ID=" + Conversions.ToString(SaleId) + " and Shop_Id=" + Conversions.ToString(saleAndReturn.ActivityLog.ShopID)) : ("select * from tblMemberPointsRedeemed where Sale_ID=" + Conversions.ToString(SaleId) + " and Shop_Id=" + Conversions.ToString(ShopId)));
				DataTable dataTableWithExternalConnection = dALReports.GetDataTableWithExternalConnection(text, new SqlConnection(source));
				text = ((ShopId <= 0) ? ("select * from tblSalespersonCommission where sale_id=" + Conversions.ToString(SaleId) + " and shop_id=" + Conversions.ToString(saleAndReturn.ActivityLog.ShopID)) : ("select * from tblSalespersonCommission where sale_id=" + Conversions.ToString(SaleId) + " and shop_id=" + Conversions.ToString(ShopId)));
				DataTable dataTableWithExternalConnection2 = dALReports.GetDataTableWithExternalConnection(text, new SqlConnection(source));
				if (dataTableWithExternalConnection2 != null)
				{
					saleAndReturn.ListOfSalesPersonCommission = new List<SalesPersonCommissionOnNetSale>();
					foreach (DataRow row5 in dataTableWithExternalConnection2.Rows)
					{
						SalesPersonCommissionOnNetSale salesPersonCommissionOnNetSale = new SalesPersonCommissionOnNetSale();
						salesPersonCommissionOnNetSale.EmployeeID = Conversions.ToInteger(row5["Salespersonid"]);
						salesPersonCommissionOnNetSale.CommisionPercentage = Conversions.ToDouble(row5["commissionpercentage"]);
						saleAndReturn.ListOfSalesPersonCommission.Add(salesPersonCommissionOnNetSale);
					}
				}
				saleAndReturn = null;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
		}
	}

	public bool GetWebOrders(string destination, string source, ref frmProgressBar_Dynamic frmPrgBar)
	{
		checked
		{
			try
			{
				SqlConnection sqlConnection = new SqlConnection(source);
				SqlConnection sqlConnection2 = new SqlConnection(destination);
				string empty = string.Empty;
				string text = string.Empty;
				if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(sqlConnection2.DataSource.ToUpper(), sqlConnection.DataSource.ToUpper(), TextCompare: true) == 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(sqlConnection2.Database.ToUpper(), sqlConnection.Database.ToUpper(), TextCompare: true) == 0) ? true : false)
				{
					if (frmPrgBar != null)
					{
						frmPrgBar.Close();
					}
					throw new Exception("Web shop and webstore can not be same.");
				}
				frmPrgBar.PB.Maximum = 10;
				frmPrgBar.lblStatus.Text = "Calculating";
				Application.DoEvents();
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(sqlConnection.DataSource.ToUpper(), sqlConnection2.DataSource.ToUpper(), TextCompare: true) != 0)
				{
					empty = "use master; SELECT * FROM sysservers where srvname='" + sqlConnection.DataSource.Split('\\')[0] + "' AND srvproduct=''";
					DataRow dataRow = new DALReports().ReturnDataRow(empty);
					if (dataRow == null)
					{
						empty = "EXEC sp_addlinkedserver @server=N'" + sqlConnection.DataSource.Split('\\')[0] + "',@srvproduct=N'',@provider=N'SQLNCLI',@datasrc=N'" + sqlConnection.DataSource + "';";
						SQLHelper.ExecuteNonQuery(destination, CommandType.Text, empty, null);
					}
					text = "[" + sqlConnection.DataSource.Split('\\')[0] + "].[" + sqlConnection.Database + "]";
				}
				empty = " select sale_id from " + text + ".dbo.tblsalesnptill Where sale_id > (select isnull(max(salesid),0) from " + text + ".dbo.tblOrdersTransferHistory )  ";
				int num = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlConnection2.ConnectionString, CommandType.Text, empty, null));
				if (num > 0)
				{
					Application.DoEvents();
					frmPrgBar.PB.Value += 2;
					Application.DoEvents();
					frmPrgBar.lblStatus.Text = "Recieving web orders";
					empty = " set identity_insert tblSalesNPTill on;  insert into tblSalesNPTill  (sale_id,shop_id,member_id, sale_date,credit_card_id,invoice_no, invoice_type,adjustment_amount,GT_amount, Mark_Discount,NT_amount,adjustment_comments, user_id,pos_code,book_no,member_no,sale_ref_no, employee_id,cust_cash,cust_bal,Cust_name, isCreditSale,isMixSale,Cash_amt,Card_amt, vat,PointsEarned,PointsEarnedValue,PointsRedeemed, PointsRedeemedValue,memberShopID,IsScanned, Exchange_Rate,Override_UserId,mobilenumber,cust_Address) (select sale_id,shop_id,member_id, sale_date,credit_card_id,invoice_no, invoice_type,adjustment_amount,GT_amount, Mark_Discount,NT_amount,adjustment_comments, user_id,pos_code,book_no,member_no,sale_ref_no, employee_id,cust_cash,cust_bal,Cust_name, isCreditSale,isMixSale,Cash_amt,Card_amt, vat,PointsEarned,PointsEarnedValue,PointsRedeemed, PointsRedeemedValue,memberShopID,IsScanned, Exchange_Rate,Override_UserId,mobilenumber,cust_Address from " + text + ".dbo.tblSalesNPTill  Where sale_id > (select isnull(max(salesid),0) from " + text + ".dbo.tblOrdersTransferHistory )) set identity_insert tblSalesNPTill off; ";
					SQLHelper.ExecuteNonQuery(sqlConnection2.ConnectionString, CommandType.Text, empty, null);
					Application.DoEvents();
					frmPrgBar.PB.Value += 4;
					Application.DoEvents();
					frmPrgBar.lblStatus.Text = "Recieving...";
					empty = "  set identity_insert tblSalesLineItemsNPTill on; insert into  tblSalesLineItemsNPTill   (sale_line_item_id,  shop_id,  sale_id,  Unit_price,  discount_ID,  product_discount_amount,  mem_discount_amount,  qty,  is_return_item,  Product_Item_ID,  avg_Cost,  product_adj_Discount,  product_mkt_Discount,  pro_vat,  pro_weight,  product_batch_no)  (select sale_line_item_id,  shop_id,  sale_id,  Unit_price,  discount_ID,  product_discount_amount,  mem_discount_amount,  qty,  is_return_item,  Product_Item_ID,  avg_Cost,  product_adj_Discount,  product_mkt_Discount,  pro_vat,  pro_weight,  product_batch_no, Exchange_Rate  from  " + text + ".dbo.tblSalesLineItemsNPTill  Where sale_id > (select isnull(max(salesid),0) from " + text + ".dbo.tblOrdersTransferHistory )) set identity_insert tblSalesLineItemsNPTill off;";
					SQLHelper.ExecuteNonQuery(sqlConnection2.ConnectionString, CommandType.Text, empty, null);
					Application.DoEvents();
					frmPrgBar.PB.Value += 4;
					Application.DoEvents();
					empty = string.Empty;
					empty = " Declare @id as int; set @id=(select isnull(max(sale_id),0) from tblsalesNPTill)  insert into " + text + ".dbo.tblOrdersTransferHistory (transferDate,SalesId,SourceDB, DestinationDB)values('" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "',@id ,'" + sqlConnection.DataSource.ToUpper() + "-" + sqlConnection.Database.ToUpper() + "', '" + sqlConnection2.DataSource.ToString().ToUpper() + "-" + sqlConnection2.Database.ToString().ToUpper() + "') ";
					SQLHelper.ExecuteNonQuery(destination, CommandType.Text, empty, null);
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
				if (frmPrgBar != null)
				{
					frmPrgBar.Close();
				}
			}
		}
	}

	public bool FillModelforPOCashFlowReport(string ConTo_ConnectionString = "")
	{
		checked
		{
			try
			{
				frmProgressBar_Dynamic frmProgressBar_Dynamic2 = new frmProgressBar_Dynamic();
				ModelDailyCashFlow modelDailyCashFlow = new ModelDailyCashFlow();
				int num = 0;
				frmProgressBar_Dynamic2.lblStatus.Text = "Getting Data of POSCashFlowReport";
				Application.DoEvents();
				string strSql = "SELECT * FROM tblPOSCashFlowReport where SDR_ID > (SELECT isnull(MAX(SDR_ID),0) FROM tblPOTransferHistory)";
				DataTable dataTable = new DALReports().GetDataTable(strSql);
				if (dataTable.Rows.Count > 0)
				{
					frmProgressBar_Dynamic2.PB.Maximum = dataTable.Rows.Count;
					frmProgressBar_Dynamic2.lblStatus.Text = "Transferring POS Closing Data";
					Application.DoEvents();
					SqlTransaction sqlTransaction = default(SqlTransaction);
					foreach (DataRow row in dataTable.Rows)
					{
						Id = Conversions.ToInteger(row[0].ToString());
						frmProgressBar_Dynamic2.lblStatus.Text = "Transfering PosCashFlowReport: " + Conversions.ToString(Id);
						Application.DoEvents();
						ModelDailyCashFlow modelDailyCashFlow2 = modelDailyCashFlow;
						modelDailyCashFlow2.SDRID = Conversions.ToString(Conversion.Val(row["SDR_ID"].ToString()));
						modelDailyCashFlow2.Shop.ShopID = (int)Math.Round(Conversion.Val(row["Shop_id"].ToString()));
						modelDailyCashFlow2.SDRDate = Conversions.ToDate(row["SDR_Date"].ToString());
						modelDailyCashFlow2.PosMsg = row["POS_Msg"].ToString();
						modelDailyCashFlow2.POSCode = row["POS_Name"].ToString();
						modelDailyCashFlow2.PhysicalCash5 = Conversion.Val(row["Physical_Cash_5"].ToString());
						modelDailyCashFlow2.PhysicalCash10 = Conversion.Val(row["Physical_Cash_10"].ToString());
						modelDailyCashFlow2.PhysicalCash20 = Conversion.Val(row["Physical_Cash_20"].ToString());
						modelDailyCashFlow2.PhysicalCash50 = Conversion.Val(row["Physical_Cash_50"].ToString());
						modelDailyCashFlow2.PhysicalCash100 = Conversion.Val(row["Physical_Cash_100"].ToString());
						modelDailyCashFlow2.PhysicalCash500 = Conversion.Val(row["Physical_Cash_500"].ToString());
						modelDailyCashFlow2.PhysicalCash1000 = Conversion.Val(row["Physical_Cash_1000"].ToString());
						modelDailyCashFlow2.PhysicalCash5000 = Conversion.Val(row["Physical_Cash_5000"].ToString());
						modelDailyCashFlow2.PhysicalCashOther = Conversion.Val(row["Physical_Cash_Other"].ToString());
						modelDailyCashFlow2.UpdatedOn = Conversions.ToDate(row["Updated_On"].ToString());
						modelDailyCashFlow2.TransactionDate = Conversions.ToDate(row["Transaction_Time"].ToString());
						modelDailyCashFlow2.ShiftName = row["Shift_Name"].ToString();
						modelDailyCashFlow2.SumbittedCash = Conversions.ToDouble(row["Submitted_Cash"].ToString());
						modelDailyCashFlow2.UserName = row["user_name"].ToString();
						modelDailyCashFlow2.PhysicalCashTotal = modelDailyCashFlow2.PhysicalCash5 * 5.0 + modelDailyCashFlow2.PhysicalCash10 * 10.0 + modelDailyCashFlow2.PhysicalCash20 * 20.0 + modelDailyCashFlow2.PhysicalCash50 * 50.0 + modelDailyCashFlow2.PhysicalCash100 * 100.0 + modelDailyCashFlow2.PhysicalCash500 * 500.0 + modelDailyCashFlow2.PhysicalCash1000 * 1000.0 + modelDailyCashFlow2.PhysicalCash5000 * 5000.0 + modelDailyCashFlow2.PhysicalCashOther;
						if (global::Utility.Utility.gblnMultiCurrencyON)
						{
							modelDailyCashFlow2.ExchanageRate = Conversion.Val(row["Exchange_Rate"].ToString());
						}
						modelDailyCashFlow2 = null;
						SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
						try
						{
							sqlConnection.Open();
							sqlTransaction = sqlConnection.BeginTransaction();
							strSql = string.Empty;
							strSql = "INSERT INTO tblPOTransferHistory (SDR_ID,transaction_Date,shop_ID) Values (" + modelDailyCashFlow.SDRID + ",'" + Conversions.ToString(modelDailyCashFlow.TransactionDate) + "'," + Conversions.ToString(modelDailyCashFlow.Shop.ShopID) + ")";
							AddTransferHistory(strSql, sqlTransaction);
							modelDailyCashFlow.SDRID = Conversions.ToString(Conversion.Val(funGetPOSCode((int)Math.Round(Conversion.Val(row["Shop_id"].ToString())), row["POS_Name"].ToString(), ConTo_ConnectionString)));
							if (Conversions.ToBoolean(objDAL.InsertData(modelDailyCashFlow, ConTo_ConnectionString)))
							{
								sqlTransaction.Commit();
							}
							else
							{
								sqlTransaction.Rollback();
							}
						}
						catch (Exception ex)
						{
							ProjectData.SetProjectError(ex);
							Exception ex2 = ex;
							frmProgressBar_Dynamic2.lblStatus.Text = "Error transfering PO (" + Conversions.ToString(Id) + ") " + ex2.Message;
							Application.DoEvents();
							sqlTransaction.Rollback();
							throw ex2;
						}
						finally
						{
							if (sqlConnection.State == ConnectionState.Open)
							{
								sqlConnection.Close();
							}
						}
						if (frmProgressBar_Dynamic2.PB.Maximum > frmProgressBar_Dynamic2.PB.Value)
						{
							frmProgressBar_Dynamic2.PB.Value = frmProgressBar_Dynamic2.PB.Value + 1;
						}
						Application.DoEvents();
					}
					frmProgressBar_Dynamic2.lblStatus.Text = "POS Closing data transfered successfully";
					Application.DoEvents();
					MessageBox.Show("POS Closing Data Transfered", "Candela", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					return true;
				}
				MessageBox.Show("NO POS Closing to Transfer", "Candela", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				return false;
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				throw ex4;
			}
		}
	}

	public bool AddTransferHistory(string strSQL, SqlTransaction myTrans = null)
	{
		SqlConnection sqlConnection = default(SqlConnection);
		SqlTransaction sqlTransaction;
		if (myTrans == null)
		{
			sqlConnection = new SqlConnection(SQLHelper.CON_STR);
			sqlConnection.Open();
			sqlTransaction = sqlConnection.BeginTransaction();
		}
		else
		{
			sqlTransaction = myTrans;
		}
		bool result = default(bool);
		try
		{
			SqlTransaction trans = sqlTransaction;
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(trans, CommandType.Text, strSQL, null, ref RecrodAffected);
			if (myTrans == null)
			{
				sqlTransaction.Commit();
			}
			result = true;
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			if (myTrans == null)
			{
				sqlTransaction.Rollback();
			}
			ProjectData.ClearProjectError();
		}
		finally
		{
			if (myTrans == null && sqlConnection.State == ConnectionState.Open)
			{
				sqlConnection.Close();
			}
		}
		return result;
	}

	public bool IncrementalTransfer(string destination, string source, int shopId)
	{
		SqlConnection sqlConnection = new SqlConnection(destination);
		SqlConnection sqlConnection2 = new SqlConnection(source);
		string empty = string.Empty;
		SqlTransaction sqlTransaction = default(SqlTransaction);
		try
		{
			sqlConnection.Open();
			sqlTransaction = sqlConnection.BeginTransaction();
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(sqlConnection2.DataSource.ToUpper(), sqlConnection.DataSource.ToUpper(), TextCompare: true) == 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(sqlConnection2.Database.ToUpper(), sqlConnection.Database.ToUpper(), TextCompare: true) == 0) ? true : false)
			{
				throw new Exception("Shop server and webstore can not be same.");
			}
			SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(sqlConnection, SqlBulkCopyOptions.FireTriggers, sqlTransaction);
			empty = " Select * from tblDefTouchGroups ";
			DataTable dataTable = new DALReports().GetDataTable(empty);
			Application.DoEvents();
			sqlBulkCopy.DestinationTableName = "tblDefTouchGroups";
			long RecrodAffected;
			if (dataTable.Rows.Count > 0)
			{
				sqlBulkCopy.BulkCopyTimeout = 90000;
				sqlBulkCopy.BatchSize = 1;
				empty = "truncate table tblDefTouchGroups ";
				SqlTransaction trans = sqlTransaction;
				string commandText = empty;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected);
				sqlBulkCopy.WriteToServer(dataTable);
			}
			empty = " Select * from tblDefTouchGroupProduct ";
			dataTable = new DALReports().GetDataTable(empty);
			Application.DoEvents();
			sqlBulkCopy.DestinationTableName = "tblDefTouchGroupProduct";
			if (dataTable.Rows.Count > 0)
			{
				sqlBulkCopy.BulkCopyTimeout = 240000;
				sqlBulkCopy.BatchSize = 1;
				empty = "truncate table tblDefTouchGroupProduct ";
				SqlTransaction trans2 = sqlTransaction;
				string commandText2 = empty;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans2, CommandType.Text, commandText2, null, ref RecrodAffected);
				sqlBulkCopy.WriteToServer(dataTable);
			}
			empty = string.Empty;
			empty = GetSqlStatements(source, shopId);
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(empty, "", TextCompare: true) == 0)
			{
				sqlTransaction.Commit();
				if (sqlConnection.State == ConnectionState.Open)
				{
					sqlConnection.Close();
				}
				return false;
			}
			SqlParameter[] commandParameters = new SqlParameter[1] { SQLHelper.CreateParameter("@shopid", SqlDbType.Int, shopId) };
			SqlTransaction trans3 = sqlTransaction;
			string commandText3 = empty;
			RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(trans3, CommandType.Text, commandText3, null, ref RecrodAffected);
			SQLHelper.ExecuteNonQuery(source, CommandType.StoredProcedure, "sp_updateConfiguration", commandParameters);
			sqlTransaction.Commit();
			if (sqlConnection.State == ConnectionState.Open)
			{
				sqlConnection.Close();
			}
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
			if (sqlConnection.State == ConnectionState.Open)
			{
				sqlConnection.Close();
			}
		}
	}

	public string GetSqlStatements(string conStr, int shopId)
	{
		try
		{
			SqlConnection sqlConnection = new SqlConnection(conStr);
			string empty = string.Empty;
			StringBuilder stringBuilder = new StringBuilder();
			SqlDataReader sqlDataReader = null;
			empty = "SELECT tblDataLog.sql_statement FROM tblDataLog INNER JOIN tblListOfConfigurationTables  ON  tblDataLog.table_name = tblListOfConfigurationTables.TableName  INNER JOIN tblDataLogShopWise  ON tblDataLog.pk_id=tbldatalogshopwise.DataId WHERE tblDataLogShopWise.ShopId=" + Conversions.ToString(shopId) + "  AND tblDataLogShopWise.SentStatus is null ORDER BY tblDataLog.time_stamp";
			sqlDataReader = SQLHelper.ExecuteReader(sqlConnection.ConnectionString, CommandType.Text, empty, null);
			if (sqlDataReader.HasRows)
			{
				while (sqlDataReader.Read())
				{
					stringBuilder.AppendLine(sqlDataReader["sql_statement"].ToString());
					stringBuilder.Append("   ");
				}
			}
			return stringBuilder.ToString();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public DataTable GetTablesList(string condition = "")
	{
		DataTable result = default(DataTable);
		try
		{
			string text = " SELECT tableName, ISNULL(transferred,0) AS Transferred FROM    tblListOfConfigurationTables   Where 1=1";
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(condition, "Pending", TextCompare: true) == 0)
			{
				text += "  And (transferred =0 OR transferred IS NULL)";
			}
			DataTable dataTable = new DALReports().GetDataTable(text);
			result = dataTable;
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public object BulkInsert(string destination, string tableName, string condition = "")
	{
		SqlConnection sqlConnection = new SqlConnection(destination);
		string empty = string.Empty;
		SqlTransaction sqlTransaction = default(SqlTransaction);
		try
		{
			sqlConnection.Open();
			sqlTransaction = sqlConnection.BeginTransaction();
			SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(sqlConnection, SqlBulkCopyOptions.FireTriggers, sqlTransaction);
			empty = " Select * from   " + tableName;
			DataTable dataTable = new DALReports().GetDataTable(empty);
			Application.DoEvents();
			sqlBulkCopy.DestinationTableName = tableName;
			if (dataTable.Rows.Count > 0)
			{
				sqlBulkCopy.BulkCopyTimeout = 90000;
				sqlBulkCopy.BatchSize = 100;
				empty = "truncate table  " + tableName;
				SqlTransaction trans = sqlTransaction;
				string commandText = empty;
				long RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected);
				sqlBulkCopy.WriteToServer(dataTable);
			}
			empty = "  update tblListOfConfigurationTables  set  transferred=1  where tableName= '" + tableName + "' ";
			SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, empty, null);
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
			if (sqlConnection.State == ConnectionState.Open)
			{
				sqlConnection.Close();
			}
		}
	}

	public string GetPosConnectionForNpTill(string PosCode, string ShopServerConnectionString = "")
	{
		try
		{
			SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder();
			string empty = string.Empty;
			empty = ((ShopServerConnectionString.ToString().Trim().Length <= 0) ? SQLHelper.CON_STR : ShopServerConnectionString);
			string selectCommandText = "SELECT     PosCode, ConnectionInfo FROM         tblOfflinePosInfo where POSCode='" + PosCode + "'";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter();
			DataTable dataTable = new DataTable();
			sqlDataAdapter = new SqlDataAdapter(selectCommandText, empty);
			sqlDataAdapter.Fill(dataTable);
			if (dataTable.Rows.Count > 0 && dataTable.Rows[0][1].ToString().Split('|').Length >= 4)
			{
				sqlConnectionStringBuilder.DataSource = dataTable.Rows[0][1].ToString().Split('|')[0].ToString();
				sqlConnectionStringBuilder.UserID = dataTable.Rows[0][1].ToString().Split('|')[1].ToString();
				sqlConnectionStringBuilder.Password = dataTable.Rows[0][1].ToString().Split('|')[2].ToString();
				sqlConnectionStringBuilder.InitialCatalog = dataTable.Rows[0][1].ToString().Split('|')[3].ToString();
				return sqlConnectionStringBuilder.ConnectionString;
			}
			if (ShopServerConnectionString.ToString().Trim().Length > 0)
			{
				return ShopServerConnectionString.ToString();
			}
			return SQLHelper.CON_STR;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void UpdateSession(int OfflineTillSessionID, int NoOfRecords, string status, string source)
	{
		string empty = string.Empty;
		try
		{
			empty = "select count(Salesid)  from tblSalesTransferHistory  where Session_id =  " + Conversions.ToString(OfflineTillSessionID) + " and status ='InProgress'";
			DataTable dataTableWithExternalConnection = new DALReports().GetDataTableWithExternalConnection(empty, new SqlConnection(source));
			if (!Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(dataTableWithExternalConnection.Rows[0][0], 0, TextCompare: true))
			{
				empty = "Update tblOfflineTillSessions SET end_time = '" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "', status='" + status + "',no_of_records = " + Conversions.ToString(NoOfRecords) + "where  session_id = " + Conversions.ToString(OfflineTillSessionID) + "";
				SQLHelper.ExecuteNonQuery(source, CommandType.Text, empty, null);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw new Exception("Error has been occurred on sales transfer, Please use 'Resolve Pending Sessions' button to transfer sales");
		}
	}

	private void AddShopServerInfo(string ConnectionInfo, ref SqlTransaction trans)
	{
		StringBuilder stringBuilder = new StringBuilder();
		SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder(ConnectionInfo);
		int num = 0;
		try
		{
			stringBuilder.Append("SELECT Count(*) FROM SYS.TABLES WHERE NAME = 'tblShopServerInfo'");
			num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, stringBuilder.ToString(), null));
			long RecrodAffected;
			if (num < 1)
			{
				stringBuilder.Remove(0, stringBuilder.Length);
				stringBuilder.AppendLine("IF NOT EXISTS (SELECT * FROM SYS.TABLES WHERE NAME = 'tblShopServerInfo') BEGIN ");
				stringBuilder.AppendLine("CREATE TABLE [dbo].[tblShopServerInfo]( ");
				stringBuilder.AppendLine("\t[SS_InfoID] [numeric](18, 0) IDENTITY(1,1) NOT NULL,");
				stringBuilder.AppendLine(" [SS_DataSource] [nvarchar](100) NULL,");
				stringBuilder.AppendLine(" [SS_InitialCataLog] [nvarchar](100) NULL,");
				stringBuilder.AppendLine(" [Last_Sync_Time] [datetime] NULL ");
				stringBuilder.AppendLine(" ) ON [PRIMARY] END ");
				SqlTransaction trans2 = trans;
				string commandText = stringBuilder.ToString();
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans2, CommandType.Text, commandText, null, ref RecrodAffected);
			}
			stringBuilder.Remove(0, stringBuilder.Length);
			stringBuilder.AppendLine(" DELETE FROM tblShopServerInfo ");
			SqlTransaction trans3 = trans;
			string commandText2 = stringBuilder.ToString();
			RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(trans3, CommandType.Text, commandText2, null, ref RecrodAffected);
			stringBuilder.Remove(0, stringBuilder.Length);
			stringBuilder.AppendLine("INSERT INTO tblShopServerInfo (SS_DataSource,SS_InitialCataLog,Last_Sync_Time) ");
			stringBuilder.AppendLine(" VALUES( '" + sqlConnectionStringBuilder.DataSource + "',");
			stringBuilder.AppendLine(" '" + sqlConnectionStringBuilder.InitialCatalog + "',");
			stringBuilder.AppendLine(" '" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "')");
			SqlTransaction trans4 = trans;
			string commandText3 = stringBuilder.ToString();
			RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(trans4, CommandType.Text, commandText3, null, ref RecrodAffected);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public string GetShopServerInfo(string POS_Code = "")
	{
		string empty = string.Empty;
		try
		{
			empty = "SELECT SS_DataSource+';'+ SS_InitialCataLog FROM tblShopServerInfo";
			return Conversions.ToString(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, empty, null));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw;
		}
	}

	public bool MoreOfflineLicensesAllowed(int ComputerID)
	{
		try
		{
			string commandText = "SELECT isnull(Count(Computer_Name),0)  FROM tblComputerList where isnull(isOfflineTill ,0) = 1 and Computer_ID <> " + Conversions.ToString(ComputerID);
			int num = Conversions.ToInteger(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null));
			int num2 = 0;
			num2 = ((!string.IsNullOrEmpty(global::Utility.Utility.GetSystemConfigurationValue("OfflinePOS_License"))) ? Conversions.ToInteger(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("OfflinePOS_License"), "f")) : 0);
			if (checked(num + 1) > num2)
			{
				return false;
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

	public bool DefaultConnectionMode(string ComputerName)
	{
		try
		{
			string empty = string.Empty;
			empty = "IF NOT EXISTS (SELECT * FROM SYS.COLUMNS WHERE name = 'DefaultConnectionMode' AND object_id = object_id('tblOfflinePosInfo'))  BEGIN  ALTER TABLE tblOfflinePosInfo  ADD DefaultConnectionMode bit default 0  End ";
			SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, empty, null);
			string strSql = "SELECT     isnull(tblOfflinePosInfo.DefaultConnectionMode,0) FROM         tblComputerList INNER JOIN tblOfflinePosInfo ON tblComputerList.POS_code = tblOfflinePosInfo.PosCode and tblComputerList.computer_name='" + ComputerName + "'";
			DataTable dataTable = new DALReports().GetDataTable(strSql);
			if (dataTable.Rows.Count > 0)
			{
				return Conversions.ToBoolean(dataTable.Rows[0][0].ToString());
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

	/// <summary>
	///  CR # 7133
	///  </summary>
	/// <param name="POSCode"></param>
	/// <returns></returns>
	/// <remarks></remarks>
	///  issue 2146 add new parameter to check pending offline sales till specific date, bcoz this function is also called from physical audit screen and audit is usually done for the previous date
	public object CheckPendingSalesBeforeClosings(string POSCode, [Optional][DateTimeConstant(0L)] DateTime AuditDate)
	{
		try
		{
			if (!global::Utility.Utility.gblnIsOfflineTill)
			{
				string text = "";
				text = ((!string.IsNullOrEmpty(POSCode)) ? ("select * from tblofflineposinfo where POSCode ='" + POSCode + "'") : "select * from tblofflineposinfo");
				DataTable dataTable = new DALReports().GetDataTable(text);
				if (dataTable.Rows.Count > 0)
				{
					SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder();
					foreach (DataRow row in dataTable.Rows)
					{
						string[] array = row["ConnectionInfo"].ToString().Split('|');
						sqlConnectionStringBuilder.DataSource = array[0];
						sqlConnectionStringBuilder.UserID = array[1];
						sqlConnectionStringBuilder.Password = array[2];
						sqlConnectionStringBuilder.InitialCatalog = array[3];
						sqlConnectionStringBuilder.ConnectTimeout = 5;
						SqlConnection sqlConnection = new SqlConnection(sqlConnectionStringBuilder.ToString());
						try
						{
							sqlConnection.Open();
							sqlConnection.Close();
							int num = ((DateTime.Compare(AuditDate, DateTime.MinValue) != 0) ? Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlConnectionStringBuilder.ToString(), CommandType.Text, "select count(*) from tblSales where sale_date <= '" + Strings.Format(AuditDate, "yyyy-MM-dd hh:mm:ss tt") + "' and sale_id > (SELECT ISNULL(MAX(SalesID),0) from tblSalesTransferHistory)", null)) : Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlConnectionStringBuilder.ToString(), CommandType.Text, "select count(*) from tblSales where sale_id > (SELECT ISNULL(MAX(SalesID),0) from tblSalesTransferHistory)", null)));
							bool flag = false;
							if (num > 0)
							{
								flag = true;
							}
							else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(SQLHelper.ExecuteScaler(commandText: (DateTime.Compare(AuditDate, DateTime.MinValue) != 0) ? ("Select Count(session_id) from tblSalesTransferHistory where Transferdate <= '" + Strings.Format(AuditDate, "yyyy-MM-dd hh:mm:ss tt") + "' and tblSalesTransferHistory.status = 'InProgress'") : "Select Count(session_id) from tblSalesTransferHistory where tblSalesTransferHistory.status = 'InProgress'", connectionString: sqlConnectionStringBuilder.ToString(), commandType: CommandType.Text, commandParameters: null), 0, TextCompare: true))
							{
								flag = true;
							}
							if (flag)
							{
								if (string.IsNullOrEmpty(POSCode))
								{
									throw new Exception("Physical Audit is not possible at this time because pending sales exist on offline till.  You have to transfer these pending sales to implement Audit.");
								}
								throw new Exception("POS closing is not possible at this time becasue there are pending sales exist on offline till.  You have to transfer these pending sales to close POS.");
							}
						}
						catch (SqlException ex)
						{
							ProjectData.SetProjectError(ex);
							SqlException ex2 = ex;
							MessageBox.Show("Could not connect to offline till which is configured on system:  " + sqlConnection.DataSource + ". Please mannually check for pending sales and transfer them before closing pos, otherwise you will not be able to transfer sales after pos closoing.");
							ProjectData.ClearProjectError();
						}
						catch (Exception ex3)
						{
							ProjectData.SetProjectError(ex3);
							Exception ex4 = ex3;
							throw ex4;
						}
					}
				}
			}
		}
		catch (Exception ex5)
		{
			ProjectData.SetProjectError(ex5);
			Exception ex6 = ex5;
			if (string.IsNullOrEmpty(POSCode))
			{
				throw new Exception(ex6.Message);
			}
			throw new Exception("Source: offlineposconfigdal.CheckPendingSalesBeforeClosings. Exception: " + ex6.Message);
		}
		object result = default(object);
		return result;
	}
}
