namespace Model;

public class OperationCost
{
	private int _CostSheetID;

	private int _DepartmentID;

	private int _DepartmentJobID;

	private double _UnitCost;

	private double _StandardCost;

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

	public int DepartmentJobID
	{
		get
		{
			return _DepartmentJobID;
		}
		set
		{
			_DepartmentJobID = value;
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

	public double StandardCost
	{
		get
		{
			return _StandardCost;
		}
		set
		{
			_StandardCost = value;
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

	public OperationCost()
	{
		_Remarks = string.Empty;
	}
}
