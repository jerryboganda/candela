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
[DataObject(true)]
[Designer("Microsoft.VSDesigner.DataSource.Design.TableAdapterDesigner, Microsoft.VSDesigner, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
[ToolboxItem(true)]
[DesignerCategory("code")]
public class spBillInvoiceNewTableAdapter : Component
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
	public spBillInvoiceNewTableAdapter()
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
		dataTableMapping.DataSetTable = "spBillInvoiceNew";
		dataTableMapping.ColumnMappings.Add("sale_id", "sale_id");
		dataTableMapping.ColumnMappings.Add("GT_amount", "GT_amount");
		dataTableMapping.ColumnMappings.Add("Mark_Discount", "Mark_Discount");
		dataTableMapping.ColumnMappings.Add("NT_amount", "NT_amount");
		dataTableMapping.ColumnMappings.Add("adjustment_amount", "adjustment_amount");
		dataTableMapping.ColumnMappings.Add("sale_date", "sale_date");
		dataTableMapping.ColumnMappings.Add("item_name", "item_name");
		dataTableMapping.ColumnMappings.Add("Product_code", "Product_code");
		dataTableMapping.ColumnMappings.Add("Unit_price", "Unit_price");
		dataTableMapping.ColumnMappings.Add("qty", "qty");
		dataTableMapping.ColumnMappings.Add("product_discount_amount", "product_discount_amount");
		dataTableMapping.ColumnMappings.Add("mem_discount_amount", "mem_discount_amount");
		dataTableMapping.ColumnMappings.Add("pos_code", "pos_code");
		dataTableMapping.ColumnMappings.Add("Address", "Address");
		dataTableMapping.ColumnMappings.Add("phone1", "phone1");
		dataTableMapping.ColumnMappings.Add("member_no", "member_no");
		dataTableMapping.ColumnMappings.Add("member_name", "member_name");
		dataTableMapping.ColumnMappings.Add("Invoice_Caption", "Invoice_Caption");
		dataTableMapping.ColumnMappings.Add("Invoice_Company_Name", "Invoice_Company_Name");
		dataTableMapping.ColumnMappings.Add("Invoice_Product_Name", "Invoice_Product_Name");
		dataTableMapping.ColumnMappings.Add("Print_Inv_No", "Print_Inv_No");
		dataTableMapping.ColumnMappings.Add("Footer_1", "Footer_1");
		dataTableMapping.ColumnMappings.Add("Footer_2", "Footer_2");
		dataTableMapping.ColumnMappings.Add("MOP", "MOP");
		dataTableMapping.ColumnMappings.Add("STN_no", "STN_no");
		dataTableMapping.ColumnMappings.Add("NTN_no", "NTN_no");
		dataTableMapping.ColumnMappings.Add("Print_STN", "Print_STN");
		dataTableMapping.ColumnMappings.Add("print_NTN", "print_NTN");
		dataTableMapping.ColumnMappings.Add("SalePerson", "SalePerson");
		dataTableMapping.ColumnMappings.Add("cust_cash", "cust_cash");
		dataTableMapping.ColumnMappings.Add("cust_bal", "cust_bal");
		dataTableMapping.ColumnMappings.Add("Comments", "Comments");
		dataTableMapping.ColumnMappings.Add("Cust_name", "Cust_name");
		dataTableMapping.ColumnMappings.Add("Technicaldetails", "Technicaldetails");
		dataTableMapping.ColumnMappings.Add("Designer", "Designer");
		dataTableMapping.ColumnMappings.Add("Print_Invoice_Header", "Print_Invoice_Header");
		dataTableMapping.ColumnMappings.Add("Print_Product_Code", "Print_Product_Code");
		dataTableMapping.ColumnMappings.Add("Round_Factor", "Round_Factor");
		dataTableMapping.ColumnMappings.Add("Enable_Decimal", "Enable_Decimal");
		dataTableMapping.ColumnMappings.Add("pro_vat", "pro_vat");
		dataTableMapping.ColumnMappings.Add("Amount_rounding", "Amount_rounding");
		dataTableMapping.ColumnMappings.Add("pro_weight", "pro_weight");
		dataTableMapping.ColumnMappings.Add("VatFactor", "VatFactor");
		dataTableMapping.ColumnMappings.Add("Vat_type", "Vat_type");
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
		_commandCollection[0].CommandText = "dbo.spBillInvoiceNew";
		_commandCollection[0].CommandType = CommandType.StoredProcedure;
		_commandCollection[0].Parameters.Add(new SqlParameter("@RETURN_VALUE", SqlDbType.Int, 4, ParameterDirection.ReturnValue, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[0].Parameters.Add(new SqlParameter("@Flag", SqlDbType.Int, 4, ParameterDirection.Input, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[0].Parameters.Add(new SqlParameter("@SalesIds", SqlDbType.VarChar, 1000, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[0].Parameters.Add(new SqlParameter("@ShopIds", SqlDbType.VarChar, 1000, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
	}

	[HelpKeyword("vs.data.TableAdapter")]
	[DataObjectMethod(DataObjectMethodType.Fill, true)]
	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	public virtual int Fill(Release_12181DataSet.spBillInvoiceNewDataTable dataTable, int? Flag, string SalesIds, string ShopIds)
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
		if (SalesIds == null)
		{
			Adapter.SelectCommand.Parameters[2].Value = DBNull.Value;
		}
		else
		{
			Adapter.SelectCommand.Parameters[2].Value = SalesIds;
		}
		if (ShopIds == null)
		{
			Adapter.SelectCommand.Parameters[3].Value = DBNull.Value;
		}
		else
		{
			Adapter.SelectCommand.Parameters[3].Value = ShopIds;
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
	public virtual Release_12181DataSet.spBillInvoiceNewDataTable GetData(int? Flag, string SalesIds, string ShopIds)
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
		if (SalesIds == null)
		{
			Adapter.SelectCommand.Parameters[2].Value = DBNull.Value;
		}
		else
		{
			Adapter.SelectCommand.Parameters[2].Value = SalesIds;
		}
		if (ShopIds == null)
		{
			Adapter.SelectCommand.Parameters[3].Value = DBNull.Value;
		}
		else
		{
			Adapter.SelectCommand.Parameters[3].Value = ShopIds;
		}
		Release_12181DataSet.spBillInvoiceNewDataTable spBillInvoiceNewDataTable = new Release_12181DataSet.spBillInvoiceNewDataTable();
		Adapter.Fill(spBillInvoiceNewDataTable);
		return spBillInvoiceNewDataTable;
	}
}
