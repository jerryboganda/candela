using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;
using Microsoft.VisualBasic.CompilerServices;

namespace DAL.TcpService;

[Serializable]
[DesignerCategory("code")]
[DebuggerStepThrough]
[GeneratedCode("System.Xml", "4.7.3056.0")]
[XmlType(Namespace = "http://schemas.datacontract.org/2004/07/IMS_ServiceLibrary")]
public class InvoiceItems
{
	private double discountField;

	private bool discountFieldSpecified;

	private double furtherTaxField;

	private bool furtherTaxFieldSpecified;

	private int invoiceTypeField;

	private string itemCodeField;

	private string itemNameField;

	private string pCTCodeField;

	private double quantityField;

	private string refUSINField;

	private double saleValueField;

	private double taxChargedField;

	private float taxRateField;

	private double totalAmountField;

	public double Discount
	{
		get
		{
			return discountField;
		}
		set
		{
			discountField = value;
		}
	}

	/// <remarks />
	[XmlIgnore]
	public bool DiscountSpecified
	{
		get
		{
			return discountFieldSpecified;
		}
		set
		{
			discountFieldSpecified = value;
		}
	}

	public double FurtherTax
	{
		get
		{
			return furtherTaxField;
		}
		set
		{
			furtherTaxField = value;
		}
	}

	/// <remarks />
	[XmlIgnore]
	public bool FurtherTaxSpecified
	{
		get
		{
			return furtherTaxFieldSpecified;
		}
		set
		{
			furtherTaxFieldSpecified = value;
		}
	}

	public int InvoiceType
	{
		get
		{
			return invoiceTypeField;
		}
		set
		{
			invoiceTypeField = value;
		}
	}

	/// <remarks />
	[XmlElement(IsNullable = true)]
	public string ItemCode
	{
		get
		{
			return itemCodeField;
		}
		set
		{
			itemCodeField = value;
		}
	}

	[XmlElement(IsNullable = true)]
	public string ItemName
	{
		get
		{
			return itemNameField;
		}
		set
		{
			itemNameField = value;
		}
	}

	/// <remarks />
	[XmlElement(IsNullable = true)]
	public string PCTCode
	{
		get
		{
			return pCTCodeField;
		}
		set
		{
			pCTCodeField = value;
		}
	}

	public double Quantity
	{
		get
		{
			return quantityField;
		}
		set
		{
			quantityField = value;
		}
	}

	/// <remarks />
	[XmlElement(IsNullable = true)]
	public string RefUSIN
	{
		get
		{
			return refUSINField;
		}
		set
		{
			refUSINField = value;
		}
	}

	public double SaleValue
	{
		get
		{
			return saleValueField;
		}
		set
		{
			saleValueField = value;
		}
	}

	/// <remarks />
	public double TaxCharged
	{
		get
		{
			return taxChargedField;
		}
		set
		{
			taxChargedField = value;
		}
	}

	public float TaxRate
	{
		get
		{
			return taxRateField;
		}
		set
		{
			taxRateField = value;
		}
	}

	/// <remarks />
	public double TotalAmount
	{
		get
		{
			return totalAmountField;
		}
		set
		{
			totalAmountField = value;
		}
	}

	[DebuggerNonUserCode]
	public InvoiceItems()
	{
	}
}
