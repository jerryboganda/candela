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
[DataContract(Name = "CounterResponse", Namespace = "http://schemas.datacontract.org/2004/07/CBSCustomerAPI")]
[DebuggerStepThrough]
public class CounterResponse : IExtensibleDataObject, INotifyPropertyChanged
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	[NonSerialized]
	private ExtensionDataObject extensionDataField;

	[OptionalField]
	private string Total_BalanceField;

	[OptionalField]
	private string Total_BroadcastedField;

	[OptionalField]
	private string Total_SuccessfulField;

	[OptionalField]
	private string Total_FailedField;

	[OptionalField]
	private string User_MasksField;

	[OptionalField]
	private string ErrorMessageField;

	[OptionalField]
	private string Total_Promotional_SMSField;

	[OptionalField]
	private string Total_Transactional_SMSField;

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
	public string Total_Balance
	{
		get
		{
			return Total_BalanceField;
		}
		set
		{
			if (!object.ReferenceEquals(Total_BalanceField, value))
			{
				Total_BalanceField = value;
				RaisePropertyChanged("Total_Balance");
			}
		}
	}

	[DataMember]
	public string Total_Broadcasted
	{
		get
		{
			return Total_BroadcastedField;
		}
		set
		{
			if (!object.ReferenceEquals(Total_BroadcastedField, value))
			{
				Total_BroadcastedField = value;
				RaisePropertyChanged("Total_Broadcasted");
			}
		}
	}

	[DataMember]
	public string Total_Successful
	{
		get
		{
			return Total_SuccessfulField;
		}
		set
		{
			if (!object.ReferenceEquals(Total_SuccessfulField, value))
			{
				Total_SuccessfulField = value;
				RaisePropertyChanged("Total_Successful");
			}
		}
	}

	[DataMember(Order = 3)]
	public string Total_Failed
	{
		get
		{
			return Total_FailedField;
		}
		set
		{
			if (!object.ReferenceEquals(Total_FailedField, value))
			{
				Total_FailedField = value;
				RaisePropertyChanged("Total_Failed");
			}
		}
	}

	[DataMember(Order = 4)]
	public string User_Masks
	{
		get
		{
			return User_MasksField;
		}
		set
		{
			if (!object.ReferenceEquals(User_MasksField, value))
			{
				User_MasksField = value;
				RaisePropertyChanged("User_Masks");
			}
		}
	}

	[DataMember(Order = 5)]
	public string ErrorMessage
	{
		get
		{
			return ErrorMessageField;
		}
		set
		{
			if (!object.ReferenceEquals(ErrorMessageField, value))
			{
				ErrorMessageField = value;
				RaisePropertyChanged("ErrorMessage");
			}
		}
	}

	[DataMember(Order = 6)]
	public string Total_Promotional_SMS
	{
		get
		{
			return Total_Promotional_SMSField;
		}
		set
		{
			if (!object.ReferenceEquals(Total_Promotional_SMSField, value))
			{
				Total_Promotional_SMSField = value;
				RaisePropertyChanged("Total_Promotional_SMS");
			}
		}
	}

	[DataMember(Order = 7)]
	public string Total_Transactional_SMS
	{
		get
		{
			return Total_Transactional_SMSField;
		}
		set
		{
			if (!object.ReferenceEquals(Total_Transactional_SMSField, value))
			{
				Total_Transactional_SMSField = value;
				RaisePropertyChanged("Total_Transactional_SMS");
			}
		}
	}

	[method: DebuggerNonUserCode]
	public event PropertyChangedEventHandler PropertyChanged;

	[DebuggerNonUserCode]
	public CounterResponse()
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
