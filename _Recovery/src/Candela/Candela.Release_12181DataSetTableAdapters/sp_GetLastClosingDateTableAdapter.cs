using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Candela.My;
using Microsoft.VisualBasic.CompilerServices;

namespace Candela.Release_12181DataSetTableAdapters;

[Designer("Microsoft.VSDesigner.DataSource.Design.TableAdapterDesigner, Microsoft.VSDesigner, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
[DataObject(true)]
[ToolboxItem(true)]
[HelpKeyword("vs.data.TableAdapter")]
[DesignerCategory("code")]
public class sp_GetLastClosingDateTableAdapter : Component
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	[AccessedThroughProperty("_adapter")]
	private SqlDataAdapter __adapter;

	private SqlConnection _connection;

	private SqlTransaction _transaction;

	private SqlCommand[] _commandCollection;

	private bool _clearBeforeFill;

	private SqlDataAdapter _adapter
	{
		[DebuggerNonUserCode]
		get
		{
			return __adapter;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			__adapter = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	protected internal SqlDataAdapter Adapter
	{
		get
		{
			if (_adapter == null)
			{
				InitAdapter();
			}
			return _adapter;
		}
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	[DebuggerNonUserCode]
	internal SqlConnection Connection
	{
		get
		{
			if (_connection == null)
			{
				InitConnection();
			}
			return _connection;
		}
		set
		{
			_connection = value;
			if (Adapter.InsertCommand != null)
			{
				Adapter.InsertCommand.Connection = value;
			}
			if (Adapter.DeleteCommand != null)
			{
				Adapter.DeleteCommand.Connection = value;
			}
			if (Adapter.UpdateCommand != null)
			{
				Adapter.UpdateCommand.Connection = value;
			}
			for (int i = 0; i < CommandCollection.Length; i = checked(i + 1))
			{
				if (CommandCollection[i] != null)
				{
					CommandCollection[i].Connection = value;
				}
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	internal SqlTransaction Transaction
	{
		get
		{
			return _transaction;
		}
		set
		{
			_transaction = value;
			for (int i = 0; i < CommandCollection.Length; i = checked(i + 1))
			{
				CommandCollection[i].Transaction = _transaction;
			}
			if ((Adapter != null && Adapter.DeleteCommand != null) ? true : false)
			{
				Adapter.DeleteCommand.Transaction = _transaction;
			}
			if ((Adapter != null && Adapter.InsertCommand != null) ? true : false)
			{
				Adapter.InsertCommand.Transaction = _transaction;
			}
			if ((Adapter != null && Adapter.UpdateCommand != null) ? true : false)
			{
				Adapter.UpdateCommand.Transaction = _transaction;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	protected SqlCommand[] CommandCollection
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

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	[DebuggerNonUserCode]
	public bool ClearBeforeFill
	{
		get
		{
			return _clearBeforeFill;
		}
		set
		{
			_clearBeforeFill = value;
		}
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

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	[DebuggerNonUserCode]
	public sp_GetLastClosingDateTableAdapter()
	{
		__ENCAddToList(this);
		ClearBeforeFill = true;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	private void InitAdapter()
	{
		_adapter = new SqlDataAdapter();
		DataTableMapping dataTableMapping = new DataTableMapping();
		dataTableMapping.SourceTable = "Table";
		dataTableMapping.DataSetTable = "sp_GetLastClosingDate";
		dataTableMapping.ColumnMappings.Add("Start_date", "Start_date");
		dataTableMapping.ColumnMappings.Add("ClosingAmount", "ClosingAmount");
		_adapter.TableMappings.Add(dataTableMapping);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	private void InitConnection()
	{
		_connection = new SqlConnection();
		_connection.ConnectionString = MySettings.Default.Release_12183ConnectionString();
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	[DebuggerNonUserCode]
	private void InitCommandCollection()
	{
		_commandCollection = new SqlCommand[1];
		_commandCollection[0] = new SqlCommand();
		_commandCollection[0].Connection = Connection;
		_commandCollection[0].CommandText = "dbo.sp_GetLastClosingDate";
		_commandCollection[0].CommandType = CommandType.StoredProcedure;
		_commandCollection[0].Parameters.Add(new SqlParameter("@RETURN_VALUE", SqlDbType.Int, 4, ParameterDirection.ReturnValue, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[0].Parameters.Add(new SqlParameter("@intLocationID", SqlDbType.Int, 4, ParameterDirection.Input, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[0].Parameters.Add(new SqlParameter("@Tr_Type", SqlDbType.VarChar, 10, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[0].Parameters.Add(new SqlParameter("@Ret_Closing_Date", SqlDbType.DateTime, 8, ParameterDirection.InputOutput, 23, 3, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[0].Parameters.Add(new SqlParameter("@Ret_Closing_Amount", SqlDbType.Float, 8, ParameterDirection.InputOutput, 53, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
	}

	[DataObjectMethod(DataObjectMethodType.Fill, true)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	[HelpKeyword("vs.data.TableAdapter")]
	[DebuggerNonUserCode]
	public virtual int Fill(Release_12181DataSet.sp_GetLastClosingDateDataTable dataTable, int? intLocationID, string Tr_Type, ref DateTime? Ret_Closing_Date, ref double? Ret_Closing_Amount)
	{
		Adapter.SelectCommand = CommandCollection[0];
		if (intLocationID.HasValue)
		{
			Adapter.SelectCommand.Parameters[1].Value = intLocationID.Value;
		}
		else
		{
			Adapter.SelectCommand.Parameters[1].Value = DBNull.Value;
		}
		if (Tr_Type == null)
		{
			Adapter.SelectCommand.Parameters[2].Value = DBNull.Value;
		}
		else
		{
			Adapter.SelectCommand.Parameters[2].Value = Tr_Type;
		}
		if (Ret_Closing_Date.HasValue)
		{
			Adapter.SelectCommand.Parameters[3].Value = Ret_Closing_Date.Value;
		}
		else
		{
			Adapter.SelectCommand.Parameters[3].Value = DBNull.Value;
		}
		if (Ret_Closing_Amount.HasValue)
		{
			Adapter.SelectCommand.Parameters[4].Value = Ret_Closing_Amount.Value;
		}
		else
		{
			Adapter.SelectCommand.Parameters[4].Value = DBNull.Value;
		}
		if (ClearBeforeFill)
		{
			dataTable.Clear();
		}
		int result = Adapter.Fill(dataTable);
		if (Adapter.SelectCommand.Parameters[3].Value == null || (((object)Adapter.SelectCommand.Parameters[3].Value.GetType() == typeof(DBNull)) ? true : false))
		{
			Ret_Closing_Date = null;
		}
		else
		{
			Ret_Closing_Date = Conversions.ToDate(Adapter.SelectCommand.Parameters[3].Value);
		}
		if (Adapter.SelectCommand.Parameters[4].Value == null || (((object)Adapter.SelectCommand.Parameters[4].Value.GetType() == typeof(DBNull)) ? true : false))
		{
			Ret_Closing_Amount = null;
		}
		else
		{
			Ret_Closing_Amount = Conversions.ToDouble(Adapter.SelectCommand.Parameters[4].Value);
		}
		return result;
	}

	[DataObjectMethod(DataObjectMethodType.Select, true)]
	[HelpKeyword("vs.data.TableAdapter")]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	[DebuggerNonUserCode]
	public virtual Release_12181DataSet.sp_GetLastClosingDateDataTable GetData(int? intLocationID, string Tr_Type, ref DateTime? Ret_Closing_Date, ref double? Ret_Closing_Amount)
	{
		Adapter.SelectCommand = CommandCollection[0];
		if (intLocationID.HasValue)
		{
			Adapter.SelectCommand.Parameters[1].Value = intLocationID.Value;
		}
		else
		{
			Adapter.SelectCommand.Parameters[1].Value = DBNull.Value;
		}
		if (Tr_Type == null)
		{
			Adapter.SelectCommand.Parameters[2].Value = DBNull.Value;
		}
		else
		{
			Adapter.SelectCommand.Parameters[2].Value = Tr_Type;
		}
		if (Ret_Closing_Date.HasValue)
		{
			Adapter.SelectCommand.Parameters[3].Value = Ret_Closing_Date.Value;
		}
		else
		{
			Adapter.SelectCommand.Parameters[3].Value = DBNull.Value;
		}
		if (Ret_Closing_Amount.HasValue)
		{
			Adapter.SelectCommand.Parameters[4].Value = Ret_Closing_Amount.Value;
		}
		else
		{
			Adapter.SelectCommand.Parameters[4].Value = DBNull.Value;
		}
		Release_12181DataSet.sp_GetLastClosingDateDataTable sp_GetLastClosingDateDataTable = new Release_12181DataSet.sp_GetLastClosingDateDataTable();
		Adapter.Fill(sp_GetLastClosingDateDataTable);
		if (Adapter.SelectCommand.Parameters[3].Value == null || (((object)Adapter.SelectCommand.Parameters[3].Value.GetType() == typeof(DBNull)) ? true : false))
		{
			Ret_Closing_Date = null;
		}
		else
		{
			Ret_Closing_Date = Conversions.ToDate(Adapter.SelectCommand.Parameters[3].Value);
		}
		if (Adapter.SelectCommand.Parameters[4].Value == null || (((object)Adapter.SelectCommand.Parameters[4].Value.GetType() == typeof(DBNull)) ? true : false))
		{
			Ret_Closing_Amount = null;
		}
		else
		{
			Ret_Closing_Amount = Conversions.ToDouble(Adapter.SelectCommand.Parameters[4].Value);
		}
		return sp_GetLastClosingDateDataTable;
	}
}
