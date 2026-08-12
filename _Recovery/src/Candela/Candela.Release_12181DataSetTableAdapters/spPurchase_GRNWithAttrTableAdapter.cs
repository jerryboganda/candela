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
[DesignerCategory("code")]
[HelpKeyword("vs.data.TableAdapter")]
[DataObject(true)]
[ToolboxItem(true)]
public class spPurchase_GRNWithAttrTableAdapter : Component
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

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	public spPurchase_GRNWithAttrTableAdapter()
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
		dataTableMapping.DataSetTable = "spPurchase_GRNWithAttr";
		dataTableMapping.ColumnMappings.Add("vendor_name", "vendor_name");
		dataTableMapping.ColumnMappings.Add("product_code", "product_code");
		dataTableMapping.ColumnMappings.Add("ProductGender", "ProductGender");
		dataTableMapping.ColumnMappings.Add("product_name", "product_name");
		dataTableMapping.ColumnMappings.Add("Technical_details", "Technical_details");
		dataTableMapping.ColumnMappings.Add("Purchase_Unit", "Purchase_Unit");
		dataTableMapping.ColumnMappings.Add("Rate", "Rate");
		dataTableMapping.ColumnMappings.Add("Disc", "Disc");
		dataTableMapping.ColumnMappings.Add("ST", "ST");
		dataTableMapping.ColumnMappings.Add("Qty", "Qty");
		dataTableMapping.ColumnMappings.Add("NetRate", "NetRate");
		dataTableMapping.ColumnMappings.Add("company_name", "company_name");
		dataTableMapping.ColumnMappings.Add("company_address", "company_address");
		dataTableMapping.ColumnMappings.Add("Category_Name", "Category_Name");
		dataTableMapping.ColumnMappings.Add("SubCategory", "SubCategory");
		dataTableMapping.ColumnMappings.Add("UOM", "UOM");
		dataTableMapping.ColumnMappings.Add("FOC", "FOC");
		dataTableMapping.ColumnMappings.Add("invoice_no", "invoice_no");
		dataTableMapping.ColumnMappings.Add("invoice_date", "invoice_date");
		dataTableMapping.ColumnMappings.Add("bill_no", "bill_no");
		dataTableMapping.ColumnMappings.Add("bill_date", "bill_date");
		dataTableMapping.ColumnMappings.Add("batch_no", "batch_no");
		dataTableMapping.ColumnMappings.Add("adjustment_amount", "adjustment_amount");
		dataTableMapping.ColumnMappings.Add("sales_tax", "sales_tax");
		dataTableMapping.ColumnMappings.Add("U_Qty", "U_Qty");
		dataTableMapping.ColumnMappings.Add("LoadingExp", "LoadingExp");
		dataTableMapping.ColumnMappings.Add("FreightExp", "FreightExp");
		dataTableMapping.ColumnMappings.Add("OtherExp", "OtherExp");
		dataTableMapping.ColumnMappings.Add("GRN_Comment", "GRN_Comment");
		dataTableMapping.ColumnMappings.Add("due_date", "due_date");
		dataTableMapping.ColumnMappings.Add("Purchase_factor", "Purchase_factor");
		dataTableMapping.ColumnMappings.Add("Code", "Code");
		dataTableMapping.ColumnMappings.Add("STN_no", "STN_no");
		dataTableMapping.ColumnMappings.Add("shop_name", "shop_name");
		dataTableMapping.ColumnMappings.Add("shop_code", "shop_code");
		dataTableMapping.ColumnMappings.Add("address", "address");
		dataTableMapping.ColumnMappings.Add("po_no", "po_no");
		dataTableMapping.ColumnMappings.Add("phone1", "phone1");
		dataTableMapping.ColumnMappings.Add("phone2", "phone2");
		dataTableMapping.ColumnMappings.Add("PComments", "PComments");
		dataTableMapping.ColumnMappings.Add("Size", "Size");
		dataTableMapping.ColumnMappings.Add("Color", "Color");
		dataTableMapping.ColumnMappings.Add("Packing Unit", "Packing Unit");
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
		_commandCollection[0].CommandText = "dbo.spPurchase_GRNWithAttr";
		_commandCollection[0].CommandType = CommandType.StoredProcedure;
		_commandCollection[0].Parameters.Add(new SqlParameter("@RETURN_VALUE", SqlDbType.Int, 4, ParameterDirection.ReturnValue, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[0].Parameters.Add(new SqlParameter("@PoIds", SqlDbType.VarChar, 1000, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[0].Parameters.Add(new SqlParameter("@ShopID", SqlDbType.Int, 4, ParameterDirection.Input, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
	}

	[DataObjectMethod(DataObjectMethodType.Fill, true)]
	[DebuggerNonUserCode]
	[HelpKeyword("vs.data.TableAdapter")]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	public virtual int Fill(Release_12181DataSet.spPurchase_GRNWithAttrDataTable dataTable, string PoIds, int? ShopID)
	{
		Adapter.SelectCommand = CommandCollection[0];
		if (PoIds == null)
		{
			Adapter.SelectCommand.Parameters[1].Value = DBNull.Value;
		}
		else
		{
			Adapter.SelectCommand.Parameters[1].Value = PoIds;
		}
		if (ShopID.HasValue)
		{
			Adapter.SelectCommand.Parameters[2].Value = ShopID.Value;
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

	[HelpKeyword("vs.data.TableAdapter")]
	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	[DataObjectMethod(DataObjectMethodType.Select, true)]
	public virtual Release_12181DataSet.spPurchase_GRNWithAttrDataTable GetData(string PoIds, int? ShopID)
	{
		Adapter.SelectCommand = CommandCollection[0];
		if (PoIds == null)
		{
			Adapter.SelectCommand.Parameters[1].Value = DBNull.Value;
		}
		else
		{
			Adapter.SelectCommand.Parameters[1].Value = PoIds;
		}
		if (ShopID.HasValue)
		{
			Adapter.SelectCommand.Parameters[2].Value = ShopID.Value;
		}
		else
		{
			Adapter.SelectCommand.Parameters[2].Value = DBNull.Value;
		}
		Release_12181DataSet.spPurchase_GRNWithAttrDataTable spPurchase_GRNWithAttrDataTable = new Release_12181DataSet.spPurchase_GRNWithAttrDataTable();
		Adapter.Fill(spPurchase_GRNWithAttrDataTable);
		return spPurchase_GRNWithAttrDataTable;
	}
}
