using System;
using System.Diagnostics;

namespace Model;

[Serializable]
public class gftCardPaymentDetail
{
	private decimal _gftCardAmt;

	private int _gftCardID;

	private int _GftCardNo;

	public decimal gftCardAmt
	{
		get
		{
			return _gftCardAmt;
		}
		set
		{
			_gftCardAmt = value;
		}
	}

	public int gftCardID
	{
		get
		{
			return _gftCardID;
		}
		set
		{
			_gftCardID = value;
		}
	}

	public int GftCardNo
	{
		get
		{
			return _GftCardNo;
		}
		set
		{
			_GftCardNo = value;
		}
	}

	[DebuggerNonUserCode]
	public gftCardPaymentDetail()
	{
	}
}
