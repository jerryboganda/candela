using System.Diagnostics;

namespace Model;

public class B1Products
{
	private string _lineItemCode;

	private string _productCode;

	private string _sizeCode;

	private string _colorCode;

	private string _itemName;

	public string lineItemCode
	{
		get
		{
			return _lineItemCode;
		}
		set
		{
			_lineItemCode = value;
		}
	}

	public string productCode
	{
		get
		{
			return _productCode;
		}
		set
		{
			_productCode = value;
		}
	}

	public string sizeCode
	{
		get
		{
			return _sizeCode;
		}
		set
		{
			_sizeCode = value;
		}
	}

	public string colorCode
	{
		get
		{
			return _colorCode;
		}
		set
		{
			_colorCode = value;
		}
	}

	public string itemName
	{
		get
		{
			return _itemName;
		}
		set
		{
			_itemName = value;
		}
	}

	[DebuggerNonUserCode]
	public B1Products()
	{
	}
}
