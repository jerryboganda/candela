using System.Collections.Generic;

namespace Model;

public class WorkOrderQtyDetail
{
	private int _WorkOrderId;

	private int _WOQtyId;

	private int _ProductItemId;

	private int _ColorId;

	private int _SizeId;

	private int _Quantity;

	private List<QtyDetail> _SizeQtyDetailList;

	private ActivityLog _ActivityLog;

	public List<QtyDetail> SizeQtyDetailList
	{
		get
		{
			return _SizeQtyDetailList;
		}
		set
		{
			_SizeQtyDetailList = value;
		}
	}

	public int WorkOrderId
	{
		get
		{
			return _WorkOrderId;
		}
		set
		{
			_WorkOrderId = value;
		}
	}

	public int WOQtyId
	{
		get
		{
			return _WOQtyId;
		}
		set
		{
			_WOQtyId = value;
		}
	}

	public int ProductItemId
	{
		get
		{
			return _ProductItemId;
		}
		set
		{
			_ProductItemId = value;
		}
	}

	public int ColorId
	{
		get
		{
			return _ColorId;
		}
		set
		{
			_ColorId = value;
		}
	}

	public int SizeId
	{
		get
		{
			return _SizeId;
		}
		set
		{
			_SizeId = value;
		}
	}

	public int Quantity
	{
		get
		{
			return _Quantity;
		}
		set
		{
			_Quantity = value;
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

	public WorkOrderQtyDetail()
	{
		_SizeQtyDetailList = new List<QtyDetail>();
		_ActivityLog = new ActivityLog();
	}
}
