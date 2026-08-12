using System.Diagnostics;
using Newtonsoft.Json;

namespace Model;

public class TourGuideDetailModel
{
	[JsonProperty("Transaction Reference")]
	public string TransactionReference
	{
		[DebuggerNonUserCode]
		get;
		[DebuggerNonUserCode]
		set;
	}

	[JsonProperty("Amount")]
	public double Amount
	{
		[DebuggerNonUserCode]
		get;
		[DebuggerNonUserCode]
		set;
	}

	[JsonProperty("Line Action")]
	public string LineAction
	{
		[DebuggerNonUserCode]
		get;
		[DebuggerNonUserCode]
		set;
	}

	[DebuggerNonUserCode]
	public TourGuideDetailModel()
	{
	}
}
