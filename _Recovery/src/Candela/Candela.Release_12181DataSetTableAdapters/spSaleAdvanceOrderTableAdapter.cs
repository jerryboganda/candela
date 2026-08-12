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

[HelpKeyword("vs.data.TableAdapter")]
[ToolboxItem(true)]
[Designer("Microsoft.VSDesigner.DataSource.Design.TableAdapterDesigner, Microsoft.VSDesigner, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
[DataObject(true)]
[DesignerCategory("code")]
public class spSaleAdvanceOrderTableAdapter : Component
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
	public spSaleAdvanceOrderTableAdapter()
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
		dataTableMapping.DataSetTable = "spSaleAdvanceOrder";
		dataTableMapping.ColumnMappings.Add("shop_id", "shop_id");
		dataTableMapping.ColumnMappings.Add("ref_no", "ref_no");
		dataTableMapping.ColumnMappings.Add("order_date", "order_date");
		dataTableMapping.ColumnMappings.Add("delivery_date", "delivery_date");
		dataTableMapping.ColumnMappings.Add("customer_name", "customer_name");
		dataTableMapping.ColumnMappings.Add("customer_address", "customer_address");
		dataTableMapping.ColumnMappings.Add("customer_contact_no", "customer_contact_no");
		dataTableMapping.ColumnMappings.Add("total_amount", "total_amount");
		dataTableMapping.ColumnMappings.Add("advance_received", "advance_received");
		dataTableMapping.ColumnMappings.Add("status", "status");
		dataTableMapping.ColumnMappings.Add("Cancel_Amount", "Cancel_Amount");
		dataTableMapping.ColumnMappings.Add("item_name", "item_name");
		dataTableMapping.ColumnMappings.Add("product_code", "product_code");
		dataTableMapping.ColumnMappings.Add("qty", "qty");
		dataTableMapping.ColumnMappings.Add("unit_price", "unit_price");
		dataTableMapping.ColumnMappings.Add("ref_type", "ref_type");
		dataTableMapping.ColumnMappings.Add("comments", "comments");
		dataTableMapping.ColumnMappings.Add("Try_Date", "Try_Date");
		dataTableMapping.ColumnMappings.Add("Balance_amount", "Balance_amount");
		dataTableMapping.ColumnMappings.Add("Mark_discount", "Mark_discount");
		dataTableMapping.ColumnMappings.Add("product_discount_amount", "product_discount_amount");
		dataTableMapping.ColumnMappings.Add("adjustment_amount", "adjustment_amount");
		dataTableMapping.ColumnMappings.Add("pro_weight", "pro_weight");
		dataTableMapping.ColumnMappings.Add("pro_vat", "pro_vat");
		dataTableMapping.ColumnMappings.Add("Address", "Address");
		dataTableMapping.ColumnMappings.Add("Phone1", "Phone1");
		dataTableMapping.ColumnMappings.Add("mem_discount_amount", "mem_discount_amount");
		dataTableMapping.ColumnMappings.Add("CompanyName", "CompanyName");
		dataTableMapping.ColumnMappings.Add("Batch_No", "Batch_No");
		dataTableMapping.ColumnMappings.Add("SalePerson", "SalePerson");
		dataTableMapping.ColumnMappings.Add("SalePersonCode", "SalePersonCode");
		dataTableMapping.ColumnMappings.Add("UserName", "UserName");
		dataTableMapping.ColumnMappings.Add("IsCancelled", "IsCancelled");
		dataTableMapping.ColumnMappings.Add("technicalDetails", "technicalDetails");
		dataTableMapping.ColumnMappings.Add("NTN_NO", "NTN_NO");
		dataTableMapping.ColumnMappings.Add("STN_No", "STN_No");
		_adapter.TableMappings.Add(dataTableMapping);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	private void InitConnection()
	{
		_connection = new SqlConnection();
		_connection.ConnectionString = MySettings.Default.Release_12183ConnectionString();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	private void InitCommandCollection()
	{
		_commandCollection = new SqlCommand[1];
		_commandCollection[0] = new SqlCommand();
		_commandCollection[0].Connection = Connection;
		_commandCollection[0].CommandText = "dbo.spSaleAdvanceOrder";
		_commandCollection[0].CommandType = CommandType.StoredProcedure;
		_commandCollection[0].Parameters.Add(new SqlParameter("@RETURN_VALUE", SqlDbType.Int, 4, ParameterDirection.ReturnValue, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[0].Parameters.Add(new SqlParameter("@Order_id", SqlDbType.Int, 4, ParameterDirection.Input, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[0].Parameters.Add(new SqlParameter("@Shop_id", SqlDbType.Int, 4, ParameterDirection.Input, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
	}

	[HelpKeyword("vs.data.TableAdapter")]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	[DebuggerNonUserCode]
	[DataObjectMethod(DataObjectMethodType.Fill, true)]
	public virtual int Fill(Release_12181DataSet.spSaleAdvanceOrderDataTable dataTable, int? Order_id, int? Shop_id)
	{
		Adapter.SelectCommand = CommandCollection[0];
		if (Order_id.HasValue)
		{
			Adapter.SelectCommand.Parameters[1].Value = Order_id.Value;
		}
		else
		{
			Adapter.SelectCommand.Parameters[1].Value = DBNull.Value;
		}
		if (Shop_id.HasValue)
		{
			Adapter.SelectCommand.Parameters[2].Value = Shop_id.Value;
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

	[DataObjectMethod(DataObjectMethodType.Select, true)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	[HelpKeyword("vs.data.TableAdapter")]
	[DebuggerNonUserCode]
	public virtual Release_12181DataSet.spSaleAdvanceOrderDataTable GetData(int? Order_id, int? Shop_id)
	{
		Adapter.SelectCommand = CommandCollection[0];
		if (Order_id.HasValue)
		{
			Adapter.SelectCommand.Parameters[1].Value = Order_id.Value;
		}
		else
		{
			Adapter.SelectCommand.Parameters[1].Value = DBNull.Value;
		}
		if (Shop_id.HasValue)
		{
			Adapter.SelectCommand.Parameters[2].Value = Shop_id.Value;
		}
		else
		{
			Adapter.SelectCommand.Parameters[2].Value = DBNull.Value;
		}
		Release_12181DataSet.spSaleAdvanceOrderDataTable spSaleAdvanceOrderDataTable = new Release_12181DataSet.spSaleAdvanceOrderDataTable();
		Adapter.Fill(spSaleAdvanceOrderDataTable);
		return spSaleAdvanceOrderDataTable;
	}
}
