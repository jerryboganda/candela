using System;
using Microsoft.VisualBasic.CompilerServices;

namespace Model;

[Serializable]
public class MultiCurrency
{
	private int _CurrencyID;

	private string _CurrencyName;

	private string _CurrencyCountry;

	private string _ISOCurrencyCode;

	private string _Symbol;

	private string _CultureIdentifier;

	private bool _BaseCurrency;

	private bool _SecondaryCurrency;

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

	public int CurrencyID
	{
		get
		{
			return _CurrencyID;
		}
		set
		{
			_CurrencyID = value;
		}
	}

	public string CurrencyName
	{
		get
		{
			return _CurrencyName;
		}
		set
		{
			_CurrencyName = value;
		}
	}

	public string CurrencyCountry
	{
		get
		{
			return _CurrencyCountry;
		}
		set
		{
			_CurrencyCountry = value;
		}
	}

	public string ISOCurrencyCode
	{
		get
		{
			return _ISOCurrencyCode;
		}
		set
		{
			_ISOCurrencyCode = value;
		}
	}

	public string Symbol
	{
		get
		{
			return _Symbol;
		}
		set
		{
			_Symbol = value;
		}
	}

	public string CultureIdentifier
	{
		get
		{
			return _CultureIdentifier;
		}
		set
		{
			_CultureIdentifier = value;
		}
	}

	public bool BaseCurrency
	{
		get
		{
			return _BaseCurrency;
		}
		set
		{
			_BaseCurrency = value;
		}
	}

	public bool SecondaryCurrency
	{
		get
		{
			return _SecondaryCurrency;
		}
		set
		{
			_SecondaryCurrency = value;
		}
	}

	public MultiCurrency()
	{
		_CurrencyName = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(string.Empty, string.Empty, TextCompare: false) == 0);
		_CurrencyCountry = string.Empty;
		_ISOCurrencyCode = string.Empty;
		_Symbol = string.Empty;
		_CultureIdentifier = string.Empty;
		_ActivityLog = new ActivityLog();
	}
}
