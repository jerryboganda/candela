using System.Diagnostics;

namespace Model;

public class MaterialIssuanceDetail
{
	private int _MaterialIssueID;

	private int _RawMaterialID;

	private int _ColorID;

	private int _DepartmentID;

	private double _ExtraPercentage;

	private double _UnitQty;

	private double _UnitCost;

	private double _IssueQty;

	public int MaterialIssueID
	{
		get
		{
			return _MaterialIssueID;
		}
		set
		{
			_MaterialIssueID = value;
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

	public int ColorID
	{
		get
		{
			return _ColorID;
		}
		set
		{
			_ColorID = value;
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

	public double ExtraPercentage
	{
		get
		{
			return _ExtraPercentage;
		}
		set
		{
			_ExtraPercentage = value;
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

	public double IssueQty
	{
		get
		{
			return _IssueQty;
		}
		set
		{
			_IssueQty = value;
		}
	}

	[DebuggerNonUserCode]
	public MaterialIssuanceDetail()
	{
	}
}
