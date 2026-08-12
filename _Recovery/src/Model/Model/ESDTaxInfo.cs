using System;
using System.Diagnostics;

namespace Model;

[Serializable]
public class ESDTaxInfo
{
	public string TaxType;

	public ESDCategory[] Category;

	[DebuggerNonUserCode]
	public ESDTaxInfo()
	{
	}
}
