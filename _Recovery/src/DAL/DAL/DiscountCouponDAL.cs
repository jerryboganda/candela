using System;
using System.Collections;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using DAL.HOWebService;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace DAL;
public class DiscountCouponDAL
{
	public int Counter;

	[DebuggerNonUserCode]
	public DiscountCouponDAL()
	{
		Counter = default(int);
	}

	public DataTable GetLineItems()
	{
		try
		{
			string selectCommandText = " SELECT  line_item_id AS [Line Item ID] , field_name AS [Line Item Name] , 0.00 as [%] from tbldefLineitems  ORDER BY  [Sort_Order] , [Line Item Name] ";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetLineItemList.ToString());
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

	public DataTable GetLineItemsEqualDiscount()
	{
		try
		{
			string selectCommandText = " SELECT  line_item_id AS [Line Item ID] , field_name AS [Line Item Name] , 100.00 as [%] from tbldefLineitems  ORDER BY  [Sort_Order] , [Line Item Name] ";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetLineItemList.ToString());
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

	public int Add(DiscountCoupons objDiscountCoupons)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		bool flag = false;
		sqlConnection.Open();
		Hashtable hashtable = new Hashtable();
		Hashtable hashtable2 = new Hashtable();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		checked
		{
			int counter = default(int);
			try
			{
				string commandText;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objDiscountCoupons.ActivityLog.ScreenTitle, "frmCouponPointDiscount", TextCompare: true) == 0)
				{
					PointsRedemptionDAL pointsRedemptionDAL = new PointsRedemptionDAL();
					pointsRedemptionDAL.Add(objDiscountCoupons.MemberPointsRedeemed, sqlTransaction, objDiscountCoupons.shopid);
					commandText = " Insert Into tblCouponMaster (CouponCode,Disc_Amt_Limit,ValidFrom,ValidTo,EnteredDateTime,EnteredID,IsLoyaltyCoupan) Values ( '" + objDiscountCoupons.CouponCode.Replace("'", "''") + "' ,  " + Conversions.ToString(objDiscountCoupons.Disc_Amt_Limit) + " , '" + objDiscountCoupons.ValidFrom.ToString("yyyy-MM-dd") + "' , '" + objDiscountCoupons.ValidTo.ToString("yyyy-MM-dd") + "' ,getdate()," + Conversions.ToString(objDiscountCoupons.EnterdByID) + ",1) Select Ident_Current('tblCouponMaster')";
				}
				else
				{
					commandText = " Insert Into tblCouponMaster (CouponCode,Disc_Amt_Limit,ValidFrom,ValidTo,EnteredDateTime,EnteredID,IsLoyaltyCoupan) Values ( '" + objDiscountCoupons.CouponCode.Replace("'", "''") + "' ,  " + Conversions.ToString(objDiscountCoupons.Disc_Amt_Limit) + " , '" + objDiscountCoupons.ValidFrom.ToString("yyyy-MM-dd") + "' , '" + objDiscountCoupons.ValidTo.ToString("yyyy-MM-dd") + "' ,getdate()," + Conversions.ToString(objDiscountCoupons.EnterdByID) + ",0) Select Ident_Current('tblCouponMaster')";
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objDiscountCoupons.ActivityLog.ScreenTitle, "frmCouponPointDiscount", TextCompare: true) == 0 && IsReplicatedShop(objDiscountCoupons.shopid))
				{
					DiscountCouponsByPoints discountCouponsByPoints = new DiscountCouponsByPoints();
					discountCouponsByPoints.dtLineItems = objDiscountCoupons.dtLineItems;
					discountCouponsByPoints.couponNoSingle = objDiscountCoupons.couponNoSingle;
					discountCouponsByPoints.ValidFrom = objDiscountCoupons.ValidFrom;
					discountCouponsByPoints.ValidTo = objDiscountCoupons.ValidTo;
					discountCouponsByPoints.CouponCode = objDiscountCoupons.CouponCode.Replace("'", "''");
					discountCouponsByPoints.Disc_Amt_Limit = objDiscountCoupons.Disc_Amt_Limit;
					discountCouponsByPoints.EnterdByID = objDiscountCoupons.EnterdByID;
					discountCouponsByPoints.shopid = objDiscountCoupons.shopid;
					DAL.HOWebService.PointsRedemption pointsRedemption = new DAL.HOWebService.PointsRedemption();
					pointsRedemption.Member_Id = objDiscountCoupons.MemberPointsRedeemed.Member_Id;
					pointsRedemption.Member_Shop_Id = objDiscountCoupons.MemberPointsRedeemed.Member_Shop_Id;
					pointsRedemption.Sale_Id = 0;
					pointsRedemption.RedeemedPoints = objDiscountCoupons.MemberPointsRedeemed.RedeemedPoints;
					pointsRedemption.RedeemedValue = objDiscountCoupons.MemberPointsRedeemed.RedeemedValue;
					pointsRedemption.RedemptionDateTime = Conversions.ToDate(Strings.Format(DateAndTime.Now, "yyyy/MM/dd hh:m:ss tt"));
					pointsRedemption.Shop_Id = objDiscountCoupons.MemberPointsRedeemed.Shop_Id;
					discountCouponsByPoints.MemberPointsRedeemed = pointsRedemption;
					flag = new Service().AddCoupanDiscountByLoyaltyPoint(discountCouponsByPoints) != 0;
				}
				objDiscountCoupons.CouponID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null)));
				commandText = " Insert Into tblCouponMaster (CouponID,CouponCode,Disc_Amt_Limit,ValidFrom,ValidTo,EnteredDateTime,EnteredID) Values ( " + Conversions.ToString(objDiscountCoupons.CouponID) + ",'" + objDiscountCoupons.CouponCode.Replace("'", "''") + "' ,  " + Conversions.ToString(objDiscountCoupons.Disc_Amt_Limit) + " , '" + objDiscountCoupons.ValidFrom.ToString("yyyy-MM-dd") + "' , '" + objDiscountCoupons.ValidTo.ToString("yyyy-MM-dd") + "',getdate()," + Conversions.ToString(objDiscountCoupons.EnterdByID) + " )";
				if (!IsReplicatedShop(objDiscountCoupons.shopid))
				{
					objDiscountCoupons.ActivityLog.SQLType = "INSERT";
					objDiscountCoupons.ActivityLog.TableName = "tblCouponMaster";
					objDiscountCoupons.ActivityLog.SQL = commandText;
					objDiscountCoupons.ActivityLog.ShopID = -1;
					UtilityDAL.BuildSQLLog(objDiscountCoupons.ActivityLog, sqlTransaction);
				}
				objDiscountCoupons.ActivityLog.FormAction = "Save";
				objDiscountCoupons.ActivityLog.LogRef = Conversions.ToString(objDiscountCoupons.CouponID);
				objDiscountCoupons.ActivityLog.RefType = "Coupon ID";
				UtilityDAL.BuildActivityLog(objDiscountCoupons.ActivityLog, sqlTransaction);
				foreach (DataRow row in objDiscountCoupons.dtLineItems.Rows)
				{
					commandText = " Insert Into tblCouponLineItemDtl (CoupnID,LineItemID,Disc_Per) Values ( " + Conversions.ToString(objDiscountCoupons.CouponID) + "," + row["Line Item Id"].ToString() + "," + row["%"].ToString() + " )  Select Ident_Current('tblCouponLineItemDtl') ";
					int num = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null)));
					hashtable.Add(row["Line Item Id"].ToString(), num);
					commandText = " Insert Into tblCouponLineItemDtl (CouponLineitemID,CoupnID,LineItemID,Disc_Per) Values ( " + Conversions.ToString(num) + "," + Conversions.ToString(objDiscountCoupons.CouponID) + "," + row["Line Item Id"].ToString() + "," + row["%"].ToString() + " )  Select Ident_Current('tblCouponLineItemDtl') ";
					if (!IsReplicatedShop(objDiscountCoupons.shopid))
					{
						objDiscountCoupons.ActivityLog.SQLType = "INSERT";
						objDiscountCoupons.ActivityLog.TableName = "tblCouponLineItemDtl";
						objDiscountCoupons.ActivityLog.SQL = commandText;
						objDiscountCoupons.ActivityLog.ShopID = -1;
						UtilityDAL.BuildSQLLog(objDiscountCoupons.ActivityLog, sqlTransaction);
					}
				}
				Counter = 0;
				foreach (Model.CouponNoDetail item in objDiscountCoupons.CouponNo)
				{
					try
					{
						commandText = " Insert Into tblCouponDtl (CouponID,CouponNo,Status) Values ( " + Conversions.ToString(objDiscountCoupons.CouponID) + ",'" + item.CouponNo + "','Active') Select Ident_Current('tblCouponDtl')";
						int num2 = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null)));
						commandText = " Insert Into tblCouponDtl (couponDtlID,CouponID,CouponNo,Status) Values ( " + Conversions.ToString(num2) + "," + Conversions.ToString(objDiscountCoupons.CouponID) + ",'" + item.CouponNo + "','Active') Select Ident_Current('tblCouponDtl')";
						hashtable2.Add(item.CouponNo, num2);
						if (!IsReplicatedShop(objDiscountCoupons.shopid))
						{
							objDiscountCoupons.ActivityLog.SQLType = "INSERT";
							objDiscountCoupons.ActivityLog.TableName = "tblCouponDtl";
							objDiscountCoupons.ActivityLog.SQL = commandText;
							objDiscountCoupons.ActivityLog.ShopID = -1;
							UtilityDAL.BuildSQLLog(objDiscountCoupons.ActivityLog, sqlTransaction);
						}
					}
					catch (Exception ex)
					{
						ProjectData.SetProjectError(ex);
						Exception ex2 = ex;
						if (ex2.Message.Contains("IX_CouponDtl"))
						{
							Counter++;
							ProjectData.ClearProjectError();
						}
						else
						{
							ProjectData.ClearProjectError();
						}
					}
				}
				sqlTransaction.Commit();
				if (objDiscountCoupons.dtOfflinetill != null && objDiscountCoupons.dtOfflinetill.Rows.Count > 0)
				{
					ShiftCoupontoOfflineTill(objDiscountCoupons, hashtable, hashtable2);
				}
				counter = Counter;
				return counter;
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				sqlTransaction.Rollback();
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objDiscountCoupons.ActivityLog.ScreenTitle, "frmCouponPointDiscount", TextCompare: true) == 0)
				{
					throw ex4;
				}
				if (ex4.Message.Contains("IX_CouponMaster"))
				{
					throw ex4;
				}
				ProjectData.ClearProjectError();
			}
			finally
			{
				sqlConnection.Close();
			}
			return counter;
		}
	}

	public int AddCoupons(DiscountCoupons objDiscountCoupons)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		checked
		{
			int counter = default(int);
			try
			{
				string empty = string.Empty;
				Counter = 0;
				foreach (Model.CouponNoDetail item in objDiscountCoupons.CouponNo)
				{
					try
					{
						empty = " Insert Into tblCouponDtl (CouponID,CouponNo,Status) Values ( " + Conversions.ToString(objDiscountCoupons.CouponID) + ",'" + item.CouponNo + "','Active')";
						int num = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null)));
						empty = " Insert Into tblCouponDtl (couponDtlID,CouponID,CouponNo,Status) Values ( " + Conversions.ToString(num) + "," + Conversions.ToString(objDiscountCoupons.CouponID) + ",'" + item.CouponNo + "','Active') Select Ident_Current('tblCouponDtl')";
						objDiscountCoupons.ActivityLog.SQLType = "INSERT";
						objDiscountCoupons.ActivityLog.TableName = "tblCouponDtl";
						objDiscountCoupons.ActivityLog.SQL = empty;
						objDiscountCoupons.ActivityLog.ShopID = -1;
						UtilityDAL.BuildSQLLog(objDiscountCoupons.ActivityLog, sqlTransaction);
					}
					catch (Exception ex)
					{
						ProjectData.SetProjectError(ex);
						Exception ex2 = ex;
						if (ex2.Message.Contains("IX_CouponDtl"))
						{
							Counter++;
							ProjectData.ClearProjectError();
						}
						else
						{
							ProjectData.ClearProjectError();
						}
					}
				}
				sqlTransaction.Commit();
				counter = Counter;
				return counter;
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				sqlTransaction.Rollback();
				if (ex4.Message.Contains("IX_CouponMaster"))
				{
					throw ex4;
				}
				ProjectData.ClearProjectError();
			}
			finally
			{
				sqlConnection.Close();
			}
			return counter;
		}
	}

	public DataTable GetAllCoupons(string Condition = "")
	{
		try
		{
			string selectCommandText = " Select CouponCode as [Coupon Code], CouponNo as [Coupon No.], Disc_Amt_Limit as [Discount Amount Limit],  ValidFrom as [Valid From], ValidTo as [Valid To], Status , Convert(bit,0) as [Print],tblCouponMaster.couponID as ID  from tblCouponMaster inner join tblCouponDtl  on tblCouponDtl.CouponID = tblCouponMaster.CouponID  " + Condition + " ";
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

	public DataTable GetLineItems(string CouponNo)
	{
		try
		{
			string selectCommandText = "select tbldeflineitems.line_item_id  AS [Line Item ID],tbldeflineitems.field_name AS [Line Item Name],isnull(couponDtl.Disc_per,0) as [%] From (select tblCouponLineItemDtl.lineitemID AS [LineItemID],  tblCouponLineItemDtl.Disc_Per from tblCouponLineItemDtl INNER JOIN  tblCouponDtl ON tblCouponDtl.CouponID = tblCouponLineItemDtl.CoupnID  WHERE        (tblCouponDtl.CouponNo = '" + CouponNo + "')) as couponDtl Right outer join tbldeflineitems on tbldeflineitems.line_item_id=couponDtl.[LineItemID] ";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetLineItemList.ToString());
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

	public bool IsReplicatedShop(int ShopID)
	{
		try
		{
			string commandText = "Select isreplecatedShop from tbldefshops where shop_id=" + Conversions.ToString(ShopID) + "";
			SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			if (sqlDataReader.HasRows)
			{
				sqlDataReader.Read();
				return Conversions.ToBoolean(sqlDataReader["isreplecatedShop"]);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		bool result = default(bool);
		return result;
	}

	public bool Update(DiscountCoupons objCoupon)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text = "Update tblCouponMaster set Disc_Amt_limit=" + Conversions.ToString(objCoupon.Disc_Amt_Limit) + ",validFrom='" + Conversions.ToString(objCoupon.ValidFrom) + "',validTo='" + Conversions.ToString(objCoupon.ValidTo) + "' where couponID=" + Conversions.ToString(objCoupon.CouponID) + "";
			string commandText = text;
			long RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected));
			objCoupon.ActivityLog.SQLType = "UPDATE";
			objCoupon.ActivityLog.TableName = "tblCouponMaster";
			objCoupon.ActivityLog.SQL = text;
			objCoupon.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objCoupon.ActivityLog, sqlTransaction);
			objCoupon.ActivityLog.FormAction = "Update";
			objCoupon.ActivityLog.LogRef = Conversions.ToString(objCoupon.CouponID);
			objCoupon.ActivityLog.RefType = "Coupon ID";
			UtilityDAL.BuildActivityLog(objCoupon.ActivityLog, sqlTransaction);
			text = "Delete from tblCouponLineItemDtl where coupnID=" + Conversions.ToString(objCoupon.CouponID) + "";
			string commandText2 = text;
			RecrodAffected = 0L;
			Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected));
			objCoupon.ActivityLog.SQLType = "Delete";
			objCoupon.ActivityLog.TableName = "tblCouponLineItemDtl";
			objCoupon.ActivityLog.SQL = text;
			objCoupon.ActivityLog.ShopID = -1;
			UtilityDAL.BuildSQLLog(objCoupon.ActivityLog, sqlTransaction);
			foreach (DataRow row in objCoupon.dtLineItems.Rows)
			{
				text = " Insert Into tblCouponLineItemDtl (CoupnID,LineItemID,Disc_Per) Values ( " + Conversions.ToString(objCoupon.CouponID) + "," + row["Line Item Id"].ToString() + "," + row["%"].ToString() + " )  Select Ident_Current('tblCouponLineItemDtl') ";
				int num = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text, null)));
				text = " Insert Into tblCouponLineItemDtl (CouponLineitemID,CoupnID,LineItemID,Disc_Per) Values ( " + Conversions.ToString(num) + "," + Conversions.ToString(objCoupon.CouponID) + "," + row["Line Item Id"].ToString() + "," + row["%"].ToString() + " )  Select Ident_Current('tblCouponLineItemDtl') ";
				objCoupon.ActivityLog.SQLType = "INSERT";
				objCoupon.ActivityLog.TableName = "tblCouponLineItemDtl";
				objCoupon.ActivityLog.SQL = text;
				objCoupon.ActivityLog.ShopID = -1;
				UtilityDAL.BuildSQLLog(objCoupon.ActivityLog, sqlTransaction);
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

	public bool ShiftCoupontoOfflineTill(DiscountCoupons objDiscountCoupons, Hashtable dtllineitemdetail, Hashtable coupandtl)
	{
		checked
		{
			try
			{
				try
				{
					foreach (DataRow row in objDiscountCoupons.dtOfflinetill.Rows)
					{
						SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder();
						string text = Conversions.ToString(row["POS Code"]);
						DataTable dataTable = new DataTable();
						dataTable = new DALReports().GetDataTable("SELECT PosCode, ConnectionInfo,isnull(defaultconnectionMode ,0) as defaultconnectionmode FROM         tblOfflinePosInfo where POSCode='" + text + "'");
						if (dataTable.Rows.Count <= 0 || dataTable.Rows[0][1].ToString().Split('|').Length < 4)
						{
							continue;
						}
						string dataSource = dataTable.Rows[0][1].ToString().Split('|')[0].ToString();
						string userID = dataTable.Rows[0][1].ToString().Split('|')[1].ToString();
						string password = dataTable.Rows[0][1].ToString().Split('|')[2].ToString();
						string initialCatalog = dataTable.Rows[0][1].ToString().Split('|')[3].ToString();
						sqlConnectionStringBuilder.DataSource = dataSource;
						sqlConnectionStringBuilder.InitialCatalog = initialCatalog;
						sqlConnectionStringBuilder.UserID = userID;
						sqlConnectionStringBuilder.Password = password;
						SqlConnection sqlConnection = new SqlConnection(sqlConnectionStringBuilder.ConnectionString);
						try
						{
							sqlConnection.Open();
						}
						catch (Exception ex)
						{
							ProjectData.SetProjectError(ex);
							Exception ex2 = ex;
							ProjectData.ClearProjectError();
							continue;
						}
						SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
						try
						{
							string text2 = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objDiscountCoupons.ActivityLog.ScreenTitle, "frmCouponPointDiscount", TextCompare: true) != 0) ? ("set identity_insert tblCouponMaster on; Insert Into tblCouponMaster (CouponID,CouponCode,Disc_Amt_Limit,ValidFrom,ValidTo,EnteredDateTime,EnteredID,IsLoyaltyCoupan) Values ( " + Conversions.ToString(objDiscountCoupons.CouponID) + ",'" + objDiscountCoupons.CouponCode.Replace("'", "''") + "' ,  " + Conversions.ToString(objDiscountCoupons.Disc_Amt_Limit) + " , '" + objDiscountCoupons.ValidFrom.ToString("yyyy-MM-dd") + "' , '" + objDiscountCoupons.ValidTo.ToString("yyyy-MM-dd") + "',getdate()," + Conversions.ToString(objDiscountCoupons.EnterdByID) + ",0);set identity_insert tblCouponMaster off;") : ("set identity_insert tblCouponMaster on; Insert Into tblCouponMaster (CouponID,CouponCode,Disc_Amt_Limit,ValidFrom,ValidTo,EnteredDateTime,EnteredID,IsLoyaltyCoupan) Values ( " + Conversions.ToString(objDiscountCoupons.CouponID) + ",'" + objDiscountCoupons.CouponCode.Replace("'", "''") + "' ,  " + Conversions.ToString(objDiscountCoupons.Disc_Amt_Limit) + " , '" + objDiscountCoupons.ValidFrom.ToString("yyyy-MM-dd") + "' , '" + objDiscountCoupons.ValidTo.ToString("yyyy-MM-dd") + "',getdate()," + Conversions.ToString(objDiscountCoupons.EnterdByID) + ",1);set identity_insert tblCouponMaster off;"));
							string commandText = text2;
							long RecrodAffected = 0L;
							SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
							foreach (DataRow row2 in objDiscountCoupons.dtLineItems.Rows)
							{
								text2 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" set identity_insert tblCouponLineItemDtl on;Insert Into tblCouponLineItemDtl (CouponLineitemID,CoupnID,LineItemID,Disc_Per) Values ( ", dtllineitemdetail[row2["Line Item Id"].ToString()]), ","), objDiscountCoupons.CouponID), ","), row2["Line Item Id"].ToString()), ","), row2["%"].ToString()), " )  set identity_insert tblCouponLineItemDtl off; "));
								string commandText2 = text2;
								RecrodAffected = 0L;
								SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected);
							}
							Counter = 0;
							foreach (Model.CouponNoDetail item in objDiscountCoupons.CouponNo)
							{
								try
								{
									text2 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" set identity_insert tblCouponDtl on; Insert Into tblCouponDtl (couponDtlID,CouponID,CouponNo,Status) Values ( ", coupandtl[item.CouponNo]), ","), objDiscountCoupons.CouponID), ",'"), item.CouponNo), "',"), "'Active') Select Ident_Current('tblCouponDtl'); set identity_insert tblCouponDtl off;"));
									string commandText3 = text2;
									RecrodAffected = 0L;
									SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText3, null, ref RecrodAffected);
								}
								catch (Exception ex3)
								{
									ProjectData.SetProjectError(ex3);
									Exception ex4 = ex3;
									if (ex4.Message.Contains("IX_CouponDtl"))
									{
										Counter++;
										ProjectData.ClearProjectError();
									}
									else
									{
										ProjectData.ClearProjectError();
									}
								}
							}
							sqlTransaction.Commit();
						}
						catch (Exception ex5)
						{
							ProjectData.SetProjectError(ex5);
							Exception ex6 = ex5;
							sqlTransaction.Rollback();
							ProjectData.ClearProjectError();
						}
						finally
						{
							sqlConnection.Close();
						}
					}
				}
				catch (Exception ex7)
				{
					ProjectData.SetProjectError(ex7);
					Exception ex8 = ex7;
					ProjectData.ClearProjectError();
				}
				finally
				{
				}
			}
			catch (Exception ex9)
			{
				ProjectData.SetProjectError(ex9);
				Exception ex10 = ex9;
				ProjectData.ClearProjectError();
			}
			bool result = default(bool);
			return result;
		}
	}
}
