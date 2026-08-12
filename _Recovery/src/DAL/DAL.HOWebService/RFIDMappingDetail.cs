using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;
using Microsoft.VisualBasic.CompilerServices;

namespace DAL.HOWebService;

/// <remarks />
[Serializable]
[XmlType(Namespace = "http://www.lumensoft.biz/")]
[DebuggerStepThrough]
[GeneratedCode("System.Xml", "4.7.2612.0")]
[DesignerCategory("code")]
public class RFIDMappingDetail
{
	private string rFIDField;

	private string batchNoField;

	private DateTime expiryDateField;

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

	/// <remarks />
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
