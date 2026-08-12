using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace DAL;
public class GroupRightsDAL
{
	[DebuggerNonUserCode]
	public GroupRightsDAL()
	{
	}

	/// <summary>
	/// </summary>
	public bool Update(List<SecurityGroupRights> objRights)
	{
		checked
		{
			try
			{
				if (objRights == null)
				{
					return false;
				}
				if (objRights.Count == 0)
				{
					return false;
				}
				SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
				sqlConnection.Open();
				SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
				Application.DoEvents();
				Application.DoEvents();
				frmProgressBar_Dynamic frmProgressBar_Dynamic2 = (frmProgressBar_Dynamic)global::Utility.Utility.ShowProgressBar_Dynamic("FrmGroupRights", objRights.Count, "Inserting Values in Group Rights");
				frmProgressBar_Dynamic2.Show();
				try
				{
					string commandText = "Insert Into tblSecurityControlRight ( GroupID , ControlID)  Values(@GroupID , @ControlID) select Ident_current('tblSecurityControlRight') ";
					string commandText2 = "Delete From tblSecurityControlRight  Where GroupID = @GroupID AND ControlID = @ControlID";
					SqlParameter[] array = new SqlParameter[2]
					{
						SQLHelper.CreateParameter("@GroupID", SqlDbType.BigInt, objRights[0].GroupInfo.GroupID),
						SQLHelper.CreateParameter("@ControlID", SqlDbType.BigInt, null)
					};
					foreach (SecurityGroupRights objRight in objRights)
					{
						Application.DoEvents();
						Application.DoEvents();
						frmProgressBar_Dynamic2.PB.Value++;
						array[1].Value = objRight.ControlID;
						long RecrodAffected = 0L;
						SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, array, ref RecrodAffected);
						string sQL = "Delete From tblSecurityControlRight  Where GroupID = " + Conversions.ToString(objRights[0].GroupInfo.GroupID) + "  AND ControlID = " + Conversions.ToString(objRight.ControlID);
						objRights[0].ActivityLog.SQLType = "DELETE";
						objRights[0].ActivityLog.TableName = "tblSecurityControlRight";
						objRights[0].ActivityLog.SQL = sQL;
						objRights[0].ActivityLog.ShopID = -1;
						UtilityDAL.BuildSQLLog(objRights[0].ActivityLog, sqlTransaction);
						sQL = "delete from tblsecuritycontrolright  where candela_client_id = " + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + " and groupid = " + Conversions.ToString(objRights[0].GroupInfo.GroupID) + "  and controlid = " + Conversions.ToString(objRight.ControlID);
						objRights[0].ActivityLog.SQLType = "DELETE";
						objRights[0].ActivityLog.TableName = "tblSecurityControlRight";
						objRights[0].ActivityLog.SQL = sQL;
						objRights[0].ActivityLog.ShopID = -1;
						UtilityDAL.BuildSQLLogForWebstore(objRights[0].ActivityLog, sqlTransaction);
						if (objRight.IsSelected)
						{
							objRight.ControlID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, array)));
							object obj = Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat("Insert Into tblSecurityControlRight ( RightsID, GroupID , ControlID) Values(" + Conversions.ToString(objRight.ControlID), " , "), array[0].Value), ", "), array[1].Value), ")");
							objRights[0].ActivityLog.SQLType = "INSERT";
							objRights[0].ActivityLog.TableName = "tblSecurityControlRight";
							objRights[0].ActivityLog.SQL = Conversions.ToString(obj);
							objRights[0].ActivityLog.ShopID = -1;
							UtilityDAL.BuildSQLLog(objRights[0].ActivityLog, sqlTransaction);
							obj = "";
							obj = Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat("insert into tblsecuritycontrolright ( rightsid, groupid , controlid,candela_client_id) values(" + Conversions.ToString(objRight.ControlID), " , "), array[0].Value), ", "), array[1].Value), ", "), global::Utility.Utility.gintWebStoreID), ")");
							objRights[0].ActivityLog.SQLType = "INSERT";
							objRights[0].ActivityLog.TableName = "tblSecurityControlRight";
							objRights[0].ActivityLog.SQL = Conversions.ToString(obj);
							objRights[0].ActivityLog.ShopID = -1;
							UtilityDAL.BuildSQLLogForWebstore(objRights[0].ActivityLog, sqlTransaction);
						}
					}
					frmProgressBar_Dynamic2.Dispose();
					Application.DoEvents();
					Application.DoEvents();
					objRights[0].ActivityLog.FormAction = "Update";
					objRights[0].ActivityLog.LogRef = Conversions.ToString(objRights[0].GroupInfo.GroupID);
					objRights[0].ActivityLog.RefType = "Group ID";
					UtilityDAL.BuildActivityLog(objRights[0].ActivityLog, sqlTransaction);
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
			catch (SqlException ex5)
			{
				ProjectData.SetProjectError(ex5);
				SqlException ex6 = ex5;
				throw ex6;
			}
			catch (Exception ex7)
			{
				ProjectData.SetProjectError(ex7);
				Exception ex8 = ex7;
				throw ex8;
			}
		}
	}

	public DataTable GetAll(int GroupID)
	{
		try
		{
			string selectCommandText = "SELECT     tblSecurityFormControl.ControlID as [Control ID], tblSecurityForm.FORM_CATEGORY as [Form Category],  tblSecurityForm.FORM_LABEL as [Form Label], tblSecurityFormControl.ControlCaption [Control Caption],  convert(bit, CASE WHEN tblSecurityControlRight.RightsID IS NULL THEN 0 ELSE 1 END) AS [Is Selected], Isnull(RightsDirection,1) as [RightDirection] FROM         tblSecurityFormControl INNER JOIN tblSecurityForm ON tblSecurityFormControl.FormID = tblSecurityForm.FORM_ID LEFT OUTER JOIN (SELECT     GroupID, ControlID, RightsID FROM tblSecurityControlRight WHERE      GroupID = " + Conversions.ToString(GroupID) + " ) tblSecurityControlRight ON tblSecurityControlRight.ControlID =  tblSecurityFormControl.ControlID  WHERE tblSecurityForm.IsInUse = 1  ORDER BY tblSecurityForm.SortOrder,tblSecurityFormControl.ControlCaption asc";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable("GroupRights");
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

	public DataTable GetAllMenuCategories(byte isInuse = 1)
	{
		try
		{
			string selectCommandText = "SELECT DISTINCT FORM_CATEGORY,  SortOrder      FROM   tblSecurityForm WHERE     FORM_CATEGORY <> 'NULL'   AND IsInUse =  " + Conversions.ToString(isInuse) + " ORDER BY FORM_CATEGORY";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, SQLHelper.CON_STR);
			DataTable dataTable = new DataTable("MenuCategories");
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
