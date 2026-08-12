using System;

namespace Model;

[Serializable]
public class TenderPaymentDetails
{
	private int _SaleId;

	private int _ShopId;

	private int _TenderId;

	private double _TenderAmount;

	private bool _isDeleteOnly;

	private string _RefNo;

	private string _CardNo;

	private string _CardHolderName;

	public int isDeleteOnly
	{
		get
		{
			return 0 - (_isDeleteOnly ? 1 : 0);
		}
		set
		{
			_isDeleteOnly = value != 0;
		}
	}

	public int SaleId
	{
		get
		{
			return _SaleId;
		}
		set
		{
			_SaleId = value;
		}
	}

	public int ShopId
	{
		get
		{
			return _ShopId;
		}
		set
		{
			_ShopId = value;
		}
	}

	public int TenderId
	{
		get
		{
			return _TenderId;
		}
		set
		{
			_TenderId = value;
		}
	}

	public double TenderAmount
	{
		get
		{
			return _TenderAmount;
		}
		set
		{
			_TenderAmount = value;
		}
	}

	public string RefNo
	{
		get
		{
			return _RefNo;
		}
		set
		{
			_RefNo = value;
		}
	}

	public string CardNo
	{
		get
		{
			return _CardNo;
		}
		set
		{
			_CardNo = value;
		}
	}

	public string CardHolderName
	{
		get
		{
			return _CardHolderName;
		}
		set
		{
			_CardHolderName = value;
		}
	}

	public TenderPaymentDetails()
	{
		_isDeleteOnly = false;
		_RefNo = string.Empty;
		_CardNo = string.Empty;
		_CardHolderName = string.Empty;
	}
}
