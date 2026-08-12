using System;
using Microsoft.VisualBasic.CompilerServices;

namespace Model;

[Serializable]
public class AccountHead
{
	private int _AccountID;

	private string _AccountName;

	private string _AccountCode;

	private int _SortOrder;

	private string _Comments;

	private bool _IsReadOnly;

	private ActivityLog _ActivityLog;

	private string _AccountType;

	private int _ShopID;

	private int _GL_Account_no;

	private int _EnteredBy;

	private DateTime _EnteredDate;

	private int _EditedBy;

	private DateTime _EditedDate;

	public string AccountType
	{
		get
		{
			return _AccountType;
		}
		set
		{
			_AccountType = value;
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

	public int AccountID
	{
		get
		{
			return _AccountID;
		}
		set
		{
			_AccountID = value;
		}
	}

	public string AccountName
	{
		get
		{
			return _AccountName;
		}
		set
		{
			_AccountName = value;
		}
	}

	public string AccountCode
	{
		get
		{
			return _AccountCode;
		}
		set
		{
			_AccountCode = value;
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

	public int GL_Account_no
	{
		get
		{
			return _GL_Account_no;
		}
		set
		{
			_GL_Account_no = value;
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

	public AccountHead()
	{
		_AccountName = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(string.Empty, string.Empty, TextCompare: false) == 0);
		_AccountCode = string.Empty;
		_Comments = string.Empty;
		_AccountType = string.Empty;
		_ActivityLog = new ActivityLog();
	}
}
