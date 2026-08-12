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
[DataContract(Name = "InboxResponse", Namespace = "http://schemas.datacontract.org/2004/07/CBSCustomerAPI")]
[DebuggerStepThrough]
public class InboxResponse : IExtensibleDataObject, INotifyPropertyChanged
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	[NonSerialized]
	private ExtensionDataObject extensionDataField;

	[OptionalField]
	private string MobileField;

	[OptionalField]
	private string ReplyField;

	[OptionalField]
	private string ReplyDateField;

	[OptionalField]
	private string ErrorMessageField;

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
	public string Mobile
	{
		get
		{
			return MobileField;
		}
		set
		{
			if (!object.ReferenceEquals(MobileField, value))
			{
				MobileField = value;
				RaisePropertyChanged("Mobile");
			}
		}
	}

	[DataMember]
	public string Reply
	{
		get
		{
			return ReplyField;
		}
		set
		{
			if (!object.ReferenceEquals(ReplyField, value))
			{
				ReplyField = value;
				RaisePropertyChanged("Reply");
			}
		}
	}

	[DataMember]
	public string ReplyDate
	{
		get
		{
			return ReplyDateField;
		}
		set
		{
			if (!object.ReferenceEquals(ReplyDateField, value))
			{
				ReplyDateField = value;
				RaisePropertyChanged("ReplyDate");
			}
		}
	}

	[DataMember(Order = 3)]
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

	[method: DebuggerNonUserCode]
	public event PropertyChangedEventHandler PropertyChanged;

	[DebuggerNonUserCode]
	public InboxResponse()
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
