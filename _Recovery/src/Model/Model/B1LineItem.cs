using System.Diagnostics;

namespace Model;

public class B1LineItem
{
	private string _LineItemCode;

	private string _LineItemName;

	private bool _assortmentEnabled;

	public string LineItemCode
	{
		get
		{
			return _LineItemCode;
		}
		set
		{
			_LineItemCode = value;
		}
	}

	public string LineItemName
	{
		get
		{
			return _LineItemName;
		}
		set
		{
			_LineItemName = value;
		}
	}

	public bool assortmentEnabled
	{
		get
		{
			return _assortmentEnabled;
		}
		set
		{
			_assortmentEnabled = value;
		}
	}

	[DebuggerNonUserCode]
	public B1LineItem()
	{
	}
}
