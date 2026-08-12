namespace Model;

public class ShopCreditCardFranchiseOpenning
{
	private int _Shop_ID;

	private string _OwnerShip;

	private double _CreditCard;

	private double _Franchise;

	private ActivityLog _ActivityLog;

	public int ShopID
	{
		get
		{
			return _Shop_ID;
		}
		set
		{
			_Shop_ID = value;
		}
	}

	public string OwnerShop
	{
		get
		{
			return _OwnerShip;
		}
		set
		{
			_OwnerShip = value;
		}
	}

	public double CreditCard
	{
		get
		{
			return _CreditCard;
		}
		set
		{
			_CreditCard = value;
		}
	}

	public double Frenchise
	{
		get
		{
			return _Franchise;
		}
		set
		{
			_Franchise = value;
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

	public ShopCreditCardFranchiseOpenning()
	{
		_ActivityLog = new ActivityLog();
	}
}
