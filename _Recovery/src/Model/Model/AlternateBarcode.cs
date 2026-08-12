namespace Model;

public class AlternateBarcode
{
	private int _productItemID;

	private int _AlternateBarcodeID;

	private string _AlternateBarcode;

	private double _QTY;

	private AlternateBarcodePrice _AlternateBarcodePrice;

	private ActivityLog _ActivityLog;

	private string _Unit;

	public string Unit
	{
		get
		{
			return _Unit;
		}
		set
		{
			_Unit = value;
		}
	}

	public string AlternateBarcodeValue
	{
		get
		{
			return _AlternateBarcode;
		}
		set
		{
			_AlternateBarcode = value;
		}
	}

	public AlternateBarcodePrice AlternateBarcodePrice
	{
		get
		{
			return _AlternateBarcodePrice;
		}
		set
		{
			_AlternateBarcodePrice = value;
		}
	}

	public int ProductItemID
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

	public int AlternateBarcodeID
	{
		get
		{
			return _AlternateBarcodeID;
		}
		set
		{
			_AlternateBarcodeID = value;
		}
	}

	public double QTY
	{
		get
		{
			return _QTY;
		}
		set
		{
			_QTY = value;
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

	public AlternateBarcode()
	{
		_Unit = string.Empty;
		_ActivityLog = new ActivityLog();
	}
}
