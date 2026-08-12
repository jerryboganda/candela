using System.Diagnostics;

namespace Model;

public class CouponNoDetail
{
	private string _CouponNo;

	public string CouponNo
	{
		get
		{
			return _CouponNo;
		}
		set
		{
			_CouponNo = value;
		}
	}

	[DebuggerNonUserCode]
	public CouponNoDetail()
	{
	}
}
