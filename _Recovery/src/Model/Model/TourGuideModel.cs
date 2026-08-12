using System.Collections.Generic;
using System.Diagnostics;
using Newtonsoft.Json;

namespace Model;

public class TourGuideModel
{
	[JsonProperty("Company")]
	public int Company
	{
		[DebuggerNonUserCode]
		get;
		[DebuggerNonUserCode]
		set;
	}

	[JsonProperty("Transaction Entry Date")]
	public string TransactionEntryDate
	{
		[DebuggerNonUserCode]
		get;
		[DebuggerNonUserCode]
		set;
	}

	[JsonProperty("Sales Office")]
	public string SalesOffice
	{
		[DebuggerNonUserCode]
		get;
		[DebuggerNonUserCode]
		set;
	}

	[JsonProperty("Currency")]
	public string Currency
	{
		[DebuggerNonUserCode]
		get;
		[DebuggerNonUserCode]
		set;
	}

	[JsonProperty("Lines")]
	public List<TourGuideDetailModel> Lines
	{
		[DebuggerNonUserCode]
		get;
		[DebuggerNonUserCode]
		set;
	}

	[DebuggerNonUserCode]
	public TourGuideModel()
	{
	}
}
