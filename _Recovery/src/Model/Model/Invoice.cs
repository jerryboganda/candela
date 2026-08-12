namespace Model;

public class Invoice
{
	private string _InvoiceNo;

	private double _InvoiceAmount;

	private int _InvoiceID;

	public int InvoiceID
	{
		get
		{
			return _InvoiceID;
		}
		set
		{
			_InvoiceID = value;
		}
	}

	public double InvoiceAmount
	{
		get
		{
			return _InvoiceAmount;
		}
		set
		{
			_InvoiceAmount = value;
		}
	}

	public string InvoiceNo
	{
		get
		{
			return _InvoiceNo;
		}
		set
		{
			_InvoiceNo = value;
		}
	}

	public Invoice()
	{
		_InvoiceNo = string.Empty;
		_InvoiceAmount = 0.0;
		_InvoiceID = 0;
	}
}
