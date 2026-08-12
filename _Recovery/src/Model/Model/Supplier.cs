using System;
using System.Collections.Generic;

namespace Model;

public class Supplier
{
	private int _SupplierID;

	private string _SupplierName;

	private string _SupplierCode;

	private string _Phone1;

	private string _Phone2;

	private string _Mobile;

	private string _EMail;

	private string _Fax;

	private string _Address;

	private bool _IsReadOnly;

	private int _SortOrder;

	private string _Comments;

	private string _ContactPerson;

	private string _SupplierNTN;

	private City _SupplierCity;

	private int _ShopID;

	private GLAccount _SupplierGLAccount;

	private ActivityLog _ActivityLog;

	private double _OpeningBalance;

	private DateTime _OpeningDate;

	private List<SuppAcList> _SuppList;

	private GLAccount _AdvanceTaxGLAccount;

	private double _HoldingTaxPerc;

	private DateTime? _EndDate;

	private string _ThirdPartyIntg;

	private int _EnteredBy;

	private DateTime _EnteredDate;

	private int _EditedBy;

	private DateTime _EditedDate;

	private string _GST_Reg_No;

	private string _Company_Name;

	private int _Supp_Region;

	private string _Buss_Reg_No;

	private string _Lead_Time;

	private decimal _Credit_limit;

	private decimal _MOA;

	private string _Terms;

	private string _Remarks;

	private string _Return_Policy;

	private bool _Is_Sub_Supp;

	private bool _Cmb_Po_To_Main;

	private int _main_supp;

	private int _Credit_Days;

	public double OpeningBalance
	{
		get
		{
			return _OpeningBalance;
		}
		set
		{
			_OpeningBalance = value;
		}
	}

	public ActivityLog ActivityLog
	{
		get
		{
			return _ActivityLog;
		}
		set
		{
			_ActivityLog = value;
		}
	}

	public GLAccount SupplierGLAccount
	{
		get
		{
			return _SupplierGLAccount;
		}
		set
		{
			_SupplierGLAccount = value;
		}
	}

	public GLAccount AdvanceTaxGLAccount
	{
		get
		{
			return _AdvanceTaxGLAccount;
		}
		set
		{
			_AdvanceTaxGLAccount = value;
		}
	}

	public City SupplierCity
	{
		get
		{
			return _SupplierCity;
		}
		set
		{
			_SupplierCity = value;
		}
	}

	public string SupplierNTN
	{
		get
		{
			return _SupplierNTN;
		}
		set
		{
			_SupplierNTN = value;
		}
	}

	public string ContactPerson
	{
		get
		{
			return _ContactPerson;
		}
		set
		{
			_ContactPerson = value;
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

	public int SortOrder
	{
		get
		{
			return _SortOrder;
		}
		set
		{
			_SortOrder = value;
		}
	}

	public bool IsReadOnly
	{
		get
		{
			return _IsReadOnly;
		}
		set
		{
			_IsReadOnly = value;
		}
	}

	public string Address
	{
		get
		{
			return _Address;
		}
		set
		{
			_Address = value;
		}
	}

	public string Fax
	{
		get
		{
			return _Fax;
		}
		set
		{
			_Fax = value;
		}
	}

	public string Mobile
	{
		get
		{
			return _Mobile;
		}
		set
		{
			_Mobile = value;
		}
	}

	public string EMail
	{
		get
		{
			return _EMail;
		}
		set
		{
			_EMail = value;
		}
	}

	public string Phone2
	{
		get
		{
			return _Phone2;
		}
		set
		{
			_Phone2 = value;
		}
	}

	public string Phone1
	{
		get
		{
			return _Phone1;
		}
		set
		{
			_Phone1 = value;
		}
	}

	public string SupplierCode
	{
		get
		{
			return _SupplierCode;
		}
		set
		{
			_SupplierCode = value;
		}
	}

	public string SupplierName
	{
		get
		{
			return _SupplierName;
		}
		set
		{
			_SupplierName = value;
		}
	}

	public int SupplierID
	{
		get
		{
			return _SupplierID;
		}
		set
		{
			_SupplierID = value;
		}
	}

	public DateTime OpeningDate
	{
		get
		{
			return _OpeningDate;
		}
		set
		{
			_OpeningDate = value;
		}
	}

	public List<SuppAcList> SuppList
	{
		get
		{
			return _SuppList;
		}
		set
		{
			_SuppList = value;
		}
	}

	public DateTime? EndDate
	{
		get
		{
			return _EndDate;
		}
		set
		{
			_EndDate = value;
		}
	}

	public string ThirdPartyIntg
	{
		get
		{
			return _ThirdPartyIntg;
		}
		set
		{
			_ThirdPartyIntg = value;
		}
	}

	public int EnteredBy
	{
		get
		{
			return _EnteredBy;
		}
		set
		{
			_EnteredBy = value;
		}
	}

	public DateTime EnteredDate
	{
		get
		{
			return _EnteredDate;
		}
		set
		{
			_EnteredDate = value;
		}
	}

	public int EditedBy
	{
		get
		{
			return _EditedBy;
		}
		set
		{
			_EditedBy = value;
		}
	}

	public DateTime EditedDate
	{
		get
		{
			return _EditedDate;
		}
		set
		{
			_EditedDate = value;
		}
	}

	public string GST_Reg_No
	{
		get
		{
			return _GST_Reg_No;
		}
		set
		{
			_GST_Reg_No = value;
		}
	}

	public string Company_Name
	{
		get
		{
			return _Company_Name;
		}
		set
		{
			_Company_Name = value;
		}
	}

	public int Supp_Region
	{
		get
		{
			return _Supp_Region;
		}
		set
		{
			_Supp_Region = value;
		}
	}

	public string Buss_Reg_No
	{
		get
		{
			return _Buss_Reg_No;
		}
		set
		{
			_Buss_Reg_No = value;
		}
	}

	public string Lead_Time
	{
		get
		{
			return _Lead_Time;
		}
		set
		{
			_Lead_Time = value;
		}
	}

	public decimal Credit_limit
	{
		get
		{
			return _Credit_limit;
		}
		set
		{
			_Credit_limit = value;
		}
	}

	public decimal MOA
	{
		get
		{
			return _MOA;
		}
		set
		{
			_MOA = value;
		}
	}

	public string Terms
	{
		get
		{
			return _Terms;
		}
		set
		{
			_Terms = value;
		}
	}

	public string Remarks
	{
		get
		{
			return _Remarks;
		}
		set
		{
			_Remarks = value;
		}
	}

	public string Return_Policy
	{
		get
		{
			return _Return_Policy;
		}
		set
		{
			_Return_Policy = value;
		}
	}

	public bool Is_Sub_Supp
	{
		get
		{
			return _Is_Sub_Supp;
		}
		set
		{
			_Is_Sub_Supp = value;
		}
	}

	public bool Cmb_Po_To_Main
	{
		get
		{
			return _Cmb_Po_To_Main;
		}
		set
		{
			_Cmb_Po_To_Main = value;
		}
	}

	public int main_supp
	{
		get
		{
			return _main_supp;
		}
		set
		{
			_main_supp = value;
		}
	}

	public int Credit_Days
	{
		get
		{
			return _Credit_Days;
		}
		set
		{
			_Credit_Days = value;
		}
	}

	public int ShopID
	{
		get
		{
			return _ShopID;
		}
		set
		{
			_ShopID = value;
		}
	}

	public double HoldingTaxPerc
	{
		get
		{
			return _HoldingTaxPerc;
		}
		set
		{
			_HoldingTaxPerc = value;
		}
	}

	public Supplier()
	{
		_SuppList = new List<SuppAcList>();
		_ActivityLog = new ActivityLog();
	}
}
