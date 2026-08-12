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
[DebuggerStepThrough]
[DataContract(Name = "PurchaseReversalResponse", Namespace = "http://tempuri.org/")]
public class PurchaseReversalResponse : IExtensibleDataObject, INotifyPropertyChanged
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	[NonSerialized]
	private ExtensionDataObject extensionDataField;

	[OptionalField]
	private string ResponseCodeField;

	[OptionalField]
	private string ResponseField;

	[OptionalField]
	private string DuePointsValueField;

	[OptionalField]
	private string RedeemedPointsReversedValueField;

	[OptionalField]
	private string AmountReversedField;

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
	public string ResponseCode
	{
		get
		{
			return ResponseCodeField;
		}
		set
		{
			if (!object.ReferenceEquals(ResponseCodeField, value))
			{
				ResponseCodeField = value;
				RaisePropertyChanged("ResponseCode");
			}
		}
	}

	[DataMember(EmitDefaultValue = false, Order = 1)]
	public string Response
	{
		get
		{
			return ResponseField;
		}
		set
		{
			if (!object.ReferenceEquals(ResponseField, value))
			{
				ResponseField = value;
				RaisePropertyChanged("Response");
			}
		}
	}

	[DataMember(EmitDefaultValue = false, Order = 2)]
	public string DuePointsValue
	{
		get
		{
			return DuePointsValueField;
		}
		set
		{
			if (!object.ReferenceEquals(DuePointsValueField, value))
			{
				DuePointsValueField = value;
				RaisePropertyChanged("DuePointsValue");
			}
		}
	}

	[DataMember(EmitDefaultValue = false, Order = 3)]
	public string RedeemedPointsReversedValue
	{
		get
		{
			return RedeemedPointsReversedValueField;
		}
		set
		{
			if (!object.ReferenceEquals(RedeemedPointsReversedValueField, value))
			{
				RedeemedPointsReversedValueField = value;
				RaisePropertyChanged("RedeemedPointsReversedValue");
			}
		}
	}

	[DataMember(EmitDefaultValue = false, Order = 4)]
	public string AmountReversed
	{
		get
		{
			return AmountReversedField;
		}
		set
		{
			if (!object.ReferenceEquals(AmountReversedField, value))
			{
				AmountReversedField = value;
				RaisePropertyChanged("AmountReversed");
			}
		}
	}

	[method: DebuggerNonUserCode]
	public event PropertyChangedEventHandler PropertyChanged;

	[DebuggerNonUserCode]
	public PurchaseReversalResponse()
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
