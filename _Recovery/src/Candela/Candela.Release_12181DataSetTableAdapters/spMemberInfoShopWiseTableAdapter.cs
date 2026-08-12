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

[DataObject(true)]
[DesignerCategory("code")]
[HelpKeyword("vs.data.TableAdapter")]
[ToolboxItem(true)]
[Designer("Microsoft.VSDesigner.DataSource.Design.TableAdapterDesigner, Microsoft.VSDesigner, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
public class spMemberInfoShopWiseTableAdapter : Component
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

	[DebuggerNonUserCode]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	public spMemberInfoShopWiseTableAdapter()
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
		dataTableMapping.DataSetTable = "spMemberInfoShopWise";
		dataTableMapping.ColumnMappings.Add("member_id", "member_id");
		dataTableMapping.ColumnMappings.Add("member_name", "member_name");
		dataTableMapping.ColumnMappings.Add("city", "city");
		dataTableMapping.ColumnMappings.Add("shop_name", "shop_name");
		dataTableMapping.ColumnMappings.Add("shop_code", "shop_code");
		dataTableMapping.ColumnMappings.Add("ShopMembershipCode", "ShopMembershipCode");
		dataTableMapping.ColumnMappings.Add("CompanyName", "CompanyName");
		dataTableMapping.ColumnMappings.Add("MemberNoString", "MemberNoString");
		dataTableMapping.ColumnMappings.Add("MemberBarCode", "MemberBarCode");
		dataTableMapping.ColumnMappings.Add("phone_Res", "phone_Res");
		dataTableMapping.ColumnMappings.Add("Start_Date", "Start_Date");
		dataTableMapping.ColumnMappings.Add("spouse_name", "spouse_name");
		dataTableMapping.ColumnMappings.Add("expiry_date", "expiry_date");
		dataTableMapping.ColumnMappings.Add("Member_Security_Code", "Member_Security_Code");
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
		_commandCollection[0].CommandText = "dbo.spMemberInfoShopWise";
		_commandCollection[0].CommandType = CommandType.StoredProcedure;
		_commandCollection[0].Parameters.Add(new SqlParameter("@RETURN_VALUE", SqlDbType.Int, 4, ParameterDirection.ReturnValue, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[0].Parameters.Add(new SqlParameter("@ShopIDs", SqlDbType.VarChar, 1000, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[0].Parameters.Add(new SqlParameter("@FromDate", SqlDbType.VarChar, 25, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[0].Parameters.Add(new SqlParameter("@ToDate", SqlDbType.VarChar, 25, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[0].Parameters.Add(new SqlParameter("@Sort", SqlDbType.Int, 4, ParameterDirection.Input, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
	}

	[DataObjectMethod(DataObjectMethodType.Fill, true)]
	[DebuggerNonUserCode]
	[HelpKeyword("vs.data.TableAdapter")]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	public virtual int Fill(Release_12181DataSet.spMemberInfoShopWiseDataTable dataTable, string ShopIDs, string FromDate, string ToDate, int? Sort)
	{
		Adapter.SelectCommand = CommandCollection[0];
		if (ShopIDs == null)
		{
			Adapter.SelectCommand.Parameters[1].Value = DBNull.Value;
		}
		else
		{
			Adapter.SelectCommand.Parameters[1].Value = ShopIDs;
		}
		if (FromDate == null)
		{
			Adapter.SelectCommand.Parameters[2].Value = DBNull.Value;
		}
		else
		{
			Adapter.SelectCommand.Parameters[2].Value = FromDate;
		}
		if (ToDate == null)
		{
			Adapter.SelectCommand.Parameters[3].Value = DBNull.Value;
		}
		else
		{
			Adapter.SelectCommand.Parameters[3].Value = ToDate;
		}
		if (Sort.HasValue)
		{
			Adapter.SelectCommand.Parameters[4].Value = Sort.Value;
		}
		else
		{
			Adapter.SelectCommand.Parameters[4].Value = DBNull.Value;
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
	public virtual Release_12181DataSet.spMemberInfoShopWiseDataTable GetData(string ShopIDs, string FromDate, string ToDate, int? Sort)
	{
		Adapter.SelectCommand = CommandCollection[0];
		if (ShopIDs == null)
		{
			Adapter.SelectCommand.Parameters[1].Value = DBNull.Value;
		}
		else
		{
			Adapter.SelectCommand.Parameters[1].Value = ShopIDs;
		}
		if (FromDate == null)
		{
			Adapter.SelectCommand.Parameters[2].Value = DBNull.Value;
		}
		else
		{
			Adapter.SelectCommand.Parameters[2].Value = FromDate;
		}
		if (ToDate == null)
		{
			Adapter.SelectCommand.Parameters[3].Value = DBNull.Value;
		}
		else
		{
			Adapter.SelectCommand.Parameters[3].Value = ToDate;
		}
		if (Sort.HasValue)
		{
			Adapter.SelectCommand.Parameters[4].Value = Sort.Value;
		}
		else
		{
			Adapter.SelectCommand.Parameters[4].Value = DBNull.Value;
		}
		Release_12181DataSet.spMemberInfoShopWiseDataTable spMemberInfoShopWiseDataTable = new Release_12181DataSet.spMemberInfoShopWiseDataTable();
		Adapter.Fill(spMemberInfoShopWiseDataTable);
		return spMemberInfoShopWiseDataTable;
	}
}
