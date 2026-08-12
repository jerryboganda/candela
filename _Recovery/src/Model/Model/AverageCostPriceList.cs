using System.Collections.Generic;

namespace Model;

public class AverageCostPriceList
{
	private List<AverageCostPriceItem> _ListOfItems;

	private ActivityLog _ActivityLog;

	public List<AverageCostPriceItem> ListOfItems
	{
		get
		{
			return _ListOfItems;
		}
		set
		{
			_ListOfItems = value;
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

	public AverageCostPriceList()
	{
		_ActivityLog = new ActivityLog();
		_ListOfItems = new List<AverageCostPriceItem>();
	}
}
