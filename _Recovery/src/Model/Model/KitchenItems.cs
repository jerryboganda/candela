using System.Diagnostics;

namespace Model;

public class KitchenItems
{
	private int _KitchenItemId;

	private int _KitchenId;

	private int _ItemId;

	private bool _IsActive;

	private int _SortOrder;

	private ActivityLog _ActivityLog;

	public int KitchenItemId
	{
		get
		{
			return _KitchenItemId;
		}
		set
		{
			_KitchenItemId = value;
		}
	}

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

	public int ItemId
	{
		get
		{
			return _ItemId;
		}
		set
		{
			_ItemId = value;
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

	[DebuggerNonUserCode]
	public KitchenItems()
	{
	}
}
