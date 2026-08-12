using System;
using Microsoft.VisualBasic.CompilerServices;

namespace Model;

public class ProductInventoryLevelAndBlock
{
	private int _ShopID;

	private string _ShopName;

	private string _LineItem;

	private int _CombinationID;

	private int _SizeID;

	private int _ProductInventoryId;

	private string _ProductName;

	private string _TemplateName;

	private int _Min;

	private int _Max;

	private int _Opt;

	private string _strShops;

	private string _strLineItems;

	private string _strProducts;

	private string _strSizes;

	private string _strCombinations;

	private ActivityLog _ActivityLog;

	private double _ReorderPoint;

	private int _Product_Item_id;

	private int _DesnShopID;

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

	public int DesnShopID
	{
		get
		{
			return _DesnShopID;
		}
		set
		{
			_DesnShopID = value;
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

	public string TemplateName
	{
		get
		{
			return _TemplateName;
		}
		set
		{
			_TemplateName = value;
		}
	}

	public string Min
	{
		get
		{
			return Conversions.ToString(_Min);
		}
		set
		{
			_Min = Conversions.ToInteger(value);
		}
	}

	public string Max
	{
		get
		{
			return Conversions.ToString(_Max);
		}
		set
		{
			_Max = Conversions.ToInteger(value);
		}
	}

	public int Opt
	{
		get
		{
			return _Opt;
		}
		set
		{
			_Opt = value;
		}
	}

	public int CombinationID
	{
		get
		{
			return _CombinationID;
		}
		set
		{
			_CombinationID = value;
		}
	}

	public int ProductInventoryId
	{
		get
		{
			return _ProductInventoryId;
		}
		set
		{
			_ProductInventoryId = value;
		}
	}

	public string ProductName
	{
		get
		{
			return _ProductName;
		}
		set
		{
			_ProductName = value;
		}
	}

	public string ShopName
	{
		get
		{
			return _ShopName;
		}
		set
		{
			_ShopName = value;
		}
	}

	public int SizeID
	{
		get
		{
			return _SizeID;
		}
		set
		{
			_SizeID = value;
		}
	}

	public string LineItem
	{
		get
		{
			return _LineItem;
		}
		set
		{
			_LineItem = value;
		}
	}

	public int Reorderpoint
	{
		get
		{
			return checked((int)Math.Round(_ReorderPoint));
		}
		set
		{
			_ReorderPoint = value;
		}
	}

	public int Product_Item_id
	{
		get
		{
			return _Product_Item_id;
		}
		set
		{
			_Product_Item_id = value;
		}
	}

	public ProductInventoryLevelAndBlock()
	{
		_ActivityLog = new ActivityLog();
	}
}
