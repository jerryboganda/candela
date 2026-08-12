namespace Model;

public class RFIDControl
{
	private int _ProductItemID;

	private string _ProductName;

	private string _ProductCode;

	private string _RFID;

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

	public string ProductName
	{
		get
		{
			return _ProductName;
		}
		set
		{
			_ProductName = value;
		}
	}

	public string ProductCode
	{
		get
		{
			return _ProductCode;
		}
		set
		{
			_ProductCode = value;
		}
	}

	public string RFID
	{
		get
		{
			return _RFID;
		}
		set
		{
			_RFID = value;
		}
	}

	public RFIDControl()
	{
		_ProductItemID = 0;
		_ProductName = string.Empty;
		_ProductCode = string.Empty;
		_RFID = string.Empty;
	}
}
