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
[DataContract(Name = "BulkSMSResquest", Namespace = "http://schemas.datacontract.org/2004/07/CBSCustomerAPI")]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
[DebuggerStepThrough]
public class BulkSMSResquest : IExtensibleDataObject, INotifyPropertyChanged
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	[NonSerialized]
	private ExtensionDataObject extensionDataField;

	[OptionalField]
	private string loginIdField;

	[OptionalField]
	private string loginPasswordField;

	[OptionalField]
	private string CampaignNameField;

	[OptionalField]
	private string MaskField;

	[OptionalField]
	private string MessageField;

	[OptionalField]
	private string UniCodeField;

	[OptionalField]
	private numbersList[] lstNLField;

	[OptionalField]
	private string CampaignDateField;

	[OptionalField]
	private string ShortCodePreferedField;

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
	public string loginId
	{
		get
		{
			return loginIdField;
		}
		set
		{
			if (!object.ReferenceEquals(loginIdField, value))
			{
				loginIdField = value;
				RaisePropertyChanged("loginId");
			}
		}
	}

	[DataMember]
	public string loginPassword
	{
		get
		{
			return loginPasswordField;
		}
		set
		{
			if (!object.ReferenceEquals(loginPasswordField, value))
			{
				loginPasswordField = value;
				RaisePropertyChanged("loginPassword");
			}
		}
	}

	[DataMember(Order = 2)]
	public string CampaignName
	{
		get
		{
			return CampaignNameField;
		}
		set
		{
			if (!object.ReferenceEquals(CampaignNameField, value))
			{
				CampaignNameField = value;
				RaisePropertyChanged("CampaignName");
			}
		}
	}

	[DataMember(Order = 3)]
	public string Mask
	{
		get
		{
			return MaskField;
		}
		set
		{
			if (!object.ReferenceEquals(MaskField, value))
			{
				MaskField = value;
				RaisePropertyChanged("Mask");
			}
		}
	}

	[DataMember(Order = 4)]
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

	[DataMember(Order = 5)]
	public string UniCode
	{
		get
		{
			return UniCodeField;
		}
		set
		{
			if (!object.ReferenceEquals(UniCodeField, value))
			{
				UniCodeField = value;
				RaisePropertyChanged("UniCode");
			}
		}
	}

	[DataMember(Order = 6)]
	public numbersList[] lstNL
	{
		get
		{
			return lstNLField;
		}
		set
		{
			if (!object.ReferenceEquals(lstNLField, value))
			{
				lstNLField = value;
				RaisePropertyChanged("lstNL");
			}
		}
	}

	[DataMember(Order = 7)]
	public string CampaignDate
	{
		get
		{
			return CampaignDateField;
		}
		set
		{
			if (!object.ReferenceEquals(CampaignDateField, value))
			{
				CampaignDateField = value;
				RaisePropertyChanged("CampaignDate");
			}
		}
	}

	[DataMember(Order = 8)]
	public string ShortCodePrefered
	{
		get
		{
			return ShortCodePreferedField;
		}
		set
		{
			if (!object.ReferenceEquals(ShortCodePreferedField, value))
			{
				ShortCodePreferedField = value;
				RaisePropertyChanged("ShortCodePrefered");
			}
		}
	}

	[method: DebuggerNonUserCode]
	public event PropertyChangedEventHandler PropertyChanged;

	[DebuggerNonUserCode]
	public BulkSMSResquest()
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
