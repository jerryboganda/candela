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

[ToolboxItem(true)]
[DesignerCategory("code")]
[DataObject(true)]
[Designer("Microsoft.VSDesigner.DataSource.Design.TableAdapterDesigner, Microsoft.VSDesigner, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
[HelpKeyword("vs.data.TableAdapter")]
public class uspSelectInventoryAdjustmentDetailTableAdapter : Component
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

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	public uspSelectInventoryAdjustmentDetailTableAdapter()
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
		dataTableMapping.DataSetTable = "uspSelectInventoryAdjustmentDetail";
		dataTableMapping.ColumnMappings.Add("vendor_name", "vendor_name");
		dataTableMapping.ColumnMappings.Add("invoice_no", "invoice_no");
		dataTableMapping.ColumnMappings.Add("TransactionDate", "TransactionDate");
		dataTableMapping.ColumnMappings.Add("Product_Item_Id", "Product_Item_Id");
		dataTableMapping.ColumnMappings.Add("Product_Id", "Product_Id");
		dataTableMapping.ColumnMappings.Add("Product_code", "Product_code");
		dataTableMapping.ColumnMappings.Add("Product Name", "Product Name");
		dataTableMapping.ColumnMappings.Add("Size", "Size");
		dataTableMapping.ColumnMappings.Add("Color", "Color");
		dataTableMapping.ColumnMappings.Add("RPrice", "RPrice");
		dataTableMapping.ColumnMappings.Add("Rate", "Rate");
		dataTableMapping.ColumnMappings.Add("Return Qty", "Return Qty");
		dataTableMapping.ColumnMappings.Add("Return Amount", "Return Amount");
		dataTableMapping.ColumnMappings.Add("Size_ID", "Size_ID");
		dataTableMapping.ColumnMappings.Add("Color_ID", "Color_ID");
		dataTableMapping.ColumnMappings.Add("Unit Qty", "Unit Qty");
		dataTableMapping.ColumnMappings.Add("Comments", "Comments");
		dataTableMapping.ColumnMappings.Add("Product Number", "Product Number");
		dataTableMapping.ColumnMappings.Add("Size Code", "Size Code");
		dataTableMapping.ColumnMappings.Add("Color Code", "Color Code");
		dataTableMapping.ColumnMappings.Add("CostType", "CostType");
		dataTableMapping.ColumnMappings.Add("IsUserDefine", "IsUserDefine");
		dataTableMapping.ColumnMappings.Add("pro_Weight", "pro_Weight");
		dataTableMapping.ColumnMappings.Add("Batch Detail", "Batch Detail");
		dataTableMapping.ColumnMappings.Add("Delete", "Delete");
		dataTableMapping.ColumnMappings.Add("product_batch_no", "product_batch_no");
		dataTableMapping.ColumnMappings.Add("expiry_date", "expiry_date");
		dataTableMapping.ColumnMappings.Add("product_ref_no", "product_ref_no");
		dataTableMapping.ColumnMappings.Add("Discount", "Discount");
		dataTableMapping.ColumnMappings.Add("Product_Sampling", "Product_Sampling");
		dataTableMapping.ColumnMappings.Add("Product_scheme", "Product_scheme");
		dataTableMapping.ColumnMappings.Add("Factor", "Factor");
		dataTableMapping.ColumnMappings.Add("Unit", "Unit");
		dataTableMapping.ColumnMappings.Add("Purchase_qty", "Purchase_qty");
		dataTableMapping.ColumnMappings.Add("Sale_Tax", "Sale_Tax");
		dataTableMapping.ColumnMappings.Add("Product_Discount_amount", "Product_Discount_amount");
		dataTableMapping.ColumnMappings.Add("Sale_Tax_Amount", "Sale_Tax_Amount");
		dataTableMapping.ColumnMappings.Add("Tax_At_Retail_Price", "Tax_At_Retail_Price");
		dataTableMapping.ColumnMappings.Add("N Rate", "N Rate");
		_adapter.TableMappings.Add(dataTableMapping);
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	[DebuggerNonUserCode]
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
		_commandCollection[0].CommandText = "dbo.uspSelectInventoryAdjustmentDetail";
		_commandCollection[0].CommandType = CommandType.StoredProcedure;
		_commandCollection[0].Parameters.Add(new SqlParameter("@RETURN_VALUE", SqlDbType.Int, 4, ParameterDirection.ReturnValue, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[0].Parameters.Add(new SqlParameter("@Flag", SqlDbType.Int, 4, ParameterDirection.Input, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[0].Parameters.Add(new SqlParameter("@PoIds", SqlDbType.VarChar, 1000, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[0].Parameters.Add(new SqlParameter("@ShopID", SqlDbType.Int, 4, ParameterDirection.Input, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
	}

	[DataObjectMethod(DataObjectMethodType.Fill, true)]
	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	[HelpKeyword("vs.data.TableAdapter")]
	public virtual int Fill(Release_12181DataSet.uspSelectInventoryAdjustmentDetailDataTable dataTable, int? Flag, string PoIds, int? ShopID)
	{
		Adapter.SelectCommand = CommandCollection[0];
		if (Flag.HasValue)
		{
			Adapter.SelectCommand.Parameters[1].Value = Flag.Value;
		}
		else
		{
			Adapter.SelectCommand.Parameters[1].Value = DBNull.Value;
		}
		if (PoIds == null)
		{
			Adapter.SelectCommand.Parameters[2].Value = DBNull.Value;
		}
		else
		{
			Adapter.SelectCommand.Parameters[2].Value = PoIds;
		}
		if (ShopID.HasValue)
		{
			Adapter.SelectCommand.Parameters[3].Value = ShopID.Value;
		}
		else
		{
			Adapter.SelectCommand.Parameters[3].Value = DBNull.Value;
		}
		if (ClearBeforeFill)
		{
			dataTable.Clear();
		}
		return Adapter.Fill(dataTable);
	}

	[DebuggerNonUserCode]
	[HelpKeyword("vs.data.TableAdapter")]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	[DataObjectMethod(DataObjectMethodType.Select, true)]
	public virtual Release_12181DataSet.uspSelectInventoryAdjustmentDetailDataTable GetData(int? Flag, string PoIds, int? ShopID)
	{
		Adapter.SelectCommand = CommandCollection[0];
		if (Flag.HasValue)
		{
			Adapter.SelectCommand.Parameters[1].Value = Flag.Value;
		}
		else
		{
			Adapter.SelectCommand.Parameters[1].Value = DBNull.Value;
		}
		if (PoIds == null)
		{
			Adapter.SelectCommand.Parameters[2].Value = DBNull.Value;
		}
		else
		{
			Adapter.SelectCommand.Parameters[2].Value = PoIds;
		}
		if (ShopID.HasValue)
		{
			Adapter.SelectCommand.Parameters[3].Value = ShopID.Value;
		}
		else
		{
			Adapter.SelectCommand.Parameters[3].Value = DBNull.Value;
		}
		Release_12181DataSet.uspSelectInventoryAdjustmentDetailDataTable uspSelectInventoryAdjustmentDetailDataTable = new Release_12181DataSet.uspSelectInventoryAdjustmentDetailDataTable();
		Adapter.Fill(uspSelectInventoryAdjustmentDetailDataTable);
		return uspSelectInventoryAdjustmentDetailDataTable;
	}
}
