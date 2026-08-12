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

[DesignerCategory("code")]
[HelpKeyword("vs.data.TableAdapter")]
[ToolboxItem(true)]
[Designer("Microsoft.VSDesigner.DataSource.Design.TableAdapterDesigner, Microsoft.VSDesigner, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
[DataObject(true)]
public class sp_Rpt_AgedPayableLedger_FutureTableAdapter : Component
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

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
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
	public sp_Rpt_AgedPayableLedger_FutureTableAdapter()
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
		dataTableMapping.DataSetTable = "sp_Rpt_AgedPayableLedger_Future";
		dataTableMapping.ColumnMappings.Add("Vendor_Id", "Vendor_Id");
		dataTableMapping.ColumnMappings.Add("Vendor_name", "Vendor_name");
		dataTableMapping.ColumnMappings.Add("Ledger", "Ledger");
		dataTableMapping.ColumnMappings.Add("FirstCreditAmount", "FirstCreditAmount");
		dataTableMapping.ColumnMappings.Add("SecondCreditAmount", "SecondCreditAmount");
		dataTableMapping.ColumnMappings.Add("ThirdCreditAmount", "ThirdCreditAmount");
		dataTableMapping.ColumnMappings.Add("FourthCreditAmount", "FourthCreditAmount");
		dataTableMapping.ColumnMappings.Add("FourthPlus", "FourthPlus");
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
		_commandCollection[0].CommandText = "dbo.sp_Rpt_AgedPayableLedger_Future";
		_commandCollection[0].CommandType = CommandType.StoredProcedure;
		_commandCollection[0].Parameters.Add(new SqlParameter("@RETURN_VALUE", SqlDbType.Int, 4, ParameterDirection.ReturnValue, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[0].Parameters.Add(new SqlParameter("@Date", SqlDbType.VarChar, 25, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[0].Parameters.Add(new SqlParameter("@Location_Id", SqlDbType.Int, 4, ParameterDirection.Input, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[0].Parameters.Add(new SqlParameter("@SortedBy", SqlDbType.Int, 4, ParameterDirection.Input, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[0].Parameters.Add(new SqlParameter("@Slot1From", SqlDbType.Int, 4, ParameterDirection.Input, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[0].Parameters.Add(new SqlParameter("@Slot1To", SqlDbType.Int, 4, ParameterDirection.Input, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[0].Parameters.Add(new SqlParameter("@Slot2From", SqlDbType.Int, 4, ParameterDirection.Input, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[0].Parameters.Add(new SqlParameter("@Slot2To", SqlDbType.Int, 4, ParameterDirection.Input, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[0].Parameters.Add(new SqlParameter("@Slot3From", SqlDbType.Int, 4, ParameterDirection.Input, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[0].Parameters.Add(new SqlParameter("@Slot3To", SqlDbType.Int, 4, ParameterDirection.Input, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[0].Parameters.Add(new SqlParameter("@Slot4From", SqlDbType.Int, 4, ParameterDirection.Input, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[0].Parameters.Add(new SqlParameter("@Slot4To", SqlDbType.Int, 4, ParameterDirection.Input, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
	}

	[HelpKeyword("vs.data.TableAdapter")]
	[DataObjectMethod(DataObjectMethodType.Fill, true)]
	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	public virtual int Fill(Release_12181DataSet.sp_Rpt_AgedPayableLedger_FutureDataTable dataTable, string _Date, int? Location_Id, int? SortedBy, int? Slot1From, int? Slot1To, int? Slot2From, int? Slot2To, int? Slot3From, int? Slot3To, int? Slot4From, int? Slot4To)
	{
		Adapter.SelectCommand = CommandCollection[0];
		if (_Date == null)
		{
			Adapter.SelectCommand.Parameters[1].Value = DBNull.Value;
		}
		else
		{
			Adapter.SelectCommand.Parameters[1].Value = _Date;
		}
		if (Location_Id.HasValue)
		{
			Adapter.SelectCommand.Parameters[2].Value = Location_Id.Value;
		}
		else
		{
			Adapter.SelectCommand.Parameters[2].Value = DBNull.Value;
		}
		if (SortedBy.HasValue)
		{
			Adapter.SelectCommand.Parameters[3].Value = SortedBy.Value;
		}
		else
		{
			Adapter.SelectCommand.Parameters[3].Value = DBNull.Value;
		}
		if (Slot1From.HasValue)
		{
			Adapter.SelectCommand.Parameters[4].Value = Slot1From.Value;
		}
		else
		{
			Adapter.SelectCommand.Parameters[4].Value = DBNull.Value;
		}
		if (Slot1To.HasValue)
		{
			Adapter.SelectCommand.Parameters[5].Value = Slot1To.Value;
		}
		else
		{
			Adapter.SelectCommand.Parameters[5].Value = DBNull.Value;
		}
		if (Slot2From.HasValue)
		{
			Adapter.SelectCommand.Parameters[6].Value = Slot2From.Value;
		}
		else
		{
			Adapter.SelectCommand.Parameters[6].Value = DBNull.Value;
		}
		if (Slot2To.HasValue)
		{
			Adapter.SelectCommand.Parameters[7].Value = Slot2To.Value;
		}
		else
		{
			Adapter.SelectCommand.Parameters[7].Value = DBNull.Value;
		}
		if (Slot3From.HasValue)
		{
			Adapter.SelectCommand.Parameters[8].Value = Slot3From.Value;
		}
		else
		{
			Adapter.SelectCommand.Parameters[8].Value = DBNull.Value;
		}
		if (Slot3To.HasValue)
		{
			Adapter.SelectCommand.Parameters[9].Value = Slot3To.Value;
		}
		else
		{
			Adapter.SelectCommand.Parameters[9].Value = DBNull.Value;
		}
		if (Slot4From.HasValue)
		{
			Adapter.SelectCommand.Parameters[10].Value = Slot4From.Value;
		}
		else
		{
			Adapter.SelectCommand.Parameters[10].Value = DBNull.Value;
		}
		if (Slot4To.HasValue)
		{
			Adapter.SelectCommand.Parameters[11].Value = Slot4To.Value;
		}
		else
		{
			Adapter.SelectCommand.Parameters[11].Value = DBNull.Value;
		}
		if (ClearBeforeFill)
		{
			dataTable.Clear();
		}
		return Adapter.Fill(dataTable);
	}

	[DataObjectMethod(DataObjectMethodType.Select, true)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	[DebuggerNonUserCode]
	[HelpKeyword("vs.data.TableAdapter")]
	public virtual Release_12181DataSet.sp_Rpt_AgedPayableLedger_FutureDataTable GetData(string _Date, int? Location_Id, int? SortedBy, int? Slot1From, int? Slot1To, int? Slot2From, int? Slot2To, int? Slot3From, int? Slot3To, int? Slot4From, int? Slot4To)
	{
		Adapter.SelectCommand = CommandCollection[0];
		if (_Date == null)
		{
			Adapter.SelectCommand.Parameters[1].Value = DBNull.Value;
		}
		else
		{
			Adapter.SelectCommand.Parameters[1].Value = _Date;
		}
		if (Location_Id.HasValue)
		{
			Adapter.SelectCommand.Parameters[2].Value = Location_Id.Value;
		}
		else
		{
			Adapter.SelectCommand.Parameters[2].Value = DBNull.Value;
		}
		if (SortedBy.HasValue)
		{
			Adapter.SelectCommand.Parameters[3].Value = SortedBy.Value;
		}
		else
		{
			Adapter.SelectCommand.Parameters[3].Value = DBNull.Value;
		}
		if (Slot1From.HasValue)
		{
			Adapter.SelectCommand.Parameters[4].Value = Slot1From.Value;
		}
		else
		{
			Adapter.SelectCommand.Parameters[4].Value = DBNull.Value;
		}
		if (Slot1To.HasValue)
		{
			Adapter.SelectCommand.Parameters[5].Value = Slot1To.Value;
		}
		else
		{
			Adapter.SelectCommand.Parameters[5].Value = DBNull.Value;
		}
		if (Slot2From.HasValue)
		{
			Adapter.SelectCommand.Parameters[6].Value = Slot2From.Value;
		}
		else
		{
			Adapter.SelectCommand.Parameters[6].Value = DBNull.Value;
		}
		if (Slot2To.HasValue)
		{
			Adapter.SelectCommand.Parameters[7].Value = Slot2To.Value;
		}
		else
		{
			Adapter.SelectCommand.Parameters[7].Value = DBNull.Value;
		}
		if (Slot3From.HasValue)
		{
			Adapter.SelectCommand.Parameters[8].Value = Slot3From.Value;
		}
		else
		{
			Adapter.SelectCommand.Parameters[8].Value = DBNull.Value;
		}
		if (Slot3To.HasValue)
		{
			Adapter.SelectCommand.Parameters[9].Value = Slot3To.Value;
		}
		else
		{
			Adapter.SelectCommand.Parameters[9].Value = DBNull.Value;
		}
		if (Slot4From.HasValue)
		{
			Adapter.SelectCommand.Parameters[10].Value = Slot4From.Value;
		}
		else
		{
			Adapter.SelectCommand.Parameters[10].Value = DBNull.Value;
		}
		if (Slot4To.HasValue)
		{
			Adapter.SelectCommand.Parameters[11].Value = Slot4To.Value;
		}
		else
		{
			Adapter.SelectCommand.Parameters[11].Value = DBNull.Value;
		}
		Release_12181DataSet.sp_Rpt_AgedPayableLedger_FutureDataTable sp_Rpt_AgedPayableLedger_FutureDataTable = new Release_12181DataSet.sp_Rpt_AgedPayableLedger_FutureDataTable();
		Adapter.Fill(sp_Rpt_AgedPayableLedger_FutureDataTable);
		return sp_Rpt_AgedPayableLedger_FutureDataTable;
	}
}
