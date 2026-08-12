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

namespace Candela.Release_12185DataSetTableAdapters;

[Designer("Microsoft.VSDesigner.DataSource.Design.TableAdapterDesigner, Microsoft.VSDesigner, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
[ToolboxItem(true)]
[DataObject(true)]
[DesignerCategory("code")]
[HelpKeyword("vs.data.TableAdapter")]
public class sp_shopCahManagmentTableAdapter : Component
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

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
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
	public sp_shopCahManagmentTableAdapter()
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
		dataTableMapping.DataSetTable = "sp_shopCahManagment";
		dataTableMapping.ColumnMappings.Add("Shopcashid", "Shopcashid");
		dataTableMapping.ColumnMappings.Add("Start_time", "Start_time");
		dataTableMapping.ColumnMappings.Add("End_time", "End_time");
		dataTableMapping.ColumnMappings.Add("Close_status", "Close_status");
		dataTableMapping.ColumnMappings.Add("Opening_cash", "Opening_cash");
		dataTableMapping.ColumnMappings.Add("Customer_receipt", "Customer_receipt");
		dataTableMapping.ColumnMappings.Add("From_Ho", "From_Ho");
		dataTableMapping.ColumnMappings.Add("From_bank", "From_bank");
		dataTableMapping.ColumnMappings.Add("Expenses", "Expenses");
		dataTableMapping.ColumnMappings.Add("Supplier_payment", "Supplier_payment");
		dataTableMapping.ColumnMappings.Add("Cash_To_Ho", "Cash_To_Ho");
		dataTableMapping.ColumnMappings.Add("Cash_To_bank", "Cash_To_bank");
		dataTableMapping.ColumnMappings.Add("Skimmed_cash", "Skimmed_cash");
		dataTableMapping.ColumnMappings.Add("Cash_To_POS", "Cash_To_POS");
		dataTableMapping.ColumnMappings.Add("System_cash", "System_cash");
		dataTableMapping.ColumnMappings.Add("Physical_cash", "Physical_cash");
		dataTableMapping.ColumnMappings.Add("Difference", "Difference");
		dataTableMapping.ColumnMappings.Add("Cash_submitted", "Cash_submitted");
		dataTableMapping.ColumnMappings.Add("Closing_cash_in_shop", "Closing_cash_in_shop");
		dataTableMapping.ColumnMappings.Add("Closing_cash_in_POS", "Closing_cash_in_POS");
		dataTableMapping.ColumnMappings.Add("Cash_difference_at_POS", "Cash_difference_at_POS");
		dataTableMapping.ColumnMappings.Add("Cash_difference_at_shop", "Cash_difference_at_shop");
		dataTableMapping.ColumnMappings.Add("Cash_counted", "Cash_counted");
		dataTableMapping.ColumnMappings.Add("Cash_submitted_to_bank", "Cash_submitted_to_bank");
		dataTableMapping.ColumnMappings.Add("Cash_submitted_to_Ho", "Cash_submitted_to_Ho");
		dataTableMapping.ColumnMappings.Add("pos_submitted_cash", "pos_submitted_cash");
		dataTableMapping.ColumnMappings.Add("Misc_Income", "Misc_Income");
		dataTableMapping.ColumnMappings.Add("Other_InFlow", "Other_InFlow");
		dataTableMapping.ColumnMappings.Add("Other_OutFlow", "Other_OutFlow");
		_adapter.TableMappings.Add(dataTableMapping);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	private void InitConnection()
	{
		_connection = new SqlConnection();
		_connection.ConnectionString = MySettings.Default.Release_12185ConnectionString();
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	[DebuggerNonUserCode]
	private void InitCommandCollection()
	{
		_commandCollection = new SqlCommand[1];
		_commandCollection[0] = new SqlCommand();
		_commandCollection[0].Connection = Connection;
		_commandCollection[0].CommandText = "dbo.sp_shopCahManagment";
		_commandCollection[0].CommandType = CommandType.StoredProcedure;
		_commandCollection[0].Parameters.Add(new SqlParameter("@RETURN_VALUE", SqlDbType.Int, 4, ParameterDirection.ReturnValue, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[0].Parameters.Add(new SqlParameter("@ShopId", SqlDbType.Decimal, 9, ParameterDirection.Input, 12, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[0].Parameters.Add(new SqlParameter("@Shopcashid", SqlDbType.Decimal, 9, ParameterDirection.Input, 12, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
	}

	[HelpKeyword("vs.data.TableAdapter")]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	[DataObjectMethod(DataObjectMethodType.Fill, true)]
	[DebuggerNonUserCode]
	public virtual int Fill(Release_12185DataSet.sp_shopCahManagmentDataTable dataTable, decimal? ShopId, decimal? Shopcashid)
	{
		Adapter.SelectCommand = CommandCollection[0];
		if (ShopId.HasValue)
		{
			Adapter.SelectCommand.Parameters[1].Value = ShopId.Value;
		}
		else
		{
			Adapter.SelectCommand.Parameters[1].Value = DBNull.Value;
		}
		if (Shopcashid.HasValue)
		{
			Adapter.SelectCommand.Parameters[2].Value = Shopcashid.Value;
		}
		else
		{
			Adapter.SelectCommand.Parameters[2].Value = DBNull.Value;
		}
		if (ClearBeforeFill)
		{
			dataTable.Clear();
		}
		return Adapter.Fill(dataTable);
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	[HelpKeyword("vs.data.TableAdapter")]
	[DebuggerNonUserCode]
	[DataObjectMethod(DataObjectMethodType.Select, true)]
	public virtual Release_12185DataSet.sp_shopCahManagmentDataTable GetData(decimal? ShopId, decimal? Shopcashid)
	{
		Adapter.SelectCommand = CommandCollection[0];
		if (ShopId.HasValue)
		{
			Adapter.SelectCommand.Parameters[1].Value = ShopId.Value;
		}
		else
		{
			Adapter.SelectCommand.Parameters[1].Value = DBNull.Value;
		}
		if (Shopcashid.HasValue)
		{
			Adapter.SelectCommand.Parameters[2].Value = Shopcashid.Value;
		}
		else
		{
			Adapter.SelectCommand.Parameters[2].Value = DBNull.Value;
		}
		Release_12185DataSet.sp_shopCahManagmentDataTable sp_shopCahManagmentDataTable = new Release_12185DataSet.sp_shopCahManagmentDataTable();
		Adapter.Fill(sp_shopCahManagmentDataTable);
		return sp_shopCahManagmentDataTable;
	}
}
