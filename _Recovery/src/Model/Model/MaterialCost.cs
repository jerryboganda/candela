namespace Model;

public class MaterialCost
{
	private int _CostSheetID;

	private int _RawMaterialID;

	private int _DepartmentID;

	private double _UnitCost;

	private double _Qty;

	private string _Remarks;

	public int CostSheetID
	{
		get
		{
			return _CostSheetID;
		}
		set
		{
			_CostSheetID = value;
		}
	}

	public int RawMaterialID
	{
		get
		{
			return _RawMaterialID;
		}
		set
		{
			_RawMaterialID = value;
		}
	}

	public int DepartmentID
	{
		get
		{
			return _DepartmentID;
		}
		set
		{
			_DepartmentID = value;
		}
	}

	public double UnitCost
	{
		get
		{
			return _UnitCost;
		}
		set
		{
			_UnitCost = value;
		}
	}

	public double Qty
	{
		get
		{
			return _Qty;
		}
		set
		{
			_Qty = value;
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

	public MaterialCost()
	{
		_Remarks = string.Empty;
	}
}
