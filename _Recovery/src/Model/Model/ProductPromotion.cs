using System;

namespace Model;

public class ProductPromotion
{
	private int _productItemID;

	private DateTime _startDate;

	private DateTime _EndDate;

	private int _PromotedProductItemId;

	private string _PromotionMessage;

	private string _RowState;

	private ActivityLog _ActivityLog;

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

	public string PromotionMessage
	{
		get
		{
			return _PromotionMessage;
		}
		set
		{
			_PromotionMessage = value;
		}
	}

	public int productItemID
	{
		get
		{
			return _productItemID;
		}
		set
		{
			_productItemID = value;
		}
	}

	public DateTime startDate
	{
		get
		{
			return _startDate;
		}
		set
		{
			_startDate = value;
		}
	}

	public DateTime EndDate
	{
		get
		{
			return _EndDate;
		}
		set
		{
			_EndDate = value;
		}
	}

	public int PromotedProductItemId
	{
		get
		{
			return _PromotedProductItemId;
		}
		set
		{
			_PromotedProductItemId = value;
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

	public ProductPromotion()
	{
		_ActivityLog = new ActivityLog();
	}
}
