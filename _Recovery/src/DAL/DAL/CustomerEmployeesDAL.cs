using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;

namespace DAL;
public class CustomerEmployeesDAL
{
	[DebuggerNonUserCode]
	public CustomerEmployeesDAL()
	{
	}

	public bool Save(CustomerEmployees objModel)
	{
		try
		{
			string empty = string.Empty;
			empty = "Insert into tblCustomerEmployee (  [RegNo] ,  [EmployeeName] ,  [DepartmentName] ,  [DepartmentId] ,  [CustomerId] ,  [CustomerName] ,  [CustomerCode],  [CustomerShopId])  Values ('" + objModel.RegisterationNo.Replace("'", "''").ToString() + "','" + objModel.EmployeeName.Replace("'", "''").ToString() + "','" + objModel.Department.ShopDepartmentName.Replace("'", "''").ToString() + "','" + Conversions.ToString(objModel.Department.ShopDepartmentID) + "','" + Conversions.ToString(objModel.CustomerInfo.MemberID) + "','" + objModel.CustomerInfo.MemberName.Replace("'", "''").ToString() + "','" + objModel.CustomerInfo.CustomerRefName.Replace("'", "''").ToString() + "' ,'" + Conversions.ToString(objModel.CustomerInfo.Shop.ShopID) + "' )";
			SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, empty, null);
			return true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public bool UpdateById(CustomerEmployees objModel)
	{
		try
		{
			string empty = string.Empty;
			empty = "update table tblCustomerEmployee SET  [RegNo]='" + objModel.RegisterationNo + "' ,  [EmployeeName]='" + objModel.EmployeeName.Replace("'", "''").ToString() + "' ,  [DepartmentName]='" + objModel.Department.ShopDepartmentName.Replace("'", "''").ToString() + "' ,  [DepartmentId]='" + Conversions.ToString(objModel.Department.ShopDepartmentID) + "' ,  [CustomerId]='" + Conversions.ToString(objModel.CustomerInfo.MemberID) + "' ,  [CustomerName]='" + objModel.CustomerInfo.MemberName.Replace("'", "''").ToString() + "' ,  [CustomerCode]='" + objModel.CustomerInfo.CustomerRefName.Replace("'", "''").ToString() + "',  [CustomerShopId]='" + Conversions.ToString(objModel.CustomerInfo.Shop.ShopID) + "'  where [EmployeeId]=" + Conversions.ToString(objModel.EmployeeId);
			SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, empty, null);
			return true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public CustomerEmployees GetByRegNo(string RegNo)
	{
		checked
		{
			try
			{
				CustomerEmployees customerEmployees = new CustomerEmployees();
				Customer customer = new Customer();
				string empty = string.Empty;
				empty = "SELECT top(1) [EmployeeId] ,[RegNo] ,[EmployeeName] ,[DepartmentName] ,[DepartmentId] ,[CustomerId] ,[CustomerName] ,[CustomerCode],[CustomerShopId] FROM TBLCUSTOMEREMPLOYEE   where [RegNo]='" + RegNo + "' order by 1 desc ";
				SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, empty, null);
				while (sqlDataReader.Read())
				{
					DefShopDepartments defShopDepartments = new DefShopDepartments();
					customerEmployees.EmployeeId = (int)Math.Round(Conversion.Val(sqlDataReader["EmployeeId"].ToString()));
					customerEmployees.RegisterationNo = sqlDataReader["RegNo"].ToString();
					customerEmployees.EmployeeName = sqlDataReader["EmployeeName"].ToString();
					customer.MemberID = (int)Math.Round(Conversion.Val(sqlDataReader["CustomerId"].ToString()));
					customer.MemberName = sqlDataReader["CustomerName"].ToString();
					customer.CustomerRefName = sqlDataReader["CustomerCode"].ToString();
					customer.Shop.ShopID = Conversions.ToInteger(sqlDataReader["CustomerShopId"].ToString());
					defShopDepartments.ShopDepartmentID = (int)Math.Round(Conversion.Val(sqlDataReader["DepartmentId"].ToString()));
					defShopDepartments.ShopDepartmentName = sqlDataReader["DepartmentName"].ToString();
					customerEmployees.CustomerInfo = customer;
					customerEmployees.Department = defShopDepartments;
				}
				return customerEmployees;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
		}
	}
}
