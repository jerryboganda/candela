using System.Diagnostics;

namespace Model;

public class CustomerInfoModel
{
	private int _BatchID;

	private int _CardNO;

	private int _CustomerCNIC;

	private string _Remarks;

	public int BatchID
	{
		get
		{
			return _BatchID;
		}
		set
		{
			_BatchID = value;
		}
	}

	public int CardNO
	{
		get
		{
			return _CardNO;
		}
		set
		{
			_CardNO = value;
		}
	}

	public int CustomerCNIC
	{
		get
		{
			return _CustomerCNIC;
		}
		set
		{
			_CustomerCNIC = value;
		}
	}

	public string Remarks
	{
		get
		{
			return _Remarks;
		}
		set
		{
			_Remarks = value;
		}
	}

	[DebuggerNonUserCode]
	public CustomerInfoModel()
	{
	}
}
