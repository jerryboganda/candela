using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace DAL;
public class strBeforeGeneration
{
	private bool blnChargeWastage;

	private bool blnAllowSaving;

	[DebuggerNonUserCode]
	public strBeforeGeneration()
	{
	}

	public bool Add(Model.strBeforeGeneration objSTRGen, int CRID = 0, int CRShopID = 0, bool istalktimestr = false)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		checked
		{
			try
			{
				string text = Conversions.ToString(objSTRGen.Source_ShopID);
				foreach (DataRow row in objSTRGen.Destination_Shop.Rows)
				{
					text = text + "," + row["ShopID"].ToString();
				}
				string commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("insert into tblSTRMaster(str_name,src_dest_shop_id,str_date,transfer_mode, Include_Ordered_Qty) values  ('" + objSTRGen.STR_RefNo, "',"), Conversions.ToString(objSTRGen.Source_ShopID)), ",'"), Strings.Format(objSTRGen.STRDate, "yyyy-MM-dd")), "',"), Interaction.IIf((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objSTRGen.STR_Mode, "OneToMany", TextCompare: true) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objSTRGen.STR_Mode, "OneToOne", TextCompare: true) == 0), "0", "1")), " "), ", "), Interaction.IIf(objSTRGen.Inc_SourceQty, 1, 0)), " ) Select scope_identity()"));
				int num = (objSTRGen.MasterSTRRefNoForGridSave = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null))));
				commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("insert into tblSTRMaster(str_master_id,str_name,src_dest_shop_id,str_date,transfer_mode, Include_Ordered_Qty) values  (" + Conversions.ToString(num), ",'"), objSTRGen.STR_RefNo), "',"), Conversions.ToString(objSTRGen.Source_ShopID)), ",'"), Strings.Format(objSTRGen.STRDate, "yyyy-MM-dd")), "',"), Interaction.IIf((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objSTRGen.STR_Mode, "OneToMany", TextCompare: true) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objSTRGen.STR_Mode, "OneToOne", TextCompare: true) == 0), "0", "1")), " "), ", "), Interaction.IIf(objSTRGen.Inc_SourceQty, 1, 0)), " )"));
				objSTRGen.ActivityLog.SQLType = "INSERT";
				objSTRGen.ActivityLog.TableName = "tblSTRMaster";
				objSTRGen.ActivityLog.SQL = commandText;
				objSTRGen.ActivityLog.ShopIDList = Conversions.ToString(0);
				UtilityDAL.BuildSQLLog(objSTRGen.ActivityLog, sqlTransaction);
				objSTRGen.ActivityLog.FormAction = "Save";
				objSTRGen.ActivityLog.LogRef = Conversions.ToString(num);
				objSTRGen.ActivityLog.RefType = "Master STR ID";
				UtilityDAL.BuildActivityLog(objSTRGen.ActivityLog, sqlTransaction);
				int num3 = 0;
				int num4 = objSTRGen.Delivery_Media.Rows.Count - 1;
				num3 = 0;
				while (true)
				{
					int num5 = num3;
					int num6 = num4;
					if (num5 > num6)
					{
						break;
					}
					Application.DoEvents();
					Application.DoEvents();
					commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat("insert into tblstrMasterShopData(str_master_id,shop_id,delivery_media,comments) values  (" + Conversions.ToString(num), ","), objSTRGen.Delivery_Media.Rows[num3]["Shop_ID"]), ",'"), objSTRGen.Delivery_Media.Rows[num3]["Media"]), "', "), " '"), Strings.Replace(Conversions.ToString(objSTRGen.Delivery_Media.Rows[num3]["Comments"]), "'", "", 1, -1, CompareMethod.Text)), "') "));
					string commandText2 = commandText;
					long RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected);
					objSTRGen.ActivityLog.SQLType = "INSERT";
					objSTRGen.ActivityLog.TableName = "tblstrMasterShopData";
					objSTRGen.ActivityLog.SQL = commandText;
					objSTRGen.ActivityLog.ShopIDList = text;
					UtilityDAL.BuildSQLLog(objSTRGen.ActivityLog, sqlTransaction);
					Application.DoEvents();
					Application.DoEvents();
					num3++;
				}
				if (!GenerateSTRs(objSTRGen.Source_ShopID, num, sqlTransaction, objSTRGen, istalktimestr, CRID))
				{
					sqlTransaction.Rollback();
					return false;
				}
				if ((CRID > 0) & (CRShopID > 0))
				{
					ProcessReqDAL processReqDAL = new ProcessReqDAL();
					processReqDAL.AddConsolidateDetail(CRID, CRShopID, num, sqlTransaction);
					processReqDAL.UpdateProductsSTRQty(CRID, CRShopID, objSTRGen, sqlTransaction);
					processReqDAL.closeRequisition(CRID, CRShopID, sqlTransaction);
					processReqDAL.closeConsolidation(CRID, CRShopID, sqlTransaction);
				}
				if (objSTRGen.PO_ID > 0)
				{
					commandText = "update tblPurchaseOrders set MRPOStatus = 1 where po_id = " + Conversions.ToString(objSTRGen.PO_ID) + " and usertype = 'HO'  and shop_id = " + Conversions.ToString(objSTRGen.Source_ShopID) + " ";
					string commandText3 = commandText;
					long RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText3, null, ref RecrodAffected);
					objSTRGen.ActivityLog.SQLType = "Update";
					objSTRGen.ActivityLog.TableName = "tblPurchaseOrders";
					objSTRGen.ActivityLog.SQL = commandText;
					objSTRGen.ActivityLog.ShopID = objSTRGen.Source_ShopID;
					UtilityDAL.BuildSQLLog(objSTRGen.ActivityLog, sqlTransaction);
					commandText = "update tblSupplierInvoice set STRMasterID = " + Conversions.ToString(num) + " where  batch_no = " + Conversions.ToString(objSTRGen.GRN_BatchNo) + " and usertype = 'HO'  and shop_id = " + Conversions.ToString(objSTRGen.Source_ShopID) + " ";
					string commandText4 = commandText;
					RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText4, null, ref RecrodAffected);
					objSTRGen.ActivityLog.SQLType = "Update";
					objSTRGen.ActivityLog.TableName = "tblSupplierInvoice";
					objSTRGen.ActivityLog.SQL = commandText;
					objSTRGen.ActivityLog.ShopID = objSTRGen.Source_ShopID;
					UtilityDAL.BuildSQLLog(objSTRGen.ActivityLog, sqlTransaction);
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
	}

	public bool GenerateSTRs(int SourcShopId, int MasterSTRID, SqlTransaction trans, Model.strBeforeGeneration objSTRGen, bool istalkTiemSTR = false, int CRID = 0)
	{
		checked
		{
			frmProgressBar_Dynamic frmProgressBar_Dynamic2 = default(frmProgressBar_Dynamic);
			try
			{
				StringBuilder stringBuilder = new StringBuilder();
				int num = 0;
				double num2 = MasterSTRID;
				bool flag = false;
				try
				{
					flag = Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("ShopBasePricesOnSTR"));
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					flag = false;
					ProjectData.ClearProjectError();
				}
				int num3 = objSTRGen.STR_Products.Columns.IndexOf("Source Qty") + 1;
				string text = Conversions.ToString(MasterSTRID);
				int num4 = objSTRGen.STR_Products.Columns.Count - 3;
				int num5 = num3;
				DataView filterDataFromDataTable = default(DataView);
				while (true)
				{
					int num6 = num5;
					int num7 = num4;
					if (num6 > num7)
					{
						break;
					}
					double num8 = ((!Information.IsDBNull(RuntimeHelpers.GetObjectValue(objSTRGen.STR_Products.Compute(("SUM( [" + objSTRGen.STR_Products.Columns[num5].ToString() + "]) ").ToString(), "")))) ? Conversions.ToDouble(Conversions.ToDouble(objSTRGen.STR_Products.Compute(("SUM( [" + objSTRGen.STR_Products.Columns[num5].ToString() + "]) ").ToString(), "")).ToString()) : 0.0);
					if (num8 != 0.0)
					{
						string text2 = "declare @StrNumber int  select @StrNumber= isNULL(max(str_number), 0) + 1 from tblstrs ";
						DataRow dataRow = objSTRGen.Destination_Shop.Rows.Find(objSTRGen.STR_Products.Columns[num5].Caption);
						if (global::Utility.Utility.gblnMultiCurrencyON)
						{
							filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(objSTRGen.DestShopExchRate, Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("Shop_ID=", dataRow[0])));
						}
						DataRow[] array = objSTRGen.Delivery_Media.Select(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("Shop_ID=", dataRow[0])));
						string text3 = Conversions.ToString(array[0]["Media"]);
						string text4 = Conversions.ToString(Interaction.IIf(CRID == 0, Strings.Replace(Conversions.ToString(array[0]["Comments"]), "'", "", 1, -1, CompareMethod.Text), "CR # " + Conversions.ToString(CRID)));
						string refNo = objSTRGen.RefNo;
						double num9 = 1.0;
						double num10 = 1.0;
						int num11;
						int num12;
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objSTRGen.STR_Mode, "ManyToOne", TextCompare: true) == 0)
						{
							num11 = (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(dataRow[0])));
							num12 = SourcShopId;
						}
						else
						{
							num11 = SourcShopId;
							num12 = (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(dataRow[0])));
						}
						stringBuilder.AppendLine("Shop Name:" + dataRow[1].ToString());
						if (global::Utility.Utility.gblnMultiCurrencyON)
						{
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objSTRGen.STR_Mode, "ManyToOne", TextCompare: true) == 0)
							{
								if (filterDataFromDataTable.Count > 0)
								{
									num10 = Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0][0]));
								}
								num9 = objSTRGen.SourceShopExchRate;
							}
							else
							{
								if (filterDataFromDataTable.Count > 0)
								{
									num9 = Conversion.Val(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0][0]));
								}
								num10 = objSTRGen.SourceShopExchRate;
							}
						}
						if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objSTRGen.STR_Mode, "OneToMany", TextCompare: true) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objSTRGen.STR_Mode, "OneToOne", TextCompare: true) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objSTRGen.STR_Mode, "ManyToOne", TextCompare: true) == 0))
						{
							text2 = text2 + "insert into tblstrs(str_number,str_status,issue_user_id,issue_date,str_mode,dispatch_shop_id,dispatch_status,receive_shop_id,receive_status,delivery_media,comments,Ref_No,str_master_id,Str_Request_ID, MRPOID) values (@StrNumber,'Open'," + Conversions.ToString(objSTRGen.ActivityLog.UserID) + ",'" + Strings.Format(objSTRGen.STRDate, "yyyy-MM-dd hh:mm:ss tt") + "','Wait'," + Conversions.ToString(num11) + ",'Awaited'," + Conversions.ToString(num12) + ",'Awaited',  '" + text3 + "', '" + text4 + "' ,'" + refNo + "'," + Conversions.ToString(num2) + ", " + Conversions.ToString(objSTRGen.STRRequestID) + ", " + Conversions.ToString(objSTRGen.MRPOID) + ") ";
							text2 += "declare @ReturnValue nvarchar(150) set @ReturnValue = convert(nvarchar(50), Ident_Current('tblstrs')) + ',' + convert(nvarchar(50),@StrNumber); Select @ReturnValue";
						}
						string text5 = Conversions.ToString(SQLHelper.ExecuteScaler(trans, CommandType.Text, text2, null));
						int num13 = Conversions.ToInteger(text5.Split(',')[0]);
						double num14 = Conversions.ToDouble(text5.Split(',')[1]);
						try
						{
							string strSql = "Select isnull(max(str_id),0) as str_id from tblstrs ";
							DataRow dataRow2 = new DALReports().ReturnDataRow(strSql, trans);
							if (dataRow2 != null && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(num13, Microsoft.VisualBasic.CompilerServices.Operators.AddObject(dataRow2[0], 1), TextCompare: true))
							{
								num13 = Conversions.ToInteger(dataRow2[0]);
							}
						}
						catch (Exception ex3)
						{
							ProjectData.SetProjectError(ex3);
							Exception ex4 = ex3;
							ProjectData.ClearProjectError();
						}
						text2 = "insert into tblstrs(str_id, str_number,str_status,issue_user_id,issue_date,str_mode,dispatch_shop_id,dispatch_status,receive_shop_id,receive_status,delivery_media,comments,Ref_No,str_master_id,Str_Request_ID, MRPOID) values (" + Conversions.ToString(num13) + "," + Conversions.ToString(num14) + ",'Open'," + Conversions.ToString(objSTRGen.ActivityLog.UserID) + ",'" + Strings.Format(objSTRGen.STRDate, "yyyy-MM-dd  hh:mm:ss tt") + "','Wait'," + Conversions.ToString(num11) + ",'Awaited'," + Conversions.ToString(num12) + ",'Awaited',  '" + text3 + "','" + text4 + "','" + refNo + "'," + Conversions.ToString(num2) + ", " + Conversions.ToString(objSTRGen.STRRequestID) + ", " + Conversions.ToString(objSTRGen.MRPOID) + ") ";
						objSTRGen.ActivityLog.SQLType = "INSERT";
						objSTRGen.ActivityLog.TableName = "tblstrs";
						objSTRGen.ActivityLog.ShopIDList = Conversions.ToString(num11) + "," + Conversions.ToString(num12);
						objSTRGen.ActivityLog.SQL = text2;
						UtilityDAL.BuildSQLLog(objSTRGen.ActivityLog, trans);
						frmProgressBar_Dynamic2 = (frmProgressBar_Dynamic)global::Utility.Utility.ShowProgressBar_Dynamic("frmSTRBeforeGeneration", objSTRGen.STR_Products.Rows.Count, "Generating STR for shop " + objSTRGen.STR_Products.Columns[num5].Caption);
						Application.DoEvents();
						int num15 = objSTRGen.STR_Products.Rows.Count - 1;
						int num16 = 0;
						while (true)
						{
							int num17 = num16;
							num7 = num15;
							if (num17 > num7)
							{
								break;
							}
							frmProgressBar_Dynamic2.PB.Value++;
							double num18 = 0.0;
							double num19 = 0.0;
							if (Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(objSTRGen.STR_Products.Rows[num16][num5], "")) > 0.0)
							{
								if (!flag)
								{
									text2 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("SELECT Prod_Item.Avg_Cost_Price, Prod_Price.product_price, Prod_Item.Product_Item_ID, Prod_Price.end_date  FROM  dbo.tblProductItem Prod_Item INNER JOIN dbo.tblDefProductPrice Prod_Price ON Prod_Item.Product_Item_ID = Prod_Price.product_item_id  Where (Prod_Item.product_item_id = ", objSTRGen.STR_Products.Rows[num16]["PrdItemID"]), ") and ( '"), Strings.Format(objSTRGen.STRDate, "dd-MMM-yy")), "' BETWEEN Prod_Price.Start_date And Prod_Price.end_date) "));
									DataRow dataRow3 = new DALReports().ReturnDataRow(text2, trans);
									if (dataRow3 != null)
									{
										num18 = Conversions.ToDouble(Interaction.IIf(Information.IsDBNull(dataRow3["Product_Price"].ToString()) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataRow3["Product_Price"].ToString(), "", TextCompare: true) == 0), 0, dataRow3["Product_Price"].ToString()));
										num19 = Conversions.ToDouble(Interaction.IIf(Information.IsDBNull(dataRow3["Avg_Cost_Price"].ToString()) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataRow3["Avg_Cost_Price"].ToString(), "", TextCompare: true) == 0), 0, dataRow3["Avg_Cost_Price"].ToString()));
									}
									else
									{
										text2 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("SELECT Prod_Item.Avg_Cost_Price, Prod_Price.product_price, Prod_Item.Product_Item_ID, Prod_Price.end_date  FROM  dbo.tblProductItem Prod_Item INNER JOIN dbo.tblDefProductPrice Prod_Price ON Prod_Item.Product_Item_ID = Prod_Price.product_item_id  Where (Prod_Item.product_item_id = ", objSTRGen.STR_Products.Rows[num16]["PrdItemID"]), ") and ( '"), Strings.Format(objSTRGen.STRDate, "dd-MMM-yy")), "' BETWEEN Prod_Price.Start_date And Prod_Price.end_date or Prod_Price.end_date is null) "));
										dataRow3 = new DALReports().ReturnDataRow(text2, trans);
										if (dataRow3 != null)
										{
											num18 = Conversions.ToDouble(Interaction.IIf(Information.IsDBNull(dataRow3["Product_Price"].ToString()) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataRow3["Product_Price"].ToString(), "", TextCompare: true) == 0), 0, dataRow3["Product_Price"].ToString()));
											num19 = Conversions.ToDouble(Interaction.IIf(Information.IsDBNull(dataRow3["Avg_Cost_Price"].ToString()) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataRow3["Avg_Cost_Price"].ToString(), "", TextCompare: true) == 0), 0, dataRow3["Avg_Cost_Price"].ToString()));
										}
									}
								}
								else
								{
									text2 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat("SELECT Prod_Item.Avg_Cost_Price, case when (Isnull(ShopPrice.Price,0)=0) then PrPrice.product_price else ShopPrice.Price End  as Product_Price, Prod_Item.Product_Item_ID FROM  dbo.tblProductItem Prod_Item Inner join tblDefproductprice PrPrice on  PrPrice.Product_item_id=Prod_Item.Product_item_id Left outer join (Select  Price, item_id from tblDefProductPriceShopBased  where Shop_id=" + Conversions.ToString(num12), ") ShopPrice ON Prod_Item.Product_Item_ID = ShopPrice.item_id "), " Where (Prod_Item.product_item_id = "), objSTRGen.STR_Products.Rows[num16]["PrdItemID"]), ") and ( '"), Strings.Format(objSTRGen.STRDate, "dd-MMM-yy")), "' BETWEEN PrPrice.Start_date And PrPrice.end_date or PrPrice.end_date is null) "));
									DataRow dataRow4 = new DALReports().ReturnDataRow(text2, trans);
									if (dataRow4 != null)
									{
										num18 = Conversions.ToDouble(Interaction.IIf(Information.IsDBNull(dataRow4["Product_Price"].ToString()) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataRow4["Product_Price"].ToString(), "", TextCompare: true) == 0), 0, dataRow4["Product_Price"].ToString()));
										num19 = Conversions.ToDouble(Interaction.IIf(Information.IsDBNull(dataRow4["Avg_Cost_Price"].ToString()) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataRow4["Avg_Cost_Price"].ToString(), "", TextCompare: true) == 0), 0, dataRow4["Avg_Cost_Price"].ToString()));
									}
								}
								bool flag2 = false;
								try
								{
									flag2 = Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("DataLogEntery"));
								}
								catch (Exception ex5)
								{
									ProjectData.SetProjectError(ex5);
									Exception ex6 = ex5;
									flag2 = false;
									ProjectData.ClearProjectError();
								}
								if (!flag2)
								{
									object left = Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat("insert into tblstritems(str_id,product_Item_id,str_quantity, Dispatch_Shop_ID , Receive_Shop_ID, product_price, cost_price  ) VALUES (" + Conversions.ToString(num13), ", "), objSTRGen.STR_Products.Rows[num16]["PrdItemID"]), ", ");
									Type typeFromHandle = typeof(Math);
									object[] array2 = new object[3];
									object[] array3 = array2;
									DataRow dataRow5 = objSTRGen.STR_Products.Rows[num16];
									DataRow dataRow6 = dataRow5;
									int columnIndex = num5;
									array3[0] = RuntimeHelpers.GetObjectValue(dataRow6[columnIndex]);
									array2[1] = global::Utility.Utility.gintQtyRound;
									array2[2] = MidpointRounding.AwayFromZero;
									object[] array4 = array2;
									object[] arguments = array4;
									bool[] array5 = new bool[3] { true, true, false };
									object right = NewLateBinding.LateGet(null, typeFromHandle, "Round", arguments, null, null, array5);
									if (array5[0])
									{
										dataRow5[columnIndex] = RuntimeHelpers.GetObjectValue(array4[0]);
									}
									if (array5[1])
									{
										global::Utility.Utility.gintQtyRound = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array4[1]), typeof(int));
									}
									text2 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(left, right), " , "), num11), " , "), num12), ", "), num18), ", "), num19), "  "), ") "));
									string commandText = text2;
									long RecrodAffected = 0L;
									SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected);
								}
								else
								{
									object left2 = Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat("insert into tblstritems(str_item_id,str_id,product_Item_id,str_quantity, Dispatch_Shop_ID , Receive_Shop_ID, product_price, cost_price, SourceShop_Exch_Rate,DestinationShop_Exch_Rate ) VALUES (" + Conversions.ToString(num16 + 1), ","), Conversions.ToString(num13)), ", "), objSTRGen.STR_Products.Rows[num16]["PrdItemID"]), ", ");
									Type typeFromHandle2 = typeof(Math);
									object[] array4 = new object[3];
									object[] array6 = array4;
									DataRow dataRow5 = objSTRGen.STR_Products.Rows[num16];
									DataRow dataRow7 = dataRow5;
									int columnIndex = num5;
									array6[0] = RuntimeHelpers.GetObjectValue(dataRow7[columnIndex]);
									array4[1] = global::Utility.Utility.gintQtyRound;
									array4[2] = MidpointRounding.AwayFromZero;
									object[] array2 = array4;
									object[] arguments2 = array2;
									bool[] array5 = new bool[3] { true, true, false };
									object right2 = NewLateBinding.LateGet(null, typeFromHandle2, "Round", arguments2, null, null, array5);
									if (array5[0])
									{
										dataRow5[columnIndex] = RuntimeHelpers.GetObjectValue(array2[0]);
									}
									if (array5[1])
									{
										global::Utility.Utility.gintQtyRound = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array2[1]), typeof(int));
									}
									text2 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(left2, right2), " , "), num11), " , "), num12), ", "), num18), ", "), num19), ","), num10), ", "), num9), " "), ") "));
									string commandText2 = text2;
									long RecrodAffected = 0L;
									SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText2, null, ref RecrodAffected);
								}
								objSTRGen.ActivityLog.SQLType = "INSERT";
								objSTRGen.ActivityLog.TableName = "tblstritems";
								objSTRGen.ActivityLog.ShopIDList = Conversions.ToString(num11) + "," + Conversions.ToString(num12);
								objSTRGen.ActivityLog.SQL = text2;
								UtilityDAL.BuildSQLLog(objSTRGen.ActivityLog, trans);
								if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Talk_Time"), "cGrate", TextCompare: true) == 0 && istalkTiemSTR)
								{
									int productITemID = Conversions.ToInteger(objSTRGen.STR_Products.Rows[num16]["PrdItemID"]);
									Type typeFromHandle3 = typeof(Math);
									object[] array4 = new object[3];
									object[] array7 = array4;
									DataRow dataRow5 = objSTRGen.STR_Products.Rows[num16];
									DataRow dataRow8 = dataRow5;
									int columnIndex = num5;
									array7[0] = RuntimeHelpers.GetObjectValue(dataRow8[columnIndex]);
									array4[1] = global::Utility.Utility.gintQtyRound;
									array4[2] = MidpointRounding.AwayFromZero;
									object[] array2 = array4;
									object[] arguments3 = array2;
									bool[] array5 = new bool[3] { true, true, false };
									object value = NewLateBinding.LateGet(null, typeFromHandle3, "Round", arguments3, null, null, array5);
									if (array5[0])
									{
										dataRow5[columnIndex] = RuntimeHelpers.GetObjectValue(array2[0]);
									}
									if (array5[1])
									{
										global::Utility.Utility.gintQtyRound = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array2[1]), typeof(int));
									}
									DataTable talkTimePins = GetTalkTimePins(productITemID, Conversions.ToInteger(value), trans);
									int count = talkTimePins.Rows.Count;
									Type typeFromHandle4 = typeof(Math);
									array4 = new object[3];
									object[] array8 = array4;
									dataRow5 = objSTRGen.STR_Products.Rows[num16];
									DataRow dataRow9 = dataRow5;
									columnIndex = num5;
									array8[0] = RuntimeHelpers.GetObjectValue(dataRow9[columnIndex]);
									array4[1] = global::Utility.Utility.gintQtyRound;
									array4[2] = MidpointRounding.AwayFromZero;
									array2 = array4;
									object[] arguments4 = array2;
									array5 = new bool[3] { true, true, false };
									object value2 = NewLateBinding.LateGet(null, typeFromHandle4, "Round", arguments4, null, null, array5);
									if (array5[0])
									{
										dataRow5[columnIndex] = RuntimeHelpers.GetObjectValue(array2[0]);
									}
									if (array5[1])
									{
										global::Utility.Utility.gintQtyRound = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array2[1]), typeof(int));
									}
									if (count < Conversions.ToInteger(value2))
									{
										throw new Exception(objSTRGen.STR_Products.Rows[num16]["PrdCode"].ToString() + " has " + Conversions.ToString(talkTimePins.Rows.Count) + " pins available.");
									}
									foreach (DataRow row in talkTimePins.Rows)
									{
										string text6 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat("Update tblTalkTimePin set sendToShopID=" + Conversions.ToString(num12), " where pin='"), row["pin"]), "' and productitemid="), row["productitemid"]), ""));
										string commandText3 = text6;
										long RecrodAffected = 0L;
										SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText3, null, ref RecrodAffected);
										text6 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("insert into [tblTalkTimePin](TalkTimePinID,DownloadTime,Active,ProductItemID,sendToShopId,Pin,serialNumber,PurchaseID,enteredDateTime,EnteredUserId,EditedUserID,Sale_id) Values(", row["TalkTimePinID"]), ",'"), Strings.Format(RuntimeHelpers.GetObjectValue(row["DownloadTime"]), "yyyy-MM-dd hh:mm:ss tt")), "','"), row["Active"]), "',"), row["ProductItemID"]), ","), num12), ",'"), row["Pin"]), "','"), row["serialNumber"]), "','"), row["PurchaseID"]), "','"), Strings.Format(RuntimeHelpers.GetObjectValue(row["enteredDateTime"]), "yyyy-MM-dd hh:mm:ss tt")), "','"), row["EnteredUserId"]), "','"), Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(row["EditedUserID"])), 0, RuntimeHelpers.GetObjectValue(row["EditedUserID"]))), "','"), Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(row["Sale_id"])), 0, RuntimeHelpers.GetObjectValue(row["Sale_id"]))), "')"));
										objSTRGen.ActivityLog.SQLType = "INSERT";
										objSTRGen.ActivityLog.TableName = "tblTalkTimePin";
										objSTRGen.ActivityLog.ShopIDList = Conversions.ToString(num12);
										objSTRGen.ActivityLog.SQL = text6;
										UtilityDAL.BuildSQLLog(objSTRGen.ActivityLog, trans);
									}
								}
							}
							else
							{
								num++;
								stringBuilder.AppendLine(objSTRGen.STR_Products.Rows[num16]["PrdCode"].ToString() + " -Name: " + objSTRGen.STR_Products.Rows[num16]["PrdName"].ToString() + " -SourceQty: " + objSTRGen.STR_Products.Rows[num16]["Source Qty"].ToString() + " -Dest Prev Bal: " + NewLateBinding.LateGet(objSTRGen.STR_Products.Rows[num16], null, "Item", new object[1] { Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(dataRow[1], "-Prev Bal") }, null, null, null).ToString());
								stringBuilder.AppendLine();
							}
							num16++;
						}
						frmProgressBar_Dynamic2.Dispose();
						bool flag3 = true;
						if (Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("STR_Auto_Process")) && ((global::Utility.Utility.IsNonReplicatedShop(Conversions.ToInteger(dataRow[0])) && global::Utility.Utility.IsNonReplicatedShop(SourcShopId)) ? true : false))
						{
							int userID = objSTRGen.ActivityLog.UserID;
							int num20 = 0;
							int num21;
							do
							{
								if (!ProcessSTR(num13, trans, userID, num20, Conversions.ToInteger(dataRow[0]), objSTRGen.STRDate))
								{
									return false;
								}
								num20++;
								num21 = num20;
								num7 = 1;
							}
							while (num21 <= num7);
							flag3 = false;
						}
						int shopID = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(objSTRGen.STR_Mode, "ManyToOne", TextCompare: true) != 0) ? SourcShopId : num11);
						bool flag4 = false;
						DataRow dataRow11 = new DALReports().ReturnDataRow("select isnull(config_value,cast(0 as bit)) as config_value from tblrcmsconfiguration where config_name ='STR_Auto_Dispatch'");
						if (dataRow11 != null)
						{
							flag4 = Conversions.ToBoolean(dataRow11[0]);
						}
						if (flag4 && flag3 && global::Utility.Utility.IsNonReplicatedShop(shopID))
						{
							int userID2 = objSTRGen.ActivityLog.UserID;
							if (!ProcessSTR(num13, trans, userID2, 0, Conversions.ToInteger(dataRow[0]), objSTRGen.STRDate))
							{
								return false;
							}
						}
					}
					num5 += 2;
				}
				if (num > 0)
				{
					if (!Directory.Exists(Application.StartupPath + "\\STR"))
					{
						Directory.CreateDirectory(Application.StartupPath + "\\STR");
					}
					StreamWriter streamWriter = new StreamWriter(Application.StartupPath + "\\STR\\STR" + text + ".txt");
					try
					{
						string fullPath = Path.GetFullPath(Application.StartupPath + "\\STR\\STR_" + text + ".txt");
						string startupPath = Application.StartupPath;
						string[] array9 = startupPath.Split('\\');
						streamWriter.Write(stringBuilder.ToString());
						streamWriter.Flush();
						streamWriter.Close();
						MessageBox.Show("Some products have been excluded from this STR due to zero STR quantity. For detail,You can check log file at " + fullPath + " in Candela installation folder", "Candela", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					}
					catch (Exception ex7)
					{
						ProjectData.SetProjectError(ex7);
						Exception ex8 = ex7;
						streamWriter.Close();
						ProjectData.ClearProjectError();
					}
				}
				return true;
			}
			catch (Exception ex9)
			{
				ProjectData.SetProjectError(ex9);
				Exception ex10 = ex9;
				if (ex10.Message.Contains("talk time"))
				{
					throw ex10;
				}
				frmProgressBar_Dynamic2.Dispose();
				throw ex10;
			}
		}
	}

	public bool ProcessSTR(int MasterSTRID, SqlTransaction trans, int LoggedUserID, int CallFor, int intShopID, DateTime dtIssueDate)
	{
		checked
		{
			try
			{
				string strSql = "SELECT     dbo.tblStrs.str_id AS [STR ID], dbo.tblStrs.str_master_id AS [Master STR ID], dbo.tblStrs.str_number AS [STR Number],  dbo.tblStrs.issue_date AS [Dispatch Date], getdate() AS [receive date], dbo.tblStrs.delivery_media AS [Delivery Media],  dbo.tblStrs.Ref_No AS [Ref No], dbo.tblStrItems.Product_Item_ID, dbo.tblStrItems.Dispatch_Shop_ID, dbo.tblStrItems.Receive_Shop_ID,  dbo.tblStrItems.str_quantity dispatch_quantity, dbo.tblStrItems.str_quantity receive_quantity, dbo.tblStrMaster.str_master_id  , dbo.tblStrItems.str_item_id FROM  dbo.tblStrs INNER JOIN  dbo.tblStrItems ON dbo.tblStrs.str_id = dbo.tblStrItems.str_id INNER JOIN  dbo.tblStrMaster ON dbo.tblStrs.str_master_id = dbo.tblStrMaster.str_master_id  Where tblStrs.Str_ID = " + Conversions.ToString(MasterSTRID);
				DataTable dataTable = new DALReports().GetDataTable(strSql, trans);
				STRProcessDAL_1 sTRProcessDAL_ = new STRProcessDAL_1();
				List<STRProcess> list = new List<STRProcess>();
				int num = dataTable.Rows.Count - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					STRProcess sTRProcess = new STRProcess();
					STRProcess sTRProcess2 = sTRProcess;
					sTRProcess2.ProductItemId = dataTable.Rows[num2]["Product_Item_ID"].ToString();
					sTRProcess2.STRID = dataTable.Rows[num2]["str_item_id"].ToString();
					sTRProcess2.CartoonNumber = "";
					if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataTable.Rows[num2]["Dispatch_Quantity"].ToString(), "", TextCompare: true) == 0) | Information.IsDBNull(dataTable.Rows[num2]["Dispatch_Quantity"].ToString()))
					{
						sTRProcess2.DispatchQty = 0.0;
					}
					else
					{
						sTRProcess2.DispatchQty = Conversions.ToDouble(dataTable.Rows[num2]["Dispatch_Quantity"].ToString());
					}
					sTRProcess2.DispatchShopId = dataTable.Rows[num2]["Dispatch_Shop_ID"].ToString();
					if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataTable.Rows[num2]["Receive_Quantity"].ToString(), "", TextCompare: true) == 0) | Information.IsDBNull(dataTable.Rows[num2]["Receive_Quantity"].ToString()))
					{
						sTRProcess2.ReceiveQty = 0.0;
					}
					else
					{
						sTRProcess2.ReceiveQty = Conversions.ToDouble(dataTable.Rows[num2]["Receive_Quantity"].ToString());
					}
					sTRProcess2.ReceiveShopId = dataTable.Rows[num2]["Receive_Shop_ID"].ToString();
					if (num2 == 0)
					{
						sTRProcess2.CurrentUserID = LoggedUserID;
						sTRProcess2.StrMasterID = Conversions.ToString(MasterSTRID);
						sTRProcess2.DispatchedDate = Conversions.ToDate(dataTable.Rows[num2]["Dispatch Date"].ToString());
						sTRProcess2.DispatchStatus = "Dispatched";
						sTRProcess2.DeliveryMode = dataTable.Rows[num2]["Delivery Media"].ToString();
						sTRProcess2.RefNumber = dataTable.Rows[num2]["Ref No"].ToString();
						sTRProcess2.ReceiveDate = Conversions.ToDate(dataTable.Rows[num2]["Receive Date"].ToString());
						sTRProcess2.ReceiptStatus = "Received";
					}
					sTRProcess2.ActivityLog.UserID = global::Utility.Utility.gobjUserID;
					sTRProcess2.ActivityLog.ScreenTitle = "Shop Configurations";
					sTRProcess2.ActivityLog.LogGroup = "Utilities > Setup & Configuration";
					sTRProcess2.ActivityLog.Source = "Shop Configurations";
					sTRProcess2 = null;
					list.Add(sTRProcess);
					num2++;
				}
				string strSTR_Status = ((CallFor != 0) ? "Receive" : "Dispatch");
				if (!sTRProcessDAL_.DispatchUpdate(list, strSTR_Status, intShopID, dtIssueDate, null, trans, isAuto: true))
				{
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
	/// <param name="objSetProductStatus"></param>
	/// <returns></returns>
	/// <remarks></remarks>
	public bool Update(SetProductStatus objSetProductStatus)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string[] array = objSetProductStatus.ProductList.Split(',');
			foreach (string text in array)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, "", TextCompare: true) != 0)
				{
					string text2 = "update tblDefProducts set status= " + Conversions.ToString(objSetProductStatus.Status) + " where product_id = " + text;
					long RecrodAffected = 0L;
					Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, text2, null, ref RecrodAffected));
					objSetProductStatus.ActivityLog.SQLType = "UPDATE";
					objSetProductStatus.ActivityLog.TableName = "TblDefProducts";
					objSetProductStatus.ActivityLog.SQL = text2;
					UtilityDAL.BuildSQLLog(objSetProductStatus.ActivityLog, sqlTransaction);
				}
			}
			objSetProductStatus.ActivityLog.FormAction = "Update";
			UtilityDAL.BuildActivityLog(objSetProductStatus.ActivityLog, sqlTransaction);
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
		try
		{
			string selectCommandText = " SELECT tblDefProducts.product_id as [Product Id], '' as [Sr No], tblDefProducts.Product_number as [Product Code], tblDefProducts.item_name as [Product Name],  CASE tblDefProducts.status WHEN '0' THEN 'In-Active' ELSE 'Active' END as [Status], convert (bit, 0) as [Active DeActive]   FROM tblDefLineItems INNER JOIN tblDefProducts ON tblDefLineItems.line_item_id = tblDefProducts.line_item_id " + strCondition;
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable(global::Utility.Utility.EnumHashTableKeyConstants.GetCityList.ToString());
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

	public DataTable FillSTRGenerationGrid(DataTable dtPrd, DataTable dtShop, int intSourceShopID, string IncludeSourceQty = "")
	{
		checked
		{
			try
			{
				DataTable dataTable = new DataTable();
				dataTable = dtPrd.Clone();
				DataColumn dataColumn = new DataColumn();
				dataColumn.DataType = typeof(double);
				if (!dataTable.Columns.Contains("Source Qty"))
				{
					dataColumn.ColumnName = "Source Qty";
					dataTable.Columns.Add(dataColumn);
				}
				int num = dtShop.Rows.Count - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					DataColumn dataColumn2 = new DataColumn();
					dataColumn2.DataType = typeof(int);
					DataColumn dataColumn3 = new DataColumn();
					dataColumn3.DataType = typeof(double);
					DataColumn dataColumn4 = new DataColumn();
					dataColumn4.DataType = typeof(double);
					if (!dataTable.Columns.Contains(dtShop.Rows[num2]["ShopCode"].ToString()))
					{
						dataColumn3.ColumnName = dtShop.Rows[num2]["ShopCode"].ToString();
						dataTable.Columns.Add(dataColumn3);
					}
					if (!dataTable.Columns.Contains(dtShop.Rows[num2]["ShopCode"].ToString() + "-Prev Bal"))
					{
						dataColumn4.ColumnName = dtShop.Rows[num2]["ShopCode"].ToString() + "-Prev Bal";
						dataTable.Columns.Add(dataColumn4);
					}
					num2++;
				}
				DataColumn dataColumn5 = new DataColumn();
				DataColumn dataColumn6 = new DataColumn();
				dataColumn5.DataType = typeof(double);
				dataColumn6.DataType = typeof(double);
				dataColumn5.ColumnName = "Total Order Qty";
				dataColumn6.ColumnName = "Src.Bal Qty";
				if (!dataTable.Columns.Contains("Total Order Qty"))
				{
					dataTable.Columns.Add(dataColumn5);
				}
				if (!dataTable.Columns.Contains("Src.Bal Qty"))
				{
					dataTable.Columns.Add(dataColumn6);
				}
				STROneToOneDAL sTROneToOneDAL = new STROneToOneDAL();
				int num5 = dtPrd.Rows.Count - 1;
				int num6 = 0;
				while (true)
				{
					int num7 = num6;
					int num4 = num5;
					if (num7 > num4)
					{
						break;
					}
					double num8 = 0.0;
					double num9 = 0.0;
					int num10 = dtShop.Rows.Count - 1;
					int num11 = 0;
					while (true)
					{
						int num12 = num11;
						num4 = num10;
						if (num12 > num4)
						{
							break;
						}
						double num13 = 0.0;
						double num14 = 0.0;
						STROneToOne sTROneToOne = new STROneToOne();
						sTROneToOne.FromShopID = intSourceShopID;
						sTROneToOne.Product_Item_ID = Conversions.ToInteger(dtPrd.Rows[num6]["PrdItemID"].ToString());
						DataRow dataRow = dataTable.NewRow();
						dataRow["Sr No"] = RuntimeHelpers.GetObjectValue(dtPrd.Rows[num6]["Sr No"]);
						dataRow["PrdItemID"] = RuntimeHelpers.GetObjectValue(dtPrd.Rows[num6]["PrdItemID"]);
						dataRow["PrdCode"] = RuntimeHelpers.GetObjectValue(dtPrd.Rows[num6]["PrdCode"]);
						dataRow["PrdName"] = RuntimeHelpers.GetObjectValue(dtPrd.Rows[num6]["PrdName"]);
						dataRow["ColorID"] = RuntimeHelpers.GetObjectValue(dtPrd.Rows[num6]["ColorID"]);
						dataRow["ColorCode"] = RuntimeHelpers.GetObjectValue(dtPrd.Rows[num6]["ColorCode"]);
						dataRow["ColorName"] = RuntimeHelpers.GetObjectValue(dtPrd.Rows[num6]["ColorName"]);
						dataRow["SizeID"] = RuntimeHelpers.GetObjectValue(dtPrd.Rows[num6]["SizeID"]);
						dataRow["SizeCode"] = RuntimeHelpers.GetObjectValue(dtPrd.Rows[num6]["SizeCode"]);
						dataRow["SizeName"] = RuntimeHelpers.GetObjectValue(dtPrd.Rows[num6]["SizeName"]);
						if (Strings.Len(IncludeSourceQty) > 0)
						{
							num13 = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(IncludeSourceQty, "True", TextCompare: true) != 0) ? sTROneToOneDAL.GetShopProductQtyCrnt(sTROneToOne) : sTROneToOneDAL.SingleShopOrderedQty(sTROneToOne));
						}
						dataRow["Source Qty"] = num13;
						NewLateBinding.LateSet(dataRow, null, "Item", new object[2]
						{
							RuntimeHelpers.GetObjectValue(dtShop.Rows[num11]["ShopCode"]),
							RuntimeHelpers.GetObjectValue(dtPrd.Rows[num6]["StrQty"])
						}, null, null);
						num8 = Conversions.ToDouble(dtPrd.Rows[num6]["StrQty"]);
						num9 = num13 - num8;
						dataTable.Rows.Add(dataRow);
						num11++;
					}
					dataTable.Rows[num6]["Total Order Qty"] = num8;
					dataTable.Rows[num6]["Src.Bal Qty"] = num9;
					num6++;
				}
				return SetZeroToBlockProduct(dataTable, dtShop);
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

	public DataTable FillSTRShopGrid(DataTable DestShop, string strPriority = "")
	{
		DataTable dataTable = new DataTable();
		checked
		{
			int num = DestShop.Rows.Count - 1;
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
				text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text + ",", DestShop.Rows[num2]["ShopID"]));
				num2++;
			}
			text = Strings.Mid(text, 2, Strings.Len(text));
			string text2;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strPriority, "", TextCompare: true) != 0)
			{
				text2 = "SELECT tblDefShops.shop_id, tblDefShops.shop_name, '...' AS Expr1, '' AS Expr2 FROM  tblDefShops INNER JOIN tblDefShopPriorityTemplate ON tblDefShops.shop_id = tblDefShopPriorityTemplate.shop_id";
				text2 = text2 + " WHERE (tblDefShops.shop_id IN (" + text + ")) AND (tblDefShopPriorityTemplate.template_name = '" + strPriority + "')";
				text2 += " ORDER BY tblDefShopPriorityTemplate.shop_priority, tblDefShops.shop_name";
			}
			else
			{
				text2 = "SELECT shop_id, shop_name, 6 as Media, '' as Comments  FROM tblDefShops  WHERE (shop_id IN (" + text + ")) ORDER BY sort_order, shop_name";
			}
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(text2, SQLHelper.CON_STR);
			sqlDataAdapter.Fill(dataTable);
			return dataTable;
		}
	}

	public DataTable FillSTRDeliveryMedia()
	{
		DataTable dataTable = new DataTable();
		string selectCommandText = " SELECT cboID AS [MediaID], " + global::Utility.Utility.gstrInputLanguage + "  AS [Media]  FROM         cboTableCollection  where cboTableName = 'cboDeliveryMedia' ORDER BY [Media]";
		SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
		sqlDataAdapter.Fill(dataTable);
		return dataTable;
	}

	public bool IsBlockedProduct(int ShopID, long ProductItemID)
	{
		bool flag = false;
		DataTable dataTable = new DataTable();
		string selectCommandText = "Select Shop_ID from tblProductsBlocked WHERE Shop_ID = " + Conversions.ToString(ShopID) + " AND Product_Item_ID = " + Conversions.ToString(ProductItemID);
		SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
		sqlDataAdapter.Fill(dataTable);
		if (dataTable.Rows.Count > 0)
		{
			return true;
		}
		string strSql = "select  config_value from tblShopConfiguration where    config_name ='Shop_Line_Items' and shop_id = " + Conversions.ToString(ShopID);
		DataRow dataRow = new DALReports().ReturnDataRow(strSql);
		DataTable dataTable2 = new DataTable();
		string text = default(string);
		if (dataRow != null && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataRow[0].ToString(), "0", TextCompare: true) != 0)
		{
			text = "declare @str nvarchar(2000)";
			text += " declare @lineitem nvarchar(200)";
			text = text + " select @lineitem =  config_value from tblShopConfiguration where  shop_id=" + Conversions.ToString(ShopID) + " and config_name ='Shop_Line_Items'";
			text = text + "    set @str = 'select " + Conversions.ToString(ShopID) + " from tblproductitem pt inner join tbldefproducts p on p.product_id = pt.product_id";
			text = text + " where p.line_item_id not in ('+ @lineitem +' ) and Product_Item_ID =  " + Conversions.ToString(ProductItemID) + "'";
			text += " execute sp_executesql @str";
		}
		if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, "", TextCompare: true) == 0)
		{
			text = "Select 0";
		}
		SqlDataAdapter sqlDataAdapter2 = new SqlDataAdapter(text, SQLHelper.CON_STR);
		sqlDataAdapter2.Fill(dataTable2);
		if (dataTable2.Rows.Count > 0 && Conversions.ToDouble(dataTable2.Rows[0][0].ToString()) > 0.0)
		{
			return true;
		}
		return false;
	}

	public DataTable SetZeroToBlockProduct(DataTable dtPrd, DataTable dtShop)
	{
		DataTable dataTable = new DataTable();
		string strSql = "select * from dbo.sysobjects where id = object_id(N'[dbo].[tblTempShopBaseLineItemsBlock]') and OBJECTPROPERTY(id, N'IsUserTable') = 1 ";
		DataRow dataRow = new DALReports().ReturnDataRow(strSql);
		if (dataRow == null)
		{
			strSql = "    CREATE TABLE [dbo].[tblTempShopBaseLineItemsBlock] (";
			strSql += "    [Product_Item_ID] [Int] Not NULL ,";
			strSql += "    [Shop_ID] [Int] Not NULL, ";
			strSql += "    Primary key ([Product_Item_ID],[Shop_ID]))  ";
			Convert.ToInt16(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, strSql, null)));
		}
		else
		{
			strSql = "if exists(select * from dbo.sysobjects where id = object_id(N'[dbo].[tblTempShopBaseLineItemsBlock]') and OBJECTPROPERTY(id, N'IsUserTable') = 1)   Begin DELETE FROM tblTempShopBaseLineItemsBlock end   ";
			Convert.ToInt16(SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSql, null));
		}
		string strSql2 = "Select count(*) from tblProductsBlocked";
		DataRow dataRow2 = new DALReports().ReturnDataRow(strSql2);
		string strSql3 = "select  config_value from tblShopConfiguration where    config_name ='Shop_Line_Items'";
		DataRow dataRow3 = new DALReports().ReturnDataRow(strSql3);
		DataRow dataRow4 = default(DataRow);
		if (dataRow3 != null && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataRow3[0].ToString(), "0", TextCompare: true) != 0)
		{
			strSql3 = "declare @str nvarchar(2000)";
			strSql3 += " declare @lineitem nvarchar(200)";
			strSql3 += " select @lineitem =  config_value from tblShopConfiguration where    config_name ='Shop_Line_Items'";
			strSql3 += "  set @str = 'select count(*) from tblproductitem pt inner join tbldefproducts p on p.product_id = pt.product_id";
			strSql3 += " where p.line_item_id not in ('+ @lineitem +' ) '";
			strSql3 += " execute sp_executesql @str";
			dataRow4 = new DALReports().ReturnDataRow(strSql3);
		}
		if (dataRow4 == null)
		{
			dataRow4 = new DALReports().ReturnDataRow("Select 0");
		}
		if ((Conversion.Val(dataRow2[0].ToString()) <= 0.0 && Conversion.Val(dataRow4[0].ToString()) <= 0.0) ? true : false)
		{
			return dtPrd;
		}
		if (dataRow4 != null && !(Conversion.Val(dataRow4[0].ToString()) > 0.0))
		{
			strSql = "if exists(select * from dbo.sysobjects where id = object_id(N'[dbo].[tblTempShopBaseLineItemsBlock]') and OBJECTPROPERTY(id, N'IsUserTable') = 1)   Begin DELETE FROM tblTempShopBaseLineItemsBlock end   ";
			Convert.ToInt16(SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSql, null));
		}
		strSql2 = "";
		checked
		{
			int num = dtPrd.Columns.Count - 3;
			int num2 = 12;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 > num4)
				{
					break;
				}
				DataRow dataRow5 = dtShop.Rows.Find(dtPrd.Columns[num2].Caption);
				if (dataRow5 != null)
				{
					if (Conversion.Val(dataRow4[0].ToString()) > 0.0)
					{
						string strSql4 = " select config_value from tblShopConfiguration where  shop_id=" + Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(dataRow5[0]))) + " and config_name ='Shop_Line_Items'";
						DataRow dataRow6 = new DALReports().ReturnDataRow(strSql4);
						if (dataRow6 != null && ((Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(dataRow6[0], "0", TextCompare: true) && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(dataRow6[0], "", TextCompare: true)) ? true : false))
						{
							strSql4 = "declare @str nvarchar(2000)";
							strSql4 += " declare @lineitem nvarchar(200)";
							strSql4 = strSql4 + "    set @str = ' Insert into tblTempShopBaseLineItemsBlock  select pt.product_item_id, " + Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(dataRow5[0]))) + " from tblproductitem pt inner join tbldefproducts p on p.product_id = pt.product_id";
							strSql4 = strSql4 + " where p.line_item_id not in (" + dataRow6[0].ToString() + "  ) '";
							strSql4 += " execute sp_executesql @str";
							Convert.ToInt16(SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSql4, null));
						}
					}
					strSql2 = "Select  shop_id,product_item_id  from tblProductsBlocked where shop_id =" + Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(dataRow5[0]))) + "  Union  select shop_id,product_item_id from tblTempShopBaseLineItemsBlock where shop_id = " + Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(dataRow5[0]))) + "";
					DataTable dataTable2 = new DALReports().GetDataTable(strSql2);
					if (dataTable2 != null && !(Conversion.Val(dataTable2.Rows.Count) <= 0.0))
					{
						int num5 = dataTable2.Rows.Count - 1;
						int num6 = 0;
						while (true)
						{
							int num7 = num6;
							num4 = num5;
							if (num7 > num4)
							{
								break;
							}
							DataRow[] array = dtPrd.Select("PrdItemId =" + Conversions.ToString(Conversion.Val(dataTable2.Rows[num6][1].ToString())));
							if (array.Length > 0)
							{
								DataRow[] array2 = array;
								foreach (DataRow dataRow7 in array2)
								{
									dataRow7["Total Order Qty"] = Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(dataRow7["Total Order Qty"], "")) - Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(dataRow7[num2], ""));
									dataRow7["Src.Bal Qty"] = Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(dataRow7["Source Qty"], "")) - Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(dataRow7["Total Order Qty"], ""));
									dataRow7[num2] = 0;
									dataRow7["Product_pic"] = Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(dataRow7["PrdName"], " - Shop:"), dataRow5[1]);
								}
							}
							num6++;
						}
					}
				}
				num2 += 2;
			}
			Application.DoEvents();
			Application.DoEvents();
			return dtPrd;
		}
	}

	public int proPhysicalInvWastageID()
	{
		try
		{
			int result = 0;
			string commandText = "select wastage_id from tblDefWastages where field_name ='PhyInv Wastage'";
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader.HasRows)
				{
					while (sqlDataReader.Read())
					{
						result = Conversions.ToInteger(sqlDataReader["wastage_id"]);
					}
				}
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

	public double GetSourceShopExchRate(int Shop_ID)
	{
		string empty = string.Empty;
		double result = 1.0;
		DataTable dataTable = new DataTable();
		try
		{
			empty = "select tblCurrencyRates.Exchange_Rate from tblCurrencyRates  inner join tblShopConfiguration on tblCurrencyRates.Currency_ID = tblShopConfiguration.Config_Value   where tblCurrencyRates.End_Date is null and tblShopConfiguration.Config_name = 'Shop_Default_Currency'  and shop_id = " + Conversions.ToString(Shop_ID) + " ";
			dataTable = new DALReports().GetDataTable(empty);
			if (dataTable.Rows.Count > 0)
			{
				result = Conversions.ToDouble(dataTable.Rows[0][0]);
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

	public DataTable GetDestShopExchRate(ref DataTable dtDestShop)
	{
		string empty = string.Empty;
		DataTable dataTable = new DataTable();
		try
		{
			string text = string.Empty;
			foreach (DataRow row in dtDestShop.Rows)
			{
				text = text + "," + row["ShopID"].ToString();
			}
			text = Strings.Mid(text, 2, text.Length);
			empty = "select tblCurrencyRates.Exchange_Rate,tblShopConfiguration.Shop_ID from tblCurrencyRates  inner join tblShopConfiguration on tblCurrencyRates.Currency_ID = tblShopConfiguration.Config_Value   where tblCurrencyRates.End_Date is null and tblShopConfiguration.Config_name = 'Shop_Default_Currency'  and shop_id in ( " + text + " ) ";
			return new DALReports().GetDataTable(empty);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public DataTable GetPurchConvFactor()
	{
		try
		{
			string empty = string.Empty;
			empty = "select CASE WHEN (Pur_Con_factor IS NULL OR Pur_Con_factor = 0 ) THEN 1 ELSE Pur_Con_factor END Pur_Con_factor, Product_Item_ID  from tblDefProducts  inner join tblProductItem on tbldefProducts.Product_ID = tblProductItem.Product_ID  where isnull(Pur_Con_factor,1) > 1";
			return new DALReports().GetDataTable(empty);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public bool AddDAtaLogForSelectedStrNumber(string strID, int DispatchedshopId, int ReceivedshopId, bool DispathShopReplicatedBit, bool ReceiveShopReplicatedBit, int strMasterID, bool chkDispatched, bool chkInsertDatalog)
	{
		Model.strBeforeGeneration strBeforeGeneration2 = new Model.strBeforeGeneration();
		string empty = string.Empty;
		string empty2 = string.Empty;
		string sQL = string.Empty;
		DataTable dataTable3;
		try
		{
			if (!chkInsertDatalog)
			{
				goto IL_00b8;
			}
			string strSql = "  select   'if not exists ( select * from tblstrmaster where str_master_id  =  " + strMasterID + " )   begin  insert into tblstrmaster (str_master_id,str_name,src_dest_shop_id,str_date,transfer_mode,Include_Ordered_Qty )   values ( ' +  convert ( varchar (30) ,str_master_id)   + '  , ''' + isnull(convert ( varchar (100) , str_name ),'') + ''' , '''+ isnull(convert ( varchar (30) , src_dest_shop_id ),0 )   + ''' , ''' + isnull(convert ( varchar (30) , str_date ),'') + ''', ''' + isnull(convert ( varchar (30) , transfer_mode),'') + ''' , ''' + isnull (convert ( varchar (30) ,Include_Ordered_Qty),0) + ''' )   End '  from tblstrmaster where str_master_id  =  " + strMasterID + " ";
			DataTable dataTable = new DALReports().GetDataTable(strSql);
			if (dataTable.Rows.Count > 0)
			{
				sQL = dataTable.Rows[0][0].ToString();
				goto IL_00b8;
			}
			goto end_IL_001d;
			IL_00b8:
			if (chkInsertDatalog)
			{
				strSql = "select   'if not exists ( select * from tblstrs where  str_id  in ( " + strID + " )   )  begin  insert into tblstrs ( str_id,str_number,str_status,issue_user_id,issue_date,str_mode,dispatch_date,dispatch_shop_id,dispatch_user_id,dispatch_status,  receive_date,receive_shop_id,receive_user_id,receive_status ,delivery_media,comments ,Dispatch_Delivery_Media ,Ref_No ,str_master_id ,Dispatch_Time, Receive_Time, SyncDate,Str_Request_ID)  values ( ' + Convert( varchar(30), str_id) + ' , ' + convert( varchar(30),  str_number) + ' , ''' + isnull (convert ( varchar (40) ,  str_status ),'') + ''' , ''' + isnull (convert( varchar(30), issue_user_id),0) + ''' , ''' + isnull (convert (varchar(30),  issue_date),'') + ''' , ''' + isnull(convert( varchar( 21) , str_mode),'') + ''' , '''  + isnull (convert ( varchar(30) ,dispatch_date ), '' ) + ''' , ''' + isnull ( convert ( varchar(10) , dispatch_shop_id ), '')  + ''' , ''' +  isnull (convert ( varchar (10) , dispatch_user_id ),0)  + ''' , ''' + isnull (convert ( varchar(41), dispatch_status ),'') + ''' , ''' + isnull (convert ( varchar(30), receive_date),'') + ''' , ''' + isnull (convert ( varchar(10) , receive_shop_id),0) + ''' , '''  + isnull (convert ( varchar(30), receive_user_id ),0) + ''', '''+ isnull (convert ( varchar (41 ) , receive_status ),'') + ''' , ''' + isnull (convert( varchar(100) , delivery_media ),'') + ''' , '''    + isnull (convert ( varchar (500) , Replace(Comments, '''', '''''') ),'') +''' , ''' + isnull (convert ( varchar (100) , Dispatch_Delivery_Media ),'') + '''  , ''' +  isnull (convert ( varchar (100) , Ref_No) , '') + ''' , ''' + convert ( varchar (10), str_master_id) +''' , ''' + isnull (convert (varchar(30),  Dispatch_Time),'') + ''' , ''' + isnull (convert (varchar(30),  Receive_Time),'') + ''' , ''' + isnull (convert (varchar(30),  SyncDate),'') + ''', ''' + isnull (convert ( varchar(10) , receive_shop_id),0) + ''' )  End '  from tblstrs where str_id  in  ( " + strID + "    ) ";
			}
			else if (!chkDispatched)
			{
				strSql = "select 'Update tblSTRs SET  dispatch_date =''' + isnull (Convert ( varchar(100) ,  dispatch_date ),'') + ''' ,  dispatch_user_ID = '''+ isnull (convert ( varchar (10) , dispatch_user_ID), 0 )  +''', dispatch_status = '''+ convert ( varchar (25) , dispatch_status) +''',  dispatch_delivery_media = ''' + isnull( convert ( varchar(10), dispatch_delivery_media ), '' )  + ''' ,  Ref_No = ''' + isnull (convert ( varchar(200), Ref_No ), '' )  + ''' ,  Dispatch_Time = ''' + isnull(convert ( varchar(30), Dispatch_Time ),'')  + ''' WHERE Str_ID = ' + convert( varchar(15) , str_id )  from tblstrs";
				strSql = strSql + " where str_id  in  ( " + strID + "    ) ";
			}
			else
			{
				strSql = "select 'Update tblSTRs SET  STR_Status =''' + Convert ( varchar(40) ,  STR_Status ) + ''' ,  Dispatch_Date = '''+ isnull(convert ( varchar (30) , Dispatch_Date),'') +''', dispatch_status = '''+ convert ( varchar (40) , dispatch_status) +''',  Receive_Date = ''' + isnull(convert ( varchar(30), Receive_Date ),'')  + ''' ,  Receive_Status = ''' + convert ( varchar(40), Receive_Status )  + ''',  Comments = ''' + isnull (convert ( varchar(500), Comments ), '')  + ''' ,  Dispatch_Time = ''' + isnull(convert ( varchar(30), Dispatch_Time ),'')  + ''',  Receive_Time = ''' + isnull(convert ( varchar(30), Receive_Time ),'')  + ''',  SyncDate = ''' + isnull(convert ( varchar(30), SyncDate ),'') + '''  WHERE Str_ID = ' + convert( varchar(15) , str_id )  from tblstrs  ";
				strSql = strSql + " where str_id  in  (   " + strID + "     ) ";
			}
			DataTable dataTable2 = new DALReports().GetDataTable(strSql);
			if (dataTable2.Rows.Count > 0)
			{
				empty = dataTable2.Rows[0][0].ToString();
				strSql = (chkInsertDatalog ? (" SELECT   'if not exists ( select * from tblstritems where  str_id  in ( " + strID + " )  and str_item_id =   ''' +  Convert ( varchar(100) , str_item_id ) + '''     )  begin  insert into tblstritems(str_item_id,str_id,product_Item_id ,Carton_no , net_dispatch_qty , RECEIVE_quantity ,str_quantity ,dispatch_quantity , Dispatch_Shop_ID , Receive_Shop_ID, product_price, cost_price, SourceShop_Exch_Rate,DestinationShop_Exch_Rate ) VALUES   ( ' + Convert ( varchar(100) ,str_item_id) + ' , ' +  Convert ( varchar(100) ,str_id) + ' , ' + Convert ( varchar(100) ,product_Item_id ) + ' , ''' +  isnull(Convert ( varchar(100) , Carton_no),'') + ''',' +  isnull(Convert ( varchar(100) , net_dispatch_qty ),0) + ',' +  isnull(Convert ( varchar(100) , RECEIVE_quantity),0) + ', ' +  isnull(Convert ( varchar(100) , str_quantity),0) + ' ,' +  isnull(Convert ( varchar(100) , dispatch_quantity),0) + ' , '  +  Convert ( varchar(100) ,Dispatch_Shop_ID) + ' , ' +   Convert ( varchar(100) ,Receive_Shop_ID) + ' , ' +  isnull(Convert ( varchar(100) ,product_price),0) + ' , ' +  isnull(Convert ( varchar(100) ,cost_price),0) + ' , ' +   Convert ( varchar(100) ,SourceShop_Exch_Rate) + ', ' + Convert ( varchar(100) ,DestinationShop_Exch_Rate) + ' )  End '  FROM   tblSTRitems where  str_id  in (  " + strID + "   ) ") : (chkDispatched ? (" SELECT CASE WHEN str_quantity  is null THEN  'if not exists ( select * from tblstritems where STR_QUANTITY IS NULL AND  str_id  in (    " + strID + "    )  and str_item_id =   ''' +  Convert ( varchar(100) , str_item_id ) + '''   )  begin  insert into tblstritems(str_item_id,str_id,product_Item_id,RECEIVE_quantity , Dispatch_Shop_ID , Receive_Shop_ID, product_price, cost_price, SourceShop_Exch_Rate,DestinationShop_Exch_Rate ) VALUES   ( ' + Convert ( varchar(100) ,str_item_id) + ' , ' +  Convert ( varchar(100) ,str_id) + ' , ' + Convert ( varchar(100) ,product_Item_id ) + ' ,' +  isnull(Convert ( varchar(100) , RECEIVE_quantity ),0) + ', '  +  Convert ( varchar(100) ,Dispatch_Shop_ID) + ' , ' +   Convert ( varchar(100) ,Receive_Shop_ID) + ' , ' +  isnull(Convert ( varchar(100) ,product_price),0) + ' , ' +  isnull(Convert ( varchar(100) ,cost_price),0) + ' , ' +   Convert ( varchar(100) ,SourceShop_Exch_Rate) + ', ' + Convert ( varchar(100) ,DestinationShop_Exch_Rate) + ' )  End else   BEGIN  update tblSTRitems SET RECEIVE_quantity   =''' +  isnull(Convert ( varchar(100) , RECEIVE_quantity ),0) + ''' where str_id  in (   " + strID + "   )  and  str_item_id =   ''' +  Convert ( varchar(100) , str_item_id ) + '''  End '  ELSE   'update tblSTRitems SET RECEIVE_quantity    =''' +  isnull(Convert ( varchar(100) , RECEIVE_quantity ),0) + ''' where str_id  in (  " + strID + " ) and  str_item_id =   ''' +  Convert ( varchar(100) , str_item_id ) + '''  '    End  FROM   tblSTRitems where  str_id  in (  " + strID + "    ) ") : (" SELECT CASE WHEN str_quantity  is null THEN  'if not exists ( select * from tblstritems where STR_QUANTITY IS NULL AND  str_id  in (  " + strID + "      ) and str_item_id =   ''' +  Convert ( varchar(100) , str_item_id ) + '''    )  begin  insert into tblstritems(str_item_id,str_id,product_Item_id, carton_no, net_dispatch_qty , dispatch_quantity , Dispatch_Shop_ID , Receive_Shop_ID, product_price, cost_price, SourceShop_Exch_Rate,DestinationShop_Exch_Rate ) VALUES   ( ' + Convert ( varchar(100) ,str_item_id) + ' , ' +  Convert ( varchar(100) ,str_id) + ' , ' + Convert ( varchar(100) ,product_Item_id ) + ' ,''' +  isnull(Convert ( varchar(100) , Carton_no),'') + ''',' +  isnull(Convert ( varchar(100) , net_dispatch_qty ),0) + ' ,' +  isnull(Convert ( varchar(100) , dispatch_quantity),0) + ' , '  +  Convert ( varchar(100) ,Dispatch_Shop_ID) + ' , ' +   Convert ( varchar(100) ,Receive_Shop_ID) + ' , ' +  isnull(Convert ( varchar(100) ,product_price),0) + ' , ' +  isnull(Convert ( varchar(100) ,cost_price),0) + ' , ' +   Convert ( varchar(100) ,SourceShop_Exch_Rate) + ', ' + Convert ( varchar(100) ,DestinationShop_Exch_Rate) + ' )  End else  BEGIN  update tblSTRitems SET dispatch_quantity   =''' +  isnull(Convert ( varchar(100) , dispatch_quantity),0) + ''', carton_no   =''' +  isnull(Convert ( varchar(100) , carton_no),'') + ''', net_dispatch_qty   =''' +  isnull(Convert ( varchar(100) , net_dispatch_qty),0) + ''' where str_id  in ( " + strID + "  ) and  str_item_id =   ''' +  Convert ( varchar(100) , str_item_id ) + '''   End '  ELSE   'update tblSTRitems SET dispatch_quantity   =''' +  isnull(Convert ( varchar(100) , dispatch_quantity),0) + ''' , carton_no =''' +  isnull(Convert ( varchar(100) , carton_no),'') + ''', net_dispatch_qty   =''' +  isnull(Convert ( varchar(100) , net_dispatch_qty),0) + ''' where str_id  in ( " + strID + "  ) and  str_item_id =   ''' +  Convert ( varchar(100) , str_item_id ) + ''' '    End  FROM   tblSTRitems where  str_id  in (  " + strID + "   ) ")));
				dataTable3 = new DALReports().GetDataTable(strSql);
				goto IL_02c3;
			}
			end_IL_001d:;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		bool result = default(bool);
		return result;
		IL_02c3:
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			if (!chkDispatched)
			{
				empty2 = "Update tbldefshops set isReplecatedshop = '" + ReceiveShopReplicatedBit + "' where shop_id = " + Conversions.ToString(ReceivedshopId);
				strBeforeGeneration2.ActivityLog.ShopIDList = Conversions.ToString(DispatchedshopId);
			}
			else
			{
				empty2 = "Update tbldefshops set isReplecatedshop= '" + DispathShopReplicatedBit + "' where shop_id = " + Conversions.ToString(DispatchedshopId);
				strBeforeGeneration2.ActivityLog.ShopIDList = Conversions.ToString(ReceivedshopId);
			}
			strBeforeGeneration2.ActivityLog.SQLType = "Update";
			strBeforeGeneration2.ActivityLog.TableName = "TBLDEFSHOPS";
			strBeforeGeneration2.ActivityLog.SQL = empty2;
			UtilityDAL.BuildSQLLog(strBeforeGeneration2.ActivityLog, sqlTransaction);
			if (chkInsertDatalog)
			{
				strBeforeGeneration2.ActivityLog.SQLType = "INSERT";
				strBeforeGeneration2.ActivityLog.TableName = "TBLSTRMASTER";
				strBeforeGeneration2.ActivityLog.SQL = sQL;
				strBeforeGeneration2.ActivityLog.ShopIDList = Conversions.ToString(Interaction.IIf(!chkDispatched, ReceivedshopId, DispatchedshopId));
				UtilityDAL.BuildSQLLog(strBeforeGeneration2.ActivityLog, sqlTransaction);
			}
			strBeforeGeneration2.ActivityLog.SQLType = Conversions.ToString(Interaction.IIf(chkInsertDatalog, "INSERT", "UPDATE"));
			strBeforeGeneration2.ActivityLog.TableName = "TBLSTRS";
			strBeforeGeneration2.ActivityLog.SQL = empty;
			strBeforeGeneration2.ActivityLog.ShopIDList = Conversions.ToString(Interaction.IIf(!chkDispatched, ReceivedshopId, DispatchedshopId));
			UtilityDAL.BuildSQLLog(strBeforeGeneration2.ActivityLog, sqlTransaction);
			foreach (DataRow row in dataTable3.Rows)
			{
				strBeforeGeneration2.ActivityLog.SQLType = Conversions.ToString(Interaction.IIf(chkInsertDatalog, "INSERT", "UPDATE"));
				strBeforeGeneration2.ActivityLog.TableName = "TBLSTRITEMS";
				strBeforeGeneration2.ActivityLog.SQL = row[0].ToString();
				strBeforeGeneration2.ActivityLog.ShopIDList = Conversions.ToString(Interaction.IIf(!chkDispatched, ReceivedshopId, DispatchedshopId));
				UtilityDAL.BuildSQLLog(strBeforeGeneration2.ActivityLog, sqlTransaction);
			}
			sqlTransaction.Commit();
			return true;
		}
		catch (SqlException ex3)
		{
			ProjectData.SetProjectError(ex3);
			SqlException ex4 = ex3;
			sqlTransaction.Rollback();
			throw ex4;
		}
		catch (Exception ex5)
		{
			ProjectData.SetProjectError(ex5);
			Exception ex6 = ex5;
			sqlTransaction.Rollback();
			throw ex6;
		}
		finally
		{
			sqlConnection.Close();
		}
	}

	public bool isTalkTimeLineItem(int productItemID, SqlTransaction trans = null)
	{
		try
		{
			string strSql = "select count(tblProductItem.product_item_id) from tblProductItem inner join tbldefproducts on tbldefproducts .product_id=tblProductITem.Product_id  inner join tbldeflineitems on tbldeflineitems.line_item_id=tbldefproducts.line_item_id where tblproductitem.product_item_id = " + Conversions.ToString(productItemID) + " And tbldeflineitems.isOneLoadLineItem  = 1 ";
			DataRow dataRow = ((trans != null) ? new DALReports().ReturnDataRow(strSql, trans) : new DALReports().ReturnDataRow(strSql));
			if (dataRow != null && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(dataRow[0], 0, TextCompare: true))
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
	}

	public DataTable GetTalkTimePins(int ProductITemID, int strqty, SqlTransaction trans)
	{
		try
		{
			string strSql = "select top(" + Conversions.ToString(strqty) + ") * From [tblTalkTimePin] inner join tblproductITem on tblproductitem.product_item_id=[tblTalkTimePin].productItemId  where productitemID=" + Conversions.ToString(ProductITemID) + " and sendtoshopid is null order by downloadtime asc";
			return new DALReports().GetDataTable(strSql, trans);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public Tuple<int, int> isTalkTimeSTR(Model.strBeforeGeneration objSTRGen)
	{
		checked
		{
			try
			{
				int num = 0;
				int num2 = 0;
				int num3 = objSTRGen.STR_Products.Rows.Count - 1;
				int num4 = 0;
				while (true)
				{
					int num5 = num4;
					int num6 = num3;
					if (num5 > num6)
					{
						break;
					}
					if (isTalkTimeLineItem(Conversions.ToInteger(objSTRGen.STR_Products.Rows[num4]["PrdItemID"])))
					{
						num++;
					}
					else
					{
						num2++;
					}
					if ((num > 0 && num2 > 0) ? true : false)
					{
						return new Tuple<int, int>(num, num2);
					}
					num4++;
				}
				return new Tuple<int, int>(num, num2);
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
		}
	}

	public int GetPinsAtShops(int ProductITemID, int strqty)
	{
		try
		{
			string strSql = "select top(" + Conversions.ToString(strqty) + ") * From [tblTalkTimePin] inner join tblproductITem on tblproductitem.product_item_id=[tblTalkTimePin].productItemId  where productitemID=" + Conversions.ToString(ProductITemID) + " order by downloadtime asc";
			return new DALReports().GetDataTable(strSql)?.Rows.Count ?? 0;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private bool InsertSTRBatch(SqlTransaction trans, DataTable dt, int TransRefNo, ActivityLog log, int DispShopID)
	{
		string text = "";
		int num = 1;
		checked
		{
			try
			{
				int num2 = 0;
				int num3 = dt.Rows.Count - 1;
				int num4 = 0;
				while (true)
				{
					int num5 = num4;
					int num6 = num3;
					if (num5 > num6)
					{
						break;
					}
					text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat("Insert into tblSTRBatch (STR_ID,Product_Item_ID,BatchNo,ExpiryDate,Quantity)   Values (" + Conversions.ToString(TransRefNo), ","), dt.Rows[num4]["ProductItemID"]), ",'"), dt.Rows[num4]["BatchNo"].ToString().Replace("'", "''")), "','"), Conversions.ToDate(dt.Rows[num4]["ExpiryDate"]).ToString("yyyy-MM-dd")), "', "), " "), dt.Rows[num4]["Quantity"]), " )  Select Ident_Current('tblSTRBatch') "));
					num2 = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(trans, CommandType.Text, text, null)));
					text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat("Insert into tblSTRBatch (STR_Batch_ID,STR_ID,Product_Item_ID,BatchNo,ExpiryDate,Quantity)   Values (" + Conversions.ToString(num2), ","), Conversions.ToString(TransRefNo)), ","), dt.Rows[num4]["ProductItemID"]), ",'"), dt.Rows[num4]["BatchNo"].ToString().Replace("'", "''")), "','"), Conversions.ToDate(dt.Rows[num4]["ExpiryDate"]).ToString("yyyy-MM-dd")), "', "), " "), dt.Rows[num4]["Quantity"]), " )  "));
					log.SQLType = "INSERT";
					log.TableName = "tblSTRBatch";
					log.ShopID = DispShopID;
					log.ShopIDList = Conversions.ToString(DispShopID);
					log.SQL = text;
					UtilityDAL.BuildSQLLog(log, trans);
					num4++;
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
}
