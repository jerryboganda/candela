using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Candela.My;
using Microsoft.VisualBasic.CompilerServices;

namespace Candela.Release_12181DataSetTableAdapters;

[DataObject(true)]
[HelpKeyword("vs.data.TableAdapter")]
[DesignerCategory("code")]
[Designer("Microsoft.VSDesigner.DataSource.Design.TableAdapterDesigner, Microsoft.VSDesigner, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
[ToolboxItem(true)]
public class QueriesTableAdapter : Component
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IDbCommand[] _commandCollection;

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	protected IDbCommand[] CommandCollection
	{
		get
		{
			if (_commandCollection == null)
			{
				InitCommandCollection();
			}
			return _commandCollection;
		}
	}

	[DebuggerNonUserCode]
	public QueriesTableAdapter()
	{
		__ENCAddToList(this);
	}

	[DebuggerNonUserCode]
	private static void __ENCAddToList(object value)
	{
		checked
		{
			lock (__ENCList)
			{
				if (__ENCList.Count == __ENCList.Capacity)
				{
					int num = 0;
					int num2 = __ENCList.Count - 1;
					int num3 = 0;
					while (true)
					{
						int num4 = num3;
						int num5 = num2;
						if (num4 > num5)
						{
							break;
						}
						WeakReference weakReference = __ENCList[num3];
						if (weakReference.IsAlive)
						{
							if (num3 != num)
							{
								__ENCList[num] = __ENCList[num3];
							}
							num++;
						}
						num3++;
					}
					__ENCList.RemoveRange(num, __ENCList.Count - num);
					__ENCList.Capacity = __ENCList.Count;
				}
				__ENCList.Add(new WeakReference(RuntimeHelpers.GetObjectValue(value)));
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	private void InitCommandCollection()
	{
		_commandCollection = new IDbCommand[104];
		_commandCollection[0] = new SqlCommand();
		((SqlCommand)_commandCollection[0]).Connection = new SqlConnection(MySettings.Default.Release_12183ConnectionString());
		((SqlCommand)_commandCollection[0]).CommandText = "dbo.CompressFile";
		((SqlCommand)_commandCollection[0]).CommandType = CommandType.StoredProcedure;
		((SqlCommand)_commandCollection[0]).Parameters.Add(new SqlParameter("@RETURN_VALUE", SqlDbType.Int, 4, ParameterDirection.ReturnValue, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[0]).Parameters.Add(new SqlParameter("@filename", SqlDbType.NVarChar, 255, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[0]).Parameters.Add(new SqlParameter("@DestFolder", SqlDbType.NVarChar, 500, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[1] = new SqlCommand();
		((SqlCommand)_commandCollection[1]).Connection = new SqlConnection(MySettings.Default.Release_12183ConnectionString());
		((SqlCommand)_commandCollection[1]).CommandText = "dbo.CopyXmlToTable";
		((SqlCommand)_commandCollection[1]).CommandType = CommandType.StoredProcedure;
		((SqlCommand)_commandCollection[1]).Parameters.Add(new SqlParameter("@RETURN_VALUE", SqlDbType.Int, 4, ParameterDirection.ReturnValue, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[1]).Parameters.Add(new SqlParameter("@filename", SqlDbType.NVarChar, 255, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[1]).Parameters.Add(new SqlParameter("@TableName", SqlDbType.NVarChar, 100, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[1]).Parameters.Add(new SqlParameter("@conStr", SqlDbType.NVarChar, 200, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[2] = new SqlCommand();
		((SqlCommand)_commandCollection[2]).Connection = new SqlConnection(MySettings.Default.Release_12183ConnectionString());
		((SqlCommand)_commandCollection[2]).CommandText = "dbo.CreateFile";
		((SqlCommand)_commandCollection[2]).CommandType = CommandType.StoredProcedure;
		((SqlCommand)_commandCollection[2]).Parameters.Add(new SqlParameter("@RETURN_VALUE", SqlDbType.Int, 4, ParameterDirection.ReturnValue, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[2]).Parameters.Add(new SqlParameter("@filename", SqlDbType.NVarChar, 255, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[3] = new SqlCommand();
		((SqlCommand)_commandCollection[3]).Connection = new SqlConnection(MySettings.Default.Release_12183ConnectionString());
		((SqlCommand)_commandCollection[3]).CommandText = "dbo.DeCompressFile";
		((SqlCommand)_commandCollection[3]).CommandType = CommandType.StoredProcedure;
		((SqlCommand)_commandCollection[3]).Parameters.Add(new SqlParameter("@RETURN_VALUE", SqlDbType.Int, 4, ParameterDirection.ReturnValue, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[3]).Parameters.Add(new SqlParameter("@srcPath", SqlDbType.NVarChar, 500, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[4] = new SqlCommand();
		((SqlCommand)_commandCollection[4]).Connection = new SqlConnection(MySettings.Default.Release_12183ConnectionString());
		((SqlCommand)_commandCollection[4]).CommandText = "dbo.DecryptFile";
		((SqlCommand)_commandCollection[4]).CommandType = CommandType.StoredProcedure;
		((SqlCommand)_commandCollection[4]).Parameters.Add(new SqlParameter("@RETURN_VALUE", SqlDbType.Int, 4, ParameterDirection.ReturnValue, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[4]).Parameters.Add(new SqlParameter("@filename", SqlDbType.NVarChar, 250, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[5] = new SqlCommand();
		((SqlCommand)_commandCollection[5]).Connection = new SqlConnection(MySettings.Default.Release_12183ConnectionString());
		((SqlCommand)_commandCollection[5]).CommandText = "dbo.EncryptFile";
		((SqlCommand)_commandCollection[5]).CommandType = CommandType.StoredProcedure;
		((SqlCommand)_commandCollection[5]).Parameters.Add(new SqlParameter("@RETURN_VALUE", SqlDbType.Int, 4, ParameterDirection.ReturnValue, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[5]).Parameters.Add(new SqlParameter("@filename", SqlDbType.NVarChar, 250, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[6] = new SqlCommand();
		((SqlCommand)_commandCollection[6]).Connection = new SqlConnection(MySettings.Default.Release_12183ConnectionString());
		((SqlCommand)_commandCollection[6]).CommandText = "dbo.ftpCreateDirectory";
		((SqlCommand)_commandCollection[6]).CommandType = CommandType.StoredProcedure;
		((SqlCommand)_commandCollection[6]).Parameters.Add(new SqlParameter("@RETURN_VALUE", SqlDbType.Int, 4, ParameterDirection.ReturnValue, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[6]).Parameters.Add(new SqlParameter("@createDir", SqlDbType.NVarChar, 255, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[6]).Parameters.Add(new SqlParameter("@ftpHost", SqlDbType.NVarChar, 70, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[6]).Parameters.Add(new SqlParameter("@ftpUserName", SqlDbType.NVarChar, 70, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[6]).Parameters.Add(new SqlParameter("@ftpPassword", SqlDbType.NVarChar, 70, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[7] = new SqlCommand();
		((SqlCommand)_commandCollection[7]).Connection = new SqlConnection(MySettings.Default.Release_12183ConnectionString());
		((SqlCommand)_commandCollection[7]).CommandText = "dbo.ftpDownload";
		((SqlCommand)_commandCollection[7]).CommandType = CommandType.StoredProcedure;
		((SqlCommand)_commandCollection[7]).Parameters.Add(new SqlParameter("@RETURN_VALUE", SqlDbType.Int, 4, ParameterDirection.ReturnValue, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[7]).Parameters.Add(new SqlParameter("@ftpPath", SqlDbType.NVarChar, 255, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[7]).Parameters.Add(new SqlParameter("@localPath", SqlDbType.NVarChar, 255, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[7]).Parameters.Add(new SqlParameter("@ftpHost", SqlDbType.NVarChar, 70, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[7]).Parameters.Add(new SqlParameter("@ftpUserName", SqlDbType.NVarChar, 70, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[7]).Parameters.Add(new SqlParameter("@ftpPassword", SqlDbType.NVarChar, 70, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[8] = new SqlCommand();
		((SqlCommand)_commandCollection[8]).Connection = new SqlConnection(MySettings.Default.Release_12183ConnectionString());
		((SqlCommand)_commandCollection[8]).CommandText = "dbo.ftpDownloadAll";
		((SqlCommand)_commandCollection[8]).CommandType = CommandType.StoredProcedure;
		((SqlCommand)_commandCollection[8]).Parameters.Add(new SqlParameter("@RETURN_VALUE", SqlDbType.Int, 4, ParameterDirection.ReturnValue, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[8]).Parameters.Add(new SqlParameter("@ftpPath", SqlDbType.NVarChar, 255, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[8]).Parameters.Add(new SqlParameter("@localPath", SqlDbType.NVarChar, 255, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[8]).Parameters.Add(new SqlParameter("@destPath", SqlDbType.NVarChar, 255, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[8]).Parameters.Add(new SqlParameter("@ftpHost", SqlDbType.NVarChar, 70, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[8]).Parameters.Add(new SqlParameter("@ftpUserName", SqlDbType.NVarChar, 70, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[8]).Parameters.Add(new SqlParameter("@ftpPassword", SqlDbType.NVarChar, 70, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[9] = new SqlCommand();
		((SqlCommand)_commandCollection[9]).Connection = new SqlConnection(MySettings.Default.Release_12183ConnectionString());
		((SqlCommand)_commandCollection[9]).CommandText = "dbo.ftpMoveFile";
		((SqlCommand)_commandCollection[9]).CommandType = CommandType.StoredProcedure;
		((SqlCommand)_commandCollection[9]).Parameters.Add(new SqlParameter("@RETURN_VALUE", SqlDbType.Int, 4, ParameterDirection.ReturnValue, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[9]).Parameters.Add(new SqlParameter("@srcPath", SqlDbType.NVarChar, 255, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[9]).Parameters.Add(new SqlParameter("@destPath", SqlDbType.NVarChar, 255, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[9]).Parameters.Add(new SqlParameter("@ftpHost", SqlDbType.NVarChar, 70, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[9]).Parameters.Add(new SqlParameter("@ftpUserName", SqlDbType.NVarChar, 70, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[9]).Parameters.Add(new SqlParameter("@ftpPassword", SqlDbType.NVarChar, 70, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[10] = new SqlCommand();
		((SqlCommand)_commandCollection[10]).Connection = new SqlConnection(MySettings.Default.Release_12183ConnectionString());
		((SqlCommand)_commandCollection[10]).CommandText = "dbo.ftpUpload";
		((SqlCommand)_commandCollection[10]).CommandType = CommandType.StoredProcedure;
		((SqlCommand)_commandCollection[10]).Parameters.Add(new SqlParameter("@RETURN_VALUE", SqlDbType.Int, 4, ParameterDirection.ReturnValue, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[10]).Parameters.Add(new SqlParameter("@ftpPath", SqlDbType.NVarChar, 255, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[10]).Parameters.Add(new SqlParameter("@localPath", SqlDbType.NVarChar, 255, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[10]).Parameters.Add(new SqlParameter("@ftpHost", SqlDbType.NVarChar, 70, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[10]).Parameters.Add(new SqlParameter("@ftpUserName", SqlDbType.NVarChar, 70, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[10]).Parameters.Add(new SqlParameter("@ftpPassword", SqlDbType.NVarChar, 70, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[11] = new SqlCommand();
		((SqlCommand)_commandCollection[11]).Connection = new SqlConnection(MySettings.Default.Release_12183ConnectionString());
		((SqlCommand)_commandCollection[11]).CommandText = "dbo.ftpUploadAll";
		((SqlCommand)_commandCollection[11]).CommandType = CommandType.StoredProcedure;
		((SqlCommand)_commandCollection[11]).Parameters.Add(new SqlParameter("@RETURN_VALUE", SqlDbType.Int, 4, ParameterDirection.ReturnValue, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[11]).Parameters.Add(new SqlParameter("@ftpPath", SqlDbType.NVarChar, 255, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[11]).Parameters.Add(new SqlParameter("@localPath", SqlDbType.NVarChar, 255, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[11]).Parameters.Add(new SqlParameter("@ftpHost", SqlDbType.NVarChar, 70, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[11]).Parameters.Add(new SqlParameter("@ftpUserName", SqlDbType.NVarChar, 70, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[11]).Parameters.Add(new SqlParameter("@ftpPassword", SqlDbType.NVarChar, 70, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[12] = new SqlCommand();
		((SqlCommand)_commandCollection[12]).Connection = new SqlConnection(MySettings.Default.Release_12183ConnectionString());
		((SqlCommand)_commandCollection[12]).CommandText = "dbo.InsertGenerator_SchemaSnapshot";
		((SqlCommand)_commandCollection[12]).CommandType = CommandType.StoredProcedure;
		((SqlCommand)_commandCollection[12]).Parameters.Add(new SqlParameter("@RETURN_VALUE", SqlDbType.Int, 4, ParameterDirection.ReturnValue, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[12]).Parameters.Add(new SqlParameter("@tableName", SqlDbType.VarChar, 100, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[12]).Parameters.Add(new SqlParameter("@NoOfRecords", SqlDbType.Int, 4, ParameterDirection.Input, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[13] = new SqlCommand();
		((SqlCommand)_commandCollection[13]).Connection = new SqlConnection(MySettings.Default.Release_12183ConnectionString());
		((SqlCommand)_commandCollection[13]).CommandText = "dbo.InsertGeneratorForDiscount";
		((SqlCommand)_commandCollection[13]).CommandType = CommandType.StoredProcedure;
		((SqlCommand)_commandCollection[13]).Parameters.Add(new SqlParameter("@RETURN_VALUE", SqlDbType.Int, 4, ParameterDirection.ReturnValue, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[13]).Parameters.Add(new SqlParameter("@tableName", SqlDbType.VarChar, 100, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[13]).Parameters.Add(new SqlParameter("@MasterField", SqlDbType.VarChar, 100, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[13]).Parameters.Add(new SqlParameter("@MasterID", SqlDbType.VarChar, 50, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[13]).Parameters.Add(new SqlParameter("@SelectShopID", SqlDbType.Int, 4, ParameterDirection.Input, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[14] = new SqlCommand();
		((SqlCommand)_commandCollection[14]).Connection = new SqlConnection(MySettings.Default.Release_12183ConnectionString());
		((SqlCommand)_commandCollection[14]).CommandText = "dbo.InsertGeneratorForDiscountForWebStore";
		((SqlCommand)_commandCollection[14]).CommandType = CommandType.StoredProcedure;
		((SqlCommand)_commandCollection[14]).Parameters.Add(new SqlParameter("@RETURN_VALUE", SqlDbType.Int, 4, ParameterDirection.ReturnValue, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[14]).Parameters.Add(new SqlParameter("@tableName", SqlDbType.VarChar, 100, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[14]).Parameters.Add(new SqlParameter("@MasterField", SqlDbType.VarChar, 100, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[14]).Parameters.Add(new SqlParameter("@MasterID", SqlDbType.VarChar, 20, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[14]).Parameters.Add(new SqlParameter("@SelectShopID", SqlDbType.Int, 4, ParameterDirection.Input, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[14]).Parameters.Add(new SqlParameter("@WebStoreID", SqlDbType.VarChar, 20, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[15] = new SqlCommand();
		((SqlCommand)_commandCollection[15]).Connection = new SqlConnection(MySettings.Default.Release_12183ConnectionString());
		((SqlCommand)_commandCollection[15]).CommandText = "dbo.ListLocalServers";
		((SqlCommand)_commandCollection[15]).CommandType = CommandType.StoredProcedure;
		((SqlCommand)_commandCollection[15]).Parameters.Add(new SqlParameter("@RETURN_VALUE", SqlDbType.Int, 4, ParameterDirection.ReturnValue, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[16] = new SqlCommand();
		((SqlCommand)_commandCollection[16]).Connection = new SqlConnection(MySettings.Default.Release_12183ConnectionString());
		((SqlCommand)_commandCollection[16]).CommandText = "dbo.LogGeneratorForSalesLineItem";
		((SqlCommand)_commandCollection[16]).CommandType = CommandType.StoredProcedure;
		((SqlCommand)_commandCollection[16]).Parameters.Add(new SqlParameter("@RETURN_VALUE", SqlDbType.Int, 4, ParameterDirection.ReturnValue, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[16]).Parameters.Add(new SqlParameter("@saleId", SqlDbType.Int, 4, ParameterDirection.Input, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[16]).Parameters.Add(new SqlParameter("@shopId", SqlDbType.Int, 4, ParameterDirection.Input, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[16]).Parameters.Add(new SqlParameter("@sale_line_item_id", SqlDbType.Int, 4, ParameterDirection.Input, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[16]).Parameters.Add(new SqlParameter("@SaleIdForInsertion", SqlDbType.Int, 4, ParameterDirection.Input, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[17] = new SqlCommand();
		((SqlCommand)_commandCollection[17]).Connection = new SqlConnection(MySettings.Default.Release_12183ConnectionString());
		((SqlCommand)_commandCollection[17]).CommandText = "dbo.MoveFile";
		((SqlCommand)_commandCollection[17]).CommandType = CommandType.StoredProcedure;
		((SqlCommand)_commandCollection[17]).Parameters.Add(new SqlParameter("@RETURN_VALUE", SqlDbType.Int, 4, ParameterDirection.ReturnValue, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[17]).Parameters.Add(new SqlParameter("@filename", SqlDbType.NVarChar, 100, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[17]).Parameters.Add(new SqlParameter("@Path", SqlDbType.NVarChar, 250, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[18] = new SqlCommand();
		((SqlCommand)_commandCollection[18]).Connection = new SqlConnection(MySettings.Default.Release_12183ConnectionString());
		((SqlCommand)_commandCollection[18]).CommandText = "dbo.SP_BuildInsertStatement";
		((SqlCommand)_commandCollection[18]).CommandType = CommandType.StoredProcedure;
		((SqlCommand)_commandCollection[18]).Parameters.Add(new SqlParameter("@RETURN_VALUE", SqlDbType.Int, 4, ParameterDirection.ReturnValue, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[18]).Parameters.Add(new SqlParameter("@Query", SqlDbType.VarChar, int.MaxValue, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[19] = new SqlCommand();
		((SqlCommand)_commandCollection[19]).Connection = new SqlConnection(MySettings.Default.Release_12183ConnectionString());
		((SqlCommand)_commandCollection[19]).CommandText = "dbo.SP_ClosingInventory_ForBI";
		((SqlCommand)_commandCollection[19]).CommandType = CommandType.StoredProcedure;
		((SqlCommand)_commandCollection[19]).Parameters.Add(new SqlParameter("@RETURN_VALUE", SqlDbType.Int, 4, ParameterDirection.ReturnValue, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[19]).Parameters.Add(new SqlParameter("@ToDate", SqlDbType.DateTime, 8, ParameterDirection.Input, 23, 3, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[20] = new SqlCommand();
		((SqlCommand)_commandCollection[20]).Connection = new SqlConnection(MySettings.Default.Release_12183ConnectionString());
		((SqlCommand)_commandCollection[20]).CommandText = "dbo.SP_DailyReconciliation";
		((SqlCommand)_commandCollection[20]).CommandType = CommandType.StoredProcedure;
		((SqlCommand)_commandCollection[20]).Parameters.Add(new SqlParameter("@RETURN_VALUE", SqlDbType.Int, 4, ParameterDirection.ReturnValue, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[20]).Parameters.Add(new SqlParameter("@ToDate", SqlDbType.DateTime, 8, ParameterDirection.Input, 23, 3, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[20]).Parameters.Add(new SqlParameter("@ShopId", SqlDbType.Int, 4, ParameterDirection.Input, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[20]).Parameters.Add(new SqlParameter("@StrCriteria", SqlDbType.NVarChar, int.MaxValue, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[21] = new SqlCommand();
		((SqlCommand)_commandCollection[21]).Connection = new SqlConnection(MySettings.Default.Release_12183ConnectionString());
		((SqlCommand)_commandCollection[21]).CommandText = "dbo.Sp_DecryptByPassphrase";
		((SqlCommand)_commandCollection[21]).CommandType = CommandType.StoredProcedure;
		((SqlCommand)_commandCollection[21]).Parameters.Add(new SqlParameter("@RETURN_VALUE", SqlDbType.Int, 4, ParameterDirection.ReturnValue, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[22] = new SqlCommand();
		((SqlCommand)_commandCollection[22]).Connection = new SqlConnection(MySettings.Default.Release_12183ConnectionString());
		((SqlCommand)_commandCollection[22]).CommandText = "dbo.SP_DispatchManagment";
		((SqlCommand)_commandCollection[22]).CommandType = CommandType.StoredProcedure;
		((SqlCommand)_commandCollection[22]).Parameters.Add(new SqlParameter("@RETURN_VALUE", SqlDbType.Int, 4, ParameterDirection.ReturnValue, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[22]).Parameters.Add(new SqlParameter("@TransType", SqlDbType.Int, 4, ParameterDirection.Input, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[22]).Parameters.Add(new SqlParameter("@FromDate", SqlDbType.NVarChar, 100, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[22]).Parameters.Add(new SqlParameter("@ToDate", SqlDbType.NVarChar, 100, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[22]).Parameters.Add(new SqlParameter("@BatchNoFrom", SqlDbType.NVarChar, 100, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[22]).Parameters.Add(new SqlParameter("@BatchNoTo", SqlDbType.NVarChar, 100, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[22]).Parameters.Add(new SqlParameter("@GatePassNo", SqlDbType.NVarChar, 1000, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[23] = new SqlCommand();
		((SqlCommand)_commandCollection[23]).Connection = new SqlConnection(MySettings.Default.Release_12183ConnectionString());
		((SqlCommand)_commandCollection[23]).CommandText = "dbo.sp_DSync_ProcessReceivedLog";
		((SqlCommand)_commandCollection[23]).CommandType = CommandType.StoredProcedure;
		((SqlCommand)_commandCollection[23]).Parameters.Add(new SqlParameter("@RETURN_VALUE", SqlDbType.Int, 4, ParameterDirection.ReturnValue, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[24] = new SqlCommand();
		((SqlCommand)_commandCollection[24]).Connection = new SqlConnection(MySettings.Default.Release_12183ConnectionString());
		((SqlCommand)_commandCollection[24]).CommandText = "dbo.sp_DSync_ProcessReceivedLogFranchise";
		((SqlCommand)_commandCollection[24]).CommandType = CommandType.StoredProcedure;
		((SqlCommand)_commandCollection[24]).Parameters.Add(new SqlParameter("@RETURN_VALUE", SqlDbType.Int, 4, ParameterDirection.ReturnValue, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[25] = new SqlCommand();
		((SqlCommand)_commandCollection[25]).Connection = new SqlConnection(MySettings.Default.Release_12183ConnectionString());
		((SqlCommand)_commandCollection[25]).CommandText = "dbo.sp_DSync_ProcessReceivedLogHO";
		((SqlCommand)_commandCollection[25]).CommandType = CommandType.StoredProcedure;
		((SqlCommand)_commandCollection[25]).Parameters.Add(new SqlParameter("@RETURN_VALUE", SqlDbType.Int, 4, ParameterDirection.ReturnValue, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[25]).Parameters.Add(new SqlParameter("@ShopId", SqlDbType.Int, 4, ParameterDirection.Input, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[26] = new SqlCommand();
		((SqlCommand)_commandCollection[26]).Connection = new SqlConnection(MySettings.Default.Release_12183ConnectionString());
		((SqlCommand)_commandCollection[26]).CommandText = "dbo.Sp_ExcessPOReport";
		((SqlCommand)_commandCollection[26]).CommandType = CommandType.StoredProcedure;
		((SqlCommand)_commandCollection[26]).Parameters.Add(new SqlParameter("@RETURN_VALUE", SqlDbType.Int, 4, ParameterDirection.ReturnValue, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[26]).Parameters.Add(new SqlParameter("@SummaryOption", SqlDbType.NVarChar, int.MaxValue, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[26]).Parameters.Add(new SqlParameter("@ShopId", SqlDbType.NVarChar, int.MaxValue, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[26]).Parameters.Add(new SqlParameter("@StrCriteria", SqlDbType.NVarChar, int.MaxValue, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[26]).Parameters.Add(new SqlParameter("@StartDate", SqlDbType.NVarChar, 20, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[26]).Parameters.Add(new SqlParameter("@EndDate", SqlDbType.NVarChar, 20, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[27] = new SqlCommand();
		((SqlCommand)_commandCollection[27]).Connection = new SqlConnection(MySettings.Default.Release_12183ConnectionString());
		((SqlCommand)_commandCollection[27]).CommandText = "dbo.Sp_Get_AvailabilityReportData_Detail";
		((SqlCommand)_commandCollection[27]).CommandType = CommandType.StoredProcedure;
		((SqlCommand)_commandCollection[27]).Parameters.Add(new SqlParameter("@RETURN_VALUE", SqlDbType.Int, 4, ParameterDirection.ReturnValue, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[27]).Parameters.Add(new SqlParameter("@FromDate", SqlDbType.NVarChar, 200, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[27]).Parameters.Add(new SqlParameter("@ToDate", SqlDbType.NVarChar, 200, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[27]).Parameters.Add(new SqlParameter("@LineItemIds", SqlDbType.NVarChar, 2000, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[27]).Parameters.Add(new SqlParameter("@ShopID", SqlDbType.NVarChar, 2000, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[27]).Parameters.Add(new SqlParameter("@ViewOption", SqlDbType.NVarChar, 25, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[27]).Parameters.Add(new SqlParameter("@ShopIDLenght", SqlDbType.Int, 4, ParameterDirection.Input, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[27]).Parameters.Add(new SqlParameter("@numOfDays", SqlDbType.Int, 4, ParameterDirection.Input, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[27]).Parameters.Add(new SqlParameter("@StockDays", SqlDbType.Decimal, 9, ParameterDirection.Input, 18, 4, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[27]).Parameters.Add(new SqlParameter("@PPIds", SqlDbType.NVarChar, int.MaxValue, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[28] = new SqlCommand();
		((SqlCommand)_commandCollection[28]).Connection = new SqlConnection(MySettings.Default.Release_12183ConnectionString());
		((SqlCommand)_commandCollection[28]).CommandText = "dbo.SP_Get_DiscountedPrice";
		((SqlCommand)_commandCollection[28]).CommandType = CommandType.StoredProcedure;
		((SqlCommand)_commandCollection[28]).Parameters.Add(new SqlParameter("@RETURN_VALUE", SqlDbType.Int, 4, ParameterDirection.ReturnValue, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[28]).Parameters.Add(new SqlParameter("@ShopID", SqlDbType.Int, 4, ParameterDirection.Input, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[28]).Parameters.Add(new SqlParameter("@Disc_Start_Date", SqlDbType.DateTime, 8, ParameterDirection.Input, 23, 3, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[28]).Parameters.Add(new SqlParameter("@Disc_End_Date", SqlDbType.DateTime, 8, ParameterDirection.Input, 23, 3, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[29] = new SqlCommand();
		((SqlCommand)_commandCollection[29]).Connection = new SqlConnection(MySettings.Default.Release_12183ConnectionString());
		((SqlCommand)_commandCollection[29]).CommandText = "dbo.SP_Get_Item_MultipleShops";
		((SqlCommand)_commandCollection[29]).CommandType = CommandType.StoredProcedure;
		((SqlCommand)_commandCollection[29]).Parameters.Add(new SqlParameter("@RETURN_VALUE", SqlDbType.Int, 4, ParameterDirection.ReturnValue, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[29]).Parameters.Add(new SqlParameter("@ToDate", SqlDbType.DateTime, 8, ParameterDirection.Input, 23, 3, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[29]).Parameters.Add(new SqlParameter("@ShopIds", SqlDbType.NVarChar, 200, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[29]).Parameters.Add(new SqlParameter("@ShopIDLenght", SqlDbType.Int, 4, ParameterDirection.Input, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[29]).Parameters.Add(new SqlParameter("@ViewOption", SqlDbType.NVarChar, 25, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[30] = new SqlCommand();
		((SqlCommand)_commandCollection[30]).Connection = new SqlConnection(MySettings.Default.Release_12183ConnectionString());
		((SqlCommand)_commandCollection[30]).CommandText = "dbo.SP_Get_ItemClosingBalance_MultipleShops";
		((SqlCommand)_commandCollection[30]).CommandType = CommandType.StoredProcedure;
		((SqlCommand)_commandCollection[30]).Parameters.Add(new SqlParameter("@RETURN_VALUE", SqlDbType.Int, 4, ParameterDirection.ReturnValue, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[30]).Parameters.Add(new SqlParameter("@ToDate", SqlDbType.DateTime, 8, ParameterDirection.Input, 23, 3, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[30]).Parameters.Add(new SqlParameter("@ShopIds", SqlDbType.NVarChar, 2000, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[30]).Parameters.Add(new SqlParameter("@ShopIDLenght", SqlDbType.Int, 4, ParameterDirection.Input, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[30]).Parameters.Add(new SqlParameter("@ViewOption", SqlDbType.NVarChar, 25, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[30]).Parameters.Add(new SqlParameter("@Cost", SqlDbType.NVarChar, 10, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[31] = new SqlCommand();
		((SqlCommand)_commandCollection[31]).Connection = new SqlConnection(MySettings.Default.Release_12183ConnectionString());
		((SqlCommand)_commandCollection[31]).CommandText = "dbo.SP_Get_StockSumforShop";
		((SqlCommand)_commandCollection[31]).CommandType = CommandType.StoredProcedure;
		((SqlCommand)_commandCollection[31]).Parameters.Add(new SqlParameter("@RETURN_VALUE", SqlDbType.Int, 4, ParameterDirection.ReturnValue, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[31]).Parameters.Add(new SqlParameter("@ToDate", SqlDbType.DateTime, 8, ParameterDirection.Input, 23, 3, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[31]).Parameters.Add(new SqlParameter("@ShopIds", SqlDbType.NVarChar, 2000, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[31]).Parameters.Add(new SqlParameter("@ShopIDLenght", SqlDbType.Int, 4, ParameterDirection.Input, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[31]).Parameters.Add(new SqlParameter("@ViewOption", SqlDbType.NVarChar, 25, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[31]).Parameters.Add(new SqlParameter("@Cost", SqlDbType.NVarChar, 10, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[32] = new SqlCommand();
		((SqlCommand)_commandCollection[32]).Connection = new SqlConnection(MySettings.Default.Release_12183ConnectionString());
		((SqlCommand)_commandCollection[32]).CommandText = "dbo.sp_GetCardTransDetail";
		((SqlCommand)_commandCollection[32]).CommandType = CommandType.StoredProcedure;
		((SqlCommand)_commandCollection[32]).Parameters.Add(new SqlParameter("@RETURN_VALUE", SqlDbType.Int, 4, ParameterDirection.ReturnValue, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[32]).Parameters.Add(new SqlParameter("@FromDate", SqlDbType.NVarChar, 200, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[32]).Parameters.Add(new SqlParameter("@ToDate", SqlDbType.NVarChar, 200, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[32]).Parameters.Add(new SqlParameter("@cboType", SqlDbType.Int, 4, ParameterDirection.Input, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[32]).Parameters.Add(new SqlParameter("@ShopIDs", SqlDbType.NVarChar, int.MaxValue, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[32]).Parameters.Add(new SqlParameter("@IsCardNo", SqlDbType.Bit, 1, ParameterDirection.Input, 1, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[32]).Parameters.Add(new SqlParameter("@CardNo", SqlDbType.NVarChar, 500, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[33] = new SqlCommand();
		((SqlCommand)_commandCollection[33]).Connection = new SqlConnection(MySettings.Default.Release_12183ConnectionString());
		((SqlCommand)_commandCollection[33]).CommandText = "dbo.SP_GetID";
		((SqlCommand)_commandCollection[33]).CommandType = CommandType.StoredProcedure;
		((SqlCommand)_commandCollection[33]).Parameters.Add(new SqlParameter("@RETURN_VALUE", SqlDbType.Int, 4, ParameterDirection.ReturnValue, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[33]).Parameters.Add(new SqlParameter("@TableName", SqlDbType.VarChar, 300, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[33]).Parameters.Add(new SqlParameter("@ID", SqlDbType.VarChar, 300, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[33]).Parameters.Add(new SqlParameter("@WhereClause", SqlDbType.VarChar, 2000, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[34] = new SqlCommand();
		((SqlCommand)_commandCollection[34]).Connection = new SqlConnection(MySettings.Default.Release_12183ConnectionString());
		((SqlCommand)_commandCollection[34]).CommandText = "dbo.Sp_GLVoucherHistory";
		((SqlCommand)_commandCollection[34]).CommandType = CommandType.StoredProcedure;
		((SqlCommand)_commandCollection[34]).Parameters.Add(new SqlParameter("@RETURN_VALUE", SqlDbType.Int, 4, ParameterDirection.ReturnValue, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[34]).Parameters.Add(new SqlParameter("@voucherNo", SqlDbType.Decimal, 9, ParameterDirection.Input, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[34]).Parameters.Add(new SqlParameter("@VoucherFromDate", SqlDbType.VarChar, 100, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[34]).Parameters.Add(new SqlParameter("@VoucherToDate", SqlDbType.VarChar, 100, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[34]).Parameters.Add(new SqlParameter("@VoucherType", SqlDbType.Decimal, 9, ParameterDirection.Input, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[35] = new SqlCommand();
		((SqlCommand)_commandCollection[35]).Connection = new SqlConnection(MySettings.Default.Release_12183ConnectionString());
		((SqlCommand)_commandCollection[35]).CommandText = "dbo.sp_InsertCustomerOpeningBalance";
		((SqlCommand)_commandCollection[35]).CommandType = CommandType.StoredProcedure;
		((SqlCommand)_commandCollection[35]).Parameters.Add(new SqlParameter("@RETURN_VALUE", SqlDbType.Int, 4, ParameterDirection.ReturnValue, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[35]).Parameters.Add(new SqlParameter("@TransDate", SqlDbType.DateTime, 8, ParameterDirection.Input, 23, 3, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[35]).Parameters.Add(new SqlParameter("@MemberId", SqlDbType.Int, 4, ParameterDirection.Input, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[35]).Parameters.Add(new SqlParameter("@MemberNO", SqlDbType.Int, 4, ParameterDirection.Input, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[35]).Parameters.Add(new SqlParameter("@SupplierID", SqlDbType.Int, 4, ParameterDirection.Input, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[35]).Parameters.Add(new SqlParameter("@ShopId", SqlDbType.Int, 4, ParameterDirection.Input, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[35]).Parameters.Add(new SqlParameter("@SaleDate", SqlDbType.DateTime, 8, ParameterDirection.Input, 23, 3, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[35]).Parameters.Add(new SqlParameter("@UserID", SqlDbType.Int, 4, ParameterDirection.Input, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[35]).Parameters.Add(new SqlParameter("@GRNId", SqlDbType.Int, 4, ParameterDirection.Input, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[35]).Parameters.Add(new SqlParameter("@Type", SqlDbType.VarChar, 50, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[36] = new SqlCommand();
		((SqlCommand)_commandCollection[36]).Connection = new SqlConnection(MySettings.Default.Release_12183ConnectionString());
		((SqlCommand)_commandCollection[36]).CommandText = "dbo.sp_LoadPayments";
		((SqlCommand)_commandCollection[36]).CommandType = CommandType.StoredProcedure;
		((SqlCommand)_commandCollection[36]).Parameters.Add(new SqlParameter("@RETURN_VALUE", SqlDbType.Int, 4, ParameterDirection.ReturnValue, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[36]).Parameters.Add(new SqlParameter("@Location_ID", SqlDbType.Int, 4, ParameterDirection.Input, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[36]).Parameters.Add(new SqlParameter("@Detail_ID", SqlDbType.Int, 4, ParameterDirection.Input, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[36]).Parameters.Add(new SqlParameter("@blnWhere", SqlDbType.Bit, 1, ParameterDirection.Input, 1, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[36]).Parameters.Add(new SqlParameter("@FromDate", SqlDbType.DateTime, 8, ParameterDirection.Input, 23, 3, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[36]).Parameters.Add(new SqlParameter("@ToDate", SqlDbType.DateTime, 8, ParameterDirection.Input, 23, 3, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[36]).Parameters.Add(new SqlParameter("@colDate", SqlDbType.VarChar, 20, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[37] = new SqlCommand();
		((SqlCommand)_commandCollection[37]).Connection = new SqlConnection(MySettings.Default.Release_12183ConnectionString());
		((SqlCommand)_commandCollection[37]).CommandText = "dbo.sp_LoadReceipts";
		((SqlCommand)_commandCollection[37]).CommandType = CommandType.StoredProcedure;
		((SqlCommand)_commandCollection[37]).Parameters.Add(new SqlParameter("@RETURN_VALUE", SqlDbType.Int, 4, ParameterDirection.ReturnValue, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[37]).Parameters.Add(new SqlParameter("@Location_ID", SqlDbType.Int, 4, ParameterDirection.Input, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[37]).Parameters.Add(new SqlParameter("@Detail_ID", SqlDbType.Int, 4, ParameterDirection.Input, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[37]).Parameters.Add(new SqlParameter("@blnWhere", SqlDbType.Bit, 1, ParameterDirection.Input, 1, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[37]).Parameters.Add(new SqlParameter("@FromDate", SqlDbType.DateTime, 8, ParameterDirection.Input, 23, 3, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[37]).Parameters.Add(new SqlParameter("@ToDate", SqlDbType.DateTime, 8, ParameterDirection.Input, 23, 3, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[37]).Parameters.Add(new SqlParameter("@colDate", SqlDbType.VarChar, 20, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[38] = new SqlCommand();
		((SqlCommand)_commandCollection[38]).Connection = new SqlConnection(MySettings.Default.Release_12183ConnectionString());
		((SqlCommand)_commandCollection[38]).CommandText = "dbo.sp_MaxFileNo";
		((SqlCommand)_commandCollection[38]).CommandType = CommandType.StoredProcedure;
		((SqlCommand)_commandCollection[38]).Parameters.Add(new SqlParameter("@RETURN_VALUE", SqlDbType.Int, 4, ParameterDirection.ReturnValue, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[38]).Parameters.Add(new SqlParameter("@PathName", SqlDbType.NVarChar, 256, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[38]).Parameters.Add(new SqlParameter("@CMDShellChk", SqlDbType.NVarChar, 10, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[38]).Parameters.Add(new SqlParameter("@MaxFileNo", SqlDbType.Int, 4, ParameterDirection.InputOutput, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[39] = new SqlCommand();
		((SqlCommand)_commandCollection[39]).Connection = new SqlConnection(MySettings.Default.Release_12183ConnectionString());
		((SqlCommand)_commandCollection[39]).CommandText = "dbo.sp_MaxFileNoForHO";
		((SqlCommand)_commandCollection[39]).CommandType = CommandType.StoredProcedure;
		((SqlCommand)_commandCollection[39]).Parameters.Add(new SqlParameter("@RETURN_VALUE", SqlDbType.Int, 4, ParameterDirection.ReturnValue, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[39]).Parameters.Add(new SqlParameter("@CMDShellChk", SqlDbType.NVarChar, 1, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[39]).Parameters.Add(new SqlParameter("@PathName", SqlDbType.NVarChar, 256, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[39]).Parameters.Add(new SqlParameter("@ShopCode", SqlDbType.NVarChar, 50, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[39]).Parameters.Add(new SqlParameter("@MaxFileNo", SqlDbType.Int, 4, ParameterDirection.InputOutput, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[40] = new SqlCommand();
		((SqlCommand)_commandCollection[40]).Connection = new SqlConnection(MySettings.Default.Release_12183ConnectionString());
		((SqlCommand)_commandCollection[40]).CommandText = "dbo.sp_mmInProcessWOCost";
		((SqlCommand)_commandCollection[40]).CommandType = CommandType.StoredProcedure;
		((SqlCommand)_commandCollection[40]).Parameters.Add(new SqlParameter("@RETURN_VALUE", SqlDbType.Int, 4, ParameterDirection.ReturnValue, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[40]).Parameters.Add(new SqlParameter("@strCriteria", SqlDbType.NVarChar, 500, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[41] = new SqlCommand();
		((SqlCommand)_commandCollection[41]).Connection = new SqlConnection(MySettings.Default.Release_12183ConnectionString());
		((SqlCommand)_commandCollection[41]).CommandText = "dbo.sp_mmrptWorkOrder";
		((SqlCommand)_commandCollection[41]).CommandType = CommandType.StoredProcedure;
		((SqlCommand)_commandCollection[41]).Parameters.Add(new SqlParameter("@RETURN_VALUE", SqlDbType.Int, 4, ParameterDirection.ReturnValue, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[41]).Parameters.Add(new SqlParameter("@WorkOrderId", SqlDbType.Decimal, 9, ParameterDirection.Input, 12, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[42] = new SqlCommand();
		((SqlCommand)_commandCollection[42]).Connection = new SqlConnection(MySettings.Default.Release_12183ConnectionString());
		((SqlCommand)_commandCollection[42]).CommandText = "dbo.SP_MonthlySaleStock";
		((SqlCommand)_commandCollection[42]).CommandType = CommandType.StoredProcedure;
		((SqlCommand)_commandCollection[42]).Parameters.Add(new SqlParameter("@RETURN_VALUE", SqlDbType.Int, 4, ParameterDirection.ReturnValue, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[42]).Parameters.Add(new SqlParameter("@FromDate", SqlDbType.DateTime, 8, ParameterDirection.Input, 23, 3, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[42]).Parameters.Add(new SqlParameter("@ToDate", SqlDbType.DateTime, 8, ParameterDirection.Input, 23, 3, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[42]).Parameters.Add(new SqlParameter("@ShopId", SqlDbType.Int, 4, ParameterDirection.Input, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[43] = new SqlCommand();
		((SqlCommand)_commandCollection[43]).Connection = new SqlConnection(MySettings.Default.Release_12183ConnectionString());
		((SqlCommand)_commandCollection[43]).CommandText = "dbo.SP_OfflineTillSessions";
		((SqlCommand)_commandCollection[43]).CommandType = CommandType.StoredProcedure;
		((SqlCommand)_commandCollection[43]).Parameters.Add(new SqlParameter("@RETURN_VALUE", SqlDbType.Int, 4, ParameterDirection.ReturnValue, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[43]).Parameters.Add(new SqlParameter("@ShopID", SqlDbType.VarChar, 50, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[43]).Parameters.Add(new SqlParameter("@UserID", SqlDbType.VarChar, 50, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[43]).Parameters.Add(new SqlParameter("@SourceDB", SqlDbType.VarChar, 1000, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[43]).Parameters.Add(new SqlParameter("@DestinationDB", SqlDbType.VarChar, 1000, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[43]).Parameters.Add(new SqlParameter("@SessionStartedBy", SqlDbType.VarChar, 50, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[43]).Parameters.Add(new SqlParameter("@SessionID", SqlDbType.Int, 4, ParameterDirection.InputOutput, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[44] = new SqlCommand();
		((SqlCommand)_commandCollection[44]).Connection = new SqlConnection(MySettings.Default.Release_12183ConnectionString());
		((SqlCommand)_commandCollection[44]).CommandText = "dbo.Sp_PoIntransit";
		((SqlCommand)_commandCollection[44]).CommandType = CommandType.StoredProcedure;
		((SqlCommand)_commandCollection[44]).Parameters.Add(new SqlParameter("@RETURN_VALUE", SqlDbType.Int, 4, ParameterDirection.ReturnValue, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[44]).Parameters.Add(new SqlParameter("@SummaryOption", SqlDbType.VarChar, 20, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[44]).Parameters.Add(new SqlParameter("@ShopId", SqlDbType.NVarChar, 10, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[44]).Parameters.Add(new SqlParameter("@StrCriteria", SqlDbType.NVarChar, int.MaxValue, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[44]).Parameters.Add(new SqlParameter("@StrPOincludedInGRN", SqlDbType.NVarChar, 10, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[44]).Parameters.Add(new SqlParameter("@StartDate", SqlDbType.NVarChar, 20, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[44]).Parameters.Add(new SqlParameter("@EndDate", SqlDbType.NVarChar, 20, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[45] = new SqlCommand();
		((SqlCommand)_commandCollection[45]).Connection = new SqlConnection(MySettings.Default.Release_12183ConnectionString());
		((SqlCommand)_commandCollection[45]).CommandText = "dbo.sp_PostDatedCheques";
		((SqlCommand)_commandCollection[45]).CommandType = CommandType.StoredProcedure;
		((SqlCommand)_commandCollection[45]).Parameters.Add(new SqlParameter("@RETURN_VALUE", SqlDbType.Int, 4, ParameterDirection.ReturnValue, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[45]).Parameters.Add(new SqlParameter("@FromDate", SqlDbType.VarChar, 100, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[45]).Parameters.Add(new SqlParameter("@ToDate", SqlDbType.VarChar, 100, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[45]).Parameters.Add(new SqlParameter("@Post", SqlDbType.Int, 4, ParameterDirection.Input, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[45]).Parameters.Add(new SqlParameter("@Other_voucher", SqlDbType.Int, 4, ParameterDirection.Input, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[45]).Parameters.Add(new SqlParameter("@Bank_ID", SqlDbType.Int, 4, ParameterDirection.Input, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[45]).Parameters.Add(new SqlParameter("@Location_ID", SqlDbType.Int, 4, ParameterDirection.Input, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[45]).Parameters.Add(new SqlParameter("@ChequeType", SqlDbType.VarChar, 10, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[46] = new SqlCommand();
		((SqlCommand)_commandCollection[46]).Connection = new SqlConnection(MySettings.Default.Release_12183ConnectionString());
		((SqlCommand)_commandCollection[46]).CommandText = "dbo.sp_ProductBarcode";
		((SqlCommand)_commandCollection[46]).CommandType = CommandType.StoredProcedure;
		((SqlCommand)_commandCollection[46]).Parameters.Add(new SqlParameter("@RETURN_VALUE", SqlDbType.Int, 4, ParameterDirection.ReturnValue, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[46]).Parameters.Add(new SqlParameter("@Criteria", SqlDbType.NVarChar, int.MaxValue, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[47] = new SqlCommand();
		((SqlCommand)_commandCollection[47]).Connection = new SqlConnection(MySettings.Default.Release_12183ConnectionString());
		((SqlCommand)_commandCollection[47]).CommandText = "dbo.sp_rptOperatorPayables";
		((SqlCommand)_commandCollection[47]).CommandType = CommandType.StoredProcedure;
		((SqlCommand)_commandCollection[47]).Parameters.Add(new SqlParameter("@RETURN_VALUE", SqlDbType.Int, 4, ParameterDirection.ReturnValue, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[47]).Parameters.Add(new SqlParameter("@strCondition", SqlDbType.NVarChar, 200, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[48] = new SqlCommand();
		((SqlCommand)_commandCollection[48]).Connection = new SqlConnection(MySettings.Default.Release_12183ConnectionString());
		((SqlCommand)_commandCollection[48]).CommandText = "dbo.sp_SaleByCampaign";
		((SqlCommand)_commandCollection[48]).CommandType = CommandType.StoredProcedure;
		((SqlCommand)_commandCollection[48]).Parameters.Add(new SqlParameter("@RETURN_VALUE", SqlDbType.Int, 4, ParameterDirection.ReturnValue, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[48]).Parameters.Add(new SqlParameter("@StrWhereClause", SqlDbType.NVarChar, 1000, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[49] = new SqlCommand();
		((SqlCommand)_commandCollection[49]).Connection = new SqlConnection(MySettings.Default.Release_12183ConnectionString());
		((SqlCommand)_commandCollection[49]).CommandText = "dbo.sp_Sales_Tax_Invoice";
		((SqlCommand)_commandCollection[49]).CommandType = CommandType.StoredProcedure;
		((SqlCommand)_commandCollection[49]).Parameters.Add(new SqlParameter("@RETURN_VALUE", SqlDbType.Int, 4, ParameterDirection.ReturnValue, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[50] = new SqlCommand();
		((SqlCommand)_commandCollection[50]).Connection = new SqlConnection(MySettings.Default.Release_12183ConnectionString());
		((SqlCommand)_commandCollection[50]).CommandText = "dbo.Sp_SalesTaxInvoice";
		((SqlCommand)_commandCollection[50]).CommandType = CommandType.StoredProcedure;
		((SqlCommand)_commandCollection[50]).Parameters.Add(new SqlParameter("@RETURN_VALUE", SqlDbType.Int, 4, ParameterDirection.ReturnValue, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[50]).Parameters.Add(new SqlParameter("@voucher_id", SqlDbType.Int, 4, ParameterDirection.Input, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[50]).Parameters.Add(new SqlParameter("@Location_id", SqlDbType.Int, 4, ParameterDirection.Input, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[51] = new SqlCommand();
		((SqlCommand)_commandCollection[51]).Connection = new SqlConnection(MySettings.Default.Release_12183ConnectionString());
		((SqlCommand)_commandCollection[51]).CommandText = "dbo.SP_SSB_UpdateStatusAtHO";
		((SqlCommand)_commandCollection[51]).CommandType = CommandType.StoredProcedure;
		((SqlCommand)_commandCollection[51]).Parameters.Add(new SqlParameter("@RETURN_VALUE", SqlDbType.Int, 4, ParameterDirection.ReturnValue, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[51]).Parameters.Add(new SqlParameter("@NHandler", SqlDbType.NVarChar, 4000, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[51]).Parameters.Add(new SqlParameter("@ShopID", SqlDbType.Int, 4, ParameterDirection.Input, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[51]).Parameters.Add(new SqlParameter("@SyncDate", SqlDbType.DateTime, 8, ParameterDirection.Input, 23, 3, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[51]).Parameters.Add(new SqlParameter("@Status", SqlDbType.NVarChar, 10, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[52] = new SqlCommand();
		((SqlCommand)_commandCollection[52]).Connection = new SqlConnection(MySettings.Default.Release_12183ConnectionString());
		((SqlCommand)_commandCollection[52]).CommandText = "dbo.SP_SSB_UpdateStatusAtShop";
		((SqlCommand)_commandCollection[52]).CommandType = CommandType.StoredProcedure;
		((SqlCommand)_commandCollection[52]).Parameters.Add(new SqlParameter("@RETURN_VALUE", SqlDbType.Int, 4, ParameterDirection.ReturnValue, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[52]).Parameters.Add(new SqlParameter("@NHandler", SqlDbType.NVarChar, 4000, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[52]).Parameters.Add(new SqlParameter("@ShopID", SqlDbType.Int, 4, ParameterDirection.Input, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[52]).Parameters.Add(new SqlParameter("@SyncDate", SqlDbType.DateTime, 8, ParameterDirection.Input, 23, 3, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[52]).Parameters.Add(new SqlParameter("@Status", SqlDbType.NVarChar, 10, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[53] = new SqlCommand();
		((SqlCommand)_commandCollection[53]).Connection = new SqlConnection(MySettings.Default.Release_12183ConnectionString());
		((SqlCommand)_commandCollection[53]).CommandText = "dbo.SP_Stock";
		((SqlCommand)_commandCollection[53]).CommandType = CommandType.StoredProcedure;
		((SqlCommand)_commandCollection[53]).Parameters.Add(new SqlParameter("@RETURN_VALUE", SqlDbType.Int, 4, ParameterDirection.ReturnValue, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[53]).Parameters.Add(new SqlParameter("@ToDate", SqlDbType.DateTime, 8, ParameterDirection.Input, 23, 3, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[53]).Parameters.Add(new SqlParameter("@ShopId", SqlDbType.Int, 4, ParameterDirection.Input, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[53]).Parameters.Add(new SqlParameter("@StrCriteria", SqlDbType.NVarChar, int.MaxValue, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[53]).Parameters.Add(new SqlParameter("@ShopBasePrice", SqlDbType.NVarChar, 1, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[54] = new SqlCommand();
		((SqlCommand)_commandCollection[54]).Connection = new SqlConnection(MySettings.Default.Release_12183ConnectionString());
		((SqlCommand)_commandCollection[54]).CommandText = "dbo.SP_Stock_for_GRN";
		((SqlCommand)_commandCollection[54]).CommandType = CommandType.StoredProcedure;
		((SqlCommand)_commandCollection[54]).Parameters.Add(new SqlParameter("@RETURN_VALUE", SqlDbType.Int, 4, ParameterDirection.ReturnValue, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[54]).Parameters.Add(new SqlParameter("@ToDate", SqlDbType.DateTime, 8, ParameterDirection.Input, 23, 3, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[54]).Parameters.Add(new SqlParameter("@SKUID", SqlDbType.Decimal, 9, ParameterDirection.Input, 18, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[54]).Parameters.Add(new SqlParameter("@ViewOption", SqlDbType.NVarChar, 25, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[55] = new SqlCommand();
		((SqlCommand)_commandCollection[55]).Connection = new SqlConnection(MySettings.Default.Release_12183ConnectionString());
		((SqlCommand)_commandCollection[55]).CommandText = "dbo.SP_Stock_for_GRN1";
		((SqlCommand)_commandCollection[55]).CommandType = CommandType.StoredProcedure;
		((SqlCommand)_commandCollection[55]).Parameters.Add(new SqlParameter("@RETURN_VALUE", SqlDbType.Int, 4, ParameterDirection.ReturnValue, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[55]).Parameters.Add(new SqlParameter("@ToDate", SqlDbType.DateTime, 8, ParameterDirection.Input, 23, 3, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[55]).Parameters.Add(new SqlParameter("@ViewOption", SqlDbType.NVarChar, 25, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[56] = new SqlCommand();
		((SqlCommand)_commandCollection[56]).Connection = new SqlConnection(MySettings.Default.Release_12183ConnectionString());
		((SqlCommand)_commandCollection[56]).CommandText = "dbo.SP_Stock_for_GRNPosting";
		((SqlCommand)_commandCollection[56]).CommandType = CommandType.StoredProcedure;
		((SqlCommand)_commandCollection[56]).Parameters.Add(new SqlParameter("@RETURN_VALUE", SqlDbType.Int, 4, ParameterDirection.ReturnValue, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[56]).Parameters.Add(new SqlParameter("@ToDate", SqlDbType.DateTime, 8, ParameterDirection.Input, 23, 3, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[56]).Parameters.Add(new SqlParameter("@ViewOption", SqlDbType.NVarChar, 25, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[56]).Parameters.Add(new SqlParameter("@ShopID", SqlDbType.Int, 4, ParameterDirection.Input, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[57] = new SqlCommand();
		((SqlCommand)_commandCollection[57]).Connection = new SqlConnection(MySettings.Default.Release_12183ConnectionString());
		((SqlCommand)_commandCollection[57]).CommandText = "dbo.SP_Stock_for_PhysicalAudit";
		((SqlCommand)_commandCollection[57]).CommandType = CommandType.StoredProcedure;
		((SqlCommand)_commandCollection[57]).Parameters.Add(new SqlParameter("@RETURN_VALUE", SqlDbType.Int, 4, ParameterDirection.ReturnValue, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[57]).Parameters.Add(new SqlParameter("@ToDate", SqlDbType.DateTime, 8, ParameterDirection.Input, 23, 3, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[57]).Parameters.Add(new SqlParameter("@ShopId", SqlDbType.Int, 4, ParameterDirection.Input, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[57]).Parameters.Add(new SqlParameter("@StrCriteria", SqlDbType.NVarChar, 50, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[58] = new SqlCommand();
		((SqlCommand)_commandCollection[58]).Connection = new SqlConnection(MySettings.Default.Release_12183ConnectionString());
		((SqlCommand)_commandCollection[58]).CommandText = "dbo.sp_TrialBalanceCostCenter";
		((SqlCommand)_commandCollection[58]).CommandType = CommandType.StoredProcedure;
		((SqlCommand)_commandCollection[58]).Parameters.Add(new SqlParameter("@RETURN_VALUE", SqlDbType.Int, 4, ParameterDirection.ReturnValue, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[59] = new SqlCommand();
		((SqlCommand)_commandCollection[59]).Connection = new SqlConnection(MySettings.Default.Release_12183ConnectionString());
		((SqlCommand)_commandCollection[59]).CommandText = "dbo.Sp_TruncateAllTables";
		((SqlCommand)_commandCollection[59]).CommandType = CommandType.StoredProcedure;
		((SqlCommand)_commandCollection[59]).Parameters.Add(new SqlParameter("@RETURN_VALUE", SqlDbType.Int, 4, ParameterDirection.ReturnValue, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[60] = new SqlCommand();
		((SqlCommand)_commandCollection[60]).Connection = new SqlConnection(MySettings.Default.Release_12183ConnectionString());
		((SqlCommand)_commandCollection[60]).CommandText = "dbo.sp_updateConfiguration";
		((SqlCommand)_commandCollection[60]).CommandType = CommandType.StoredProcedure;
		((SqlCommand)_commandCollection[60]).Parameters.Add(new SqlParameter("@RETURN_VALUE", SqlDbType.Int, 4, ParameterDirection.ReturnValue, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[60]).Parameters.Add(new SqlParameter("@shopid", SqlDbType.Int, 4, ParameterDirection.Input, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[61] = new SqlCommand();
		((SqlCommand)_commandCollection[61]).Connection = new SqlConnection(MySettings.Default.Release_12183ConnectionString());
		((SqlCommand)_commandCollection[61]).CommandText = "dbo.SpAdvanceOrderSummary";
		((SqlCommand)_commandCollection[61]).CommandType = CommandType.StoredProcedure;
		((SqlCommand)_commandCollection[61]).Parameters.Add(new SqlParameter("@RETURN_VALUE", SqlDbType.Int, 4, ParameterDirection.ReturnValue, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[61]).Parameters.Add(new SqlParameter("@FromDate", SqlDbType.NVarChar, 50, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[61]).Parameters.Add(new SqlParameter("@ToDate", SqlDbType.NVarChar, 50, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[61]).Parameters.Add(new SqlParameter("@ShopIDs", SqlDbType.NVarChar, int.MaxValue, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[62] = new SqlCommand();
		((SqlCommand)_commandCollection[62]).Connection = new SqlConnection(MySettings.Default.Release_12183ConnectionString());
		((SqlCommand)_commandCollection[62]).CommandText = "dbo.SPAdvanceOrderSummaryDetail";
		((SqlCommand)_commandCollection[62]).CommandType = CommandType.StoredProcedure;
		((SqlCommand)_commandCollection[62]).Parameters.Add(new SqlParameter("@RETURN_VALUE", SqlDbType.Int, 4, ParameterDirection.ReturnValue, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[62]).Parameters.Add(new SqlParameter("@FromDate", SqlDbType.NVarChar, 50, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[62]).Parameters.Add(new SqlParameter("@ToDate", SqlDbType.NVarChar, 50, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[62]).Parameters.Add(new SqlParameter("@ShopIDs", SqlDbType.NVarChar, int.MaxValue, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[63] = new SqlCommand();
		((SqlCommand)_commandCollection[63]).Connection = new SqlConnection(MySettings.Default.Release_12183ConnectionString());
		((SqlCommand)_commandCollection[63]).CommandText = "dbo.spBuildDaysForInvLevel";
		((SqlCommand)_commandCollection[63]).CommandType = CommandType.StoredProcedure;
		((SqlCommand)_commandCollection[63]).Parameters.Add(new SqlParameter("@RETURN_VALUE", SqlDbType.Int, 4, ParameterDirection.ReturnValue, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[63]).Parameters.Add(new SqlParameter("@StartDate", SqlDbType.DateTime, 8, ParameterDirection.Input, 23, 3, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[63]).Parameters.Add(new SqlParameter("@EndDate", SqlDbType.DateTime, 8, ParameterDirection.Input, 23, 3, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[63]).Parameters.Add(new SqlParameter("@Shopid", SqlDbType.Int, 4, ParameterDirection.Input, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[64] = new SqlCommand();
		((SqlCommand)_commandCollection[64]).Connection = new SqlConnection(MySettings.Default.Release_12183ConnectionString());
		((SqlCommand)_commandCollection[64]).CommandText = "dbo.spByPassHistory";
		((SqlCommand)_commandCollection[64]).CommandType = CommandType.StoredProcedure;
		((SqlCommand)_commandCollection[64]).Parameters.Add(new SqlParameter("@RETURN_VALUE", SqlDbType.Int, 4, ParameterDirection.ReturnValue, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[64]).Parameters.Add(new SqlParameter("@FromDate", SqlDbType.DateTime, 8, ParameterDirection.Input, 23, 3, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[64]).Parameters.Add(new SqlParameter("@ToDate", SqlDbType.DateTime, 8, ParameterDirection.Input, 23, 3, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[64]).Parameters.Add(new SqlParameter("@ShopId", SqlDbType.VarChar, 1000, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[65] = new SqlCommand();
		((SqlCommand)_commandCollection[65]).Connection = new SqlConnection(MySettings.Default.Release_12183ConnectionString());
		((SqlCommand)_commandCollection[65]).CommandText = "dbo.spCardStatus";
		((SqlCommand)_commandCollection[65]).CommandType = CommandType.StoredProcedure;
		((SqlCommand)_commandCollection[65]).Parameters.Add(new SqlParameter("@RETURN_VALUE", SqlDbType.Int, 4, ParameterDirection.ReturnValue, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[65]).Parameters.Add(new SqlParameter("@CardStatus", SqlDbType.NVarChar, 500, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[65]).Parameters.Add(new SqlParameter("@Shop_id", SqlDbType.NVarChar, 500, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[66] = new SqlCommand();
		((SqlCommand)_commandCollection[66]).Connection = new SqlConnection(MySettings.Default.Release_12183ConnectionString());
		((SqlCommand)_commandCollection[66]).CommandText = "dbo.SpComplaintHistory";
		((SqlCommand)_commandCollection[66]).CommandType = CommandType.StoredProcedure;
		((SqlCommand)_commandCollection[66]).Parameters.Add(new SqlParameter("@RETURN_VALUE", SqlDbType.Int, 4, ParameterDirection.ReturnValue, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[66]).Parameters.Add(new SqlParameter("@CustomerId", SqlDbType.BigInt, 8, ParameterDirection.Input, 19, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[66]).Parameters.Add(new SqlParameter("@ComplaintNUM", SqlDbType.BigInt, 8, ParameterDirection.Input, 19, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[66]).Parameters.Add(new SqlParameter("@ComplaintDateFrom", SqlDbType.VarChar, 20, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[66]).Parameters.Add(new SqlParameter("@ComplaintDateTo", SqlDbType.VarChar, 20, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[67] = new SqlCommand();
		((SqlCommand)_commandCollection[67]).Connection = new SqlConnection(MySettings.Default.Release_12183ConnectionString());
		((SqlCommand)_commandCollection[67]).CommandText = "dbo.spControlDrug";
		((SqlCommand)_commandCollection[67]).CommandType = CommandType.StoredProcedure;
		((SqlCommand)_commandCollection[67]).Parameters.Add(new SqlParameter("@RETURN_VALUE", SqlDbType.Int, 4, ParameterDirection.ReturnValue, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[67]).Parameters.Add(new SqlParameter("@dateCriteria", SqlDbType.NVarChar, 50, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[67]).Parameters.Add(new SqlParameter("@ShopID", SqlDbType.Int, 4, ParameterDirection.Input, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[67]).Parameters.Add(new SqlParameter("@ProductCriteria", SqlDbType.NVarChar, int.MaxValue, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[68] = new SqlCommand();
		((SqlCommand)_commandCollection[68]).Connection = new SqlConnection(MySettings.Default.Release_12183ConnectionString());
		((SqlCommand)_commandCollection[68]).CommandText = "dbo.SPCreateLogForMismatchWebstoreInventory";
		((SqlCommand)_commandCollection[68]).CommandType = CommandType.StoredProcedure;
		((SqlCommand)_commandCollection[68]).Parameters.Add(new SqlParameter("@RETURN_VALUE", SqlDbType.Int, 4, ParameterDirection.ReturnValue, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[68]).Parameters.Add(new SqlParameter("@shopId", SqlDbType.Decimal, 9, ParameterDirection.Input, 18, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[69] = new SqlCommand();
		((SqlCommand)_commandCollection[69]).Connection = new SqlConnection(MySettings.Default.Release_12183ConnectionString());
		((SqlCommand)_commandCollection[69]).CommandText = "dbo.spCustomerSaleSummary";
		((SqlCommand)_commandCollection[69]).CommandType = CommandType.StoredProcedure;
		((SqlCommand)_commandCollection[69]).Parameters.Add(new SqlParameter("@RETURN_VALUE", SqlDbType.Int, 4, ParameterDirection.ReturnValue, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[69]).Parameters.Add(new SqlParameter("@FromDate", SqlDbType.DateTime, 8, ParameterDirection.Input, 23, 3, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[69]).Parameters.Add(new SqlParameter("@ToDate", SqlDbType.DateTime, 8, ParameterDirection.Input, 23, 3, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[69]).Parameters.Add(new SqlParameter("@CustomerNo", SqlDbType.VarChar, 20, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[69]).Parameters.Add(new SqlParameter("@ShopID", SqlDbType.VarChar, 20, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[69]).Parameters.Add(new SqlParameter("@Filter", SqlDbType.Int, 4, ParameterDirection.Input, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[69]).Parameters.Add(new SqlParameter("@ShopIds", SqlDbType.VarChar, 1000, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[70] = new SqlCommand();
		((SqlCommand)_commandCollection[70]).Connection = new SqlConnection(MySettings.Default.Release_12183ConnectionString());
		((SqlCommand)_commandCollection[70]).CommandText = "dbo.spDailyCashPosition";
		((SqlCommand)_commandCollection[70]).CommandType = CommandType.StoredProcedure;
		((SqlCommand)_commandCollection[70]).Parameters.Add(new SqlParameter("@RETURN_VALUE", SqlDbType.Int, 4, ParameterDirection.ReturnValue, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[70]).Parameters.Add(new SqlParameter("@StartDate", SqlDbType.NVarChar, int.MaxValue, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[70]).Parameters.Add(new SqlParameter("@ShopIds", SqlDbType.NVarChar, int.MaxValue, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[70]).Parameters.Add(new SqlParameter("@Version", SqlDbType.Decimal, 9, ParameterDirection.Input, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[71] = new SqlCommand();
		((SqlCommand)_commandCollection[71]).Connection = new SqlConnection(MySettings.Default.Release_12183ConnectionString());
		((SqlCommand)_commandCollection[71]).CommandText = "dbo.spDiscountedPrices";
		((SqlCommand)_commandCollection[71]).CommandType = CommandType.StoredProcedure;
		((SqlCommand)_commandCollection[71]).Parameters.Add(new SqlParameter("@RETURN_VALUE", SqlDbType.Int, 4, ParameterDirection.ReturnValue, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[71]).Parameters.Add(new SqlParameter("@DiscountDate", SqlDbType.DateTime, 8, ParameterDirection.Input, 23, 3, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[71]).Parameters.Add(new SqlParameter("@ShopID", SqlDbType.Int, 4, ParameterDirection.Input, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[72] = new SqlCommand();
		((SqlCommand)_commandCollection[72]).Connection = new SqlConnection(MySettings.Default.Release_12183ConnectionString());
		((SqlCommand)_commandCollection[72]).CommandText = "dbo.spDiscountedPricesWithoutShop";
		((SqlCommand)_commandCollection[72]).CommandType = CommandType.StoredProcedure;
		((SqlCommand)_commandCollection[72]).Parameters.Add(new SqlParameter("@RETURN_VALUE", SqlDbType.Int, 4, ParameterDirection.ReturnValue, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[72]).Parameters.Add(new SqlParameter("@DiscountDate", SqlDbType.DateTime, 8, ParameterDirection.Input, 23, 3, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[73] = new SqlCommand();
		((SqlCommand)_commandCollection[73]).Connection = new SqlConnection(MySettings.Default.Release_12183ConnectionString());
		((SqlCommand)_commandCollection[73]).CommandText = "dbo.spFutureDateTransactions";
		((SqlCommand)_commandCollection[73]).CommandType = CommandType.StoredProcedure;
		((SqlCommand)_commandCollection[73]).Parameters.Add(new SqlParameter("@RETURN_VALUE", SqlDbType.Int, 4, ParameterDirection.ReturnValue, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[73]).Parameters.Add(new SqlParameter("@ShopID", SqlDbType.Int, 4, ParameterDirection.Input, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[73]).Parameters.Add(new SqlParameter("@FDate", SqlDbType.DateTime, 8, ParameterDirection.Input, 23, 3, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[74] = new SqlCommand();
		((SqlCommand)_commandCollection[74]).Connection = new SqlConnection(MySettings.Default.Release_12183ConnectionString());
		((SqlCommand)_commandCollection[74]).CommandText = "dbo.spGetDiscount_ForBI";
		((SqlCommand)_commandCollection[74]).CommandType = CommandType.StoredProcedure;
		((SqlCommand)_commandCollection[74]).Parameters.Add(new SqlParameter("@RETURN_VALUE", SqlDbType.Int, 4, ParameterDirection.ReturnValue, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[74]).Parameters.Add(new SqlParameter("@DiscountDate", SqlDbType.DateTime, 8, ParameterDirection.Input, 23, 3, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[74]).Parameters.Add(new SqlParameter("@BusinessStartDate", SqlDbType.DateTime, 8, ParameterDirection.Input, 23, 3, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[74]).Parameters.Add(new SqlParameter("@DiscEndDate", SqlDbType.DateTime, 8, ParameterDirection.Input, 23, 3, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[75] = new SqlCommand();
		((SqlCommand)_commandCollection[75]).Connection = new SqlConnection(MySettings.Default.Release_12183ConnectionString());
		((SqlCommand)_commandCollection[75]).CommandText = "dbo.spGetUpperExpiryItem";
		((SqlCommand)_commandCollection[75]).CommandType = CommandType.StoredProcedure;
		((SqlCommand)_commandCollection[75]).Parameters.Add(new SqlParameter("@RETURN_VALUE", SqlDbType.Int, 4, ParameterDirection.ReturnValue, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[75]).Parameters.Add(new SqlParameter("@ExpiryDate", SqlDbType.NVarChar, 30, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[75]).Parameters.Add(new SqlParameter("@ShopIDs", SqlDbType.NVarChar, 200, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[75]).Parameters.Add(new SqlParameter("@ItemCriteria", SqlDbType.NVarChar, 500, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[76] = new SqlCommand();
		((SqlCommand)_commandCollection[76]).Connection = new SqlConnection(MySettings.Default.Release_12183ConnectionString());
		((SqlCommand)_commandCollection[76]).CommandText = "dbo.spGiftCardsCoupons";
		((SqlCommand)_commandCollection[76]).CommandType = CommandType.StoredProcedure;
		((SqlCommand)_commandCollection[76]).Parameters.Add(new SqlParameter("@RETURN_VALUE", SqlDbType.Int, 4, ParameterDirection.ReturnValue, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[76]).Parameters.Add(new SqlParameter("@Barcode", SqlDbType.VarBinary, int.MaxValue, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[76]).Parameters.Add(new SqlParameter("@CouponNo", SqlDbType.NVarChar, 200, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[76]).Parameters.Add(new SqlParameter("@Disc_Per", SqlDbType.Decimal, 9, ParameterDirection.Input, 10, 4, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[77] = new SqlCommand();
		((SqlCommand)_commandCollection[77]).Connection = new SqlConnection(MySettings.Default.Release_12183ConnectionString());
		((SqlCommand)_commandCollection[77]).CommandText = "dbo.spMemberInfoShopWise_new";
		((SqlCommand)_commandCollection[77]).CommandType = CommandType.StoredProcedure;
		((SqlCommand)_commandCollection[77]).Parameters.Add(new SqlParameter("@RETURN_VALUE", SqlDbType.Int, 4, ParameterDirection.ReturnValue, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[78] = new SqlCommand();
		((SqlCommand)_commandCollection[78]).Connection = new SqlConnection(MySettings.Default.Release_12183ConnectionString());
		((SqlCommand)_commandCollection[78]).CommandText = "dbo.spMemberTransactionInfo";
		((SqlCommand)_commandCollection[78]).CommandType = CommandType.StoredProcedure;
		((SqlCommand)_commandCollection[78]).Parameters.Add(new SqlParameter("@RETURN_VALUE", SqlDbType.Int, 4, ParameterDirection.ReturnValue, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[78]).Parameters.Add(new SqlParameter("@CustomerID", SqlDbType.NVarChar, 200, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[78]).Parameters.Add(new SqlParameter("@FromDate", SqlDbType.NVarChar, 200, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[78]).Parameters.Add(new SqlParameter("@ToDate", SqlDbType.NVarChar, 200, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[78]).Parameters.Add(new SqlParameter("@FromInvoiceNo", SqlDbType.NVarChar, 200, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[78]).Parameters.Add(new SqlParameter("@ToInvoiceNo", SqlDbType.NVarChar, 200, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[78]).Parameters.Add(new SqlParameter("@ShopId", SqlDbType.NVarChar, 100, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[79] = new SqlCommand();
		((SqlCommand)_commandCollection[79]).Connection = new SqlConnection(MySettings.Default.Release_12183ConnectionString());
		((SqlCommand)_commandCollection[79]).CommandText = "dbo.spPrintGiftCards";
		((SqlCommand)_commandCollection[79]).CommandType = CommandType.StoredProcedure;
		((SqlCommand)_commandCollection[79]).Parameters.Add(new SqlParameter("@RETURN_VALUE", SqlDbType.Int, 4, ParameterDirection.ReturnValue, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[79]).Parameters.Add(new SqlParameter("@POS", SqlDbType.NVarChar, 500, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[80] = new SqlCommand();
		((SqlCommand)_commandCollection[80]).Connection = new SqlConnection(MySettings.Default.Release_12183ConnectionString());
		((SqlCommand)_commandCollection[80]).CommandText = "dbo.spPurchase_PriceChange";
		((SqlCommand)_commandCollection[80]).CommandType = CommandType.StoredProcedure;
		((SqlCommand)_commandCollection[80]).Parameters.Add(new SqlParameter("@RETURN_VALUE", SqlDbType.Int, 4, ParameterDirection.ReturnValue, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[80]).Parameters.Add(new SqlParameter("@Flag", SqlDbType.Int, 4, ParameterDirection.Input, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[80]).Parameters.Add(new SqlParameter("@FromDate", SqlDbType.SmallDateTime, 4, ParameterDirection.Input, 16, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[80]).Parameters.Add(new SqlParameter("@ToDate", SqlDbType.SmallDateTime, 4, ParameterDirection.Input, 16, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[80]).Parameters.Add(new SqlParameter("@RoundOn", SqlDbType.SmallInt, 2, ParameterDirection.Input, 5, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[81] = new SqlCommand();
		((SqlCommand)_commandCollection[81]).Connection = new SqlConnection(MySettings.Default.Release_12183ConnectionString());
		((SqlCommand)_commandCollection[81]).CommandText = "dbo.spRptPO";
		((SqlCommand)_commandCollection[81]).CommandType = CommandType.StoredProcedure;
		((SqlCommand)_commandCollection[81]).Parameters.Add(new SqlParameter("@RETURN_VALUE", SqlDbType.Int, 4, ParameterDirection.ReturnValue, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[81]).Parameters.Add(new SqlParameter("@POID", SqlDbType.Int, 4, ParameterDirection.Input, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[81]).Parameters.Add(new SqlParameter("@Shop_id", SqlDbType.Int, 4, ParameterDirection.Input, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[81]).Parameters.Add(new SqlParameter("@usertype", SqlDbType.VarChar, 50, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[82] = new SqlCommand();
		((SqlCommand)_commandCollection[82]).Connection = new SqlConnection(MySettings.Default.Release_12183ConnectionString());
		((SqlCommand)_commandCollection[82]).CommandText = "dbo.SpSalesTaxReport";
		((SqlCommand)_commandCollection[82]).CommandType = CommandType.StoredProcedure;
		((SqlCommand)_commandCollection[82]).Parameters.Add(new SqlParameter("@RETURN_VALUE", SqlDbType.Int, 4, ParameterDirection.ReturnValue, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[82]).Parameters.Add(new SqlParameter("@ShopIds", SqlDbType.NVarChar, 500, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[82]).Parameters.Add(new SqlParameter("@Criteria", SqlDbType.NVarChar, 4000, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[82]).Parameters.Add(new SqlParameter("@FromDate", SqlDbType.NVarChar, 100, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[82]).Parameters.Add(new SqlParameter("@ToDate", SqlDbType.NVarChar, 100, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[83] = new SqlCommand();
		((SqlCommand)_commandCollection[83]).Connection = new SqlConnection(MySettings.Default.Release_12183ConnectionString());
		((SqlCommand)_commandCollection[83]).CommandText = "dbo.SPStockForGMROI";
		((SqlCommand)_commandCollection[83]).CommandType = CommandType.StoredProcedure;
		((SqlCommand)_commandCollection[83]).Parameters.Add(new SqlParameter("@RETURN_VALUE", SqlDbType.Int, 4, ParameterDirection.ReturnValue, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[83]).Parameters.Add(new SqlParameter("@ToDate", SqlDbType.DateTime, 8, ParameterDirection.Input, 23, 3, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[83]).Parameters.Add(new SqlParameter("@ShopIds", SqlDbType.NVarChar, 200, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[83]).Parameters.Add(new SqlParameter("@ShopIDLenght", SqlDbType.Int, 4, ParameterDirection.Input, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[83]).Parameters.Add(new SqlParameter("@ViewOption", SqlDbType.NVarChar, 25, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[84] = new SqlCommand();
		((SqlCommand)_commandCollection[84]).Connection = new SqlConnection(MySettings.Default.Release_12183ConnectionString());
		((SqlCommand)_commandCollection[84]).CommandText = "dbo.SpVoucherHistoryUpdate";
		((SqlCommand)_commandCollection[84]).CommandType = CommandType.StoredProcedure;
		((SqlCommand)_commandCollection[84]).Parameters.Add(new SqlParameter("@RETURN_VALUE", SqlDbType.Int, 4, ParameterDirection.ReturnValue, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[84]).Parameters.Add(new SqlParameter("@VoucherID", SqlDbType.Int, 4, ParameterDirection.Input, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[84]).Parameters.Add(new SqlParameter("@Condition", SqlDbType.Int, 4, ParameterDirection.Input, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[85] = new SqlCommand();
		((SqlCommand)_commandCollection[85]).Connection = new SqlConnection(MySettings.Default.Release_12183ConnectionString());
		((SqlCommand)_commandCollection[85]).CommandText = "dbo.SpVoucherPostUnPost";
		((SqlCommand)_commandCollection[85]).CommandType = CommandType.StoredProcedure;
		((SqlCommand)_commandCollection[85]).Parameters.Add(new SqlParameter("@RETURN_VALUE", SqlDbType.Int, 4, ParameterDirection.ReturnValue, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[85]).Parameters.Add(new SqlParameter("@VoucherID", SqlDbType.Int, 4, ParameterDirection.Input, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[85]).Parameters.Add(new SqlParameter("@Status", SqlDbType.VarChar, 50, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[85]).Parameters.Add(new SqlParameter("@Condition", SqlDbType.Decimal, 9, ParameterDirection.Input, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[86] = new SqlCommand();
		((SqlCommand)_commandCollection[86]).Connection = new SqlConnection(MySettings.Default.Release_12183ConnectionString());
		((SqlCommand)_commandCollection[86]).CommandText = "dbo.UpdateConsumePoints";
		((SqlCommand)_commandCollection[86]).CommandType = CommandType.StoredProcedure;
		((SqlCommand)_commandCollection[86]).Parameters.Add(new SqlParameter("@RETURN_VALUE", SqlDbType.Int, 4, ParameterDirection.ReturnValue, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[86]).Parameters.Add(new SqlParameter("@member_Id", SqlDbType.Int, 4, ParameterDirection.Input, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[86]).Parameters.Add(new SqlParameter("@shop_id", SqlDbType.Int, 4, ParameterDirection.Input, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[86]).Parameters.Add(new SqlParameter("@member_shop_id", SqlDbType.Int, 4, ParameterDirection.Input, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[86]).Parameters.Add(new SqlParameter("@sale_id", SqlDbType.Int, 4, ParameterDirection.Input, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[86]).Parameters.Add(new SqlParameter("@redeem_point", SqlDbType.Int, 4, ParameterDirection.Input, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[86]).Parameters.Add(new SqlParameter("@transaction_Date", SqlDbType.DateTime, 8, ParameterDirection.Input, 23, 3, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[87] = new SqlCommand();
		((SqlCommand)_commandCollection[87]).Connection = new SqlConnection(MySettings.Default.Release_12183ConnectionString());
		((SqlCommand)_commandCollection[87]).CommandText = "dbo.usp_AccOpeningBalance";
		((SqlCommand)_commandCollection[87]).CommandType = CommandType.StoredProcedure;
		((SqlCommand)_commandCollection[87]).Parameters.Add(new SqlParameter("@RETURN_VALUE", SqlDbType.Int, 4, ParameterDirection.ReturnValue, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[87]).Parameters.Add(new SqlParameter("@Acc_Detail_Code", SqlDbType.VarChar, 30, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[87]).Parameters.Add(new SqlParameter("@From_Date", SqlDbType.DateTime, 8, ParameterDirection.Input, 23, 3, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[87]).Parameters.Add(new SqlParameter("@Location_ID", SqlDbType.Int, 4, ParameterDirection.Input, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[87]).Parameters.Add(new SqlParameter("@UnPosted_Records", SqlDbType.Bit, 1, ParameterDirection.Input, 1, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[87]).Parameters.Add(new SqlParameter("@Other_Voucher_Records", SqlDbType.Bit, 1, ParameterDirection.Input, 1, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[87]).Parameters.Add(new SqlParameter("@VoucherSource", SqlDbType.VarChar, 30, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[88] = new SqlCommand();
		((SqlCommand)_commandCollection[88]).Connection = new SqlConnection(MySettings.Default.Release_12183ConnectionString());
		((SqlCommand)_commandCollection[88]).CommandText = "dbo.usp_AccOpeningBalanceRange";
		((SqlCommand)_commandCollection[88]).CommandType = CommandType.StoredProcedure;
		((SqlCommand)_commandCollection[88]).Parameters.Add(new SqlParameter("@RETURN_VALUE", SqlDbType.Int, 4, ParameterDirection.ReturnValue, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[88]).Parameters.Add(new SqlParameter("@Acc_detail_code1", SqlDbType.NVarChar, 100, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[88]).Parameters.Add(new SqlParameter("@Acc_detail_code2", SqlDbType.NVarChar, 100, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[88]).Parameters.Add(new SqlParameter("@From_Date", SqlDbType.DateTime, 8, ParameterDirection.Input, 23, 3, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[88]).Parameters.Add(new SqlParameter("@Location_ID", SqlDbType.Int, 4, ParameterDirection.Input, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[88]).Parameters.Add(new SqlParameter("@UnPosted_Records", SqlDbType.Bit, 1, ParameterDirection.Input, 1, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[88]).Parameters.Add(new SqlParameter("@Other_Voucher_Records", SqlDbType.Bit, 1, ParameterDirection.Input, 1, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[88]).Parameters.Add(new SqlParameter("@VoucherSource", SqlDbType.VarChar, 30, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[89] = new SqlCommand();
		((SqlCommand)_commandCollection[89]).Connection = new SqlConnection(MySettings.Default.Release_12183ConnectionString());
		((SqlCommand)_commandCollection[89]).CommandText = "dbo.usp_CashBankOpeningBalance";
		((SqlCommand)_commandCollection[89]).CommandType = CommandType.StoredProcedure;
		((SqlCommand)_commandCollection[89]).Parameters.Add(new SqlParameter("@RETURN_VALUE", SqlDbType.Int, 4, ParameterDirection.ReturnValue, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[89]).Parameters.Add(new SqlParameter("@Acc_Detail_Code", SqlDbType.VarChar, 20, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[89]).Parameters.Add(new SqlParameter("@From_Date", SqlDbType.DateTime, 8, ParameterDirection.Input, 23, 3, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[89]).Parameters.Add(new SqlParameter("@Location_ID", SqlDbType.Int, 4, ParameterDirection.Input, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[89]).Parameters.Add(new SqlParameter("@UnPosted_Records", SqlDbType.Bit, 1, ParameterDirection.Input, 1, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[89]).Parameters.Add(new SqlParameter("@Other_Voucher_Records", SqlDbType.Bit, 1, ParameterDirection.Input, 1, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[90] = new SqlCommand();
		((SqlCommand)_commandCollection[90]).Connection = new SqlConnection(MySettings.Default.Release_12183ConnectionString());
		((SqlCommand)_commandCollection[90]).CommandText = "dbo.usp_DSync_BusyProcess";
		((SqlCommand)_commandCollection[90]).CommandType = CommandType.StoredProcedure;
		((SqlCommand)_commandCollection[90]).Parameters.Add(new SqlParameter("@RETURN_VALUE", SqlDbType.Int, 4, ParameterDirection.ReturnValue, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[90]).Parameters.Add(new SqlParameter("@dbidT", SqlDbType.Int, 4, ParameterDirection.Input, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[90]).Parameters.Add(new SqlParameter("@processes", SqlDbType.TinyInt, 1, ParameterDirection.Input, 3, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[90]).Parameters.Add(new SqlParameter("@details", SqlDbType.Bit, 1, ParameterDirection.Input, 1, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[90]).Parameters.Add(new SqlParameter("@fancy", SqlDbType.Bit, 1, ParameterDirection.Input, 1, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[91] = new SqlCommand();
		((SqlCommand)_commandCollection[91]).Connection = new SqlConnection(MySettings.Default.Release_12183ConnectionString());
		((SqlCommand)_commandCollection[91]).CommandText = "dbo.usp_Dsync_DeleteLogs";
		((SqlCommand)_commandCollection[91]).CommandType = CommandType.StoredProcedure;
		((SqlCommand)_commandCollection[91]).Parameters.Add(new SqlParameter("@RETURN_VALUE", SqlDbType.Int, 4, ParameterDirection.ReturnValue, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[91]).Parameters.Add(new SqlParameter("@ToDate", SqlDbType.DateTime, 8, ParameterDirection.Input, 23, 3, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[91]).Parameters.Add(new SqlParameter("@SQL", SqlDbType.Bit, 1, ParameterDirection.Input, 1, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[91]).Parameters.Add(new SqlParameter("@Activity", SqlDbType.Bit, 1, ParameterDirection.Input, 1, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[91]).Parameters.Add(new SqlParameter("@UserType", SqlDbType.NVarChar, 5, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[91]).Parameters.Add(new SqlParameter("@MaxExecutedForShop", SqlDbType.BigInt, 8, ParameterDirection.Input, 19, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[92] = new SqlCommand();
		((SqlCommand)_commandCollection[92]).Connection = new SqlConnection(MySettings.Default.Release_12183ConnectionString());
		((SqlCommand)_commandCollection[92]).CommandText = "dbo.usp_DSync_ExecuteDataAtHO";
		((SqlCommand)_commandCollection[92]).CommandType = CommandType.StoredProcedure;
		((SqlCommand)_commandCollection[92]).Parameters.Add(new SqlParameter("@RETURN_VALUE", SqlDbType.Int, 4, ParameterDirection.ReturnValue, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[92]).Parameters.Add(new SqlParameter("@ShopID", SqlDbType.Int, 4, ParameterDirection.Input, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[92]).Parameters.Add(new SqlParameter("@ShopName", SqlDbType.NVarChar, 50, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[92]).Parameters.Add(new SqlParameter("@LinkedStatus", SqlDbType.VarChar, 10, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[92]).Parameters.Add(new SqlParameter("@CMDShellChk", SqlDbType.NVarChar, 1, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[93] = new SqlCommand();
		((SqlCommand)_commandCollection[93]).Connection = new SqlConnection(MySettings.Default.Release_12183ConnectionString());
		((SqlCommand)_commandCollection[93]).CommandText = "dbo.usp_DSync_ExecuteDataAtShop";
		((SqlCommand)_commandCollection[93]).CommandType = CommandType.StoredProcedure;
		((SqlCommand)_commandCollection[93]).Parameters.Add(new SqlParameter("@RETURN_VALUE", SqlDbType.Int, 4, ParameterDirection.ReturnValue, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[93]).Parameters.Add(new SqlParameter("@HOName", SqlDbType.NVarChar, 50, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[93]).Parameters.Add(new SqlParameter("@ShopCandelaPath", SqlDbType.NVarChar, 100, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[93]).Parameters.Add(new SqlParameter("@LinkedStatus", SqlDbType.VarChar, 10, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[93]).Parameters.Add(new SqlParameter("@CMDShellChk", SqlDbType.NVarChar, 1, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[94] = new SqlCommand();
		((SqlCommand)_commandCollection[94]).Connection = new SqlConnection(MySettings.Default.Release_12183ConnectionString());
		((SqlCommand)_commandCollection[94]).CommandText = "dbo.usp_Dsync_FileOperation";
		((SqlCommand)_commandCollection[94]).CommandType = CommandType.StoredProcedure;
		((SqlCommand)_commandCollection[94]).Parameters.Add(new SqlParameter("@RETURN_VALUE", SqlDbType.Int, 4, ParameterDirection.ReturnValue, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[94]).Parameters.Add(new SqlParameter("@inpath", SqlDbType.VarChar, 500, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[94]).Parameters.Add(new SqlParameter("@MoveZipFile", SqlDbType.VarChar, 500, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[94]).Parameters.Add(new SqlParameter("@FilePath", SqlDbType.NVarChar, 250, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[94]).Parameters.Add(new SqlParameter("@FileNo", SqlDbType.Int, 4, ParameterDirection.Input, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[94]).Parameters.Add(new SqlParameter("@CmdShellChk", SqlDbType.NVarChar, 1, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[95] = new SqlCommand();
		((SqlCommand)_commandCollection[95]).Connection = new SqlConnection(MySettings.Default.Release_12183ConnectionString());
		((SqlCommand)_commandCollection[95]).CommandText = "dbo.usp_Dsync_PrepareDataForHO";
		((SqlCommand)_commandCollection[95]).CommandType = CommandType.StoredProcedure;
		((SqlCommand)_commandCollection[95]).Parameters.Add(new SqlParameter("@RETURN_VALUE", SqlDbType.Int, 4, ParameterDirection.ReturnValue, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[95]).Parameters.Add(new SqlParameter("@ShopId", SqlDbType.Int, 4, ParameterDirection.Input, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[95]).Parameters.Add(new SqlParameter("@ShopName", SqlDbType.NVarChar, 50, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[95]).Parameters.Add(new SqlParameter("@ShopCandelaPath", SqlDbType.NVarChar, 100, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[95]).Parameters.Add(new SqlParameter("@RecordsToBeSend", SqlDbType.Int, 4, ParameterDirection.Input, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[95]).Parameters.Add(new SqlParameter("@ThroughCD", SqlDbType.Int, 4, ParameterDirection.Input, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[95]).Parameters.Add(new SqlParameter("@CMDShellChk", SqlDbType.NVarChar, 1, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[96] = new SqlCommand();
		((SqlCommand)_commandCollection[96]).Connection = new SqlConnection(MySettings.Default.Release_12183ConnectionString());
		((SqlCommand)_commandCollection[96]).CommandText = "dbo.usp_Dsync_PrepareDataForShop";
		((SqlCommand)_commandCollection[96]).CommandType = CommandType.StoredProcedure;
		((SqlCommand)_commandCollection[96]).Parameters.Add(new SqlParameter("@RETURN_VALUE", SqlDbType.Int, 4, ParameterDirection.ReturnValue, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[96]).Parameters.Add(new SqlParameter("@ShopId", SqlDbType.Int, 4, ParameterDirection.Input, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[96]).Parameters.Add(new SqlParameter("@ShopName", SqlDbType.NVarChar, 50, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[96]).Parameters.Add(new SqlParameter("@RecordsToBeSend", SqlDbType.Int, 4, ParameterDirection.Input, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[96]).Parameters.Add(new SqlParameter("@ThroughCD", SqlDbType.Int, 4, ParameterDirection.Input, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[96]).Parameters.Add(new SqlParameter("@CMDShellChk", SqlDbType.NVarChar, 1, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[97] = new SqlCommand();
		((SqlCommand)_commandCollection[97]).Connection = new SqlConnection(MySettings.Default.Release_12183ConnectionString());
		((SqlCommand)_commandCollection[97]).CommandText = "dbo.usp_Dsync_ReCreateDataForHO";
		((SqlCommand)_commandCollection[97]).CommandType = CommandType.StoredProcedure;
		((SqlCommand)_commandCollection[97]).Parameters.Add(new SqlParameter("@RETURN_VALUE", SqlDbType.Int, 4, ParameterDirection.ReturnValue, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[97]).Parameters.Add(new SqlParameter("@ShopId", SqlDbType.Int, 4, ParameterDirection.Input, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[97]).Parameters.Add(new SqlParameter("@ShopName", SqlDbType.NVarChar, 50, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[97]).Parameters.Add(new SqlParameter("@ShopCandelaPath", SqlDbType.NVarChar, 100, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[97]).Parameters.Add(new SqlParameter("@FileNos", SqlDbType.NVarChar, 10, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[98] = new SqlCommand();
		((SqlCommand)_commandCollection[98]).Connection = new SqlConnection(MySettings.Default.Release_12183ConnectionString());
		((SqlCommand)_commandCollection[98]).CommandText = "dbo.usp_Dsync_ReCreateDataForShop";
		((SqlCommand)_commandCollection[98]).CommandType = CommandType.StoredProcedure;
		((SqlCommand)_commandCollection[98]).Parameters.Add(new SqlParameter("@RETURN_VALUE", SqlDbType.Int, 4, ParameterDirection.ReturnValue, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[98]).Parameters.Add(new SqlParameter("@ShopId", SqlDbType.Int, 4, ParameterDirection.Input, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[98]).Parameters.Add(new SqlParameter("@ShopName", SqlDbType.NVarChar, 50, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[98]).Parameters.Add(new SqlParameter("@FileNos", SqlDbType.NVarChar, 10, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[99] = new SqlCommand();
		((SqlCommand)_commandCollection[99]).Connection = new SqlConnection(MySettings.Default.Release_12183ConnectionString());
		((SqlCommand)_commandCollection[99]).CommandText = "dbo.usp_GetLiveInventory";
		((SqlCommand)_commandCollection[99]).CommandType = CommandType.StoredProcedure;
		((SqlCommand)_commandCollection[99]).Parameters.Add(new SqlParameter("@RETURN_VALUE", SqlDbType.Int, 4, ParameterDirection.ReturnValue, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[99]).Parameters.Add(new SqlParameter("@ToDate", SqlDbType.DateTime, 8, ParameterDirection.Input, 23, 3, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[99]).Parameters.Add(new SqlParameter("@ShopId", SqlDbType.Int, 4, ParameterDirection.Input, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[100] = new SqlCommand();
		((SqlCommand)_commandCollection[100]).Connection = new SqlConnection(MySettings.Default.Release_12183ConnectionString());
		((SqlCommand)_commandCollection[100]).CommandText = "dbo.UspInsertFinjaSapphirePointsDetail";
		((SqlCommand)_commandCollection[100]).CommandType = CommandType.StoredProcedure;
		((SqlCommand)_commandCollection[100]).Parameters.Add(new SqlParameter("@RETURN_VALUE", SqlDbType.Int, 4, ParameterDirection.ReturnValue, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[100]).Parameters.Add(new SqlParameter("@earning_id", SqlDbType.Int, 4, ParameterDirection.Input, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[100]).Parameters.Add(new SqlParameter("@member_Id", SqlDbType.Int, 4, ParameterDirection.Input, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[100]).Parameters.Add(new SqlParameter("@shop_id", SqlDbType.Int, 4, ParameterDirection.Input, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[100]).Parameters.Add(new SqlParameter("@member_shop_id", SqlDbType.Int, 4, ParameterDirection.Input, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[100]).Parameters.Add(new SqlParameter("@sale_id", SqlDbType.Int, 4, ParameterDirection.Input, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[100]).Parameters.Add(new SqlParameter("@Consume_point", SqlDbType.Int, 4, ParameterDirection.Input, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[100]).Parameters.Add(new SqlParameter("@transaction_Date", SqlDbType.DateTime, 8, ParameterDirection.Input, 23, 3, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[100]).Parameters.Add(new SqlParameter("@source", SqlDbType.NVarChar, 20, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[101] = new SqlCommand();
		((SqlCommand)_commandCollection[101]).Connection = new SqlConnection(MySettings.Default.Release_12183ConnectionString());
		((SqlCommand)_commandCollection[101]).CommandText = "dbo.uspSelectSTRDetail";
		((SqlCommand)_commandCollection[101]).CommandType = CommandType.StoredProcedure;
		((SqlCommand)_commandCollection[101]).Parameters.Add(new SqlParameter("@RETURN_VALUE", SqlDbType.Int, 4, ParameterDirection.ReturnValue, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[101]).Parameters.Add(new SqlParameter("@Product_code_Only", SqlDbType.Int, 4, ParameterDirection.Input, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[101]).Parameters.Add(new SqlParameter("@optBoth", SqlDbType.Int, 4, ParameterDirection.Input, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[101]).Parameters.Add(new SqlParameter("@optProductName", SqlDbType.Int, 4, ParameterDirection.Input, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[101]).Parameters.Add(new SqlParameter("@optProductCode", SqlDbType.Int, 4, ParameterDirection.Input, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[101]).Parameters.Add(new SqlParameter("@optCostShow", SqlDbType.NVarChar, 50, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[101]).Parameters.Add(new SqlParameter("@STR_id", SqlDbType.Int, 4, ParameterDirection.Input, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[102] = new SqlCommand();
		((SqlCommand)_commandCollection[102]).Connection = new SqlConnection(MySettings.Default.Release_12183ConnectionString());
		((SqlCommand)_commandCollection[102]).CommandText = "dbo.writetofile";
		((SqlCommand)_commandCollection[102]).CommandType = CommandType.StoredProcedure;
		((SqlCommand)_commandCollection[102]).Parameters.Add(new SqlParameter("@RETURN_VALUE", SqlDbType.Int, 4, ParameterDirection.ReturnValue, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[102]).Parameters.Add(new SqlParameter("@content", SqlDbType.NVarChar, int.MaxValue, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		((SqlCommand)_commandCollection[102]).Parameters.Add(new SqlParameter("@filename", SqlDbType.NVarChar, 255, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[103] = new SqlCommand();
		((SqlCommand)_commandCollection[103]).Connection = new SqlConnection(MySettings.Default.Release_12183ConnectionString());
		((SqlCommand)_commandCollection[103]).CommandText = "dbo.wsp_DSync_ProcessReceivedLog";
		((SqlCommand)_commandCollection[103]).CommandType = CommandType.StoredProcedure;
		((SqlCommand)_commandCollection[103]).Parameters.Add(new SqlParameter("@RETURN_VALUE", SqlDbType.Int, 4, ParameterDirection.ReturnValue, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	[HelpKeyword("vs.data.TableAdapter")]
	public virtual int CompressFile(string filename, string DestFolder)
	{
		SqlCommand sqlCommand = (SqlCommand)CommandCollection[0];
		if (filename == null)
		{
			sqlCommand.Parameters[1].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[1].Value = filename;
		}
		if (DestFolder == null)
		{
			sqlCommand.Parameters[2].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[2].Value = DestFolder;
		}
		ConnectionState state = sqlCommand.Connection.State;
		if ((sqlCommand.Connection.State & ConnectionState.Open) != ConnectionState.Open)
		{
			sqlCommand.Connection.Open();
		}
		try
		{
			return sqlCommand.ExecuteNonQuery();
		}
		finally
		{
			if (state == ConnectionState.Closed)
			{
				sqlCommand.Connection.Close();
			}
		}
	}

	[HelpKeyword("vs.data.TableAdapter")]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	[DebuggerNonUserCode]
	public virtual int CopyXmlToTable(string filename, string TableName, string conStr)
	{
		SqlCommand sqlCommand = (SqlCommand)CommandCollection[1];
		if (filename == null)
		{
			sqlCommand.Parameters[1].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[1].Value = filename;
		}
		if (TableName == null)
		{
			sqlCommand.Parameters[2].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[2].Value = TableName;
		}
		if (conStr == null)
		{
			sqlCommand.Parameters[3].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[3].Value = conStr;
		}
		ConnectionState state = sqlCommand.Connection.State;
		if ((sqlCommand.Connection.State & ConnectionState.Open) != ConnectionState.Open)
		{
			sqlCommand.Connection.Open();
		}
		try
		{
			return sqlCommand.ExecuteNonQuery();
		}
		finally
		{
			if (state == ConnectionState.Closed)
			{
				sqlCommand.Connection.Close();
			}
		}
	}

	[HelpKeyword("vs.data.TableAdapter")]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	[DebuggerNonUserCode]
	public virtual int CreateFile(string filename)
	{
		SqlCommand sqlCommand = (SqlCommand)CommandCollection[2];
		if (filename == null)
		{
			sqlCommand.Parameters[1].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[1].Value = filename;
		}
		ConnectionState state = sqlCommand.Connection.State;
		if ((sqlCommand.Connection.State & ConnectionState.Open) != ConnectionState.Open)
		{
			sqlCommand.Connection.Open();
		}
		try
		{
			return sqlCommand.ExecuteNonQuery();
		}
		finally
		{
			if (state == ConnectionState.Closed)
			{
				sqlCommand.Connection.Close();
			}
		}
	}

	[DebuggerNonUserCode]
	[HelpKeyword("vs.data.TableAdapter")]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	public virtual int DeCompressFile(string srcPath)
	{
		SqlCommand sqlCommand = (SqlCommand)CommandCollection[3];
		if (srcPath == null)
		{
			sqlCommand.Parameters[1].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[1].Value = srcPath;
		}
		ConnectionState state = sqlCommand.Connection.State;
		if ((sqlCommand.Connection.State & ConnectionState.Open) != ConnectionState.Open)
		{
			sqlCommand.Connection.Open();
		}
		try
		{
			return sqlCommand.ExecuteNonQuery();
		}
		finally
		{
			if (state == ConnectionState.Closed)
			{
				sqlCommand.Connection.Close();
			}
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	[HelpKeyword("vs.data.TableAdapter")]
	[DebuggerNonUserCode]
	public virtual int DecryptFile(string filename)
	{
		SqlCommand sqlCommand = (SqlCommand)CommandCollection[4];
		if (filename == null)
		{
			sqlCommand.Parameters[1].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[1].Value = filename;
		}
		ConnectionState state = sqlCommand.Connection.State;
		if ((sqlCommand.Connection.State & ConnectionState.Open) != ConnectionState.Open)
		{
			sqlCommand.Connection.Open();
		}
		try
		{
			return sqlCommand.ExecuteNonQuery();
		}
		finally
		{
			if (state == ConnectionState.Closed)
			{
				sqlCommand.Connection.Close();
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	[HelpKeyword("vs.data.TableAdapter")]
	public virtual int EncryptFile(string filename)
	{
		SqlCommand sqlCommand = (SqlCommand)CommandCollection[5];
		if (filename == null)
		{
			sqlCommand.Parameters[1].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[1].Value = filename;
		}
		ConnectionState state = sqlCommand.Connection.State;
		if ((sqlCommand.Connection.State & ConnectionState.Open) != ConnectionState.Open)
		{
			sqlCommand.Connection.Open();
		}
		try
		{
			return sqlCommand.ExecuteNonQuery();
		}
		finally
		{
			if (state == ConnectionState.Closed)
			{
				sqlCommand.Connection.Close();
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	[HelpKeyword("vs.data.TableAdapter")]
	public virtual int ftpCreateDirectory(string createDir, string ftpHost, string ftpUserName, string ftpPassword)
	{
		SqlCommand sqlCommand = (SqlCommand)CommandCollection[6];
		if (createDir == null)
		{
			sqlCommand.Parameters[1].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[1].Value = createDir;
		}
		if (ftpHost == null)
		{
			sqlCommand.Parameters[2].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[2].Value = ftpHost;
		}
		if (ftpUserName == null)
		{
			sqlCommand.Parameters[3].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[3].Value = ftpUserName;
		}
		if (ftpPassword == null)
		{
			sqlCommand.Parameters[4].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[4].Value = ftpPassword;
		}
		ConnectionState state = sqlCommand.Connection.State;
		if ((sqlCommand.Connection.State & ConnectionState.Open) != ConnectionState.Open)
		{
			sqlCommand.Connection.Open();
		}
		try
		{
			return sqlCommand.ExecuteNonQuery();
		}
		finally
		{
			if (state == ConnectionState.Closed)
			{
				sqlCommand.Connection.Close();
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	[HelpKeyword("vs.data.TableAdapter")]
	public virtual int ftpDownload(string ftpPath, string localPath, string ftpHost, string ftpUserName, string ftpPassword)
	{
		SqlCommand sqlCommand = (SqlCommand)CommandCollection[7];
		if (ftpPath == null)
		{
			sqlCommand.Parameters[1].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[1].Value = ftpPath;
		}
		if (localPath == null)
		{
			sqlCommand.Parameters[2].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[2].Value = localPath;
		}
		if (ftpHost == null)
		{
			sqlCommand.Parameters[3].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[3].Value = ftpHost;
		}
		if (ftpUserName == null)
		{
			sqlCommand.Parameters[4].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[4].Value = ftpUserName;
		}
		if (ftpPassword == null)
		{
			sqlCommand.Parameters[5].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[5].Value = ftpPassword;
		}
		ConnectionState state = sqlCommand.Connection.State;
		if ((sqlCommand.Connection.State & ConnectionState.Open) != ConnectionState.Open)
		{
			sqlCommand.Connection.Open();
		}
		try
		{
			return sqlCommand.ExecuteNonQuery();
		}
		finally
		{
			if (state == ConnectionState.Closed)
			{
				sqlCommand.Connection.Close();
			}
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	[HelpKeyword("vs.data.TableAdapter")]
	[DebuggerNonUserCode]
	public virtual int ftpDownloadAll(string ftpPath, string localPath, string destPath, string ftpHost, string ftpUserName, string ftpPassword)
	{
		SqlCommand sqlCommand = (SqlCommand)CommandCollection[8];
		if (ftpPath == null)
		{
			sqlCommand.Parameters[1].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[1].Value = ftpPath;
		}
		if (localPath == null)
		{
			sqlCommand.Parameters[2].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[2].Value = localPath;
		}
		if (destPath == null)
		{
			sqlCommand.Parameters[3].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[3].Value = destPath;
		}
		if (ftpHost == null)
		{
			sqlCommand.Parameters[4].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[4].Value = ftpHost;
		}
		if (ftpUserName == null)
		{
			sqlCommand.Parameters[5].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[5].Value = ftpUserName;
		}
		if (ftpPassword == null)
		{
			sqlCommand.Parameters[6].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[6].Value = ftpPassword;
		}
		ConnectionState state = sqlCommand.Connection.State;
		if ((sqlCommand.Connection.State & ConnectionState.Open) != ConnectionState.Open)
		{
			sqlCommand.Connection.Open();
		}
		try
		{
			return sqlCommand.ExecuteNonQuery();
		}
		finally
		{
			if (state == ConnectionState.Closed)
			{
				sqlCommand.Connection.Close();
			}
		}
	}

	[DebuggerNonUserCode]
	[HelpKeyword("vs.data.TableAdapter")]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	public virtual int ftpMoveFile(string srcPath, string destPath, string ftpHost, string ftpUserName, string ftpPassword)
	{
		SqlCommand sqlCommand = (SqlCommand)CommandCollection[9];
		if (srcPath == null)
		{
			sqlCommand.Parameters[1].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[1].Value = srcPath;
		}
		if (destPath == null)
		{
			sqlCommand.Parameters[2].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[2].Value = destPath;
		}
		if (ftpHost == null)
		{
			sqlCommand.Parameters[3].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[3].Value = ftpHost;
		}
		if (ftpUserName == null)
		{
			sqlCommand.Parameters[4].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[4].Value = ftpUserName;
		}
		if (ftpPassword == null)
		{
			sqlCommand.Parameters[5].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[5].Value = ftpPassword;
		}
		ConnectionState state = sqlCommand.Connection.State;
		if ((sqlCommand.Connection.State & ConnectionState.Open) != ConnectionState.Open)
		{
			sqlCommand.Connection.Open();
		}
		try
		{
			return sqlCommand.ExecuteNonQuery();
		}
		finally
		{
			if (state == ConnectionState.Closed)
			{
				sqlCommand.Connection.Close();
			}
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	[HelpKeyword("vs.data.TableAdapter")]
	[DebuggerNonUserCode]
	public virtual int ftpUpload(string ftpPath, string localPath, string ftpHost, string ftpUserName, string ftpPassword)
	{
		SqlCommand sqlCommand = (SqlCommand)CommandCollection[10];
		if (ftpPath == null)
		{
			sqlCommand.Parameters[1].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[1].Value = ftpPath;
		}
		if (localPath == null)
		{
			sqlCommand.Parameters[2].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[2].Value = localPath;
		}
		if (ftpHost == null)
		{
			sqlCommand.Parameters[3].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[3].Value = ftpHost;
		}
		if (ftpUserName == null)
		{
			sqlCommand.Parameters[4].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[4].Value = ftpUserName;
		}
		if (ftpPassword == null)
		{
			sqlCommand.Parameters[5].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[5].Value = ftpPassword;
		}
		ConnectionState state = sqlCommand.Connection.State;
		if ((sqlCommand.Connection.State & ConnectionState.Open) != ConnectionState.Open)
		{
			sqlCommand.Connection.Open();
		}
		try
		{
			return sqlCommand.ExecuteNonQuery();
		}
		finally
		{
			if (state == ConnectionState.Closed)
			{
				sqlCommand.Connection.Close();
			}
		}
	}

	[HelpKeyword("vs.data.TableAdapter")]
	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	public virtual int ftpUploadAll(string ftpPath, string localPath, string ftpHost, string ftpUserName, string ftpPassword)
	{
		SqlCommand sqlCommand = (SqlCommand)CommandCollection[11];
		if (ftpPath == null)
		{
			sqlCommand.Parameters[1].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[1].Value = ftpPath;
		}
		if (localPath == null)
		{
			sqlCommand.Parameters[2].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[2].Value = localPath;
		}
		if (ftpHost == null)
		{
			sqlCommand.Parameters[3].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[3].Value = ftpHost;
		}
		if (ftpUserName == null)
		{
			sqlCommand.Parameters[4].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[4].Value = ftpUserName;
		}
		if (ftpPassword == null)
		{
			sqlCommand.Parameters[5].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[5].Value = ftpPassword;
		}
		ConnectionState state = sqlCommand.Connection.State;
		if ((sqlCommand.Connection.State & ConnectionState.Open) != ConnectionState.Open)
		{
			sqlCommand.Connection.Open();
		}
		try
		{
			return sqlCommand.ExecuteNonQuery();
		}
		finally
		{
			if (state == ConnectionState.Closed)
			{
				sqlCommand.Connection.Close();
			}
		}
	}

	[HelpKeyword("vs.data.TableAdapter")]
	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	public virtual int InsertGenerator_SchemaSnapshot(string tableName, int? NoOfRecords)
	{
		SqlCommand sqlCommand = (SqlCommand)CommandCollection[12];
		if (tableName == null)
		{
			sqlCommand.Parameters[1].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[1].Value = tableName;
		}
		if (NoOfRecords.HasValue)
		{
			sqlCommand.Parameters[2].Value = NoOfRecords.Value;
		}
		else
		{
			sqlCommand.Parameters[2].Value = DBNull.Value;
		}
		ConnectionState state = sqlCommand.Connection.State;
		if ((sqlCommand.Connection.State & ConnectionState.Open) != ConnectionState.Open)
		{
			sqlCommand.Connection.Open();
		}
		try
		{
			return sqlCommand.ExecuteNonQuery();
		}
		finally
		{
			if (state == ConnectionState.Closed)
			{
				sqlCommand.Connection.Close();
			}
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	[DebuggerNonUserCode]
	[HelpKeyword("vs.data.TableAdapter")]
	public virtual int InsertGeneratorForDiscount(string tableName, string MasterField, string MasterID, int? SelectShopID)
	{
		SqlCommand sqlCommand = (SqlCommand)CommandCollection[13];
		if (tableName == null)
		{
			sqlCommand.Parameters[1].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[1].Value = tableName;
		}
		if (MasterField == null)
		{
			sqlCommand.Parameters[2].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[2].Value = MasterField;
		}
		if (MasterID == null)
		{
			sqlCommand.Parameters[3].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[3].Value = MasterID;
		}
		if (SelectShopID.HasValue)
		{
			sqlCommand.Parameters[4].Value = SelectShopID.Value;
		}
		else
		{
			sqlCommand.Parameters[4].Value = DBNull.Value;
		}
		ConnectionState state = sqlCommand.Connection.State;
		if ((sqlCommand.Connection.State & ConnectionState.Open) != ConnectionState.Open)
		{
			sqlCommand.Connection.Open();
		}
		try
		{
			return sqlCommand.ExecuteNonQuery();
		}
		finally
		{
			if (state == ConnectionState.Closed)
			{
				sqlCommand.Connection.Close();
			}
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	[DebuggerNonUserCode]
	[HelpKeyword("vs.data.TableAdapter")]
	public virtual int InsertGeneratorForDiscountForWebStore(string tableName, string MasterField, string MasterID, int? SelectShopID, string WebStoreID)
	{
		SqlCommand sqlCommand = (SqlCommand)CommandCollection[14];
		if (tableName == null)
		{
			sqlCommand.Parameters[1].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[1].Value = tableName;
		}
		if (MasterField == null)
		{
			sqlCommand.Parameters[2].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[2].Value = MasterField;
		}
		if (MasterID == null)
		{
			sqlCommand.Parameters[3].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[3].Value = MasterID;
		}
		if (SelectShopID.HasValue)
		{
			sqlCommand.Parameters[4].Value = SelectShopID.Value;
		}
		else
		{
			sqlCommand.Parameters[4].Value = DBNull.Value;
		}
		if (WebStoreID == null)
		{
			sqlCommand.Parameters[5].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[5].Value = WebStoreID;
		}
		ConnectionState state = sqlCommand.Connection.State;
		if ((sqlCommand.Connection.State & ConnectionState.Open) != ConnectionState.Open)
		{
			sqlCommand.Connection.Open();
		}
		try
		{
			return sqlCommand.ExecuteNonQuery();
		}
		finally
		{
			if (state == ConnectionState.Closed)
			{
				sqlCommand.Connection.Close();
			}
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	[HelpKeyword("vs.data.TableAdapter")]
	[DebuggerNonUserCode]
	public virtual int ListLocalServers()
	{
		SqlCommand sqlCommand = (SqlCommand)CommandCollection[15];
		ConnectionState state = sqlCommand.Connection.State;
		if ((sqlCommand.Connection.State & ConnectionState.Open) != ConnectionState.Open)
		{
			sqlCommand.Connection.Open();
		}
		try
		{
			return sqlCommand.ExecuteNonQuery();
		}
		finally
		{
			if (state == ConnectionState.Closed)
			{
				sqlCommand.Connection.Close();
			}
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	[HelpKeyword("vs.data.TableAdapter")]
	[DebuggerNonUserCode]
	public virtual int LogGeneratorForSalesLineItem(int? saleId, int? shopId, int? sale_line_item_id, int? SaleIdForInsertion)
	{
		SqlCommand sqlCommand = (SqlCommand)CommandCollection[16];
		if (saleId.HasValue)
		{
			sqlCommand.Parameters[1].Value = saleId.Value;
		}
		else
		{
			sqlCommand.Parameters[1].Value = DBNull.Value;
		}
		if (shopId.HasValue)
		{
			sqlCommand.Parameters[2].Value = shopId.Value;
		}
		else
		{
			sqlCommand.Parameters[2].Value = DBNull.Value;
		}
		if (sale_line_item_id.HasValue)
		{
			sqlCommand.Parameters[3].Value = sale_line_item_id.Value;
		}
		else
		{
			sqlCommand.Parameters[3].Value = DBNull.Value;
		}
		if (SaleIdForInsertion.HasValue)
		{
			sqlCommand.Parameters[4].Value = SaleIdForInsertion.Value;
		}
		else
		{
			sqlCommand.Parameters[4].Value = DBNull.Value;
		}
		ConnectionState state = sqlCommand.Connection.State;
		if ((sqlCommand.Connection.State & ConnectionState.Open) != ConnectionState.Open)
		{
			sqlCommand.Connection.Open();
		}
		try
		{
			return sqlCommand.ExecuteNonQuery();
		}
		finally
		{
			if (state == ConnectionState.Closed)
			{
				sqlCommand.Connection.Close();
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	[HelpKeyword("vs.data.TableAdapter")]
	public virtual int MoveFile(string filename, string Path)
	{
		SqlCommand sqlCommand = (SqlCommand)CommandCollection[17];
		if (filename == null)
		{
			sqlCommand.Parameters[1].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[1].Value = filename;
		}
		if (Path == null)
		{
			sqlCommand.Parameters[2].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[2].Value = Path;
		}
		ConnectionState state = sqlCommand.Connection.State;
		if ((sqlCommand.Connection.State & ConnectionState.Open) != ConnectionState.Open)
		{
			sqlCommand.Connection.Open();
		}
		try
		{
			return sqlCommand.ExecuteNonQuery();
		}
		finally
		{
			if (state == ConnectionState.Closed)
			{
				sqlCommand.Connection.Close();
			}
		}
	}

	[DebuggerNonUserCode]
	[HelpKeyword("vs.data.TableAdapter")]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	public virtual int SP_BuildInsertStatement(string Query)
	{
		SqlCommand sqlCommand = (SqlCommand)CommandCollection[18];
		if (Query == null)
		{
			sqlCommand.Parameters[1].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[1].Value = Query;
		}
		ConnectionState state = sqlCommand.Connection.State;
		if ((sqlCommand.Connection.State & ConnectionState.Open) != ConnectionState.Open)
		{
			sqlCommand.Connection.Open();
		}
		try
		{
			return sqlCommand.ExecuteNonQuery();
		}
		finally
		{
			if (state == ConnectionState.Closed)
			{
				sqlCommand.Connection.Close();
			}
		}
	}

	[DebuggerNonUserCode]
	[HelpKeyword("vs.data.TableAdapter")]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	public virtual int SP_ClosingInventory_ForBI(DateTime? ToDate)
	{
		SqlCommand sqlCommand = (SqlCommand)CommandCollection[19];
		if (ToDate.HasValue)
		{
			sqlCommand.Parameters[1].Value = ToDate.Value;
		}
		else
		{
			sqlCommand.Parameters[1].Value = DBNull.Value;
		}
		ConnectionState state = sqlCommand.Connection.State;
		if ((sqlCommand.Connection.State & ConnectionState.Open) != ConnectionState.Open)
		{
			sqlCommand.Connection.Open();
		}
		try
		{
			return sqlCommand.ExecuteNonQuery();
		}
		finally
		{
			if (state == ConnectionState.Closed)
			{
				sqlCommand.Connection.Close();
			}
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	[DebuggerNonUserCode]
	[HelpKeyword("vs.data.TableAdapter")]
	public virtual int SP_DailyReconciliation(DateTime? ToDate, int? ShopId, string StrCriteria)
	{
		SqlCommand sqlCommand = (SqlCommand)CommandCollection[20];
		if (ToDate.HasValue)
		{
			sqlCommand.Parameters[1].Value = ToDate.Value;
		}
		else
		{
			sqlCommand.Parameters[1].Value = DBNull.Value;
		}
		if (ShopId.HasValue)
		{
			sqlCommand.Parameters[2].Value = ShopId.Value;
		}
		else
		{
			sqlCommand.Parameters[2].Value = DBNull.Value;
		}
		if (StrCriteria == null)
		{
			sqlCommand.Parameters[3].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[3].Value = StrCriteria;
		}
		ConnectionState state = sqlCommand.Connection.State;
		if ((sqlCommand.Connection.State & ConnectionState.Open) != ConnectionState.Open)
		{
			sqlCommand.Connection.Open();
		}
		try
		{
			return sqlCommand.ExecuteNonQuery();
		}
		finally
		{
			if (state == ConnectionState.Closed)
			{
				sqlCommand.Connection.Close();
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	[HelpKeyword("vs.data.TableAdapter")]
	public virtual int Sp_DecryptByPassphrase()
	{
		SqlCommand sqlCommand = (SqlCommand)CommandCollection[21];
		ConnectionState state = sqlCommand.Connection.State;
		if ((sqlCommand.Connection.State & ConnectionState.Open) != ConnectionState.Open)
		{
			sqlCommand.Connection.Open();
		}
		try
		{
			return sqlCommand.ExecuteNonQuery();
		}
		finally
		{
			if (state == ConnectionState.Closed)
			{
				sqlCommand.Connection.Close();
			}
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	[HelpKeyword("vs.data.TableAdapter")]
	[DebuggerNonUserCode]
	public virtual int SP_DispatchManagment(int? TransType, string FromDate, string ToDate, string BatchNoFrom, string BatchNoTo, string GatePassNo)
	{
		SqlCommand sqlCommand = (SqlCommand)CommandCollection[22];
		if (TransType.HasValue)
		{
			sqlCommand.Parameters[1].Value = TransType.Value;
		}
		else
		{
			sqlCommand.Parameters[1].Value = DBNull.Value;
		}
		if (FromDate == null)
		{
			sqlCommand.Parameters[2].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[2].Value = FromDate;
		}
		if (ToDate == null)
		{
			sqlCommand.Parameters[3].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[3].Value = ToDate;
		}
		if (BatchNoFrom == null)
		{
			sqlCommand.Parameters[4].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[4].Value = BatchNoFrom;
		}
		if (BatchNoTo == null)
		{
			sqlCommand.Parameters[5].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[5].Value = BatchNoTo;
		}
		if (GatePassNo == null)
		{
			sqlCommand.Parameters[6].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[6].Value = GatePassNo;
		}
		ConnectionState state = sqlCommand.Connection.State;
		if ((sqlCommand.Connection.State & ConnectionState.Open) != ConnectionState.Open)
		{
			sqlCommand.Connection.Open();
		}
		try
		{
			return sqlCommand.ExecuteNonQuery();
		}
		finally
		{
			if (state == ConnectionState.Closed)
			{
				sqlCommand.Connection.Close();
			}
		}
	}

	[HelpKeyword("vs.data.TableAdapter")]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	[DebuggerNonUserCode]
	public virtual int sp_DSync_ProcessReceivedLog()
	{
		SqlCommand sqlCommand = (SqlCommand)CommandCollection[23];
		ConnectionState state = sqlCommand.Connection.State;
		if ((sqlCommand.Connection.State & ConnectionState.Open) != ConnectionState.Open)
		{
			sqlCommand.Connection.Open();
		}
		try
		{
			return sqlCommand.ExecuteNonQuery();
		}
		finally
		{
			if (state == ConnectionState.Closed)
			{
				sqlCommand.Connection.Close();
			}
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	[DebuggerNonUserCode]
	[HelpKeyword("vs.data.TableAdapter")]
	public virtual int sp_DSync_ProcessReceivedLogFranchise()
	{
		SqlCommand sqlCommand = (SqlCommand)CommandCollection[24];
		ConnectionState state = sqlCommand.Connection.State;
		if ((sqlCommand.Connection.State & ConnectionState.Open) != ConnectionState.Open)
		{
			sqlCommand.Connection.Open();
		}
		try
		{
			return sqlCommand.ExecuteNonQuery();
		}
		finally
		{
			if (state == ConnectionState.Closed)
			{
				sqlCommand.Connection.Close();
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	[HelpKeyword("vs.data.TableAdapter")]
	public virtual int sp_DSync_ProcessReceivedLogHO(int? ShopId)
	{
		SqlCommand sqlCommand = (SqlCommand)CommandCollection[25];
		if (ShopId.HasValue)
		{
			sqlCommand.Parameters[1].Value = ShopId.Value;
		}
		else
		{
			sqlCommand.Parameters[1].Value = DBNull.Value;
		}
		ConnectionState state = sqlCommand.Connection.State;
		if ((sqlCommand.Connection.State & ConnectionState.Open) != ConnectionState.Open)
		{
			sqlCommand.Connection.Open();
		}
		try
		{
			return sqlCommand.ExecuteNonQuery();
		}
		finally
		{
			if (state == ConnectionState.Closed)
			{
				sqlCommand.Connection.Close();
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	[HelpKeyword("vs.data.TableAdapter")]
	public virtual int Sp_ExcessPOReport(string SummaryOption, string ShopId, string StrCriteria, string StartDate, string EndDate)
	{
		SqlCommand sqlCommand = (SqlCommand)CommandCollection[26];
		if (SummaryOption == null)
		{
			sqlCommand.Parameters[1].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[1].Value = SummaryOption;
		}
		if (ShopId == null)
		{
			sqlCommand.Parameters[2].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[2].Value = ShopId;
		}
		if (StrCriteria == null)
		{
			sqlCommand.Parameters[3].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[3].Value = StrCriteria;
		}
		if (StartDate == null)
		{
			sqlCommand.Parameters[4].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[4].Value = StartDate;
		}
		if (EndDate == null)
		{
			sqlCommand.Parameters[5].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[5].Value = EndDate;
		}
		ConnectionState state = sqlCommand.Connection.State;
		if ((sqlCommand.Connection.State & ConnectionState.Open) != ConnectionState.Open)
		{
			sqlCommand.Connection.Open();
		}
		try
		{
			return sqlCommand.ExecuteNonQuery();
		}
		finally
		{
			if (state == ConnectionState.Closed)
			{
				sqlCommand.Connection.Close();
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	[HelpKeyword("vs.data.TableAdapter")]
	public virtual int Sp_Get_AvailabilityReportData_Detail(string FromDate, string ToDate, string LineItemIds, string ShopID, string ViewOption, int? ShopIDLenght, int? numOfDays, decimal? StockDays, string PPIds)
	{
		SqlCommand sqlCommand = (SqlCommand)CommandCollection[27];
		if (FromDate == null)
		{
			sqlCommand.Parameters[1].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[1].Value = FromDate;
		}
		if (ToDate == null)
		{
			sqlCommand.Parameters[2].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[2].Value = ToDate;
		}
		if (LineItemIds == null)
		{
			sqlCommand.Parameters[3].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[3].Value = LineItemIds;
		}
		if (ShopID == null)
		{
			sqlCommand.Parameters[4].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[4].Value = ShopID;
		}
		if (ViewOption == null)
		{
			sqlCommand.Parameters[5].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[5].Value = ViewOption;
		}
		if (ShopIDLenght.HasValue)
		{
			sqlCommand.Parameters[6].Value = ShopIDLenght.Value;
		}
		else
		{
			sqlCommand.Parameters[6].Value = DBNull.Value;
		}
		if (numOfDays.HasValue)
		{
			sqlCommand.Parameters[7].Value = numOfDays.Value;
		}
		else
		{
			sqlCommand.Parameters[7].Value = DBNull.Value;
		}
		if (StockDays.HasValue)
		{
			sqlCommand.Parameters[8].Value = StockDays.Value;
		}
		else
		{
			sqlCommand.Parameters[8].Value = DBNull.Value;
		}
		if (PPIds == null)
		{
			sqlCommand.Parameters[9].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[9].Value = PPIds;
		}
		ConnectionState state = sqlCommand.Connection.State;
		if ((sqlCommand.Connection.State & ConnectionState.Open) != ConnectionState.Open)
		{
			sqlCommand.Connection.Open();
		}
		try
		{
			return sqlCommand.ExecuteNonQuery();
		}
		finally
		{
			if (state == ConnectionState.Closed)
			{
				sqlCommand.Connection.Close();
			}
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	[HelpKeyword("vs.data.TableAdapter")]
	[DebuggerNonUserCode]
	public virtual int SP_Get_DiscountedPrice(int? ShopID, DateTime? Disc_Start_Date, DateTime? Disc_End_Date)
	{
		SqlCommand sqlCommand = (SqlCommand)CommandCollection[28];
		if (ShopID.HasValue)
		{
			sqlCommand.Parameters[1].Value = ShopID.Value;
		}
		else
		{
			sqlCommand.Parameters[1].Value = DBNull.Value;
		}
		if (Disc_Start_Date.HasValue)
		{
			sqlCommand.Parameters[2].Value = Disc_Start_Date.Value;
		}
		else
		{
			sqlCommand.Parameters[2].Value = DBNull.Value;
		}
		if (Disc_End_Date.HasValue)
		{
			sqlCommand.Parameters[3].Value = Disc_End_Date.Value;
		}
		else
		{
			sqlCommand.Parameters[3].Value = DBNull.Value;
		}
		ConnectionState state = sqlCommand.Connection.State;
		if ((sqlCommand.Connection.State & ConnectionState.Open) != ConnectionState.Open)
		{
			sqlCommand.Connection.Open();
		}
		try
		{
			return sqlCommand.ExecuteNonQuery();
		}
		finally
		{
			if (state == ConnectionState.Closed)
			{
				sqlCommand.Connection.Close();
			}
		}
	}

	[HelpKeyword("vs.data.TableAdapter")]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	[DebuggerNonUserCode]
	public virtual int SP_Get_Item_MultipleShops(DateTime? ToDate, string ShopIds, int? ShopIDLenght, string ViewOption)
	{
		SqlCommand sqlCommand = (SqlCommand)CommandCollection[29];
		if (ToDate.HasValue)
		{
			sqlCommand.Parameters[1].Value = ToDate.Value;
		}
		else
		{
			sqlCommand.Parameters[1].Value = DBNull.Value;
		}
		if (ShopIds == null)
		{
			sqlCommand.Parameters[2].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[2].Value = ShopIds;
		}
		if (ShopIDLenght.HasValue)
		{
			sqlCommand.Parameters[3].Value = ShopIDLenght.Value;
		}
		else
		{
			sqlCommand.Parameters[3].Value = DBNull.Value;
		}
		if (ViewOption == null)
		{
			sqlCommand.Parameters[4].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[4].Value = ViewOption;
		}
		ConnectionState state = sqlCommand.Connection.State;
		if ((sqlCommand.Connection.State & ConnectionState.Open) != ConnectionState.Open)
		{
			sqlCommand.Connection.Open();
		}
		try
		{
			return sqlCommand.ExecuteNonQuery();
		}
		finally
		{
			if (state == ConnectionState.Closed)
			{
				sqlCommand.Connection.Close();
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	[HelpKeyword("vs.data.TableAdapter")]
	public virtual int SP_Get_ItemClosingBalance_MultipleShops(DateTime? ToDate, string ShopIds, int? ShopIDLenght, string ViewOption, string Cost)
	{
		SqlCommand sqlCommand = (SqlCommand)CommandCollection[30];
		if (ToDate.HasValue)
		{
			sqlCommand.Parameters[1].Value = ToDate.Value;
		}
		else
		{
			sqlCommand.Parameters[1].Value = DBNull.Value;
		}
		if (ShopIds == null)
		{
			sqlCommand.Parameters[2].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[2].Value = ShopIds;
		}
		if (ShopIDLenght.HasValue)
		{
			sqlCommand.Parameters[3].Value = ShopIDLenght.Value;
		}
		else
		{
			sqlCommand.Parameters[3].Value = DBNull.Value;
		}
		if (ViewOption == null)
		{
			sqlCommand.Parameters[4].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[4].Value = ViewOption;
		}
		if (Cost == null)
		{
			sqlCommand.Parameters[5].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[5].Value = Cost;
		}
		ConnectionState state = sqlCommand.Connection.State;
		if ((sqlCommand.Connection.State & ConnectionState.Open) != ConnectionState.Open)
		{
			sqlCommand.Connection.Open();
		}
		try
		{
			return sqlCommand.ExecuteNonQuery();
		}
		finally
		{
			if (state == ConnectionState.Closed)
			{
				sqlCommand.Connection.Close();
			}
		}
	}

	[HelpKeyword("vs.data.TableAdapter")]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	[DebuggerNonUserCode]
	public virtual int SP_Get_StockSumforShop(DateTime? ToDate, string ShopIds, int? ShopIDLenght, string ViewOption, string Cost)
	{
		SqlCommand sqlCommand = (SqlCommand)CommandCollection[31];
		if (ToDate.HasValue)
		{
			sqlCommand.Parameters[1].Value = ToDate.Value;
		}
		else
		{
			sqlCommand.Parameters[1].Value = DBNull.Value;
		}
		if (ShopIds == null)
		{
			sqlCommand.Parameters[2].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[2].Value = ShopIds;
		}
		if (ShopIDLenght.HasValue)
		{
			sqlCommand.Parameters[3].Value = ShopIDLenght.Value;
		}
		else
		{
			sqlCommand.Parameters[3].Value = DBNull.Value;
		}
		if (ViewOption == null)
		{
			sqlCommand.Parameters[4].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[4].Value = ViewOption;
		}
		if (Cost == null)
		{
			sqlCommand.Parameters[5].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[5].Value = Cost;
		}
		ConnectionState state = sqlCommand.Connection.State;
		if ((sqlCommand.Connection.State & ConnectionState.Open) != ConnectionState.Open)
		{
			sqlCommand.Connection.Open();
		}
		try
		{
			return sqlCommand.ExecuteNonQuery();
		}
		finally
		{
			if (state == ConnectionState.Closed)
			{
				sqlCommand.Connection.Close();
			}
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	[DebuggerNonUserCode]
	[HelpKeyword("vs.data.TableAdapter")]
	public virtual int sp_GetCardTransDetail(string FromDate, string ToDate, int? cboType, string ShopIDs, bool? IsCardNo, string CardNo)
	{
		SqlCommand sqlCommand = (SqlCommand)CommandCollection[32];
		if (FromDate == null)
		{
			sqlCommand.Parameters[1].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[1].Value = FromDate;
		}
		if (ToDate == null)
		{
			sqlCommand.Parameters[2].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[2].Value = ToDate;
		}
		if (cboType.HasValue)
		{
			sqlCommand.Parameters[3].Value = cboType.Value;
		}
		else
		{
			sqlCommand.Parameters[3].Value = DBNull.Value;
		}
		if (ShopIDs == null)
		{
			sqlCommand.Parameters[4].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[4].Value = ShopIDs;
		}
		if (IsCardNo.HasValue)
		{
			sqlCommand.Parameters[5].Value = IsCardNo.Value;
		}
		else
		{
			sqlCommand.Parameters[5].Value = DBNull.Value;
		}
		if (CardNo == null)
		{
			sqlCommand.Parameters[6].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[6].Value = CardNo;
		}
		ConnectionState state = sqlCommand.Connection.State;
		if ((sqlCommand.Connection.State & ConnectionState.Open) != ConnectionState.Open)
		{
			sqlCommand.Connection.Open();
		}
		try
		{
			return sqlCommand.ExecuteNonQuery();
		}
		finally
		{
			if (state == ConnectionState.Closed)
			{
				sqlCommand.Connection.Close();
			}
		}
	}

	[HelpKeyword("vs.data.TableAdapter")]
	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	public virtual int SP_GetID(string TableName, string ID, string WhereClause)
	{
		SqlCommand sqlCommand = (SqlCommand)CommandCollection[33];
		if (TableName == null)
		{
			sqlCommand.Parameters[1].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[1].Value = TableName;
		}
		if (ID == null)
		{
			sqlCommand.Parameters[2].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[2].Value = ID;
		}
		if (WhereClause == null)
		{
			sqlCommand.Parameters[3].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[3].Value = WhereClause;
		}
		ConnectionState state = sqlCommand.Connection.State;
		if ((sqlCommand.Connection.State & ConnectionState.Open) != ConnectionState.Open)
		{
			sqlCommand.Connection.Open();
		}
		try
		{
			return sqlCommand.ExecuteNonQuery();
		}
		finally
		{
			if (state == ConnectionState.Closed)
			{
				sqlCommand.Connection.Close();
			}
		}
	}

	[HelpKeyword("vs.data.TableAdapter")]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	[DebuggerNonUserCode]
	public virtual int Sp_GLVoucherHistory(decimal? voucherNo, string VoucherFromDate, string VoucherToDate, decimal? VoucherType)
	{
		SqlCommand sqlCommand = (SqlCommand)CommandCollection[34];
		if (voucherNo.HasValue)
		{
			sqlCommand.Parameters[1].Value = voucherNo.Value;
		}
		else
		{
			sqlCommand.Parameters[1].Value = DBNull.Value;
		}
		if (VoucherFromDate == null)
		{
			sqlCommand.Parameters[2].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[2].Value = VoucherFromDate;
		}
		if (VoucherToDate == null)
		{
			sqlCommand.Parameters[3].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[3].Value = VoucherToDate;
		}
		if (VoucherType.HasValue)
		{
			sqlCommand.Parameters[4].Value = VoucherType.Value;
		}
		else
		{
			sqlCommand.Parameters[4].Value = DBNull.Value;
		}
		ConnectionState state = sqlCommand.Connection.State;
		if ((sqlCommand.Connection.State & ConnectionState.Open) != ConnectionState.Open)
		{
			sqlCommand.Connection.Open();
		}
		try
		{
			return sqlCommand.ExecuteNonQuery();
		}
		finally
		{
			if (state == ConnectionState.Closed)
			{
				sqlCommand.Connection.Close();
			}
		}
	}

	[DebuggerNonUserCode]
	[HelpKeyword("vs.data.TableAdapter")]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	public virtual int sp_InsertCustomerOpeningBalance(DateTime? TransDate, int? MemberId, int? MemberNO, int? SupplierID, int? ShopId, DateTime? SaleDate, int? UserID, int? GRNId, string Type)
	{
		SqlCommand sqlCommand = (SqlCommand)CommandCollection[35];
		if (TransDate.HasValue)
		{
			sqlCommand.Parameters[1].Value = TransDate.Value;
		}
		else
		{
			sqlCommand.Parameters[1].Value = DBNull.Value;
		}
		if (MemberId.HasValue)
		{
			sqlCommand.Parameters[2].Value = MemberId.Value;
		}
		else
		{
			sqlCommand.Parameters[2].Value = DBNull.Value;
		}
		if (MemberNO.HasValue)
		{
			sqlCommand.Parameters[3].Value = MemberNO.Value;
		}
		else
		{
			sqlCommand.Parameters[3].Value = DBNull.Value;
		}
		if (SupplierID.HasValue)
		{
			sqlCommand.Parameters[4].Value = SupplierID.Value;
		}
		else
		{
			sqlCommand.Parameters[4].Value = DBNull.Value;
		}
		if (ShopId.HasValue)
		{
			sqlCommand.Parameters[5].Value = ShopId.Value;
		}
		else
		{
			sqlCommand.Parameters[5].Value = DBNull.Value;
		}
		if (SaleDate.HasValue)
		{
			sqlCommand.Parameters[6].Value = SaleDate.Value;
		}
		else
		{
			sqlCommand.Parameters[6].Value = DBNull.Value;
		}
		if (UserID.HasValue)
		{
			sqlCommand.Parameters[7].Value = UserID.Value;
		}
		else
		{
			sqlCommand.Parameters[7].Value = DBNull.Value;
		}
		if (GRNId.HasValue)
		{
			sqlCommand.Parameters[8].Value = GRNId.Value;
		}
		else
		{
			sqlCommand.Parameters[8].Value = DBNull.Value;
		}
		if (Type == null)
		{
			sqlCommand.Parameters[9].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[9].Value = Type;
		}
		ConnectionState state = sqlCommand.Connection.State;
		if ((sqlCommand.Connection.State & ConnectionState.Open) != ConnectionState.Open)
		{
			sqlCommand.Connection.Open();
		}
		try
		{
			return sqlCommand.ExecuteNonQuery();
		}
		finally
		{
			if (state == ConnectionState.Closed)
			{
				sqlCommand.Connection.Close();
			}
		}
	}

	[HelpKeyword("vs.data.TableAdapter")]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	[DebuggerNonUserCode]
	public virtual int sp_LoadPayments(int? Location_ID, int? Detail_ID, bool? blnWhere, DateTime? FromDate, DateTime? ToDate, string colDate)
	{
		SqlCommand sqlCommand = (SqlCommand)CommandCollection[36];
		if (Location_ID.HasValue)
		{
			sqlCommand.Parameters[1].Value = Location_ID.Value;
		}
		else
		{
			sqlCommand.Parameters[1].Value = DBNull.Value;
		}
		if (Detail_ID.HasValue)
		{
			sqlCommand.Parameters[2].Value = Detail_ID.Value;
		}
		else
		{
			sqlCommand.Parameters[2].Value = DBNull.Value;
		}
		if (blnWhere.HasValue)
		{
			sqlCommand.Parameters[3].Value = blnWhere.Value;
		}
		else
		{
			sqlCommand.Parameters[3].Value = DBNull.Value;
		}
		if (FromDate.HasValue)
		{
			sqlCommand.Parameters[4].Value = FromDate.Value;
		}
		else
		{
			sqlCommand.Parameters[4].Value = DBNull.Value;
		}
		if (ToDate.HasValue)
		{
			sqlCommand.Parameters[5].Value = ToDate.Value;
		}
		else
		{
			sqlCommand.Parameters[5].Value = DBNull.Value;
		}
		if (colDate == null)
		{
			sqlCommand.Parameters[6].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[6].Value = colDate;
		}
		ConnectionState state = sqlCommand.Connection.State;
		if ((sqlCommand.Connection.State & ConnectionState.Open) != ConnectionState.Open)
		{
			sqlCommand.Connection.Open();
		}
		try
		{
			return sqlCommand.ExecuteNonQuery();
		}
		finally
		{
			if (state == ConnectionState.Closed)
			{
				sqlCommand.Connection.Close();
			}
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	[HelpKeyword("vs.data.TableAdapter")]
	[DebuggerNonUserCode]
	public virtual int sp_LoadReceipts(int? Location_ID, int? Detail_ID, bool? blnWhere, DateTime? FromDate, DateTime? ToDate, string colDate)
	{
		SqlCommand sqlCommand = (SqlCommand)CommandCollection[37];
		if (Location_ID.HasValue)
		{
			sqlCommand.Parameters[1].Value = Location_ID.Value;
		}
		else
		{
			sqlCommand.Parameters[1].Value = DBNull.Value;
		}
		if (Detail_ID.HasValue)
		{
			sqlCommand.Parameters[2].Value = Detail_ID.Value;
		}
		else
		{
			sqlCommand.Parameters[2].Value = DBNull.Value;
		}
		if (blnWhere.HasValue)
		{
			sqlCommand.Parameters[3].Value = blnWhere.Value;
		}
		else
		{
			sqlCommand.Parameters[3].Value = DBNull.Value;
		}
		if (FromDate.HasValue)
		{
			sqlCommand.Parameters[4].Value = FromDate.Value;
		}
		else
		{
			sqlCommand.Parameters[4].Value = DBNull.Value;
		}
		if (ToDate.HasValue)
		{
			sqlCommand.Parameters[5].Value = ToDate.Value;
		}
		else
		{
			sqlCommand.Parameters[5].Value = DBNull.Value;
		}
		if (colDate == null)
		{
			sqlCommand.Parameters[6].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[6].Value = colDate;
		}
		ConnectionState state = sqlCommand.Connection.State;
		if ((sqlCommand.Connection.State & ConnectionState.Open) != ConnectionState.Open)
		{
			sqlCommand.Connection.Open();
		}
		try
		{
			return sqlCommand.ExecuteNonQuery();
		}
		finally
		{
			if (state == ConnectionState.Closed)
			{
				sqlCommand.Connection.Close();
			}
		}
	}

	[HelpKeyword("vs.data.TableAdapter")]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	[DebuggerNonUserCode]
	public virtual int sp_MaxFileNo(string PathName, string CMDShellChk, ref int? MaxFileNo)
	{
		SqlCommand sqlCommand = (SqlCommand)CommandCollection[38];
		if (PathName == null)
		{
			sqlCommand.Parameters[1].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[1].Value = PathName;
		}
		if (CMDShellChk == null)
		{
			sqlCommand.Parameters[2].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[2].Value = CMDShellChk;
		}
		if (MaxFileNo.HasValue)
		{
			sqlCommand.Parameters[3].Value = MaxFileNo.Value;
		}
		else
		{
			sqlCommand.Parameters[3].Value = DBNull.Value;
		}
		ConnectionState state = sqlCommand.Connection.State;
		if ((sqlCommand.Connection.State & ConnectionState.Open) != ConnectionState.Open)
		{
			sqlCommand.Connection.Open();
		}
		int result;
		try
		{
			result = sqlCommand.ExecuteNonQuery();
		}
		finally
		{
			if (state == ConnectionState.Closed)
			{
				sqlCommand.Connection.Close();
			}
		}
		if (sqlCommand.Parameters[3].Value == null || (((object)sqlCommand.Parameters[3].Value.GetType() == typeof(DBNull)) ? true : false))
		{
			MaxFileNo = null;
		}
		else
		{
			MaxFileNo = Conversions.ToInteger(sqlCommand.Parameters[3].Value);
		}
		return result;
	}

	[HelpKeyword("vs.data.TableAdapter")]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	[DebuggerNonUserCode]
	public virtual int sp_MaxFileNoForHO(string CMDShellChk, string PathName, string ShopCode, ref int? MaxFileNo)
	{
		SqlCommand sqlCommand = (SqlCommand)CommandCollection[39];
		if (CMDShellChk == null)
		{
			sqlCommand.Parameters[1].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[1].Value = CMDShellChk;
		}
		if (PathName == null)
		{
			sqlCommand.Parameters[2].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[2].Value = PathName;
		}
		if (ShopCode == null)
		{
			sqlCommand.Parameters[3].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[3].Value = ShopCode;
		}
		if (MaxFileNo.HasValue)
		{
			sqlCommand.Parameters[4].Value = MaxFileNo.Value;
		}
		else
		{
			sqlCommand.Parameters[4].Value = DBNull.Value;
		}
		ConnectionState state = sqlCommand.Connection.State;
		if ((sqlCommand.Connection.State & ConnectionState.Open) != ConnectionState.Open)
		{
			sqlCommand.Connection.Open();
		}
		int result;
		try
		{
			result = sqlCommand.ExecuteNonQuery();
		}
		finally
		{
			if (state == ConnectionState.Closed)
			{
				sqlCommand.Connection.Close();
			}
		}
		if (sqlCommand.Parameters[4].Value == null || (((object)sqlCommand.Parameters[4].Value.GetType() == typeof(DBNull)) ? true : false))
		{
			MaxFileNo = null;
		}
		else
		{
			MaxFileNo = Conversions.ToInteger(sqlCommand.Parameters[4].Value);
		}
		return result;
	}

	[DebuggerNonUserCode]
	[HelpKeyword("vs.data.TableAdapter")]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	public virtual int sp_mmInProcessWOCost(string strCriteria)
	{
		SqlCommand sqlCommand = (SqlCommand)CommandCollection[40];
		if (strCriteria == null)
		{
			sqlCommand.Parameters[1].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[1].Value = strCriteria;
		}
		ConnectionState state = sqlCommand.Connection.State;
		if ((sqlCommand.Connection.State & ConnectionState.Open) != ConnectionState.Open)
		{
			sqlCommand.Connection.Open();
		}
		try
		{
			return sqlCommand.ExecuteNonQuery();
		}
		finally
		{
			if (state == ConnectionState.Closed)
			{
				sqlCommand.Connection.Close();
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	[HelpKeyword("vs.data.TableAdapter")]
	public virtual int sp_mmrptWorkOrder(decimal? WorkOrderId)
	{
		SqlCommand sqlCommand = (SqlCommand)CommandCollection[41];
		if (WorkOrderId.HasValue)
		{
			sqlCommand.Parameters[1].Value = WorkOrderId.Value;
		}
		else
		{
			sqlCommand.Parameters[1].Value = DBNull.Value;
		}
		ConnectionState state = sqlCommand.Connection.State;
		if ((sqlCommand.Connection.State & ConnectionState.Open) != ConnectionState.Open)
		{
			sqlCommand.Connection.Open();
		}
		try
		{
			return sqlCommand.ExecuteNonQuery();
		}
		finally
		{
			if (state == ConnectionState.Closed)
			{
				sqlCommand.Connection.Close();
			}
		}
	}

	[DebuggerNonUserCode]
	[HelpKeyword("vs.data.TableAdapter")]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	public virtual int SP_MonthlySaleStock(DateTime? FromDate, DateTime? ToDate, int? ShopId)
	{
		SqlCommand sqlCommand = (SqlCommand)CommandCollection[42];
		if (FromDate.HasValue)
		{
			sqlCommand.Parameters[1].Value = FromDate.Value;
		}
		else
		{
			sqlCommand.Parameters[1].Value = DBNull.Value;
		}
		if (ToDate.HasValue)
		{
			sqlCommand.Parameters[2].Value = ToDate.Value;
		}
		else
		{
			sqlCommand.Parameters[2].Value = DBNull.Value;
		}
		if (ShopId.HasValue)
		{
			sqlCommand.Parameters[3].Value = ShopId.Value;
		}
		else
		{
			sqlCommand.Parameters[3].Value = DBNull.Value;
		}
		ConnectionState state = sqlCommand.Connection.State;
		if ((sqlCommand.Connection.State & ConnectionState.Open) != ConnectionState.Open)
		{
			sqlCommand.Connection.Open();
		}
		try
		{
			return sqlCommand.ExecuteNonQuery();
		}
		finally
		{
			if (state == ConnectionState.Closed)
			{
				sqlCommand.Connection.Close();
			}
		}
	}

	[HelpKeyword("vs.data.TableAdapter")]
	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	public virtual int SP_OfflineTillSessions(string ShopID, string UserID, string SourceDB, string DestinationDB, string SessionStartedBy, ref int? SessionID)
	{
		SqlCommand sqlCommand = (SqlCommand)CommandCollection[43];
		if (ShopID == null)
		{
			sqlCommand.Parameters[1].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[1].Value = ShopID;
		}
		if (UserID == null)
		{
			sqlCommand.Parameters[2].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[2].Value = UserID;
		}
		if (SourceDB == null)
		{
			sqlCommand.Parameters[3].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[3].Value = SourceDB;
		}
		if (DestinationDB == null)
		{
			sqlCommand.Parameters[4].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[4].Value = DestinationDB;
		}
		if (SessionStartedBy == null)
		{
			sqlCommand.Parameters[5].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[5].Value = SessionStartedBy;
		}
		if (SessionID.HasValue)
		{
			sqlCommand.Parameters[6].Value = SessionID.Value;
		}
		else
		{
			sqlCommand.Parameters[6].Value = DBNull.Value;
		}
		ConnectionState state = sqlCommand.Connection.State;
		if ((sqlCommand.Connection.State & ConnectionState.Open) != ConnectionState.Open)
		{
			sqlCommand.Connection.Open();
		}
		int result;
		try
		{
			result = sqlCommand.ExecuteNonQuery();
		}
		finally
		{
			if (state == ConnectionState.Closed)
			{
				sqlCommand.Connection.Close();
			}
		}
		if (sqlCommand.Parameters[6].Value == null || (((object)sqlCommand.Parameters[6].Value.GetType() == typeof(DBNull)) ? true : false))
		{
			SessionID = null;
		}
		else
		{
			SessionID = Conversions.ToInteger(sqlCommand.Parameters[6].Value);
		}
		return result;
	}

	[DebuggerNonUserCode]
	[HelpKeyword("vs.data.TableAdapter")]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	public virtual int Sp_PoIntransit(string SummaryOption, string ShopId, string StrCriteria, string StrPOincludedInGRN, string StartDate, string EndDate)
	{
		SqlCommand sqlCommand = (SqlCommand)CommandCollection[44];
		if (SummaryOption == null)
		{
			sqlCommand.Parameters[1].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[1].Value = SummaryOption;
		}
		if (ShopId == null)
		{
			sqlCommand.Parameters[2].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[2].Value = ShopId;
		}
		if (StrCriteria == null)
		{
			sqlCommand.Parameters[3].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[3].Value = StrCriteria;
		}
		if (StrPOincludedInGRN == null)
		{
			sqlCommand.Parameters[4].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[4].Value = StrPOincludedInGRN;
		}
		if (StartDate == null)
		{
			sqlCommand.Parameters[5].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[5].Value = StartDate;
		}
		if (EndDate == null)
		{
			sqlCommand.Parameters[6].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[6].Value = EndDate;
		}
		ConnectionState state = sqlCommand.Connection.State;
		if ((sqlCommand.Connection.State & ConnectionState.Open) != ConnectionState.Open)
		{
			sqlCommand.Connection.Open();
		}
		try
		{
			return sqlCommand.ExecuteNonQuery();
		}
		finally
		{
			if (state == ConnectionState.Closed)
			{
				sqlCommand.Connection.Close();
			}
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	[DebuggerNonUserCode]
	[HelpKeyword("vs.data.TableAdapter")]
	public virtual int sp_PostDatedCheques(string FromDate, string ToDate, int? Post, int? Other_voucher, int? Bank_ID, int? Location_ID, string ChequeType)
	{
		SqlCommand sqlCommand = (SqlCommand)CommandCollection[45];
		if (FromDate == null)
		{
			sqlCommand.Parameters[1].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[1].Value = FromDate;
		}
		if (ToDate == null)
		{
			sqlCommand.Parameters[2].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[2].Value = ToDate;
		}
		if (Post.HasValue)
		{
			sqlCommand.Parameters[3].Value = Post.Value;
		}
		else
		{
			sqlCommand.Parameters[3].Value = DBNull.Value;
		}
		if (Other_voucher.HasValue)
		{
			sqlCommand.Parameters[4].Value = Other_voucher.Value;
		}
		else
		{
			sqlCommand.Parameters[4].Value = DBNull.Value;
		}
		if (Bank_ID.HasValue)
		{
			sqlCommand.Parameters[5].Value = Bank_ID.Value;
		}
		else
		{
			sqlCommand.Parameters[5].Value = DBNull.Value;
		}
		if (Location_ID.HasValue)
		{
			sqlCommand.Parameters[6].Value = Location_ID.Value;
		}
		else
		{
			sqlCommand.Parameters[6].Value = DBNull.Value;
		}
		if (ChequeType == null)
		{
			sqlCommand.Parameters[7].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[7].Value = ChequeType;
		}
		ConnectionState state = sqlCommand.Connection.State;
		if ((sqlCommand.Connection.State & ConnectionState.Open) != ConnectionState.Open)
		{
			sqlCommand.Connection.Open();
		}
		try
		{
			return sqlCommand.ExecuteNonQuery();
		}
		finally
		{
			if (state == ConnectionState.Closed)
			{
				sqlCommand.Connection.Close();
			}
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	[DebuggerNonUserCode]
	[HelpKeyword("vs.data.TableAdapter")]
	public virtual int sp_ProductBarcode(string Criteria)
	{
		SqlCommand sqlCommand = (SqlCommand)CommandCollection[46];
		if (Criteria == null)
		{
			sqlCommand.Parameters[1].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[1].Value = Criteria;
		}
		ConnectionState state = sqlCommand.Connection.State;
		if ((sqlCommand.Connection.State & ConnectionState.Open) != ConnectionState.Open)
		{
			sqlCommand.Connection.Open();
		}
		try
		{
			return sqlCommand.ExecuteNonQuery();
		}
		finally
		{
			if (state == ConnectionState.Closed)
			{
				sqlCommand.Connection.Close();
			}
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	[DebuggerNonUserCode]
	[HelpKeyword("vs.data.TableAdapter")]
	public virtual int sp_rptOperatorPayables(string strCondition)
	{
		SqlCommand sqlCommand = (SqlCommand)CommandCollection[47];
		if (strCondition == null)
		{
			sqlCommand.Parameters[1].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[1].Value = strCondition;
		}
		ConnectionState state = sqlCommand.Connection.State;
		if ((sqlCommand.Connection.State & ConnectionState.Open) != ConnectionState.Open)
		{
			sqlCommand.Connection.Open();
		}
		try
		{
			return sqlCommand.ExecuteNonQuery();
		}
		finally
		{
			if (state == ConnectionState.Closed)
			{
				sqlCommand.Connection.Close();
			}
		}
	}

	[HelpKeyword("vs.data.TableAdapter")]
	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	public virtual int sp_SaleByCampaign(string StrWhereClause)
	{
		SqlCommand sqlCommand = (SqlCommand)CommandCollection[48];
		if (StrWhereClause == null)
		{
			sqlCommand.Parameters[1].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[1].Value = StrWhereClause;
		}
		ConnectionState state = sqlCommand.Connection.State;
		if ((sqlCommand.Connection.State & ConnectionState.Open) != ConnectionState.Open)
		{
			sqlCommand.Connection.Open();
		}
		try
		{
			return sqlCommand.ExecuteNonQuery();
		}
		finally
		{
			if (state == ConnectionState.Closed)
			{
				sqlCommand.Connection.Close();
			}
		}
	}

	[HelpKeyword("vs.data.TableAdapter")]
	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	public virtual int sp_Sales_Tax_Invoice()
	{
		SqlCommand sqlCommand = (SqlCommand)CommandCollection[49];
		ConnectionState state = sqlCommand.Connection.State;
		if ((sqlCommand.Connection.State & ConnectionState.Open) != ConnectionState.Open)
		{
			sqlCommand.Connection.Open();
		}
		try
		{
			return sqlCommand.ExecuteNonQuery();
		}
		finally
		{
			if (state == ConnectionState.Closed)
			{
				sqlCommand.Connection.Close();
			}
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	[HelpKeyword("vs.data.TableAdapter")]
	[DebuggerNonUserCode]
	public virtual int Sp_SalesTaxInvoice(int? voucher_id, int? Location_id)
	{
		SqlCommand sqlCommand = (SqlCommand)CommandCollection[50];
		if (voucher_id.HasValue)
		{
			sqlCommand.Parameters[1].Value = voucher_id.Value;
		}
		else
		{
			sqlCommand.Parameters[1].Value = DBNull.Value;
		}
		if (Location_id.HasValue)
		{
			sqlCommand.Parameters[2].Value = Location_id.Value;
		}
		else
		{
			sqlCommand.Parameters[2].Value = DBNull.Value;
		}
		ConnectionState state = sqlCommand.Connection.State;
		if ((sqlCommand.Connection.State & ConnectionState.Open) != ConnectionState.Open)
		{
			sqlCommand.Connection.Open();
		}
		try
		{
			return sqlCommand.ExecuteNonQuery();
		}
		finally
		{
			if (state == ConnectionState.Closed)
			{
				sqlCommand.Connection.Close();
			}
		}
	}

	[DebuggerNonUserCode]
	[HelpKeyword("vs.data.TableAdapter")]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	public virtual int SP_SSB_UpdateStatusAtHO(string NHandler, int? ShopID, DateTime? SyncDate, string Status)
	{
		SqlCommand sqlCommand = (SqlCommand)CommandCollection[51];
		if (NHandler == null)
		{
			sqlCommand.Parameters[1].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[1].Value = NHandler;
		}
		if (ShopID.HasValue)
		{
			sqlCommand.Parameters[2].Value = ShopID.Value;
		}
		else
		{
			sqlCommand.Parameters[2].Value = DBNull.Value;
		}
		if (SyncDate.HasValue)
		{
			sqlCommand.Parameters[3].Value = SyncDate.Value;
		}
		else
		{
			sqlCommand.Parameters[3].Value = DBNull.Value;
		}
		if (Status == null)
		{
			sqlCommand.Parameters[4].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[4].Value = Status;
		}
		ConnectionState state = sqlCommand.Connection.State;
		if ((sqlCommand.Connection.State & ConnectionState.Open) != ConnectionState.Open)
		{
			sqlCommand.Connection.Open();
		}
		try
		{
			return sqlCommand.ExecuteNonQuery();
		}
		finally
		{
			if (state == ConnectionState.Closed)
			{
				sqlCommand.Connection.Close();
			}
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	[DebuggerNonUserCode]
	[HelpKeyword("vs.data.TableAdapter")]
	public virtual int SP_SSB_UpdateStatusAtShop(string NHandler, int? ShopID, DateTime? SyncDate, string Status)
	{
		SqlCommand sqlCommand = (SqlCommand)CommandCollection[52];
		if (NHandler == null)
		{
			sqlCommand.Parameters[1].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[1].Value = NHandler;
		}
		if (ShopID.HasValue)
		{
			sqlCommand.Parameters[2].Value = ShopID.Value;
		}
		else
		{
			sqlCommand.Parameters[2].Value = DBNull.Value;
		}
		if (SyncDate.HasValue)
		{
			sqlCommand.Parameters[3].Value = SyncDate.Value;
		}
		else
		{
			sqlCommand.Parameters[3].Value = DBNull.Value;
		}
		if (Status == null)
		{
			sqlCommand.Parameters[4].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[4].Value = Status;
		}
		ConnectionState state = sqlCommand.Connection.State;
		if ((sqlCommand.Connection.State & ConnectionState.Open) != ConnectionState.Open)
		{
			sqlCommand.Connection.Open();
		}
		try
		{
			return sqlCommand.ExecuteNonQuery();
		}
		finally
		{
			if (state == ConnectionState.Closed)
			{
				sqlCommand.Connection.Close();
			}
		}
	}

	[HelpKeyword("vs.data.TableAdapter")]
	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	public virtual int SP_Stock(DateTime? ToDate, int? ShopId, string StrCriteria, string ShopBasePrice)
	{
		SqlCommand sqlCommand = (SqlCommand)CommandCollection[53];
		if (ToDate.HasValue)
		{
			sqlCommand.Parameters[1].Value = ToDate.Value;
		}
		else
		{
			sqlCommand.Parameters[1].Value = DBNull.Value;
		}
		if (ShopId.HasValue)
		{
			sqlCommand.Parameters[2].Value = ShopId.Value;
		}
		else
		{
			sqlCommand.Parameters[2].Value = DBNull.Value;
		}
		if (StrCriteria == null)
		{
			sqlCommand.Parameters[3].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[3].Value = StrCriteria;
		}
		if (ShopBasePrice == null)
		{
			sqlCommand.Parameters[4].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[4].Value = ShopBasePrice;
		}
		ConnectionState state = sqlCommand.Connection.State;
		if ((sqlCommand.Connection.State & ConnectionState.Open) != ConnectionState.Open)
		{
			sqlCommand.Connection.Open();
		}
		try
		{
			return sqlCommand.ExecuteNonQuery();
		}
		finally
		{
			if (state == ConnectionState.Closed)
			{
				sqlCommand.Connection.Close();
			}
		}
	}

	[DebuggerNonUserCode]
	[HelpKeyword("vs.data.TableAdapter")]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	public virtual int SP_Stock_for_GRN(DateTime? ToDate, decimal? SKUID, string ViewOption)
	{
		SqlCommand sqlCommand = (SqlCommand)CommandCollection[54];
		if (ToDate.HasValue)
		{
			sqlCommand.Parameters[1].Value = ToDate.Value;
		}
		else
		{
			sqlCommand.Parameters[1].Value = DBNull.Value;
		}
		if (SKUID.HasValue)
		{
			sqlCommand.Parameters[2].Value = SKUID.Value;
		}
		else
		{
			sqlCommand.Parameters[2].Value = DBNull.Value;
		}
		if (ViewOption == null)
		{
			sqlCommand.Parameters[3].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[3].Value = ViewOption;
		}
		ConnectionState state = sqlCommand.Connection.State;
		if ((sqlCommand.Connection.State & ConnectionState.Open) != ConnectionState.Open)
		{
			sqlCommand.Connection.Open();
		}
		try
		{
			return sqlCommand.ExecuteNonQuery();
		}
		finally
		{
			if (state == ConnectionState.Closed)
			{
				sqlCommand.Connection.Close();
			}
		}
	}

	[HelpKeyword("vs.data.TableAdapter")]
	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	public virtual int SP_Stock_for_GRN1(DateTime? ToDate, string ViewOption)
	{
		SqlCommand sqlCommand = (SqlCommand)CommandCollection[55];
		if (ToDate.HasValue)
		{
			sqlCommand.Parameters[1].Value = ToDate.Value;
		}
		else
		{
			sqlCommand.Parameters[1].Value = DBNull.Value;
		}
		if (ViewOption == null)
		{
			sqlCommand.Parameters[2].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[2].Value = ViewOption;
		}
		ConnectionState state = sqlCommand.Connection.State;
		if ((sqlCommand.Connection.State & ConnectionState.Open) != ConnectionState.Open)
		{
			sqlCommand.Connection.Open();
		}
		try
		{
			return sqlCommand.ExecuteNonQuery();
		}
		finally
		{
			if (state == ConnectionState.Closed)
			{
				sqlCommand.Connection.Close();
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	[HelpKeyword("vs.data.TableAdapter")]
	public virtual int SP_Stock_for_GRNPosting(DateTime? ToDate, string ViewOption, int? ShopID)
	{
		SqlCommand sqlCommand = (SqlCommand)CommandCollection[56];
		if (ToDate.HasValue)
		{
			sqlCommand.Parameters[1].Value = ToDate.Value;
		}
		else
		{
			sqlCommand.Parameters[1].Value = DBNull.Value;
		}
		if (ViewOption == null)
		{
			sqlCommand.Parameters[2].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[2].Value = ViewOption;
		}
		if (ShopID.HasValue)
		{
			sqlCommand.Parameters[3].Value = ShopID.Value;
		}
		else
		{
			sqlCommand.Parameters[3].Value = DBNull.Value;
		}
		ConnectionState state = sqlCommand.Connection.State;
		if ((sqlCommand.Connection.State & ConnectionState.Open) != ConnectionState.Open)
		{
			sqlCommand.Connection.Open();
		}
		try
		{
			return sqlCommand.ExecuteNonQuery();
		}
		finally
		{
			if (state == ConnectionState.Closed)
			{
				sqlCommand.Connection.Close();
			}
		}
	}

	[DebuggerNonUserCode]
	[HelpKeyword("vs.data.TableAdapter")]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	public virtual int SP_Stock_for_PhysicalAudit(DateTime? ToDate, int? ShopId, string StrCriteria)
	{
		SqlCommand sqlCommand = (SqlCommand)CommandCollection[57];
		if (ToDate.HasValue)
		{
			sqlCommand.Parameters[1].Value = ToDate.Value;
		}
		else
		{
			sqlCommand.Parameters[1].Value = DBNull.Value;
		}
		if (ShopId.HasValue)
		{
			sqlCommand.Parameters[2].Value = ShopId.Value;
		}
		else
		{
			sqlCommand.Parameters[2].Value = DBNull.Value;
		}
		if (StrCriteria == null)
		{
			sqlCommand.Parameters[3].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[3].Value = StrCriteria;
		}
		ConnectionState state = sqlCommand.Connection.State;
		if ((sqlCommand.Connection.State & ConnectionState.Open) != ConnectionState.Open)
		{
			sqlCommand.Connection.Open();
		}
		try
		{
			return sqlCommand.ExecuteNonQuery();
		}
		finally
		{
			if (state == ConnectionState.Closed)
			{
				sqlCommand.Connection.Close();
			}
		}
	}

	[DebuggerNonUserCode]
	[HelpKeyword("vs.data.TableAdapter")]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	public virtual int sp_TrialBalanceCostCenter()
	{
		SqlCommand sqlCommand = (SqlCommand)CommandCollection[58];
		ConnectionState state = sqlCommand.Connection.State;
		if ((sqlCommand.Connection.State & ConnectionState.Open) != ConnectionState.Open)
		{
			sqlCommand.Connection.Open();
		}
		try
		{
			return sqlCommand.ExecuteNonQuery();
		}
		finally
		{
			if (state == ConnectionState.Closed)
			{
				sqlCommand.Connection.Close();
			}
		}
	}

	[HelpKeyword("vs.data.TableAdapter")]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	[DebuggerNonUserCode]
	public virtual int Sp_TruncateAllTables()
	{
		SqlCommand sqlCommand = (SqlCommand)CommandCollection[59];
		ConnectionState state = sqlCommand.Connection.State;
		if ((sqlCommand.Connection.State & ConnectionState.Open) != ConnectionState.Open)
		{
			sqlCommand.Connection.Open();
		}
		try
		{
			return sqlCommand.ExecuteNonQuery();
		}
		finally
		{
			if (state == ConnectionState.Closed)
			{
				sqlCommand.Connection.Close();
			}
		}
	}

	[HelpKeyword("vs.data.TableAdapter")]
	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	public virtual int sp_updateConfiguration(int? shopid)
	{
		SqlCommand sqlCommand = (SqlCommand)CommandCollection[60];
		if (shopid.HasValue)
		{
			sqlCommand.Parameters[1].Value = shopid.Value;
		}
		else
		{
			sqlCommand.Parameters[1].Value = DBNull.Value;
		}
		ConnectionState state = sqlCommand.Connection.State;
		if ((sqlCommand.Connection.State & ConnectionState.Open) != ConnectionState.Open)
		{
			sqlCommand.Connection.Open();
		}
		try
		{
			return sqlCommand.ExecuteNonQuery();
		}
		finally
		{
			if (state == ConnectionState.Closed)
			{
				sqlCommand.Connection.Close();
			}
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	[HelpKeyword("vs.data.TableAdapter")]
	[DebuggerNonUserCode]
	public virtual int SpAdvanceOrderSummary(string FromDate, string ToDate, string ShopIDs)
	{
		SqlCommand sqlCommand = (SqlCommand)CommandCollection[61];
		if (FromDate == null)
		{
			sqlCommand.Parameters[1].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[1].Value = FromDate;
		}
		if (ToDate == null)
		{
			sqlCommand.Parameters[2].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[2].Value = ToDate;
		}
		if (ShopIDs == null)
		{
			sqlCommand.Parameters[3].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[3].Value = ShopIDs;
		}
		ConnectionState state = sqlCommand.Connection.State;
		if ((sqlCommand.Connection.State & ConnectionState.Open) != ConnectionState.Open)
		{
			sqlCommand.Connection.Open();
		}
		try
		{
			return sqlCommand.ExecuteNonQuery();
		}
		finally
		{
			if (state == ConnectionState.Closed)
			{
				sqlCommand.Connection.Close();
			}
		}
	}

	[DebuggerNonUserCode]
	[HelpKeyword("vs.data.TableAdapter")]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	public virtual int SPAdvanceOrderSummaryDetail(string FromDate, string ToDate, string ShopIDs)
	{
		SqlCommand sqlCommand = (SqlCommand)CommandCollection[62];
		if (FromDate == null)
		{
			sqlCommand.Parameters[1].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[1].Value = FromDate;
		}
		if (ToDate == null)
		{
			sqlCommand.Parameters[2].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[2].Value = ToDate;
		}
		if (ShopIDs == null)
		{
			sqlCommand.Parameters[3].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[3].Value = ShopIDs;
		}
		ConnectionState state = sqlCommand.Connection.State;
		if ((sqlCommand.Connection.State & ConnectionState.Open) != ConnectionState.Open)
		{
			sqlCommand.Connection.Open();
		}
		try
		{
			return sqlCommand.ExecuteNonQuery();
		}
		finally
		{
			if (state == ConnectionState.Closed)
			{
				sqlCommand.Connection.Close();
			}
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	[DebuggerNonUserCode]
	[HelpKeyword("vs.data.TableAdapter")]
	public virtual int spBuildDaysForInvLevel(DateTime? StartDate, DateTime? EndDate, int? Shopid)
	{
		SqlCommand sqlCommand = (SqlCommand)CommandCollection[63];
		if (StartDate.HasValue)
		{
			sqlCommand.Parameters[1].Value = StartDate.Value;
		}
		else
		{
			sqlCommand.Parameters[1].Value = DBNull.Value;
		}
		if (EndDate.HasValue)
		{
			sqlCommand.Parameters[2].Value = EndDate.Value;
		}
		else
		{
			sqlCommand.Parameters[2].Value = DBNull.Value;
		}
		if (Shopid.HasValue)
		{
			sqlCommand.Parameters[3].Value = Shopid.Value;
		}
		else
		{
			sqlCommand.Parameters[3].Value = DBNull.Value;
		}
		ConnectionState state = sqlCommand.Connection.State;
		if ((sqlCommand.Connection.State & ConnectionState.Open) != ConnectionState.Open)
		{
			sqlCommand.Connection.Open();
		}
		try
		{
			return sqlCommand.ExecuteNonQuery();
		}
		finally
		{
			if (state == ConnectionState.Closed)
			{
				sqlCommand.Connection.Close();
			}
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	[HelpKeyword("vs.data.TableAdapter")]
	[DebuggerNonUserCode]
	public virtual int spByPassHistory(DateTime? FromDate, DateTime? ToDate, string ShopId)
	{
		SqlCommand sqlCommand = (SqlCommand)CommandCollection[64];
		if (FromDate.HasValue)
		{
			sqlCommand.Parameters[1].Value = FromDate.Value;
		}
		else
		{
			sqlCommand.Parameters[1].Value = DBNull.Value;
		}
		if (ToDate.HasValue)
		{
			sqlCommand.Parameters[2].Value = ToDate.Value;
		}
		else
		{
			sqlCommand.Parameters[2].Value = DBNull.Value;
		}
		if (ShopId == null)
		{
			sqlCommand.Parameters[3].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[3].Value = ShopId;
		}
		ConnectionState state = sqlCommand.Connection.State;
		if ((sqlCommand.Connection.State & ConnectionState.Open) != ConnectionState.Open)
		{
			sqlCommand.Connection.Open();
		}
		try
		{
			return sqlCommand.ExecuteNonQuery();
		}
		finally
		{
			if (state == ConnectionState.Closed)
			{
				sqlCommand.Connection.Close();
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	[HelpKeyword("vs.data.TableAdapter")]
	public virtual int spCardStatus(string CardStatus, string Shop_id)
	{
		SqlCommand sqlCommand = (SqlCommand)CommandCollection[65];
		if (CardStatus == null)
		{
			sqlCommand.Parameters[1].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[1].Value = CardStatus;
		}
		if (Shop_id == null)
		{
			sqlCommand.Parameters[2].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[2].Value = Shop_id;
		}
		ConnectionState state = sqlCommand.Connection.State;
		if ((sqlCommand.Connection.State & ConnectionState.Open) != ConnectionState.Open)
		{
			sqlCommand.Connection.Open();
		}
		try
		{
			return sqlCommand.ExecuteNonQuery();
		}
		finally
		{
			if (state == ConnectionState.Closed)
			{
				sqlCommand.Connection.Close();
			}
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	[DebuggerNonUserCode]
	[HelpKeyword("vs.data.TableAdapter")]
	public virtual int SpComplaintHistory(long? CustomerId, long? ComplaintNUM, string ComplaintDateFrom, string ComplaintDateTo)
	{
		SqlCommand sqlCommand = (SqlCommand)CommandCollection[66];
		if (CustomerId.HasValue)
		{
			sqlCommand.Parameters[1].Value = CustomerId.Value;
		}
		else
		{
			sqlCommand.Parameters[1].Value = DBNull.Value;
		}
		if (ComplaintNUM.HasValue)
		{
			sqlCommand.Parameters[2].Value = ComplaintNUM.Value;
		}
		else
		{
			sqlCommand.Parameters[2].Value = DBNull.Value;
		}
		if (ComplaintDateFrom == null)
		{
			sqlCommand.Parameters[3].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[3].Value = ComplaintDateFrom;
		}
		if (ComplaintDateTo == null)
		{
			sqlCommand.Parameters[4].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[4].Value = ComplaintDateTo;
		}
		ConnectionState state = sqlCommand.Connection.State;
		if ((sqlCommand.Connection.State & ConnectionState.Open) != ConnectionState.Open)
		{
			sqlCommand.Connection.Open();
		}
		try
		{
			return sqlCommand.ExecuteNonQuery();
		}
		finally
		{
			if (state == ConnectionState.Closed)
			{
				sqlCommand.Connection.Close();
			}
		}
	}

	[HelpKeyword("vs.data.TableAdapter")]
	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	public virtual int spControlDrug(string dateCriteria, int? ShopID, string ProductCriteria)
	{
		SqlCommand sqlCommand = (SqlCommand)CommandCollection[67];
		if (dateCriteria == null)
		{
			sqlCommand.Parameters[1].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[1].Value = dateCriteria;
		}
		if (ShopID.HasValue)
		{
			sqlCommand.Parameters[2].Value = ShopID.Value;
		}
		else
		{
			sqlCommand.Parameters[2].Value = DBNull.Value;
		}
		if (ProductCriteria == null)
		{
			sqlCommand.Parameters[3].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[3].Value = ProductCriteria;
		}
		ConnectionState state = sqlCommand.Connection.State;
		if ((sqlCommand.Connection.State & ConnectionState.Open) != ConnectionState.Open)
		{
			sqlCommand.Connection.Open();
		}
		try
		{
			return sqlCommand.ExecuteNonQuery();
		}
		finally
		{
			if (state == ConnectionState.Closed)
			{
				sqlCommand.Connection.Close();
			}
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	[DebuggerNonUserCode]
	[HelpKeyword("vs.data.TableAdapter")]
	public virtual int SPCreateLogForMismatchWebstoreInventory(decimal? shopId)
	{
		SqlCommand sqlCommand = (SqlCommand)CommandCollection[68];
		if (shopId.HasValue)
		{
			sqlCommand.Parameters[1].Value = shopId.Value;
		}
		else
		{
			sqlCommand.Parameters[1].Value = DBNull.Value;
		}
		ConnectionState state = sqlCommand.Connection.State;
		if ((sqlCommand.Connection.State & ConnectionState.Open) != ConnectionState.Open)
		{
			sqlCommand.Connection.Open();
		}
		try
		{
			return sqlCommand.ExecuteNonQuery();
		}
		finally
		{
			if (state == ConnectionState.Closed)
			{
				sqlCommand.Connection.Close();
			}
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	[HelpKeyword("vs.data.TableAdapter")]
	[DebuggerNonUserCode]
	public virtual int spCustomerSaleSummary(DateTime? FromDate, DateTime? ToDate, string CustomerNo, string ShopID, int? Filter, string ShopIds)
	{
		SqlCommand sqlCommand = (SqlCommand)CommandCollection[69];
		if (FromDate.HasValue)
		{
			sqlCommand.Parameters[1].Value = FromDate.Value;
		}
		else
		{
			sqlCommand.Parameters[1].Value = DBNull.Value;
		}
		if (ToDate.HasValue)
		{
			sqlCommand.Parameters[2].Value = ToDate.Value;
		}
		else
		{
			sqlCommand.Parameters[2].Value = DBNull.Value;
		}
		if (CustomerNo == null)
		{
			sqlCommand.Parameters[3].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[3].Value = CustomerNo;
		}
		if (ShopID == null)
		{
			sqlCommand.Parameters[4].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[4].Value = ShopID;
		}
		if (Filter.HasValue)
		{
			sqlCommand.Parameters[5].Value = Filter.Value;
		}
		else
		{
			sqlCommand.Parameters[5].Value = DBNull.Value;
		}
		if (ShopIds == null)
		{
			sqlCommand.Parameters[6].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[6].Value = ShopIds;
		}
		ConnectionState state = sqlCommand.Connection.State;
		if ((sqlCommand.Connection.State & ConnectionState.Open) != ConnectionState.Open)
		{
			sqlCommand.Connection.Open();
		}
		try
		{
			return sqlCommand.ExecuteNonQuery();
		}
		finally
		{
			if (state == ConnectionState.Closed)
			{
				sqlCommand.Connection.Close();
			}
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	[HelpKeyword("vs.data.TableAdapter")]
	[DebuggerNonUserCode]
	public virtual int spDailyCashPosition(string StartDate, string ShopIds, decimal? Version)
	{
		SqlCommand sqlCommand = (SqlCommand)CommandCollection[70];
		if (StartDate == null)
		{
			sqlCommand.Parameters[1].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[1].Value = StartDate;
		}
		if (ShopIds == null)
		{
			sqlCommand.Parameters[2].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[2].Value = ShopIds;
		}
		if (Version.HasValue)
		{
			sqlCommand.Parameters[3].Value = Version.Value;
		}
		else
		{
			sqlCommand.Parameters[3].Value = DBNull.Value;
		}
		ConnectionState state = sqlCommand.Connection.State;
		if ((sqlCommand.Connection.State & ConnectionState.Open) != ConnectionState.Open)
		{
			sqlCommand.Connection.Open();
		}
		try
		{
			return sqlCommand.ExecuteNonQuery();
		}
		finally
		{
			if (state == ConnectionState.Closed)
			{
				sqlCommand.Connection.Close();
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	[HelpKeyword("vs.data.TableAdapter")]
	public virtual int spDiscountedPrices(DateTime? DiscountDate, int? ShopID)
	{
		SqlCommand sqlCommand = (SqlCommand)CommandCollection[71];
		if (DiscountDate.HasValue)
		{
			sqlCommand.Parameters[1].Value = DiscountDate.Value;
		}
		else
		{
			sqlCommand.Parameters[1].Value = DBNull.Value;
		}
		if (ShopID.HasValue)
		{
			sqlCommand.Parameters[2].Value = ShopID.Value;
		}
		else
		{
			sqlCommand.Parameters[2].Value = DBNull.Value;
		}
		ConnectionState state = sqlCommand.Connection.State;
		if ((sqlCommand.Connection.State & ConnectionState.Open) != ConnectionState.Open)
		{
			sqlCommand.Connection.Open();
		}
		try
		{
			return sqlCommand.ExecuteNonQuery();
		}
		finally
		{
			if (state == ConnectionState.Closed)
			{
				sqlCommand.Connection.Close();
			}
		}
	}

	[HelpKeyword("vs.data.TableAdapter")]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	[DebuggerNonUserCode]
	public virtual int spDiscountedPricesWithoutShop(DateTime? DiscountDate)
	{
		SqlCommand sqlCommand = (SqlCommand)CommandCollection[72];
		if (DiscountDate.HasValue)
		{
			sqlCommand.Parameters[1].Value = DiscountDate.Value;
		}
		else
		{
			sqlCommand.Parameters[1].Value = DBNull.Value;
		}
		ConnectionState state = sqlCommand.Connection.State;
		if ((sqlCommand.Connection.State & ConnectionState.Open) != ConnectionState.Open)
		{
			sqlCommand.Connection.Open();
		}
		try
		{
			return sqlCommand.ExecuteNonQuery();
		}
		finally
		{
			if (state == ConnectionState.Closed)
			{
				sqlCommand.Connection.Close();
			}
		}
	}

	[HelpKeyword("vs.data.TableAdapter")]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	[DebuggerNonUserCode]
	public virtual int spFutureDateTransactions(int? ShopID, DateTime? FDate)
	{
		SqlCommand sqlCommand = (SqlCommand)CommandCollection[73];
		if (ShopID.HasValue)
		{
			sqlCommand.Parameters[1].Value = ShopID.Value;
		}
		else
		{
			sqlCommand.Parameters[1].Value = DBNull.Value;
		}
		if (FDate.HasValue)
		{
			sqlCommand.Parameters[2].Value = FDate.Value;
		}
		else
		{
			sqlCommand.Parameters[2].Value = DBNull.Value;
		}
		ConnectionState state = sqlCommand.Connection.State;
		if ((sqlCommand.Connection.State & ConnectionState.Open) != ConnectionState.Open)
		{
			sqlCommand.Connection.Open();
		}
		try
		{
			return sqlCommand.ExecuteNonQuery();
		}
		finally
		{
			if (state == ConnectionState.Closed)
			{
				sqlCommand.Connection.Close();
			}
		}
	}

	[DebuggerNonUserCode]
	[HelpKeyword("vs.data.TableAdapter")]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	public virtual int spGetDiscount_ForBI(DateTime? DiscountDate, DateTime? BusinessStartDate, DateTime? DiscEndDate)
	{
		SqlCommand sqlCommand = (SqlCommand)CommandCollection[74];
		if (DiscountDate.HasValue)
		{
			sqlCommand.Parameters[1].Value = DiscountDate.Value;
		}
		else
		{
			sqlCommand.Parameters[1].Value = DBNull.Value;
		}
		if (BusinessStartDate.HasValue)
		{
			sqlCommand.Parameters[2].Value = BusinessStartDate.Value;
		}
		else
		{
			sqlCommand.Parameters[2].Value = DBNull.Value;
		}
		if (DiscEndDate.HasValue)
		{
			sqlCommand.Parameters[3].Value = DiscEndDate.Value;
		}
		else
		{
			sqlCommand.Parameters[3].Value = DBNull.Value;
		}
		ConnectionState state = sqlCommand.Connection.State;
		if ((sqlCommand.Connection.State & ConnectionState.Open) != ConnectionState.Open)
		{
			sqlCommand.Connection.Open();
		}
		try
		{
			return sqlCommand.ExecuteNonQuery();
		}
		finally
		{
			if (state == ConnectionState.Closed)
			{
				sqlCommand.Connection.Close();
			}
		}
	}

	[HelpKeyword("vs.data.TableAdapter")]
	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	public virtual int spGetUpperExpiryItem(string ExpiryDate, string ShopIDs, string ItemCriteria)
	{
		SqlCommand sqlCommand = (SqlCommand)CommandCollection[75];
		if (ExpiryDate == null)
		{
			sqlCommand.Parameters[1].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[1].Value = ExpiryDate;
		}
		if (ShopIDs == null)
		{
			sqlCommand.Parameters[2].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[2].Value = ShopIDs;
		}
		if (ItemCriteria == null)
		{
			sqlCommand.Parameters[3].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[3].Value = ItemCriteria;
		}
		ConnectionState state = sqlCommand.Connection.State;
		if ((sqlCommand.Connection.State & ConnectionState.Open) != ConnectionState.Open)
		{
			sqlCommand.Connection.Open();
		}
		try
		{
			return sqlCommand.ExecuteNonQuery();
		}
		finally
		{
			if (state == ConnectionState.Closed)
			{
				sqlCommand.Connection.Close();
			}
		}
	}

	[HelpKeyword("vs.data.TableAdapter")]
	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	public virtual int spGiftCardsCoupons(byte[] Barcode, string CouponNo, decimal? Disc_Per)
	{
		SqlCommand sqlCommand = (SqlCommand)CommandCollection[76];
		if (Barcode == null)
		{
			sqlCommand.Parameters[1].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[1].Value = Barcode;
		}
		if (CouponNo == null)
		{
			sqlCommand.Parameters[2].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[2].Value = CouponNo;
		}
		if (Disc_Per.HasValue)
		{
			sqlCommand.Parameters[3].Value = Disc_Per.Value;
		}
		else
		{
			sqlCommand.Parameters[3].Value = DBNull.Value;
		}
		ConnectionState state = sqlCommand.Connection.State;
		if ((sqlCommand.Connection.State & ConnectionState.Open) != ConnectionState.Open)
		{
			sqlCommand.Connection.Open();
		}
		try
		{
			return sqlCommand.ExecuteNonQuery();
		}
		finally
		{
			if (state == ConnectionState.Closed)
			{
				sqlCommand.Connection.Close();
			}
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	[HelpKeyword("vs.data.TableAdapter")]
	[DebuggerNonUserCode]
	public virtual int spMemberInfoShopWise_new()
	{
		SqlCommand sqlCommand = (SqlCommand)CommandCollection[77];
		ConnectionState state = sqlCommand.Connection.State;
		if ((sqlCommand.Connection.State & ConnectionState.Open) != ConnectionState.Open)
		{
			sqlCommand.Connection.Open();
		}
		try
		{
			return sqlCommand.ExecuteNonQuery();
		}
		finally
		{
			if (state == ConnectionState.Closed)
			{
				sqlCommand.Connection.Close();
			}
		}
	}

	[HelpKeyword("vs.data.TableAdapter")]
	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	public virtual int spMemberTransactionInfo(string CustomerID, string FromDate, string ToDate, string FromInvoiceNo, string ToInvoiceNo, string ShopId)
	{
		SqlCommand sqlCommand = (SqlCommand)CommandCollection[78];
		if (CustomerID == null)
		{
			sqlCommand.Parameters[1].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[1].Value = CustomerID;
		}
		if (FromDate == null)
		{
			sqlCommand.Parameters[2].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[2].Value = FromDate;
		}
		if (ToDate == null)
		{
			sqlCommand.Parameters[3].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[3].Value = ToDate;
		}
		if (FromInvoiceNo == null)
		{
			sqlCommand.Parameters[4].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[4].Value = FromInvoiceNo;
		}
		if (ToInvoiceNo == null)
		{
			sqlCommand.Parameters[5].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[5].Value = ToInvoiceNo;
		}
		if (ShopId == null)
		{
			sqlCommand.Parameters[6].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[6].Value = ShopId;
		}
		ConnectionState state = sqlCommand.Connection.State;
		if ((sqlCommand.Connection.State & ConnectionState.Open) != ConnectionState.Open)
		{
			sqlCommand.Connection.Open();
		}
		try
		{
			return sqlCommand.ExecuteNonQuery();
		}
		finally
		{
			if (state == ConnectionState.Closed)
			{
				sqlCommand.Connection.Close();
			}
		}
	}

	[HelpKeyword("vs.data.TableAdapter")]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	[DebuggerNonUserCode]
	public virtual int spPrintGiftCards(string POS)
	{
		SqlCommand sqlCommand = (SqlCommand)CommandCollection[79];
		if (POS == null)
		{
			sqlCommand.Parameters[1].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[1].Value = POS;
		}
		ConnectionState state = sqlCommand.Connection.State;
		if ((sqlCommand.Connection.State & ConnectionState.Open) != ConnectionState.Open)
		{
			sqlCommand.Connection.Open();
		}
		try
		{
			return sqlCommand.ExecuteNonQuery();
		}
		finally
		{
			if (state == ConnectionState.Closed)
			{
				sqlCommand.Connection.Close();
			}
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	[HelpKeyword("vs.data.TableAdapter")]
	[DebuggerNonUserCode]
	public virtual int spPurchase_PriceChange(int? Flag, DateTime? FromDate, DateTime? ToDate, short? RoundOn)
	{
		SqlCommand sqlCommand = (SqlCommand)CommandCollection[80];
		if (Flag.HasValue)
		{
			sqlCommand.Parameters[1].Value = Flag.Value;
		}
		else
		{
			sqlCommand.Parameters[1].Value = DBNull.Value;
		}
		if (FromDate.HasValue)
		{
			sqlCommand.Parameters[2].Value = FromDate.Value;
		}
		else
		{
			sqlCommand.Parameters[2].Value = DBNull.Value;
		}
		if (ToDate.HasValue)
		{
			sqlCommand.Parameters[3].Value = ToDate.Value;
		}
		else
		{
			sqlCommand.Parameters[3].Value = DBNull.Value;
		}
		if (RoundOn.HasValue)
		{
			sqlCommand.Parameters[4].Value = RoundOn.Value;
		}
		else
		{
			sqlCommand.Parameters[4].Value = DBNull.Value;
		}
		ConnectionState state = sqlCommand.Connection.State;
		if ((sqlCommand.Connection.State & ConnectionState.Open) != ConnectionState.Open)
		{
			sqlCommand.Connection.Open();
		}
		try
		{
			return sqlCommand.ExecuteNonQuery();
		}
		finally
		{
			if (state == ConnectionState.Closed)
			{
				sqlCommand.Connection.Close();
			}
		}
	}

	[HelpKeyword("vs.data.TableAdapter")]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	[DebuggerNonUserCode]
	public virtual int spRptPO(int? POID, int? Shop_id, string usertype)
	{
		SqlCommand sqlCommand = (SqlCommand)CommandCollection[81];
		if (POID.HasValue)
		{
			sqlCommand.Parameters[1].Value = POID.Value;
		}
		else
		{
			sqlCommand.Parameters[1].Value = DBNull.Value;
		}
		if (Shop_id.HasValue)
		{
			sqlCommand.Parameters[2].Value = Shop_id.Value;
		}
		else
		{
			sqlCommand.Parameters[2].Value = DBNull.Value;
		}
		if (usertype == null)
		{
			sqlCommand.Parameters[3].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[3].Value = usertype;
		}
		ConnectionState state = sqlCommand.Connection.State;
		if ((sqlCommand.Connection.State & ConnectionState.Open) != ConnectionState.Open)
		{
			sqlCommand.Connection.Open();
		}
		try
		{
			return sqlCommand.ExecuteNonQuery();
		}
		finally
		{
			if (state == ConnectionState.Closed)
			{
				sqlCommand.Connection.Close();
			}
		}
	}

	[DebuggerNonUserCode]
	[HelpKeyword("vs.data.TableAdapter")]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	public virtual int SpSalesTaxReport(string ShopIds, string Criteria, string FromDate, string ToDate)
	{
		SqlCommand sqlCommand = (SqlCommand)CommandCollection[82];
		if (ShopIds == null)
		{
			sqlCommand.Parameters[1].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[1].Value = ShopIds;
		}
		if (Criteria == null)
		{
			sqlCommand.Parameters[2].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[2].Value = Criteria;
		}
		if (FromDate == null)
		{
			sqlCommand.Parameters[3].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[3].Value = FromDate;
		}
		if (ToDate == null)
		{
			sqlCommand.Parameters[4].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[4].Value = ToDate;
		}
		ConnectionState state = sqlCommand.Connection.State;
		if ((sqlCommand.Connection.State & ConnectionState.Open) != ConnectionState.Open)
		{
			sqlCommand.Connection.Open();
		}
		try
		{
			return sqlCommand.ExecuteNonQuery();
		}
		finally
		{
			if (state == ConnectionState.Closed)
			{
				sqlCommand.Connection.Close();
			}
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	[DebuggerNonUserCode]
	[HelpKeyword("vs.data.TableAdapter")]
	public virtual int SPStockForGMROI(DateTime? ToDate, string ShopIds, int? ShopIDLenght, string ViewOption)
	{
		SqlCommand sqlCommand = (SqlCommand)CommandCollection[83];
		if (ToDate.HasValue)
		{
			sqlCommand.Parameters[1].Value = ToDate.Value;
		}
		else
		{
			sqlCommand.Parameters[1].Value = DBNull.Value;
		}
		if (ShopIds == null)
		{
			sqlCommand.Parameters[2].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[2].Value = ShopIds;
		}
		if (ShopIDLenght.HasValue)
		{
			sqlCommand.Parameters[3].Value = ShopIDLenght.Value;
		}
		else
		{
			sqlCommand.Parameters[3].Value = DBNull.Value;
		}
		if (ViewOption == null)
		{
			sqlCommand.Parameters[4].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[4].Value = ViewOption;
		}
		ConnectionState state = sqlCommand.Connection.State;
		if ((sqlCommand.Connection.State & ConnectionState.Open) != ConnectionState.Open)
		{
			sqlCommand.Connection.Open();
		}
		try
		{
			return sqlCommand.ExecuteNonQuery();
		}
		finally
		{
			if (state == ConnectionState.Closed)
			{
				sqlCommand.Connection.Close();
			}
		}
	}

	[DebuggerNonUserCode]
	[HelpKeyword("vs.data.TableAdapter")]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	public virtual int SpVoucherHistoryUpdate(int? VoucherID, int? Condition)
	{
		SqlCommand sqlCommand = (SqlCommand)CommandCollection[84];
		if (VoucherID.HasValue)
		{
			sqlCommand.Parameters[1].Value = VoucherID.Value;
		}
		else
		{
			sqlCommand.Parameters[1].Value = DBNull.Value;
		}
		if (Condition.HasValue)
		{
			sqlCommand.Parameters[2].Value = Condition.Value;
		}
		else
		{
			sqlCommand.Parameters[2].Value = DBNull.Value;
		}
		ConnectionState state = sqlCommand.Connection.State;
		if ((sqlCommand.Connection.State & ConnectionState.Open) != ConnectionState.Open)
		{
			sqlCommand.Connection.Open();
		}
		try
		{
			return sqlCommand.ExecuteNonQuery();
		}
		finally
		{
			if (state == ConnectionState.Closed)
			{
				sqlCommand.Connection.Close();
			}
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	[HelpKeyword("vs.data.TableAdapter")]
	[DebuggerNonUserCode]
	public virtual int SpVoucherPostUnPost(int? VoucherID, string Status, decimal? Condition)
	{
		SqlCommand sqlCommand = (SqlCommand)CommandCollection[85];
		if (VoucherID.HasValue)
		{
			sqlCommand.Parameters[1].Value = VoucherID.Value;
		}
		else
		{
			sqlCommand.Parameters[1].Value = DBNull.Value;
		}
		if (Status == null)
		{
			sqlCommand.Parameters[2].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[2].Value = Status;
		}
		if (Condition.HasValue)
		{
			sqlCommand.Parameters[3].Value = Condition.Value;
		}
		else
		{
			sqlCommand.Parameters[3].Value = DBNull.Value;
		}
		ConnectionState state = sqlCommand.Connection.State;
		if ((sqlCommand.Connection.State & ConnectionState.Open) != ConnectionState.Open)
		{
			sqlCommand.Connection.Open();
		}
		try
		{
			return sqlCommand.ExecuteNonQuery();
		}
		finally
		{
			if (state == ConnectionState.Closed)
			{
				sqlCommand.Connection.Close();
			}
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	[DebuggerNonUserCode]
	[HelpKeyword("vs.data.TableAdapter")]
	public virtual int UpdateConsumePoints(int? member_Id, int? shop_id, int? member_shop_id, int? sale_id, int? redeem_point, DateTime? transaction_Date)
	{
		SqlCommand sqlCommand = (SqlCommand)CommandCollection[86];
		if (member_Id.HasValue)
		{
			sqlCommand.Parameters[1].Value = member_Id.Value;
		}
		else
		{
			sqlCommand.Parameters[1].Value = DBNull.Value;
		}
		if (shop_id.HasValue)
		{
			sqlCommand.Parameters[2].Value = shop_id.Value;
		}
		else
		{
			sqlCommand.Parameters[2].Value = DBNull.Value;
		}
		if (member_shop_id.HasValue)
		{
			sqlCommand.Parameters[3].Value = member_shop_id.Value;
		}
		else
		{
			sqlCommand.Parameters[3].Value = DBNull.Value;
		}
		if (sale_id.HasValue)
		{
			sqlCommand.Parameters[4].Value = sale_id.Value;
		}
		else
		{
			sqlCommand.Parameters[4].Value = DBNull.Value;
		}
		if (redeem_point.HasValue)
		{
			sqlCommand.Parameters[5].Value = redeem_point.Value;
		}
		else
		{
			sqlCommand.Parameters[5].Value = DBNull.Value;
		}
		if (transaction_Date.HasValue)
		{
			sqlCommand.Parameters[6].Value = transaction_Date.Value;
		}
		else
		{
			sqlCommand.Parameters[6].Value = DBNull.Value;
		}
		ConnectionState state = sqlCommand.Connection.State;
		if ((sqlCommand.Connection.State & ConnectionState.Open) != ConnectionState.Open)
		{
			sqlCommand.Connection.Open();
		}
		try
		{
			return sqlCommand.ExecuteNonQuery();
		}
		finally
		{
			if (state == ConnectionState.Closed)
			{
				sqlCommand.Connection.Close();
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	[HelpKeyword("vs.data.TableAdapter")]
	public virtual int usp_AccOpeningBalance(string Acc_Detail_Code, DateTime? From_Date, int? Location_ID, bool? UnPosted_Records, bool? Other_Voucher_Records, string VoucherSource)
	{
		SqlCommand sqlCommand = (SqlCommand)CommandCollection[87];
		if (Acc_Detail_Code == null)
		{
			sqlCommand.Parameters[1].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[1].Value = Acc_Detail_Code;
		}
		if (From_Date.HasValue)
		{
			sqlCommand.Parameters[2].Value = From_Date.Value;
		}
		else
		{
			sqlCommand.Parameters[2].Value = DBNull.Value;
		}
		if (Location_ID.HasValue)
		{
			sqlCommand.Parameters[3].Value = Location_ID.Value;
		}
		else
		{
			sqlCommand.Parameters[3].Value = DBNull.Value;
		}
		if (UnPosted_Records.HasValue)
		{
			sqlCommand.Parameters[4].Value = UnPosted_Records.Value;
		}
		else
		{
			sqlCommand.Parameters[4].Value = DBNull.Value;
		}
		if (Other_Voucher_Records.HasValue)
		{
			sqlCommand.Parameters[5].Value = Other_Voucher_Records.Value;
		}
		else
		{
			sqlCommand.Parameters[5].Value = DBNull.Value;
		}
		if (VoucherSource == null)
		{
			sqlCommand.Parameters[6].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[6].Value = VoucherSource;
		}
		ConnectionState state = sqlCommand.Connection.State;
		if ((sqlCommand.Connection.State & ConnectionState.Open) != ConnectionState.Open)
		{
			sqlCommand.Connection.Open();
		}
		try
		{
			return sqlCommand.ExecuteNonQuery();
		}
		finally
		{
			if (state == ConnectionState.Closed)
			{
				sqlCommand.Connection.Close();
			}
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	[HelpKeyword("vs.data.TableAdapter")]
	[DebuggerNonUserCode]
	public virtual int usp_AccOpeningBalanceRange(string Acc_detail_code1, string Acc_detail_code2, DateTime? From_Date, int? Location_ID, bool? UnPosted_Records, bool? Other_Voucher_Records, string VoucherSource)
	{
		SqlCommand sqlCommand = (SqlCommand)CommandCollection[88];
		if (Acc_detail_code1 == null)
		{
			sqlCommand.Parameters[1].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[1].Value = Acc_detail_code1;
		}
		if (Acc_detail_code2 == null)
		{
			sqlCommand.Parameters[2].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[2].Value = Acc_detail_code2;
		}
		if (From_Date.HasValue)
		{
			sqlCommand.Parameters[3].Value = From_Date.Value;
		}
		else
		{
			sqlCommand.Parameters[3].Value = DBNull.Value;
		}
		if (Location_ID.HasValue)
		{
			sqlCommand.Parameters[4].Value = Location_ID.Value;
		}
		else
		{
			sqlCommand.Parameters[4].Value = DBNull.Value;
		}
		if (UnPosted_Records.HasValue)
		{
			sqlCommand.Parameters[5].Value = UnPosted_Records.Value;
		}
		else
		{
			sqlCommand.Parameters[5].Value = DBNull.Value;
		}
		if (Other_Voucher_Records.HasValue)
		{
			sqlCommand.Parameters[6].Value = Other_Voucher_Records.Value;
		}
		else
		{
			sqlCommand.Parameters[6].Value = DBNull.Value;
		}
		if (VoucherSource == null)
		{
			sqlCommand.Parameters[7].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[7].Value = VoucherSource;
		}
		ConnectionState state = sqlCommand.Connection.State;
		if ((sqlCommand.Connection.State & ConnectionState.Open) != ConnectionState.Open)
		{
			sqlCommand.Connection.Open();
		}
		try
		{
			return sqlCommand.ExecuteNonQuery();
		}
		finally
		{
			if (state == ConnectionState.Closed)
			{
				sqlCommand.Connection.Close();
			}
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	[DebuggerNonUserCode]
	[HelpKeyword("vs.data.TableAdapter")]
	public virtual int usp_CashBankOpeningBalance(string Acc_Detail_Code, DateTime? From_Date, int? Location_ID, bool? UnPosted_Records, bool? Other_Voucher_Records)
	{
		SqlCommand sqlCommand = (SqlCommand)CommandCollection[89];
		if (Acc_Detail_Code == null)
		{
			sqlCommand.Parameters[1].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[1].Value = Acc_Detail_Code;
		}
		if (From_Date.HasValue)
		{
			sqlCommand.Parameters[2].Value = From_Date.Value;
		}
		else
		{
			sqlCommand.Parameters[2].Value = DBNull.Value;
		}
		if (Location_ID.HasValue)
		{
			sqlCommand.Parameters[3].Value = Location_ID.Value;
		}
		else
		{
			sqlCommand.Parameters[3].Value = DBNull.Value;
		}
		if (UnPosted_Records.HasValue)
		{
			sqlCommand.Parameters[4].Value = UnPosted_Records.Value;
		}
		else
		{
			sqlCommand.Parameters[4].Value = DBNull.Value;
		}
		if (Other_Voucher_Records.HasValue)
		{
			sqlCommand.Parameters[5].Value = Other_Voucher_Records.Value;
		}
		else
		{
			sqlCommand.Parameters[5].Value = DBNull.Value;
		}
		ConnectionState state = sqlCommand.Connection.State;
		if ((sqlCommand.Connection.State & ConnectionState.Open) != ConnectionState.Open)
		{
			sqlCommand.Connection.Open();
		}
		try
		{
			return sqlCommand.ExecuteNonQuery();
		}
		finally
		{
			if (state == ConnectionState.Closed)
			{
				sqlCommand.Connection.Close();
			}
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	[DebuggerNonUserCode]
	[HelpKeyword("vs.data.TableAdapter")]
	public virtual int usp_DSync_BusyProcess(int? dbidT, byte? processes, bool? details, bool? fancy)
	{
		SqlCommand sqlCommand = (SqlCommand)CommandCollection[90];
		if (dbidT.HasValue)
		{
			sqlCommand.Parameters[1].Value = dbidT.Value;
		}
		else
		{
			sqlCommand.Parameters[1].Value = DBNull.Value;
		}
		if (processes.HasValue)
		{
			sqlCommand.Parameters[2].Value = processes.Value;
		}
		else
		{
			sqlCommand.Parameters[2].Value = DBNull.Value;
		}
		if (details.HasValue)
		{
			sqlCommand.Parameters[3].Value = details.Value;
		}
		else
		{
			sqlCommand.Parameters[3].Value = DBNull.Value;
		}
		if (fancy.HasValue)
		{
			sqlCommand.Parameters[4].Value = fancy.Value;
		}
		else
		{
			sqlCommand.Parameters[4].Value = DBNull.Value;
		}
		ConnectionState state = sqlCommand.Connection.State;
		if ((sqlCommand.Connection.State & ConnectionState.Open) != ConnectionState.Open)
		{
			sqlCommand.Connection.Open();
		}
		try
		{
			return sqlCommand.ExecuteNonQuery();
		}
		finally
		{
			if (state == ConnectionState.Closed)
			{
				sqlCommand.Connection.Close();
			}
		}
	}

	[HelpKeyword("vs.data.TableAdapter")]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	[DebuggerNonUserCode]
	public virtual int usp_Dsync_DeleteLogs(DateTime? ToDate, bool? SQL, bool? Activity, string UserType, long? MaxExecutedForShop)
	{
		SqlCommand sqlCommand = (SqlCommand)CommandCollection[91];
		if (ToDate.HasValue)
		{
			sqlCommand.Parameters[1].Value = ToDate.Value;
		}
		else
		{
			sqlCommand.Parameters[1].Value = DBNull.Value;
		}
		if (SQL.HasValue)
		{
			sqlCommand.Parameters[2].Value = SQL.Value;
		}
		else
		{
			sqlCommand.Parameters[2].Value = DBNull.Value;
		}
		if (Activity.HasValue)
		{
			sqlCommand.Parameters[3].Value = Activity.Value;
		}
		else
		{
			sqlCommand.Parameters[3].Value = DBNull.Value;
		}
		if (UserType == null)
		{
			sqlCommand.Parameters[4].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[4].Value = UserType;
		}
		if (MaxExecutedForShop.HasValue)
		{
			sqlCommand.Parameters[5].Value = MaxExecutedForShop.Value;
		}
		else
		{
			sqlCommand.Parameters[5].Value = DBNull.Value;
		}
		ConnectionState state = sqlCommand.Connection.State;
		if ((sqlCommand.Connection.State & ConnectionState.Open) != ConnectionState.Open)
		{
			sqlCommand.Connection.Open();
		}
		try
		{
			return sqlCommand.ExecuteNonQuery();
		}
		finally
		{
			if (state == ConnectionState.Closed)
			{
				sqlCommand.Connection.Close();
			}
		}
	}

	[HelpKeyword("vs.data.TableAdapter")]
	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	public virtual int usp_DSync_ExecuteDataAtHO(int? ShopID, string ShopName, string LinkedStatus, string CMDShellChk)
	{
		SqlCommand sqlCommand = (SqlCommand)CommandCollection[92];
		if (ShopID.HasValue)
		{
			sqlCommand.Parameters[1].Value = ShopID.Value;
		}
		else
		{
			sqlCommand.Parameters[1].Value = DBNull.Value;
		}
		if (ShopName == null)
		{
			sqlCommand.Parameters[2].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[2].Value = ShopName;
		}
		if (LinkedStatus == null)
		{
			sqlCommand.Parameters[3].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[3].Value = LinkedStatus;
		}
		if (CMDShellChk == null)
		{
			sqlCommand.Parameters[4].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[4].Value = CMDShellChk;
		}
		ConnectionState state = sqlCommand.Connection.State;
		if ((sqlCommand.Connection.State & ConnectionState.Open) != ConnectionState.Open)
		{
			sqlCommand.Connection.Open();
		}
		try
		{
			return sqlCommand.ExecuteNonQuery();
		}
		finally
		{
			if (state == ConnectionState.Closed)
			{
				sqlCommand.Connection.Close();
			}
		}
	}

	[HelpKeyword("vs.data.TableAdapter")]
	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	public virtual int usp_DSync_ExecuteDataAtShop(string HOName, string ShopCandelaPath, string LinkedStatus, string CMDShellChk)
	{
		SqlCommand sqlCommand = (SqlCommand)CommandCollection[93];
		if (HOName == null)
		{
			sqlCommand.Parameters[1].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[1].Value = HOName;
		}
		if (ShopCandelaPath == null)
		{
			sqlCommand.Parameters[2].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[2].Value = ShopCandelaPath;
		}
		if (LinkedStatus == null)
		{
			sqlCommand.Parameters[3].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[3].Value = LinkedStatus;
		}
		if (CMDShellChk == null)
		{
			sqlCommand.Parameters[4].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[4].Value = CMDShellChk;
		}
		ConnectionState state = sqlCommand.Connection.State;
		if ((sqlCommand.Connection.State & ConnectionState.Open) != ConnectionState.Open)
		{
			sqlCommand.Connection.Open();
		}
		try
		{
			return sqlCommand.ExecuteNonQuery();
		}
		finally
		{
			if (state == ConnectionState.Closed)
			{
				sqlCommand.Connection.Close();
			}
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	[DebuggerNonUserCode]
	[HelpKeyword("vs.data.TableAdapter")]
	public virtual int usp_Dsync_FileOperation(string inpath, string MoveZipFile, string FilePath, int? FileNo, string CmdShellChk)
	{
		SqlCommand sqlCommand = (SqlCommand)CommandCollection[94];
		if (inpath == null)
		{
			sqlCommand.Parameters[1].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[1].Value = inpath;
		}
		if (MoveZipFile == null)
		{
			sqlCommand.Parameters[2].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[2].Value = MoveZipFile;
		}
		if (FilePath == null)
		{
			sqlCommand.Parameters[3].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[3].Value = FilePath;
		}
		if (FileNo.HasValue)
		{
			sqlCommand.Parameters[4].Value = FileNo.Value;
		}
		else
		{
			sqlCommand.Parameters[4].Value = DBNull.Value;
		}
		if (CmdShellChk == null)
		{
			sqlCommand.Parameters[5].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[5].Value = CmdShellChk;
		}
		ConnectionState state = sqlCommand.Connection.State;
		if ((sqlCommand.Connection.State & ConnectionState.Open) != ConnectionState.Open)
		{
			sqlCommand.Connection.Open();
		}
		try
		{
			return sqlCommand.ExecuteNonQuery();
		}
		finally
		{
			if (state == ConnectionState.Closed)
			{
				sqlCommand.Connection.Close();
			}
		}
	}

	[HelpKeyword("vs.data.TableAdapter")]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	[DebuggerNonUserCode]
	public virtual int usp_Dsync_PrepareDataForHO(int? ShopId, string ShopName, string ShopCandelaPath, int? RecordsToBeSend, int? ThroughCD, string CMDShellChk)
	{
		SqlCommand sqlCommand = (SqlCommand)CommandCollection[95];
		if (ShopId.HasValue)
		{
			sqlCommand.Parameters[1].Value = ShopId.Value;
		}
		else
		{
			sqlCommand.Parameters[1].Value = DBNull.Value;
		}
		if (ShopName == null)
		{
			sqlCommand.Parameters[2].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[2].Value = ShopName;
		}
		if (ShopCandelaPath == null)
		{
			sqlCommand.Parameters[3].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[3].Value = ShopCandelaPath;
		}
		if (RecordsToBeSend.HasValue)
		{
			sqlCommand.Parameters[4].Value = RecordsToBeSend.Value;
		}
		else
		{
			sqlCommand.Parameters[4].Value = DBNull.Value;
		}
		if (ThroughCD.HasValue)
		{
			sqlCommand.Parameters[5].Value = ThroughCD.Value;
		}
		else
		{
			sqlCommand.Parameters[5].Value = DBNull.Value;
		}
		if (CMDShellChk == null)
		{
			sqlCommand.Parameters[6].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[6].Value = CMDShellChk;
		}
		ConnectionState state = sqlCommand.Connection.State;
		if ((sqlCommand.Connection.State & ConnectionState.Open) != ConnectionState.Open)
		{
			sqlCommand.Connection.Open();
		}
		try
		{
			return sqlCommand.ExecuteNonQuery();
		}
		finally
		{
			if (state == ConnectionState.Closed)
			{
				sqlCommand.Connection.Close();
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	[HelpKeyword("vs.data.TableAdapter")]
	public virtual int usp_Dsync_PrepareDataForShop(int? ShopId, string ShopName, int? RecordsToBeSend, int? ThroughCD, string CMDShellChk)
	{
		SqlCommand sqlCommand = (SqlCommand)CommandCollection[96];
		if (ShopId.HasValue)
		{
			sqlCommand.Parameters[1].Value = ShopId.Value;
		}
		else
		{
			sqlCommand.Parameters[1].Value = DBNull.Value;
		}
		if (ShopName == null)
		{
			sqlCommand.Parameters[2].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[2].Value = ShopName;
		}
		if (RecordsToBeSend.HasValue)
		{
			sqlCommand.Parameters[3].Value = RecordsToBeSend.Value;
		}
		else
		{
			sqlCommand.Parameters[3].Value = DBNull.Value;
		}
		if (ThroughCD.HasValue)
		{
			sqlCommand.Parameters[4].Value = ThroughCD.Value;
		}
		else
		{
			sqlCommand.Parameters[4].Value = DBNull.Value;
		}
		if (CMDShellChk == null)
		{
			sqlCommand.Parameters[5].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[5].Value = CMDShellChk;
		}
		ConnectionState state = sqlCommand.Connection.State;
		if ((sqlCommand.Connection.State & ConnectionState.Open) != ConnectionState.Open)
		{
			sqlCommand.Connection.Open();
		}
		try
		{
			return sqlCommand.ExecuteNonQuery();
		}
		finally
		{
			if (state == ConnectionState.Closed)
			{
				sqlCommand.Connection.Close();
			}
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	[HelpKeyword("vs.data.TableAdapter")]
	[DebuggerNonUserCode]
	public virtual int usp_Dsync_ReCreateDataForHO(int? ShopId, string ShopName, string ShopCandelaPath, string FileNos)
	{
		SqlCommand sqlCommand = (SqlCommand)CommandCollection[97];
		if (ShopId.HasValue)
		{
			sqlCommand.Parameters[1].Value = ShopId.Value;
		}
		else
		{
			sqlCommand.Parameters[1].Value = DBNull.Value;
		}
		if (ShopName == null)
		{
			sqlCommand.Parameters[2].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[2].Value = ShopName;
		}
		if (ShopCandelaPath == null)
		{
			sqlCommand.Parameters[3].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[3].Value = ShopCandelaPath;
		}
		if (FileNos == null)
		{
			sqlCommand.Parameters[4].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[4].Value = FileNos;
		}
		ConnectionState state = sqlCommand.Connection.State;
		if ((sqlCommand.Connection.State & ConnectionState.Open) != ConnectionState.Open)
		{
			sqlCommand.Connection.Open();
		}
		try
		{
			return sqlCommand.ExecuteNonQuery();
		}
		finally
		{
			if (state == ConnectionState.Closed)
			{
				sqlCommand.Connection.Close();
			}
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	[DebuggerNonUserCode]
	[HelpKeyword("vs.data.TableAdapter")]
	public virtual int usp_Dsync_ReCreateDataForShop(int? ShopId, string ShopName, string FileNos)
	{
		SqlCommand sqlCommand = (SqlCommand)CommandCollection[98];
		if (ShopId.HasValue)
		{
			sqlCommand.Parameters[1].Value = ShopId.Value;
		}
		else
		{
			sqlCommand.Parameters[1].Value = DBNull.Value;
		}
		if (ShopName == null)
		{
			sqlCommand.Parameters[2].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[2].Value = ShopName;
		}
		if (FileNos == null)
		{
			sqlCommand.Parameters[3].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[3].Value = FileNos;
		}
		ConnectionState state = sqlCommand.Connection.State;
		if ((sqlCommand.Connection.State & ConnectionState.Open) != ConnectionState.Open)
		{
			sqlCommand.Connection.Open();
		}
		try
		{
			return sqlCommand.ExecuteNonQuery();
		}
		finally
		{
			if (state == ConnectionState.Closed)
			{
				sqlCommand.Connection.Close();
			}
		}
	}

	[HelpKeyword("vs.data.TableAdapter")]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	[DebuggerNonUserCode]
	public virtual int usp_GetLiveInventory(DateTime? ToDate, int? ShopId)
	{
		SqlCommand sqlCommand = (SqlCommand)CommandCollection[99];
		if (ToDate.HasValue)
		{
			sqlCommand.Parameters[1].Value = ToDate.Value;
		}
		else
		{
			sqlCommand.Parameters[1].Value = DBNull.Value;
		}
		if (ShopId.HasValue)
		{
			sqlCommand.Parameters[2].Value = ShopId.Value;
		}
		else
		{
			sqlCommand.Parameters[2].Value = DBNull.Value;
		}
		ConnectionState state = sqlCommand.Connection.State;
		if ((sqlCommand.Connection.State & ConnectionState.Open) != ConnectionState.Open)
		{
			sqlCommand.Connection.Open();
		}
		try
		{
			return sqlCommand.ExecuteNonQuery();
		}
		finally
		{
			if (state == ConnectionState.Closed)
			{
				sqlCommand.Connection.Close();
			}
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	[DebuggerNonUserCode]
	[HelpKeyword("vs.data.TableAdapter")]
	public virtual int UspInsertFinjaSapphirePointsDetail(int? earning_id, int? member_Id, int? shop_id, int? member_shop_id, int? sale_id, int? Consume_point, DateTime? transaction_Date, string source)
	{
		SqlCommand sqlCommand = (SqlCommand)CommandCollection[100];
		if (earning_id.HasValue)
		{
			sqlCommand.Parameters[1].Value = earning_id.Value;
		}
		else
		{
			sqlCommand.Parameters[1].Value = DBNull.Value;
		}
		if (member_Id.HasValue)
		{
			sqlCommand.Parameters[2].Value = member_Id.Value;
		}
		else
		{
			sqlCommand.Parameters[2].Value = DBNull.Value;
		}
		if (shop_id.HasValue)
		{
			sqlCommand.Parameters[3].Value = shop_id.Value;
		}
		else
		{
			sqlCommand.Parameters[3].Value = DBNull.Value;
		}
		if (member_shop_id.HasValue)
		{
			sqlCommand.Parameters[4].Value = member_shop_id.Value;
		}
		else
		{
			sqlCommand.Parameters[4].Value = DBNull.Value;
		}
		if (sale_id.HasValue)
		{
			sqlCommand.Parameters[5].Value = sale_id.Value;
		}
		else
		{
			sqlCommand.Parameters[5].Value = DBNull.Value;
		}
		if (Consume_point.HasValue)
		{
			sqlCommand.Parameters[6].Value = Consume_point.Value;
		}
		else
		{
			sqlCommand.Parameters[6].Value = DBNull.Value;
		}
		if (transaction_Date.HasValue)
		{
			sqlCommand.Parameters[7].Value = transaction_Date.Value;
		}
		else
		{
			sqlCommand.Parameters[7].Value = DBNull.Value;
		}
		if (source == null)
		{
			sqlCommand.Parameters[8].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[8].Value = source;
		}
		ConnectionState state = sqlCommand.Connection.State;
		if ((sqlCommand.Connection.State & ConnectionState.Open) != ConnectionState.Open)
		{
			sqlCommand.Connection.Open();
		}
		try
		{
			return sqlCommand.ExecuteNonQuery();
		}
		finally
		{
			if (state == ConnectionState.Closed)
			{
				sqlCommand.Connection.Close();
			}
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	[DebuggerNonUserCode]
	[HelpKeyword("vs.data.TableAdapter")]
	public virtual int uspSelectSTRDetail(int? Product_code_Only, int? optBoth, int? optProductName, int? optProductCode, string optCostShow, int? STR_id)
	{
		SqlCommand sqlCommand = (SqlCommand)CommandCollection[101];
		if (Product_code_Only.HasValue)
		{
			sqlCommand.Parameters[1].Value = Product_code_Only.Value;
		}
		else
		{
			sqlCommand.Parameters[1].Value = DBNull.Value;
		}
		if (optBoth.HasValue)
		{
			sqlCommand.Parameters[2].Value = optBoth.Value;
		}
		else
		{
			sqlCommand.Parameters[2].Value = DBNull.Value;
		}
		if (optProductName.HasValue)
		{
			sqlCommand.Parameters[3].Value = optProductName.Value;
		}
		else
		{
			sqlCommand.Parameters[3].Value = DBNull.Value;
		}
		if (optProductCode.HasValue)
		{
			sqlCommand.Parameters[4].Value = optProductCode.Value;
		}
		else
		{
			sqlCommand.Parameters[4].Value = DBNull.Value;
		}
		if (optCostShow == null)
		{
			sqlCommand.Parameters[5].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[5].Value = optCostShow;
		}
		if (STR_id.HasValue)
		{
			sqlCommand.Parameters[6].Value = STR_id.Value;
		}
		else
		{
			sqlCommand.Parameters[6].Value = DBNull.Value;
		}
		ConnectionState state = sqlCommand.Connection.State;
		if ((sqlCommand.Connection.State & ConnectionState.Open) != ConnectionState.Open)
		{
			sqlCommand.Connection.Open();
		}
		try
		{
			return sqlCommand.ExecuteNonQuery();
		}
		finally
		{
			if (state == ConnectionState.Closed)
			{
				sqlCommand.Connection.Close();
			}
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	[DebuggerNonUserCode]
	[HelpKeyword("vs.data.TableAdapter")]
	public virtual int writetofile(string content, string filename)
	{
		SqlCommand sqlCommand = (SqlCommand)CommandCollection[102];
		if (content == null)
		{
			sqlCommand.Parameters[1].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[1].Value = content;
		}
		if (filename == null)
		{
			sqlCommand.Parameters[2].Value = DBNull.Value;
		}
		else
		{
			sqlCommand.Parameters[2].Value = filename;
		}
		ConnectionState state = sqlCommand.Connection.State;
		if ((sqlCommand.Connection.State & ConnectionState.Open) != ConnectionState.Open)
		{
			sqlCommand.Connection.Open();
		}
		try
		{
			return sqlCommand.ExecuteNonQuery();
		}
		finally
		{
			if (state == ConnectionState.Closed)
			{
				sqlCommand.Connection.Close();
			}
		}
	}

	[HelpKeyword("vs.data.TableAdapter")]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	[DebuggerNonUserCode]
	public virtual int wsp_DSync_ProcessReceivedLog()
	{
		SqlCommand sqlCommand = (SqlCommand)CommandCollection[103];
		ConnectionState state = sqlCommand.Connection.State;
		if ((sqlCommand.Connection.State & ConnectionState.Open) != ConnectionState.Open)
		{
			sqlCommand.Connection.Open();
		}
		try
		{
			return sqlCommand.ExecuteNonQuery();
		}
		finally
		{
			if (state == ConnectionState.Closed)
			{
				sqlCommand.Connection.Close();
			}
		}
	}
}
