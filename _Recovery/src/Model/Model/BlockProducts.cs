using System.Collections.Generic;

namespace Model;

public class BlockProducts
{
	private List<ProductItem> _ProductItems;

	private List<Shop> _Shops;

	private ActivityLog _ActivityLog;

	private string _CommaSeparatedShops;

	private string _CommaSeparatedItems;

	private bool _BlockProducts;

	private string _strShops;

	private string _strLineItems;

	private string _strProducts;

	private string _strSizes;

	private int _ShopId;

	private string _strCombinations;

	public bool IsBlocked
	{
		get
		{
			return _BlockProducts;
		}
		set
		{
			_BlockProducts = value;
		}
	}

	public string CommaSeparatedItems
	{
		get
		{
			return _CommaSeparatedItems;
		}
		set
		{
			_CommaSeparatedItems = value;
		}
	}

	public string CommasSeparatedShops
	{
		get
		{
			return _CommaSeparatedShops;
		}
		set
		{
			_CommaSeparatedShops = value;
		}
	}

	public List<Shop> Shops
	{
		get
		{
			return _Shops;
		}
		set
		{
			_Shops = value;
		}
	}

	public List<ProductItem> ItemIds
	{
		get
		{
			return _ProductItems;
		}
		set
		{
			_ProductItems = value;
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

	public string strProducts
	{
		get
		{
			return _strProducts;
		}
		set
		{
			_strProducts = value;
		}
	}

	public string strSizes
	{
		get
		{
			return _strSizes;
		}
		set
		{
			_strSizes = value;
		}
	}

	public string strCombinations
	{
		get
		{
			return _strCombinations;
		}
		set
		{
			_strCombinations = value;
		}
	}

	public string strLineItems
	{
		get
		{
			return _strLineItems;
		}
		set
		{
			_strLineItems = value;
		}
	}

	public string strShops
	{
		get
		{
			return _strShops;
		}
		set
		{
			_strShops = value;
		}
	}

	public int ShopID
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

	public BlockProducts()
	{
		_ActivityLog = new ActivityLog();
	}
}
