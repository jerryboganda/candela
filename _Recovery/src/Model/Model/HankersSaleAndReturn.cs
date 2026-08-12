using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace Model;

[Serializable]
public class HankersSaleAndReturn
{
	public int invoiceNo;

	public int vendorId;

	public string couponNumber;

	public int shopId;

	public string mobile;

	public double discount;

	public double taxAmount;

	public double netTotal;

	public string Comments;

	public string dated;

	public double curentLoyaltyPoints;

	public string loyaltyName;

	public double earnedLoyaltyPoints;

	public double redeemedLoyaltyPoints;

	public double loyaltyDiscount;

	public List<HankersItems> Item;

	[DebuggerNonUserCode]
	public HankersSaleAndReturn()
	{
	}
}
