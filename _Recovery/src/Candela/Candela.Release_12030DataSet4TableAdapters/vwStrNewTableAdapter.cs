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

namespace Candela.Release_12030DataSet4TableAdapters;

[HelpKeyword("vs.data.TableAdapter")]
[DataObject(true)]
[Designer("Microsoft.VSDesigner.DataSource.Design.TableAdapterDesigner, Microsoft.VSDesigner, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
[ToolboxItem(true)]
[DesignerCategory("code")]
public class vwStrNewTableAdapter : Component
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

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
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
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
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
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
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
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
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

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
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

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	[DebuggerNonUserCode]
	public vwStrNewTableAdapter()
	{
		__ENCAddToList(this);
		ClearBeforeFill = true;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private void InitAdapter()
	{
		_adapter = new SqlDataAdapter();
		DataTableMapping dataTableMapping = new DataTableMapping();
		dataTableMapping.SourceTable = "Table";
		dataTableMapping.DataSetTable = "vwStrNew";
		dataTableMapping.ColumnMappings.Add("str_master_id", "str_master_id");
		dataTableMapping.ColumnMappings.Add("str_item_id", "str_item_id");
		dataTableMapping.ColumnMappings.Add("str_number", "str_number");
		dataTableMapping.ColumnMappings.Add("str_status", "str_status");
		dataTableMapping.ColumnMappings.Add("IssuedBy", "IssuedBy");
		dataTableMapping.ColumnMappings.Add("DispatchedBy", "DispatchedBy");
		dataTableMapping.ColumnMappings.Add("ReceivedBy", "ReceivedBy");
		dataTableMapping.ColumnMappings.Add("issue_date", "issue_date");
		dataTableMapping.ColumnMappings.Add("str_mode", "str_mode");
		dataTableMapping.ColumnMappings.Add("dispatch_date", "dispatch_date");
		dataTableMapping.ColumnMappings.Add("DispatchShop", "DispatchShop");
		dataTableMapping.ColumnMappings.Add("DispShopAddress", "DispShopAddress");
		dataTableMapping.ColumnMappings.Add("STN_no", "STN_no");
		dataTableMapping.ColumnMappings.Add("Disp_phone1", "Disp_phone1");
		dataTableMapping.ColumnMappings.Add("Disp_phone2", "Disp_phone2");
		dataTableMapping.ColumnMappings.Add("DispShopCode", "DispShopCode");
		dataTableMapping.ColumnMappings.Add("dispatch_status", "dispatch_status");
		dataTableMapping.ColumnMappings.Add("receive_date", "receive_date");
		dataTableMapping.ColumnMappings.Add("Pur_Con_factor", "Pur_Con_factor");
		dataTableMapping.ColumnMappings.Add("ReceiveShop", "ReceiveShop");
		dataTableMapping.ColumnMappings.Add("RecvShopCode", "RecvShopCode");
		dataTableMapping.ColumnMappings.Add("RecvShopPharmacist", "RecvShopPharmacist");
		dataTableMapping.ColumnMappings.Add("RecvShopAddress", "RecvShopAddress");
		dataTableMapping.ColumnMappings.Add("ProductGender", "ProductGender");
		dataTableMapping.ColumnMappings.Add("company_name", "company_name");
		dataTableMapping.ColumnMappings.Add("company_address", "company_address");
		dataTableMapping.ColumnMappings.Add("receive_status", "receive_status");
		dataTableMapping.ColumnMappings.Add("delivery_media", "delivery_media");
		dataTableMapping.ColumnMappings.Add("Dispatch_Delivery_Media", "Dispatch_Delivery_Media");
		dataTableMapping.ColumnMappings.Add("Ref_No", "Ref_No");
		dataTableMapping.ColumnMappings.Add("comments", "comments");
		dataTableMapping.ColumnMappings.Add("carton_no", "carton_no");
		dataTableMapping.ColumnMappings.Add("Product_number", "Product_number");
		dataTableMapping.ColumnMappings.Add("CombName", "CombName");
		dataTableMapping.ColumnMappings.Add("SizeCode", "SizeCode");
		dataTableMapping.ColumnMappings.Add("CombCode", "CombCode");
		dataTableMapping.ColumnMappings.Add("str_quantity", "str_quantity");
		dataTableMapping.ColumnMappings.Add("dispatch_quantity", "dispatch_quantity");
		dataTableMapping.ColumnMappings.Add("receive_quantity", "receive_quantity");
		dataTableMapping.ColumnMappings.Add("product_price", "product_price");
		dataTableMapping.ColumnMappings.Add("sort_order", "sort_order");
		dataTableMapping.ColumnMappings.Add("Expr1", "Expr1");
		dataTableMapping.ColumnMappings.Add("Expr2", "Expr2");
		dataTableMapping.ColumnMappings.Add("Expr3", "Expr3");
		dataTableMapping.ColumnMappings.Add("SKUCode", "SKUCode");
		_adapter.TableMappings.Add(dataTableMapping);
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	[DebuggerNonUserCode]
	private void InitConnection()
	{
		_connection = new SqlConnection();
		_connection.ConnectionString = MySettings.Default.Release_12030ConnectionString;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	private void InitCommandCollection()
	{
		_commandCollection = new SqlCommand[1];
		_commandCollection[0] = new SqlCommand();
		_commandCollection[0].Connection = Connection;
		_commandCollection[0].CommandText = "SELECT str_master_id, str_item_id, str_number, str_status, IssuedBy, DispatchedBy, ReceivedBy, issue_date, str_mode, dispatch_date, DispatchShop, DispShopAddress, STN_no, Disp_phone1, Disp_phone2, DispShopCode, dispatch_status, receive_date, Pur_Con_factor, ReceiveShop, RecvShopCode, RecvShopPharmacist, RecvShopAddress, ProductGender, company_name, company_address, receive_status, delivery_media, Dispatch_Delivery_Media, Ref_No, comments, carton_no, Product_number, CombName, SizeCode, CombCode, str_quantity, dispatch_quantity, receive_quantity, product_price, sort_order, Expr1, Expr2, Expr3, SKUCode FROM dbo.vwStrNew";
		_commandCollection[0].CommandType = CommandType.Text;
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	[DataObjectMethod(DataObjectMethodType.Fill, true)]
	[DebuggerNonUserCode]
	[HelpKeyword("vs.data.TableAdapter")]
	public virtual int Fill(Release_12030DataSet4.vwStrNewDataTable dataTable)
	{
		Adapter.SelectCommand = CommandCollection[0];
		if (ClearBeforeFill)
		{
			dataTable.Clear();
		}
		return Adapter.Fill(dataTable);
	}

	[DebuggerNonUserCode]
	[HelpKeyword("vs.data.TableAdapter")]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "4.0.0.0")]
	[DataObjectMethod(DataObjectMethodType.Select, true)]
	public virtual Release_12030DataSet4.vwStrNewDataTable GetData()
	{
		Adapter.SelectCommand = CommandCollection[0];
		Release_12030DataSet4.vwStrNewDataTable vwStrNewDataTable = new Release_12030DataSet4.vwStrNewDataTable();
		Adapter.Fill(vwStrNewDataTable);
		return vwStrNewDataTable;
	}
}
