using System.Collections.Generic;

namespace Model;

public class BlockProductsforPO
{
	private ActivityLog _ActivityLog;

	private List<ListOfProducts> _ListOfProducts;

	private bool _IsBlocked;

	public bool IsBlocked
	{
		get
		{
			return _IsBlocked;
		}
		set
		{
			_IsBlocked = value;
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

	public List<ListOfProducts> ListOfProducts
	{
		get
		{
			return _ListOfProducts;
		}
		set
		{
			_ListOfProducts = value;
		}
	}

	public BlockProductsforPO()
	{
		_ActivityLog = new ActivityLog();
		_ListOfProducts = new List<ListOfProducts>();
	}
}
