using System.Collections.Generic;

namespace Model;

public class TransferProductToShop
{
	private int _Shop_ID;

	private List<ProductItem> _ProductItems;

	private ActivityLog _ActivityLog;

	public int ShopID
	{
		get
		{
			return _Shop_ID;
		}
		set
		{
			_Shop_ID = value;
		}
	}

	public List<ProductItem> ProductItems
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

	public TransferProductToShop()
	{
		_ActivityLog = new ActivityLog();
	}
}
