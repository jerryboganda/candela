using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace Model;

public class KDSOrderData
{
	public string SaleID
	{
		[DebuggerNonUserCode]
		get;
		[DebuggerNonUserCode]
		set;
	}

	public DateTime SaleDate
	{
		[DebuggerNonUserCode]
		get;
		[DebuggerNonUserCode]
		set;
	}

	public string TableID
	{
		[DebuggerNonUserCode]
		get;
		[DebuggerNonUserCode]
		set;
	}

	public string TableDesc
	{
		[DebuggerNonUserCode]
		get;
		[DebuggerNonUserCode]
		set;
	}

	public string Mode
	{
		[DebuggerNonUserCode]
		get;
		[DebuggerNonUserCode]
		set;
	}

	public List<KDSOrderItem> Items
	{
		[DebuggerNonUserCode]
		get;
		[DebuggerNonUserCode]
		set;
	}

	public KDSOrderData()
	{
		List<KDSOrderItem> list = new List<KDSOrderItem>();
		Items = list;
	}
}
