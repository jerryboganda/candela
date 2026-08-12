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
[Designer("Microsoft.VSDesigner.DataSource.Design.TableAdapterDesigner, Microsoft.VSDesigner, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
[DataObject(true)]
[ToolboxItem(true)]
public class spSelectFixedPOMatrixTableAdapter : Component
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

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	[DebuggerNonUserCode]
	public spSelectFixedPOMatrixTableAdapter()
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
		dataTableMapping.DataSetTable = "spSelectFixedPOMatrix";
		dataTableMapping.ColumnMappings.Add("Po_Number", "Po_Number");
		dataTableMapping.ColumnMappings.Add("PO_date", "PO_date");
		dataTableMapping.ColumnMappings.Add("Delivery_date", "Delivery_date");
		dataTableMapping.ColumnMappings.Add("Destination_address", "Destination_address");
		dataTableMapping.ColumnMappings.Add("Supplier_Name", "Supplier_Name");
		dataTableMapping.ColumnMappings.Add("Supplier_Code", "Supplier_Code");
		dataTableMapping.ColumnMappings.Add("Supplier_NTN", "Supplier_NTN");
		dataTableMapping.ColumnMappings.Add("Supplier_address", "Supplier_address");
		dataTableMapping.ColumnMappings.Add("Contact_Person", "Contact_Person");
		dataTableMapping.ColumnMappings.Add("Contact_No", "Contact_No");
		dataTableMapping.ColumnMappings.Add("Design", "Design");
		dataTableMapping.ColumnMappings.Add("Article_Code", "Article_Code");
		dataTableMapping.ColumnMappings.Add("Article_FP", "Article_FP");
		dataTableMapping.ColumnMappings.Add("Article_BP", "Article_BP");
		dataTableMapping.ColumnMappings.Add("Color_Name", "Color_Name");
		dataTableMapping.ColumnMappings.Add("s1_Name", "s1_Name");
		dataTableMapping.ColumnMappings.Add("S1", "S1");
		dataTableMapping.ColumnMappings.Add("S2_Name", "S2_Name");
		dataTableMapping.ColumnMappings.Add("S2", "S2");
		dataTableMapping.ColumnMappings.Add("S3_Name", "S3_Name");
		dataTableMapping.ColumnMappings.Add("S3", "S3");
		dataTableMapping.ColumnMappings.Add("S4_Name", "S4_Name");
		dataTableMapping.ColumnMappings.Add("S4", "S4");
		dataTableMapping.ColumnMappings.Add("S5_Name", "S5_Name");
		dataTableMapping.ColumnMappings.Add("S5", "S5");
		dataTableMapping.ColumnMappings.Add("S6_Name", "S6_Name");
		dataTableMapping.ColumnMappings.Add("S6", "S6");
		dataTableMapping.ColumnMappings.Add("S7_Name", "S7_Name");
		dataTableMapping.ColumnMappings.Add("S7", "S7");
		dataTableMapping.ColumnMappings.Add("S8_Name", "S8_Name");
		dataTableMapping.ColumnMappings.Add("S8", "S8");
		dataTableMapping.ColumnMappings.Add("S9_Name", "S9_Name");
		dataTableMapping.ColumnMappings.Add("S9", "S9");
		dataTableMapping.ColumnMappings.Add("S10_Name", "S10_Name");
		dataTableMapping.ColumnMappings.Add("S10", "S10");
		dataTableMapping.ColumnMappings.Add("S11_Name", "S11_Name");
		dataTableMapping.ColumnMappings.Add("S11", "S11");
		dataTableMapping.ColumnMappings.Add("S12_Name", "S12_Name");
		dataTableMapping.ColumnMappings.Add("S12", "S12");
		dataTableMapping.ColumnMappings.Add("S13_Name", "S13_Name");
		dataTableMapping.ColumnMappings.Add("S13", "S13");
		dataTableMapping.ColumnMappings.Add("S14_Name", "S14_Name");
		dataTableMapping.ColumnMappings.Add("S14", "S14");
		dataTableMapping.ColumnMappings.Add("S15_Name", "S15_Name");
		dataTableMapping.ColumnMappings.Add("S15", "S15");
		dataTableMapping.ColumnMappings.Add("QtyTotal", "QtyTotal");
		dataTableMapping.ColumnMappings.Add("Payment_Terms", "Payment_Terms");
		dataTableMapping.ColumnMappings.Add("Supplier_Article", "Supplier_Article");
		dataTableMapping.ColumnMappings.Add("Product_Retail_Price", "Product_Retail_Price");
		dataTableMapping.ColumnMappings.Add("IsShowPrice", "IsShowPrice");
		dataTableMapping.ColumnMappings.Add("po_ref_no", "po_ref_no");
		dataTableMapping.ColumnMappings.Add("Pos_Code", "Pos_Code");
		dataTableMapping.ColumnMappings.Add("product_pic", "product_pic");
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
		_commandCollection[0].CommandText = "dbo.spSelectFixedPOMatrix";
		_commandCollection[0].CommandType = CommandType.StoredProcedure;
		_commandCollection[0].Parameters.Add(new SqlParameter("@RETURN_VALUE", SqlDbType.Int, 4, ParameterDirection.ReturnValue, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[0].Parameters.Add(new SqlParameter("@POS_Code", SqlDbType.NVarChar, int.MaxValue, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	[DataObjectMethod(DataObjectMethodType.Fill, true)]
	[HelpKeyword("vs.data.TableAdapter")]
	[DebuggerNonUserCode]
	public virtual int Fill(Release_12181DataSet.spSelectFixedPOMatrixDataTable dataTable, string POS_Code)
	{
		Adapter.SelectCommand = CommandCollection[0];
		if (POS_Code == null)
		{
			Adapter.SelectCommand.Parameters[1].Value = DBNull.Value;
		}
		else
		{
			Adapter.SelectCommand.Parameters[1].Value = POS_Code;
		}
		if (ClearBeforeFill)
		{
			dataTable.Clear();
		}
		return Adapter.Fill(dataTable);
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	[HelpKeyword("vs.data.TableAdapter")]
	[DataObjectMethod(DataObjectMethodType.Select, true)]
	[DebuggerNonUserCode]
	public virtual Release_12181DataSet.spSelectFixedPOMatrixDataTable GetData(string POS_Code)
	{
		Adapter.SelectCommand = CommandCollection[0];
		if (POS_Code == null)
		{
			Adapter.SelectCommand.Parameters[1].Value = DBNull.Value;
		}
		else
		{
			Adapter.SelectCommand.Parameters[1].Value = POS_Code;
		}
		Release_12181DataSet.spSelectFixedPOMatrixDataTable spSelectFixedPOMatrixDataTable = new Release_12181DataSet.spSelectFixedPOMatrixDataTable();
		Adapter.Fill(spSelectFixedPOMatrixDataTable);
		return spSelectFixedPOMatrixDataTable;
	}
}
