using System;
using Microsoft.VisualBasic.CompilerServices;

namespace Model;

public class GiftCardType
{
	private int _ID;

	private string _Name;

	private string _Code;

	private string _Comments;

	private string _Expiry;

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

	public int ID
	{
		get
		{
			return _ID;
		}
		set
		{
			_ID = value;
		}
	}

	public string Name
	{
		get
		{
			return _Name;
		}
		set
		{
			_Name = value;
		}
	}

	public string Expiry
	{
		get
		{
			return _Expiry;
		}
		set
		{
			_Expiry = value;
		}
	}

	public string Code
	{
		get
		{
			return _Code;
		}
		set
		{
			_Code = value;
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

	public GiftCardType()
	{
		_Name = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(string.Empty, string.Empty, TextCompare: false) == 0);
		_Code = string.Empty;
		_Comments = string.Empty;
		_Expiry = string.Empty;
		_ActivityLog = new ActivityLog();
	}
}
