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
[DebuggerStepThrough]
[DataContract(Name = "reportResponse", Namespace = "http://schemas.datacontract.org/2004/07/CBSCustomerAPI")]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
public class reportResponse : IExtensibleDataObject, INotifyPropertyChanged
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	[NonSerialized]
	private ExtensionDataObject extensionDataField;

	[OptionalField]
	private string MobileField;

	[OptionalField]
	private string MaskingField;

	[OptionalField]
	private string MessageField;

	[OptionalField]
	private string SentDateField;

	[OptionalField]
	private string STATUSField;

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

	[DataMember(Order = 1)]
	public string Masking
	{
		get
		{
			return MaskingField;
		}
		set
		{
			if (!object.ReferenceEquals(MaskingField, value))
			{
				MaskingField = value;
				RaisePropertyChanged("Masking");
			}
		}
	}

	[DataMember(Order = 2)]
	public string Message
	{
		get
		{
			return MessageField;
		}
		set
		{
			if (!object.ReferenceEquals(MessageField, value))
			{
				MessageField = value;
				RaisePropertyChanged("Message");
			}
		}
	}

	[DataMember(Order = 3)]
	public string SentDate
	{
		get
		{
			return SentDateField;
		}
		set
		{
			if (!object.ReferenceEquals(SentDateField, value))
			{
				SentDateField = value;
				RaisePropertyChanged("SentDate");
			}
		}
	}

	[DataMember(Order = 4)]
	public string STATUS
	{
		get
		{
			return STATUSField;
		}
		set
		{
			if (!object.ReferenceEquals(STATUSField, value))
			{
				STATUSField = value;
				RaisePropertyChanged("STATUS");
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

	[method: DebuggerNonUserCode]
	public event PropertyChangedEventHandler PropertyChanged;

	[DebuggerNonUserCode]
	public reportResponse()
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
