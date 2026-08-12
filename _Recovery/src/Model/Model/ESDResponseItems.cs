using System;
using System.Diagnostics;

namespace Model;

[Serializable]
public class ESDResponseItems
{
	public string TaxLabel;

	public string CategoryName;

	public double Rate;

	public double TaxAmount;

	[DebuggerNonUserCode]
	public ESDResponseItems()
	{
	}
}
