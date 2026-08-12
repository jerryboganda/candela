using System;
using Microsoft.VisualBasic.CompilerServices;

namespace Model;

[Serializable]
public class ActivityLog
{
	private int _LogID;

	private string _Source;

	private int _ShopID;

	private string _ShopIDList;

	private string _ScreenTitle;

	private string _FormAction;

	private int _UserID;

	private DateTime _LogDate;

	private string _LogRef;

	private string _RefType;

	private string _LogGroup;

	private string _SQL;

	private string _SQLType;

	private string _TableName;

	public string Source
	{
		get
		{
			return _Source;
		}
		set
		{
			_Source = value;
		}
	}

	public int LogID
	{
		get
		{
			return _LogID;
		}
		set
		{
			_LogID = value;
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
			_ShopIDList = Conversions.ToString(value);
		}
	}

	public string ShopIDList
	{
		get
		{
			return _ShopIDList;
		}
		set
		{
			_ShopIDList = value;
		}
	}

	public string ScreenTitle
	{
		get
		{
			return _ScreenTitle;
		}
		set
		{
			_ScreenTitle = value;
		}
	}

	public string FormAction
	{
		get
		{
			return _FormAction;
		}
		set
		{
			_FormAction = value;
		}
	}

	public int UserID
	{
		get
		{
			return _UserID;
		}
		set
		{
			_UserID = value;
		}
	}

	public DateTime LogDate
	{
		get
		{
			return _LogDate;
		}
		set
		{
			_LogDate = value;
		}
	}

	public string LogRef
	{
		get
		{
			return _LogRef;
		}
		set
		{
			_LogRef = value;
		}
	}

	public string RefType
	{
		get
		{
			return _RefType;
		}
		set
		{
			_RefType = value;
		}
	}

	public string LogGroup
	{
		get
		{
			return _LogGroup;
		}
		set
		{
			_LogGroup = value;
		}
	}

	public string SQL
	{
		get
		{
			return _SQL;
		}
		set
		{
			_SQL = value;
		}
	}

	public string SQLType
	{
		get
		{
			return _SQLType;
		}
		set
		{
			_SQLType = value;
		}
	}

	public string TableName
	{
		get
		{
			return _TableName;
		}
		set
		{
			_TableName = value;
		}
	}

	public ActivityLog()
	{
		_LogID = 0;
		_Source = string.Empty;
		_ShopID = 0;
		_ShopIDList = "";
		_ScreenTitle = string.Empty;
		_FormAction = string.Empty;
		_UserID = 0;
		_LogRef = string.Empty;
		_RefType = string.Empty;
		_LogGroup = string.Empty;
		_SQL = string.Empty;
		_SQLType = string.Empty;
		_TableName = string.Empty;
	}
}
