using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;
using Microsoft.VisualBasic.CompilerServices;

namespace DAL.TcpService;

/// <remarks />
[Serializable]
[DesignerCategory("code")]
[GeneratedCode("System.Xml", "4.7.3056.0")]
[XmlType(Namespace = "http://schemas.datacontract.org/2004/07/IMS_ServiceLibrary")]
[DebuggerStepThrough]
public class Summary
{
	private int branchIDField;

	private bool branchIDFieldSpecified;

	private DateTime closeOfDayField;

	private double closingTotalQuantityField;

	private bool closingTotalQuantityFieldSpecified;

	private double closingTotalValueField;

	private bool closingTotalValueFieldSpecified;

	private double openingTotalQuantityField;

	private bool openingTotalQuantityFieldSpecified;

	private double openingTotalValueField;

	private bool openingTotalValueFieldSpecified;

	private int pOSIDField;

	private bool pOSIDFieldSpecified;

	private int periodicallyField;

	private int totalInvoicesField;

	private bool totalInvoicesFieldSpecified;

	private double totalPurchaseQuantityField;

	private bool totalPurchaseQuantityFieldSpecified;

	private double totalPurchaseValueField;

	private bool totalPurchaseValueFieldSpecified;

	private double totalSaleExlcudingSalesTaxField;

	private bool totalSaleExlcudingSalesTaxFieldSpecified;

	private double totalSaleValueIncludingSalesTaxField;

	private bool totalSaleValueIncludingSalesTaxFieldSpecified;

	private double totalSalesTaxField;

	private bool totalSalesTaxFieldSpecified;

	private double totalSoldQauntityField;

	private bool totalSoldQauntityFieldSpecified;

	/// <remarks />
	public int BranchID
	{
		get
		{
			return branchIDField;
		}
		set
		{
			branchIDField = value;
		}
	}

	[XmlIgnore]
	public bool BranchIDSpecified
	{
		get
		{
			return branchIDFieldSpecified;
		}
		set
		{
			branchIDFieldSpecified = value;
		}
	}

	/// <remarks />
	public DateTime CloseOfDay
	{
		get
		{
			return closeOfDayField;
		}
		set
		{
			closeOfDayField = value;
		}
	}

	public double ClosingTotalQuantity
	{
		get
		{
			return closingTotalQuantityField;
		}
		set
		{
			closingTotalQuantityField = value;
		}
	}

	/// <remarks />
	[XmlIgnore]
	public bool ClosingTotalQuantitySpecified
	{
		get
		{
			return closingTotalQuantityFieldSpecified;
		}
		set
		{
			closingTotalQuantityFieldSpecified = value;
		}
	}

	public double ClosingTotalValue
	{
		get
		{
			return closingTotalValueField;
		}
		set
		{
			closingTotalValueField = value;
		}
	}

	/// <remarks />
	[XmlIgnore]
	public bool ClosingTotalValueSpecified
	{
		get
		{
			return closingTotalValueFieldSpecified;
		}
		set
		{
			closingTotalValueFieldSpecified = value;
		}
	}

	public double OpeningTotalQuantity
	{
		get
		{
			return openingTotalQuantityField;
		}
		set
		{
			openingTotalQuantityField = value;
		}
	}

	/// <remarks />
	[XmlIgnore]
	public bool OpeningTotalQuantitySpecified
	{
		get
		{
			return openingTotalQuantityFieldSpecified;
		}
		set
		{
			openingTotalQuantityFieldSpecified = value;
		}
	}

	public double OpeningTotalValue
	{
		get
		{
			return openingTotalValueField;
		}
		set
		{
			openingTotalValueField = value;
		}
	}

	/// <remarks />
	[XmlIgnore]
	public bool OpeningTotalValueSpecified
	{
		get
		{
			return openingTotalValueFieldSpecified;
		}
		set
		{
			openingTotalValueFieldSpecified = value;
		}
	}

	public int POSID
	{
		get
		{
			return pOSIDField;
		}
		set
		{
			pOSIDField = value;
		}
	}

	/// <remarks />
	[XmlIgnore]
	public bool POSIDSpecified
	{
		get
		{
			return pOSIDFieldSpecified;
		}
		set
		{
			pOSIDFieldSpecified = value;
		}
	}

	public int Periodically
	{
		get
		{
			return periodicallyField;
		}
		set
		{
			periodicallyField = value;
		}
	}

	/// <remarks />
	public int TotalInvoices
	{
		get
		{
			return totalInvoicesField;
		}
		set
		{
			totalInvoicesField = value;
		}
	}

	[XmlIgnore]
	public bool TotalInvoicesSpecified
	{
		get
		{
			return totalInvoicesFieldSpecified;
		}
		set
		{
			totalInvoicesFieldSpecified = value;
		}
	}

	/// <remarks />
	public double TotalPurchaseQuantity
	{
		get
		{
			return totalPurchaseQuantityField;
		}
		set
		{
			totalPurchaseQuantityField = value;
		}
	}

	[XmlIgnore]
	public bool TotalPurchaseQuantitySpecified
	{
		get
		{
			return totalPurchaseQuantityFieldSpecified;
		}
		set
		{
			totalPurchaseQuantityFieldSpecified = value;
		}
	}

	/// <remarks />
	public double TotalPurchaseValue
	{
		get
		{
			return totalPurchaseValueField;
		}
		set
		{
			totalPurchaseValueField = value;
		}
	}

	[XmlIgnore]
	public bool TotalPurchaseValueSpecified
	{
		get
		{
			return totalPurchaseValueFieldSpecified;
		}
		set
		{
			totalPurchaseValueFieldSpecified = value;
		}
	}

	/// <remarks />
	public double TotalSaleExlcudingSalesTax
	{
		get
		{
			return totalSaleExlcudingSalesTaxField;
		}
		set
		{
			totalSaleExlcudingSalesTaxField = value;
		}
	}

	[XmlIgnore]
	public bool TotalSaleExlcudingSalesTaxSpecified
	{
		get
		{
			return totalSaleExlcudingSalesTaxFieldSpecified;
		}
		set
		{
			totalSaleExlcudingSalesTaxFieldSpecified = value;
		}
	}

	/// <remarks />
	public double TotalSaleValueIncludingSalesTax
	{
		get
		{
			return totalSaleValueIncludingSalesTaxField;
		}
		set
		{
			totalSaleValueIncludingSalesTaxField = value;
		}
	}

	[XmlIgnore]
	public bool TotalSaleValueIncludingSalesTaxSpecified
	{
		get
		{
			return totalSaleValueIncludingSalesTaxFieldSpecified;
		}
		set
		{
			totalSaleValueIncludingSalesTaxFieldSpecified = value;
		}
	}

	/// <remarks />
	public double TotalSalesTax
	{
		get
		{
			return totalSalesTaxField;
		}
		set
		{
			totalSalesTaxField = value;
		}
	}

	[XmlIgnore]
	public bool TotalSalesTaxSpecified
	{
		get
		{
			return totalSalesTaxFieldSpecified;
		}
		set
		{
			totalSalesTaxFieldSpecified = value;
		}
	}

	/// <remarks />
	public double TotalSoldQauntity
	{
		get
		{
			return totalSoldQauntityField;
		}
		set
		{
			totalSoldQauntityField = value;
		}
	}

	[XmlIgnore]
	public bool TotalSoldQauntitySpecified
	{
		get
		{
			return totalSoldQauntityFieldSpecified;
		}
		set
		{
			totalSoldQauntityFieldSpecified = value;
		}
	}

	[DebuggerNonUserCode]
	public Summary()
	{
	}
}
