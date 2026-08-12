using System;
using System.Collections.Generic;

namespace Model;

public class ShopAccountTransaction
{
	private int _AccountRecordID;

	private int _ShopID;

	private int _AccountID;

	private DateTime _TransactionDate;

	private double _Amount;

	private double _GST;

	private string _Comments;

	private int _SaleID;

	private double _CCCommission;

	private string _CreditFor;

	private int _MemberID;

	private int _ErfID;

	private string _TransactionEntity;

	private int _EntityID;

	private DateTime _TransactionTime;

	private string _PosCode;

	private int _CustomerOrderID;

	private bool _IsCreditSales;

	private List<ShopAccountTransaction> _ShopAccountsList;

	private ActivityLog _ActivityLog;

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

	public int AccountRecordID
	{
		get
		{
			return _AccountRecordID;
		}
		set
		{
			_AccountRecordID = value;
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

	public DateTime TransactionDate
	{
		get
		{
			return _TransactionDate;
		}
		set
		{
			_TransactionDate = value;
		}
	}

	public double Amount
	{
		get
		{
			return _Amount;
		}
		set
		{
			_Amount = value;
		}
	}

	public double GST
	{
		get
		{
			return _GST;
		}
		set
		{
			_GST = value;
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

	public int SaleID
	{
		get
		{
			return _SaleID;
		}
		set
		{
			_SaleID = value;
		}
	}

	public int CCCommission
	{
		get
		{
			return checked((int)Math.Round(_CCCommission));
		}
		set
		{
			_CCCommission = value;
		}
	}

	public string CreditFor
	{
		get
		{
			return _CreditFor;
		}
		set
		{
			_CreditFor = value;
		}
	}

	public int MemberID
	{
		get
		{
			return _MemberID;
		}
		set
		{
			_MemberID = value;
		}
	}

	public int ErfID
	{
		get
		{
			return _ErfID;
		}
		set
		{
			_ErfID = value;
		}
	}

	public string TransactionEntity
	{
		get
		{
			return _TransactionEntity;
		}
		set
		{
			_TransactionEntity = value;
		}
	}

	public int EntityID
	{
		get
		{
			return _EntityID;
		}
		set
		{
			_EntityID = value;
		}
	}

	public DateTime TransactionTime
	{
		get
		{
			return _TransactionTime;
		}
		set
		{
			_TransactionTime = value;
		}
	}

	public string PosCode
	{
		get
		{
			return _PosCode;
		}
		set
		{
			_PosCode = value;
		}
	}

	public int CustomerOrderID
	{
		get
		{
			return _CustomerOrderID;
		}
		set
		{
			_CustomerOrderID = value;
		}
	}

	public bool IsCreditSales
	{
		get
		{
			return _IsCreditSales;
		}
		set
		{
			_IsCreditSales = value;
		}
	}

	public List<ShopAccountTransaction> ShopAccountsList
	{
		get
		{
			return _ShopAccountsList;
		}
		set
		{
			_ShopAccountsList = value;
		}
	}

	public ShopAccountTransaction()
	{
		_ActivityLog = new ActivityLog();
	}
}
