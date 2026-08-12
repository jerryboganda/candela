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
[HelpKeyword("vs.data.TableAdapter")]
[Designer("Microsoft.VSDesigner.DataSource.Design.TableAdapterDesigner, Microsoft.VSDesigner, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
[DataObject(true)]
public class spSalesInvoiceNewTableAdapter : Component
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
	public spSalesInvoiceNewTableAdapter()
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
		dataTableMapping.DataSetTable = "spSalesInvoiceNew";
		dataTableMapping.ColumnMappings.Add("TaxInfo", "TaxInfo");
		dataTableMapping.ColumnMappings.Add("TaxAmount", "TaxAmount");
		dataTableMapping.ColumnMappings.Add("TaxCodee", "TaxCodee");
		dataTableMapping.ColumnMappings.Add("Mode", "Mode");
		dataTableMapping.ColumnMappings.Add("sale_id", "sale_id");
		dataTableMapping.ColumnMappings.Add("shop_id", "shop_id");
		dataTableMapping.ColumnMappings.Add("vat_type", "vat_type");
		dataTableMapping.ColumnMappings.Add("Taged_Price", "Taged_Price");
		dataTableMapping.ColumnMappings.Add("pro_weight", "pro_weight");
		dataTableMapping.ColumnMappings.Add("Unit_Measure", "Unit_Measure");
		dataTableMapping.ColumnMappings.Add("GT_amount", "GT_amount");
		dataTableMapping.ColumnMappings.Add("Mark_Discount", "Mark_Discount");
		dataTableMapping.ColumnMappings.Add("NT_amount", "NT_amount");
		dataTableMapping.ColumnMappings.Add("adjustment_amount", "adjustment_amount");
		dataTableMapping.ColumnMappings.Add("sale_date", "sale_date");
		dataTableMapping.ColumnMappings.Add("item_name", "item_name");
		dataTableMapping.ColumnMappings.Add("Product_code", "Product_code");
		dataTableMapping.ColumnMappings.Add("Duplicate_Invoice", "Duplicate_Invoice");
		dataTableMapping.ColumnMappings.Add("Unit_price", "Unit_price");
		dataTableMapping.ColumnMappings.Add("qty", "qty");
		dataTableMapping.ColumnMappings.Add("product_discount_amount", "product_discount_amount");
		dataTableMapping.ColumnMappings.Add("mem_discount_amount", "mem_discount_amount");
		dataTableMapping.ColumnMappings.Add("pos_code", "pos_code");
		dataTableMapping.ColumnMappings.Add("POSID", "POSID");
		dataTableMapping.ColumnMappings.Add("Address", "Address");
		dataTableMapping.ColumnMappings.Add("shop_code", "shop_code");
		dataTableMapping.ColumnMappings.Add("phone1", "phone1");
		dataTableMapping.ColumnMappings.Add("member_no", "member_no");
		dataTableMapping.ColumnMappings.Add("member_name", "member_name");
		dataTableMapping.ColumnMappings.Add("GST_Reg_no", "GST_Reg_no");
		dataTableMapping.ColumnMappings.Add("external_reference", "external_reference");
		dataTableMapping.ColumnMappings.Add("Cust_Address", "Cust_Address");
		dataTableMapping.ColumnMappings.Add("Phone_off", "Phone_off");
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
		dataTableMapping.ColumnMappings.Add("SalePersonCode", "SalePersonCode");
		dataTableMapping.ColumnMappings.Add("SalePersonCode1", "SalePersonCode1");
		dataTableMapping.ColumnMappings.Add("cust_cash", "cust_cash");
		dataTableMapping.ColumnMappings.Add("cust_bal", "cust_bal");
		dataTableMapping.ColumnMappings.Add("Gift_Card_Amt", "Gift_Card_Amt");
		dataTableMapping.ColumnMappings.Add("Comments", "Comments");
		dataTableMapping.ColumnMappings.Add("Cust_name", "Cust_name");
		dataTableMapping.ColumnMappings.Add("Technicaldetails", "Technicaldetails");
		dataTableMapping.ColumnMappings.Add("Designer", "Designer");
		dataTableMapping.ColumnMappings.Add("Print_Invoice_Header", "Print_Invoice_Header");
		dataTableMapping.ColumnMappings.Add("Print_Product_Code", "Print_Product_Code");
		dataTableMapping.ColumnMappings.Add("Round_Factor", "Round_Factor");
		dataTableMapping.ColumnMappings.Add("Enable_Decimal", "Enable_Decimal");
		dataTableMapping.ColumnMappings.Add("ShowInvoiceLogo", "ShowInvoiceLogo");
		dataTableMapping.ColumnMappings.Add("TaxFormation", "TaxFormation");
		dataTableMapping.ColumnMappings.Add("FBRPOSServiceFeeItem", "FBRPOSServiceFeeItem");
		dataTableMapping.ColumnMappings.Add("pro_vat", "pro_vat");
		dataTableMapping.ColumnMappings.Add("Amount_rounding", "Amount_rounding");
		dataTableMapping.ColumnMappings.Add("Batch_No", "Batch_No");
		dataTableMapping.ColumnMappings.Add("additional_tax", "additional_tax");
		dataTableMapping.ColumnMappings.Add("additional_tax_percent", "additional_tax_percent");
		dataTableMapping.ColumnMappings.Add("TotalForVatOnly", "TotalForVatOnly");
		dataTableMapping.ColumnMappings.Add("EmployeeRegNo", "EmployeeRegNo");
		dataTableMapping.ColumnMappings.Add("EmployeeName", "EmployeeName");
		dataTableMapping.ColumnMappings.Add("DepartmentName", "DepartmentName");
		dataTableMapping.ColumnMappings.Add("CustomerReceipt", "CustomerReceipt");
		dataTableMapping.ColumnMappings.Add("CustomerPrevBalance", "CustomerPrevBalance");
		dataTableMapping.ColumnMappings.Add("tablename", "tablename");
		dataTableMapping.ColumnMappings.Add("GroupName", "GroupName");
		dataTableMapping.ColumnMappings.Add("phone_mobile", "phone_mobile");
		dataTableMapping.ColumnMappings.Add("SizeCode", "SizeCode");
		dataTableMapping.ColumnMappings.Add("Sub_Category", "Sub_Category");
		dataTableMapping.ColumnMappings.Add("vatfactor", "vatfactor");
		dataTableMapping.ColumnMappings.Add("TaxCode", "TaxCode");
		dataTableMapping.ColumnMappings.Add("Pic_Name", "Pic_Name");
		dataTableMapping.ColumnMappings.Add("colorName", "colorName");
		dataTableMapping.ColumnMappings.Add("sizeName", "sizeName");
		dataTableMapping.ColumnMappings.Add("email", "email");
		dataTableMapping.ColumnMappings.Add("block_address", "block_address");
		dataTableMapping.ColumnMappings.Add("nic_no", "nic_no");
		dataTableMapping.ColumnMappings.Add("spouse_name", "spouse_name");
		dataTableMapping.ColumnMappings.Add("Cust_Comments", "Cust_Comments");
		dataTableMapping.ColumnMappings.Add("ActualPrice", "ActualPrice");
		dataTableMapping.ColumnMappings.Add("other_code", "other_code");
		dataTableMapping.ColumnMappings.Add("terminal_id", "terminal_id");
		dataTableMapping.ColumnMappings.Add("CCAmount", "CCAmount");
		dataTableMapping.ColumnMappings.Add("Approval_code", "Approval_code");
		dataTableMapping.ColumnMappings.Add("card_no", "card_no");
		dataTableMapping.ColumnMappings.Add("Credit_Card_Type", "Credit_Card_Type");
		dataTableMapping.ColumnMappings.Add("user_name", "user_name");
		dataTableMapping.ColumnMappings.Add("shop_code1", "shop_code1");
		dataTableMapping.ColumnMappings.Add("Con_Unit", "Con_Unit");
		dataTableMapping.ColumnMappings.Add("Gift_Card_Amt1", "Gift_Card_Amt1");
		dataTableMapping.ColumnMappings.Add("Credit_Customer", "Credit_Customer");
		dataTableMapping.ColumnMappings.Add("Cash_amt", "Cash_amt");
		dataTableMapping.ColumnMappings.Add("Card_amt", "Card_amt");
		dataTableMapping.ColumnMappings.Add("alternate_card_no", "alternate_card_no");
		dataTableMapping.ColumnMappings.Add("Cust_InvoiceNo", "Cust_InvoiceNo");
		dataTableMapping.ColumnMappings.Add("LifeTypeName", "LifeTypeName");
		dataTableMapping.ColumnMappings.Add("LifeType", "LifeType");
		dataTableMapping.ColumnMappings.Add("SerialNo", "SerialNo");
		dataTableMapping.ColumnMappings.Add("ProductVar5Name", "ProductVar5Name");
		dataTableMapping.ColumnMappings.Add("ProductVar5Code", "ProductVar5Code");
		dataTableMapping.ColumnMappings.Add("is_return_item", "is_return_item");
		dataTableMapping.ColumnMappings.Add("IsVoided", "IsVoided");
		dataTableMapping.ColumnMappings.Add("Additional_Comments", "Additional_Comments");
		dataTableMapping.ColumnMappings.Add("FBRInvoiceNo", "FBRInvoiceNo");
		dataTableMapping.ColumnMappings.Add("UnitCustomerDiscount", "UnitCustomerDiscount");
		dataTableMapping.ColumnMappings.Add("expiryDate", "expiryDate");
		dataTableMapping.ColumnMappings.Add("ESD_INV_Code", "ESD_INV_Code");
		dataTableMapping.ColumnMappings.Add("ESD_INV_No", "ESD_INV_No");
		dataTableMapping.ColumnMappings.Add("ESD_TPIN", "ESD_TPIN");
		dataTableMapping.ColumnMappings.Add("ESD_FiscalCode", "ESD_FiscalCode");
		dataTableMapping.ColumnMappings.Add("ESD_TerminalID", "ESD_TerminalID");
		dataTableMapping.ColumnMappings.Add("ESD_QRCode", "ESD_QRCode");
		dataTableMapping.ColumnMappings.Add("returnCode", "returnCode");
		dataTableMapping.ColumnMappings.Add("returnNo", "returnNo");
		dataTableMapping.ColumnMappings.Add("ItemWiseSalepersonCode", "ItemWiseSalepersonCode");
		dataTableMapping.ColumnMappings.Add("TaxName", "TaxName");
		dataTableMapping.ColumnMappings.Add("NTNNumber", "NTNNumber");
		dataTableMapping.ColumnMappings.Add("LPONumber", "LPONumber");
		dataTableMapping.ColumnMappings.Add("RegisterName", "RegisterName");
		dataTableMapping.ColumnMappings.Add("TaxAccountName", "TaxAccountName");
		dataTableMapping.ColumnMappings.Add("IsRelatedItem", "IsRelatedItem");
		dataTableMapping.ColumnMappings.Add("KOT_Number", "KOT_Number");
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
		_commandCollection[0].CommandText = "dbo.spSalesInvoiceNew";
		_commandCollection[0].CommandType = CommandType.StoredProcedure;
		_commandCollection[0].Parameters.Add(new SqlParameter("@RETURN_VALUE", SqlDbType.Int, 4, ParameterDirection.ReturnValue, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[0].Parameters.Add(new SqlParameter("@Flag", SqlDbType.Int, 4, ParameterDirection.Input, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[0].Parameters.Add(new SqlParameter("@SalesIds", SqlDbType.VarChar, 1000, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[0].Parameters.Add(new SqlParameter("@ShopIds", SqlDbType.VarChar, 1000, ParameterDirection.Input, 0, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
		_commandCollection[0].Parameters.Add(new SqlParameter("@Mode", SqlDbType.Int, 4, ParameterDirection.Input, 10, 0, null, DataRowVersion.Current, sourceColumnNullMapping: false, null, "", "", ""));
	}

	[GeneratedCode("System.Data.Design.TypedDataSetGenerator", "16.0.0.0")]
	[HelpKeyword("vs.data.TableAdapter")]
	[DebuggerNonUserCode]
	[DataObjectMethod(DataObjectMethodType.Fill, true)]
	public virtual int Fill(Release_12181DataSet.spSalesInvoiceNewDataTable dataTable, int? Flag, string SalesIds, string ShopIds, int? Mode)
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
		if (Mode.HasValue)
		{
			Adapter.SelectCommand.Parameters[4].Value = Mode.Value;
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
	[DataObjectMethod(DataObjectMethodType.Select, true)]
	[HelpKeyword("vs.data.TableAdapter")]
	[DebuggerNonUserCode]
	public virtual Release_12181DataSet.spSalesInvoiceNewDataTable GetData(int? Flag, string SalesIds, string ShopIds, int? Mode)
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
		if (Mode.HasValue)
		{
			Adapter.SelectCommand.Parameters[4].Value = Mode.Value;
		}
		else
		{
			Adapter.SelectCommand.Parameters[4].Value = DBNull.Value;
		}
		Release_12181DataSet.spSalesInvoiceNewDataTable spSalesInvoiceNewDataTable = new Release_12181DataSet.spSalesInvoiceNewDataTable();
		Adapter.Fill(spSalesInvoiceNewDataTable);
		return spSalesInvoiceNewDataTable;
	}
}
