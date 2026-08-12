using System;
using System.Diagnostics;

namespace Model;

public class BatchProductDetail
{
	private string _transactionType;

	private string _batch;

	private DateTime _expiryDate;

	private int _shopId;

	private string _productName;

	private int _productItemId;

	private string _productCode;

	private int _factor;

	private int _transactionRefId;

	private double _unitQty;

	private double _packQty;

	private double _totalQty;

	private bool _isPack;

	public string transactionType
	{
		get
		{
			return _transactionType;
		}
		set
		{
			_transactionType = value;
		}
	}

	public string batch
	{
		get
		{
			return _batch;
		}
		set
		{
			_batch = value;
		}
	}

	public DateTime expiryDate
	{
		get
		{
			return _expiryDate;
		}
		set
		{
			_expiryDate = value;
		}
	}

	public int shopId
	{
		get
		{
			return _shopId;
		}
		set
		{
			_shopId = value;
		}
	}

	public string productName
	{
		get
		{
			return _productName;
		}
		set
		{
			_productName = value;
		}
	}

	public int productItemId
	{
		get
		{
			return _productItemId;
		}
		set
		{
			_productItemId = value;
		}
	}

	public string productCode
	{
		get
		{
			return _productCode;
		}
		set
		{
			_productCode = value;
		}
	}

	public int factor
	{
		get
		{
			return _factor;
		}
		set
		{
			_factor = value;
		}
	}

	public int transactionRefId
	{
		get
		{
			return _transactionRefId;
		}
		set
		{
			_transactionRefId = value;
		}
	}

	public double unitQty
	{
		get
		{
			return _unitQty;
		}
		set
		{
			_unitQty = value;
		}
	}

	public double packQty
	{
		get
		{
			return _packQty;
		}
		set
		{
			_packQty = value;
		}
	}

	public double totalQty
	{
		get
		{
			return _totalQty;
		}
		set
		{
			_totalQty = value;
		}
	}

	public bool isPack
	{
		get
		{
			return _isPack;
		}
		set
		{
			_isPack = value;
		}
	}

	[DebuggerNonUserCode]
	public BatchProductDetail()
	{
	}
}
