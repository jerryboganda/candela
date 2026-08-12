using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace Model;

public class ProductCostSheet
{
	private int _CostSheetID;

	private int _LineItemID;

	private int _ProductID;

	private int _ColorID;

	private int _EnteredUserID;

	private DateTime _EnteredDate;

	private int _EditedUserID;

	private DateTime _EditedDate;

	private string _Comments;

	private List<MaterialCost> _ListOfMaterials;

	private List<OperationCost> _ListOfOperations;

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

	public int LineItemID
	{
		get
		{
			return _LineItemID;
		}
		set
		{
			_LineItemID = value;
		}
	}

	public int ProductID
	{
		get
		{
			return _ProductID;
		}
		set
		{
			_ProductID = value;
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

	public int EnteredUserID
	{
		get
		{
			return _EnteredUserID;
		}
		set
		{
			_EnteredUserID = value;
		}
	}

	public DateTime EnteredDate
	{
		get
		{
			return _EnteredDate;
		}
		set
		{
			_EnteredDate = value;
		}
	}

	public int EditedUserID
	{
		get
		{
			return _EditedUserID;
		}
		set
		{
			_EditedUserID = value;
		}
	}

	public DateTime EditedDate
	{
		get
		{
			return _EditedDate;
		}
		set
		{
			_EditedDate = value;
		}
	}

	public string Comments
	{
		get
		{
			return _Comments;
		}
		set
		{
			_Comments = value;
		}
	}

	public List<MaterialCost> ListOfMaterials
	{
		get
		{
			return _ListOfMaterials;
		}
		set
		{
			_ListOfMaterials = value;
		}
	}

	public List<OperationCost> ListOfOperations
	{
		get
		{
			return _ListOfOperations;
		}
		set
		{
			_ListOfOperations = value;
		}
	}

	[DebuggerNonUserCode]
	public ProductCostSheet()
	{
	}
}
