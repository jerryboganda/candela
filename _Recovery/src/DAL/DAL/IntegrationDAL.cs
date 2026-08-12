using System;
using System.Data;
using System.Data.SqlClient;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace DAL;
public class IntegrationDAL
{
	private long _voucher_id;

	private DateTime _VoucherDate;

	private DateTime _DueDate;

	private DateTime _date1;

	private DateTime _date2;

	private string _vid_List;

	private string _Comments;

	private int _master_dtlCode;

	private string _Mode;

	private string _DetailMode;

	private string _strNull;

	private double _drAmount;

	private double _crAmount;

	private string _dtlAcc;

	private int _GL_LocID;

	private string _GL_LocCode;

	private int _GL_FyearID;

	private string _GLShopCode;

	private int _ShopId;

	private string _strVType;

	private bool _FYearOpen;

	private int glCashInHand_Acc;

	private int glSale_Acc;

	private int glCreditCard_Acc;

	private int glShopExpense_Acc;

	private int glVat_Acc;

	private int glGitCard_Acc;

	private int _GLShopId;

	private string _strVoucherMaster;

	private string _strEachVoucherDetail;

	private string _strCompleteVoucher;

	private string _Voucher_Code;

	private string _Voucher_Code_Lst;

	private frmDualProgressBar frmPrgBar;

	private string saleid;

	public double dr_Amount
	{
		get
		{
			return _drAmount;
		}
		set
		{
			_drAmount = value;
		}
	}

	public double cr_Amount
	{
		get
		{
			return _crAmount;
		}
		set
		{
			_crAmount = value;
		}
	}

	public string dtlCode
	{
		get
		{
			return _dtlAcc;
		}
		set
		{
			_dtlAcc = value;
		}
	}

	public string Mode
	{
		get
		{
			return _Mode;
		}
		set
		{
			_Mode = value;
		}
	}

	public string DetailMode
	{
		get
		{
			return _DetailMode;
		}
		set
		{
			_DetailMode = value;
		}
	}

	public int master_dtlCode
	{
		get
		{
			return _master_dtlCode;
		}
		set
		{
			_master_dtlCode = value;
		}
	}

	public string Comments
	{
		get
		{
			return _Comments;
		}
		set
		{
			_Comments = value;
		}
	}

	public DateTime VoucherDate
	{
		get
		{
			return _VoucherDate;
		}
		set
		{
			_VoucherDate = value;
		}
	}

	public DateTime DueDate
	{
		get
		{
			return _DueDate;
		}
		set
		{
			_DueDate = value;
		}
	}

	public string strVType
	{
		get
		{
			return _strVType;
		}
		set
		{
			_strVType = value;
		}
	}

	public int voucher_id
	{
		get
		{
			return checked((int)_voucher_id);
		}
		set
		{
			_voucher_id = value;
		}
	}

	public DateTime date1
	{
		get
		{
			return _date1;
		}
		set
		{
			_date1 = value;
		}
	}

	public DateTime date2
	{
		get
		{
			return _date2;
		}
		set
		{
			_date2 = value;
		}
	}

	public string vid_List
	{
		get
		{
			return _vid_List;
		}
		set
		{
			_vid_List = value;
		}
	}

	public int GL_LocID
	{
		get
		{
			return _GL_LocID;
		}
		set
		{
			_GL_LocID = value;
		}
	}

	public string GL_LocCode
	{
		get
		{
			return _GL_LocCode;
		}
		set
		{
			_GL_LocCode = value;
		}
	}

	public int GL_FyearID
	{
		get
		{
			return _GL_FyearID;
		}
		set
		{
			_GL_FyearID = value;
		}
	}

	public string GLShopCode
	{
		get
		{
			return _GLShopCode;
		}
		set
		{
			_GLShopCode = value;
		}
	}

	public int ShopId
	{
		get
		{
			return _ShopId;
		}
		set
		{
			_ShopId = value;
		}
	}

	public bool FYearOpen
	{
		get
		{
			return _FYearOpen;
		}
		set
		{
			_FYearOpen = value;
		}
	}

	public string Voucher_Code
	{
		get
		{
			return _Voucher_Code;
		}
		set
		{
			_Voucher_Code = value;
		}
	}

	public string Voucher_Code_Lst
	{
		get
		{
			return _Voucher_Code_Lst;
		}
		set
		{
			_Voucher_Code_Lst = value;
		}
	}

	public string strVoucherMaster
	{
		get
		{
			return _strVoucherMaster;
		}
		set
		{
			_strVoucherMaster = value;
		}
	}

	public string strEachVoucherDetail
	{
		get
		{
			return _strEachVoucherDetail;
		}
		set
		{
			_strEachVoucherDetail = value;
		}
	}

	public string strCompleteVoucher
	{
		get
		{
			return _strCompleteVoucher;
		}
		set
		{
			_strCompleteVoucher = value;
		}
	}

	public IntegrationDAL()
	{
		_strVoucherMaster = "";
		_strEachVoucherDetail = "";
		_strCompleteVoucher = "";
	}

	public void IntegrationDAL_()
	{
		try
		{
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Interaction.MsgBox(ex2.Message, MsgBoxStyle.Critical);
			ProjectData.ClearProjectError();
		}
	}

	public bool funSaveVoucherMaster(SqlTransaction trans)
	{
		string text = "NULL";
		string text2 = "";
		ActivityLog activityLog = new ActivityLog();
		bool gblnDataLogEntry = default(bool);
		bool result;
		try
		{
			gblnDataLogEntry = global::Utility.Utility.gblnDataLogEntry;
			global::Utility.Utility.gblnDataLogEntry = false;
			int num = funGetVoucherTypeID();
			if (GL_LocID == 0 && !proSetGLVariables(trans))
			{
				result = false;
			}
			else
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(GLShopCode, "", TextCompare: true) == 0)
				{
					GLShopCode = funGetShopConfigValue("gl_shop_code");
				}
				if (GLShopCode == null || Microsoft.VisualBasic.CompilerServices.Operators.CompareString(GLShopCode, "", TextCompare: true) == 0)
				{
					Interaction.MsgBox("GL Shop Code is not defined", MsgBoxStyle.Critical);
					result = false;
				}
				else if (GL_LocID == 0)
				{
					Interaction.MsgBox("GL Company does't exist", MsgBoxStyle.Information);
					result = false;
				}
				else
				{
					string text3 = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode, "Update", TextCompare: true) != 0) ? funGetVoucherNo(trans, num) : funGetVoucherNo(trans, Voucher_Code, GL_LocID));
					if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode, "Update", TextCompare: true) == 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text3, "", TextCompare: true) == 0) ? true : false)
					{
						result = false;
					}
					else
					{
						string text4 = Strings.Format(VoucherDate, "yyyy") + "-" + Strings.Left(strVType, 2) + "-" + GL_LocCode + "-" + Strings.Left(GLShopCode, 3) + "-" + Strings.Format(VoucherDate, "MMM") + "-" + text3;
						if (Strings.InStr(Comments, GLShopCode, CompareMethod.Text) <= 0)
						{
							Comments = Comments + " ,GL Shop Code:" + GLShopCode;
						}
						string mode = Mode;
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(mode, "Save", TextCompare: true) == 0)
						{
							if (!global::Utility.Utility.gblnDataLogEntry)
							{
								text2 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("INSERT INTO tblGlVoucher (location_id, voucher_code, finiancial_year_id, voucher_type_id, voucher_month, voucher_no,  voucher_date, paid_to, coa_detail_id, cheque_no, cheque_date, due_date, post, other_voucher,Source, shop_id , shop_code) VALUES (" + Conversions.ToString(GL_LocID), ", '"), text4), "', "), Conversions.ToString(GL_FyearID)), ", "), Conversions.ToString(num)), ", '"), Strings.Format(VoucherDate, "MMM")), "', '"), text3), "', "), " '"), Strings.Format(VoucherDate, "yyyy-MM-dd")), "', '"), Comments.Trim().Replace("'", "''")), "', "), Interaction.IIf(master_dtlCode == 0, text, master_dtlCode)), ", "), text), ", "), text), ", '"), Interaction.IIf(Information.IsDBNull(DueDate), Strings.Format(VoucherDate, "yyyy-MM-dd"), Strings.Format(DueDate, "yyyy-MM-dd"))), "', 1,0,'"), GLShopCode), "',"), ShopId), ", '"), GLShopCode), "')"), " Select Ident_Current('tblGlVoucher')"));
								voucher_id = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(trans, CommandType.Text, text2, null)));
								Voucher_Code = text4;
								Voucher_Code_Lst = Voucher_Code_Lst + "," + Voucher_Code;
								activityLog.SQLType = "INSERT";
							}
							else
							{
								if (strEachVoucherDetail.Length > 0)
								{
									strCompleteVoucher = strVoucherMaster + strEachVoucherDetail;
									activityLog.TableName = "tblGlVoucher";
									activityLog.SQL = strCompleteVoucher;
									activityLog.SQLType = "INSERT";
									activityLog.ShopID = ShopId;
									UtilityDAL.BuildSQLLog(activityLog, trans);
									strVoucherMaster = "";
									strEachVoucherDetail = "";
									strCompleteVoucher = "";
								}
								else
								{
									strVoucherMaster = "";
									strEachVoucherDetail = "";
									strCompleteVoucher = "";
								}
								text2 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("INSERT INTO tblGlVoucher (location_id, voucher_code, finiancial_year_id, voucher_type_id, voucher_month, voucher_no,  voucher_date, paid_to, coa_detail_id, cheque_no, cheque_date, due_date, post, other_voucher,Source, shop_id , shop_code) VALUES (" + Conversions.ToString(GL_LocID), ", '"), text4), "', "), Conversions.ToString(GL_FyearID)), ", "), Conversions.ToString(num)), ", '"), Strings.Format(VoucherDate, "MMM")), "', '"), text3), "', "), " '"), Strings.Format(VoucherDate, "yyyy-MM-dd")), "', '"), Comments.Trim().Replace("'", "''")), "', "), Interaction.IIf(master_dtlCode == 0, text, master_dtlCode)), ", "), text), ", "), text), ", '"), Interaction.IIf(Information.IsDBNull(DueDate), Strings.Format(VoucherDate, "yyyy-MM-dd"), Strings.Format(DueDate, "yyyy-MM-dd"))), "', 1,0,'"), GLShopCode), "',"), ShopId), ", '"), GLShopCode), "')"), " Select Ident_Current('tblGlVoucher')"));
								voucher_id = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(trans, CommandType.Text, text2, null)));
								Voucher_Code = text4;
								Voucher_Code_Lst = Voucher_Code_Lst + "," + Voucher_Code;
								activityLog.SQLType = "INSERT";
								strVoucherMaster = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("DECLARE @VoucherID bigint ;INSERT INTO tblGlVoucher (location_id, voucher_code, finiancial_year_id, voucher_type_id, voucher_month, voucher_no,  voucher_date, paid_to, coa_detail_id, cheque_no, cheque_date, due_date, post, other_voucher,Source, shop_id , shop_code) VALUES (" + Conversions.ToString(GL_LocID), ", '"), text4), "', "), Conversions.ToString(GL_FyearID)), ", "), Conversions.ToString(num)), ", '"), Strings.Format(VoucherDate, "MMM")), "', '"), text3), "', "), " '"), Strings.Format(VoucherDate, "yyyy-MM-dd")), "', '"), Comments.Trim().Replace("'", "''")), "', "), Interaction.IIf(master_dtlCode == 0, text, master_dtlCode)), ", "), text), ", "), text), ", '"), Interaction.IIf(Information.IsDBNull(DueDate), Strings.Format(VoucherDate, "yyyy-MM-dd"), Strings.Format(DueDate, "yyyy-MM-dd"))), "', 1,0,'"), GLShopCode), "',"), ShopId), ", '"), GLShopCode), "')"), " Select @VoucherID=Ident_Current('tblGlVoucher');"));
							}
							goto IL_09ea;
						}
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(mode, "Update", TextCompare: true) != 0)
						{
							goto IL_09ea;
						}
						if (funValidateGLFyear())
						{
							text2 = updateMasterVoucherInfo(Voucher_Code, num, text3);
							string commandText = text2;
							long RecrodAffected = 0L;
							SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected);
							activityLog.TableName = "tblGlVoucher";
							activityLog.SQLType = "UPDATE";
							activityLog.SQL = text2;
							activityLog.ShopID = ShopId;
							UtilityDAL.BuildSQLLog(activityLog, trans);
							goto IL_09ea;
						}
						result = false;
					}
				}
			}
			goto end_IL_0016;
			IL_09ea:
			result = true;
			end_IL_0016:;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Interaction.MsgBox(ex2.Message, MsgBoxStyle.Critical);
			result = false;
			ProjectData.ClearProjectError();
		}
		finally
		{
			global::Utility.Utility.gblnDataLogEntry = gblnDataLogEntry;
		}
		return result;
	}

	public bool funGetDateDiff()
	{
		bool result;
		try
		{
			string commandText = " SELECT     voucher_date FROM         tblGlVoucher WHERE     (voucher_id = " + Conversions.ToString(voucher_id) + ")";
			DateTime dateTime = Conversions.ToDate(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null));
			result = DateTime.Compare(dateTime, DateTime.MinValue) != 0 && (((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Format(VoucherDate, "yyyy"), Strings.Format(dateTime, "yyyy"), TextCompare: true) != 0) | ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Format(VoucherDate, "yyyy"), Strings.Format(dateTime, "yyyy"), TextCompare: true) == 0) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Format(VoucherDate, "MMM"), Strings.Format(dateTime, "MMM"), TextCompare: true) != 0))) ? true : false);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Interaction.MsgBox(ex2.Message, MsgBoxStyle.Critical);
			result = false;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public int funGetVoucherTypeID()
	{
		int result = default(int);
		try
		{
			string commandText = "select voucher_type_id from tblGlDefVoucherType where voucher_type='" + strVType + "' ";
			result = Conversions.ToInteger(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null));
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Interaction.MsgBox(ex2.Message, MsgBoxStyle.Critical);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public string funGetVoucherNo(SqlTransaction trans, int vTypeID)
	{
		string result;
		try
		{
			string commandText = "select isnull(max(voucher_no),0)+1 as voucher_no from tblGlvoucher Where Month(voucher_date)=" + Conversions.ToString(DateAndTime.Month(VoucherDate)) + " and finiancial_year_id=" + Conversions.ToString(GL_FyearID) + " and voucher_type_id=" + Conversions.ToString(vTypeID) + " and location_id=" + Conversions.ToString(GL_LocID) + "";
			string text = Conversions.ToString(SQLHelper.ExecuteScaler(trans, CommandType.Text, commandText, null));
			result = text.PadLeft(6, '0');
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Interaction.MsgBox(ex2.Message, MsgBoxStyle.Critical);
			result = "";
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public bool funSaveVoucherDetail(SqlTransaction trans, string VCode = "")
	{
		string text = "NULL";
		string text2 = "";
		ActivityLog activityLog = new ActivityLog();
		checked
		{
			bool gblnDataLogEntry = default(bool);
			bool result;
			try
			{
				gblnDataLogEntry = global::Utility.Utility.gblnDataLogEntry;
				global::Utility.Utility.gblnDataLogEntry = false;
				if (Strings.InStr(Comments, GLShopCode, CompareMethod.Text) <= 0)
				{
					Comments = Comments.Trim().Replace("'", "''") + " ,GL Shop Code:" + GLShopCode;
				}
				else
				{
					Comments = Comments.Trim().Replace("'", "''");
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(DetailMode, "Update", TextCompare: true) == 0)
				{
					text2 = "Select voucher_Id from tblglvoucher where voucher_code='" + Voucher_Code + "' and location_id=" + Conversions.ToString(GL_LocID);
					voucher_id = (int)Convert.ToInt64(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(trans, CommandType.Text, text2, null)));
				}
				text2 = "Select shop_id from tblglvoucher where voucher_code='" + Voucher_Code + "' and location_id=" + Conversions.ToString(GL_LocID);
				ShopId = (int)Convert.ToInt64(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(trans, CommandType.Text, text2, null)));
				string mode = Mode;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(mode, "Save", TextCompare: true) == 0)
				{
					if (!global::Utility.Utility.gblnDataLogEntry)
					{
						if (Comments.Contains("Customer Credit Card receipt"))
						{
							SqlCommand sqlCommand = new SqlCommand();
							DataTable dataTable = new DataTable();
							string text3 = "";
							text3 = "select * from tblSalesCashTenders  where shopid = " + Conversions.ToString(ShopId) + " and saleid = " + saleid + "";
							sqlCommand.CommandText = text3;
							sqlCommand.Connection = trans.Connection;
							sqlCommand.Transaction = trans;
							SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(sqlCommand);
							sqlDataAdapter.Fill(dataTable);
							foreach (DataRow row in dataTable.Rows)
							{
								string left = string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("INSERT INTO tblGlVoucherDetail  (voucher_id, location_id, coa_detail_id, comments, debit_amount, credit_amount, cost_center_id, sp_refrence, direction, shop_id)  VALUES (" + Conversions.ToString(voucher_id), ","), Conversions.ToString(GL_LocID)), ","), dtlCode), ", "), "'"), Comments), "',");
								Type typeFromHandle = typeof(Math);
								object[] array = new object[1];
								object[] array2 = array;
								Type typeFromHandle2 = typeof(Math);
								object[] array3 = new object[2];
								object[] array4 = array3;
								object[] itemArray = row.ItemArray;
								object[] array5 = itemArray;
								int num = 3;
								array4[0] = RuntimeHelpers.GetObjectValue(array5[num]);
								array3[1] = global::Utility.Utility.gintAmountRound;
								object[] array6 = array3;
								object[] arguments = array6;
								bool[] array7 = new bool[2] { true, true };
								object obj = NewLateBinding.LateGet(null, typeFromHandle2, "Round", arguments, null, null, array7);
								if (array7[0])
								{
									itemArray[num] = RuntimeHelpers.GetObjectValue(array6[0]);
								}
								if (array7[1])
								{
									global::Utility.Utility.gintAmountRound = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array6[1]), typeof(int));
								}
								array2[0] = RuntimeHelpers.GetObjectValue(obj);
								text2 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(left, NewLateBinding.LateGet(null, typeFromHandle, "Abs", array, null, null, null)), ","), Math.Abs(Math.Round(cr_Amount, global::Utility.Utility.gintAmountRound))), ", "), text), ", "), text), ", "), text), ", "), ShopId), ")"), " SELECT Ident_Current('tblGlVoucherDetail')"));
								activityLog.SQLType = "INSERT";
								long num2 = Convert.ToInt64(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(trans, CommandType.Text, text2, null)));
							}
						}
						else
						{
							text2 = "INSERT INTO tblGlVoucherDetail  (voucher_id, location_id, coa_detail_id, comments, debit_amount, credit_amount, cost_center_id, sp_refrence, direction, shop_id)    VALUES     (" + Conversions.ToString(voucher_id) + "," + Conversions.ToString(GL_LocID) + ", " + dtlCode + ",'" + Comments + "'," + Conversions.ToString(Math.Abs(Math.Round(dr_Amount, global::Utility.Utility.gintAmountRound))) + "," + Conversions.ToString(Math.Abs(Math.Round(cr_Amount, global::Utility.Utility.gintAmountRound))) + ", " + text + ", " + text + ", " + text + ", " + Conversions.ToString(ShopId) + ") Select Ident_Current('tblGlVoucherDetail')";
							activityLog.SQLType = "INSERT";
							long num3 = Convert.ToInt64(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(trans, CommandType.Text, text2, null)));
						}
					}
					else
					{
						if (Comments.Contains("Customer Credit Card receipt"))
						{
							SqlCommand sqlCommand2 = new SqlCommand();
							DataTable dataTable2 = new DataTable();
							string text4 = "";
							text4 = "select * from tblSalesCashTenders  where shopid = " + Conversions.ToString(ShopId) + " and saleid = " + saleid + "";
							sqlCommand2.CommandText = text4;
							sqlCommand2.Connection = trans.Connection;
							sqlCommand2.Transaction = trans;
							SqlDataAdapter sqlDataAdapter2 = new SqlDataAdapter(sqlCommand2);
							sqlDataAdapter2.Fill(dataTable2);
							foreach (DataRow row2 in dataTable2.Rows)
							{
								object left2 = Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("INSERT INTO tblGlVoucherDetail  (voucher_id, location_id, coa_detail_id, comments, debit_amount, credit_amount, cost_center_id, sp_refrence, direction, shop_id)  VALUES (" + Conversions.ToString(voucher_id), ","), Conversions.ToString(GL_LocID)), ", "), " (SELECT coa_detail_id "), "  FROM tblGlCOAMainSubSubDetail "), "  WHERE detail_title COLLATE SQL_Latin1_General_CP1_CI_AS = "), "    (SELECT field_name COLLATE SQL_Latin1_General_CP1_CI_AS "), "     FROM tblDefCreditCards "), "     WHERE credit_card_id = "), row2.ItemArray[2]), ")), "), "'"), Comments), "',");
								Type typeFromHandle3 = typeof(Math);
								object[] itemArray = new object[1];
								object[] array8 = itemArray;
								Type typeFromHandle4 = typeof(Math);
								object[] array6 = new object[2];
								object[] array9 = array6;
								object[] array = row2.ItemArray;
								object[] array10 = array;
								int num = 3;
								array9[0] = RuntimeHelpers.GetObjectValue(array10[num]);
								array6[1] = global::Utility.Utility.gintAmountRound;
								object[] array3 = array6;
								object[] arguments2 = array3;
								bool[] array7 = new bool[2] { true, true };
								object obj2 = NewLateBinding.LateGet(null, typeFromHandle4, "Round", arguments2, null, null, array7);
								if (array7[0])
								{
									array[num] = RuntimeHelpers.GetObjectValue(array3[0]);
								}
								if (array7[1])
								{
									global::Utility.Utility.gintAmountRound = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(int));
								}
								array8[0] = RuntimeHelpers.GetObjectValue(obj2);
								text2 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(left2, NewLateBinding.LateGet(null, typeFromHandle3, "Abs", itemArray, null, null, null)), ","), Math.Abs(Math.Round(cr_Amount, global::Utility.Utility.gintAmountRound))), ", "), text), ", "), text), ", "), text), ", "), ShopId), ")"), " SELECT Ident_Current('tblGlVoucherDetail')"));
								long num4 = Convert.ToInt64(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(trans, CommandType.Text, text2, null)));
							}
						}
						else
						{
							text2 = "INSERT INTO tblGlVoucherDetail  (voucher_id, location_id, coa_detail_id, comments, debit_amount, credit_amount, cost_center_id, sp_refrence, direction, shop_id)    VALUES     (" + Conversions.ToString(voucher_id) + "," + Conversions.ToString(GL_LocID) + ", " + dtlCode + ",'" + Comments + "'," + Conversions.ToString(Math.Abs(Math.Round(dr_Amount, global::Utility.Utility.gintAmountRound))) + "," + Conversions.ToString(Math.Abs(Math.Round(cr_Amount, global::Utility.Utility.gintAmountRound))) + ", " + text + ", " + text + ", " + text + ", " + Conversions.ToString(ShopId) + ") Select Ident_Current('tblGlVoucherDetail')";
							long num5 = Convert.ToInt64(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(trans, CommandType.Text, text2, null)));
						}
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(DetailMode, "Update", TextCompare: true) == 0)
						{
							text2 = " declare @Vid as integer; Select @Vid=voucher_Id from tblglvoucher where voucher_code='" + Voucher_Code + "' and location_id=" + Conversions.ToString(GL_LocID) + "; INSERT INTO tblGlVoucherDetail  (voucher_id, location_id, coa_detail_id, comments, debit_amount, credit_amount, cost_center_id, sp_refrence, direction, shop_id)    VALUES (@Vid," + Conversions.ToString(GL_LocID) + ", " + dtlCode + ",'" + Comments + "'," + Conversions.ToString(Math.Abs(Math.Round(dr_Amount, global::Utility.Utility.gintAmountRound))) + "," + Conversions.ToString(Math.Abs(Math.Round(cr_Amount, global::Utility.Utility.gintAmountRound))) + ", " + text + ", " + text + ", " + text + ", " + Conversions.ToString(ShopId) + ");";
							activityLog.TableName = "tblGlVoucherDetail";
							activityLog.SQLType = "INSERT";
							activityLog.SQL = text2;
							activityLog.ShopID = ShopId;
							UtilityDAL.BuildSQLLog(activityLog, trans);
						}
						else
						{
							strEachVoucherDetail = strEachVoucherDetail + "INSERT INTO tblGlVoucherDetail  (voucher_id, location_id, coa_detail_id, comments, debit_amount, credit_amount, cost_center_id, sp_refrence, direction, shop_id)    VALUES     (@VoucherID," + Conversions.ToString(GL_LocID) + ", " + dtlCode + ",'" + Comments + "'," + Conversions.ToString(Math.Abs(Math.Round(dr_Amount, global::Utility.Utility.gintAmountRound))) + "," + Conversions.ToString(Math.Abs(Math.Round(cr_Amount, global::Utility.Utility.gintAmountRound))) + ", " + text + ", " + text + ", " + text + ", " + Conversions.ToString(ShopId) + ");";
						}
					}
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(mode, "Update", TextCompare: true) == 0)
				{
					text2 = (Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("DataLogEntery")) ? ("Update tblGlVoucherDetail set    debit_amount=" + Conversions.ToString(Math.Abs(Math.Round(dr_Amount, global::Utility.Utility.gintAmountRound))) + ",    credit_amount = " + Conversions.ToString(Math.Abs(Math.Round(cr_Amount, global::Utility.Utility.gintAmountRound))) + ",    comments='" + Comments + "'    Where voucher_id= (select voucher_id from tblGLvoucher where voucher_code = '" + Voucher_Code + "') And coa_detail_id = " + dtlCode + " and shop_id=" + Conversions.ToString(ShopId) + "") : ("Update tblGlVoucherDetail set    debit_amount=" + Conversions.ToString(Math.Abs(Math.Round(dr_Amount, global::Utility.Utility.gintAmountRound))) + ",    credit_amount = " + Conversions.ToString(Math.Abs(Math.Round(cr_Amount, global::Utility.Utility.gintAmountRound))) + ",    comments='" + Comments + "'    Where voucher_id = " + Voucher_Code + " And coa_detail_id = " + dtlCode));
					string commandText = text2;
					long RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected);
					activityLog.SQLType = "UPDATE";
				}
				result = true;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				Interaction.MsgBox(ex2.Message, MsgBoxStyle.Critical);
				result = false;
				ProjectData.ClearProjectError();
			}
			finally
			{
				global::Utility.Utility.gblnDataLogEntry = gblnDataLogEntry;
			}
			return result;
		}
	}

	public int funGetSupplierID(SqlTransaction trans, int supp_id)
	{
		int result = default(int);
		try
		{
			string commandText = "select gl_acc_supplier from tblDefSuppliers where supplier_id=" + Conversions.ToString(supp_id) + "";
			object objectValue = RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(trans, CommandType.Text, commandText, null));
			result = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(objectValue)), 0, RuntimeHelpers.GetObjectValue(objectValue)));
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Interaction.MsgBox(ex2.Message, MsgBoxStyle.Critical);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public int funGetAdvanceTaxSupplierID(SqlTransaction trans, int supp_id)
	{
		int result = default(int);
		try
		{
			string commandText = "select AdvanceTax_Acc_Supplier from tblDefSuppliers where supplier_id=" + Conversions.ToString(supp_id) + "";
			object objectValue = RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(trans, CommandType.Text, commandText, null));
			result = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(objectValue)), 0, RuntimeHelpers.GetObjectValue(objectValue)));
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Interaction.MsgBox(ex2.Message, MsgBoxStyle.Critical);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public string funGetShopConfigValue(string config_name)
	{
		string result;
		try
		{
			string commandText = "select config_value from tblShopConfiguration where shop_id=" + Conversions.ToString(ShopId) + " and config_name='" + config_name + "'";
			result = Conversions.ToString(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Interaction.MsgBox(ex2.Message, MsgBoxStyle.Critical);
			result = "";
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public string funGetShopConfigValue(string config_name, int MShopID)
	{
		string result;
		try
		{
			string commandText = "select config_value from tblShopConfiguration where shop_id=" + Conversions.ToString(MShopID) + " and config_name='" + config_name + "'";
			result = Conversions.ToString(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Interaction.MsgBox(ex2.Message, MsgBoxStyle.Critical);
			result = "";
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public bool funDelDetailEntry(SqlTransaction trans, string VID_List, bool ShopVoucherDel = false)
	{
		bool result;
		try
		{
			if (GetConfiguredGLCompany(ShopId) == 0)
			{
				result = false;
			}
			else if (!funValidateGLFyear())
			{
				result = false;
			}
			else
			{
				string[] array = VID_List.Split(',');
				string text = "";
				string[] array2 = array;
				foreach (string str in array2)
				{
					text = text + "'" + Strings.Trim(str) + "',";
				}
				text = Strings.Left(text, checked(text.Length - 1));
				text = " (select voucher_id from tblglvoucher where voucher_code in (" + text + "))";
				string text2 = "Delete from TblGlVoucherDetail Where location_id=" + Conversions.ToString(GL_LocID) + " and shop_id=" + Conversions.ToString(ShopId) + "  and voucher_id in (" + text + ")";
				string commandText = text2;
				long RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected);
				if (ShopVoucherDel)
				{
					ActivityLog activityLog = new ActivityLog();
					activityLog.SQLType = "DELETE";
					activityLog.TableName = "TblGlVoucherDetail";
					activityLog.ShopID = ShopId;
					activityLog.SQL = text2;
					text2 = "INSERT INTO tblSQLLog  ([time_stamp],[sql_type], [table_name] ,[sql_statement] ,[shop_id] ,[user_id])  VALUES( getdate()  , '" + activityLog.SQLType.Trim().Replace("'", "''") + "', '" + activityLog.TableName.Trim().Replace("'", "''") + "' , '" + activityLog.SQL.Trim().Replace("'", "''") + "' , " + Conversions.ToString(activityLog.ShopID) + " , " + Conversions.ToString(activityLog.UserID) + ")";
					string commandText2 = text2;
					RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText2, null, ref RecrodAffected);
				}
				else
				{
					ActivityLog activityLog2 = new ActivityLog();
					activityLog2.SQLType = "DELETE";
					activityLog2.TableName = "TblGlVoucherDetail";
					activityLog2.ShopID = ShopId;
					activityLog2.SQL = text2;
					UtilityDAL.BuildSQLLog(activityLog2, trans);
				}
				result = true;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Interaction.MsgBox(ex2.Message, MsgBoxStyle.Critical);
			result = false;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public bool funDelMasterEntry(SqlTransaction trans, string VID_List, bool ShopVoucherDel = false)
	{
		bool result;
		try
		{
			string[] array = VID_List.Split(',');
			string text = "";
			string[] array2 = array;
			foreach (string str in array2)
			{
				text = text + "'" + Strings.Trim(str) + "',";
			}
			text = Strings.Left(text, checked(text.Length - 1));
			string text2 = "Delete from TblGlVoucher Where location_id=" + Conversions.ToString(GL_LocID) + " and shop_id=" + Conversions.ToString(ShopId) + "  and voucher_code in (" + text + ")";
			string commandText = text2;
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected);
			if (ShopVoucherDel)
			{
				ActivityLog activityLog = new ActivityLog();
				activityLog.SQLType = "DELETE";
				activityLog.TableName = "TblGlVoucherDetail";
				activityLog.ShopID = ShopId;
				activityLog.SQL = text2;
				text2 = "INSERT INTO tblSQLLog  ([time_stamp],[sql_type], [table_name] ,[sql_statement] ,[shop_id] ,[user_id])  VALUES( getdate()  , '" + activityLog.SQLType.Trim().Replace("'", "''") + "', '" + activityLog.TableName.Trim().Replace("'", "''") + "' , '" + activityLog.SQL.Trim().Replace("'", "''") + "' , " + Conversions.ToString(activityLog.ShopID) + " , " + Conversions.ToString(activityLog.UserID) + ")";
				string commandText2 = text2;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText2, null, ref RecrodAffected);
			}
			else
			{
				ActivityLog activityLog2 = new ActivityLog();
				activityLog2.SQLType = "DELETE";
				activityLog2.TableName = "TblGlVoucher";
				activityLog2.ShopID = ShopId;
				activityLog2.SQL = text2;
				UtilityDAL.BuildSQLLog(activityLog2, trans);
			}
			result = true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Interaction.MsgBox(ex2.Message, MsgBoxStyle.Critical);
			result = false;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public bool funValidateGLFyear()
	{
		bool result;
		try
		{
			if (FYearOpen)
			{
				result = true;
			}
			else
			{
				string commandText = "select status from tblGlDefFinancialYearstatus where financial_year_id = (select finiancial_year_id from tblGlVoucher where voucher_code='" + Voucher_Code + "') and location_id=" + Conversions.ToString(GL_LocID) + "";
				string left = Conversions.ToString(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null));
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "Closed", TextCompare: true) == 0)
				{
					Interaction.MsgBox("This voucher belongs to a closed GL financial year", MsgBoxStyle.Critical);
					result = false;
				}
				else
				{
					result = true;
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Interaction.MsgBox(ex2.Message, MsgBoxStyle.Critical);
			result = false;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public double funGetSalesTax(SqlTransaction trans, double Batch_No)
	{
		double result;
		try
		{
			string commandText = "SELECT     isNull(SUM(ISNULL(tblProductionInventory.Sale_Tax_Amount, 0) * ISNULL(tblProductionInventory.purchase_qty, 0)),0) AS SalesTax  FROM         tblDefProducts INNER JOIN  tblProductItem ON tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN  tblProductionInventory ON tblProductItem.Product_Item_ID = tblProductionInventory.Product_Item_ID  WHERE     (tblDefProducts.status = 1) AND (tblProductionInventory.shop_id = '" + Conversions.ToString(ShopId) + "') AND (tblProductionInventory.Batch_No = '" + Conversions.ToString(Batch_No) + "')";
			result = Conversions.ToDouble(SQLHelper.ExecuteScaler(trans, CommandType.Text, commandText, null));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Interaction.MsgBox(ex2.Message, MsgBoxStyle.Critical);
			result = 0.0;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public double funGetStockValue(SqlTransaction trans, double Batch_No)
	{
		double result;
		try
		{
			string commandText = "SELECT     SUM((tblProductionInventory.Product_Unit_Price - ISNULL(tblProductionInventory.Product_Discount_amount, 0))     * (tblProductionInventory.transfer_quantity - ISNULL(tblProductionInventory.Product_Sampling,     0) - ISNULL(tblProductionInventory.Product_scheme, 0))) AS StockValue    FROM         tblDefProducts INNER JOIN    tblProductItem ON tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN     tblProductionInventory ON tblProductItem.Product_Item_ID = tblProductionInventory.Product_Item_ID     INNER JOIN tblDefLineItems on tblDefProducts.line_item_id= tblDefLineItems.line_item_id    WHERE     (tblDefProducts.status = 1) AND (tblProductionInventory.shop_id = '" + Conversions.ToString(ShopId) + "') AND (tblProductionInventory.Batch_No = '" + Conversions.ToString(Batch_No) + "')";
			result = Conversions.ToDouble(SQLHelper.ExecuteScaler(trans, CommandType.Text, commandText, null));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Interaction.MsgBox(ex2.Message, MsgBoxStyle.Critical);
			result = 0.0;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public DataTable funGetLineItemInfo(SqlTransaction trans, double Batch_No)
	{
		SqlCommand sqlCommand = new SqlCommand();
		DataTable result;
		try
		{
			string commandText = "SELECT     SUM((tblProductionInventory.Product_Unit_Price - ISNULL(tblProductionInventory.Product_Discount_amount, 0))   * (tblProductionInventory.transfer_quantity - ISNULL(tblProductionInventory.Product_Sampling,          0) - ISNULL(tblProductionInventory.Product_scheme, 0))) AS Amt, tblDefProducts.line_item_id,    tblDefLineItems.gl_acc_LineItem    FROM         tblDefProducts INNER JOIN          tblProductItem ON tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN          tblProductionInventory ON tblProductItem.Product_Item_ID = tblProductionInventory.Product_Item_ID    INNER JOIN tblDefLineItems on tblDefProducts.line_item_id= tblDefLineItems.line_item_id    WHERE     (tblDefProducts.status = 1) AND (tblProductionInventory.shop_id = '" + Conversions.ToString(ShopId) + "') AND (tblProductionInventory.Batch_No = '" + Conversions.ToString(Batch_No) + "')    GROUP BY tblDefProducts.line_item_id, tblDefLineItems.gl_acc_LineItem ";
			sqlCommand.CommandText = commandText;
			sqlCommand.Connection = trans.Connection;
			sqlCommand.Transaction = trans;
			DataTable dataTable = new DataTable();
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(sqlCommand);
			sqlDataAdapter.Fill(dataTable);
			result = dataTable;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Interaction.MsgBox(ex2.Message, MsgBoxStyle.Critical);
			result = null;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public bool funGLShopClosingEntry(SqlTransaction trans, int shop_id)
	{
		checked
		{
			try
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("integrated_with_gl"), "f"), "1", TextCompare: true) == 0)
				{
					string strSql = "SELECT config_value FROM tblShopConfiguration WHERE  (config_name = 'isGLIntegratedForShop') AND (shop_id = " + Conversions.ToString(shop_id) + ")";
					DALReports dALReports = new DALReports();
					DataRow dataRow = dALReports.ReturnDataRow(strSql);
					ShopDailyPOSClosing shopDailyPOSClosing = new ShopDailyPOSClosing();
					if (dataRow != null && !(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])) | !Convert.ToBoolean(RuntimeHelpers.GetObjectValue(dataRow[0]))))
					{
						ShopId = shop_id;
						proSettingDates(trans);
						Mode = "Save";
						GLShopCode = funGetShopConfigValue("gl_shop_code");
						vid_List = "";
						glCashInHand_Acc = Conversions.ToInteger(funGetShopConfigValue("gl_acc_cash_in_hand"));
						glSale_Acc = Conversions.ToInteger(funGetShopConfigValue("gl_acc_sale"));
						glCreditCard_Acc = Conversions.ToInteger(funGetShopConfigValue("gl_acc_cr_card_rec"));
						glShopExpense_Acc = Conversions.ToInteger(funGetShopConfigValue("gl_acc_expense"));
						glVat_Acc = (int)Math.Round(Conversion.Val(global::Utility.Utility.GetSystemConfigurationValue("gl_acc_sales_tax_payable").ToString()));
						string systemConfigurationValue = global::Utility.Utility.GetSystemConfigurationValue("gl_giftcardAmount");
						glGitCard_Acc = Conversions.ToInteger(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(systemConfigurationValue, "", TextCompare: true) != 0, systemConfigurationValue, 0));
						FunGlVoucherForNonCustomerSales(trans);
						FunGlVoucherForCustomerSales(trans);
						if (!funGLCOGSVoucher(trans))
						{
							return false;
						}
						if (!funGLShopExpenseVoucher(trans))
						{
							return false;
						}
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("allowed_customer_receipt"), "True", TextCompare: true) == 0)
						{
							if (!funGLCashReceiptVoucher(trans))
							{
								return false;
							}
							if (!funGLCrCardRecVoucher(trans))
							{
								return false;
							}
						}
						ActivityLog activityLog = new ActivityLog();
						if (global::Utility.Utility.gblnDataLogEntry)
						{
							string mode = Mode;
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(mode, "Save", TextCompare: true) == 0)
							{
								strCompleteVoucher = strVoucherMaster + strEachVoucherDetail;
								activityLog.TableName = "tblGlVoucher";
								activityLog.SQL = strCompleteVoucher;
								activityLog.ShopID = ShopId;
								UtilityDAL.BuildSQLLog(activityLog, trans);
								strCompleteVoucher = "";
								strVoucherMaster = "";
								strEachVoucherDetail = "";
							}
						}
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Voucher_Code_Lst, "", TextCompare: true) == 0)
						{
							return true;
						}
						Voucher_Code_Lst = Strings.Right(Voucher_Code_Lst, Strings.Len(Voucher_Code_Lst) - 1);
						strSql = "Update tblDefShopOpenBalance set Voucher_Code_lst = '" + Voucher_Code_Lst + "' where shop_open_balance_id = (select max(shop_open_balance_id ) from tblDefShopOpenBalance where shop_id = " + Conversions.ToString(_ShopId) + ")";
						string commandText = strSql;
						long RecrodAffected = 0L;
						if (!SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected))
						{
							return false;
						}
						activityLog = new ActivityLog();
						activityLog.SQLType = "UPDATE";
						activityLog.TableName = "tblDefShopOpenBalance";
						activityLog.SQL = strSql;
						activityLog.ShopID = _ShopId;
						UtilityDAL.BuildSQLLog(activityLog, trans);
					}
				}
				return true;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
		}
	}

	public bool ValidateGLAccounts(int MShopId)
	{
		bool flag = false;
		string empty = string.Empty;
		string empty2 = string.Empty;
		string empty3 = string.Empty;
		string empty4 = string.Empty;
		string empty5 = string.Empty;
		string empty6 = string.Empty;
		try
		{
			empty = funGetShopConfigValue("gl_acc_cash_in_hand", MShopId);
			empty2 = funGetShopConfigValue("gl_acc_sale", MShopId);
			empty3 = funGetShopConfigValue("gl_acc_cr_card_rec", MShopId);
			empty4 = funGetShopConfigValue("gl_acc_expense", MShopId);
			empty6 = funGetShopConfigValue("gl_acc_COGS", MShopId);
			if (empty != null)
			{
				if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(empty.ToString().Trim(), string.Empty, TextCompare: true) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(empty.ToString().Trim(), "0", TextCompare: true) == 0))
				{
					throw new Exception("01");
				}
				if (empty2 != null)
				{
					if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(empty2.ToString().Trim(), string.Empty, TextCompare: true) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(empty2.ToString().Trim(), "0", TextCompare: true) == 0))
					{
						throw new Exception("02");
					}
					if (empty4 != null)
					{
						if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(empty4.ToString().Trim(), string.Empty, TextCompare: true) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(empty4.ToString().Trim(), "0", TextCompare: true) == 0))
						{
							throw new Exception("04");
						}
						if (empty6 != null)
						{
							if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(empty6.ToString().Trim(), string.Empty, TextCompare: true) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(empty6.ToString().Trim(), "0", TextCompare: true) == 0))
							{
								throw new Exception("05");
							}
							if (!Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("line_item_wise_integrated"), "True", TextCompare: true) == 0, 1, 0)))
							{
								empty5 = global::Utility.Utility.GetSystemConfigurationValue("gl_acc_stock_value_account");
								if (empty5 == null)
								{
									throw new Exception("06");
								}
								if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(empty5.ToString().Trim(), string.Empty, TextCompare: true) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(empty5.ToString().Trim(), "0", TextCompare: true) == 0))
								{
									throw new Exception("06");
								}
							}
							return true;
						}
						throw new Exception("05");
					}
					throw new Exception("04");
				}
				throw new Exception("02");
			}
			throw new Exception("01");
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex2.Message, "01", TextCompare: true) == 0)
			{
				throw new Exception(GetMessageString("gstrMsgCashInHandUnMappped"));
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex2.Message, "02", TextCompare: true) == 0)
			{
				throw new Exception(GetMessageString("gstrMsgSaleAccUnMappped"));
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex2.Message, "04", TextCompare: true) == 0)
			{
				throw new Exception(GetMessageString("gstrMsgShopExpAccUnMapped"));
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex2.Message, "05", TextCompare: true) == 0)
			{
				throw new Exception(GetMessageString("gstrMsgCostofGoodsSoldAccUnMapped"));
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex2.Message, "06", TextCompare: true) == 0)
			{
				throw new Exception(GetMessageString("gstrMsgStockValAccUnMapped"));
			}
			throw ex2;
		}
	}

	public bool ValidateAccMapp_4Purchase(int SupplierId, int shopid, string Condition = "")
	{
		string text = string.Empty;
		string text2 = string.Empty;
		string text3 = string.Empty;
		string text4 = string.Empty;
		string text5 = string.Empty;
		string empty = string.Empty;
		try
		{
			string suppGLCode = getSuppGLCode(SupplierId);
			if (!Information.IsDBNull(global::Utility.Utility.GetSystemConfigurationValue("gl_acc_sales_tax_payable")))
			{
				text = global::Utility.Utility.GetSystemConfigurationValue("gl_acc_sales_tax_payable");
			}
			if (!Information.IsDBNull(global::Utility.Utility.GetSystemConfigurationValue("gl_acc_loading_expense")))
			{
				text2 = global::Utility.Utility.GetSystemConfigurationValue("gl_acc_loading_expense");
			}
			if (!Information.IsDBNull(global::Utility.Utility.GetSystemConfigurationValue("gl_acc_freight_expense")))
			{
				text3 = global::Utility.Utility.GetSystemConfigurationValue("gl_acc_freight_expense");
			}
			if (!Information.IsDBNull(global::Utility.Utility.GetSystemConfigurationValue("gl_acc_other_expense")))
			{
				text4 = global::Utility.Utility.GetSystemConfigurationValue("gl_acc_other_expense");
			}
			if (!Information.IsDBNull(global::Utility.Utility.GetSystemConfigurationValue("gl_acc_stock_value_account")))
			{
				text5 = global::Utility.Utility.GetSystemConfigurationValue("gl_acc_stock_value_account");
			}
			empty = funGetShopConfigValue("gl_acc_cash_in_hand", shopid);
			if (suppGLCode != null)
			{
				if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(suppGLCode, string.Empty, TextCompare: true) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(suppGLCode, "", TextCompare: true) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(suppGLCode, "0", TextCompare: true) == 0))
				{
					throw new Exception("001");
				}
				if (text != null)
				{
					if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, string.Empty, TextCompare: true) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, "", TextCompare: true) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, "0", TextCompare: true) == 0))
					{
						throw new Exception("002");
					}
					if (text2 != null)
					{
						if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text2, string.Empty, TextCompare: true) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text2, "", TextCompare: true) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text2, "0", TextCompare: true) == 0))
						{
							throw new Exception("003");
						}
						if (text3 != null)
						{
							if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text3, string.Empty, TextCompare: true) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text3, "", TextCompare: true) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text3, "0", TextCompare: true) == 0))
							{
								throw new Exception("004");
							}
							if (text4 != null)
							{
								if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text4, "", TextCompare: true) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text4, "0", TextCompare: true) == 0))
								{
									throw new Exception("005");
								}
								if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("line_item_wise_integrated"), "False", TextCompare: true) == 0)
								{
									if (text5 == null)
									{
										throw new Exception("006");
									}
									if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text5, "", TextCompare: true) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text5, "0", TextCompare: true) == 0))
									{
										throw new Exception("006");
									}
								}
								else if (funGetLineItemGL() > 0)
								{
									throw new Exception("008");
								}
								if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "", TextCompare: true) == 0)
								{
									if (empty == null)
									{
										throw new Exception("007");
									}
									if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(empty, "", TextCompare: true) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(empty, "0", TextCompare: true) == 0))
									{
										throw new Exception("007");
									}
								}
								return true;
							}
							throw new Exception("005");
						}
						throw new Exception("004");
					}
					throw new Exception("003");
				}
				throw new Exception("002");
			}
			throw new Exception("001");
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public bool ValidateSupplierAccountsMapping()
	{
		string empty = string.Empty;
		string empty2 = string.Empty;
		try
		{
			empty = funGetShopConfigValue("gl_acc_cash_in_hand", ShopId);
			empty2 = funGetShopConfigValue("gl_acc_Bank", ShopId);
			if (empty != null)
			{
				if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(empty, string.Empty, TextCompare: true) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(empty, "", TextCompare: true) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(empty, "0", TextCompare: true) == 0))
				{
					throw new Exception("0001");
				}
				if (empty2 != null)
				{
					if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(empty2, string.Empty, TextCompare: true) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(empty2, "", TextCompare: true) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(empty2, "0", TextCompare: true) == 0))
					{
						throw new Exception("0002");
					}
					return true;
				}
				throw new Exception("0002");
			}
			throw new Exception("0001");
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public bool ValidatePurchaseFixAccountsMapping()
	{
		string text = string.Empty;
		string text2 = string.Empty;
		string text3 = string.Empty;
		try
		{
			if (!Information.IsDBNull(global::Utility.Utility.GetSystemConfigurationValue("gl_acc_sales_tax_payable")))
			{
				text = global::Utility.Utility.GetSystemConfigurationValue("gl_acc_sales_tax_payable");
			}
			if (!Information.IsDBNull(global::Utility.Utility.GetSystemConfigurationValue("gl_acc_stock_value_account")))
			{
				text2 = global::Utility.Utility.GetSystemConfigurationValue("gl_acc_stock_value_account");
			}
			if (!Information.IsDBNull(global::Utility.Utility.GetSystemConfigurationValue("gl_acc_sales_tax_deducted")))
			{
				text3 = global::Utility.Utility.GetSystemConfigurationValue("gl_acc_sales_tax_deducted");
			}
			if (text3 != null && ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text3, string.Empty, TextCompare: true) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text3, "", TextCompare: true) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text3, "0", TextCompare: true) == 0)))
			{
				throw new Exception("009");
			}
			if (text != null)
			{
				if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, string.Empty, TextCompare: true) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, "", TextCompare: true) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, "0", TextCompare: true) == 0))
				{
					throw new Exception("002");
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("line_item_wise_integrated"), "False", TextCompare: true) == 0)
				{
					if (text2 == null)
					{
						throw new Exception("006");
					}
					if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text2, "", TextCompare: true) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text2, "0", TextCompare: true) == 0))
					{
						throw new Exception("006");
					}
				}
				return true;
			}
			throw new Exception("002");
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public bool ValidatePurchaseVariableAccountsMapping(int SupplierId, int shopid, bool LoadingExpense, bool FreightExpense, bool OtherExpense, SqlTransaction trans, string PurchaseType, bool ValidateAdvanceTaxSupplier = false)
	{
		string text = string.Empty;
		string text2 = string.Empty;
		string text3 = string.Empty;
		string empty = string.Empty;
		string empty2 = string.Empty;
		int num = 0;
		try
		{
			string suppGLCode = getSuppGLCode(SupplierId, trans);
			if (!Information.IsDBNull(global::Utility.Utility.GetSystemConfigurationValue("gl_acc_loading_expense")))
			{
				text = global::Utility.Utility.GetSystemConfigurationValue("gl_acc_loading_expense");
			}
			if (!Information.IsDBNull(global::Utility.Utility.GetSystemConfigurationValue("gl_acc_freight_expense")))
			{
				text2 = global::Utility.Utility.GetSystemConfigurationValue("gl_acc_freight_expense");
			}
			if (!Information.IsDBNull(global::Utility.Utility.GetSystemConfigurationValue("gl_acc_other_expense")))
			{
				text3 = global::Utility.Utility.GetSystemConfigurationValue("gl_acc_other_expense");
			}
			if (!Information.IsDBNull(global::Utility.Utility.GetSystemConfigurationValue("gl_acc_stock_value_account")))
			{
				empty = global::Utility.Utility.GetSystemConfigurationValue("gl_acc_stock_value_account");
			}
			empty2 = funGetShopConfigValue("gl_acc_cash_in_hand", shopid);
			if (ValidateAdvanceTaxSupplier)
			{
				num = funGetAdvanceTaxSupplierID(trans, SupplierId);
			}
			if (suppGLCode != null)
			{
				if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(suppGLCode, string.Empty, TextCompare: true) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(suppGLCode, "", TextCompare: true) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(suppGLCode, "0", TextCompare: true) == 0))
				{
					throw new Exception("001");
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(PurchaseType, "Purchase", TextCompare: true) == 0)
				{
					if (empty2 == null)
					{
						throw new Exception("007");
					}
					if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(empty2, "", TextCompare: true) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(empty2, "0", TextCompare: true) == 0))
					{
						throw new Exception("007");
					}
				}
				if (text != null)
				{
					if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, string.Empty, TextCompare: true) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, "", TextCompare: true) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, "0", TextCompare: true) == 0))
					{
						throw new Exception("003");
					}
					if (text2 != null)
					{
						if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text2, string.Empty, TextCompare: true) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text2, "", TextCompare: true) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text2, "0", TextCompare: true) == 0))
						{
							throw new Exception("004");
						}
						if (text3 != null)
						{
							if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text3, "", TextCompare: true) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text3, "0", TextCompare: true) == 0))
							{
								throw new Exception("005");
							}
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("line_item_wise_integrated"), "True", TextCompare: true) == 0 && funGetLineItemGL() > 0)
							{
								throw new Exception("008");
							}
							if ((num == 0 && ValidateAdvanceTaxSupplier) ? true : false)
							{
								throw new Exception("100");
							}
							return true;
						}
						throw new Exception("005");
					}
					throw new Exception("004");
				}
				throw new Exception("003");
			}
			throw new Exception("001");
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public int funGetLineItemGL()
	{
		try
		{
			string commandText = "Select Count(line_item_id) from tblDefLineItems where (gl_acc_LineItem IS NULL Or gl_acc_LineItem = '')";
			return Conversions.ToInteger(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public bool funGLShopExpenseVoucher(SqlTransaction trans)
	{
		SqlCommand sqlCommand = new SqlCommand();
		DataTable dataTable = new DataTable();
		double num = 0.0;
		double num2 = 0.0;
		string text = "";
		try
		{
			string commandText = "SELECT     tblDefAccountHeads.GL_Account_num as GL_Account_num ,tblDefShops.shop_id as shop_id, ABS(Sum(tblAccountTransactions.amount)) AS amt FROM  tblAccountTransactions INNER JOIN tblDefAccountHeads   ON tblAccountTransactions.account_id = tblDefAccountHeads.account_id  INNER JOIN  tblDefShops ON tblAccountTransactions.shop_id = tblDefShops.shop_id  WHERE (tblAccountTransactions.transaction_time between '" + Strings.Format(date1, "yyyy-MM-dd hh:mm:ss tt") + "' AND '" + Strings.Format(date2, "yyyy-MM-dd hh:mm:ss tt") + "') AND  (tblAccountTransactions.shop_id = " + Conversions.ToString(ShopId) + ")  AND (tblDefAccountHeads.account_type = 'Expense') and tblDefAccountHeads.GL_Account_num is not null and  tblDefAccountHeads.GL_Account_num<>0 GROUP BY tblDefAccountHeads.GL_Account_num ,  tblDefShops.shop_id";
			sqlCommand.CommandText = commandText;
			sqlCommand.Connection = trans.Connection;
			sqlCommand.Transaction = trans;
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(sqlCommand);
			sqlDataAdapter.Fill(dataTable);
			object[] array3;
			DataRow dataRow;
			string columnName;
			object[] array;
			bool[] array4;
			for (int i = 0; i < dataTable.Rows.Count; i = checked(i + 1))
			{
				Comments = "Shop Expense";
				strVType = "CPV";
				master_dtlCode = glCashInHand_Acc;
				text = FunReadExpenseComments(Strings.Format(date1, "yyyy-MM-dd hh:mm:ss tt"), Strings.Format(date2, "yyyy-MM-dd hh:mm:ss tt"), ShopId, ExpenseWiseMapping: true, trans, Conversions.ToString(dataTable.Rows[i]["GL_Account_num"]));
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, "", TextCompare: true) != 0)
				{
					Comments = Comments + ", " + text;
				}
				if (!funSaveVoucherMaster(trans))
				{
					return false;
				}
				dtlCode = Conversions.ToString(glCashInHand_Acc);
				Type typeFromHandle = typeof(Math);
				array = new object[2];
				object[] array2 = array;
				dataRow = dataTable.Rows[i];
				DataRow dataRow2 = dataRow;
				columnName = "amt";
				array2[0] = RuntimeHelpers.GetObjectValue(dataRow2[columnName]);
				array[1] = global::Utility.Utility.gintAmountRound;
				array3 = array;
				object[] arguments = array3;
				array4 = new bool[2] { true, true };
				object value = NewLateBinding.LateGet(null, typeFromHandle, "Round", arguments, null, null, array4);
				if (array4[0])
				{
					dataRow[columnName] = RuntimeHelpers.GetObjectValue(array3[0]);
				}
				if (array4[1])
				{
					global::Utility.Utility.gintAmountRound = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(int));
				}
				cr_Amount = Conversions.ToDouble(value);
				dr_Amount = 0.0;
				num2 = cr_Amount;
				if (!funSaveVoucherDetail(trans))
				{
					return false;
				}
				Type typeFromHandle2 = typeof(Math);
				array3 = new object[2];
				object[] array5 = array3;
				dataRow = dataTable.Rows[i];
				DataRow dataRow3 = dataRow;
				columnName = "GL_Account_num";
				array5[0] = RuntimeHelpers.GetObjectValue(dataRow3[columnName]);
				array3[1] = global::Utility.Utility.gintAmountRound;
				array = array3;
				object[] arguments2 = array;
				array4 = new bool[2] { true, true };
				object obj = NewLateBinding.LateGet(null, typeFromHandle2, "Round", arguments2, null, null, array4);
				if (array4[0])
				{
					dataRow[columnName] = RuntimeHelpers.GetObjectValue(array[0]);
				}
				if (array4[1])
				{
					global::Utility.Utility.gintAmountRound = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[1]), typeof(int));
				}
				dtlCode = Conversions.ToString(obj);
				cr_Amount = 0.0;
				Type typeFromHandle3 = typeof(Math);
				array3 = new object[2];
				object[] array6 = array3;
				dataRow = dataTable.Rows[i];
				DataRow dataRow4 = dataRow;
				columnName = "amt";
				array6[0] = RuntimeHelpers.GetObjectValue(dataRow4[columnName]);
				array3[1] = global::Utility.Utility.gintAmountRound;
				array = array3;
				object[] arguments3 = array;
				array4 = new bool[2] { true, true };
				object value2 = NewLateBinding.LateGet(null, typeFromHandle3, "Round", arguments3, null, null, array4);
				if (array4[0])
				{
					dataRow[columnName] = RuntimeHelpers.GetObjectValue(array[0]);
				}
				if (array4[1])
				{
					global::Utility.Utility.gintAmountRound = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[1]), typeof(int));
				}
				dr_Amount = Conversions.ToDouble(value2);
				num = dr_Amount;
				if (Math.Round(num, global::Utility.Utility.gintAmountRound) != Math.Round(num2, global::Utility.Utility.gintAmountRound))
				{
					throw new Exception("Critical failure, Voucher is unbalanced due to unspecified reason|ERROR: ON " + frmPrgBar.lblStatus.Text.ToString() + " at Shop_ID= " + ShopId);
				}
				if (!funSaveVoucherDetail(trans))
				{
					return false;
				}
			}
			dataTable = new DataTable();
			commandText = "SELECT     tblDefShops.shop_id, ABS(SUM(tblAccountTransactions.amount)) AS amt    FROM  tblAccountTransactions INNER JOIN tblDefAccountHeads  ON tblAccountTransactions.account_id = tblDefAccountHeads.account_id  INNER JOIN  tblDefShops ON tblAccountTransactions.shop_id = tblDefShops.shop_id  WHERE (tblAccountTransactions.transaction_time between '" + Strings.Format(date1, "yyyy-MM-dd hh:mm:ss tt") + "' AND '" + Strings.Format(date2, "yyyy-MM-dd hh:mm:ss tt") + "') AND  (tblAccountTransactions.shop_id = " + Conversions.ToString(ShopId) + ")  AND (tblDefAccountHeads.account_type = 'Expense')   and (tblDefAccountHeads.GL_Account_num is null or tblDefAccountHeads.GL_Account_num=0)  GROUP BY tblDefShops.shop_id,tblDefAccountHeads.GL_Account_num";
			sqlCommand.CommandText = commandText;
			sqlCommand.Connection = trans.Connection;
			sqlCommand.Transaction = trans;
			sqlDataAdapter = new SqlDataAdapter(sqlCommand);
			sqlDataAdapter.Fill(dataTable);
			if (dataTable.Rows.Count == 0)
			{
				return true;
			}
			Comments = "Shop Expenses";
			text = FunReadExpenseComments(Strings.Format(date1, "yyyy-MM-dd hh:mm:ss tt"), Strings.Format(date2, "yyyy-MM-dd hh:mm:ss tt"), ShopId, ExpenseWiseMapping: false, trans, "");
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, "", TextCompare: true) != 0)
			{
				Comments = Comments + ", " + text;
			}
			strVType = "CPV";
			master_dtlCode = glCashInHand_Acc;
			if (!funSaveVoucherMaster(trans))
			{
				return false;
			}
			dtlCode = Conversions.ToString(glCashInHand_Acc);
			Type typeFromHandle4 = typeof(Math);
			array3 = new object[2];
			object[] array7 = array3;
			dataRow = dataTable.Rows[0];
			DataRow dataRow5 = dataRow;
			columnName = "amt";
			array7[0] = RuntimeHelpers.GetObjectValue(dataRow5[columnName]);
			array3[1] = global::Utility.Utility.gintAmountRound;
			array = array3;
			object[] arguments4 = array;
			array4 = new bool[2] { true, true };
			object value3 = NewLateBinding.LateGet(null, typeFromHandle4, "Round", arguments4, null, null, array4);
			if (array4[0])
			{
				dataRow[columnName] = RuntimeHelpers.GetObjectValue(array[0]);
			}
			if (array4[1])
			{
				global::Utility.Utility.gintAmountRound = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[1]), typeof(int));
			}
			cr_Amount = Conversions.ToDouble(value3);
			dr_Amount = 0.0;
			num2 = cr_Amount;
			if (!funSaveVoucherDetail(trans))
			{
				return false;
			}
			dtlCode = Conversions.ToString(glShopExpense_Acc);
			cr_Amount = 0.0;
			Type typeFromHandle5 = typeof(Math);
			array3 = new object[2];
			object[] array8 = array3;
			dataRow = dataTable.Rows[0];
			DataRow dataRow6 = dataRow;
			columnName = "amt";
			array8[0] = RuntimeHelpers.GetObjectValue(dataRow6[columnName]);
			array3[1] = global::Utility.Utility.gintAmountRound;
			array = array3;
			object[] arguments5 = array;
			array4 = new bool[2] { true, true };
			object value4 = NewLateBinding.LateGet(null, typeFromHandle5, "Round", arguments5, null, null, array4);
			if (array4[0])
			{
				dataRow[columnName] = RuntimeHelpers.GetObjectValue(array[0]);
			}
			if (array4[1])
			{
				global::Utility.Utility.gintAmountRound = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[1]), typeof(int));
			}
			dr_Amount = Conversions.ToDouble(value4);
			num = dr_Amount;
			if (Math.Round(num, global::Utility.Utility.gintAmountRound) != Math.Round(num2, global::Utility.Utility.gintAmountRound))
			{
				throw new Exception("Critical failure, Voucher is unbalanced due to unspecified reason|ERROR: ON " + frmPrgBar.lblStatus.Text.ToString() + " at Shop_ID= " + ShopId);
			}
			if (!funSaveVoucherDetail(trans))
			{
				return false;
			}
			return true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private bool funGLCashVoucher(SqlTransaction trans)
	{
		SqlCommand sqlCommand = new SqlCommand();
		DataTable dataTable = new DataTable();
		double value = 0.0;
		double value2 = 0.0;
		try
		{
			string commandText = "SELECT     tblSales.shop_id, SUM(tblSales.Cash_amt) AS amt   FROM         tblSales INNER JOIN tblDefShops ON tblSales.shop_id = tblDefShops.shop_id LEFT OUTER JOIN tblMemberInfo ON tblSales.member_id = tblMemberInfo.member_id AND tblSales.memberShopID = tblMemberInfo.shop_id    WHERE     (tblMemberInfo.allow_credit IS NULL OR   tblMemberInfo.allow_credit = 0) AND (tblSales.sale_date  BETWEEN '" + Strings.Format(date1, "yyyy-MM-dd hh:mm:ss tt") + "' AND '" + Strings.Format(date2, "yyyy-MM-dd hh:mm:ss tt") + "') AND  (tblSales.shop_id = " + Conversions.ToString(ShopId) + ") AND ((tblSales.isCreditSale IS NULL) OR      (tblSales.isCreditSale = 0)) AND Cash_amt <> 0   GROUP BY tblSales.shop_id, tblDefShops.gl_acc_sale, tblDefShops.gl_acc_cash_in_hand ";
			sqlCommand.CommandText = commandText;
			sqlCommand.Connection = trans.Connection;
			sqlCommand.Transaction = trans;
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(sqlCommand);
			sqlDataAdapter.Fill(dataTable);
			if (dataTable.Rows.Count == 0)
			{
				return true;
			}
			Comments = "Cash Sale";
			strVType = "CRV";
			master_dtlCode = glCashInHand_Acc;
			if (!funSaveVoucherMaster(trans))
			{
				return false;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(dataTable.Rows[0]["amt"], 0, TextCompare: true))
			{
				Comments = "Cash Sale";
				dtlCode = Conversions.ToString(glSale_Acc);
				cr_Amount = Conversions.ToDouble(dataTable.Rows[0]["amt"]);
				dr_Amount = 0.0;
				value2 = cr_Amount;
			}
			else
			{
				Comments = "Cash Sale Return";
				dtlCode = Conversions.ToString(glSale_Acc);
				dr_Amount = Conversions.ToDouble(dataTable.Rows[0]["amt"]);
				cr_Amount = 0.0;
				value = dr_Amount;
			}
			if (!funSaveVoucherDetail(trans))
			{
				return false;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(dataTable.Rows[0]["amt"], 0, TextCompare: true))
			{
				Comments = "Cash Sale";
				dtlCode = Conversions.ToString(glCashInHand_Acc);
				cr_Amount = 0.0;
				dr_Amount = Conversions.ToDouble(dataTable.Rows[0]["amt"]);
				value = dr_Amount;
			}
			else
			{
				Comments = "Cash Sale Return";
				dtlCode = Conversions.ToString(glCashInHand_Acc);
				dr_Amount = 0.0;
				cr_Amount = Conversions.ToDouble(dataTable.Rows[0]["amt"]);
				value2 = cr_Amount;
			}
			if (Math.Round(value, global::Utility.Utility.gintAmountRound) != Math.Round(value2, global::Utility.Utility.gintAmountRound))
			{
				throw new Exception("Critical failure, Voucher is unbalanced due to unspecified reason|ERROR: ON " + frmPrgBar.lblStatus.Text.ToString() + " at Shop_ID= " + ShopId);
			}
			if (!funSaveVoucherDetail(trans))
			{
				return false;
			}
			return true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private bool funGLCOGSVoucher(SqlTransaction trans)
	{
		SqlCommand sqlCommand = new SqlCommand();
		DataTable dataTable = new DataTable();
		double value = 0.0;
		double num = 0.0;
		checked
		{
			try
			{
				string commandText = "SELECT     tblSales.shop_id, tblDefLineItems.line_item_id, SUM(tblSalesLineItems.qty * tblSalesLineItems.avg_Cost) AS amt,          tblDefLineItems.gl_acc_LineItem    FROM         tblSales INNER JOIN          tblDefShops ON tblSales.shop_id = tblDefShops.shop_id INNER JOIN          tblSalesLineItems ON tblSales.sale_id = tblSalesLineItems.sale_id AND tblSales.shop_id = tblSalesLineItems.shop_id INNER JOIN          tblProductItem ON tblSalesLineItems.Product_Item_ID = tblProductItem.Product_Item_ID INNER JOIN          tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN          tblDefLineItems ON tblDefProducts.line_item_id = tblDefLineItems.line_item_id    WHERE     (tblSales.sale_date BETWEEN '" + Strings.Format(date1, "yyyy-MM-dd hh:mm:ss tt") + "' AND '" + Strings.Format(date2, "yyyy-MM-dd hh:mm:ss tt") + "') AND (tblSales.shop_id = " + Conversions.ToString(ShopId) + ")    GROUP BY tblSales.shop_id, tblDefLineItems.gl_acc_LineItem, tblDefShops.gl_acc_COGS, tblDefLineItems.line_item_id";
				sqlCommand.CommandText = commandText;
				sqlCommand.Connection = trans.Connection;
				sqlCommand.Transaction = trans;
				SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(sqlCommand);
				sqlDataAdapter.Fill(dataTable);
				if (dataTable.Rows.Count == 0)
				{
					return true;
				}
				int num2 = (int)Math.Round(Conversion.Val(global::Utility.Utility.GetSystemConfigurationValue("gl_acc_stock_value_account")));
				int num3 = Conversions.ToInteger(funGetShopConfigValue("gl_acc_COGS"));
				if (num3 <= 0)
				{
					Interaction.MsgBox("GL COGS Account is invalid", MsgBoxStyle.Information);
					return false;
				}
				Comments = "COGS Expense";
				double num4 = 0.0;
				int i = 0;
				bool flag = Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("line_item_wise_integrated"), "True", TextCompare: true) == 0, 1, 0));
				if (unchecked(0 - (flag ? 1 : 0)) == 0)
				{
					strVType = "SV";
					if (!funSaveVoucherMaster(trans))
					{
						return false;
					}
					for (; i < dataTable.Rows.Count; i++)
					{
						num4 = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(num4, dataTable.Rows[i]["amt"]));
					}
					if (num2 <= 0)
					{
						Interaction.MsgBox("GL Stock Value Account is invalid", MsgBoxStyle.Information);
						return false;
					}
					if (num4 > 0.0)
					{
						dtlCode = Conversions.ToString(num2);
						cr_Amount = Math.Round(num4, global::Utility.Utility.gintAmountRound);
						dr_Amount = 0.0;
						num = cr_Amount;
					}
					else
					{
						dtlCode = Conversions.ToString(num2);
						dr_Amount = Math.Round(num4, global::Utility.Utility.gintAmountRound);
						cr_Amount = 0.0;
						value = dr_Amount;
					}
					if ((((cr_Amount == 0.0) & (dr_Amount != 0.0)) && dr_Amount < 0.0) ? true : false)
					{
						dr_Amount *= -1.0;
					}
					else if ((((dr_Amount == 0.0) & (cr_Amount != 0.0)) && cr_Amount < 0.0) ? true : false)
					{
						cr_Amount *= -1.0;
					}
					if (!funSaveVoucherDetail(trans))
					{
						return false;
					}
					if (num4 > 0.0)
					{
						dtlCode = Conversions.ToString(num3);
						cr_Amount = 0.0;
						dr_Amount = Math.Round(num4, global::Utility.Utility.gintAmountRound);
						value = dr_Amount;
					}
					else
					{
						dtlCode = Conversions.ToString(num3);
						dr_Amount = 0.0;
						cr_Amount = num4;
						num = cr_Amount;
					}
					if (Math.Round(value, global::Utility.Utility.gintAmountRound) != Math.Round(num, global::Utility.Utility.gintAmountRound))
					{
						throw new Exception("Critical failure, Voucher is unbalanced due to unspecified reason|ERROR: ON " + frmPrgBar.lblStatus.Text.ToString() + " at Shop_ID= " + ShopId);
					}
					if ((((cr_Amount == 0.0) & (dr_Amount != 0.0)) && dr_Amount < 0.0) ? true : false)
					{
						dr_Amount *= -1.0;
					}
					else if ((((dr_Amount == 0.0) & (cr_Amount != 0.0)) && cr_Amount < 0.0) ? true : false)
					{
						cr_Amount *= -1.0;
					}
					if (!funSaveVoucherDetail(trans))
					{
						return false;
					}
				}
				else
				{
					strVType = "SV";
					if (!funSaveVoucherMaster(trans))
					{
						return false;
					}
					double num5 = 0.0;
					for (; i < dataTable.Rows.Count; i++)
					{
						if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectLessEqual(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable.Rows[i]["gl_acc_LineItem"])), 0, 1), 0, TextCompare: true))
						{
							Interaction.MsgBox("GL Line Item Account is not mapped", MsgBoxStyle.Information);
							return false;
						}
						dtlCode = Conversions.ToString(dataTable.Rows[i]["gl_acc_LineItem"]);
						Type typeFromHandle = typeof(Math);
						object[] array = new object[2];
						object[] array2 = array;
						DataRow dataRow = dataTable.Rows[i];
						DataRow dataRow2 = dataRow;
						string columnName = "amt";
						array2[0] = RuntimeHelpers.GetObjectValue(dataRow2[columnName]);
						array[1] = global::Utility.Utility.gintAmountRound;
						object[] array3 = array;
						object[] arguments = array3;
						bool[] array4 = new bool[2] { true, true };
						object value2 = NewLateBinding.LateGet(null, typeFromHandle, "Round", arguments, null, null, array4);
						if (array4[0])
						{
							dataRow[columnName] = RuntimeHelpers.GetObjectValue(array3[0]);
						}
						if (array4[1])
						{
							global::Utility.Utility.gintAmountRound = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(int));
						}
						cr_Amount = Conversions.ToDouble(value2);
						dr_Amount = 0.0;
						num += cr_Amount;
						if ((((cr_Amount == 0.0) & (dr_Amount != 0.0)) && dr_Amount < 0.0) ? true : false)
						{
							cr_Amount = dr_Amount * -1.0;
							dr_Amount = 0.0;
						}
						else if ((((dr_Amount == 0.0) & (cr_Amount != 0.0)) && cr_Amount < 0.0) ? true : false)
						{
							dr_Amount = cr_Amount * -1.0;
							cr_Amount = 0.0;
						}
						if (!funSaveVoucherDetail(trans))
						{
							return false;
						}
						object left = num5;
						Type typeFromHandle2 = typeof(Math);
						array3 = new object[2];
						object[] array5 = array3;
						dataRow = dataTable.Rows[i];
						DataRow dataRow3 = dataRow;
						columnName = "amt";
						array5[0] = RuntimeHelpers.GetObjectValue(dataRow3[columnName]);
						array3[1] = global::Utility.Utility.gintAmountRound;
						array = array3;
						object[] arguments2 = array;
						array4 = new bool[2] { true, true };
						object right = NewLateBinding.LateGet(null, typeFromHandle2, "Round", arguments2, null, null, array4);
						if (array4[0])
						{
							dataRow[columnName] = RuntimeHelpers.GetObjectValue(array[0]);
						}
						if (array4[1])
						{
							global::Utility.Utility.gintAmountRound = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[1]), typeof(int));
						}
						num5 = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(left, right));
					}
					dtlCode = Conversions.ToString(num3);
					cr_Amount = 0.0;
					dr_Amount = num5;
					value = dr_Amount;
					if (Math.Round(value, global::Utility.Utility.gintAmountRound) != Math.Round(num, global::Utility.Utility.gintAmountRound))
					{
						throw new Exception("Critical failure, Voucher is unbalanced due to unspecified reason|ERROR: ON " + frmPrgBar.lblStatus.Text.ToString() + " at Shop_ID= " + ShopId);
					}
					if ((((cr_Amount == 0.0) & (dr_Amount != 0.0)) && dr_Amount < 0.0) ? true : false)
					{
						cr_Amount = dr_Amount * -1.0;
						dr_Amount = 0.0;
					}
					else if ((((dr_Amount == 0.0) & (cr_Amount != 0.0)) && cr_Amount < 0.0) ? true : false)
					{
						dr_Amount = cr_Amount * -1.0;
						cr_Amount = 0.0;
					}
					if (!funSaveVoucherDetail(trans))
					{
						return false;
					}
				}
				return true;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
		}
	}

	private bool funGLCreditCardVoucher(SqlTransaction trans)
	{
		SqlCommand sqlCommand = new SqlCommand();
		DataTable dataTable = new DataTable();
		int num = 0;
		double value = 0.0;
		double value2 = 0.0;
		checked
		{
			try
			{
				string commandText = "SELECT     tblSales.shop_id, SUM(tblSales.Card_amt) AS amt,tblSales.credit_card_id as credit_card_id     FROM         tblSales INNER JOIN tblDefShops ON tblSales.shop_id = tblDefShops.shop_id LEFT OUTER JOIN tblMemberInfo ON tblSales.member_id = tblMemberInfo.member_id AND tblSales.memberShopID = tblMemberInfo.shop_id    WHERE     (tblMemberInfo.allow_credit IS NULL OR          tblMemberInfo.allow_credit = 0) AND ( tblSales.sale_date BETWEEN '" + Strings.Format(date1, "yyyy-MM-dd hh:mm:ss tt") + "' AND '" + Strings.Format(date2, "yyyy-MM-dd hh:mm:ss tt") + "') AND          (tblSales.shop_id = " + Conversions.ToString(ShopId) + ") AND (tblSales.isCreditSale IS NULL OR          tblSales.isCreditSale = 0) AND Card_amt <> 0    GROUP BY tblSales.shop_id, tblDefShops.gl_acc_sale, tblDefShops.gl_acc_cr_card_rec,tblSales.credit_card_id ";
				sqlCommand.CommandText = commandText;
				sqlCommand.Connection = trans.Connection;
				sqlCommand.Transaction = trans;
				SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(sqlCommand);
				sqlDataAdapter.Fill(dataTable);
				if (dataTable.Rows.Count == 0)
				{
					return true;
				}
				int num2 = glCreditCard_Acc;
				strVType = "SV";
				Comments = " Credit Card Sale";
				for (int i = 0; i < dataTable.Rows.Count; i++)
				{
					if (!funSaveVoucherMaster(trans))
					{
						return false;
					}
					int num3 = ((!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable.Rows[i]["credit_card_id"]))) ? ((int)Convert.ToInt64(RuntimeHelpers.GetObjectValue(dataTable.Rows[i]["credit_card_id"]))) : 0);
					num = ReadCredCard(num3, ShopId);
					if (num > 0)
					{
						glCreditCard_Acc = num;
					}
					else
					{
						glCreditCard_Acc = num2;
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(dataTable.Rows[i]["amt"], 0, TextCompare: true))
					{
						dtlCode = Conversions.ToString(glCreditCard_Acc);
						cr_Amount = 0.0;
						dr_Amount = Conversions.ToDouble(dataTable.Rows[i]["amt"]);
						value = dr_Amount;
					}
					else
					{
						dtlCode = Conversions.ToString(glCreditCard_Acc);
						dr_Amount = 0.0;
						cr_Amount = Conversions.ToDouble(dataTable.Rows[i]["amt"]);
						value2 = cr_Amount;
					}
					if (!funSaveVoucherDetail(trans))
					{
						return false;
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(dataTable.Rows[i]["amt"], 0, TextCompare: true))
					{
						dtlCode = Conversions.ToString(glSale_Acc);
						cr_Amount = Conversions.ToDouble(dataTable.Rows[i]["amt"]);
						dr_Amount = 0.0;
						value2 = cr_Amount;
					}
					else
					{
						dtlCode = Conversions.ToString(glSale_Acc);
						dr_Amount = Conversions.ToDouble(dataTable.Rows[i]["amt"]);
						cr_Amount = 0.0;
						value = dr_Amount;
					}
					if (Math.Round(value, global::Utility.Utility.gintAmountRound) != Math.Round(value2, global::Utility.Utility.gintAmountRound))
					{
						throw new Exception("Critical failure, Voucher is unbalanced due to unspecified reason|ERROR: ON " + frmPrgBar.lblStatus.Text.ToString() + " at Shop_ID= " + ShopId);
					}
					if (!funSaveVoucherDetail(trans))
					{
						return false;
					}
				}
				glCreditCard_Acc = num2;
				return true;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
		}
	}

	private bool funGLCashCustVoucher(SqlTransaction trans)
	{
		DataTable dataTable = new DataTable();
		SqlCommand sqlCommand = new SqlCommand();
		DataTable dataTable2 = new DataTable();
		double value = 0.0;
		double value2 = 0.0;
		checked
		{
			try
			{
				string commandText = "SELECT      dbo.tblSales.shop_id, dbo.tblMemberInfo.member_no, SUM(dbo.tblSales.Cash_amt)AS amt, dbo.tblMemberInfo.gl_acc_member    FROM         tblSales INNER JOIN tblDefShops ON tblSales.shop_id = tblDefShops.shop_id LEFT OUTER JOIN tblMemberInfo ON tblSales.member_id = tblMemberInfo.member_id AND tblSales.memberShopID = tblMemberInfo.shop_id    WHERE     (dbo.tblMemberInfo.allow_credit = 1) AND (dbo.tblSales.sale_date BETWEEN '" + Strings.Format(date1, "yyyy-MM-dd hh:mm:ss tt") + "' AND '" + Strings.Format(date2, "yyyy-MM-dd hh:mm:ss tt") + "') AND          (dbo.tblSales.shop_id = " + Conversions.ToString(ShopId) + ") And ((dbo.tblSales.isCreditSale IS NULL OR                          dbo.tblSales.isCreditSale = 0)  ) AND Cash_amt <> 0   GROUP BY dbo.tblSales.shop_id, dbo.tblMemberInfo.member_no, dbo.tblDefShops.gl_acc_sale, dbo.tblDefShops.gl_acc_cash_in_hand,                          dbo.tblMemberInfo.gl_acc_member ";
				sqlCommand.CommandText = commandText;
				sqlCommand.Connection = trans.Connection;
				sqlCommand.Transaction = trans;
				SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(sqlCommand);
				sqlDataAdapter.Fill(dataTable);
				if (dataTable.Rows.Count == 0)
				{
					return true;
				}
				Comments = "Cash Sale to Customer";
				double num = 0.0;
				for (int i = 0; i < dataTable.Rows.Count; i++)
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectLessEqual(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable.Rows[i]["gl_acc_member"])), 0, 1), 0, TextCompare: true))
					{
						Interaction.MsgBox("GL Customer Account is invalid", MsgBoxStyle.Information);
						return false;
					}
					strVType = "SV";
					if (!funSaveVoucherMaster(trans))
					{
						return false;
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(dataTable.Rows[i]["amt"], 0, TextCompare: true))
					{
						dtlCode = Conversions.ToString(dataTable.Rows[i]["gl_acc_member"]);
						cr_Amount = 0.0;
						dr_Amount = Conversions.ToDouble(dataTable.Rows[i]["amt"]);
						value = dr_Amount;
					}
					else
					{
						dtlCode = Conversions.ToString(dataTable.Rows[i]["gl_acc_member"]);
						dr_Amount = 0.0;
						cr_Amount = Conversions.ToDouble(dataTable.Rows[i]["amt"]);
						value2 = cr_Amount;
					}
					if (!funSaveVoucherDetail(trans))
					{
						return false;
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(dataTable.Rows[i]["amt"], 0, TextCompare: true))
					{
						dtlCode = Conversions.ToString(glSale_Acc);
						cr_Amount = Conversions.ToDouble(dataTable.Rows[i]["amt"]);
						dr_Amount = 0.0;
						value2 = cr_Amount;
					}
					else
					{
						dtlCode = Conversions.ToString(glSale_Acc);
						dr_Amount = Conversions.ToDouble(dataTable.Rows[i]["amt"]);
						cr_Amount = 0.0;
						value = dr_Amount;
					}
					if (Math.Round(value, global::Utility.Utility.gintAmountRound) != Math.Round(value2, global::Utility.Utility.gintAmountRound))
					{
						throw new Exception("Critical failure, Voucher is unbalanced due to unspecified reason|ERROR: ON " + frmPrgBar.lblStatus.Text.ToString() + " at Shop_ID= " + ShopId);
					}
					if (!funSaveVoucherDetail(trans))
					{
						return false;
					}
				}
				for (int i = 0; i < dataTable.Rows.Count; i++)
				{
					strVType = "CRV";
					master_dtlCode = glCashInHand_Acc;
					if (!funSaveVoucherMaster(trans))
					{
						return false;
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(dataTable.Rows[i]["amt"], 0, TextCompare: true))
					{
						dtlCode = Conversions.ToString(glCashInHand_Acc);
						cr_Amount = 0.0;
						dr_Amount = Conversions.ToDouble(dataTable.Rows[i]["amt"]);
						value = dr_Amount;
					}
					else
					{
						dtlCode = Conversions.ToString(glCashInHand_Acc);
						dr_Amount = 0.0;
						cr_Amount = Conversions.ToDouble(dataTable.Rows[i]["amt"]);
						value2 = cr_Amount;
					}
					if (!funSaveVoucherDetail(trans))
					{
						return false;
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(dataTable.Rows[i]["amt"], 0, TextCompare: true))
					{
						dtlCode = Conversions.ToString(dataTable.Rows[i]["gl_acc_member"]);
						cr_Amount = Conversions.ToDouble(dataTable.Rows[i]["amt"]);
						dr_Amount = 0.0;
						value2 = cr_Amount;
					}
					else
					{
						dtlCode = Conversions.ToString(dataTable.Rows[i]["gl_acc_member"]);
						dr_Amount = Conversions.ToDouble(dataTable.Rows[i]["amt"]);
						cr_Amount = 0.0;
						value = dr_Amount;
					}
					if (Math.Round(value, global::Utility.Utility.gintAmountRound) != Math.Round(value2, global::Utility.Utility.gintAmountRound))
					{
						throw new Exception("Critical failure, Voucher is unbalanced due to unspecified reason|ERROR: ON " + frmPrgBar.lblStatus.Text.ToString() + " at Shop_ID= " + ShopId);
					}
					if (!funSaveVoucherDetail(trans))
					{
						return false;
					}
				}
				return true;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
		}
	}

	private bool funGLCashReceiptVoucher(SqlTransaction trans)
	{
		SqlCommand sqlCommand = new SqlCommand();
		DataTable dataTable = new DataTable();
		double value = 0.0;
		double value2 = 0.0;
		checked
		{
			try
			{
				string commandText = "SELECT     tblDefShops.shop_id, tblMemberInfo.member_no,                   Case when tblMemberReceipts.payment_type_id=1 then SUM(CASE WHEN tblMemberReceipts.transaction_type = 'CustPayment' THEN - tblMemberReceipts.amount Else tblMemberReceipts.Amount End) Else SUM(CASE WHEN tblMemberReceipts.transaction_type = 'CustPayment' THEN - tblMemberReceipts.Cash_Amount Else tblMemberReceipts.Cash_Amount End) End                    AS amt, tblMemberInfo.gl_acc_member, tblMemberReceipts.member_id   FROM         tblMemberReceipts INNER JOIN tblDefShops ON tblMemberReceipts.shop_id = tblDefShops.shop_id INNER JOIN tblMemberInfo ON tblMemberReceipts.member_id = tblMemberInfo.member_id AND tblMemberReceipts.MemberShop_ID = tblMemberInfo.shop_id    WHERE     (tblMemberReceipts.payment_type_id = 1 or tblMemberReceipts.payment_type_id = 4) AND (tblDefShops.shop_id = " + Conversions.ToString(ShopId) + " ) AND (tblMemberReceipts.transaction_time BETWEEN '" + Strings.Format(date1, "yyyy-MM-dd hh:mm:ss tt") + "' AND          '" + Strings.Format(date2, "yyyy-MM-dd hh:mm:ss tt") + "')    GROUP BY tblDefShops.shop_id, tblMemberInfo.member_no, tblMemberInfo.gl_acc_member, tblDefShops.gl_acc_cash_in_hand, tblMemberReceipts.member_id, tblMemberReceipts.payment_type_id ";
				sqlCommand.CommandText = commandText;
				sqlCommand.Connection = trans.Connection;
				sqlCommand.Transaction = trans;
				SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(sqlCommand);
				sqlDataAdapter.Fill(dataTable);
				if (dataTable.Rows.Count == 0)
				{
					return true;
				}
				double num = 0.0;
				for (int i = 0; i < dataTable.Rows.Count; i++)
				{
					Comments = "Net Cash Rec/Pay to Customer";
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectLessEqual(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable.Rows[i]["gl_acc_member"])), 0, 1), 0, TextCompare: true))
					{
						Interaction.MsgBox("GL Customer Account is invalid", MsgBoxStyle.Information);
						return false;
					}
					commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat("Select Top(1) isnull(tblMemberReceipts.comments,'')  FROM         tblMemberReceipts  WHERE     (tblMemberReceipts.payment_type_id = 1 or tblMemberReceipts.payment_type_id = 4) AND (tblMemberReceipts.shop_id = " + Conversions.ToString(ShopId), " ) AND (tblMemberReceipts.member_id = "), dataTable.Rows[i]["member_id"]), " ) AND (tblMemberReceipts.transaction_time BETWEEN '"), Strings.Format(date1, "yyyy-MM-dd hh:mm:ss tt")), "' AND '"), Strings.Format(date2, "yyyy-MM-dd hh:mm:ss tt")), "') "));
					SqlCommand sqlCommand2 = new SqlCommand(commandText, trans.Connection);
					sqlCommand2.Transaction = trans;
					string text = Conversions.ToString(sqlCommand2.ExecuteScalar());
					if ((text != null && text.Contains("- AdvanceOrder -")) ? true : false)
					{
						Comments = Comments + " (Advance Order #: " + text.Substring(text.LastIndexOf("-") + 1) + ")";
					}
					strVType = "CRV";
					master_dtlCode = glCashInHand_Acc;
					if (!funSaveVoucherMaster(trans))
					{
						return false;
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(dataTable.Rows[i]["amt"], 0, TextCompare: true))
					{
						dtlCode = Conversions.ToString(dataTable.Rows[i]["gl_acc_member"]);
						Type typeFromHandle = typeof(Math);
						object[] array = new object[2];
						object[] array2 = array;
						DataRow dataRow = dataTable.Rows[i];
						DataRow dataRow2 = dataRow;
						string columnName = "amt";
						array2[0] = RuntimeHelpers.GetObjectValue(dataRow2[columnName]);
						array[1] = global::Utility.Utility.gintAmountRound;
						object[] array3 = array;
						object[] arguments = array3;
						bool[] array4 = new bool[2] { true, true };
						object value3 = NewLateBinding.LateGet(null, typeFromHandle, "Round", arguments, null, null, array4);
						if (array4[0])
						{
							dataRow[columnName] = RuntimeHelpers.GetObjectValue(array3[0]);
						}
						if (array4[1])
						{
							global::Utility.Utility.gintAmountRound = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(int));
						}
						cr_Amount = Conversions.ToDouble(value3);
						dr_Amount = 0.0;
						value2 = cr_Amount;
					}
					else
					{
						dtlCode = Conversions.ToString(dataTable.Rows[i]["gl_acc_member"]);
						Type typeFromHandle2 = typeof(Math);
						object[] array3 = new object[2];
						object[] array5 = array3;
						DataRow dataRow = dataTable.Rows[i];
						DataRow dataRow3 = dataRow;
						string columnName = "amt";
						array5[0] = RuntimeHelpers.GetObjectValue(dataRow3[columnName]);
						array3[1] = global::Utility.Utility.gintAmountRound;
						object[] array = array3;
						object[] arguments2 = array;
						bool[] array4 = new bool[2] { true, true };
						object value4 = NewLateBinding.LateGet(null, typeFromHandle2, "Round", arguments2, null, null, array4);
						if (array4[0])
						{
							dataRow[columnName] = RuntimeHelpers.GetObjectValue(array[0]);
						}
						if (array4[1])
						{
							global::Utility.Utility.gintAmountRound = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[1]), typeof(int));
						}
						dr_Amount = Conversions.ToDouble(value4);
						cr_Amount = 0.0;
						value = dr_Amount;
					}
					if (!funSaveVoucherDetail(trans))
					{
						return false;
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(dataTable.Rows[i]["amt"], 0, TextCompare: true))
					{
						dtlCode = Conversions.ToString(glCashInHand_Acc);
						cr_Amount = 0.0;
						Type typeFromHandle3 = typeof(Math);
						object[] array3 = new object[2];
						object[] array6 = array3;
						DataRow dataRow = dataTable.Rows[i];
						DataRow dataRow4 = dataRow;
						string columnName = "amt";
						array6[0] = RuntimeHelpers.GetObjectValue(dataRow4[columnName]);
						array3[1] = global::Utility.Utility.gintAmountRound;
						object[] array = array3;
						object[] arguments3 = array;
						bool[] array4 = new bool[2] { true, true };
						object value5 = NewLateBinding.LateGet(null, typeFromHandle3, "Round", arguments3, null, null, array4);
						if (array4[0])
						{
							dataRow[columnName] = RuntimeHelpers.GetObjectValue(array[0]);
						}
						if (array4[1])
						{
							global::Utility.Utility.gintAmountRound = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[1]), typeof(int));
						}
						dr_Amount = Conversions.ToDouble(value5);
						value = dr_Amount;
					}
					else
					{
						dtlCode = Conversions.ToString(glCashInHand_Acc);
						dr_Amount = 0.0;
						Type typeFromHandle4 = typeof(Math);
						object[] array3 = new object[2];
						object[] array7 = array3;
						DataRow dataRow = dataTable.Rows[i];
						DataRow dataRow5 = dataRow;
						string columnName = "amt";
						array7[0] = RuntimeHelpers.GetObjectValue(dataRow5[columnName]);
						array3[1] = global::Utility.Utility.gintAmountRound;
						object[] array = array3;
						object[] arguments4 = array;
						bool[] array4 = new bool[2] { true, true };
						object value6 = NewLateBinding.LateGet(null, typeFromHandle4, "Round", arguments4, null, null, array4);
						if (array4[0])
						{
							dataRow[columnName] = RuntimeHelpers.GetObjectValue(array[0]);
						}
						if (array4[1])
						{
							global::Utility.Utility.gintAmountRound = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[1]), typeof(int));
						}
						cr_Amount = Conversions.ToDouble(value6);
						value2 = cr_Amount;
					}
					if (Math.Round(value, global::Utility.Utility.gintAmountRound) != Math.Round(value2, global::Utility.Utility.gintAmountRound))
					{
						throw new Exception("Critical failure, Voucher is unbalanced due to unspecified reason|ERROR: ON " + frmPrgBar.lblStatus.Text.ToString() + " at Shop_ID= " + ShopId);
					}
					if (!funSaveVoucherDetail(trans))
					{
						return false;
					}
				}
				return true;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
		}
	}

	private bool funGLCrCardRecVoucher(SqlTransaction trans)
	{
		SqlCommand sqlCommand = new SqlCommand();
		DataTable dataTable = new DataTable();
		int num = 0;
		double value = 0.0;
		double value2 = 0.0;
		checked
		{
			try
			{
				string commandText = "SELECT     tblDefShops.shop_id, tblMemberInfo.member_no,  case when tblMemberReceipts.payment_type_id = 2 then SUM(CASE WHEN tblMemberReceipts.transaction_type = 'CustPayment' THEN - tblMemberReceipts.amount ELSE tblMemberReceipts.Amount END) when tblMemberReceipts.payment_type_id = 4 then SUM(CASE WHEN tblMemberReceipts.transaction_type = 'CustPayment' THEN - tblCashTenders.TenderAmount ELSE tblCashTenders.TenderAmount END) End  AS amt, tblMemberInfo.gl_acc_member, tblMemberReceipts.CreditCard_ID,tblMemberReceipts.member_id  FROM tblMemberReceipts INNER JOIN  tblDefShops ON tblMemberReceipts.shop_id = tblDefShops.shop_id INNER JOIN  tblMemberInfo ON tblMemberReceipts.member_id = tblMemberInfo.member_id AND   tblMemberReceipts.MemberShop_ID = tblMemberInfo.shop_id left join tblCashTenders on tblMemberReceipts.member_receipt_id=tblCashTenders.TransId and tblCashTenders.ShopId=tblMemberReceipts.MemberShop_ID AND tblCashTenders.formName <>'CustomerAdvanceOrder' WHERE  (tblMemberReceipts.payment_type_id = 4 or tblMemberReceipts.payment_type_id = 2) AND  (tblDefShops.shop_id = " + Conversions.ToString(ShopId) + ")  AND (tblMemberReceipts.transaction_time BETWEEN '" + Strings.Format(date1, "yyyy-MM-dd hh:mm:ss tt") + "' AND   '" + Strings.Format(date2, "yyyy-MM-dd hh:mm:ss tt") + "')  GROUP BY tblDefShops.shop_id, tblMemberInfo.member_no, tblMemberInfo.gl_acc_member, tblDefShops.gl_acc_cr_card_rec, tblMemberReceipts.CreditCard_ID, tblMemberReceipts.member_id , tblMemberReceipts.payment_type_id";
				sqlCommand.CommandText = commandText;
				sqlCommand.Connection = trans.Connection;
				sqlCommand.Transaction = trans;
				SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(sqlCommand);
				sqlDataAdapter.Fill(dataTable);
				if (dataTable.Rows.Count == 0)
				{
					return true;
				}
				int num2 = glCreditCard_Acc;
				double num3 = 0.0;
				int num4 = default(int);
				for (int i = 0; i < dataTable.Rows.Count; i++)
				{
					Comments = "Cash Received from Customer by Credit Card";
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectLessEqual(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable.Rows[i]["gl_acc_member"])), 0, 1), 0, TextCompare: true))
					{
						Interaction.MsgBox("GL Customer Account is invalid", MsgBoxStyle.Information);
						return false;
					}
					commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat("Select Top(1) isnull(tblMemberReceipts.comments,'')  FROM         tblMemberReceipts  WHERE     (tblMemberReceipts.payment_type_id = 2 or tblMemberReceipts.payment_type_id = 4) AND (tblMemberReceipts.shop_id = " + Conversions.ToString(ShopId), " ) AND (tblMemberReceipts.member_id = "), dataTable.Rows[i]["member_id"]), " ) AND (tblMemberReceipts.transaction_time BETWEEN '"), Strings.Format(date1, "yyyy-MM-dd hh:mm:ss tt")), "' AND '"), Strings.Format(date2, "yyyy-MM-dd hh:mm:ss tt")), "') "));
					SqlCommand sqlCommand2 = new SqlCommand(commandText, trans.Connection);
					sqlCommand2.Transaction = trans;
					string text = Conversions.ToString(sqlCommand2.ExecuteScalar());
					if ((text != null && text.Contains("- AdvanceOrder -")) ? true : false)
					{
						Comments = Comments + " (Advance Order #: " + text.Substring(text.LastIndexOf("-") + 1) + ")";
					}
					strVType = "SV";
					if (!funSaveVoucherMaster(trans))
					{
						return false;
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(dataTable.Rows[i]["amt"], 0, TextCompare: true))
					{
						dtlCode = Conversions.ToString(dataTable.Rows[i]["gl_acc_member"]);
						Type typeFromHandle = typeof(Math);
						object[] array = new object[2];
						object[] array2 = array;
						DataRow dataRow = dataTable.Rows[i];
						DataRow dataRow2 = dataRow;
						string columnName = "amt";
						array2[0] = RuntimeHelpers.GetObjectValue(dataRow2[columnName]);
						array[1] = global::Utility.Utility.gintAmountRound;
						object[] array3 = array;
						object[] arguments = array3;
						bool[] array4 = new bool[2] { true, true };
						object value3 = NewLateBinding.LateGet(null, typeFromHandle, "Round", arguments, null, null, array4);
						if (array4[0])
						{
							dataRow[columnName] = RuntimeHelpers.GetObjectValue(array3[0]);
						}
						if (array4[1])
						{
							global::Utility.Utility.gintAmountRound = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(int));
						}
						cr_Amount = Conversions.ToDouble(value3);
						dr_Amount = 0.0;
						value2 = cr_Amount;
					}
					else
					{
						dtlCode = Conversions.ToString(dataTable.Rows[i]["gl_acc_member"]);
						Type typeFromHandle2 = typeof(Math);
						object[] array3 = new object[2];
						object[] array5 = array3;
						DataRow dataRow = dataTable.Rows[i];
						DataRow dataRow3 = dataRow;
						string columnName = "amt";
						array5[0] = RuntimeHelpers.GetObjectValue(dataRow3[columnName]);
						array3[1] = global::Utility.Utility.gintAmountRound;
						object[] array = array3;
						object[] arguments2 = array;
						bool[] array4 = new bool[2] { true, true };
						object value4 = NewLateBinding.LateGet(null, typeFromHandle2, "Round", arguments2, null, null, array4);
						if (array4[0])
						{
							dataRow[columnName] = RuntimeHelpers.GetObjectValue(array[0]);
						}
						if (array4[1])
						{
							global::Utility.Utility.gintAmountRound = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[1]), typeof(int));
						}
						dr_Amount = Conversions.ToDouble(value4);
						cr_Amount = 0.0;
						value = dr_Amount;
					}
					if (!funSaveVoucherDetail(trans))
					{
						return false;
					}
					if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable.Rows[i]["CreditCard_ID"])))
					{
						num4 = Conversions.ToInteger(dataTable.Rows[i]["CreditCard_ID"]);
					}
					num = ReadCredCard(num4, ShopId);
					if (num > 0)
					{
						glCreditCard_Acc = num;
					}
					else
					{
						glCreditCard_Acc = num2;
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(dataTable.Rows[i]["amt"], 0, TextCompare: true))
					{
						dtlCode = Conversions.ToString(glCreditCard_Acc);
						cr_Amount = 0.0;
						Type typeFromHandle3 = typeof(Math);
						object[] array3 = new object[2];
						object[] array6 = array3;
						DataRow dataRow = dataTable.Rows[i];
						DataRow dataRow4 = dataRow;
						string columnName = "amt";
						array6[0] = RuntimeHelpers.GetObjectValue(dataRow4[columnName]);
						array3[1] = global::Utility.Utility.gintAmountRound;
						object[] array = array3;
						object[] arguments3 = array;
						bool[] array4 = new bool[2] { true, true };
						object value5 = NewLateBinding.LateGet(null, typeFromHandle3, "Round", arguments3, null, null, array4);
						if (array4[0])
						{
							dataRow[columnName] = RuntimeHelpers.GetObjectValue(array[0]);
						}
						if (array4[1])
						{
							global::Utility.Utility.gintAmountRound = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[1]), typeof(int));
						}
						dr_Amount = Conversions.ToDouble(value5);
						value = dr_Amount;
					}
					else
					{
						dtlCode = Conversions.ToString(glCreditCard_Acc);
						dr_Amount = 0.0;
						Type typeFromHandle4 = typeof(Math);
						object[] array3 = new object[2];
						object[] array7 = array3;
						DataRow dataRow = dataTable.Rows[i];
						DataRow dataRow5 = dataRow;
						string columnName = "amt";
						array7[0] = RuntimeHelpers.GetObjectValue(dataRow5[columnName]);
						array3[1] = global::Utility.Utility.gintAmountRound;
						object[] array = array3;
						object[] arguments4 = array;
						bool[] array4 = new bool[2] { true, true };
						object value6 = NewLateBinding.LateGet(null, typeFromHandle4, "Round", arguments4, null, null, array4);
						if (array4[0])
						{
							dataRow[columnName] = RuntimeHelpers.GetObjectValue(array[0]);
						}
						if (array4[1])
						{
							global::Utility.Utility.gintAmountRound = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[1]), typeof(int));
						}
						cr_Amount = Conversions.ToDouble(value6);
						value2 = cr_Amount;
					}
					if (Math.Round(value, global::Utility.Utility.gintAmountRound) != Math.Round(value2, global::Utility.Utility.gintAmountRound))
					{
						throw new Exception("Critical failure, Voucher is unbalanced due to unspecified reason|ERROR: ON " + frmPrgBar.lblStatus.Text.ToString() + " at Shop_ID= " + ShopId);
					}
					if (!funSaveVoucherDetail(trans))
					{
						return false;
					}
				}
				glCreditCard_Acc = num2;
				return true;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
		}
	}

	private bool funGLCreditCardCustVoucher(SqlTransaction trans)
	{
		SqlCommand sqlCommand = new SqlCommand();
		DataTable dataTable = new DataTable();
		int num = 0;
		double value = 0.0;
		double value2 = 0.0;
		checked
		{
			try
			{
				dataTable = new DataTable();
				string commandText = " SELECT  dbo.tblSales.shop_id, dbo.tblMemberInfo.member_no, SUM(dbo.tblSales.Card_amt)AS amt,   dbo.tblMemberInfo.gl_acc_member , tblSales.credit_card_id as credit_card_id    FROM          tblSales INNER JOIN tblDefShops ON tblSales.shop_id = tblDefShops.shop_id LEFT OUTER JOIN   tblMemberInfo ON tblSales.member_id = tblMemberInfo.member_id AND tblSales.memberShopID = tblMemberInfo.shop_id     WHERE     (dbo.tblMemberInfo.allow_credit = 1) AND (dbo.tblSales.sale_date  BETWEEN '" + Strings.Format(date1, "yyyy-MM-dd hh:mm:ss tt") + "' AND '" + Strings.Format(date2, "yyyy-MM-dd hh:mm:ss tt") + "') AND           (dbo.tblSales.shop_id = " + Conversions.ToString(ShopId) + ") And ((dbo.tblSales.isCreditSale IS NULL OR          dbo.tblSales.isCreditSale = 0)  )AND Card_amt <> 0      GROUP BY dbo.tblSales.shop_id, dbo.tblMemberInfo.member_no, dbo.tblDefShops.gl_acc_sale  , dbo.tblDefShops.gl_acc_cr_card_rec,dbo.tblMemberInfo.gl_acc_member,  tblSales.credit_card_id";
				sqlCommand.CommandText = commandText;
				sqlCommand.Connection = trans.Connection;
				sqlCommand.Transaction = trans;
				SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(sqlCommand);
				sqlDataAdapter.Fill(dataTable);
				if (dataTable.Rows.Count == 0)
				{
					return true;
				}
				int num2 = glCreditCard_Acc;
				Comments = "Credit Card Sale to Customer";
				double num3 = 0.0;
				for (int i = 0; i < dataTable.Rows.Count; i++)
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectLessEqual(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable.Rows[i]["gl_acc_member"])), 0, 1), 0, TextCompare: true))
					{
						Interaction.MsgBox("GL Customer Account is invalid", MsgBoxStyle.Information);
						return false;
					}
					strVType = "SV";
					if (!funSaveVoucherMaster(trans))
					{
						return false;
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(dataTable.Rows[i]["amt"], 0, TextCompare: true))
					{
						dtlCode = Conversions.ToString(dataTable.Rows[i]["gl_acc_member"]);
						cr_Amount = 0.0;
						Type typeFromHandle = typeof(Math);
						object[] array = new object[1];
						object[] array2 = array;
						DataRow dataRow = dataTable.Rows[i];
						DataRow dataRow2 = dataRow;
						string columnName = "amt";
						array2[0] = RuntimeHelpers.GetObjectValue(dataRow2[columnName]);
						object[] array3 = array;
						object[] arguments = array3;
						bool[] array4 = new bool[1] { true };
						object value3 = NewLateBinding.LateGet(null, typeFromHandle, "Abs", arguments, null, null, array4);
						if (array4[0])
						{
							dataRow[columnName] = RuntimeHelpers.GetObjectValue(array3[0]);
						}
						dr_Amount = Conversions.ToDouble(value3);
						value = dr_Amount;
					}
					else
					{
						dtlCode = Conversions.ToString(dataTable.Rows[i]["gl_acc_member"]);
						dr_Amount = 0.0;
						Type typeFromHandle2 = typeof(Math);
						object[] array3 = new object[1];
						object[] array5 = array3;
						DataRow dataRow = dataTable.Rows[i];
						DataRow dataRow3 = dataRow;
						string columnName = "amt";
						array5[0] = RuntimeHelpers.GetObjectValue(dataRow3[columnName]);
						object[] array = array3;
						object[] arguments2 = array;
						bool[] array4 = new bool[1] { true };
						object value4 = NewLateBinding.LateGet(null, typeFromHandle2, "Abs", arguments2, null, null, array4);
						if (array4[0])
						{
							dataRow[columnName] = RuntimeHelpers.GetObjectValue(array[0]);
						}
						cr_Amount = Conversions.ToDouble(value4);
						value2 = cr_Amount;
					}
					if (!funSaveVoucherDetail(trans))
					{
						return false;
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(dataTable.Rows[i]["amt"], 0, TextCompare: true))
					{
						dtlCode = Conversions.ToString(glSale_Acc);
						Type typeFromHandle3 = typeof(Math);
						object[] array3 = new object[1];
						object[] array6 = array3;
						DataRow dataRow = dataTable.Rows[i];
						DataRow dataRow4 = dataRow;
						string columnName = "amt";
						array6[0] = RuntimeHelpers.GetObjectValue(dataRow4[columnName]);
						object[] array = array3;
						object[] arguments3 = array;
						bool[] array4 = new bool[1] { true };
						object value5 = NewLateBinding.LateGet(null, typeFromHandle3, "Abs", arguments3, null, null, array4);
						if (array4[0])
						{
							dataRow[columnName] = RuntimeHelpers.GetObjectValue(array[0]);
						}
						cr_Amount = Conversions.ToDouble(value5);
						dr_Amount = 0.0;
						value2 = cr_Amount;
					}
					else
					{
						dtlCode = Conversions.ToString(glSale_Acc);
						Type typeFromHandle4 = typeof(Math);
						object[] array3 = new object[1];
						object[] array7 = array3;
						DataRow dataRow = dataTable.Rows[i];
						DataRow dataRow5 = dataRow;
						string columnName = "amt";
						array7[0] = RuntimeHelpers.GetObjectValue(dataRow5[columnName]);
						object[] array = array3;
						object[] arguments4 = array;
						bool[] array4 = new bool[1] { true };
						object value6 = NewLateBinding.LateGet(null, typeFromHandle4, "Abs", arguments4, null, null, array4);
						if (array4[0])
						{
							dataRow[columnName] = RuntimeHelpers.GetObjectValue(array[0]);
						}
						dr_Amount = Conversions.ToDouble(value6);
						cr_Amount = 0.0;
						value = dr_Amount;
					}
					if (Math.Round(value, global::Utility.Utility.gintAmountRound) != Math.Round(value2, global::Utility.Utility.gintAmountRound))
					{
						throw new Exception("Critical failure, Voucher is unbalanced due to unspecified reason|ERROR: ON " + frmPrgBar.lblStatus.Text.ToString() + " at Shop_ID= " + ShopId);
					}
					if (!funSaveVoucherDetail(trans))
					{
						return false;
					}
				}
				for (int i = 0; i < dataTable.Rows.Count; i++)
				{
					strVType = "SV";
					if (!funSaveVoucherMaster(trans))
					{
						return false;
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(dataTable.Rows[i]["amt"], 0, TextCompare: true))
					{
						dtlCode = Conversions.ToString(dataTable.Rows[i]["gl_acc_member"]);
						Type typeFromHandle5 = typeof(Math);
						object[] array3 = new object[1];
						object[] array8 = array3;
						DataRow dataRow = dataTable.Rows[i];
						DataRow dataRow6 = dataRow;
						string columnName = "amt";
						array8[0] = RuntimeHelpers.GetObjectValue(dataRow6[columnName]);
						object[] array = array3;
						object[] arguments5 = array;
						bool[] array4 = new bool[1] { true };
						object value7 = NewLateBinding.LateGet(null, typeFromHandle5, "Abs", arguments5, null, null, array4);
						if (array4[0])
						{
							dataRow[columnName] = RuntimeHelpers.GetObjectValue(array[0]);
						}
						cr_Amount = Conversions.ToDouble(value7);
						dr_Amount = 0.0;
					}
					else
					{
						dtlCode = Conversions.ToString(dataTable.Rows[i]["gl_acc_member"]);
						Type typeFromHandle6 = typeof(Math);
						object[] array3 = new object[1];
						object[] array9 = array3;
						DataRow dataRow = dataTable.Rows[i];
						DataRow dataRow7 = dataRow;
						string columnName = "amt";
						array9[0] = RuntimeHelpers.GetObjectValue(dataRow7[columnName]);
						object[] array = array3;
						object[] arguments6 = array;
						bool[] array4 = new bool[1] { true };
						object value8 = NewLateBinding.LateGet(null, typeFromHandle6, "Abs", arguments6, null, null, array4);
						if (array4[0])
						{
							dataRow[columnName] = RuntimeHelpers.GetObjectValue(array[0]);
						}
						dr_Amount = Conversions.ToDouble(value8);
						cr_Amount = 0.0;
					}
					if (!funSaveVoucherDetail(trans))
					{
						return false;
					}
					int num4 = ((!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable.Rows[i]["credit_card_id"]))) ? ((int)Convert.ToInt64(RuntimeHelpers.GetObjectValue(dataTable.Rows[i]["credit_card_id"]))) : 0);
					num = ReadCredCard(num4, ShopId);
					if (num > 0)
					{
						glCreditCard_Acc = num;
					}
					else
					{
						glCreditCard_Acc = num2;
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(dataTable.Rows[i]["amt"], 0, TextCompare: true))
					{
						dtlCode = Conversions.ToString(glCreditCard_Acc);
						cr_Amount = 0.0;
						Type typeFromHandle7 = typeof(Math);
						object[] array3 = new object[1];
						object[] array10 = array3;
						DataRow dataRow = dataTable.Rows[i];
						DataRow dataRow8 = dataRow;
						string columnName = "amt";
						array10[0] = RuntimeHelpers.GetObjectValue(dataRow8[columnName]);
						object[] array = array3;
						object[] arguments7 = array;
						bool[] array4 = new bool[1] { true };
						object value9 = NewLateBinding.LateGet(null, typeFromHandle7, "Abs", arguments7, null, null, array4);
						if (array4[0])
						{
							dataRow[columnName] = RuntimeHelpers.GetObjectValue(array[0]);
						}
						dr_Amount = Conversions.ToDouble(value9);
					}
					else
					{
						dtlCode = Conversions.ToString(glCreditCard_Acc);
						dr_Amount = 0.0;
						Type typeFromHandle8 = typeof(Math);
						object[] array3 = new object[1];
						object[] array11 = array3;
						DataRow dataRow = dataTable.Rows[i];
						DataRow dataRow9 = dataRow;
						string columnName = "amt";
						array11[0] = RuntimeHelpers.GetObjectValue(dataRow9[columnName]);
						object[] array = array3;
						object[] arguments8 = array;
						bool[] array4 = new bool[1] { true };
						object value10 = NewLateBinding.LateGet(null, typeFromHandle8, "Abs", arguments8, null, null, array4);
						if (array4[0])
						{
							dataRow[columnName] = RuntimeHelpers.GetObjectValue(array[0]);
						}
						cr_Amount = Conversions.ToDouble(value10);
					}
					if (!funSaveVoucherDetail(trans))
					{
						return false;
					}
				}
				glCreditCard_Acc = num2;
				return true;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
		}
	}

	private bool funGLCreditCustVoucher(SqlTransaction trans)
	{
		SqlCommand sqlCommand = new SqlCommand();
		DataTable dataTable = new DataTable();
		DataTable dataTable2 = new DataTable();
		double value = 0.0;
		double value2 = 0.0;
		try
		{
			string commandText = "SELECT     dbo.tblSales.shop_id, dbo.tblMemberInfo.member_no, Round(SUM(ISNULL(dbo.tblSalesLineItems.qty, 0) * ISNULL(dbo.tblSalesLineItems.Unit_price, 0)          - (ISNULL(dbo.tblSalesLineItems.product_discount_amount, 0) * ISNULL(dbo.tblSalesLineItems.qty, 0)          + ISNULL(dbo.tblSalesLineItems.mem_discount_amount, 0) * ISNULL(dbo.tblSalesLineItems.qty, 0)          + ISNULL(dbo.tblSalesLineItems.product_mkt_Discount, 0)) + ISNULL(dbo.tblSalesLineItems.product_adj_Discount, 0)) , 0)AS amt,          dbo.tblMemberInfo.gl_acc_member    FROM         tblSales INNER JOIN tblDefShops ON tblSales.shop_id = tblDefShops.shop_id INNER JOIN tblSalesLineItems ON tblSales.sale_id = tblSalesLineItems.sale_id AND tblSales.shop_id = tblSalesLineItems.shop_id LEFT OUTER JOIN                          tblMemberInfo ON tblSales.member_id = tblMemberInfo.member_id AND tblSales.memberShopID = tblMemberInfo.shop_id    WHERE     (dbo.tblMemberInfo.allow_credit = 1) AND (dbo.tblSales.sale_date BETWEEN '" + Strings.Format(date1, "yyyy-MM-dd hh:mm:ss tt") + "' AND '" + Strings.Format(date2, "yyyy-MM-dd hh:mm:ss tt") + "') AND          (dbo.tblSales.shop_id = " + Conversions.ToString(ShopId) + ") AND (dbo.tblSales.isCreditSale = 1)       GROUP BY dbo.tblSales.shop_id, dbo.tblMemberInfo.member_no, dbo.tblDefShops.gl_acc_sale, dbo.tblMemberInfo.gl_acc_member";
			sqlCommand.CommandText = commandText;
			sqlCommand.Connection = trans.Connection;
			sqlCommand.Transaction = trans;
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(sqlCommand);
			sqlDataAdapter.Fill(dataTable);
			if (dataTable.Rows.Count == 0)
			{
				return true;
			}
			Comments = "Credit Sale to Customer";
			double num = 0.0;
			for (int i = 0; i < dataTable.Rows.Count; i = checked(i + 1))
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectLessEqual(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable.Rows[i]["gl_acc_member"])), 0, 1), 0, TextCompare: true))
				{
					Interaction.MsgBox("GL Customer Account is invalid", MsgBoxStyle.Information);
					return false;
				}
				strVType = Conversions.ToString(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("allowed_customer_receipt"), "True", TextCompare: true) == 0, "JV", "SV"));
				if (!funSaveVoucherMaster(trans))
				{
					return false;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(dataTable.Rows[i]["amt"], 0, TextCompare: true))
				{
					dtlCode = Conversions.ToString(dataTable.Rows[i]["gl_acc_member"]);
					cr_Amount = 0.0;
					Type typeFromHandle = typeof(Math);
					object[] array = new object[1];
					object[] array2 = array;
					DataRow dataRow = dataTable.Rows[i];
					DataRow dataRow2 = dataRow;
					string columnName = "amt";
					array2[0] = RuntimeHelpers.GetObjectValue(dataRow2[columnName]);
					object[] array3 = array;
					object[] arguments = array3;
					bool[] array4 = new bool[1] { true };
					object value3 = NewLateBinding.LateGet(null, typeFromHandle, "Abs", arguments, null, null, array4);
					if (array4[0])
					{
						dataRow[columnName] = RuntimeHelpers.GetObjectValue(array3[0]);
					}
					dr_Amount = Conversions.ToDouble(value3);
					value = dr_Amount;
				}
				else
				{
					dtlCode = Conversions.ToString(dataTable.Rows[i]["gl_acc_member"]);
					dr_Amount = 0.0;
					Type typeFromHandle2 = typeof(Math);
					object[] array3 = new object[1];
					object[] array5 = array3;
					DataRow dataRow = dataTable.Rows[i];
					DataRow dataRow3 = dataRow;
					string columnName = "amt";
					array5[0] = RuntimeHelpers.GetObjectValue(dataRow3[columnName]);
					object[] array = array3;
					object[] arguments2 = array;
					bool[] array4 = new bool[1] { true };
					object value4 = NewLateBinding.LateGet(null, typeFromHandle2, "Abs", arguments2, null, null, array4);
					if (array4[0])
					{
						dataRow[columnName] = RuntimeHelpers.GetObjectValue(array[0]);
					}
					cr_Amount = Conversions.ToDouble(value4);
					value2 = cr_Amount;
				}
				if (!funSaveVoucherDetail(trans))
				{
					return false;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(dataTable.Rows[i]["amt"], 0, TextCompare: true))
				{
					dtlCode = Conversions.ToString(glSale_Acc);
					Type typeFromHandle3 = typeof(Math);
					object[] array3 = new object[1];
					object[] array6 = array3;
					DataRow dataRow = dataTable.Rows[i];
					DataRow dataRow4 = dataRow;
					string columnName = "amt";
					array6[0] = RuntimeHelpers.GetObjectValue(dataRow4[columnName]);
					object[] array = array3;
					object[] arguments3 = array;
					bool[] array4 = new bool[1] { true };
					object value5 = NewLateBinding.LateGet(null, typeFromHandle3, "Abs", arguments3, null, null, array4);
					if (array4[0])
					{
						dataRow[columnName] = RuntimeHelpers.GetObjectValue(array[0]);
					}
					cr_Amount = Conversions.ToDouble(value5);
					dr_Amount = 0.0;
					value2 = cr_Amount;
				}
				else
				{
					dtlCode = Conversions.ToString(glSale_Acc);
					Type typeFromHandle4 = typeof(Math);
					object[] array3 = new object[1];
					object[] array7 = array3;
					DataRow dataRow = dataTable.Rows[i];
					DataRow dataRow5 = dataRow;
					string columnName = "amt";
					array7[0] = RuntimeHelpers.GetObjectValue(dataRow5[columnName]);
					object[] array = array3;
					object[] arguments4 = array;
					bool[] array4 = new bool[1] { true };
					object value6 = NewLateBinding.LateGet(null, typeFromHandle4, "Abs", arguments4, null, null, array4);
					if (array4[0])
					{
						dataRow[columnName] = RuntimeHelpers.GetObjectValue(array[0]);
					}
					dr_Amount = Conversions.ToDouble(value6);
					cr_Amount = 0.0;
					value = dr_Amount;
				}
				if (Math.Round(value, global::Utility.Utility.gintAmountRound) != Math.Round(value2, global::Utility.Utility.gintAmountRound))
				{
					throw new Exception("Critical failure, Voucher is unbalanced due to unspecified reason|ERROR: ON " + frmPrgBar.lblStatus.Text.ToString() + " at Shop_ID= " + ShopId);
				}
				if (!funSaveVoucherDetail(trans))
				{
					return false;
				}
			}
			return true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public string funValidateCrCustomerMapping(int shopid, DateTime FromDate, DateTime ToDate)
	{
		SqlCommand sqlCommand = new SqlCommand();
		DataTable dataTable = new DataTable();
		DataTable dataTable2 = new DataTable();
		string text = "";
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		checked
		{
			try
			{
				string commandText = "SELECT distinct dbo.tblSales.shop_id, dbo.tblMemberInfo.member_no, dbo.tblMemberInfo.member_name, dbo.tblMemberInfo.gl_acc_member FROM tblSales INNER JOIN tblDefShops ON  tblSales.shop_id = tblDefShops.shop_id INNER JOIN tblSalesLineItems ON tblSales.sale_id = tblSalesLineItems.sale_id AND tblSales.shop_id = tblSalesLineItems.shop_id LEFT OUTER JOIN           tblMemberInfo ON tblSales.member_id = tblMemberInfo.member_id AND tblSales.memberShopID = tblMemberInfo.shop_id   WHERE (dbo.tblMemberInfo.allow_credit = 1) AND Isnull(tblSales.member_id,0)>0 AND (dbo.tblSales.sale_date  BETWEEN '" + Strings.Format(FromDate.Date, "yyyy-MM-dd hh:mm:ss tt") + "' AND '" + Strings.Format(ToDate.Date.AddDays(1.0), "yyyy-MM-dd hh:mm:ss tt") + "') AND (dbo.tblSales.shop_id =  " + Conversions.ToString(shopid) + ") AND (dbo.tblSales.isCreditSale = 1)    and (gl_acc_member=0 OR gl_acc_member is null or gl_acc_member='') ";
				sqlCommand.CommandText = commandText;
				sqlCommand.Connection = sqlConnection;
				SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(sqlCommand);
				sqlDataAdapter.Fill(dataTable2);
				text = string.Empty;
				if (dataTable2.Rows.Count > 0)
				{
					text += "[";
					for (int i = 0; i < dataTable2.Rows.Count; i++)
					{
						text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text, dataTable2.Rows[i]["member_name"]));
						text += ",";
					}
					if (text.ToString().Length > 0)
					{
						text = Strings.Left(text, text.Length - 1);
						return text + "]\r\n";
					}
				}
				return text;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
			finally
			{
				sqlConnection.Close();
			}
		}
	}

	public string funValidateCashCustomerMapping(DateTime TransDate, int shopid, DateTime FromDate)
	{
		SqlCommand sqlCommand = new SqlCommand();
		DataTable dataTable = new DataTable();
		DataTable dataTable2 = new DataTable();
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		checked
		{
			string result = default(string);
			try
			{
				string commandText = "select top 2 transaction_time from tblDefShopOpenBalance where shop_id='" + Conversions.ToString(shopid) + "' and (voucher_code_lst is null Or voucher_code_lst ='') order by transaction_time desc";
				sqlCommand.CommandText = commandText;
				sqlCommand.Connection = sqlConnection;
				SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(sqlCommand);
				sqlDataAdapter.Fill(dataTable);
				if (dataTable.Rows.Count > 1)
				{
					DateTime dateTime = Conversions.ToDate(Strings.Format(RuntimeHelpers.GetObjectValue(dataTable.Rows[1]["transaction_time"]), "yyyy-MM-dd hh:mm:ss tt"));
				}
				else
				{
					DateTime dateTime = Conversions.ToDate(Strings.Format(FromDate, "yyyy-MM-dd hh:mm:ss tt"));
				}
				commandText = "SELECT distinct dbo.tblSales.shop_id, dbo.tblMemberInfo.member_no,  dbo.tblMemberInfo.member_name, dbo.tblMemberInfo.gl_acc_member  FROM  tblSales INNER JOIN tblDefShops ON  tblSales.shop_id = tblDefShops.shop_id LEFT OUTER JOIN tblMemberInfo  ON tblSales.member_id = tblMemberInfo.member_id AND  tblSales.memberShopID = tblMemberInfo.shop_id WHERE  (dbo.tblMemberInfo.gl_acc_member is null  OR dbo.tblMemberInfo.gl_acc_member=0 OR  dbo.tblMemberInfo.gl_acc_member='') and  (dbo.tblSales.sale_date BETWEEN '" + Strings.Format(FromDate.Date, "yyyy-MM-dd hh:mm:ss tt") + "' AND '" + Strings.Format(TransDate.Date.AddDays(1.0), "yyyy-MM-dd hh:mm:ss tt") + "') AND  (dbo.tblSales.shop_id = " + Conversions.ToString(shopid) + ") And ((dbo.tblSales.isCreditSale IS NULL OR  dbo.tblSales.isCreditSale = 0)  ) AND Cash_amt <> 0 and ( tblMemberInfo.member_no is not  null or  tblMemberInfo.member_no <> 0   ) ";
				sqlCommand.CommandText = commandText;
				sqlCommand.Connection = sqlConnection;
				sqlDataAdapter = new SqlDataAdapter(sqlCommand);
				sqlDataAdapter.Fill(dataTable2);
				string empty = string.Empty;
				if (dataTable2.Rows.Count > 0)
				{
					empty += "[";
					for (int i = 0; i < dataTable2.Rows.Count; i++)
					{
						empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(empty, dataTable2.Rows[i]["member_name"]));
						empty += ",";
					}
					if (empty.ToString().Length > 0)
					{
						empty = Strings.Left(empty, empty.Length - 1);
						empty += "]\r\n";
						result = empty;
						return result;
					}
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
			finally
			{
				sqlConnection.Close();
			}
			return result;
		}
	}

	private void proSettingDates(SqlTransaction trans)
	{
		SqlCommand sqlCommand = new SqlCommand();
		DataTable dataTable = new DataTable();
		try
		{
			string text = "select top 2 transaction_time from tblDefShopOpenBalance ";
			if (ShopId != 0)
			{
				text = text + " where shop_id=" + Conversions.ToString(ShopId);
			}
			text += " order by transaction_time desc";
			sqlCommand.CommandText = text;
			sqlCommand.Connection = trans.Connection;
			sqlCommand.Transaction = trans;
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(sqlCommand);
			sqlDataAdapter.Fill(dataTable);
			date2 = Conversions.ToDate(Strings.Format(RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["transaction_time"]), "yyyy-MM-dd hh:mm:ss tt"));
			if (dataTable.Rows.Count > 1)
			{
				date1 = Conversions.ToDate(Strings.Format(RuntimeHelpers.GetObjectValue(dataTable.Rows[1]["transaction_time"]), "yyyy-MM-dd hh:mm:ss tt"));
			}
			else
			{
				date1 = Conversions.ToDate("1901-01-01 23:59:59");
			}
			VoucherDate = date2;
			DueDate = date2;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Interaction.MsgBox(ex2.Message, MsgBoxStyle.Critical);
			ProjectData.ClearProjectError();
		}
	}

	public bool funDelGLShopClosing(SqlTransaction trans, int ShopClosingPKId)
	{
		bool result;
		try
		{
			IntegrationDAL integrationDAL = new IntegrationDAL();
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("integrated_with_gl"), "f"), "1", TextCompare: true) != 0)
			{
				goto IL_0141;
			}
			string strSql = "SELECT config_value FROM tblShopConfiguration WHERE  (config_name = 'isGLIntegratedForShop') AND (shop_id = " + Conversions.ToString(ShopId) + ")";
			DALReports dALReports = new DALReports();
			DataRow dataRow = dALReports.ReturnDataRow(strSql);
			ShopDailyPOSClosing shopDailyPOSClosing = new ShopDailyPOSClosing();
			if (dataRow == null || (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])) | !Convert.ToBoolean(RuntimeHelpers.GetObjectValue(dataRow[0]))))
			{
				goto IL_0141;
			}
			strSql = ((ShopClosingPKId != 0) ? ("SELECT isNull(Voucher_Code_lst,0) as voucher_Code_list from tblDefShopOpenBalance where shop_open_balance_id = " + Conversions.ToString(ShopClosingPKId) + "") : ("SELECT isNull(Voucher_Code_lst,0) as voucher_Code_list from tblDefShopOpenBalance where shop_open_balance_id = (select max(shop_open_balance_id ) from tblDefShopOpenBalance  where Shop_ID = " + Conversions.ToString(_ShopId) + ")"));
			Voucher_Code_Lst = Conversions.ToString(SQLHelper.ExecuteScaler(trans, CommandType.Text, strSql, null));
			if (!funDelDetailEntry(trans, Voucher_Code_Lst, ShopVoucherDel: true))
			{
				result = false;
			}
			else
			{
				if (funDelMasterEntry(trans, Voucher_Code_Lst, ShopVoucherDel: true))
				{
					goto IL_0141;
				}
				result = false;
			}
			goto end_IL_0002;
			IL_0141:
			result = true;
			end_IL_0002:;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Interaction.MsgBox(ex2.Message, MsgBoxStyle.Critical);
			result = false;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private bool funGLSaleReturnCreditVoucher(SqlTransaction trans)
	{
		SqlCommand sqlCommand = new SqlCommand();
		DataTable dataTable = new DataTable();
		bool result;
		try
		{
			string commandText = "SELECT     dbo.tblSales.shop_id, dbo.tblMemberInfo.member_no, Round(SUM(ISNULL(dbo.tblSalesLineItems.qty, 0) * ISNULL(dbo.tblSalesLineItems.Unit_price, 0)          - (ISNULL(dbo.tblSalesLineItems.product_discount_amount, 0) * ISNULL(dbo.tblSalesLineItems.qty, 0)          + ISNULL(dbo.tblSalesLineItems.mem_discount_amount, 0) * ISNULL(dbo.tblSalesLineItems.qty, 0)          + ISNULL(dbo.tblSalesLineItems.product_mkt_Discount, 0)) + ISNULL(dbo.tblSalesLineItems.product_adj_Discount, 0)) , 0)AS amt,          dbo.tblMemberInfo.gl_acc_member    FROM         tblSales INNER JOIN tblDefShops ON tblSales.shop_id = tblDefShops.shop_id INNER JOIN tblSalesLineItems ON tblSales.sale_id = tblSalesLineItems.sale_id AND tblSales.shop_id = tblSalesLineItems.shop_id LEFT OUTER JOIN                                tblMemberInfo ON tblSales.memberShopID = tblMemberInfo.shop_id AND tblSales.member_id = tblMemberInfo.member_id    WHERE     (dbo.tblMemberInfo.allow_credit = 1) AND (dbo.tblSales.sale_date BETWEEN '" + Strings.Format(date1, "yyyy-MM-dd hh:mm:ss tt") + "' AND '" + Strings.Format(date2, "yyyy-MM-dd hh:mm:ss tt") + "') AND          (dbo.tblSales.shop_id = " + Conversions.ToString(ShopId) + ") AND (dbo.tblSales.isCreditSale = 1)    AND (tblSales.credit_card_id IS NULL OR tblSales.credit_card_id=0)    AND (tblSalesLineItems.qty < 0)    GROUP BY dbo.tblSales.shop_id, dbo.tblMemberInfo.member_no, dbo.tblDefShops.gl_acc_sale, dbo.tblMemberInfo.gl_acc_member ";
			sqlCommand.CommandText = commandText;
			sqlCommand.Connection = trans.Connection;
			sqlCommand.Transaction = trans;
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(sqlCommand);
			sqlDataAdapter.Fill(dataTable);
			if (dataTable.Rows.Count == 0)
			{
				result = true;
			}
			else
			{
				Comments = "Ledger, Sale Return";
				strVType = Conversions.ToString(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("allowed_customer_receipt"), "True", TextCompare: true) == 0, "JV", "SV"));
				if (!funSaveVoucherMaster(trans))
				{
					result = false;
				}
				else
				{
					double num = 0.0;
					int num2 = 0;
					while (true)
					{
						if (num2 < dataTable.Rows.Count)
						{
							if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectLessEqual(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable.Rows[num2]["gl_acc_member"])), 0, 1), 0, TextCompare: true))
							{
								Interaction.MsgBox("GL Customer Account is invalid", MsgBoxStyle.Information);
								result = false;
								break;
							}
							dtlCode = Conversions.ToString(dataTable.Rows[num2]["gl_acc_member"]);
							cr_Amount = Conversions.ToDouble(dataTable.Rows[num2]["amt"]);
							dr_Amount = 0.0;
							if (!funSaveVoucherDetail(trans))
							{
								result = false;
								break;
							}
							num = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(num, dataTable.Rows[num2]["amt"]));
							num2 = checked(num2 + 1);
							continue;
						}
						dtlCode = Conversions.ToString(glSale_Acc);
						cr_Amount = 0.0;
						dr_Amount = num;
						result = (funSaveVoucherDetail(trans) ? true : false);
						break;
					}
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Interaction.MsgBox(ex2.Message, MsgBoxStyle.Critical);
			result = false;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private bool funGLSaleReturnCustVoucher(SqlTransaction trans)
	{
		SqlCommand sqlCommand = new SqlCommand();
		DataTable dataTable = new DataTable();
		checked
		{
			bool result;
			try
			{
				string commandText = "SELECT     dbo.tblSales.shop_id, dbo.tblMemberInfo.member_no, Round(SUM(ISNULL(dbo.tblSalesLineItems.qty, 0) * ISNULL(dbo.tblSalesLineItems.Unit_price, 0)           - (ISNULL(dbo.tblSalesLineItems.product_discount_amount, 0) * ISNULL(dbo.tblSalesLineItems.qty, 0)          + ISNULL(dbo.tblSalesLineItems.mem_discount_amount, 0) * ISNULL(dbo.tblSalesLineItems.qty, 0)          + ISNULL(dbo.tblSalesLineItems.product_mkt_Discount, 0)) + ISNULL(dbo.tblSalesLineItems.product_adj_Discount, 0)) , 0)AS amt,          dbo.tblMemberInfo.gl_acc_member    FROM         tblSales INNER JOIN tblDefShops ON tblSales.shop_id = tblDefShops.shop_id INNER JOIN tblSalesLineItems ON tblSales.sale_id = tblSalesLineItems.sale_id AND tblSales.shop_id = tblSalesLineItems.shop_id LEFT OUTER JOIN tblMemberInfo ON tblSales.memberShopID = tblMemberInfo.shop_id AND tblSales.member_id = tblMemberInfo.member_id    WHERE     (dbo.tblMemberInfo.allow_credit = 1) AND (dbo.tblSales.sale_date BETWEEN '" + Strings.Format(date1, "yyyy-MM-dd hh:mm:ss tt") + "' AND '" + Strings.Format(date2, "yyyy-MM-dd hh:mm:ss tt") + "') AND          (dbo.tblSales.shop_id = " + Conversions.ToString(ShopId) + ") AND (dbo.tblSales.isCreditSale IS NULL OR          dbo.tblSales.isCreditSale = 0)    AND (tblSales.credit_card_id IS NULL OR tblSales.credit_card_id=0)    AND (tblSalesLineItems.qty < 0)    GROUP BY dbo.tblSales.shop_id, dbo.tblMemberInfo.member_no, dbo.tblDefShops.gl_acc_sale, dbo.tblDefShops.gl_acc_cash_in_hand,          dbo.tblMemberInfo.gl_acc_member ";
				sqlCommand.CommandText = commandText;
				sqlCommand.Connection = trans.Connection;
				sqlCommand.Transaction = trans;
				SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(sqlCommand);
				sqlDataAdapter.Fill(dataTable);
				if (dataTable.Rows.Count == 0)
				{
					result = true;
				}
				else
				{
					Comments = "Sale Return from Customer";
					strVType = "SV";
					if (!funSaveVoucherMaster(trans))
					{
						result = false;
					}
					else
					{
						double num = 0.0;
						int num2 = 0;
						while (true)
						{
							if (num2 < dataTable.Rows.Count)
							{
								if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectLessEqual(dataTable.Rows[num2]["gl_acc_member"], 0, TextCompare: true))
								{
									Interaction.MsgBox("GL Customer Account is invalid", MsgBoxStyle.Information);
									result = false;
									break;
								}
								dtlCode = Conversions.ToString(dataTable.Rows[num2]["gl_acc_member"]);
								cr_Amount = Conversions.ToDouble(dataTable.Rows[num2]["amt"]);
								dr_Amount = 0.0;
								if (!funSaveVoucherDetail(trans))
								{
									result = false;
									break;
								}
								num = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(num, dataTable.Rows[num2]["amt"]));
								num2++;
								continue;
							}
							dtlCode = Conversions.ToString(glSale_Acc);
							cr_Amount = 0.0;
							dr_Amount = num;
							if (!funSaveVoucherDetail(trans))
							{
								result = false;
								break;
							}
							strVType = "CPV";
							master_dtlCode = glCashInHand_Acc;
							if (!funSaveVoucherMaster(trans))
							{
								result = false;
								break;
							}
							dtlCode = Conversions.ToString(glCashInHand_Acc);
							cr_Amount = num;
							dr_Amount = 0.0;
							if (!funSaveVoucherDetail(trans))
							{
								result = false;
								break;
							}
							num2 = 0;
							while (true)
							{
								if (num2 < dataTable.Rows.Count)
								{
									dtlCode = Conversions.ToString(dataTable.Rows[num2]["gl_acc_member"]);
									cr_Amount = 0.0;
									dr_Amount = Conversions.ToDouble(dataTable.Rows[num2]["amt"]);
									Comments = "Sale Return from Customer";
									if (!funSaveVoucherDetail(trans))
									{
										result = false;
										break;
									}
									num2++;
									continue;
								}
								result = true;
								break;
							}
							break;
						}
					}
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				Interaction.MsgBox(ex2.Message, MsgBoxStyle.Critical);
				result = false;
				ProjectData.ClearProjectError();
			}
			return result;
		}
	}

	public bool funSetGLFyear(DateTime vdate)
	{
		bool result;
		try
		{
			string commandText = "select tblGlDefFinancialYear.financial_year_id from tblGlDefFinancialYear INNER JOIN  tblGlDefFinancialYearStatus On tblGlDefFinancialYear.financial_year_id=tblGlDefFinancialYearStatus.financial_year_id  where Convert(char(8),start_date, 112) <= '" + Strings.Format(vdate, "yyyyMMdd") + "' and Convert(char(8), end_date, 112) >='" + Strings.Format(vdate, "yyyyMMdd") + "' and tblGlDefFinancialYearStatus.location_id = " + Conversions.ToString(GL_LocID) + " and tblGlDefFinancialYearStatus.status = 'Open'";
			SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			if (sqlDataReader.HasRows)
			{
				sqlDataReader.Read();
				GL_FyearID = Conversions.ToInteger(sqlDataReader["financial_year_id"]);
				result = true;
			}
			else
			{
				Interaction.MsgBox("GL Financial Year either closed or doest not exist.", MsgBoxStyle.Critical);
				result = false;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Interaction.MsgBox(ex2.Message, MsgBoxStyle.Critical);
			result = false;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public bool proSetGLVariables(SqlTransaction trans)
	{
		bool result;
		try
		{
			GetConfiguredGLCompany(ShopId);
			string commandText = "SELECT     IsNull(dbo.tblGlDefFinancialYear.financial_year_id,0)  as financial_year_id FROM         dbo.tblGlDefFinancialYear INNER JOIN  dbo.tblGlDefFinancialYearStatus ON dbo.tblGlDefFinancialYear.financial_year_id = dbo.tblGlDefFinancialYearStatus.financial_year_id  WHERE     dbo.tblGlDefFinancialYearStatus.status = 'open' AND dbo.tblGlDefFinancialYearStatus.location_id = " + Conversions.ToString(GL_LocID) + " AND   Left(CONVERT(VarChar, tblGlDefFinancialYear.start_date , 120), 10)<= '" + Strings.Format(VoucherDate, "yyyy-MM-dd") + "' AND Left(CONVERT(VarChar, tblGlDefFinancialYear.end_date , 120), 10) >= '" + Strings.Format(VoucherDate, "yyyy-MM-dd") + "'";
			GL_FyearID = Conversions.ToInteger(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null));
			if (GL_FyearID == 0)
			{
				Interaction.MsgBox("GL Financial Year either closed or doest not exist.", MsgBoxStyle.Critical, "Integration Error");
				result = false;
			}
			else
			{
				result = true;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Interaction.MsgBox(ex2.Message, MsgBoxStyle.Critical);
			result = false;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public bool Update_SupplierPayment(string voucher_code, string supplier_payment_id, string shop_id, SqlTransaction trans)
	{
		bool result;
		try
		{
			string commandText = "Update tblSupplierPayments Set voucher_code = '" + voucher_code + "' where supplier_payment_id = " + supplier_payment_id + " and shop_id = " + shop_id;
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected);
			result = true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Interaction.MsgBox(ex2.Message, MsgBoxStyle.Critical);
			result = false;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public bool Update_SuppInv(string voucher_code1, string voucher_code2, int shop_id, SqlTransaction trans, int InvoiceId = 0)
	{
		bool result;
		try
		{
			string text = "if  EXISTS (SELECT * FROM dbo.sysobjects WHERE Name = 'TrgOnGRNDelete' AND type = 'TR') Begin  disable Trigger TrgOnGRNDelete on tblsupplierinvoice  END";
			string commandText = text;
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected);
			text = "if  EXISTS (SELECT * FROM dbo.sysobjects WHERE Name = 'TrgOnGRNModification' AND type = 'TR') Begin  disable Trigger TrgOnGRNModification on tblsupplierinvoice  END";
			string commandText2 = text;
			RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText2, null, ref RecrodAffected);
			text = "Update tblSupplierInvoice Set voucher_code1='" + voucher_code1 + "' , voucher_code2= '" + voucher_code2 + "', location_id=" + Conversions.ToString(GL_LocID) + " where shop_id=" + Conversions.ToString(ShopId) + " and invoice_id = " + Conversions.ToString(InvoiceId);
			string commandText3 = text;
			RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText3, null, ref RecrodAffected);
			text = "if  EXISTS (SELECT * FROM dbo.sysobjects WHERE Name = 'TrgOnGRNDelete' AND type = 'TR') Begin  Enable Trigger TrgOnGRNDelete on tblsupplierinvoice  END";
			string commandText4 = text;
			RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText4, null, ref RecrodAffected);
			text = "if  EXISTS (SELECT * FROM dbo.sysobjects WHERE Name = 'TrgOnGRNModification' AND type = 'TR') Begin  Enable Trigger TrgOnGRNModification on tblsupplierinvoice  END";
			string commandText5 = text;
			RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText5, null, ref RecrodAffected);
			result = true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Interaction.MsgBox(ex2.Message, MsgBoxStyle.Critical);
			result = false;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public bool Update_SuppPurRet(SqlTransaction trans, int PurchaseRetId = 0, string FormName = "")
	{
		bool result;
		try
		{
			string text = "if  EXISTS (SELECT * FROM dbo.sysobjects WHERE Name = 'TrgOnPurchaseReturnUpdate' AND type = 'TR') Begin  disable Trigger TrgOnPurchaseReturnUpdate on tblsupppurchasereturn  END";
			string commandText = text;
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected);
			text = "if  EXISTS (SELECT * FROM dbo.sysobjects WHERE Name = 'TrgOnPurReturnDelete' AND type = 'TR') Begin  disable Trigger TrgOnPurReturnDelete on tblsupppurchasereturn  END";
			string commandText2 = text;
			RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText2, null, ref RecrodAffected);
			text = ((PurchaseRetId != 0) ? ("Update TblSuppPurchaseReturn Set voucher_Code='" + Voucher_Code + "', location_id=" + Conversions.ToString(GL_LocID) + " where shop_id=" + Conversions.ToString(ShopId) + " and return_id = " + Conversions.ToString(PurchaseRetId) + "") : ("Update TblSuppPurchaseReturn Set voucher_Code='" + Voucher_Code + "', location_id=" + Conversions.ToString(GL_LocID) + " where shop_id=" + Conversions.ToString(ShopId) + " and return_id = (select max(return_id) from TblSuppPurchaseReturn where shop_id=" + Conversions.ToString(ShopId) + ")"));
			string commandText3 = text;
			RecrodAffected = 0L;
			if (!SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText3, null, ref RecrodAffected))
			{
				result = false;
			}
			else
			{
				ActivityLog activityLog = new ActivityLog();
				text = "if  EXISTS (SELECT * FROM dbo.sysobjects WHERE Name = 'TrgOnPurchaseReturnUpdate' AND type = 'TR') Begin  Enable Trigger TrgOnPurchaseReturnUpdate on tblsupppurchasereturn  END";
				string commandText4 = text;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText4, null, ref RecrodAffected);
				text = "if  EXISTS (SELECT * FROM dbo.sysobjects WHERE Name = 'TrgOnPurReturnDelete' AND type = 'TR') Begin  Enable Trigger TrgOnPurReturnDelete on tblsupppurchasereturn  END";
				string commandText5 = text;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText5, null, ref RecrodAffected);
				result = true;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Interaction.MsgBox(ex2.Message, MsgBoxStyle.Critical);
			result = false;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public string getSuppGLCode(int Suppid, SqlTransaction Trans)
	{
		try
		{
			string commandText = "select ISNull(gl_acc_supplier,0) from tblDefSuppliers where supplier_id=" + Conversions.ToString(Suppid) + "";
			return Conversions.ToString(SQLHelper.ExecuteScaler(Trans, CommandType.Text, commandText, null));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public string getSuppGLCode(int Suppid)
	{
		try
		{
			string commandText = "select ISNull(gl_acc_supplier,0) from tblDefSuppliers where supplier_id=" + Conversions.ToString(Suppid) + "";
			return Conversions.ToString(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public string getLineItemCode(int LineitemId, SqlTransaction Trans)
	{
		try
		{
			string commandText = "select ISNull(gl_acc_Lineitem,0) from tbldeflineitems where line_item_id=" + Conversions.ToString(LineitemId) + "";
			return Conversions.ToString(SQLHelper.ExecuteScaler(Trans, CommandType.Text, commandText, null));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public string updateMasterVoucherInfo(string strVoucherCode, int VoucherTypeId, string VoucherNo)
	{
		try
		{
			string text = "";
			return Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("Update tblGlVoucher set   voucher_code = '" + strVoucherCode, "', "), " finiancial_year_id = "), Conversions.ToString(GL_FyearID)), ", "), " voucher_type_id = "), Conversions.ToString(VoucherTypeId)), ", "), " voucher_month = '"), Strings.Format(VoucherDate, "MMM")), "', "), " voucher_no = '"), VoucherNo), "', "), " voucher_date = '"), Strings.Format(VoucherDate, "yyyy-MM-dd")), "', "), " paid_to = '"), Comments.Trim().Replace("'", "''")), "', "), " coa_detail_id = "), Interaction.IIf(master_dtlCode == 0, "NULL", master_dtlCode)), ", "), " due_date = '"), Strings.Format(DueDate, "yyyy-MM-dd")), "' ,"), " source = '"), GLShopCode), "', "), " shop_id = "), ShopId), ", "), " shop_code = '"), GLShopCode), "' "), " where voucher_Code = '"), strVoucherCode), "' "));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public string funGetVoucherNo(SqlTransaction trans, string VoucherCode, int LocationID)
	{
		string result;
		try
		{
			string commandText = " Select voucher_no From tblGlvoucher Where voucher_Code = '" + VoucherCode + "' and location_id = " + Conversions.ToString(LocationID) + "";
			string text = Conversions.ToString(SQLHelper.ExecuteScaler(trans, CommandType.Text, commandText, null));
			result = ((text == null) ? "" : text.PadLeft(6, '0'));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Interaction.MsgBox(ex2.Message, MsgBoxStyle.Critical);
			result = "";
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public int GetConfiguredGLCompany(int SelectedShopId)
	{
		try
		{
			string commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("Select config_value from tblShopConfiguration  WHERE Config_Name ='GL_Company'  and shop_id= ", Interaction.IIf(SelectedShopId != 0, SelectedShopId, ShopId)), ""));
			int num = default(int);
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader.HasRows)
				{
					while (sqlDataReader.Read())
					{
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(sqlDataReader["config_value"])) | sqlDataReader["config_value"].ToString().Equals(""))
						{
							Interaction.MsgBox("GL Company is not mapped at store defintion, therefore process can't be completed", MsgBoxStyle.Critical);
							return 0;
						}
						num = Convert.ToInt32(RuntimeHelpers.GetObjectValue(sqlDataReader["config_value"]));
					}
				}
				else
				{
					num = 0;
				}
			}
			if (num != 0)
			{
				commandText = "select location_id, location_code from tblGlDefLocation where location_id=" + Conversions.ToString(num) + "";
				DataTable dataTable = new DataTable();
				SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(commandText, SQLHelper.CON_STR);
				sqlDataAdapter.Fill(dataTable);
				if (dataTable.Rows.Count != 0)
				{
					GL_LocCode = Conversions.ToString(dataTable.Rows[0]["location_code"]);
					GL_LocID = Conversions.ToInteger(dataTable.Rows[0]["location_id"]);
				}
			}
			else
			{
				commandText = "select location_id, location_code from tblGlDefLocation where location_id=" + global::Utility.Utility.GetSystemConfigurationValue("gl_location_code") + "";
				DataTable dataTable2 = new DataTable();
				SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(commandText, SQLHelper.CON_STR);
				sqlDataAdapter.Fill(dataTable2);
				if (dataTable2.Rows.Count != 0)
				{
					GL_LocCode = Conversions.ToString(dataTable2.Rows[0]["location_code"]);
					GL_LocID = Conversions.ToInteger(dataTable2.Rows[0]["location_id"]);
				}
			}
			return 1;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public int ReadCredCard(object CreditCardIdInSale, object ShopId)
	{
		int result;
		try
		{
			string commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("select GL_CreditCard_Acc_Id from tblDefShopCreditCards where credit_card_id=", CreditCardIdInSale), "  and shop_id= "), this.ShopId), ""));
			int num = default(int);
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
			{
				if (sqlDataReader.HasRows)
				{
					while (sqlDataReader.Read())
					{
						num = checked((int)Convert.ToInt64(RuntimeHelpers.GetObjectValue(sqlDataReader["GL_CreditCard_Acc_Id"])));
					}
				}
				else
				{
					num = 0;
				}
			}
			result = num;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			result = 0;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public bool ValidateGLAccountsMapping(int shopId, DateTime ClosingDate, DateTime fromdate)
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("integrated_with_gl"), "f"), "1", TextCompare: true) != 0)
			{
				goto IL_01ca;
			}
			string strSql = "SELECT config_value FROM tblShopConfiguration WHERE  (config_name = 'isGLIntegratedForShop') AND (shop_id = " + Conversions.ToString(shopId) + ")";
			DALReports dALReports = new DALReports();
			DataRow dataRow = dALReports.ReturnDataRow(strSql);
			ShopDailyPOSClosing shopDailyPOSClosing = new ShopDailyPOSClosing();
			if (dataRow == null)
			{
				return false;
			}
			if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])) | !Convert.ToBoolean(RuntimeHelpers.GetObjectValue(dataRow[0])))
			{
				goto IL_01ca;
			}
			if (ValidateGLAcc(shopId))
			{
				string text = ValidateCustomerMapping(ClosingDate, shopId, fromdate);
				if (text.ToString().Length > 0)
				{
					text = GetMessageString("gstrMsgUnMapppedCust1") + "\r\n" + text + GetMessageString("gstrMsgUnMapppedCust2");
					throw new Exception(text);
				}
				if (shopDailyPOSClosing.funGetCreditCardSale(shopId, GetLastClosing(shopId)))
				{
					string empty = string.Empty;
					empty = new IntegrationDAL().funGetShopConfigValue("gl_acc_cr_card_rec", shopId);
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(empty, "0", TextCompare: true) == 0)
					{
						empty = "";
					}
					if (empty == null)
					{
						throw new Exception(GetMessageString("gstrMsgCreditCardAccReq"));
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(empty.ToString().Trim(), string.Empty, TextCompare: true) == 0)
					{
						throw new Exception(GetMessageString("gstrMsgCreditCardAccReq"));
					}
				}
				goto IL_01ca;
			}
			goto end_IL_0002;
			IL_01ca:
			return true;
			end_IL_0002:;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		bool result = default(bool);
		return result;
	}

	public string ValidateCustomerMapping(DateTime dtTransDate, int MshopID, DateTime FromDate)
	{
		string text = "";
		try
		{
			IntegrationDAL integrationDAL = new IntegrationDAL();
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("integrated_with_gl"), "f"), "1", TextCompare: true) == 0)
			{
				text = integrationDAL.funValidateCashCustomerMapping(dtTransDate, MshopID, FromDate);
				if (text == null)
				{
					text = "";
				}
				if (text.ToString().Length > 0)
				{
					return text;
				}
				text = integrationDAL.funValidateCrCustomerMapping(MshopID, FromDate, dtTransDate);
				if (text == null)
				{
					text = "";
				}
				if (text.ToString().Length > 0)
				{
					return text;
				}
			}
			return text;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public string funValidateCustReceiptMapping(int MshopID, DateTime FromDate, DateTime ToDate)
	{
		SqlCommand sqlCommand = new SqlCommand();
		DataTable dataTable = new DataTable();
		DataTable dataTable2 = new DataTable();
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		checked
		{
			try
			{
				string commandText = " SELECT Distinct tblMemberInfo.shop_id, tblMemberInfo.member_no,tblMemberInfo.member_name,  tblMemberReceipts.transaction_date, tblMemberInfo.gl_acc_member FROM   tblMemberReceipts INNER JOIN  tblMemberInfo ON tblMemberReceipts.member_id = tblMemberInfo.member_id AND tblMemberReceipts.MemberShop_Id = tblMemberInfo.shop_id  Where tblMemberReceipts.payment_type_id<>3 and tblMemberReceipts.Shop_id=" + Conversions.ToString(MshopID) + " and  tblMemberReceipts.transaction_date  BETWEEN '" + Strings.Format(FromDate, "yyyy-MM-dd hh:mm:ss tt") + "' AND '" + Strings.Format(ToDate, "yyyy-MM-dd hh:mm:ss tt") + "'  and (tblMemberInfo.gl_acc_member=0 OR tblMemberInfo.gl_acc_member is null or tblMemberInfo.gl_acc_member='') ";
				sqlCommand.CommandText = commandText;
				sqlCommand.Connection = sqlConnection;
				SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(sqlCommand);
				sqlDataAdapter.Fill(dataTable2);
				string text = string.Empty;
				if (dataTable2.Rows.Count > 0)
				{
					text += "[";
					for (int i = 0; i < dataTable2.Rows.Count; i++)
					{
						text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text, dataTable2.Rows[i]["member_name"]));
						text += ",";
					}
					if (text.ToString().Length > 0)
					{
						text = Strings.Left(text, text.Length - 1);
						return text + "]\r\n";
					}
				}
				return text;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
			finally
			{
				sqlConnection.Close();
			}
		}
	}

	public string GetMessageString(string key)
	{
		string result;
		try
		{
			DataTable dataTable = (DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetLanguageBasedControlList.ToString()];
			DataRow[] array = dataTable.Select("[Control Name]='" + key + "'");
			DataRow[] array2 = array;
			int num = 0;
			if (num < array2.Length)
			{
				DataRow dataRow = array2[num];
				result = ((Strings.Len(RuntimeHelpers.GetObjectValue(dataRow[global::Utility.Utility.gstrSystemLanguage])) != 0) ? Conversions.ToString(dataRow[global::Utility.Utility.gstrSystemLanguage]) : ("No data defined against " + key));
			}
			else
			{
				result = "No data defined against " + key;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			result = "No data defined against " + key;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public bool ValidateGLAcc(int MshopID)
	{
		try
		{
			IntegrationDAL integrationDAL = new IntegrationDAL();
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("integrated_with_gl"), "f"), "1", TextCompare: true) == 0)
			{
				return ValidateGLAccounts(MshopID);
			}
			return true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public DateTime GetLastClosing(int ShopID, string SourceDate = "")
	{
		DALReports dALReports = new DALReports();
		DateTime result = default(DateTime);
		try
		{
			string strSql = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(SourceDate, "", TextCompare: true) == 0) ? (" Select max(Dated) as Closing_Date from tblDefShopOpenBalance Where shop_id = '" + Conversions.ToString(ShopID) + "' AND closing_balance is not null GROUP BY shop_id ") : (" Select max(Dated) as closing_date from tblDefShopOpenBalance  Where Dated <'" + Strings.Format(Conversions.ToDate(SourceDate), "yyyy-MM-dd hh:mm:ss tt") + "'  AND shop_id ='" + Conversions.ToString(ShopID) + "'"));
			DataRow dataRow = dALReports.ReturnDataRow(strSql);
			if (dataRow != null)
			{
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					result = Conversions.ToDate(global::Utility.Utility.GetSystemConfigurationValue("BUSINESS_START_DATE") + " 11:59 PM");
					return result;
				}
				result = Conversions.ToDate(dataRow[0]);
				return result;
			}
			result = Conversions.ToDate(global::Utility.Utility.GetSystemConfigurationValue("BUSINESS_START_DATE") + " 11:59 PM");
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
		finally
		{
			string strSql = null;
			dALReports = null;
			DataRow dataRow = null;
		}
		return result;
	}

	public bool IsIntegratedWithGL(SqlTransaction objTrans, int ShopId)
	{
		bool result = default(bool);
		try
		{
			string strSql = "SELECT config_value FROM tblShopConfiguration WHERE  (config_name = 'isGLIntegratedForShop') AND (shop_id = " + Conversions.ToString(ShopId) + ")";
			DALReports dALReports = new DALReports();
			DataRow dataRow = dALReports.ReturnDataRow(strSql);
			if (dataRow != null)
			{
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])) | !Convert.ToBoolean(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					result = false;
				}
				else
				{
					IntegrationDAL integrationDAL = new IntegrationDAL();
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("integrated_with_gl"), "f"), "1", TextCompare: true) == 0)
					{
						result = true;
					}
				}
			}
			else
			{
				result = false;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			result = false;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public bool FunGlVoucherForNonCustomerSales(SqlTransaction trans)
	{
		try
		{
			SqlCommand sqlCommand = new SqlCommand();
			DataTable dataTable = new DataTable();
			double num = 0.0;
			double num2 = 0.0;
			string text = "";
			double num3 = 0.0;
			double num4 = 0.0;
			double num5 = 0.0;
			double num6 = 0.0;
			double num7 = 0.0;
			double num8 = 0.0;
			string empty = string.Empty;
			empty = " SELECT  SUM(tblSales.Cash_amt) AS CashAmount, SUM(tblSales.Card_amt) AS CreditCardAmount, SUM(tblSales.NT_amount) AS NetAmount, Sum(tblSales.CreditAmount) As creditAmount , SUM(tblSales.Gift_Card_amt) AS GiftCardAmount,'' as adjustment_comments  FROM  tblSales LEFT OUTER JOIN tblMemberInfo ON tblSales.member_id = tblMemberInfo.member_id  and tblSales.membershopId = tblMemberInfo.shop_id  WHERE ((ISNULL(tblSales.member_id, 0) = 0) OR (ISNULL(tblSales.member_id, 0) > 0 and IsNull(tblMemberInfo.allow_credit,0)=0))  AND (tblSales.sale_date  BETWEEN '" + Strings.Format(date1, "yyyy-MM-dd hh:mm:ss tt") + "' AND '" + Strings.Format(date2, "yyyy-MM-dd hh:mm:ss tt") + "') AND  (tblSales.shop_id = " + Conversions.ToString(ShopId) + ")";
			sqlCommand.CommandText = empty;
			sqlCommand.Connection = trans.Connection;
			sqlCommand.Transaction = trans;
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(sqlCommand);
			sqlDataAdapter.Fill(dataTable);
			if (dataTable.Rows.Count == 0)
			{
				return true;
			}
			num6 = Conversion.Val(dataTable.Rows[0]["CashAmount"].ToString());
			num7 = Conversion.Val(dataTable.Rows[0]["CreditCardAmount"].ToString());
			num3 = Conversion.Val(dataTable.Rows[0]["NetAmount"].ToString());
			num8 = Conversion.Val(dataTable.Rows[0]["creditAmount"].ToString());
			num5 = Conversion.Val(dataTable.Rows[0]["GiftCardAmount"].ToString());
			text = dataTable.Rows[0]["adjustment_comments"].ToString();
			if (num3 == 0.0)
			{
				return true;
			}
			if (num8 > 0.0)
			{
				DataTable dataTable2 = new DataTable();
				empty = " select top 1 m.member_name from tblSales s   inner join tblMemberInfo m on s.member_id = m.member_id and s.membershopId = m.shop_id  where (s.sale_date  BETWEEN '" + Strings.Format(date1, "yyyy-MM-dd hh:mm:ss tt") + "' AND '" + Strings.Format(date2, "yyyy-MM-dd hh:mm:ss tt") + "') AND  (s.shop_id = " + Conversions.ToString(ShopId) + ") and   s.CreditAmount > 0 and IsNull(m.allow_credit,0) = 0 ";
				sqlCommand.CommandText = empty;
				sqlCommand.Connection = trans.Connection;
				sqlCommand.Transaction = trans;
				sqlDataAdapter = new SqlDataAdapter(sqlCommand);
				sqlDataAdapter.Fill(dataTable2);
				throw new Exception("101");
			}
			dataTable = null;
			dataTable = new DataTable("dtVat");
			empty = " SELECT sum(isnull(tblsaleslineItems.vatchargedperunit,0)  *  (tblSalesLineItems.qty / case isnull(tblSalesLineItems.pro_weight,0) when 0 then 1 else tblSalesLineItems.pro_weight end ))  AS VatAmount   FROM  tblSales INNER JOIN  tblSalesLineItems ON tblSales.shop_id = tblSalesLineItems.shop_id AND tblSales.sale_id = tblSalesLineItems.sale_id LEFT OUTER JOIN  tblMemberInfo ON tblSales.member_id = tblMemberInfo.member_id  and tblSales.membershopId = tblMemberInfo.shop_id  WHERE ((ISNULL(tblSales.member_id, 0) = 0) OR (ISNULL(tblSales.member_id, 0) > 0 and IsNull(tblMemberInfo.allow_credit,0)=0))  AND (tblSales.sale_date  BETWEEN '" + Strings.Format(date1, "yyyy-MM-dd hh:mm:ss tt") + "' AND '" + Strings.Format(date2, "yyyy-MM-dd hh:mm:ss tt") + "') AND  (tblSales.shop_id = " + Conversions.ToString(ShopId) + ") ";
			sqlCommand.CommandText = empty;
			sqlCommand.Connection = trans.Connection;
			sqlCommand.Transaction = trans;
			sqlDataAdapter = new SqlDataAdapter(sqlCommand);
			sqlDataAdapter.Fill(dataTable);
			num4 = Conversion.Val(dataTable.Rows[0]["VatAmount"].ToString());
			if (num4 != 0.0)
			{
				num3 -= num4;
			}
			Comments = "Cash Sale";
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, "", TextCompare: true) != 0)
			{
				Comments = Comments + "," + text;
			}
			strVType = "SV";
			master_dtlCode = glCashInHand_Acc;
			if (!funSaveVoucherMaster(trans))
			{
				return false;
			}
			if (num3 > 0.0)
			{
				Comments = "Sales";
				dtlCode = Conversions.ToString(glSale_Acc);
				cr_Amount = num3;
				dr_Amount = 0.0;
				num2 = cr_Amount;
			}
			else
			{
				Comments = "Sales Return";
				dtlCode = Conversions.ToString(glSale_Acc);
				dr_Amount = num3;
				cr_Amount = 0.0;
				num = ((!(dr_Amount > 0.0)) ? (dr_Amount * -1.0) : dr_Amount);
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, "", TextCompare: true) != 0)
			{
				Comments = Comments + "," + text;
			}
			if (!funSaveVoucherDetail(trans))
			{
				return false;
			}
			if (num4 > 0.0)
			{
				Comments = "Vat";
				dtlCode = Conversions.ToString(glVat_Acc);
				cr_Amount = num4;
				dr_Amount = 0.0;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, "", TextCompare: true) != 0)
				{
					Comments = Comments + "," + text;
				}
				num2 += cr_Amount;
			}
			else if (num4 < 0.0)
			{
				Comments = "Vat Return";
				dtlCode = Conversions.ToString(glVat_Acc);
				dr_Amount = -1.0 * num4;
				cr_Amount = 0.0;
				num += dr_Amount;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, "", TextCompare: true) != 0)
				{
					Comments = Comments + "," + text;
				}
			}
			if (num4 != 0.0 && !funSaveVoucherDetail(trans))
			{
				return false;
			}
			if (num6 != 0.0)
			{
				if (num6 > 0.0)
				{
					Comments = "Cash Sale";
					dtlCode = Conversions.ToString(glCashInHand_Acc);
					cr_Amount = 0.0;
					dr_Amount = num6;
					num += dr_Amount + num8;
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, "", TextCompare: true) != 0)
					{
						Comments = Comments + "," + text;
					}
				}
				else
				{
					Comments = "Cash Sale Return";
					dtlCode = Conversions.ToString(glCashInHand_Acc);
					dr_Amount = 0.0;
					cr_Amount = num6;
					num2 += cr_Amount * -1.0;
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, "", TextCompare: true) != 0)
					{
						Comments = Comments + "," + text;
					}
				}
				if (!funSaveVoucherDetail(trans))
				{
					return false;
				}
			}
			if (num5 != 0.0)
			{
				if (num5 > 0.0)
				{
					Comments = "Gift card";
					dtlCode = Conversions.ToString(glGitCard_Acc);
					cr_Amount = 0.0;
					dr_Amount = num5;
					num += Math.Round(num5, global::Utility.Utility.gintAmountRound);
				}
				else
				{
					Comments = "Gift card";
					dtlCode = Conversions.ToString(glGitCard_Acc);
					cr_Amount = -1.0 * num5;
					dr_Amount = 0.0;
					num2 += Math.Round(-1.0 * num5, global::Utility.Utility.gintAmountRound);
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, "", TextCompare: true) != 0)
				{
					Comments = Comments + "," + text;
				}
				if (!funSaveVoucherDetail(trans))
				{
					return false;
				}
			}
			if (num7 != 0.0)
			{
				string commandText = "SELECT COUNT(*) FROM (SELECT sc.tenderid FROM tblSalesCashTenders sc RIGHT JOIN tblsales s ON s.Sale_ID = sc.saleid WHERE s.sale_date BETWEEN '" + Strings.Format(date1, "yyyy-MM-dd hh:mm:ss tt") + "' AND '" + Strings.Format(date2, "yyyy-MM-dd hh:mm:ss tt") + "' AND sc.shopid = " + Conversions.ToString(ShopId) + " AND s.shop_id = " + Conversions.ToString(ShopId) + " GROUP BY sc.tenderid) AS uniqueTenders;";
				double num9 = Conversions.ToDouble(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null))), 0, RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null))));
				empty = ((num9 != 1.0) ? ("SELECT \r\n    c.credit_card_id AS Credit_Card_Id, \r\n    sum(sct.TenderAmount) AS Card_Amt \r\nFROM\r\n    tblSales AS s\r\nLEFT JOIN \r\n    tblMemberInfo AS m ON s.member_id = m.member_id AND s.membershopId = m.shop_id\r\nLEFT JOIN \r\n    tblSalesCashTenders AS sct ON s.sale_id = sct.SaleID and s.shop_id = sct.ShopID\r\nJOIN\r\n    tblDefCreditCards AS c ON sct.TenderID = c.credit_card_id\r\nWHERE\r\n    s.sale_date BETWEEN '" + Strings.Format(date1, "yyyy-MM-dd HH:mm:ss") + "' AND '" + Strings.Format(date2, "yyyy-MM-dd HH:mm:ss") + "' \r\n    AND s.shop_id = " + Conversions.ToString(ShopId) + " and IsNull(m.allow_credit,0)=0 \r\nGROUP BY\r\n    c.credit_card_id") : (" select isnull(credit_card_id, 0) as Credit_Card_Id, sum(card_amt) as Card_Amt from tblSales   LEFT OUTER JOIN tblMemberInfo ON tblSales.member_id = tblMemberInfo.member_id  and tblSales.membershopId = tblMemberInfo.shop_id  WHERE ((ISNULL(tblSales.member_id, 0) = 0) OR (ISNULL(tblSales.member_id, 0) > 0 and IsNull(tblMemberInfo.allow_credit,0)=0))  and  isnull(credit_card_id, 0) > 0 AND (tblSales.sale_date  BETWEEN '" + Strings.Format(date1, "yyyy-MM-dd hh:mm:ss tt") + "' AND '" + Strings.Format(date2, "yyyy-MM-dd hh:mm:ss tt") + "') AND  (tblSales.shop_id = " + Conversions.ToString(ShopId) + ")  group by credit_card_id"));
				DataTable dataTable3 = new DataTable();
				sqlCommand.CommandText = empty;
				sqlCommand.Connection = trans.Connection;
				sqlCommand.Transaction = trans;
				sqlDataAdapter = new SqlDataAdapter(sqlCommand);
				sqlDataAdapter.Fill(dataTable3);
				foreach (DataRow row in dataTable3.Rows)
				{
					double num10 = 0.0;
					int num11 = ReadCredCard(Conversion.Val(row["credit_card_id"].ToString()), ShopId);
					if (num11 <= 0)
					{
						continue;
					}
					num10 = Math.Round(Conversion.Val(row["Card_Amt"].ToString()), global::Utility.Utility.gintAmountRound);
					if (num10 > 0.0)
					{
						Comments = "Credit Card Sale ";
						dtlCode = Conversions.ToString(num11);
						cr_Amount = 0.0;
						dr_Amount = num10;
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, "", TextCompare: true) != 0)
						{
							Comments = Comments + "," + text;
						}
						num += dr_Amount;
					}
					else if (num10 < 0.0)
					{
						Comments = "Credit Card Sale Return";
						dtlCode = Conversions.ToString(num11);
						dr_Amount = 0.0;
						cr_Amount = num10;
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, "", TextCompare: true) != 0)
						{
							Comments = Comments + "," + text;
						}
						num2 = ((!(cr_Amount < 0.0)) ? (num2 + Math.Round(cr_Amount, global::Utility.Utility.gintAmountRound)) : (num2 + Math.Round(Math.Abs(cr_Amount), global::Utility.Utility.gintAmountRound)));
					}
					if (num10 != 0.0 && !funSaveVoucherDetail(trans))
					{
						return false;
					}
					num7 -= num10;
				}
				if (num7 > 0.0)
				{
					Comments = "Credit Card Sale ";
					dtlCode = Conversions.ToString(glCreditCard_Acc);
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, "", TextCompare: true) != 0)
					{
						Comments = Comments + "," + text;
					}
					cr_Amount = 0.0;
					dr_Amount = num7;
					num += dr_Amount;
				}
				else if (num7 < 0.0)
				{
					Comments = "Credit Card Sale Return";
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, "", TextCompare: true) != 0)
					{
						Comments = Comments + "," + text;
					}
					dtlCode = Conversions.ToString(glCreditCard_Acc);
					dr_Amount = 0.0;
					cr_Amount = num7;
					num2 = ((!(cr_Amount < 0.0)) ? (num2 + Math.Round(cr_Amount, global::Utility.Utility.gintAmountRound)) : (num2 + Math.Round(Math.Abs(cr_Amount), global::Utility.Utility.gintAmountRound)));
				}
				if (num7 != 0.0 && !funSaveVoucherDetail(trans))
				{
					return false;
				}
			}
			if (Math.Round(num, global::Utility.Utility.gintAmountRound) != Math.Round(num2, global::Utility.Utility.gintAmountRound))
			{
				throw new Exception("Critical failure, Voucher is unbalanced due to unspecified reason|ERROR: ON " + frmPrgBar.lblStatus.Text.ToString() + " at Shop_ID= " + ShopId);
			}
			return true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	/// <summary>
	///  Method will be used add voucher for all customer based sales
	///  </summary>
	/// <param name="trans"></param>
	/// <returns></returns>
	/// <remarks>15-Jan-2012        R@!                      CR# 3798     GL Integration: Change require to add VAT impact in vouchers</remarks>
	public bool FunGlVoucherForCustomerSales(SqlTransaction trans)
	{
		try
		{
			SqlCommand sqlCommand = new SqlCommand();
			DataTable dataTable = new DataTable();
			double num = 0.0;
			double num2 = 0.0;
			double num3 = 0.0;
			double num4 = 0.0;
			double num5 = 0.0;
			double num6 = 0.0;
			double num7 = 0.0;
			string empty = string.Empty;
			empty = " SELECT  isnull(adjustment_comments,'') as adjustment_comments,   tblSales.sale_id, tblSales.member_id, tblMemberInfo.gl_acc_member, ISNULL(tblSales.credit_card_id, 0) AS credit_card_id, SUM(tblSales.Cash_amt)  AS CashAmount, SUM(tblSales.Card_amt) AS CreditCardAmount, SUM(tblSales.NT_amount) AS NetAmount, SUM(tblSales.Gift_Card_amt) AS GiftCardAmount  FROM tblSales INNER JOIN tblMemberInfo ON tblSales.member_id = tblMemberInfo.member_id AND tblSales.memberShopID = tblMemberInfo.shop_id  WHERE     (ISNULL(tblSales.member_id, 0) > 0) and  tblMemberInfo.allow_credit=1  AND (tblSales.sale_date  BETWEEN '" + Strings.Format(date1, "yyyy-MM-dd hh:mm:ss tt") + "' AND '" + Strings.Format(date2, "yyyy-MM-dd hh:mm:ss tt") + "') AND  (tblSales.shop_id = " + Conversions.ToString(ShopId) + ")  GROUP BY tblSales.shop_id, tblSales.sale_id, tblSales.member_id, tblMemberInfo.gl_acc_member, tblSales.credit_card_id,adjustment_comments ";
			sqlCommand.CommandText = empty;
			sqlCommand.Connection = trans.Connection;
			sqlCommand.Transaction = trans;
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(sqlCommand);
			sqlDataAdapter.Fill(dataTable);
			if (dataTable.Rows.Count == 0)
			{
				return true;
			}
			int num8 = default(int);
			foreach (DataRow row in dataTable.Rows)
			{
				saleid = Conversions.ToString(Conversion.Val(row["sale_id"].ToString()));
				num6 = Conversion.Val(row["CashAmount"].ToString());
				num7 = Conversion.Val(row["CreditCardAmount"].ToString());
				num4 = Conversion.Val(row["NetAmount"].ToString());
				num3 = Conversion.Val(row["GiftCardAmount"].ToString());
				string text = row["adjustment_comments"].ToString();
				DataTable dataTable2 = new DataTable("dtVat");
				empty = " SELECT sum(isnull(tblsaleslineItems.vatchargedperunit,0)  *  (tblSalesLineItems.qty / case isnull(tblSalesLineItems.pro_weight,0) when 0 then 1 else tblSalesLineItems.pro_weight end )) AS VatAmount  FROM   tblSales INNER JOIN  tblSalesLineItems ON tblSales.shop_id = tblSalesLineItems.shop_id AND tblSales.sale_id = tblSalesLineItems.sale_id  WHERE(ISNULL(tblSales.member_id, 0) > 0) and tblSales.Sale_id=" + Conversions.ToString(Conversion.Val(row["sale_id"].ToString())) + " AND (tblSales.shop_id = " + Conversions.ToString(ShopId) + ") ";
				sqlCommand.CommandText = empty;
				sqlCommand.Connection = trans.Connection;
				sqlCommand.Transaction = trans;
				sqlDataAdapter = new SqlDataAdapter(sqlCommand);
				sqlDataAdapter.Fill(dataTable2);
				num5 = Conversion.Val(dataTable2.Rows[0]["VatAmount"].ToString());
				num5 = Math.Round(Conversion.Val(dataTable2.Rows[0]["VatAmount"].ToString()), global::Utility.Utility.gintAmountRound);
				if (num5 != 0.0)
				{
					num4 -= num5;
				}
				Comments = "Customer Sale Ref no: " + Conversions.ToString(Conversion.Val(row["sale_id"].ToString()));
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, "", TextCompare: true) != 0)
				{
					Comments = Comments + "," + text;
				}
				strVType = "SV";
				if (!funSaveVoucherMaster(trans))
				{
					return false;
				}
				if (num4 > 0.0)
				{
					Comments = "Customer Sale Ref no: " + Conversions.ToString(Conversion.Val(row["sale_id"].ToString()));
					dtlCode = Conversions.ToString(glSale_Acc);
					cr_Amount = num4;
					dr_Amount = 0.0;
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, "", TextCompare: true) != 0)
					{
						Comments = Comments + "," + text;
					}
					num2 = Math.Round(cr_Amount, global::Utility.Utility.gintAmountRound);
				}
				else
				{
					Comments = "Customer Sale Return Ref no: " + Conversions.ToString(Conversion.Val(row["sale_id"].ToString()));
					dtlCode = Conversions.ToString(glSale_Acc);
					dr_Amount = num4;
					cr_Amount = 0.0;
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, "", TextCompare: true) != 0)
					{
						Comments = Comments + "," + text;
					}
					num = ((!(dr_Amount > 0.0)) ? Math.Round(dr_Amount * -1.0, global::Utility.Utility.gintAmountRound) : Math.Round(dr_Amount, global::Utility.Utility.gintAmountRound));
				}
				if (!funSaveVoucherDetail(trans))
				{
					return false;
				}
				if (num5 > 0.0)
				{
					Comments = "Customer vat on Sale Ref no: " + Conversions.ToString(Conversion.Val(row["sale_id"].ToString()));
					dtlCode = Conversions.ToString(glVat_Acc);
					cr_Amount = num5;
					dr_Amount = 0.0;
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, "", TextCompare: true) != 0)
					{
						Comments = Comments + "," + text;
					}
					num2 += Math.Round(cr_Amount, global::Utility.Utility.gintAmountRound);
				}
				else if (num5 < 0.0)
				{
					Comments = "Customer vat on Sale return Ref no: " + Conversions.ToString(Conversion.Val(row["sale_id"].ToString()));
					dtlCode = Conversions.ToString(glVat_Acc);
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, "", TextCompare: true) != 0)
					{
						Comments = Comments + "," + text;
					}
					dr_Amount = -1.0 * num5;
					cr_Amount = 0.0;
					num += Math.Round(dr_Amount, global::Utility.Utility.gintAmountRound);
				}
				if (num5 != 0.0 && !funSaveVoucherDetail(trans))
				{
					return false;
				}
				if (num5 + num4 > 0.0)
				{
					Comments = "Customer Sale Ref no: " + Conversions.ToString(Conversion.Val(row["sale_id"].ToString()));
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, "", TextCompare: true) != 0)
					{
						Comments = Comments + "," + text;
					}
					dtlCode = Conversions.ToString(Conversion.Val(row["gl_acc_member"].ToString()));
					cr_Amount = 0.0;
					dr_Amount = num5 + num4;
					num += Math.Round(dr_Amount, global::Utility.Utility.gintAmountRound);
				}
				else
				{
					Comments = "Customer Sale return Ref no: " + Conversions.ToString(Conversion.Val(row["sale_id"].ToString()));
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, "", TextCompare: true) != 0)
					{
						Comments = Comments + "," + text;
					}
					dtlCode = Conversions.ToString(Conversion.Val(row["gl_acc_member"].ToString()));
					dr_Amount = 0.0;
					if ((num4 < 0.0) & (num5 > 0.0))
					{
						cr_Amount = Math.Abs(num4) - num5;
					}
					else
					{
						cr_Amount = num5 + num4;
					}
					num2 = ((!(cr_Amount < 0.0)) ? (num2 + Math.Round(cr_Amount, global::Utility.Utility.gintAmountRound)) : (num2 + Math.Round(cr_Amount * -1.0, global::Utility.Utility.gintAmountRound)));
					if (num2 < 0.0)
					{
						num2 = Math.Round(num2 * -1.0, global::Utility.Utility.gintAmountRound);
					}
				}
				if (Math.Round(num, global::Utility.Utility.gintAmountRound) != Math.Round(num2, global::Utility.Utility.gintAmountRound))
				{
					throw new Exception("Critical failure, Voucher is unbalanced due to unspecified reason|ERROR: ON " + frmPrgBar.lblStatus.Text.ToString() + " against Sale_ID= " + Conversions.ToString(Conversion.Val(row["sale_id"].ToString())) + ", Customer_ID=" + Conversions.ToString(Conversion.Val(row["member_id"].ToString())) + " & Shop_ID=" + ShopId);
				}
				if (!funSaveVoucherDetail(trans))
				{
					return false;
				}
				num = 0.0;
				num2 = 0.0;
				if (num6 + num7 == 0.0)
				{
					continue;
				}
				Comments = "Customer cash receipt for Sale Ref no: " + Conversions.ToString(Conversion.Val(row["sale_id"].ToString()));
				strVType = "CRV";
				master_dtlCode = glCashInHand_Acc;
				if (!funSaveVoucherMaster(trans))
				{
					return false;
				}
				if (num6 + num7 + num3 > 0.0)
				{
					Comments = "Customer cash receipt for sale no " + Conversions.ToString(Conversion.Val(row["sale_id"].ToString()));
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, "", TextCompare: true) != 0)
					{
						Comments = Comments + "," + text;
					}
					dtlCode = Conversions.ToString(Conversion.Val(row["gl_acc_member"].ToString()));
					cr_Amount = num6 + num7 + num3;
					dr_Amount = 0.0;
					num2 = Math.Round(cr_Amount, global::Utility.Utility.gintAmountRound);
				}
				else
				{
					Comments = "Customer cash payment for sale return no " + Conversions.ToString(Conversion.Val(row["sale_id"].ToString()));
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, "", TextCompare: true) != 0)
					{
						Comments = Comments + "," + text;
					}
					dtlCode = Conversions.ToString(Conversion.Val(row["gl_acc_member"].ToString()));
					dr_Amount = num6 + num7 + num3;
					cr_Amount = 0.0;
					num = Math.Round(dr_Amount, global::Utility.Utility.gintAmountRound);
				}
				num = Math.Abs(num);
				num2 = Math.Abs(num2);
				if (!funSaveVoucherDetail(trans))
				{
					return false;
				}
				num = 0.0;
				num2 = 0.0;
				if (num6 + num7 > 0.0)
				{
					Comments = "Customer cash receipt for sale no " + Conversions.ToString(Conversion.Val(row["sale_id"].ToString()));
					dtlCode = Conversions.ToString(Conversion.Val(row["gl_acc_member"].ToString()));
					cr_Amount = num6 + num7;
					dr_Amount = 0.0;
					num2 = Math.Round(cr_Amount, global::Utility.Utility.gintAmountRound);
				}
				else
				{
					Comments = "Customer cash payment for sale return no " + Conversions.ToString(Conversion.Val(row["sale_id"].ToString()));
					dtlCode = Conversions.ToString(Conversion.Val(row["gl_acc_member"].ToString()));
					dr_Amount = num6 + num7;
					cr_Amount = 0.0;
					num = Math.Round(dr_Amount, global::Utility.Utility.gintAmountRound);
				}
				if (num6 > 0.0)
				{
					Comments = "Customer cash receipt for sale no " + Conversions.ToString(Conversion.Val(row["sale_id"].ToString()));
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, "", TextCompare: true) != 0)
					{
						Comments = Comments + "," + text;
					}
					dtlCode = Conversions.ToString(glCashInHand_Acc);
					cr_Amount = 0.0;
					dr_Amount = num6;
					num += Math.Round(dr_Amount, global::Utility.Utility.gintAmountRound);
				}
				else if (num6 < 0.0)
				{
					Comments = "Customer Credit Card payment for sale return no " + Conversions.ToString(Conversion.Val(row["sale_id"].ToString()));
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, "", TextCompare: true) != 0)
					{
						Comments = Comments + "," + text;
					}
					dtlCode = Conversions.ToString(glCashInHand_Acc);
					dr_Amount = 0.0;
					cr_Amount = num6;
					num2 += Math.Round(cr_Amount, global::Utility.Utility.gintAmountRound);
				}
				num = (((num6 != 0.0 || !(num7 < 0.0)) && 0 == 0) ? Math.Abs(num) : num);
				num2 = Math.Abs(num2);
				if (num6 != 0.0 && !funSaveVoucherDetail(trans))
				{
					return false;
				}
				if (num3 != 0.0)
				{
					if (num3 > 0.0)
					{
						Comments = "Gift card redemption against sale no " + Conversions.ToString(Conversion.Val(row["sale_id"].ToString()));
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, "", TextCompare: true) != 0)
						{
							Comments = Comments + "," + text;
						}
						dtlCode = Conversions.ToString(glGitCard_Acc);
						cr_Amount = 0.0;
						dr_Amount = num3;
						num += Math.Round(dr_Amount, global::Utility.Utility.gintAmountRound);
					}
					else
					{
						Comments = "Gift card redemption against sale no " + Conversions.ToString(Conversion.Val(row["sale_id"].ToString()));
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, "", TextCompare: true) != 0)
						{
							Comments = Comments + "," + text;
						}
						dtlCode = Conversions.ToString(glGitCard_Acc);
						cr_Amount = num3;
						dr_Amount = 0.0;
						num2 += Math.Round(cr_Amount, global::Utility.Utility.gintAmountRound);
					}
					if (num3 != 0.0 && !funSaveVoucherDetail(trans))
					{
						return false;
					}
				}
				if (num7 != 0.0)
				{
					num8 = ReadCredCard(Conversion.Val(row["credit_card_id"].ToString()), ShopId);
					if (num8 <= 0)
					{
						num8 = glCreditCard_Acc;
					}
				}
				if (num7 > 0.0)
				{
					Comments = "Customer Credit Card receipt for sale no " + Conversions.ToString(Conversion.Val(row["sale_id"].ToString()));
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, "", TextCompare: true) != 0)
					{
						Comments = Comments + "," + text;
					}
					dtlCode = Conversions.ToString(num8);
					cr_Amount = 0.0;
					dr_Amount = num7;
					num += Math.Round(dr_Amount, global::Utility.Utility.gintAmountRound);
				}
				else if (num7 < 0.0)
				{
					Comments = "Customer Credit Card payment for sale return no " + Conversions.ToString(Conversion.Val(row["sale_id"].ToString()));
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, "", TextCompare: true) != 0)
					{
						Comments = Comments + "," + text;
					}
					dtlCode = Conversions.ToString(num8);
					dr_Amount = 0.0;
					cr_Amount = num7;
					num2 += Math.Round(cr_Amount, global::Utility.Utility.gintAmountRound);
				}
				if (Math.Round(num, global::Utility.Utility.gintAmountRound) != Math.Round(num2, global::Utility.Utility.gintAmountRound))
				{
					throw new Exception("Critical failure, Voucher is unbalanced due to unspecified reason|ERROR: ON " + frmPrgBar.lblStatus.Text.ToString() + " against Sale_ID= " + Conversions.ToString(Conversion.Val(row["sale_id"].ToString())) + ", Customer_ID=" + Conversions.ToString(Conversion.Val(row["member_id"].ToString())) + " & Shop_ID=" + ShopId);
				}
				num = 0.0;
				num2 = 0.0;
				if (num7 != 0.0 && !funSaveVoucherDetail(trans))
				{
					return false;
				}
			}
			return true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public bool funMarkGLShopClosingVoucher(int shop_id, int ClosingId, DateTime ClosingDate, DateTime FromDate, string Remarks, string ShopName = null)
	{
		bool flag = false;
		frmPrgBar = (frmDualProgressBar)global::Utility.Utility.ShowDualProgressBar_Dynamic("frmShopVoucherGeneration", 12, "Initializing....");
		frmPrgBar.PBMain.Maximum = 12;
		frmPrgBar.PB.Maximum = 12;
		checked
		{
			SqlConnection sqlConnection = default(SqlConnection);
			SqlTransaction sqlTransaction = default(SqlTransaction);
			try
			{
				sqlConnection = new SqlConnection(SQLHelper.CON_STR);
				sqlConnection.Open();
				sqlTransaction = sqlConnection.BeginTransaction();
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("integrated_with_gl"), "f"), "1", TextCompare: true) == 0)
				{
					string strSql = "SELECT config_value FROM tblShopConfiguration WHERE  (config_name = 'isGLIntegratedForShop') AND (shop_id = " + Conversions.ToString(shop_id) + ")";
					DALReports dALReports = new DALReports();
					DataRow dataRow = dALReports.ReturnDataRow(strSql);
					ShopDailyPOSClosing shopDailyPOSClosing = new ShopDailyPOSClosing();
					if (dataRow != null && !(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])) | !Convert.ToBoolean(RuntimeHelpers.GetObjectValue(dataRow[0]))))
					{
						frmPrgBar.lblStatus.Text = "Processing " + ShopName;
						frmPrgBar.PB.Value++;
						frmPrgBar.PBMain.Value++;
						Thread.Sleep(500);
						Application.DoEvents();
						ShopId = shop_id;
						if (DateTime.Compare(FromDate, Conversions.ToDate("#12:00:00 AM#")) == 0)
						{
							date1 = FetchPreviousClosingDate(ShopId, sqlTransaction);
						}
						else
						{
							date1 = FromDate;
						}
						VoucherDate = ClosingDate;
						DueDate = ClosingDate;
						date2 = ClosingDate;
						Mode = "Save";
						GLShopCode = funGetShopConfigValue("gl_shop_code");
						vid_List = "";
						glCashInHand_Acc = Conversions.ToInteger(funGetShopConfigValue("gl_acc_cash_in_hand"));
						glSale_Acc = Conversions.ToInteger(funGetShopConfigValue("gl_acc_sale"));
						glCreditCard_Acc = Conversions.ToInteger(funGetShopConfigValue("gl_acc_cr_card_rec"));
						glShopExpense_Acc = Conversions.ToInteger(funGetShopConfigValue("gl_acc_expense"));
						glVat_Acc = (int)Math.Round(Conversion.Val(global::Utility.Utility.GetSystemConfigurationValue("gl_acc_sales_tax_payable").ToString()));
						string systemConfigurationValue = global::Utility.Utility.GetSystemConfigurationValue("gl_giftcardAmount");
						glGitCard_Acc = Conversions.ToInteger(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(systemConfigurationValue, "", TextCompare: true) != 0, systemConfigurationValue, 0));
						if (global::Utility.Utility.gblnDataLogEntry)
						{
							flag = true;
							global::Utility.Utility.gblnDataLogEntry = false;
						}
						frmPrgBar.lblStatus.Text = "Saving -- Non Customer Sales Voucher";
						frmPrgBar.PB.Value++;
						frmPrgBar.PBMain.Value++;
						Thread.Sleep(500);
						Application.DoEvents();
						if (!FunGlVoucherForNonCustomerSales(sqlTransaction))
						{
							return false;
						}
						frmPrgBar.lblStatus.Text = "Saving --Customer Sales Voucher";
						frmPrgBar.PB.Value++;
						frmPrgBar.PBMain.Value++;
						Application.DoEvents();
						Thread.Sleep(500);
						if (!FunGlVoucherForCustomerSales(sqlTransaction))
						{
							return false;
						}
						frmPrgBar.lblStatus.Text = "Saving -- Cost Of Goods Sold Voucher";
						frmPrgBar.PB.Value++;
						frmPrgBar.PBMain.Value++;
						Application.DoEvents();
						Thread.Sleep(500);
						if (!funGLCOGSVoucher(sqlTransaction))
						{
							return false;
						}
						frmPrgBar.lblStatus.Text = "Saving -- Gift Card Topup Voucher";
						frmPrgBar.PB.Value++;
						frmPrgBar.PBMain.Value++;
						Thread.Sleep(500);
						Application.DoEvents();
						if (!FunGlVoucherForGiftCardTopup(sqlTransaction))
						{
							return false;
						}
						frmPrgBar.lblStatus.Text = "Saving --Shop Expense Voucher";
						frmPrgBar.PB.Value++;
						frmPrgBar.PBMain.Value++;
						Application.DoEvents();
						Thread.Sleep(500);
						if (!funGLShopExpenseVoucher(sqlTransaction))
						{
							return false;
						}
						frmPrgBar.lblStatus.Text = "Saving --Cash Receipt Voucher";
						frmPrgBar.PB.Value++;
						frmPrgBar.PBMain.Value++;
						Application.DoEvents();
						Thread.Sleep(500);
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("allowed_customer_receipt"), "True", TextCompare: true) == 0)
						{
							frmPrgBar.lblStatus.Text = "Saving --Cash Receipt Voucher";
							frmPrgBar.PB.Value++;
							frmPrgBar.PBMain.Value++;
							Application.DoEvents();
							Thread.Sleep(500);
							if (!funGLCashReceiptVoucher(sqlTransaction))
							{
								return false;
							}
							frmPrgBar.lblStatus.Text = "Saving--Credit Card Receipt Voucher";
							frmPrgBar.PB.Value++;
							frmPrgBar.PBMain.Value++;
							Application.DoEvents();
							Thread.Sleep(500);
							if (!funGLCrCardRecVoucher(sqlTransaction))
							{
								return false;
							}
						}
						ActivityLog activityLog = new ActivityLog();
						if (global::Utility.Utility.gblnDataLogEntry)
						{
							string mode = Mode;
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(mode, "Save", TextCompare: true) == 0)
							{
								strCompleteVoucher = strVoucherMaster + strEachVoucherDetail;
								activityLog.TableName = "tblGlVoucher";
								activityLog.SQL = strCompleteVoucher;
								activityLog.ShopID = ShopId;
								UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
								strCompleteVoucher = "";
								strVoucherMaster = "";
								strEachVoucherDetail = "";
							}
						}
						if (Voucher_Code_Lst == null)
						{
							Voucher_Code_Lst = "0";
						}
						else if (Voucher_Code_Lst.Trim().Length > 0)
						{
							Voucher_Code_Lst = Strings.Right(Voucher_Code_Lst, Strings.Len(Voucher_Code_Lst) - 1);
						}
						frmPrgBar.lblStatus.Text = "Updating--- Status in Candela";
						frmPrgBar.PB.Value++;
						frmPrgBar.PBMain.Value++;
						Application.DoEvents();
						Thread.Sleep(500);
						strSql = "Update tblDefShopOpenBalance set Voucher_Code_lst = '" + Voucher_Code_Lst + "' where shop_open_balance_id = " + Conversions.ToString(ClosingId) + " and shop_Id=" + Conversions.ToString(shop_id);
						SqlTransaction trans = sqlTransaction;
						string commandText = strSql;
						long RecrodAffected = 0L;
						if (!SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected))
						{
							return false;
						}
						activityLog = new ActivityLog();
						activityLog.SQLType = "UPDATE";
						activityLog.TableName = "tblDefShopOpenBalance";
						activityLog.SQL = strSql;
						activityLog.ShopID = _ShopId;
						frmPrgBar.lblStatus.Text = "Saving-- Log";
						frmPrgBar.PB.Value++;
						frmPrgBar.PBMain.Value++;
						Application.DoEvents();
						Thread.Sleep(500);
						if (!global::Utility.Utility.gblnDataLogEntry)
						{
							strSql = "INSERT INTO tblSQLLog  ([time_stamp],[sql_type], [table_name] ,[sql_statement] ,[shop_id] ,[user_id])  VALUES( getdate()  , '" + activityLog.SQLType.Trim().Replace("'", "''") + "', '" + activityLog.TableName.Trim().Replace("'", "''") + "' , '" + activityLog.SQL.Trim().Replace("'", "''") + "' , " + Conversions.ToString(activityLog.ShopID) + " , " + Conversions.ToString(activityLog.UserID) + ")";
							SqlTransaction trans2 = sqlTransaction;
							string commandText2 = strSql;
							RecrodAffected = 0L;
							SQLHelper.ExecuteNonQuery(trans2, CommandType.Text, commandText2, null, ref RecrodAffected);
						}
						else
						{
							UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
						}
						frmPrgBar.lblStatus.Text = "Saving-- Shop Voucher Generation";
						frmPrgBar.PB.Value++;
						frmPrgBar.PBMain.Value++;
						Application.DoEvents();
						Thread.Sleep(500);
						strSql = "INSERT INTO [tblShopVoucherGeneration]([Shop_Id],[Shop_Closing_Id],[Closing_Date],[Voucher_Date],[Remarks],[VoucherCode_Ref]) values(" + Conversions.ToString(shop_id) + "," + Conversions.ToString(ClosingId) + ",'" + Conversions.ToString(ClosingDate) + "','" + Conversions.ToString(CBOCollectionDAL.GetServerDateTime()) + "','" + Remarks + "','" + Voucher_Code_Lst + "')";
						SqlTransaction trans3 = sqlTransaction;
						string commandText3 = strSql;
						RecrodAffected = 0L;
						if (!SQLHelper.ExecuteNonQuery(trans3, CommandType.Text, commandText3, null, ref RecrodAffected))
						{
							return false;
						}
						activityLog = new ActivityLog();
						activityLog.SQLType = "Insert";
						activityLog.TableName = "tblShopVoucherGeneration";
						activityLog.SQL = strSql;
						activityLog.ShopID = _ShopId;
						UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
						if (flag)
						{
							global::Utility.Utility.gblnDataLogEntry = true;
						}
					}
				}
				sqlTransaction.Commit();
				frmPrgBar.Dispose();
				Application.DoEvents();
				return true;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				sqlTransaction.Rollback();
				throw ex2;
			}
			finally
			{
				if ((sqlConnection != null && sqlConnection.State == ConnectionState.Open) ? true : false)
				{
					sqlConnection.Close();
				}
				frmPrgBar.Dispose();
			}
		}
	}

	private DateTime FetchPreviousClosingDate(int ShopId, SqlTransaction trans)
	{
		string text = "";
		DateTime result = default(DateTime);
		try
		{
			text = "select top 1 transaction_time from tblDefShopOpenBalance ";
			text = text + " where shop_id=" + Conversions.ToString(this.ShopId) + " and (voucher_code_lst is not null or  voucher_code_lst<>'' )";
			text += " order by transaction_time desc ";
			SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, text, null);
			DateTime dateTime = default(DateTime);
			if (sqlDataReader.HasRows)
			{
				while (sqlDataReader.Read())
				{
					dateTime = Conversions.ToDate(sqlDataReader["transaction_time"]);
				}
			}
			result = dateTime;
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Interaction.MsgBox(ex2.Message, MsgBoxStyle.Critical);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public DataTable GetVoucherDetail(string strVoucherCodes, string strcondition = "", string condition = "")
	{
		try
		{
			string empty = string.Empty;
			empty = "select v.voucher_date as [Voucher Date], v.voucher_code as [Voucher Code] ,sum(debit_amount) as [Debit Amount],sum(credit_amount) as [Credit Amount] from tblglvoucher v inner join tblglvoucherdetail vd on v.voucher_id = vd.voucher_id  where v.voucher_code in (" + strVoucherCodes + ") group by v.voucher_date,v.voucher_code";
			SqlDataAdapter instance = new SqlDataAdapter(empty, SQLHelper.CON_STR);
			object obj = new DataTable();
			object[] array = new object[1] { RuntimeHelpers.GetObjectValue(obj) };
			bool[] array2 = new bool[1] { true };
			NewLateBinding.LateCall(instance, null, "Fill", array, null, null, array2, IgnoreReturn: true);
			if (array2[0])
			{
				obj = RuntimeHelpers.GetObjectValue(array[0]);
			}
			return (DataTable)obj;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public bool funGetCreditCardSale(int mShopID, DateTime mLastClosingDate)
	{
		try
		{
			double num = 0.0;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("integrated_with_gl"), "f"), "1", TextCompare: true) == 0)
			{
				string commandText = "Select ISNULL(SUM(tblSales.Card_amt),0) from tblSales Where shop_id=" + Conversions.ToString(mShopID) + " And sale_date > '" + Conversions.ToString(mLastClosingDate) + "'";
				num = Conversions.ToDouble(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null));
				if (num != 0.0)
				{
					return true;
				}
			}
			return false;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public bool FunGlVoucherForGiftCardTopup(SqlTransaction trans)
	{
		try
		{
			SqlCommand sqlCommand = new SqlCommand();
			DataTable dataTable = new DataTable();
			double num = 0.0;
			double num2 = 0.0;
			double num3 = 0.0;
			string empty = string.Empty;
			empty = "select id,Top_up_Amt from tblGiftCardLedger where Top_up_Amt>0 and Sale_Date BETWEEN '" + Strings.Format(date1, "yyyy-MM-dd hh:mm:ss tt") + "' AND '" + Strings.Format(date2, "yyyy-MM-dd hh:mm:ss tt") + "' and sale_Shop_id=" + Conversions.ToString(ShopId);
			sqlCommand.CommandText = empty;
			sqlCommand.Connection = trans.Connection;
			sqlCommand.Transaction = trans;
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(sqlCommand);
			sqlDataAdapter.Fill(dataTable);
			if (dataTable.Rows.Count == 0)
			{
				return true;
			}
			foreach (DataRow row in dataTable.Rows)
			{
				num3 = Conversion.Val(row["Top_up_Amt"].ToString());
				Comments = "Gift Card Sale Ref no: " + Conversions.ToString(Conversion.Val(row["id"].ToString()));
				strVType = "SV";
				if (!funSaveVoucherMaster(trans))
				{
					return false;
				}
				Comments = "Customer Sale Ref no: " + Conversions.ToString(Conversion.Val(row["id"].ToString()));
				dtlCode = Conversions.ToString(glGitCard_Acc);
				cr_Amount = num3;
				dr_Amount = 0.0;
				num2 = Math.Round(cr_Amount, global::Utility.Utility.gintAmountRound);
				if (!funSaveVoucherDetail(trans))
				{
					return false;
				}
				Comments = "debit cash in hand againt gift card: " + Conversions.ToString(Conversion.Val(row["id"].ToString()));
				dtlCode = Conversions.ToString(glCashInHand_Acc);
				cr_Amount = 0.0;
				dr_Amount = num3;
				num2 = Math.Round(cr_Amount, global::Utility.Utility.gintAmountRound);
				if (!funSaveVoucherDetail(trans))
				{
					return false;
				}
			}
			return true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public string FunReadExpenseComments(string FromDate, string ToDate, int ShopId, bool ExpenseWiseMapping, SqlTransaction Trans, string AccountNo)
	{
		string result = default(string);
		try
		{
			string commandText = ((!ExpenseWiseMapping) ? ("SELECT  top 1 tblAccountTransactions.comments    FROM  tblAccountTransactions INNER JOIN tblDefAccountHeads  ON tblAccountTransactions.account_id = tblDefAccountHeads.account_id  INNER JOIN  tblDefShops ON tblAccountTransactions.shop_id = tblDefShops.shop_id  WHERE (tblAccountTransactions.transaction_time between '" + Strings.Format(date1, "yyyy-MM-dd hh:mm:ss tt") + "' AND '" + Strings.Format(date2, "yyyy-MM-dd hh:mm:ss tt") + "') AND  (tblAccountTransactions.shop_id = " + Conversions.ToString(this.ShopId) + ") AND (tblDefAccountHeads.account_type = 'Expense')   and (tblDefAccountHeads.GL_Account_num is null or tblDefAccountHeads.GL_Account_num=0)  GROUP BY tblDefShops.shop_id,tblDefAccountHeads.GL_Account_num,tblAccountTransactions.comments") : (" SELECT   top 1 tblAccountTransactions.comments  FROM  tblAccountTransactions INNER JOIN tblDefAccountHeads   ON tblAccountTransactions.account_id = tblDefAccountHeads.account_id  INNER JOIN  tblDefShops ON tblAccountTransactions.shop_id = tblDefShops.shop_id  WHERE (tblAccountTransactions.transaction_time between '" + Strings.Format(date1, "yyyy-MM-dd hh:mm:ss tt") + "' AND '" + Strings.Format(date2, "yyyy-MM-dd hh:mm:ss tt") + "') AND  (tblAccountTransactions.shop_id = " + Conversions.ToString(this.ShopId) + ")  AND (tblDefAccountHeads.account_type = 'Expense') and (tblDefAccountHeads.GL_Account_num is not null and  tblDefAccountHeads.GL_Account_num<>0)  and tblDefAccountHeads.GL_Account_num=" + AccountNo + ""));
			string text = Conversions.ToString(SQLHelper.ExecuteScaler(Trans, CommandType.Text, commandText, null));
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
