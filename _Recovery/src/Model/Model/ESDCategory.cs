using System;
using System.Diagnostics;

namespace Model;

[Serializable]
public class ESDCategory
{
	public double CategoryId;

	public string TaxLabel;

	public string TaxName;

	public double TaxRate;

	public string EffectiveDate;

	public string ExpiredDate;

	[DebuggerNonUserCode]
	public ESDCategory()
	{
	}
}
