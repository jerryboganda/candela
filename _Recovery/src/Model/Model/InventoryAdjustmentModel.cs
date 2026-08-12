using System;
using System.Collections.Generic;

namespace Model;

public class InventoryAdjustmentModel
{
	private int _AdjID;

	private int _shop_id;

	private DateTime _AdjustmentDate;

	private int _supplier_id;

	private string _comments;

	private InventoryAdjustmentDetailModel _ProInv;

	private List<InventoryAdjustmentDetailModel> _lstProInventory;

	public List<InventoryAdjustmentDetailModel> lstProInventory
	{
		get
		{
			return _lstProInventory;
		}
		set
		{
			_lstProInventory = value;
		}
	}

	public InventoryAdjustmentDetailModel ProInv
	{
		get
		{
			return _ProInv;
		}
		set
		{
			_ProInv = value;
		}
	}

	public int shop_id
	{
		get
		{
			return _shop_id;
		}
		set
		{
			_shop_id = value;
		}
	}

	public int AdjID
	{
		get
		{
			return _AdjID;
		}
		set
		{
			_AdjID = value;
		}
	}

	public DateTime Adjustment_date
	{
		get
		{
			return _AdjustmentDate;
		}
		set
		{
			_AdjustmentDate = value;
		}
	}

	public int supplier_id
	{
		get
		{
			return _supplier_id;
		}
		set
		{
			_supplier_id = value;
		}
	}

	public string comments
	{
		get
		{
			return _comments;
		}
		set
		{
			_comments = value;
		}
	}

	public InventoryAdjustmentModel()
	{
		lstProInventory = new List<InventoryAdjustmentDetailModel>();
	}
}
