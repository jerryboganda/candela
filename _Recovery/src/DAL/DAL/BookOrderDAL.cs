using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace DAL;
public class BookOrderDAL
{
	[DebuggerNonUserCode]
	public BookOrderDAL()
	{
	}

	public bool Add(BookOrder objOrder)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string empty = string.Empty;
			empty = " INSERT INTO tblHomeDeliveryMaster ( CustomerID, PatientID, DoctorID, ShopID, OrderDate, UserID, CustomerCallingNumber, SMSCommunicationNumber, PrescriptionImagePath, PrescriptionExpiry, Status, Comments,CustomerShopID, CustomerAddress, EnteredDate, EnteredBy)  VALUES ( " + Conversions.ToString(objOrder.CustomerID) + ", " + Conversions.ToString(objOrder.PatientID) + ", " + Conversions.ToString(objOrder.DoctorID) + ", " + Conversions.ToString(objOrder.ShopID) + ", getdate() , " + Conversions.ToString(objOrder.UserID) + ", N'" + objOrder.CustomerCallingNumber.Trim().Replace("'", "''") + "',   N'" + objOrder.SMSCommunicationNumber.Trim().Replace("'", "''") + "',  N'" + objOrder.PrescriptionImagePath.Trim().Replace("'", "''") + "', '" + Strings.Format(objOrder.PrescriptionExpiry, "yyyy-MM-dd hh:mm:ss tt") + "', '" + objOrder.Status + "', N'" + objOrder.Comments.Trim().Replace("'", "''") + "', " + Conversions.ToString(objOrder.CustomerShopId) + " , N'" + objOrder.DeliveryAddress.Trim().Replace("'", "''") + "' , getDate(), " + Conversions.ToString(objOrder.EnteredBy) + "  )  Select Ident_Current('tblHomeDeliveryMaster')";
			objOrder.OrderID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null)));
			empty = "INSERT INTO tblHomeDeliveryMaster (OrderID, CustomerID, PatientID, DoctorID, ShopID, OrderDate, UserID, CustomerCallingNumber, SMSCommunicationNumber, PrescriptionImagePath, PrescriptionExpiry, Status, Comments,CustomerShopID, CustomerAddress, EnteredDate, EnteredBy)  VALUES ( " + Conversions.ToString(objOrder.OrderID) + ", " + Conversions.ToString(objOrder.CustomerID) + ", " + Conversions.ToString(objOrder.PatientID) + ", " + Conversions.ToString(objOrder.DoctorID) + ", " + Conversions.ToString(objOrder.ShopID) + ", getdate() , " + Conversions.ToString(objOrder.UserID) + ", N'" + objOrder.CustomerCallingNumber.Trim().Replace("'", "''") + "',   N'" + objOrder.SMSCommunicationNumber.Trim().Replace("'", "''") + "',  N'" + objOrder.PrescriptionImagePath.Trim().Replace("'", "''") + "', '" + Strings.Format(objOrder.PrescriptionExpiry, "yyyy-MM-dd hh:mm:ss tt") + "', '" + objOrder.Status + "', N'" + objOrder.Comments.Trim().Replace("'", "''") + "'," + Conversions.ToString(objOrder.CustomerShopId) + " , N'" + objOrder.DeliveryAddress.Trim().Replace("'", "''") + "' ,  getDate(), " + Conversions.ToString(objOrder.EnteredBy) + "  ) ";
			objOrder.ActivityLog.SQLType = "INSERT";
			objOrder.ActivityLog.TableName = "tblHomeDeliveryMaster";
			objOrder.ActivityLog.SQL = empty;
			objOrder.ActivityLog.ShopID = objOrder.ShopID;
			UtilityDAL.BuildSQLLog(objOrder.ActivityLog, sqlTransaction);
			objOrder.ActivityLog.FormAction = "Save";
			objOrder.ActivityLog.LogRef = Conversions.ToString(objOrder.PatientID);
			objOrder.ActivityLog.RefType = "Order ID";
			UtilityDAL.BuildActivityLog(objOrder.ActivityLog, sqlTransaction);
			if (objOrder.IsRegular)
			{
				empty = " Insert into tblRegularCustomers (OrderID,CustomerID, ShopID, DueDate, IsRegular, IntervalDays, Comments) VALUES  ( " + Conversions.ToString(objOrder.OrderID) + ", " + Conversions.ToString(objOrder.CustomerID) + ", " + Conversions.ToString(objOrder.ShopID) + ", '" + Strings.Format(objOrder.DueDate, "yyyy-MM-dd hh:mm:ss tt") + "', 1, " + Conversions.ToString(objOrder.IntervalDays) + ", '" + objOrder.Comments.Trim().Replace("'", "''") + "')    ";
				SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null);
			}
			AddDetail(objOrder, sqlTransaction);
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

	private bool AddDetail(BookOrder obj, SqlTransaction trans)
	{
		try
		{
			string empty = string.Empty;
			foreach (BookOrderDetail lstOrderDetail in obj.lstOrderDetails)
			{
				empty = " insert into tblHomeDeliveryDetail (OrderID, ShopID, ProductItemID, Qty, Price) values (" + Conversions.ToString(obj.OrderID) + ", " + Conversions.ToString(lstOrderDetail.ShopID) + ", " + Conversions.ToString(lstOrderDetail.ProductItemID) + ", " + Conversions.ToString(lstOrderDetail.Qty) + ", " + Conversions.ToString(lstOrderDetail.Price) + ") Select Ident_Current('tblHomeDeliveryDetail') ";
				lstOrderDetail.DetailID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(trans, CommandType.Text, empty, null)));
				empty = " insert into tblHomeDeliveryDetail (DetailID, OrderID, ShopID, ProductItemID, Qty, Price) values (" + Conversions.ToString(lstOrderDetail.DetailID) + "," + Conversions.ToString(obj.OrderID) + ", " + Conversions.ToString(lstOrderDetail.ShopID) + ", " + Conversions.ToString(lstOrderDetail.ProductItemID) + ", " + Conversions.ToString(lstOrderDetail.Qty) + ", " + Conversions.ToString(lstOrderDetail.Price) + ") ";
				lstOrderDetail.ActivityLog.SQLType = "INSERT";
				lstOrderDetail.ActivityLog.TableName = "tblHomeDeliveryDetail";
				lstOrderDetail.ActivityLog.SQL = empty;
				lstOrderDetail.ActivityLog.ShopID = obj.ShopID;
				UtilityDAL.BuildSQLLog(lstOrderDetail.ActivityLog, trans);
				lstOrderDetail.ActivityLog.FormAction = "Save";
				lstOrderDetail.ActivityLog.LogRef = Conversions.ToString(lstOrderDetail.DetailID);
				lstOrderDetail.ActivityLog.RefType = "Detail ID";
				UtilityDAL.BuildActivityLog(lstOrderDetail.ActivityLog, trans);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		return false;
	}

	public bool UpdateOrder(RptRegularCustomerModel ObjRpt)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" update tblRegularCustomers  set isregular = ", Interaction.IIf(ObjRpt.IsRegular, 1, 0)), ", "), " duedate = '"), Strings.Format(ObjRpt.DueDate, "yyyy-MM-dd hh:mm:ss tt")), "', "), " intervalDays = "), ObjRpt.IntervalDays), ", "), " Comments = '"), ObjRpt.Comments.Trim().Replace("'", "''")), "' "), " where "), " RegularID = "), ObjRpt.RegularID), " "));
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected));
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

	public DataTable GetRegularOrders([Optional][DateTimeConstant(0L)] DateTime FromDate, [Optional][DateTimeConstant(0L)] DateTime ToDate, int CustomerID = 0, int RegularType = 0, string topRecoreds = "", int custShopId = 0)
	{
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder = new StringBuilder();
			stringBuilder.AppendLine(" select " + topRecoreds + " tblhomedeliverymaster.orderid as OrderID, tblhomedeliverymaster.shopid as ShopID,  ");
			stringBuilder.AppendLine(" tblhomedeliverymaster.customerid as CustomerID,  tblMemberInfo.member_name as CustomerName,  ");
			stringBuilder.AppendLine(" tblhomedeliverymaster.CustomerCallingNumber as CallingNo,  ");
			stringBuilder.AppendLine(" tblMemberInfo.phone_Mobile as CustomerNo,  tblHomeDeliveryMaster.patientid as PatientID,  ");
			stringBuilder.AppendLine(" tbldefCustomerPatients.FirstName as PatientName, tblHomeDeliveryMaster.doctorid as DoctorID, ");
			stringBuilder.AppendLine(" tbldefDoctors.FirstName as DoctorName, case when tblRegularCustomers.isregular = 1 then 1 else 0 end as IsRegular, ");
			stringBuilder.AppendLine(" tblRegularCustomers.duedate as DueDate, tblRegularCustomers.RegularID, tblRegularCustomers.intervalDays as IntervalDays,tblhomedeliverymaster.PrescriptionExpiry, tblRegularCustomers.Comments as Comments, ");
			stringBuilder.AppendLine(" '' as [Update], '' as [Load] ");
			stringBuilder.AppendLine(" from tblhomedeliverymaster ");
			stringBuilder.AppendLine(" left join tblregularcustomers on tblregularcustomers.orderid = tblhomedeliverymaster.orderid ");
			stringBuilder.AppendLine(" inner join tblmemberinfo on tblmemberinfo.member_id = tblHomeDeliveryMaster.customerid ");
			stringBuilder.AppendLine(" and tblmemberinfo.shop_id = tblHomeDeliveryMaster.Customershopid ");
			stringBuilder.AppendLine(" left outer join tbldefCustomerPatients on tbldefCustomerPatients.patientid = tblHomeDeliveryMaster.patientid ");
			stringBuilder.AppendLine(" left outer join tbldefDoctors on tbldefDoctors.doctorid = tblHomeDeliveryMaster.doctorid ");
			if ((DateTime.Compare(FromDate, DateTime.MinValue) == 0) & (DateTime.Compare(ToDate, DateTime.MinValue) == 0))
			{
				stringBuilder.AppendLine(" where tblhomedeliverymaster.customerid = " + Conversions.ToString(CustomerID) + " and tblhomedeliverymaster.CustomerShopId = " + Conversions.ToString(custShopId) + " ");
			}
			else
			{
				switch (RegularType)
				{
				case 1:
					stringBuilder.AppendLine(" where tblRegularCustomers.duedate between '" + Strings.Format(FromDate, "yyyy-MM-dd 00:00:00") + "' and '" + Strings.Format(ToDate, "yyyy-MM-dd 23:59:59") + "' ");
					break;
				case 0:
					stringBuilder.AppendLine(" where tblHomeDeliveryMaster.OrderDate between '" + Strings.Format(FromDate, "yyyy-MM-dd 00:00:00") + "' and '" + Strings.Format(ToDate, "yyyy-MM-dd 23:59:59") + "' ");
					break;
				case 2:
					stringBuilder.AppendLine(" where (tblRegularCustomers.duedate between '" + Strings.Format(FromDate, "yyyy-MM-dd 00:00:00") + "' and '" + Strings.Format(ToDate, "yyyy-MM-dd 23:59:59") + "' )");
					stringBuilder.AppendLine(" OR (tblHomeDeliveryMaster.OrderDate between '" + Strings.Format(FromDate, "yyyy-MM-dd 00:00:00") + "' and '" + Strings.Format(ToDate, "yyyy-MM-dd 23:59:59") + "' )");
					break;
				}
			}
			if (RegularType != 2)
			{
				stringBuilder.AppendLine(" and isnull(tblRegularCustomers.isregular,0) = " + Conversions.ToString(RegularType));
			}
			stringBuilder.AppendLine(" order by tblHomeDeliveryMaster.orderID desc ");
			DataTable dataTable = new DALReports().GetDataTable(stringBuilder.ToString());
			dataTable.TableName = "Orders";
			dataTable.Columns.Add(new DataColumn("Pic", typeof(Image)));
			dataTable.Columns.Add(new DataColumn("LoadPic", typeof(Image)));
			string systemConfigurationValue = global::Utility.Utility.GetSystemConfigurationValue("PrescriptionPath");
			int width = 50;
			int height = 50;
			foreach (DataRow row in dataTable.Rows)
			{
				try
				{
					Image image = Image.FromFile(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(systemConfigurationValue + "\\", row["OrderID"]), ".Png")));
					object obj = new Bitmap(width, height);
					Graphics.FromImage((Image)obj).DrawImage(image, 0, 0, width, height);
					row["Pic"] = RuntimeHelpers.GetObjectValue(obj);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					ProjectData.ClearProjectError();
				}
			}
			stringBuilder = new StringBuilder();
			stringBuilder.AppendLine(" select distinct tblHomeDeliveryMaster.orderID as OrderID, tblHomeDeliveryMaster.shopid as ShopID ,  ");
			stringBuilder.AppendLine(" tblHomeDeliveryMaster.customerid as CustomerID, item_name as Product, tblHomeDeliveryDetail.productitemid as ProductItemID, ");
			stringBuilder.AppendLine(" tblHomeDeliveryDetail.qty as Quantity, tblHomeDeliveryDetail.price as Price from tbldefproducts ");
			stringBuilder.AppendLine(" inner join tblproductitem on tblproductitem.product_id = tbldefproducts.product_id ");
			stringBuilder.AppendLine(" inner join tblHomeDeliveryDetail on tblHomeDeliveryDetail.productitemid = tblproductitem.product_item_id ");
			stringBuilder.AppendLine(" inner join tblHomeDeliveryMaster on tblHomeDeliveryMaster.orderid = tblHomeDeliveryDetail.orderid ");
			stringBuilder.AppendLine(" and tblHomeDeliveryMaster.shopid = tblHomeDeliveryDetail.shopid ");
			stringBuilder.AppendLine(" left join tblRegularCustomers on tblRegularCustomers.shopid = tblHomeDeliveryMaster.shopid ");
			stringBuilder.AppendLine(" and tblRegularCustomers.orderid = tblHomeDeliveryMaster.orderid ");
			stringBuilder.AppendLine(" and tblRegularCustomers.customerid = tblHomeDeliveryMaster.customerid ");
			if ((DateTime.Compare(FromDate, DateTime.MinValue) == 0) & (DateTime.Compare(ToDate, DateTime.MinValue) == 0))
			{
				stringBuilder.AppendLine(" where tblHomeDeliveryMaster.customerid = " + Conversions.ToString(CustomerID) + " and tblhomedeliverymaster.CustomerShopId = " + Conversions.ToString(custShopId) + " ");
			}
			else
			{
				switch (RegularType)
				{
				case 1:
					stringBuilder.AppendLine(" where tblRegularCustomers.duedate between '" + Strings.Format(FromDate, "yyyy-MM-dd 00:00:00") + "' and '" + Strings.Format(ToDate, "yyyy-MM-dd 23:59:59") + "' ");
					break;
				case 0:
					stringBuilder.AppendLine(" where tblHomeDeliveryMaster.OrderDate between '" + Strings.Format(FromDate, "yyyy-MM-dd 00:00:00") + "' and '" + Strings.Format(ToDate, "yyyy-MM-dd 23:59:59") + "' ");
					break;
				case 2:
					stringBuilder.AppendLine(" where (tblRegularCustomers.duedate between '" + Strings.Format(FromDate, "yyyy-MM-dd 00:00:00") + "' and '" + Strings.Format(ToDate, "yyyy-MM-dd 23:59:59") + "' )");
					stringBuilder.AppendLine(" OR (tblHomeDeliveryMaster.OrderDate between '" + Strings.Format(FromDate, "yyyy-MM-dd 00:00:00") + "' and '" + Strings.Format(ToDate, "yyyy-MM-dd 23:59:59") + "' )");
					break;
				}
			}
			DataTable dataTable2 = new DALReports().GetDataTable(stringBuilder.ToString());
			dataTable2.TableName = "Order Detail";
			DataSet dataSet = new DataSet();
			dataSet.Tables.Add(dataTable);
			dataSet.Tables.Add(dataTable2);
			DataColumn[] parentColumns = new DataColumn[3]
			{
				dataTable.Columns["OrderID"],
				dataTable.Columns["ShopID"],
				dataTable.Columns["CustomerID"]
			};
			DataColumn[] childColumns = new DataColumn[3]
			{
				dataTable2.Columns["OrderID"],
				dataTable2.Columns["ShopID"],
				dataTable2.Columns["CustomerID"]
			};
			dataSet.Relations.Add("Order Detail", parentColumns, childColumns, createConstraints: false);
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

	public DataTable GetSearchedOrders(DateTime FromDate, DateTime ToDate, int IsAllUsers, int OrderNo, int customerId)
	{
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder = new StringBuilder();
			stringBuilder.AppendLine(" select  tblhomedeliverymaster.orderid as [Order No.], tblhomedeliverymaster.shopid as ShopID, tblhomedeliverymaster.OrderDate as OrderDate, tblDefShops.shop_name as ShopName, ");
			stringBuilder.AppendLine(" tblhomedeliverymaster.customerid as CustomerID,  tblMemberInfo.member_name as CustomerName,  ");
			stringBuilder.AppendLine(" tblhomedeliverymaster.CustomerCallingNumber as CallingNo, tblhomedeliverymaster.CustomerAddress as [Address], ");
			stringBuilder.AppendLine(" tblMemberInfo.phone_Mobile as CustomerNo,  tblHomeDeliveryMaster.patientid as PatientID,  ");
			stringBuilder.AppendLine(" tbldefCustomerPatients.FirstName as PatientName, tblHomeDeliveryMaster.doctorid as DoctorID, ");
			stringBuilder.AppendLine(" tbldefDoctors.FirstName as DoctorName, case when tblRegularCustomers.isregular = 1 then 1 else 0 end as IsRegular, ");
			stringBuilder.AppendLine(" tblHomeDeliveryMaster.Status as Status, tblHomeDeliveryMaster.ActualOrderValue as Amount, tblHomeDeliveryMaster.ReturnValue as ReturnValue,");
			stringBuilder.AppendLine(" (tblHomeDeliveryMaster.ActualOrderValue + tblHomeDeliveryMaster.ReturnValue) as [Net Amount],");
			stringBuilder.AppendLine(" tblHomeDeliveryMaster.SaleID as SaleInvoiceNo, tblHomeDeliveryMaster.ReturnSaleID as ReturnInvoiceNo,");
			stringBuilder.AppendLine(" tblRegularCustomers.duedate as DueDate, tblRegularCustomers.intervalDays as IntervalDays, tblhomedeliverymaster.Comments as Comments, ");
			stringBuilder.AppendLine(" CONCAT(tbldefDeliveryMan.FirstName, ' ', tbldefDeliveryMan.LastName) AS [Deliveryman Name], tbldefDeliveryMan.Mobile1 AS [Deliveryman Phone #]");
			stringBuilder.AppendLine(" from tblhomedeliverymaster ");
			stringBuilder.AppendLine(" left join tblregularcustomers on tblregularcustomers.orderid = tblhomedeliverymaster.orderid ");
			stringBuilder.AppendLine(" inner join tblmemberinfo on tblmemberinfo.member_id = tblHomeDeliveryMaster.customerid ");
			stringBuilder.AppendLine(" and tblmemberinfo.shop_id = tblHomeDeliveryMaster.Customershopid ");
			stringBuilder.AppendLine(" left outer join tbldefCustomerPatients on tbldefCustomerPatients.patientid = tblHomeDeliveryMaster.patientid ");
			stringBuilder.AppendLine(" left outer join tbldefDoctors on tbldefDoctors.doctorid = tblHomeDeliveryMaster.doctorid ");
			stringBuilder.AppendLine(" left outer join tbldefshops on tbldefshops.shop_id = tblHomeDeliveryMaster.shopid ");
			stringBuilder.AppendLine(" LEFT OUTER JOIN tbldefDeliveryMan ON tbldefDeliveryMan.DeliveryMANID = tblHomeDeliveryMaster.DeliveryMANID ");
			stringBuilder.AppendLine(" where tblhomedeliverymaster.OrderDate between '" + Strings.Format(FromDate, "yyyy-MM-dd 00:00:00") + "' and '" + Strings.Format(ToDate, "yyyy-MM-dd 23:59:59") + "' ");
			if (OrderNo > 0)
			{
				stringBuilder.AppendLine(" and tblhomedeliverymaster.orderid = " + Conversions.ToString(OrderNo));
			}
			if (IsAllUsers != 1)
			{
				stringBuilder.AppendLine(" and tblhomedeliverymaster.EnteredBy = " + Conversions.ToString(IsAllUsers));
			}
			if (customerId > 0)
			{
				stringBuilder.AppendLine(" and tblhomedeliverymaster.CustomerId = " + Conversions.ToString(customerId));
			}
			stringBuilder.AppendLine(" order by tblHomeDeliveryMaster.orderID desc ");
			DataTable dataTable = new DALReports().GetDataTable(stringBuilder.ToString());
			dataTable.TableName = "Orders";
			stringBuilder = new StringBuilder();
			stringBuilder.AppendLine(" select distinct tblHomeDeliveryMaster.orderID as [Order No.], tblHomeDeliveryMaster.shopid as ShopID ,  ");
			stringBuilder.AppendLine(" tblHomeDeliveryMaster.customerid as CustomerID, item_name as Product, tblHomeDeliveryDetail.productitemid as ProductItemID, ");
			stringBuilder.AppendLine(" tblHomeDeliveryDetail.qty as Quantity, tblHomeDeliveryDetail.price as Price, tblHomeDeliveryDetail.qty * tblHomeDeliveryDetail.price as [Net Amount],isnull(tblHomeDeliveryDetail.ReturnQty,0) as [Return Qty],  isnull(tblHomeDeliveryDetail.ReturnAmount,0) as [ReturnAmount]  from tbldefproducts ");
			stringBuilder.AppendLine(" inner join tblproductitem on tblproductitem.product_id = tbldefproducts.product_id ");
			stringBuilder.AppendLine(" inner join tblHomeDeliveryDetail on tblHomeDeliveryDetail.productitemid = tblproductitem.product_item_id ");
			stringBuilder.AppendLine(" inner join tblHomeDeliveryMaster on tblHomeDeliveryMaster.orderid = tblHomeDeliveryDetail.orderid ");
			stringBuilder.AppendLine(" and tblHomeDeliveryMaster.shopid = tblHomeDeliveryDetail.shopid ");
			stringBuilder.AppendLine(" left join tblRegularCustomers on tblRegularCustomers.shopid = tblHomeDeliveryMaster.shopid ");
			stringBuilder.AppendLine(" and tblRegularCustomers.orderid = tblHomeDeliveryMaster.orderid ");
			stringBuilder.AppendLine(" and tblRegularCustomers.customerid = tblHomeDeliveryMaster.customerid ");
			stringBuilder.AppendLine(" where tblhomedeliverymaster.OrderDate between '" + Strings.Format(FromDate, "yyyy-MM-dd 00:00:00") + "' and '" + Strings.Format(ToDate, "yyyy-MM-dd 23:59:59") + "' ");
			if (customerId > 0)
			{
				stringBuilder.AppendLine(" and tblhomedeliverymaster.CustomerId = " + Conversions.ToString(customerId));
			}
			DataTable dataTable2 = new DALReports().GetDataTable(stringBuilder.ToString());
			dataTable2.TableName = "Order Detail";
			DataSet dataSet = new DataSet();
			dataSet.Tables.Add(dataTable);
			dataSet.Tables.Add(dataTable2);
			DataColumn[] parentColumns = new DataColumn[3]
			{
				dataTable.Columns["Order No."],
				dataTable.Columns["ShopID"],
				dataTable.Columns["CustomerID"]
			};
			DataColumn[] childColumns = new DataColumn[3]
			{
				dataTable2.Columns["Order No."],
				dataTable2.Columns["ShopID"],
				dataTable2.Columns["CustomerID"]
			};
			dataSet.Relations.Add("Order Detail", parentColumns, childColumns, createConstraints: false);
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

	public bool Deleted(Patient objPatient)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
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
	public DataTable GetCustomer(string CustomerNo)
	{
		try
		{
			string selectCommandText = " select member_id as [ID], member_name as [Name], cust_address as [Address],  tbldefshops.shop_name as [Shop], tblmemberinfo.shop_id as [ShopID], isnull(tblmemberinfo.DefaultBranch,0) as [DefaultBranch], isnull(C.field_Name,'') as City,   RIGHT('000' + tbldefshops.ShopMembershipCode, 3) + '-' + RIGHT('000000' + CONVERT(varchar(6), tblmemberinfo.member_no), 6) + '-' + RIGHT('0' + CONVERT(varchar(2), tblmemberinfo.card_duplicate_no), 2) AS [Customer Code]  from tblmemberinfo  inner join tbldefshops on tbldefshops.shop_id = tblmemberinfo.shop_id  left outer join tblDefCities C on C.city_Id = tblMemberInfo.City_Id   where phone_mobile = '" + CustomerNo + "' or phone_off = '" + CustomerNo + "' or phone_res = '" + CustomerNo + "' ";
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

	public DataTable GetCustomer(int Customerid, int ShopID, int OrderID)
	{
		try
		{
			string selectCommandText = " select member_id as [ID], member_name as [Name], cust_address as [Address],  tbldefcities.field_name as [City], tbldefshops.shop_name as [Shop], tblmemberinfo.shop_id as [ShopID]  from tblmemberinfo  inner join tbldefcities on tbldefcities.city_id = tblmemberinfo.city_id  inner join tbldefshops on tbldefshops.shop_id = tblmemberinfo.shop_id  where member_id = " + Conversions.ToString(Customerid) + " and tblmemberinfo.shop_id = " + Conversions.ToString(ShopID) + " ";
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

	public DataTable GetData()
	{
		try
		{
			string text = "select shop_name,isnull(phone2,'') As phone2,shop_id from tbldefshops where closing_date is null";
			return new DALReports().GetDataTable(text.ToString());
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

	public bool UpdatePhoneNumder(DataTable dt)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		ActivityLog activityLog = new ActivityLog();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string empty = string.Empty;
			foreach (DataRow row in dt.Rows)
			{
				empty = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(row["phone2"])), "", RuntimeHelpers.GetObjectValue(row["phone2"])));
				string text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat("update tbldefshops set phone2='" + empty.Trim().Replace("'", "''"), "' where shop_id="), row["shop_id"]), " "));
				long RecrodAffected = 0L;
				Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected));
				activityLog.SQLType = "UPDATE";
				activityLog.TableName = "tbldefshops";
				activityLog.SQL = text;
				activityLog.ShopID = 0;
				UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
				activityLog.FormAction = "Update";
				activityLog.LogRef = Conversions.ToString(row["shop_id"]);
				activityLog.RefType = "shop_id";
				UtilityDAL.BuildActivityLog(activityLog, sqlTransaction);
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
			sqlConnection.Close();
		}
	}

	public DataTable GetCustomerPatients(int CustomerID, int shopId)
	{
		try
		{
			string selectCommandText = " select patientid, firstname from tbldefCustomerPatients where customerid = " + Conversions.ToString(CustomerID) + " and CustomerShopId = " + Conversions.ToString(shopId) + "";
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

	public DataTable GetDoctors()
	{
		try
		{
			string selectCommandText = " select doctorid as ID, firstname as Name from tbldefdoctors ";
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

	public DataTable GetProductShopQty(string ProductItemId, int ShopId)
	{
		try
		{
			string strSql = "select Quantity, Shop_Id, Product_Item_Id from tblShopProductInventory where Product_Item_Id in  (" + ProductItemId + ") and shop_id = " + Conversions.ToString(ShopId) + " ";
			return new DALReports().GetDataTable(strSql);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public DataTable GetOrderDetails(int orderId)
	{
		try
		{
			string strSql = " select DM.OrderId, DM.ShopId, DM.PatientId, DM.DoctorId, DM.SMSCommunicationNumber, DM.PrescriptionImagePath,DM.PrescriptionExpiry,  isnull(RC.Isregular,0) as [Isregular], isnull(RC.IntervalDays,0) as [IntervalDays] , RC.DueDate, DM.Comments, DD.ProductItemId as [Product Item ID],P.Product_Code [Product Code], P.Item_name [Product Name],isnull(SPI.Quantity,0) as [Stock], DD.Qty, DD.Price, DD.Qty * DD.Price as Total,  '' as [Delete]    from tblHomeDeliveryMaster DM Inner join tblHomeDeliveryDetail DD on DM.ShopId = DD.ShopId and DM.OrderId = DD.Orderid  left outer join tblRegularCustomers RC on RC.orderId = DM.OrderId and RC.ShopId = DM.ShopId  inner join tblProductItem PI on PI.Product_Item_Id = DD.PRoductItemId  inner join tblDefProducts P on P.Product_Id = PI.Product_Id  left outer join tblShopProductInventory SPI on DD.ProductItemId = SPI.Product_Item_id and DD.ShopId = SPI.Shop_id  where DM.OrderId = " + Conversions.ToString(orderId) + " ";
			return new DALReports().GetDataTable(strSql);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public DataTable GetDeliveryMan()
	{
		try
		{
			string selectCommandText = " select DeliveryManId, FirstName+' '+LastName as Name from tblDefDeliveryMan ";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable();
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

	public DataTable GetDeliveryManForShop(int ShopId)
	{
		try
		{
			string selectCommandText = " Select DeliveryManId, FirstName+' '+LastName as Name from tblDefDeliveryMan where shopid = " + Conversions.ToString(ShopId) + " or shopid = 0 or shopid is Null ";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable();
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

	public object GetInProcessOrderForSale(int ShopId, string status, string condition = "")
	{
		try
		{
			string selectCommandText = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(condition, "NewOrderButton", TextCompare: true) != 0) ? (" select HM.OrderId as [Order No.], C.member_id as [CustomerId], C.Member_Name as Customer, isnull(HM.ActualOrderValue,0) as [Order value] , HM.SMSCommunicationNumber as [SMS Communication Number], DM.FirstName+' '+DM.LastName as Name, HM.comments as  [Comments], 'Return' as [Return],  RIGHT('000' + D.ShopMembershipCode, 3) + '-' + RIGHT('000000' + CONVERT(varchar(6), C.member_no), 6) + '-' + RIGHT('0' + CONVERT(varchar(2), C.card_duplicate_no), 2)  AS [Customer Code],  'Cancel' as [Cancel], 'Delivered' as [Delivered]  from tblHomeDeliveryMaster HM  Inner join tblMemberInfo C ON C.Member_id = HM.CustomerId and HM.CustomerShopId = C.Shop_id  Inner join tblDefShops D  on D.Shop_id = C.Shop_id   left outer join tblDefDeliveryMan DM on DM.DeliveryManId = HM.DeliveryManId   where HM.Status = '" + status + "' and HM.ShopId = " + Conversions.ToString(ShopId) + " " + condition + "  order by HM.OrderId desc ") : (" select HM.sale_Id as [Order No.], C.member_id as [CustomerId], C.Member_Name as Customer, isnull(HM.NT_amount,0) as [Order value] , C.phone_mobile as [SMS Communication Number], HM.adjustment_comments as  [Comments], 'Return' as [Return],  RIGHT('000' + D.ShopMembershipCode, 3) + '-' + RIGHT('000000' + CONVERT(varchar(6), C.member_no), 6) + '-' + RIGHT('0' + CONVERT(varchar(2), C.card_duplicate_no), 2)  AS [Customer Code],  'Cancel' as [Cancel], 'Delivered' as [Delivered]  from tblsales_order HM  Inner join tblMemberInfo C ON C.Member_id = HM.Member_id and HM.Shop_Id = C.Shop_id  Inner join tblDefShops D  on D.Shop_id = C.Shop_id   where HM.ShopId_Order = " + Conversions.ToString(ShopId) + " and orderstatus is NULL order by HM.sale_Id desc "));
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable();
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

	public DataTable GetOrderProductsForSale(int OrderId, string condition = "")
	{
		try
		{
			string selectCommandText = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(condition, "NewOrderButton", TextCompare: true) != 0) ? (" select HD.OrderId,HD.ProductItemId, case when (tblDefLineItems.IsAssortmentEnabled = 1) then P.Product_code + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code else  P.Product_Code End as [ProductCode], HD.Qty, isnull(RFIDProduct,0) as RFIDProduct  from tblHomeDeliveryDetail HD  Inner join tblProductItem PI on PI.Product_Item_Id = HD.ProductItemId  Inner join tblDefProducts P on P.Product_Id = PI.Product_id  INNER JOIN tblDefSizes ON PI.Size_ID = tblDefSizes.size_id INNER JOIN tblDefCombinitions ON PI.Combinition_id = tblDefCombinitions.combinition_id  INNER JOIN tblDefLineItems ON P.line_item_id = tblDefLineItems.line_item_id  Where HD.OrderId = " + Conversions.ToString(OrderId) + " ") : (" SELECT * FROM ( SELECT tblSales_Order.Sale_Id AS [Invoice #]  ,tblSales_order.shop_id  ,tblMemberInfo.member_id AS [Customer ID]  ,RIGHT('000' + tblDefShops.ShopMembershipCode, 3) + '-' + RIGHT('000000' + CONVERT(VARCHAR(6), tblMemberInfo.member_no), 6) + '-' + RIGHT('0' + CONVERT(VARCHAR(2) , tblMemberInfo.card_duplicate_no), 2) + tblMemberInfo.Member_Security_Code AS [Customer Code] ,ISNULL(tblMemberInfo.member_name, tblSales_order.cust_name) AS [Customer Name]   ,tblDefShopEmployees.shop_employee_id AS [Sale Person ID] ,tblDefShopEmployees.field_Code AS [Sale Person Code] ,tblDefShopEmployees.field_name AS [Sale Person Name] ,tblSales_order.sale_date AS [Sale Date] ,tblSales_order.invoice_no AS [Invoice No]  ,CONVERT(NUMERIC(20, 2), ROUND(tblSales_order.GT_amount, 2)) AS [Gross Total]  ,CONVERT(NUMERIC(20, 2), ROUND(tblSales_order.Mark_Discount, 2)) AS [Marketing Discount Total] ,CONVERT(NUMERIC(20, 2), ROUND(tblSales_order.adjustment_amount, 2)) AS [Adjustment Total] ,CONVERT(NUMERIC(20, 2), ROUND(tblSales_order.NT_amount, 2)) AS [Net Total] ,tblSales_order.adjustment_comments AS Comments ,CONVERT(NUMERIC(20, 2), ROUND(tblSales_order.cust_cash, 2)) AS [Customer Cash] ,CONVERT(NUMERIC(20, 2), ROUND(tblSales_order.cust_bal, 2)) AS [Customer Balance] ,CONVERT(NUMERIC(20, 2), ROUND(tblSales_order.isCreditSale, 2)) AS [Is Credit Sale] ,tblSales_order.isMixSale AS [Is Mix Sale],CONVERT(NUMERIC(20, 2), ROUND(tblSales_order.Cash_amt, 2)) AS [Cash Amount]  ,CONVERT(NUMERIC(20, 2), ROUND(tblSales_order.Card_amt, 2)) AS [Card Amount] ,CONVERT(NUMERIC(20, 2), ROUND(tblSales_order.vat, 2)) AS VAT ,tblSales_order.credit_card_id AS [Credit Card ID] ,CONVERT(NUMERIC(20, 2), ROUND(SUM(tblSaleslineitems_order.CustomerDiscount), 2)) AS [Customer Discount] ,CONVERT(NUMERIC(20, 2), ROUND(SUM(tblSaleslineitems_order.MarketingDiscount), 2)) AS [Marketing Discount] ,CONVERT(NUMERIC(20, 2), ROUND(SUM(tblSaleslineitems_order.Adjustment), 2)) AS Adjustment ,tblMemberInfo.Shop_ID AS [Customer Shop ID] ,tblSales_order.invoice_Type AS [Invoice Type] ,CONVERT(NUMERIC(20, 1), ROUND(SUM(tblSaleslineitems_order.qty), 1)) AS Qty\t,external_ref_id AS [External RefID] ,isnull(tblSales_order.EmployeeRegNo, '') AS EmployeeRegNo ,isnull(tblSales_order.EmployeeName, '') AS EmployeeName ,isnull(tblSales_order.DepartmentName, '') AS DepartmentName,isnull(tblSales_order.DepartmentId, 0) AS DepartmentId ,IsMultiplePayments\t,CreditAmount ,isnull(offlineTillSaleId, 0) AS OfflineTillSaleId ,isnull(tblSales_order.SaleReturningNo, 0) AS SaleReturningNo,tblSales_order.DMNO,tblSales_order.DNO ,isnull(tblSales_order.sale_ref_no, '') AS sale_ref_no\t,isnull(tblSales_order.CouponNo, '') AS CouponNo ,isnull(tblSales_order.transactionid, 0) AS [TransactionId]\t,isnull(tblSales_order.Gift_Card_Amt, 0) AS Gift_Card_amt ,tblSales_order.Additional_Comments,tblSales_order.MobileNumber,tblSales_order.Email,isnull(IsVoided, 0) AS IsVoided,isnull(IsWebSale, 0) AS IsWebSale ,tblSales_order.OfflineTillSaleId AS [Offline Receipt #],tblSales_order.pos_code AS [POS Code],tblSales_order.TourID,tblSales_order.TouristID ,tblSales_order.Nationality\t,tblSales_order.City,tblSales_order.AdjustmentReasonId\t,ESD_INV_Code,ESD_INV_No ,isnull(OrderTypeID, 0) AS OrderTypeID\t,isnull(BuyingPurposeID, 0) AS BuyingPurposeID\t,isnull(CityName, '') AS CityName ,isnull(AdvanceOrder_Id, 0) AS AdvanceOrder_Id\t,isnull(LPONumber, '') AS LPONumber\t,isnull(NTNNumber, '') AS NTNNumber ,isnull(PrivilegedPerson, 0) AS PrivilegedPerson,isnull(RegisterName, '') RegisterName,isnull(TaxAccountName, '') TaxAccountName ,isnull(TableDesc, '') TableDesc,isnull(Currency_id, 0) Currency_id,ISNULL(Currency_denomination, 0) Currency_denomination FROM tblSales_order LEFT JOIN tblDefShops INNER JOIN tblDefMemberTypes INNER JOIN tblMemberInfo ON tblDefMemberTypes.member_type_id = tblMemberInfo.member_type_id ON tblDefShops.shop_id = tblMemberInfo.shop_id ON tblSales_order.member_id = tblMemberInfo.member_id AND tblSales_order.memberShopID = tblMemberInfo.shop_id LEFT JOIN tblDefShopEmployees ON tblSales_order.employee_id = tblDefShopEmployees.shop_employee_id LEFT JOIN ( SELECT sale_id\t,shop_id ,mem_discount_amount * qty AS CustomerDiscount\t,qty ,product_adj_Discount AS Adjustment\t,product_mkt_Discount * qty AS MarketingDiscount,pro_vat * qty AS VAT FROM tblSalesLineItems_order AS tblSalesLineItems_1\tWHERE (shop_id = '" + Conversions.ToString(global::Utility.Utility.gobjUserShopID) + "') ) AS tblSalesLineItems_order ON tblSales_Order.sale_id = tblSaleslineitems_order.sale_id AND tblSales_order.shop_id = tblSaleslineitems_order.shop_id LEFT JOIN tblDefCreditCards ON tblSales_order.credit_card_id = tblDefCreditCards.credit_card_id WHERE (tblSales_order.ShopId_Order = '" + Conversions.ToString(global::Utility.Utility.gobjUserShopID) + "' and tblSales_order.sale_id = '" + Conversions.ToString(OrderId) + "') GROUP BY tblSales_Order.Sale_Id\t,tblSales_order.shop_id\t,tblMemberInfo.member_id,tblMemberInfo.member_no ,ISNULL(tblMemberInfo.member_name, tblSales_order.cust_name),tblDefShopEmployees.shop_employee_id ,tblDefShopEmployees.field_Code,tblDefShopEmployees.field_name,tblSales_order.sale_date,tblSales_order.invoice_no ,tblSales_order.GT_amount,tblSales_order.Mark_Discount,tblSales_order.adjustment_amount,tblSales_order.NT_amount ,tblSales_order.adjustment_comments,tblSales_order.cust_cash,tblSales_order.cust_bal,tblSales_order.isCreditSale ,tblSales_order.isMixSale,tblSales_order.Cash_amt,tblSales_order.Card_amt,tblSales_order.vat,tblSales_order.credit_card_id ,RIGHT('000' + tblDefShops.ShopMembershipCode, 3) + '-' + RIGHT('000000' + CONVERT(VARCHAR(6), tblMemberInfo.member_no), 6) + '-' + RIGHT('0' + CONVERT(VARCHAR(2), tblMemberInfo.card_duplicate_no), 2) + tblMemberInfo.Member_Security_Code ,tblMemberInfo.shop_id,tblSales_order.invoice_Type,external_ref_id,tblSales_order.AdjustmentReasonId ,isnull(tblSales_order.EmployeeRegNo, '') ,isnull(tblSales_order.EmployeeName, '') ,isnull(tblSales_order.DepartmentName, '')\t,isnull(tblSales_order.DepartmentId, 0) ,IsMultiplePayments\t,CreditAmount\t,isnull(offlineTillSaleId, 0),isnull(tblSales_order.SaleReturningNo, 0) ,tblSales_order.DMNO,tblSales_order.DNO\t,tblSales_order.sale_ref_no\t,tblSales_order.CouponNo\t ,tblSales_order.transactionid,tblSales_order.Gift_Card_Amt,tblSales_order.Additional_Comments ,tblSales_order.MobileNumber,tblSales_order.Email,tblSales_order.IsVoided ,tblSales_order.IsWebSale\t,tblSales_order.OfflineTillSaleId\t,tblSales_order.pos_code ,tblSales_order.TourID\t,tblSales_order.TouristID\t,tblSales_order.Nationality ,tblSales_order.City,ESD_INV_Code\t,ESD_INV_No\t,isnull(OrderTypeID, 0),isnull(BuyingPurposeID, 0) ,isnull(CityName, ''),isnull(AdvanceOrder_Id, 0),isnull(LPONumber, ''),isnull(NTNNumber, ''),isnull(PrivilegedPerson, 0) ,isnull(RegisterName, ''),isnull(TaxAccountName, ''),isnull(TableDesc, ''),ISNULL(Currency_id, 0) ,ISNULL(Currency_denomination, 0) ) AS tblSalesMaster ORDER BY [Invoice #] DESC"));
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable();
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

	public DataTable GetOrderReturnDetails(int invoiceNo, int shopId, int orderId)
	{
		try
		{
			string selectCommandText = " select s.Sale_id, Sum((sl.qty *  (CASE WHEN isnull(sl.Taged_Price, 0)  = 0  THEN sl.Unit_price else sl.Taged_Price end) ) - (sl.qty * sl.product_discount_amount)) OVER() as [ReturnAmount], sl.product_Item_id [productItemId],sl.Qty, (sl.qty *  (CASE WHEN isnull(sl.Taged_Price, 0)  = 0  THEN sl.Unit_price else sl.Taged_Price end) ) - (sl.qty * sl.product_discount_amount)  as [ItemReturnAmont] from tblsales s Inner join tblSalesLineItems sl on s.shop_id=  sl.Shop_id and s.sale_id = sl.sale_id  where s.sale_id  = " + Conversions.ToString(invoiceNo) + " and s.shop_id = " + Conversions.ToString(shopId) + " and sl.Qty < 0  and sl.Product_Item_Id in (select ProductItemId from tblHomeDeliveryDetail where Orderid = " + Conversions.ToString(orderId) + " and ShopId = " + Conversions.ToString(shopId) + ")   Group by s.Sale_id, sl.product_Item_id, sl.qty, sl.Unit_price, sl.Taged_Price, sl.product_discount_amount ";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable();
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

	public DataTable GetOrderSaleDetails(int OrderId)
	{
		try
		{
			string selectCommandText = " select DM.SaleId, sl.product_Item_id [productItemId], s.invoice_no, s.NT_Amount [ActualOrderValue]  from tblHomeDeliveryMaster DM Inner join tblSalesLineItems SL on  SL.sale_id = DM.saleId   and SL.Shop_id = DM.ShopId inner join tblSales S on S.sale_id = SL.sale_Id and S.Shop_id = SL.Shop_Id where OrderId=  " + Conversions.ToString(OrderId) + " ";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable();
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

	public bool UpdateReturnOfOrder(RptRegularCustomerModel ObjRpt)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = " update tblhomeDeliveryMaster  set ReturnValue = " + Conversions.ToString(ObjRpt.ReturnValue) + ",  ReturnSaleId = " + Conversions.ToString(ObjRpt.ReturnSaleId) + ",  DeliveryDate = '" + Strings.Format(ObjRpt.DeliveryDate, "yyyy-MM-dd hh:mm:ss tt") + "',  status = 'Returned'  where  orderID = " + Conversions.ToString(ObjRpt.OrderID) + "  ";
			string commandText = text;
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected));
			ObjRpt.ActivityLog.SQLType = "UPDATE";
			ObjRpt.ActivityLog.TableName = "tblhomeDeliveryMaster";
			ObjRpt.ActivityLog.SQL = text;
			ObjRpt.ActivityLog.ShopID = ObjRpt.ShopID;
			UtilityDAL.BuildSQLLog(ObjRpt.ActivityLog, sqlTransaction);
			ObjRpt.ActivityLog.FormAction = "Update";
			ObjRpt.ActivityLog.LogRef = Conversions.ToString(ObjRpt.OrderID);
			ObjRpt.ActivityLog.RefType = "Order ID";
			UtilityDAL.BuildActivityLog(ObjRpt.ActivityLog, sqlTransaction);
			foreach (BookOrderDetail lstOrderDetail in ObjRpt.lstOrderDetails)
			{
				text = " update tblHomeDeliveryDetail  set ReturnQty = " + Conversions.ToString(lstOrderDetail.Qty) + ",  ReturnAmount = " + Conversions.ToString(lstOrderDetail.ReturnAmount) + "  where  orderID = " + Conversions.ToString(ObjRpt.OrderID) + " and shopId = " + Conversions.ToString(ObjRpt.ShopID) + " and ProductItemID = " + Conversions.ToString(lstOrderDetail.ProductItemID) + "  ";
				string commandText2 = text;
				RecrodAffected = 0L;
				Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected));
				ObjRpt.ActivityLog.SQLType = "UPDATE";
				ObjRpt.ActivityLog.TableName = "tblHomeDeliveryDetail";
				ObjRpt.ActivityLog.SQL = text;
				ObjRpt.ActivityLog.ShopID = ObjRpt.ShopID;
				UtilityDAL.BuildSQLLog(ObjRpt.ActivityLog, sqlTransaction);
				ObjRpt.ActivityLog.FormAction = "Update";
				ObjRpt.ActivityLog.LogRef = Conversions.ToString(ObjRpt.OrderID);
				ObjRpt.ActivityLog.RefType = "Order ID";
				UtilityDAL.BuildActivityLog(ObjRpt.ActivityLog, sqlTransaction);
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

	public string GetDeliveryManMobileNo(int deliveryManId)
	{
		string result = string.Empty;
		try
		{
			string commandText = " select case when isnull(Mobile1,'') = '' then Mobile2 else Mobile1 end as MobileNo from tbldefDeliveryman where DeliveryManId = " + Conversions.ToString(deliveryManId) + " ";
			object objectValue = RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null));
			if (objectValue != null)
			{
				result = Convert.ToString(RuntimeHelpers.GetObjectValue(objectValue));
			}
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public string GetShopMobileNo(int shopId)
	{
		string result = string.Empty;
		try
		{
			string commandText = " select phone2 from tblDefShops where shop_id = " + Conversions.ToString(shopId) + " ";
			object objectValue = RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null));
			if (objectValue != null)
			{
				result = Convert.ToString(RuntimeHelpers.GetObjectValue(objectValue));
			}
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public DataTable GetCustomerNumbers(int CustomerID, int shopId)
	{
		try
		{
			string selectCommandText = " select phone_mobile as Number from tblmemberinfo where member_id = " + Conversions.ToString(CustomerID) + " and shop_id = " + Conversions.ToString(shopId) + "  union  select phone_off as Number from tblmemberinfo where member_id = " + Conversions.ToString(CustomerID) + " and shop_id = " + Conversions.ToString(shopId) + "  union  select phone_res as Number from tblmemberinfo where member_id = " + Conversions.ToString(CustomerID) + " and shop_id = " + Conversions.ToString(shopId) + " ";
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

	public bool updateOrderStatus(RptRegularCustomerModel ObjRpt)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = " update tblhomeDeliveryMaster set  status = '" + ObjRpt.Status + "',  DeliveryDate = '" + Strings.Format(ObjRpt.DeliveryDate, "yyyy-MM-dd hh:mm:ss tt") + "',  CancelReason = '" + ObjRpt.CancelReason.Trim().Replace("'", "''") + "'  where  orderID = " + Conversions.ToString(ObjRpt.OrderID) + "  ";
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text, null, ref RecrodAffected));
			ObjRpt.ActivityLog.SQLType = "UPDATE";
			ObjRpt.ActivityLog.TableName = "tblhomeDeliveryMaster";
			ObjRpt.ActivityLog.SQL = text;
			ObjRpt.ActivityLog.ShopID = ObjRpt.ShopID;
			UtilityDAL.BuildSQLLog(ObjRpt.ActivityLog, sqlTransaction);
			ObjRpt.ActivityLog.FormAction = "Update";
			ObjRpt.ActivityLog.LogRef = Conversions.ToString(ObjRpt.OrderID);
			ObjRpt.ActivityLog.RefType = "Order ID";
			UtilityDAL.BuildActivityLog(ObjRpt.ActivityLog, sqlTransaction);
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

	public bool UpdateOrderDueDate(int OrderID, DateTime DueDate)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string empty = string.Empty;
			empty = " Update tblRegularCustomers set DueDate='" + Strings.Format(DueDate, "yyyy-MM-dd hh:mm:ss tt") + "' where OrderID = " + Conversions.ToString(OrderID) + " ";
			SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null);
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

	public DataTable GetCustomerForCollection(int customerId, SecurityUser gObjUser)
	{
		string left = global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f");
		try
		{
			string selectCommandText = ((!((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "1", TextCompare: true) == 0) | ((double)gObjUser.GroupInfo.GroupType != Conversions.ToDouble("3")))) ? ("SELECT     tblMemberInfo.member_id AS [Customer ID], tblMemberInfo.shop_id AS [Shop ID], RIGHT('000' + tblDefShops.ShopMembershipCode, 3)  + '-' + RIGHT('000000' + CONVERT(varchar(6), tblMemberInfo.member_no), 6) + '-' +  RIGHT('0' + CONVERT(varchar(2), tblMemberInfo.card_duplicate_no), 2) AS [Customer No], tblMemberInfo.member_name AS [Customer Name],  tblMemberInfo.Member_Security_Code AS [Customer Security Code], tblMemberInfo.credit_limit AS [Credit Limit],  tblMemberInfo.allow_credit AS [Allow Credit], tblDefMemberTypes.discount_percentage AS [Discount Percentage],  tblMemberInfo.phone_Mobile AS [Phone Mobile], tblDefMemberTypes.member_type_id AS [Customer Type ID], tblMemberInfo.end_date AS [End Date],  tblDefGroupPolicy.Cash_Discount as [Cash Discount], tblDefGroupPolicy.Points as [card Points],ISNULL(tblDefGroupPolicy.One_Point_Equal,0) AS [One Point Price],IsNull(tblMemberInfo.[Card_Pin_Code],'') as [Pin Code],  ISNULL(tblDefGroupPolicy.Min_PointOf_Redemption, 0)  as [Min Point For Redemption],CASE WHEN (tblMemberInfo.Status Is Null Or  tblMemberInfo.Status='Applied')  THEN 0 ELSE 1 END as [Status]   ,ISnull(tblMemberInfo.Alternate_card_No,'') as [Alternate Card No],ISnull(tblDefMemberTypes.IsVisibleOnAllShops ,0) as [AllowCreditOnAllShop],isnull(tblDefMemberTypes.IsSecurityOn,0) as IsSecurityOn   ,tblMemberInfo.Cust_Address AS [Customer Address], tblMemberInfo.phone_mobile AS [Mobile No]  ,tblMemberInfo.DefaultBranch as [Default Branch] ,tblmemberinfo.mobile_network as [Mobile Network], tblmemberinfo.nic_no as [Customer CNIC],tblMemberInfo.expiry_date AS [Expiry Date], isnull(tblMemberInfo.InvoiceNO,'') AS [NTN #]  FROM         tblMemberInfo INNER JOIN  tblDefShops ON tblMemberInfo.shop_id = tblDefShops.shop_id INNER JOIN  tblDefMemberTypes ON tblMemberInfo.member_type_id = tblDefMemberTypes.member_type_id LEFT OUTER JOIN  tblDefGroupPolicy ON tblDefMemberTypes.member_type_id = tblDefGroupPolicy.member_type_id  Where (tblDefMemberTypes.IsVisibleOnAllShops=1 OR tblDefMemberTypes.IsVisibleOnAllShops IS NULL OR tblMemberInfo.shop_id=" + Conversions.ToString(gObjUser.ShopInfo.ShopID) + ")  and tblMemberInfo.member_id = " + Conversions.ToString(customerId) + "  ORDER BY [Customer Name]") : ("SELECT     tblMemberInfo.member_id AS [Customer ID], tblMemberInfo.shop_id AS [Shop ID], RIGHT('000' + tblDefShops.ShopMembershipCode, 3)  + '-' + RIGHT('000000' + CONVERT(varchar(6), tblMemberInfo.member_no), 6) + '-' + RIGHT('0' + CONVERT(varchar(2), tblMemberInfo.card_duplicate_no), 2)  AS [Customer No], tblMemberInfo.member_name AS [Customer Name],  tblMemberInfo.Member_Security_Code AS [Customer Security Code], tblMemberInfo.credit_limit AS [Credit Limit],  tblMemberInfo.allow_credit AS [Allow Credit], tblDefMemberTypes.discount_percentage AS [Discount Percentage],  tblMemberInfo.phone_Mobile AS [Phone Mobile], tblDefMemberTypes.member_type_id AS [Customer Type ID], tblMemberInfo.end_date AS [End Date],  tblDefGroupPolicy.Cash_Discount as [Cash Discount], tblDefGroupPolicy.Points as [card Points],ISNULL(tblDefGroupPolicy.One_Point_Equal,0) AS [One Point Price],IsNull(tblMemberInfo.[Card_Pin_Code],'') as [Pin Code],  ISNULL(tblDefGroupPolicy.Min_PointOf_Redemption, 0)  as [Min Point For Redemption],CASE WHEN (tblMemberInfo.Status Is Null Or  tblMemberInfo.Status='Applied')  THEN 0 ELSE 1 END as [Status]   ,ISnull(tblMemberInfo.Alternate_card_No,'') as [Alternate Card No],ISnull(tblDefMemberTypes.IsVisibleOnAllShops ,0) as [AllowCreditOnAllShop],isnull(tblDefMemberTypes.IsSecurityOn,0) as IsSecurityOn   ,tblMemberInfo.Cust_Address AS [Customer Address], tblMemberInfo.phone_mobile AS [Mobile No]  ,tblMemberInfo.DefaultBranch as [Default Branch] ,tblmemberinfo.mobile_network as [Mobile Network], tblmemberinfo.nic_no as [Customer CNIC],tblMemberInfo.expiry_date AS [Expiry Date], isnull(tblMemberInfo.InvoiceNO,'') AS [NTN #]  FROM         tblMemberInfo INNER JOIN  tblDefShops ON tblMemberInfo.shop_id = tblDefShops.shop_id INNER JOIN  tblDefMemberTypes ON tblMemberInfo.member_type_id = tblDefMemberTypes.member_type_id LEFT OUTER JOIN  tblDefGroupPolicy ON tblDefMemberTypes.member_type_id = tblDefGroupPolicy.member_type_id  where tblMemberInfo.member_id = " + Conversions.ToString(customerId) + "  ORDER BY [Customer Name]"));
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.FetchCustomersList.ToString());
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
}
