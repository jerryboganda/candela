namespace Model;

public class WorkOrderMaterialDetail
{
	private int _WorkOrderId;

	private int _ColorId;

	private int _MaterialCostId;

	private int _DeptId;

	private int _ItemId;

	private double _UnitRate;

	private double _UnitQty;

	private string _Remarks;

	private ActivityLog _ActivityLog;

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

	public int MaterialCostId
	{
		get
		{
			return _MaterialCostId;
		}
		set
		{
			_MaterialCostId = value;
		}
	}

	public int DeptId
	{
		get
		{
			return _DeptId;
		}
		set
		{
			_DeptId = value;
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

	public double UnitRate
	{
		get
		{
			return _UnitRate;
		}
		set
		{
			_UnitRate = value;
		}
	}

	public double UnitQty
	{
		get
		{
			return _UnitQty;
		}
		set
		{
			_UnitQty = value;
		}
	}

	public string Remarks
	{
		get
		{
			return _Remarks;
		}
		set
		{
			_Remarks = value;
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

	public WorkOrderMaterialDetail()
	{
		_ActivityLog = new ActivityLog();
	}
}
