using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace DAL;
public class ProcessReqDAL
{
	[DebuggerNonUserCode]
	public ProcessReqDAL()
	{
	}

	public string Consolidate(DataTable dtshops, DataTable dtRO, int userID)
	{
		checked
		{
			try
			{
				SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
				sqlConnection.Open();
				SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
				string empty = string.Empty;
				int num = dtshops.Rows.Count - 1;
				int num2 = 0;
				string text = default(string);
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					int num5 = Conversions.ToInteger(dtshops.Rows[num2][0]);
					empty = " insert into tblcrequisition (CR_date,Shop_id,user_id,CStatus) Values(getdate()," + Conversions.ToString(num5) + "," + Conversions.ToString(userID) + ",'In_Process') select ident_current('tblcrequisition')";
					int num6 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null));
					text = text + "," + Conversions.ToString(num6);
					empty = " insert into tblcrequisition (CR_id,CR_date,Shop_id,user_id) Values(" + Conversions.ToString(num6) + ",getdate()," + Conversions.ToString(num5) + "," + Conversions.ToString(userID) + ") ";
					ActivityLog activityLog = new ActivityLog();
					activityLog.SQLType = "Insert";
					activityLog.TableName = "tblcrequisition";
					activityLog.SQL = empty;
					activityLog.ShopID = num5;
					UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
					DataRow[] array = dtRO.Select("Shop_id=" + Conversions.ToString(num5) + "");
					foreach (DataRow dataRow in array)
					{
						empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat("Update tblRequisitionRequest set rq_status='In_Process',is_consolidate=1,consolidate_date=getdate(),consolidate_id=" + Conversions.ToString(num6), ",is_consolidate_by="), Conversions.ToString(userID)), " where ro_id="), dataRow[0]), " and shop_id="), dataRow[1]), ""));
						SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null);
						activityLog = new ActivityLog();
						activityLog.SQLType = "Update";
						activityLog.TableName = "tblRequisitionRequest";
						activityLog.SQL = empty;
						activityLog.ShopID = Conversions.ToInteger(dataRow[1]);
						UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
					}
					num2++;
				}
				sqlTransaction.Commit();
				return text;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
		}
	}

	public void AddConsolidateDetail(int CRID, int CRShopID, int STRID, SqlTransaction trans)
	{
		try
		{
			string empty = string.Empty;
			empty = "insert into tblCRequistionDetail(CR_ID,Shop_ID,STR_ID) Values(" + Conversions.ToString(CRID) + "," + Conversions.ToString(CRShopID) + "," + Conversions.ToString(STRID) + ") select ident_current('tblCRequistionDetail')";
			int num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, empty, null));
			empty = "insert into tblCRequistionDetail(CR_Detail_id,CR_ID,Shop_ID,STR_ID) Values(" + Conversions.ToString(num) + "," + Conversions.ToString(CRID) + "," + Conversions.ToString(CRShopID) + "," + Conversions.ToString(STRID) + ") ";
			ActivityLog activityLog = new ActivityLog();
			activityLog.SQLType = "Insert";
			activityLog.TableName = "tblCRequistionDetail";
			activityLog.SQL = empty;
			activityLog.ShopID = CRShopID;
			UtilityDAL.BuildSQLLog(activityLog, trans);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public void AddTempPOID(int CRID, int TempPO_ShopID, int POID, SqlTransaction trans)
	{
		try
		{
			string empty = string.Empty;
			empty = "insert into tblCRequistionDetail(CR_ID,Shop_ID,PO_ID) Values(" + Conversions.ToString(CRID) + "," + Conversions.ToString(TempPO_ShopID) + "," + Conversions.ToString(POID) + ") select ident_current('tblCRequistionDetail')";
			int num = Conversions.ToInteger(SQLHelper.ExecuteScaler(trans, CommandType.Text, empty, null));
			empty = "insert into tblCRequistionDetail(CR_Detail_id,CR_ID,Shop_ID,PO_ID) Values(" + Conversions.ToString(num) + "," + Conversions.ToString(CRID) + "," + Conversions.ToString(TempPO_ShopID) + "," + Conversions.ToString(POID) + ") ";
			ActivityLog activityLog = new ActivityLog();
			activityLog.SQLType = "Insert";
			activityLog.TableName = "tblCRequistionDetail";
			activityLog.SQL = empty;
			activityLog.ShopID = TempPO_ShopID;
			UtilityDAL.BuildSQLLog(activityLog, trans);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public void UpdatePOID(string TempPOID, int ShopID, int POID)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string empty = string.Empty;
			empty = " Update tblCRequistionDetail set PO_ID=" + Conversions.ToString(POID) + " Where Shop_id=" + Conversions.ToString(ShopID) + " AND PO_ID in (" + TempPOID + ")";
			SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null);
			empty = " Update tblCRequistionDetail set PO_ID=" + Conversions.ToString(POID) + " Where Shop_id=" + Conversions.ToString(ShopID) + " AND PO_ID in (" + TempPOID + ")";
			ActivityLog activityLog = new ActivityLog();
			activityLog.SQLType = "Update";
			activityLog.TableName = "tblCRequistionDetail";
			activityLog.SQL = empty;
			activityLog.ShopID = ShopID;
			UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
			sqlTransaction.Commit();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public void UpdateProductsSTRQty(int CRID, int CRShopID, Model.strBeforeGeneration objSTRGen, SqlTransaction trans)
	{
		checked
		{
			try
			{
				string text = "select  product_item_id ,count(product_item_id) as [Count],sum(approved_qty)-sum(isnull(str_qty,0)) as [Qty] from tblRequisitionRequestDetail  inner join tblRequisitionRequest on tblRequisitionRequest.ro_id=tblRequisitionRequestDetail.ro_id  and tblRequisitionRequest.shop_id=tblRequisitionRequestDetail.shop_id  where tblRequisitionRequest.consolidate_id = " + Conversions.ToString(CRID) + " And tblRequisitionRequest.shop_id = " + Conversions.ToString(CRShopID) + " and tblRequisitionRequestDetail.approved_qty <> isnull(tblRequisitionRequestDetail.str_qty,0)  group by product_item_id ";
				DataTable dataTable = new DALReports().GetDataTable(text, trans);
				int num = objSTRGen.STR_Products.Rows.Count - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					DataRow[] array = dataTable.Select(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("Product_item_id=", objSTRGen.STR_Products.Rows[num2]["PrdItemID"]), "")));
					if (array.Length > 0)
					{
						text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(" select tblRequisitionRequestDetail.Ro_detail_id, product_item_id,tblRequisitionRequestDetail.approved_qty-isnull(tblRequisitionRequestDetail.str_qty,0) as [Qty],tblRequisitionRequestDetail.shop_id from tblRequisitionRequestDetail  inner join tblRequisitionRequest on tblRequisitionRequest.ro_id=tblRequisitionRequestDetail.ro_id  and tblRequisitionRequest.shop_id=tblRequisitionRequestDetail.shop_id  where tblRequisitionRequest.consolidate_id = " + Conversions.ToString(CRID), " And tblRequisitionRequest.shop_id = "), Conversions.ToString(CRShopID)), "  and product_item_id="), objSTRGen.STR_Products.Rows[num2]["PrdItemID"]), " and tblRequisitionRequestDetail.approved_qty <> isnull(tblRequisitionRequestDetail.str_qty,0) "));
						DataTable dataTable2 = new DALReports().GetDataTable(text, trans);
						if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(array[0]["Count"], 1, TextCompare: true))
						{
							Type typeFromHandle = typeof(Math);
							object[] array2 = new object[3];
							object[] array3 = array2;
							DataRow dataRow = objSTRGen.STR_Products.Rows[num2];
							DataRow dataRow2 = dataRow;
							int columnIndex = 14;
							array3[0] = RuntimeHelpers.GetObjectValue(dataRow2[columnIndex]);
							array2[1] = global::Utility.Utility.gintQtyRound;
							array2[2] = MidpointRounding.AwayFromZero;
							object[] array4 = array2;
							object[] arguments = array4;
							bool[] array5 = new bool[3] { true, true, false };
							object value = NewLateBinding.LateGet(null, typeFromHandle, "Round", arguments, null, null, array5);
							if (array5[0])
							{
								dataRow[columnIndex] = RuntimeHelpers.GetObjectValue(array4[0]);
							}
							if (array5[1])
							{
								global::Utility.Utility.gintQtyRound = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array4[1]), typeof(int));
							}
							int num5 = Conversions.ToInteger(value);
							foreach (DataRow row in dataTable2.Rows)
							{
								if (num5 > 0)
								{
									if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(num5, row["Qty"], TextCompare: true))
									{
										text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("Update tblRequisitionRequestDetail set STR_QTY=isnull(STR_QTy,0) + ", row["Qty"]), " where  ro_detail_id="), row["Ro_detail_id"]), " and shop_id="), row["Shop_id"]), ""));
										string commandText = text;
										long RecrodAffected = 0L;
										SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected);
										num5 = Conversions.ToInteger(Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(num5, row["Qty"]));
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectLessEqual(num5, row["Qty"], TextCompare: true))
									{
										text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat("Update tblRequisitionRequestDetail set STR_QTY=isnull(STR_QTy,0) + " + Conversions.ToString(num5), " where  ro_detail_id="), row["Ro_detail_id"]), " and shop_id="), row["Shop_id"]), ""));
										string commandText2 = text;
										long RecrodAffected = 0L;
										SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText2, null, ref RecrodAffected);
										num5 -= num5;
									}
								}
							}
						}
						else
						{
							Type typeFromHandle2 = typeof(Math);
							object[] array4 = new object[3];
							object[] array6 = array4;
							DataRow dataRow = objSTRGen.STR_Products.Rows[num2];
							DataRow dataRow4 = dataRow;
							int columnIndex = 14;
							array6[0] = RuntimeHelpers.GetObjectValue(dataRow4[columnIndex]);
							array4[1] = global::Utility.Utility.gintQtyRound;
							array4[2] = MidpointRounding.AwayFromZero;
							object[] array2 = array4;
							object[] arguments2 = array2;
							bool[] array5 = new bool[3] { true, true, false };
							object right = NewLateBinding.LateGet(null, typeFromHandle2, "Round", arguments2, null, null, array5);
							if (array5[0])
							{
								dataRow[columnIndex] = RuntimeHelpers.GetObjectValue(array2[0]);
							}
							if (array5[1])
							{
								global::Utility.Utility.gintQtyRound = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array2[1]), typeof(int));
							}
							text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("Update tblRequisitionRequestDetail set STR_QTY=isnull(STR_QTy,0) +", right), " where  ro_detail_id="), dataTable2.Rows[0]["Ro_detail_id"]), " and shop_id ="), dataTable2.Rows[0]["shop_id"]), ""));
							string commandText3 = text;
							long RecrodAffected = 0L;
							SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText3, null, ref RecrodAffected);
						}
					}
					ActivityLog activityLog = new ActivityLog();
					activityLog.SQLType = "Update";
					activityLog.TableName = "tblRequisitionRequestDetail";
					activityLog.SQL = text;
					activityLog.ShopID = CRShopID;
					UtilityDAL.BuildSQLLog(activityLog, trans);
					num2++;
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
		}
	}

	public void closeRequisition(int CRID, int CRShopID, SqlTransaction trans)
	{
		try
		{
			string empty = string.Empty;
			empty = "select sum(isnull(STR_qty,0)) as STRQTY,sum(approved_qty) as ApprovedQty , product_Item_ID   from tblRequisitionRequestDetail  inner join tblRequisitionRequest on tblRequisitionRequest .ro_id =tblRequisitionRequestDetail.ro_id and tblRequisitionRequest.shop_id=tblRequisitionRequestDetail.shop_id  where tblRequisitionRequest.consolidate_id = " + Conversions.ToString(CRID) + " And tblRequisitionRequest.shop_id = " + Conversions.ToString(CRShopID) + "  Group by product_Item_ID   ";
			DataTable dataTable = new DALReports().GetDataTable(empty, trans);
			bool flag = true;
			foreach (DataRow row in dataTable.Rows)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectLess(row[0], row[1], TextCompare: true))
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				empty = "Update tblRequisitionRequest set rq_status='Close' where  consolidate_id = " + Conversions.ToString(CRID) + " And shop_id = " + Conversions.ToString(CRShopID) + "";
				SQLHelper.ExecuteScaler(trans, CommandType.Text, empty, null);
				ActivityLog activityLog = new ActivityLog();
				activityLog.SQLType = "Update";
				activityLog.TableName = "tblRequisitionRequest";
				activityLog.SQL = empty;
				activityLog.ShopID = CRShopID;
				UtilityDAL.BuildSQLLog(activityLog, trans);
				empty = "Update tblCrequisition set CStatus='Close' where  CR_id = " + Conversions.ToString(CRID) + " And shop_id = " + Conversions.ToString(CRShopID) + "";
				SQLHelper.ExecuteScaler(trans, CommandType.Text, empty, null);
				activityLog = new ActivityLog();
				activityLog.SQLType = "Update";
				activityLog.TableName = "tblCrequisition";
				activityLog.SQL = empty;
				activityLog.ShopID = CRShopID;
				UtilityDAL.BuildSQLLog(activityLog, trans);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public void closeConsolidation(int CRID, int CRShopID, SqlTransaction trans)
	{
	}
}
