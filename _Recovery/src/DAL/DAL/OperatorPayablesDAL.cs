using System;
using System.Data;
using System.Data.SqlClient;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;

namespace DAL;
public class OperatorPayablesDAL
{
	private DataTable MyCollection;

	private string strSQL;

	private string strSQLMaterials;

	private SqlDataAdapter objDA;

	private int intValueRound;

	private int intQtyRound;

	public OperatorPayablesDAL()
	{
		strSQL = string.Empty;
		strSQLMaterials = string.Empty;
		intValueRound = Conversions.ToInteger(new ProductionConfigurationDAL().GetProductionConfigurationValue("DecimalPointsInValue"));
		intQtyRound = Conversions.ToInteger(new ProductionConfigurationDAL().GetProductionConfigurationValue("DecimalPointsInQty"));
	}

	public DataTable GetGTNs(int WOID)
	{
		checked
		{
			try
			{
				strSQL = " select distinct tblmmgoodstransfer.gtnid as [GTN ID], tblmmgoodstransfer.gtnprefix+''+Convert(nvarchar(50),tblmmgoodstransfer.gtnno) as [GTN Name]  from tblmmgoodstransfer  inner join tblmmwooperationcost  on tblmmwooperationcost.workorderid = tblmmgoodstransfer.workorderid   WHERE     (tblmmgoodstransfer.GTNStatus = 'Receive') AND (tblmmgoodstransfer.WorkOrderId = " + Conversions.ToString(WOID) + ") AND (tblmmgoodstransfer.dispatchdeptid <> 0) ";
				MyCollection = new DataTable();
				objDA = new SqlDataAdapter(strSQL, SQLHelper.CON_STR);
				objDA.Fill(MyCollection);
				DataTable myCollection = MyCollection;
				int num = 0;
				int num2 = myCollection.Rows.Count - 1;
				int num3 = num2;
				int num4 = 0;
				while (true)
				{
					int num5 = num4;
					int num6 = num3;
					if (num5 > num6)
					{
						break;
					}
					DataRow dataRow = myCollection.Rows[num];
					string commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" SELECT     SUM(tblmmOperatorPayablesDetail.qty)  FROM tblmmOperatorPayablesDetail  INNER JOIN tblmmOperatorPayables  ON tblmmOperatorPayables.PayableID = tblmmOperatorPayablesDetail.PayableID   where tblmmOperatorPayables.GTNID = ", dataRow[0]));
					string commandText2 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" select count(tblmmwooperationcost.jobid) from tblmmwooperationcost  inner join tblmmgoodstransfer  on tblmmgoodstransfer.dispatchdeptid = tblmmwooperationcost.deptid  where tblmmgoodstransfer.gtnid = ", dataRow[0]), " And tblmmwooperationcost.workorderid = "), WOID));
					double num7 = Conversions.ToDouble(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null))), 0, RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null))));
					double num8 = Conversions.ToDouble(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText2, null))), 0, RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText2, null))));
					if ((num7 > 0.0) & (num8 > 0.0))
					{
						num7 /= num8;
					}
					string commandText3 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("select sum (qtytotransfer) from tblmmGoodsTransferDetail where gtnid = ", dataRow[0]));
					double num9 = Convert.ToDouble(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText3, null)));
					if (num7 == num9)
					{
						myCollection.Rows.RemoveAt(num);
						myCollection.AcceptChanges();
					}
					else
					{
						num++;
					}
					num4++;
				}
				int num10 = 0;
				int num11 = myCollection.Rows.Count - 1;
				int num12 = num11;
				int num13 = num11;
				int num14 = 0;
				while (true)
				{
					int num15 = num14;
					int num6 = num13;
					if (num15 > num6)
					{
						break;
					}
					if (num10 <= num12)
					{
						DataRow dataRow2 = myCollection.Rows[num10];
						int num16 = Conversions.ToInteger(dataRow2[0]);
						int num17 = 0;
						int num18 = 0;
						int num19 = num11;
						int num20 = 0;
						while (true)
						{
							int num21 = num20;
							num6 = num19;
							if (num21 > num6)
							{
								break;
							}
							if (num17 <= num12)
							{
								if (num10 != num17)
								{
									DataRow dataRow3 = myCollection.Rows[num18];
									int num22 = Conversions.ToInteger(dataRow3[0]);
									if (num16 == num22)
									{
										myCollection.Rows.RemoveAt(num10);
										myCollection.AcceptChanges();
										num12--;
									}
									else
									{
										num18++;
									}
								}
								else
								{
									num18++;
								}
								num17++;
							}
							num20++;
						}
						num10++;
					}
					num14++;
				}
				return myCollection;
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
				objDA = null;
			}
		}
	}

	public DataRow GetGTNData(int GTNID)
	{
		try
		{
			strSQL = " select tblmmgoodstransfer.gtnid as [GTN ID], tblmmgoodstransfer.gtnprefix+''+Convert(nvarchar(50),tblmmgoodstransfer.gtnno) as [GTN Name]  from tblmmgoodstransfer  where tblmmgoodstransfer.gtnid = " + Conversions.ToString(GTNID);
			MyCollection = new DataTable();
			objDA = new SqlDataAdapter(strSQL, SQLHelper.CON_STR);
			objDA.Fill(MyCollection);
			return MyCollection.Rows[0];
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
			objDA = null;
		}
	}

	public DataTable GetOperators(int DeptID = 0)
	{
		try
		{
			strSQL = " select operatorid as [Operator ID], operatorname as [Operator Name] from tblmmdefoperators ";
			if (DeptID > 0)
			{
				strSQL = strSQL + " where deptid = " + Conversions.ToString(DeptID);
			}
			MyCollection = new DataTable();
			objDA = new SqlDataAdapter(strSQL, SQLHelper.CON_STR);
			objDA.Fill(MyCollection);
			return MyCollection;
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
			objDA = null;
		}
	}

	public DataTable GetWorkOrders()
	{
		try
		{
			strSQL = "select Distinct tblmmworkordermaster.workorderid as [Work Order ID],   tblmmworkordermaster.wonoprefix+''+Convert(nvarchar(50),tblmmworkordermaster.WONo) as [Work Order Name]  from tblmmworkordermaster  inner join (select sum(tblmmgoodstransferdetail.qtytotransfer) As gtnQty,WorkOrderId from tblmmgoodstransferdetail   inner join tblmmgoodstransfer  on tblmmgoodstransfer.gtnid = tblmmgoodstransferdetail.gtnid  where dispatchdeptid <> 0 group by WorkOrderId) gtn ON gtn.WorkOrderId = tblmmworkordermaster.WorkOrderId left outer join  (select sum(qty) As OperatorPayableQty,WOID As workOrderID from tblmmoperatorpayablesdetail   inner join tblmmoperatorpayables on tblmmoperatorpayables.payableid = tblmmoperatorpayablesdetail.payableid   group by WOID) Payables ON tblmmworkordermaster.WorkOrderId = Payables.workOrderID  where wostatus in ('In Process', 'Closed') and gtnQty > isnull(OperatorPayableQty,0)  order by tblmmworkordermaster.workorderid";
			MyCollection = new DataTable();
			objDA = new SqlDataAdapter(strSQL, SQLHelper.CON_STR);
			objDA.Fill(MyCollection);
			return MyCollection;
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
			objDA = null;
		}
	}

	public DataRow GetData(int DeptID, int DeptJobID, string OperatorName, int OperatorID, int Qty)
	{
		try
		{
			strSQL = " SELECT  " + Conversions.ToString(OperatorID) + " as [Operator ID],   '" + OperatorName + "' as [Operator Name],   tblmmDefDepartmentJobs.DeptJobID as [Job ID],   tblmmDefDepartmentJobs.DeptJobName as [Job],   isnull(tblmmDefDepartmentJobs.JobCost, 0) as [Job Rate],  " + Conversions.ToString(Qty) + " as [Quantity],  " + Conversions.ToString(Qty) + " * isnull(tblmmDefDepartmentJobs.JobCost, 0) as [Payable],  '' as [Comments],  '' as [Delete]  FROM tblmmDefDepartmentJobs  where tblmmDefDepartmentJobs.DeptId = " + Conversions.ToString(DeptID) + " And tblmmDefDepartmentJobs.deptjobid = " + Conversions.ToString(DeptJobID);
			return new DALReports().ReturnDataRow(strSQL);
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
			objDA = null;
		}
	}

	public DataTable GetAll()
	{
		try
		{
			strSQL = " SELECT  tblmmOperatorPayables.PayableID as [pkid],   tblmmOperatorPayables.WOID as [Work Order ID],   tblmmWorkOrderMaster.WONoPrefix + Convert(nvarchar(50),tblmmWorkOrderMaster.WONo) as [Work Order],   tblmmOperatorPayables.GTNID as [GTN ID],  tblmmGoodsTransfer.GTNPrefix + Convert(nvarchar(50),tblmmGoodsTransfer.GTNNo) as [GTN],  isnull(tblmmOperatorPayables.GTNQty, 0) as [GTN Qty],   isnull(tblmmOperatorPayables.Comments, '') as [Comments],   tblmmOperatorPayables.CreatedDate as [Date],   isnull(A.user_name, '') as [Entered User],   tblmmOperatorPayables.EnteredDate as [Entered Date],   isnull(B.user_name, '') as [Modified User],   tblmmOperatorPayables.EditedDate as [Modified Date]  FROM tblmmOperatorPayables  INNER JOIN tblmmWorkOrderMaster   ON tblmmOperatorPayables.WOID = tblmmWorkOrderMaster.WorkOrderId   INNER JOIN tblmmGoodsTransfer   ON tblmmOperatorPayables.GTNID = tblmmGoodsTransfer.GTNId  inner join tblsecurityuser A   on A.user_id = tblmmOperatorPayables.EnteredUserID  left outer join tblsecurityuser B   on B.user_id = tblmmOperatorPayables.EditedUserID  ORDER BY [PayableID] DESC ";
			MyCollection = new DataTable();
			objDA = new SqlDataAdapter(strSQL, SQLHelper.CON_STR);
			objDA.Fill(MyCollection);
			return MyCollection;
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
			objDA = null;
		}
	}

	public DataTable RetrieveRecord(int PayableID)
	{
		try
		{
			strSQL = " SELECT  tblmmOperatorPayablesDetail.operatorid as [Operator ID] ,   tblmmDefOperators.OperatorName as [Operator Name],   tblmmOperatorPayablesDetail.jobid as [Job ID],  tblmmDefDepartmentJobs.DeptJobName as [Job],  isnull(tblmmOperatorPayablesDetail.rate,0) as [Job Rate],   isnull(tblmmOperatorPayablesDetail.qty, 0) as [Quantity],  (isnull(tblmmOperatorPayablesDetail.rate,0)) * (isnull(tblmmOperatorPayablesDetail.qty, 0)) as [Payable],  tblmmOperatorPayablesDetail.comments as [Comments],  '' as [Delete]  FROM tblmmOperatorPayablesDetail  inner join tblmmoperatorpayables  on tblmmoperatorpayables.payableid = tblmmOperatorPayablesDetail.payableid  INNER JOIN tblmmDefOperators   ON tblmmOperatorPayablesDetail.operatorid = tblmmDefOperators.OperatorId   INNER JOIN tblmmDefDepartmentJobs   ON tblmmOperatorPayablesDetail.jobid = tblmmDefDepartmentJobs.DeptJobId  where tblmmoperatorpayables.payableid = " + Conversions.ToString(PayableID);
			MyCollection = new DataTable();
			objDA = new SqlDataAdapter(strSQL, SQLHelper.CON_STR);
			objDA.Fill(MyCollection);
			return MyCollection;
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
			objDA = null;
		}
	}

	public double GetGtnQty(int GTNID)
	{
		try
		{
			strSQL = " select isnull(sum(qtytotransfer),0) from tblmmgoodstransferdetail where gtnid = " + Conversions.ToString(GTNID);
			return Convert.ToDouble(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, strSQL, null)));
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
			objDA = null;
		}
	}

	public double GetOtherQty(int GTNID, int JobID, int pkID)
	{
		try
		{
			strSQL = " select sum(tblmmoperatorpayablesdetail.qty) from tblmmoperatorpayablesdetail  inner join tblmmoperatorpayables  on tblmmoperatorpayables.payableid = tblmmoperatorpayablesdetail.payableid  where tblmmoperatorpayables.GTNID = " + Conversions.ToString(GTNID) + " And tblmmoperatorpayablesdetail.JobID = " + Conversions.ToString(JobID) + " And tblmmoperatorpayables.payableid <> " + Conversions.ToString(pkID);
			return Conversions.ToDouble(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null))), 0, RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null))));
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
			objDA = null;
		}
	}

	public double GetOperatorWorkedQty(int GTNID, int JobID)
	{
		try
		{
			strSQL = " select sum(qty) from tblmmoperatorpayablesdetail  inner join tblmmoperatorpayables  on tblmmoperatorpayables.payableid = tblmmoperatorpayablesdetail.payableid  where tblmmoperatorpayables.gtnid = " + Conversions.ToString(GTNID) + " and tblmmoperatorpayablesdetail.jobid = " + Conversions.ToString(JobID);
			return Conversions.ToDouble(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null))), 0, RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null))));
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
			objDA = null;
		}
	}

	public double GetOperatorPayableQty(int GTNID, int JobID, int PayableID)
	{
		try
		{
			strSQL = " select sum(qty) from tblmmoperatorpayablesdetail  inner join tblmmoperatorpayables  on tblmmoperatorpayables.payableid = tblmmoperatorpayablesdetail.payableid  where tblmmoperatorpayables.gtnid = " + Conversions.ToString(GTNID) + " and tblmmoperatorpayablesdetail.jobid = " + Conversions.ToString(JobID) + " and tblmmoperatorpayables.payableid <> " + Conversions.ToString(PayableID);
			return Conversions.ToDouble(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null))), 0, RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null))));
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
			objDA = null;
		}
	}

	public DataRow GetGtnDept(int GTNID)
	{
		try
		{
			strSQL = " select tblmmgoodstransfer.dispatchdeptid, tblmmdefdepartment.deptname  from tblmmgoodstransfer  inner join tblmmdefdepartment  on tblmmdefdepartment.deptid = tblmmgoodstransfer.dispatchdeptid  where tblmmgoodstransfer.gtnid = " + Conversions.ToString(GTNID);
			MyCollection = new DataTable();
			objDA = new SqlDataAdapter(strSQL, SQLHelper.CON_STR);
			objDA.Fill(MyCollection);
			return MyCollection.Rows[0];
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
			objDA = null;
		}
	}

	public DataTable GetDepartmentJobs(int DeptID, int WOID)
	{
		try
		{
			strSQL = "select distinct tblmmwooperationcost.jobid as [Job ID], a.deptjobname as [Job Name]  from tblmmwooperationcost inner join tblmmdefdepartmentjobs a on a.deptjobid = tblmmwooperationcost.jobid where tblmmwooperationcost.deptid = " + Conversions.ToString(DeptID) + " and tblmmwooperationcost.workorderid = " + Conversions.ToString(WOID);
			objDA = new SqlDataAdapter(strSQL, SQLHelper.CON_STR);
			MyCollection = new DataTable();
			objDA.Fill(MyCollection);
			return MyCollection;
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
			objDA = null;
		}
	}

	public bool Add(OperatorPayable objmodel)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			strSQL = "insert into tblmmoperatorpayables (woid, gtnid, gtnqty, comments, createddate, entereduserid, entereddate)  values (" + Conversions.ToString(objmodel.WorkOrderID) + ", " + Conversions.ToString(objmodel.GTNID) + " , " + Conversions.ToString(objmodel.GTNQty) + ", '" + objmodel.Comments.Replace("'", "''") + "', '" + Conversions.ToString(objmodel.CreatedDate) + "', " + Conversions.ToString(objmodel.EnteredUserID) + ", '" + objmodel.EnteredDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "')  Select Ident_Current('tblmmoperatorpayables')";
			objmodel.PayableID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, strSQL, null)));
			UpdateDetails(objmodel, sqlTransaction, objmodel.PayableID);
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

	public bool Update(OperatorPayable objmodel, int PayableID)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			strSQL = " update tblmmoperatorpayables set  woid = " + Conversions.ToString(objmodel.WorkOrderID) + ",  gtnid = " + Conversions.ToString(objmodel.GTNID) + ",  gtnqty = " + Conversions.ToString(objmodel.GTNQty) + ",  comments = '" + objmodel.Comments.Replace("'", "''") + "',  editeddate = '" + objmodel.EditedDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "',  editeduserid = " + Conversions.ToString(objmodel.EditedUserID) + "  where PayableID = " + Conversions.ToString(PayableID);
			string commandText = strSQL;
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
			UpdateDetails(objmodel, sqlTransaction, PayableID);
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

	public bool UpdateDetails(OperatorPayable objmodel, SqlTransaction trans, int PayableID = 0)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		try
		{
			if (objmodel.ListOfOperatorPayableDetail.Count > 0)
			{
				string commandText = "Delete from tblmmoperatorpayablesdetail where payableid = " + Conversions.ToString(PayableID);
				long RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected);
				string empty = string.Empty;
				foreach (OperatorPayableDetail item in objmodel.ListOfOperatorPayableDetail)
				{
					empty = "insert into tblmmoperatorpayablesdetail (payableid, operatorid, jobid, qty, rate, comments) values(" + Conversions.ToString(PayableID) + ", " + Conversions.ToString(item.OperatorID) + ", " + Conversions.ToString(item.JobID) + ",  " + Conversions.ToString(item.Qty) + ",  " + Conversions.ToString(item.Rate) + ", '" + item.Comments.Replace("'", "''") + "') ";
					string commandText2 = empty;
					RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText2, null, ref RecrodAffected);
				}
			}
			return true;
		}
		catch (SqlException ex)
		{
			ProjectData.SetProjectError(ex);
			SqlException ex2 = ex;
			trans.Rollback();
			throw ex2;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			trans.Rollback();
			throw ex4;
		}
		finally
		{
			sqlConnection.Close();
		}
	}

	public bool Delete(int PayableID)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string empty = string.Empty;
			empty = " Delete from tblmmoperatorpayablesdetail  where payableid = " + Conversions.ToString(PayableID);
			string commandText = empty;
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
			strSQL = " Delete from tblmmoperatorpayables  where payableid = " + Conversions.ToString(PayableID);
			string commandText2 = strSQL;
			RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected);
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

	public bool UpdateWOStatus(int WOID, string condition)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(condition, "Save", TextCompare: true) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(condition, "update", TextCompare: true) == 0))
			{
				strSQL = " update tblmmworkordermaster set ispaid = 1 where workorderid = " + Conversions.ToString(WOID);
			}
			else if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(condition, "delete", TextCompare: true) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(condition, "update1", TextCompare: true) == 0))
			{
				strSQL = " update tblmmworkordermaster set ispaid = 0 where workorderid = " + Conversions.ToString(WOID);
			}
			string commandText = strSQL;
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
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
