using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using Microsoft.VisualBasic.CompilerServices;

namespace DAL.ZongSmsService;

[Serializable]
[DataContract(Name = "numbersList", Namespace = "http://schemas.datacontract.org/2004/07/CBSCustomerAPI")]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
[DebuggerStepThrough]
public class numbersList : IExtensibleDataObject, INotifyPropertyChanged
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	[NonSerialized]
	private ExtensionDataObject extensionDataField;

	[OptionalField]
	private string NumberField;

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

	[DataMember]
	public string Number
	{
		get
		{
			return NumberField;
		}
		set
		{
			if (!object.ReferenceEquals(NumberField, value))
			{
				NumberField = value;
				RaisePropertyChanged("Number");
			}
		}
	}

	[method: DebuggerNonUserCode]
	public event PropertyChangedEventHandler PropertyChanged;

	[DebuggerNonUserCode]
	public numbersList()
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
