namespace Model;

public class SetSPCommission
{
	private string _SPCommissionType;

	private double _SPCommissionAmount;

	private double _CalculatedSPCommission;

	private double _ProductItemPrice;

	private int _ProductItemID;

	private ActivityLog _ActivityLog;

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

	public int ProductItemID
	{
		get
		{
			return _ProductItemID;
		}
		set
		{
			_ProductItemID = value;
		}
	}

	public double SPCommissionAmount
	{
		get
		{
			return _SPCommissionAmount;
		}
		set
		{
			_SPCommissionAmount = value;
		}
	}

	public double CalculatedSPCommission
	{
		get
		{
			return _CalculatedSPCommission;
		}
		set
		{
			_CalculatedSPCommission = value;
		}
	}

	public string SPCommissionType
	{
		get
		{
			return _SPCommissionType;
		}
		set
		{
			_SPCommissionType = value;
		}
	}

	public double ProductItemPrice
	{
		get
		{
			return _ProductItemPrice;
		}
		set
		{
			_ProductItemPrice = value;
		}
	}

	public SetSPCommission()
	{
		_ActivityLog = new ActivityLog();
	}
}
