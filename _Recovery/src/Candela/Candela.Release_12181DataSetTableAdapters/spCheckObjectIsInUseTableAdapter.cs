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

namespace Candela.Release_12181DataSetTableAdapters;

[Designer("Microsoft.VSDesigner.DataSource.Design.TableAdapterDesigner, Microsoft.VSDesigner, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
[HelpKeyword("vs.data.TableAdapter")]
[ToolboxItem(true)]
[DesignerCategory("code")]
[DataObject(true)]
public class spCheckObjectIsInUseTableAdapter : Component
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

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	[DebuggerNonUserCode]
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

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	[DebuggerNonUserCode]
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

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	[DebuggerNonUserCode]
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
	public spCheckObjectIsInUseTableAdapter()
	{
		__ENCAddToList(this);
		ClearBeforeFill = true;
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	[DebuggerNonUserCode]
	private void InitAdapter()
	{
		_adapter = new SqlDataAdapter();
		DataTableMapping dataTableMapping = new DataTableMapping();
		dataTableMapping.SourceTable = "Table";
		dataTableMapping.DataSetTable = "spCheckObjectIsInUse";
		dataTableMapping.ColumnMappings.Add("session_id", "session_id");
		dataTableMapping.ColumnMappings.Add("request_id", "request_id");
		dataTableMapping.ColumnMappings.Add("start_time", "start_time");
		dataTableMapping.ColumnMappings.Add("status", "status");
		dataTableMapping.ColumnMappings.Add("command", "command");
		dataTableMapping.ColumnMappings.Add("sql_handle", "sql_handle");
		dataTableMapping.ColumnMappings.Add("statement_start_offset", "statement_start_offset");
		dataTableMapping.ColumnMappings.Add("statement_end_offset", "statement_end_offset");
		dataTableMapping.ColumnMappings.Add("plan_handle", "plan_handle");
		dataTableMapping.ColumnMappings.Add("database_id", "database_id");
		dataTableMapping.ColumnMappings.Add("user_id", "user_id");
		dataTableMapping.ColumnMappings.Add("connection_id", "connection_id");
		dataTableMapping.ColumnMappings.Add("blocking_session_id", "blocking_session_id");
		dataTableMapping.ColumnMappings.Add("wait_type", "wait_type");
		dataTableMapping.ColumnMappings.Add("wait_time", "wait_time");
		dataTableMapping.ColumnMappings.Add("last_wait_type", "last_wait_type");
		dataTableMapping.ColumnMappings.Add("wait_resource", "wait_resource");
		dataTableMapping.ColumnMappings.Add("open_transaction_count", "open_transaction_count");
		dataTableMapping.ColumnMappings.Add("open_resultset_count", "open_resultset_count");
		dataTableMapping.ColumnMappings.Add("transaction_id", "transaction_id");
		dataTableMapping.ColumnMappings.Add("context_info", "context_info");
		dataTableMapping.ColumnMappings.Add("percent_complete", "percent_complete");
		dataTableMapping.ColumnMappings.Add("estimated_completion_time", "estimated_completion_time");
		dataTableMapping.ColumnMappings.Add("cpu_time", "cpu_time");
		dataTableMapping.ColumnMappings.Add("total_elapsed_time", "total_elapsed_time");
		dataTableMapping.ColumnMappings.Add("scheduler_id", "scheduler_id");
		dataTableMapping.ColumnMappings.Add("task_address", "task_address");
		dataTableMapping.ColumnMappings.Add("reads", "reads");
		dataTableMapping.ColumnMappings.Add("writes", "writes");
		dataTableMapping.ColumnMappings.Add("logical_reads", "logical_reads");
		dataTableMapping.ColumnMappings.Add("text_size", "text_size");
		dataTableMapping.ColumnMappings.Add("language", "language");
		dataTableMapping.ColumnMappings.Add("date_format", "date_format");
		dataTableMapping.ColumnMappings.Add("date_first", "date_first");
		dataTableMapping.ColumnMappings.Add("quoted_identifier", "quoted_identifier");
		dataTableMapping.ColumnMappings.Add("arithabort", "arithabort");
		dataTableMapping.ColumnMappings.Add("ansi_null_dflt_on", "ansi_null_dflt_on");
		dataTableMapping.ColumnMappings.Add("ansi_defaults", "ansi_defaults");
		dataTableMapping.ColumnMappings.Add("ansi_warnings", "ansi_warnings");
		dataTableMapping.ColumnMappings.Add("ansi_padding", "ansi_padding");
		dataTableMapping.ColumnMappings.Add("ansi_nulls", "ansi_nulls");
		dataTableMapping.ColumnMappings.Add("concat_null_yields_null", "concat_null_yields_null");
		dataTableMapping.ColumnMappings.Add("transaction_isolation_level", "transaction_isolation_level");
		dataTableMapping.ColumnMappings.Add("lock_timeout", "lock_timeout");
		dataTableMapping.ColumnMappings.Add("deadlock_priority", "deadlock_priority");
		dataTableMapping.ColumnMappings.Add("row_count", "row_count");
		dataTableMapping.ColumnMappings.Add("prev_error", "prev_error");
		dataTableMapping.ColumnMappings.Add("nest_level", "nest_level");
		dataTableMapping.ColumnMappings.Add("granted_query_memory", "granted_query_memory");
		dataTableMapping.ColumnMappings.Add("executing_managed_code", "executing_managed_code");
		dataTableMapping.ColumnMappings.Add("group_id", "group_id");
		dataTableMapping.ColumnMappings.Add("query_hash", "query_hash");
		dataTableMapping.ColumnMappings.Add("query_plan_hash", "query_plan_hash");
		dataTableMapping.ColumnMappings.Add("statement_sql_handle", "statement_sql_handle");
		dataTableMapping.ColumnMappings.Add("statement_context_id", "statement_context_id");
		dataTableMapping.ColumnMappings.Add("dbid", "dbid");
		dataTableMapping.ColumnMappings.Add("objectid", "objectid");
		dataTableMapping.ColumnMappings.Add("number", "number");
		dataTableMapping.ColumnMappings.Add("encrypted", "encrypted");
		dataTableMapping.ColumnMappings.Add("text", "text");
		_adapter.TableMappings.Add(dataTableMapping);
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	[DebuggerNonUserCode]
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
		_commandCollection[0].CommandText = "dbo.spCheckObjectIsInUse";
		_commandCollection[0].CommandType = CommandType.StoredProcedure;
		_commandCollection[0].Parameters.Add(new SqlParameter("@RETURN_VALUE", SqlDbType.Int, 4, ParameterDirection.ReturnValue, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[0].Parameters.Add(new SqlParameter("@objName", SqlDbType.NVarChar, 100, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
	}

	[DataObjectMethod(DataObjectMethodType.Fill, true)]
	[HelpKeyword("vs.data.TableAdapter")]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	[DebuggerNonUserCode]
	public virtual int Fill(Release_12181DataSet.spCheckObjectIsInUseDataTable dataTable, string objName)
	{
		Adapter.SelectCommand = CommandCollection[0];
		if (objName == null)
		{
			Adapter.SelectCommand.Parameters[1].Value = DBNull.Value;
		}
		else
		{
			Adapter.SelectCommand.Parameters[1].Value = objName;
		}
		if (ClearBeforeFill)
		{
			dataTable.Clear();
		}
		return Adapter.Fill(dataTable);
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	[DebuggerNonUserCode]
	[HelpKeyword("vs.data.TableAdapter")]
	[DataObjectMethod(DataObjectMethodType.Select, true)]
	public virtual Release_12181DataSet.spCheckObjectIsInUseDataTable GetData(string objName)
	{
		Adapter.SelectCommand = CommandCollection[0];
		if (objName == null)
		{
			Adapter.SelectCommand.Parameters[1].Value = DBNull.Value;
		}
		else
		{
			Adapter.SelectCommand.Parameters[1].Value = objName;
		}
		Release_12181DataSet.spCheckObjectIsInUseDataTable spCheckObjectIsInUseDataTable = new Release_12181DataSet.spCheckObjectIsInUseDataTable();
		Adapter.Fill(spCheckObjectIsInUseDataTable);
		return spCheckObjectIsInUseDataTable;
	}
}
