using System;

namespace Model;

public class ProductionInventory
{
	private int _production_inventory_id;

	private DateTime _transaction_date;

	private int _shop_id;

	private double _transfer_quantity;

	private double _Old_transfer_quantity;

	private string _comments;

	private int _Batch_No;

	private int _Product_Item_ID;

	private string _batch_type;

	private double _price;

	private double _Product_distcount;

	private double _Product_Sampling;

	private double _Product_scheme;

	private string _Purchase_Unit;

	private double _Purchase_factor;

	private double _Purchase_qty;

	private double _Gross_Unit_Price;

	private double _Product_Unit_Price;

	private DateTime? _expiry_date;

	private string _product_ref_no;

	private string _Old_product_ref_no;

	private string _product_batch_no;

	private double _Tax_At_Retail_Price;

	private double _Product_Discount_amount;

	private double _Sale_Tax_Amount;

	private double _Sale_Tax;

	private int _pro_Weight;

	private string _Product_Cost_Type;

	private string _RowState;

	private ActivityLog _ActivityLog;

	private double _WeightedAvgCost;

	private bool _AllowUpdateSKUCost;

	private double _quantity_perunit;

	private double _Total_Amount;

	private double _ExchangeRate;

	private string _GRNHoldingName;

	private double _N_Rate;

	public string GRNHoldingName
	{
		get
		{
			return _GRNHoldingName;
		}
		set
		{
			_GRNHoldingName = value;
		}
	}

	public bool AllowUpdateSKUCost
	{
		get
		{
			return _AllowUpdateSKUCost;
		}
		set
		{
			_AllowUpdateSKUCost = value;
		}
	}

	public double WeightedAvgCost
	{
		get
		{
			return _WeightedAvgCost;
		}
		set
		{
			_WeightedAvgCost = value;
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

	public int production_inventory_id
	{
		get
		{
			return _production_inventory_id;
		}
		set
		{
			_production_inventory_id = value;
		}
	}

	public double ExchangeRate
	{
		get
		{
			return _ExchangeRate;
		}
		set
		{
			_ExchangeRate = value;
		}
	}

	public DateTime transaction_date
	{
		get
		{
			return _transaction_date;
		}
		set
		{
			_transaction_date = value;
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

	public double transfer_quantity
	{
		get
		{
			return _transfer_quantity;
		}
		set
		{
			_transfer_quantity = value;
		}
	}

	public double quantity_perunit
	{
		get
		{
			return _quantity_perunit;
		}
		set
		{
			_quantity_perunit = value;
		}
	}

	public double Old_transfer_quantity
	{
		get
		{
			return _Old_transfer_quantity;
		}
		set
		{
			_Old_transfer_quantity = value;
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

	public int Batch_No
	{
		get
		{
			return _Batch_No;
		}
		set
		{
			_Batch_No = value;
		}
	}

	public int Product_Item_ID
	{
		get
		{
			return _Product_Item_ID;
		}
		set
		{
			_Product_Item_ID = value;
		}
	}

	public string batch_type
	{
		get
		{
			return _batch_type;
		}
		set
		{
			_batch_type = value;
		}
	}

	public double price
	{
		get
		{
			return _price;
		}
		set
		{
			_price = value;
		}
	}

	public double Product_distcount
	{
		get
		{
			return _Product_distcount;
		}
		set
		{
			_Product_distcount = value;
		}
	}

	public double Product_Sampling
	{
		get
		{
			return _Product_Sampling;
		}
		set
		{
			_Product_Sampling = value;
		}
	}

	public double Product_scheme
	{
		get
		{
			return _Product_scheme;
		}
		set
		{
			_Product_scheme = value;
		}
	}

	public string Purchase_Unit
	{
		get
		{
			return _Purchase_Unit;
		}
		set
		{
			_Purchase_Unit = value;
		}
	}

	public double Purchase_factor
	{
		get
		{
			return _Purchase_factor;
		}
		set
		{
			_Purchase_factor = value;
		}
	}

	public double Purchase_qty
	{
		get
		{
			return _Purchase_qty;
		}
		set
		{
			_Purchase_qty = value;
		}
	}

	public double Gross_Unit_Price
	{
		get
		{
			return _Gross_Unit_Price;
		}
		set
		{
			_Gross_Unit_Price = value;
		}
	}

	public double Product_Unit_Price
	{
		get
		{
			return _Product_Unit_Price;
		}
		set
		{
			_Product_Unit_Price = value;
		}
	}

	public DateTime? expiry_date
	{
		get
		{
			return _expiry_date;
		}
		set
		{
			_expiry_date = value;
		}
	}

	public string product_ref_no
	{
		get
		{
			return _product_ref_no;
		}
		set
		{
			_product_ref_no = value;
		}
	}

	public string Old_product_ref_no
	{
		get
		{
			return _Old_product_ref_no;
		}
		set
		{
			_Old_product_ref_no = value;
		}
	}

	public string product_batch_no
	{
		get
		{
			return _product_batch_no;
		}
		set
		{
			_product_batch_no = value;
		}
	}

	public double Tax_At_Retail_Price
	{
		get
		{
			return _Tax_At_Retail_Price;
		}
		set
		{
			_Tax_At_Retail_Price = value;
		}
	}

	public double Product_Discount_amount
	{
		get
		{
			return _Product_Discount_amount;
		}
		set
		{
			_Product_Discount_amount = value;
		}
	}

	public double Sale_Tax_Amount
	{
		get
		{
			return _Sale_Tax_Amount;
		}
		set
		{
			_Sale_Tax_Amount = value;
		}
	}

	public double Sale_Tax
	{
		get
		{
			return _Sale_Tax;
		}
		set
		{
			_Sale_Tax = value;
		}
	}

	public int pro_Weight
	{
		get
		{
			return _pro_Weight;
		}
		set
		{
			_pro_Weight = value;
		}
	}

	public string Product_Cost_Type
	{
		get
		{
			return _Product_Cost_Type;
		}
		set
		{
			_Product_Cost_Type = value;
		}
	}

	public double N_Rate
	{
		get
		{
			return _N_Rate;
		}
		set
		{
			_N_Rate = value;
		}
	}

	public string RowState
	{
		get
		{
			return _RowState;
		}
		set
		{
			_RowState = value;
		}
	}

	public double Total_Amount
	{
		get
		{
			return _Total_Amount;
		}
		set
		{
			_Total_Amount = value;
		}
	}

	public ProductionInventory()
	{
		_ExchangeRate = 1.0;
		_GRNHoldingName = "";
		_ActivityLog = new ActivityLog();
	}
}
