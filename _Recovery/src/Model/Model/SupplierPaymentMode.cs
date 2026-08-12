using System.Diagnostics;

namespace Model;

public class SupplierPaymentMode
{
	private int _ID;

	private string _Name;

	public string Name
	{
		get
		{
			return _Name;
		}
		set
		{
			_Name = value;
		}
	}

	public int ID
	{
		get
		{
			return _ID;
		}
		set
		{
			_ID = value;
		}
	}

	[DebuggerNonUserCode]
	public SupplierPaymentMode()
	{
	}
}
