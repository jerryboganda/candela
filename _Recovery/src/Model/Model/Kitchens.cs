using System.Collections.Generic;
using System.Diagnostics;

namespace Model;

public class Kitchens
{
	private int _KitchenId;

	private string _KitchenCode;

	private string _KitchenName;

	private bool _IsActive;

	private int _SortOrder;

	private string _PrinterName;

	private ActivityLog _ActivityLog;

	private List<KitchenItems> _KitchenItems;

	private int _NoOfCopiesForKitchen;

	public int KitchenId
	{
		get
		{
			return _KitchenId;
		}
		set
		{
			_KitchenId = value;
		}
	}

	public string KitchenCode
	{
		get
		{
			return _KitchenCode;
		}
		set
		{
			_KitchenCode = value;
		}
	}

	public string KitchenName
	{
		get
		{
			return _KitchenName;
		}
		set
		{
			_KitchenName = value;
		}
	}

	public bool IsActive
	{
		get
		{
			return _IsActive;
		}
		set
		{
			_IsActive = value;
		}
	}

	public int SortOrder
	{
		get
		{
			return _SortOrder;
		}
		set
		{
			_SortOrder = value;
		}
	}

	public string PrinterName
	{
		get
		{
			return _PrinterName;
		}
		set
		{
			_PrinterName = value;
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

	public List<KitchenItems> KitchenItems
	{
		get
		{
			return _KitchenItems;
		}
		set
		{
			_KitchenItems = value;
		}
	}

	public int NoOfCopiesForKitchen
	{
		get
		{
			return _NoOfCopiesForKitchen;
		}
		set
		{
			_NoOfCopiesForKitchen = value;
		}
	}

	[DebuggerNonUserCode]
	public Kitchens()
	{
	}
}
