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
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
[DataContract(Name = "DynamicList", Namespace = "http://schemas.datacontract.org/2004/07/CBSCustomerAPI")]
[DebuggerStepThrough]
public class DynamicList : IExtensibleDataObject, INotifyPropertyChanged
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	[NonSerialized]
	private ExtensionDataObject extensionDataField;

	[OptionalField]
	private string NumberField;

	[OptionalField]
	private string Var1Field;

	[OptionalField]
	private string Var2Field;

	[OptionalField]
	private string Var3Field;

	[OptionalField]
	private string Var4Field;

	[OptionalField]
	private string Var5Field;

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

	[DataMember]
	public string Var1
	{
		get
		{
			return Var1Field;
		}
		set
		{
			if (!object.ReferenceEquals(Var1Field, value))
			{
				Var1Field = value;
				RaisePropertyChanged("Var1");
			}
		}
	}

	[DataMember]
	public string Var2
	{
		get
		{
			return Var2Field;
		}
		set
		{
			if (!object.ReferenceEquals(Var2Field, value))
			{
				Var2Field = value;
				RaisePropertyChanged("Var2");
			}
		}
	}

	[DataMember]
	public string Var3
	{
		get
		{
			return Var3Field;
		}
		set
		{
			if (!object.ReferenceEquals(Var3Field, value))
			{
				Var3Field = value;
				RaisePropertyChanged("Var3");
			}
		}
	}

	[DataMember]
	public string Var4
	{
		get
		{
			return Var4Field;
		}
		set
		{
			if (!object.ReferenceEquals(Var4Field, value))
			{
				Var4Field = value;
				RaisePropertyChanged("Var4");
			}
		}
	}

	[DataMember]
	public string Var5
	{
		get
		{
			return Var5Field;
		}
		set
		{
			if (!object.ReferenceEquals(Var5Field, value))
			{
				Var5Field = value;
				RaisePropertyChanged("Var5");
			}
		}
	}

	[method: DebuggerNonUserCode]
	public event PropertyChangedEventHandler PropertyChanged;

	[DebuggerNonUserCode]
	public DynamicList()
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
