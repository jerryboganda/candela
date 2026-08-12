using System;

namespace Model;

[Serializable]
public class CreditCard
{
	private int _CreditCardID;

	private string _CreditCardName;

	private string _CreditCardCode;

	private int _SortOrder;

	private string _Comments;

	private string _ISReadOnly;

	private string _ThirdPartyAccount;

	private string _CardType;

	private bool _FinjaCard;

	private ActivityLog _ActivityLog;

	private int _EnteredBy;

	private DateTime _EnteredDate;

	private int _EditedBy;

	private DateTime _EditedDate;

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

	public int CreditCardID
	{
		get
		{
			return _CreditCardID;
		}
		set
		{
			_CreditCardID = value;
		}
	}

	public string CreditCardName
	{
		get
		{
			return _CreditCardName;
		}
		set
		{
			_CreditCardName = value;
		}
	}

	public string CreditCardCode
	{
		get
		{
			return _CreditCardCode;
		}
		set
		{
			_CreditCardCode = value;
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

	public string ISReadonly
	{
		get
		{
			return _ISReadOnly;
		}
		set
		{
			_ISReadOnly = value;
		}
	}

	public string ThirdPartyAccount
	{
		get
		{
			return _ThirdPartyAccount;
		}
		set
		{
			_ThirdPartyAccount = value;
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

	public string CardType
	{
		get
		{
			return _CardType;
		}
		set
		{
			_CardType = value;
		}
	}

	public bool FinjaCard
	{
		get
		{
			return _FinjaCard;
		}
		set
		{
			_FinjaCard = value;
		}
	}

	public CreditCard()
	{
		_ThirdPartyAccount = string.Empty;
		_ActivityLog = new ActivityLog();
	}
}
