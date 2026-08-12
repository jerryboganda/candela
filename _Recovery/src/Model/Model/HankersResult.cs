using System;
using System.Diagnostics;
using Newtonsoft.Json;

namespace Model;

[Serializable]
public class HankersResult
{
	public string UserId;

	public string Mobile;

	[JsonProperty(PropertyName = "Customer Name")]
	public string CustomerName;

	[JsonProperty(PropertyName = "Vendor ID")]
	public string VendorID;

	[JsonProperty(PropertyName = "Coupon Number")]
	public string CouponNumber;

	[DebuggerNonUserCode]
	public HankersResult()
	{
	}
}
