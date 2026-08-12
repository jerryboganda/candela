using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;
using Microsoft.VisualBasic.CompilerServices;

namespace DAL.TcpService;

/// <remarks />
[Serializable]
[DebuggerStepThrough]
[GeneratedCode("System.Xml", "4.7.3056.0")]
[XmlType(Namespace = "http://schemas.datacontract.org/2004/07/IMS_ServiceLibrary")]
[DesignerCategory("code")]
public class Invoice
{
	private string buyerNTNField;

	private string buyerNameField;

	private string buyerPhoneNumberField;

	private DateTime dateTimeField;

	private double discountField;

	private bool discountFieldSpecified;

	private string fBRInvoiceNumberField;

	private double furtherTaxField;

	private bool furtherTaxFieldSpecified;

	private int invoiceTypeField;

	private InvoiceItems[] itemsField;

	private int pOSIDField;

	private int paymentModeField;

	private bool paymentModeFieldSpecified;

	private string refUSINField;

	private double totalBillAmountField;

	private double totalQuantityField;

	private double totalSaleValueField;

	private double totalTaxChargedField;

	private string uSINField;

	/// <remarks />
	[XmlElement(IsNullable = true)]
	public string BuyerNTN
	{
		get
		{
			return buyerNTNField;
		}
		set
		{
			buyerNTNField = value;
		}
	}

	[XmlElement(IsNullable = true)]
	public string BuyerName
	{
		get
		{
			return buyerNameField;
		}
		set
		{
			buyerNameField = value;
		}
	}

	/// <remarks />
	[XmlElement(IsNullable = true)]
	public string BuyerPhoneNumber
	{
		get
		{
			return buyerPhoneNumberField;
		}
		set
		{
			buyerPhoneNumberField = value;
		}
	}

	public DateTime DateTime
	{
		get
		{
			return dateTimeField;
		}
		set
		{
			dateTimeField = value;
		}
	}

	/// <remarks />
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

	/// <remarks />
	[XmlElement(IsNullable = true)]
	public string FBRInvoiceNumber
	{
		get
		{
			return fBRInvoiceNumberField;
		}
		set
		{
			fBRInvoiceNumberField = value;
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
	[XmlArray(IsNullable = true)]
	public InvoiceItems[] Items
	{
		get
		{
			return itemsField;
		}
		set
		{
			itemsField = value;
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
	public int PaymentMode
	{
		get
		{
			return paymentModeField;
		}
		set
		{
			paymentModeField = value;
		}
	}

	[XmlIgnore]
	public bool PaymentModeSpecified
	{
		get
		{
			return paymentModeFieldSpecified;
		}
		set
		{
			paymentModeFieldSpecified = value;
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

	public double TotalBillAmount
	{
		get
		{
			return totalBillAmountField;
		}
		set
		{
			totalBillAmountField = value;
		}
	}

	/// <remarks />
	public double TotalQuantity
	{
		get
		{
			return totalQuantityField;
		}
		set
		{
			totalQuantityField = value;
		}
	}

	public double TotalSaleValue
	{
		get
		{
			return totalSaleValueField;
		}
		set
		{
			totalSaleValueField = value;
		}
	}

	/// <remarks />
	public double TotalTaxCharged
	{
		get
		{
			return totalTaxChargedField;
		}
		set
		{
			totalTaxChargedField = value;
		}
	}

	[XmlElement(IsNullable = true)]
	public string USIN
	{
		get
		{
			return uSINField;
		}
		set
		{
			uSINField = value;
		}
	}

	[DebuggerNonUserCode]
	public Invoice()
	{
	}
}
