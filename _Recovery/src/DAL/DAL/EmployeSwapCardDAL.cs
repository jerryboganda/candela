using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing.Imaging;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Neodynamic.SDK.Barcode;
using Utility;

namespace DAL;
public class EmployeSwapCardDAL
{
	[DebuggerNonUserCode]
	public EmployeSwapCardDAL()
	{
	}

	public DataTable GetAll(string where = "")
	{
		DataTable dataTable = new DataTable();
		DataTable dataTable2 = new DataTable();
		DataColumn column = new DataColumn("Code", Type.GetType("System.String"));
		DataColumn column2 = new DataColumn("User Name", Type.GetType("System.String"));
		DataColumn column3 = new DataColumn("Select", Type.GetType("System.Boolean"));
		dataTable2.Columns.Add(column);
		dataTable2.Columns.Add(column2);
		dataTable2.Columns.Add(column3);
		try
		{
			string text = "select user_name,CONVERT(varchar(100), user_log_id)+'^'+CONVERT(varchar(500), User_log_Password) as [code] , 'False' as checked from tblSecurityUser where (end_date is null or (convert(datetime,convert(varchar,left(end_date,11),102),102))> =(convert(datetime,convert(varchar,left(getdate(),11),102),102))  ) ";
			text = text + " " + where;
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(text, SQLHelper.CON_STR);
			sqlDataAdapter.Fill(dataTable);
			foreach (DataRow row in dataTable.Rows)
			{
				DataRow dataRow2 = dataTable2.NewRow();
				dataRow2["User Name"] = RuntimeHelpers.GetObjectValue(row["user_name"]);
				dataRow2["Select"] = RuntimeHelpers.GetObjectValue(row["checked"]);
				string text2 = global::Utility.Utility.SymmetricEncryption.Decrypt(row["code"].ToString().Split('^')[1], "f");
				dataRow2["Code"] = row["code"].ToString().Split('^')[0] + "=" + text2;
				dataTable2.Rows.Add(dataRow2);
			}
			return dataTable2;
		}
		catch (SqlException ex)
		{
			ProjectData.SetProjectError(ex);
			SqlException ex2 = ex;
			throw ex2;
		}
	}

	public string Encrypt(string Input)
	{
		string text = "";
		checked
		{
			string result = default(string);
			try
			{
				text = string.Empty;
				int length = Input.Length;
				int num = length;
				int num2 = 1;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					int num5 = Convert.ToInt32(Strings.GetChar(Input, num2));
					num5 += 25;
					char c = Convert.ToChar(num5);
					text += Conversions.ToString(c);
					num2++;
				}
				result = text;
				return result;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
			return result;
		}
	}

	public int Insert(DataTable dt)
	{
		try
		{
			int num = 0;
			SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
			sqlConnection.Open();
			SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
			string text = "Delete from tbltempuser";
			string commandText = text;
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
			BarcodeProfessional barcodeProfessional = new BarcodeProfessional();
			barcodeProfessional.Symbology = Symbology.Code128;
			barcodeProfessional.Extended = true;
			barcodeProfessional.AddChecksum = false;
			barcodeProfessional.BarHeight = 0.4000000059604645;
			foreach (DataRow row in dt.Rows)
			{
				if (Conversions.ToBoolean(row["Select"]))
				{
					string text2 = funFilterReserveText(Conversions.ToString(row["Code"]));
					string text3 = funFilterReserveText(Conversions.ToString(row["user name"]));
					barcodeProfessional.Code = text2.ToString();
					barcodeProfessional.DisplayCode = false;
					byte[] barcodeImage = barcodeProfessional.GetBarcodeImage(ImageFormat.Png);
					text = "Insert Into tbltempuser (UserInfo,user_name,Barcode) Values ('" + text2 + "','" + text3 + "', (@binaryValue))";
					SqlParameter[] commandParameters = new SqlParameter[1]
					{
						new SqlParameter("@binaryValue", SqlDbType.VarBinary)
						{
							Value = barcodeImage
						}
					};
					string commandText2 = text;
					RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, commandParameters, ref RecrodAffected);
					num = checked(num + 1);
				}
			}
			sqlTransaction.Commit();
			return num;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private string funFilterReserveText(string Txt)
	{
		return Strings.Replace(Txt, "'", "''", 1, -1, CompareMethod.Text);
	}

	public DataTable GetAllEmployee(string where = "")
	{
		DataTable dataTable = new DataTable();
		DataTable dataTable2 = new DataTable();
		DataColumn column = new DataColumn("Code", Type.GetType("System.String"));
		DataColumn column2 = new DataColumn("User Name", Type.GetType("System.String"));
		DataColumn column3 = new DataColumn("Employee Type", Type.GetType("System.String"));
		DataColumn column4 = new DataColumn("Shop Name", Type.GetType("System.String"));
		DataColumn column5 = new DataColumn("Select", Type.GetType("System.Boolean"));
		dataTable2.Columns.Add(column);
		dataTable2.Columns.Add(column2);
		dataTable2.Columns.Add(column3);
		dataTable2.Columns.Add(column4);
		dataTable2.Columns.Add(column5);
		try
		{
			string text = "SELECT     tblDefShopEmployees.field_name AS [Employee Name], CONVERT(varchar(100), tblDefShopEmployees.shop_id) + '^' + CONVERT(varchar(500),  tblDefShopEmployees.field_Code) AS code, tblDefShops.shop_name, tblDefEmployeeType.field_name as [Employee Type], 'False' AS checked  FROM         tblDefShopEmployees INNER JOIN  tblDefShops ON tblDefShopEmployees.shop_id = tblDefShops.shop_id INNER JOIN  tblDefEmployeeType ON tblDefShopEmployees.employee_type_id = tblDefEmployeeType.employee_type_id  WHERE     ((tblDefShopEmployees.end_date IS NULL) OR  (CONVERT(datetime, CONVERT(varchar, LEFT(tblDefShopEmployees.end_date, 11), 102), 102) >= CONVERT(datetime, CONVERT(varchar,  LEFT(GETDATE(), 11), 102), 102))) ";
			text = text + " " + where;
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(text, SQLHelper.CON_STR);
			sqlDataAdapter.Fill(dataTable);
			foreach (DataRow row in dataTable.Rows)
			{
				DataRow dataRow2 = dataTable2.NewRow();
				dataRow2["User Name"] = RuntimeHelpers.GetObjectValue(row["Employee Name"]);
				dataRow2["Employee Type"] = RuntimeHelpers.GetObjectValue(row["Employee Type"]);
				dataRow2["Shop Name"] = RuntimeHelpers.GetObjectValue(row["Shop_Name"]);
				string text2 = row["code"].ToString().Split('^')[1];
				dataRow2["Code"] = row["code"].ToString().Split('^')[0] + "=" + text2;
				dataRow2["Select"] = RuntimeHelpers.GetObjectValue(row["checked"]);
				dataTable2.Rows.Add(dataRow2);
			}
			return dataTable2;
		}
		catch (SqlException ex)
		{
			ProjectData.SetProjectError(ex);
			SqlException ex2 = ex;
			throw ex2;
		}
	}
}
