using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Candela.HOWebService;

[Serializable]
[XmlType(Namespace = "http://www.lumensoft.biz/")]
[DesignerCategory("code")]
[DebuggerStepThrough]
[GeneratedCode("System.Xml", "4.8.4084.0")]
public class RFIDMappingDetail
{
	private string rFIDField;

	private string batchNoField;

	private DateTime expiryDateField;

	/// <remarks />
	public string RFID
	{
		get
		{
			return rFIDField;
		}
		set
		{
			rFIDField = value;
		}
	}

	public string BatchNo
	{
		get
		{
			return batchNoField;
		}
		set
		{
			batchNoField = value;
		}
	}

	/// <remarks />
	public DateTime ExpiryDate
	{
		get
		{
			return expiryDateField;
		}
		set
		{
			expiryDateField = value;
		}
	}

	[DebuggerNonUserCode]
	public RFIDMappingDetail()
	{
	}
}
