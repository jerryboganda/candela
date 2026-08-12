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
[DataObject(true)]
[ToolboxItem(true)]
[HelpKeyword("vs.data.TableAdapter")]
[Designer("Microsoft.VSDesigner.DataSource.Design.TableAdapterDesigner, Microsoft.VSDesigner, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
public class spDefShopsTableAdapter : Component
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
	public spDefShopsTableAdapter()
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
		dataTableMapping.DataSetTable = "spDefShops";
		dataTableMapping.ColumnMappings.Add("shop_id", "shop_id");
		dataTableMapping.ColumnMappings.Add("shop_name", "shop_name");
		dataTableMapping.ColumnMappings.Add("shop_code", "shop_code");
		dataTableMapping.ColumnMappings.Add("shop_priority", "shop_priority");
		dataTableMapping.ColumnMappings.Add("ownership", "ownership");
		dataTableMapping.ColumnMappings.Add("shop_group_id", "shop_group_id");
		dataTableMapping.ColumnMappings.Add("shop_type", "shop_type");
		dataTableMapping.ColumnMappings.Add("opening_date", "opening_date");
		dataTableMapping.ColumnMappings.Add("closing_date", "closing_date");
		dataTableMapping.ColumnMappings.Add("city_id", "city_id");
		dataTableMapping.ColumnMappings.Add("membership_from", "membership_from");
		dataTableMapping.ColumnMappings.Add("membership_to", "membership_to");
		dataTableMapping.ColumnMappings.Add("sort_order", "sort_order");
		dataTableMapping.ColumnMappings.Add("shop_email", "shop_email");
		dataTableMapping.ColumnMappings.Add("address", "address");
		dataTableMapping.ColumnMappings.Add("phone1", "phone1");
		dataTableMapping.ColumnMappings.Add("phone2", "phone2");
		dataTableMapping.ColumnMappings.Add("comments", "comments");
		dataTableMapping.ColumnMappings.Add("last_membership_no", "last_membership_no");
		dataTableMapping.ColumnMappings.Add("member_fee_exemption", "member_fee_exemption");
		dataTableMapping.ColumnMappings.Add("fee_exempt_sdate", "fee_exempt_sdate");
		dataTableMapping.ColumnMappings.Add("fee_exempt_edate", "fee_exempt_edate");
		dataTableMapping.ColumnMappings.Add("last_Invoice", "last_Invoice");
		dataTableMapping.ColumnMappings.Add("STN_no", "STN_no");
		dataTableMapping.ColumnMappings.Add("NTN_no", "NTN_no");
		dataTableMapping.ColumnMappings.Add("Print_STN", "Print_STN");
		dataTableMapping.ColumnMappings.Add("print_NTN", "print_NTN");
		dataTableMapping.ColumnMappings.Add("STPercentage", "STPercentage");
		dataTableMapping.ColumnMappings.Add("STApplicable", "STApplicable");
		dataTableMapping.ColumnMappings.Add("IsReplecatedShop", "IsReplecatedShop");
		dataTableMapping.ColumnMappings.Add("new_item_in_str_dispatch", "new_item_in_str_dispatch");
		dataTableMapping.ColumnMappings.Add("physical_audit_implement", "physical_audit_implement");
		dataTableMapping.ColumnMappings.Add("isWholeSales", "isWholeSales");
		dataTableMapping.ColumnMappings.Add("IsMembershipSecurity", "IsMembershipSecurity");
		dataTableMapping.ColumnMappings.Add("isInvoiceHolding", "isInvoiceHolding");
		dataTableMapping.ColumnMappings.Add("ITPercentage", "ITPercentage");
		dataTableMapping.ColumnMappings.Add("ShopMembershipCode", "ShopMembershipCode");
		dataTableMapping.ColumnMappings.Add("gl_acc_sale", "gl_acc_sale");
		dataTableMapping.ColumnMappings.Add("gl_acc_expense", "gl_acc_expense");
		dataTableMapping.ColumnMappings.Add("gl_acc_phy_audit_expense", "gl_acc_phy_audit_expense");
		dataTableMapping.ColumnMappings.Add("gl_acc_cash_in_hand", "gl_acc_cash_in_hand");
		dataTableMapping.ColumnMappings.Add("gl_acc_COGS", "gl_acc_COGS");
		dataTableMapping.ColumnMappings.Add("gl_acc_cr_card_rec", "gl_acc_cr_card_rec");
		dataTableMapping.ColumnMappings.Add("gl_shop_code", "gl_shop_code");
		dataTableMapping.ColumnMappings.Add("IsDisableDataSync", "IsDisableDataSync");
		dataTableMapping.ColumnMappings.Add("IndustryCode", "IndustryCode");
		dataTableMapping.ColumnMappings.Add("EnteredDate", "EnteredDate");
		dataTableMapping.ColumnMappings.Add("EnteredBy", "EnteredBy");
		dataTableMapping.ColumnMappings.Add("EditedDate", "EditedDate");
		dataTableMapping.ColumnMappings.Add("EditedBy", "EditedBy");
		dataTableMapping.ColumnMappings.Add("Setting_Type", "Setting_Type");
		dataTableMapping.ColumnMappings.Add("RFIDShop", "RFIDShop");
		dataTableMapping.ColumnMappings.Add("TaxInfo", "TaxInfo");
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
		_commandCollection[0].CommandText = "dbo.spDefShops";
		_commandCollection[0].CommandType = CommandType.StoredProcedure;
		_commandCollection[0].Parameters.Add(new SqlParameter("@RETURN_VALUE", SqlDbType.Int, 4, ParameterDirection.ReturnValue, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
	}

	[DebuggerNonUserCode]
	[DataObjectMethod(DataObjectMethodType.Fill, true)]
	[HelpKeyword("vs.data.TableAdapter")]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	public virtual int Fill(Release_12181DataSet.spDefShopsDataTable dataTable)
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
	[DataObjectMethod(DataObjectMethodType.Select, true)]
	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	public virtual Release_12181DataSet.spDefShopsDataTable GetData()
	{
		Adapter.SelectCommand = CommandCollection[0];
		Release_12181DataSet.spDefShopsDataTable spDefShopsDataTable = new Release_12181DataSet.spDefShopsDataTable();
		Adapter.Fill(spDefShopsDataTable);
		return spDefShopsDataTable;
	}
}
