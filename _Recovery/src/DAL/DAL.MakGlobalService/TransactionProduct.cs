using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using Microsoft.VisualBasic.CompilerServices;

namespace DAL.MakGlobalService;

[Serializable]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
[DataContract(Name = "TransactionProduct", Namespace = "http://tempuri.org/")]
[DebuggerStepThrough]
public class TransactionProduct : IExtensibleDataObject, INotifyPropertyChanged
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	[NonSerialized]
	private ExtensionDataObject extensionDataField;

	[OptionalField]
	private string Invoice_NumberField;

	[OptionalField]
	private string Shop_CodeField;

	[OptionalField]
	private string Product_CodeField;

	[OptionalField]
	private string Product_NameField;

	private double Product_PriceField;

	private double Product_QuantityField;

	private double Discount_AmountField;

	private double Total_AmountField;

	[Browsable(false)]
	public ExtensionDataObject ExtensionData
	{
		get
		{
			return extensionDataField;
		}
		set
		{
			extensionDataField = value;
		}
	}

	[DataMember(EmitDefaultValue = false)]
	public string Invoice_Number
	{
		get
		{
			return Invoice_NumberField;
		}
		set
		{
			if (!object.ReferenceEquals(Invoice_NumberField, value))
			{
				Invoice_NumberField = value;
				RaisePropertyChanged("Invoice_Number");
			}
		}
	}

	[DataMember(EmitDefaultValue = false)]
	public string Shop_Code
	{
		get
		{
			return Shop_CodeField;
		}
		set
		{
			if (!object.ReferenceEquals(Shop_CodeField, value))
			{
				Shop_CodeField = value;
				RaisePropertyChanged("Shop_Code");
			}
		}
	}

	[DataMember(EmitDefaultValue = false, Order = 2)]
	public string Product_Code
	{
		get
		{
			return Product_CodeField;
		}
		set
		{
			if (!object.ReferenceEquals(Product_CodeField, value))
			{
				Product_CodeField = value;
				RaisePropertyChanged("Product_Code");
			}
		}
	}

	[DataMember(EmitDefaultValue = false, Order = 3)]
	public string Product_Name
	{
		get
		{
			return Product_NameField;
		}
		set
		{
			if (!object.ReferenceEquals(Product_NameField, value))
			{
				Product_NameField = value;
				RaisePropertyChanged("Product_Name");
			}
		}
	}

	[DataMember(IsRequired = true, Order = 4)]
	public double Product_Price
	{
		get
		{
			return Product_PriceField;
		}
		set
		{
			if (!Product_PriceField.Equals(value))
			{
				Product_PriceField = value;
				RaisePropertyChanged("Product_Price");
			}
		}
	}

	[DataMember(IsRequired = true, Order = 5)]
	public double Product_Quantity
	{
		get
		{
			return Product_QuantityField;
		}
		set
		{
			if (!Product_QuantityField.Equals(value))
			{
				Product_QuantityField = value;
				RaisePropertyChanged("Product_Quantity");
			}
		}
	}

	[DataMember(IsRequired = true, Order = 6)]
	public double Discount_Amount
	{
		get
		{
			return Discount_AmountField;
		}
		set
		{
			if (!Discount_AmountField.Equals(value))
			{
				Discount_AmountField = value;
				RaisePropertyChanged("Discount_Amount");
			}
		}
	}

	[DataMember(IsRequired = true, Order = 7)]
	public double Total_Amount
	{
		get
		{
			return Total_AmountField;
		}
		set
		{
			if (!Total_AmountField.Equals(value))
			{
				Total_AmountField = value;
				RaisePropertyChanged("Total_Amount");
			}
		}
	}

	[method: DebuggerNonUserCode]
	public event PropertyChangedEventHandler PropertyChanged;

	[DebuggerNonUserCode]
	public TransactionProduct()
	{
		__ENCAddToList(this);
	}

	[DebuggerNonUserCode]
	private static void __ENCAddToList(object value)
	{
		checked
		{
			lock (__ENCList)
			{
				if (__ENCList.Count == __ENCList.Capacity)
				{
					int num = 0;
					int num2 = __ENCList.Count - 1;
					int num3 = 0;
					while (true)
					{
						int num4 = num3;
						int num5 = num2;
						if (num4 > num5)
						{
							break;
						}
						WeakReference weakReference = __ENCList[num3];
						if (weakReference.IsAlive)
						{
							if (num3 != num)
							{
								__ENCList[num] = __ENCList[num3];
							}
							num++;
						}
						num3++;
					}
					__ENCList.RemoveRange(num, __ENCList.Count - num);
					__ENCList.Capacity = __ENCList.Count;
				}
				__ENCList.Add(new WeakReference(RuntimeHelpers.GetObjectValue(value)));
			}
		}
	}

	protected void RaisePropertyChanged(string propertyName)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}
}
