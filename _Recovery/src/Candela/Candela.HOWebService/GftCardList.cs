using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Candela.HOWebService;

[Serializable]
[GeneratedCode("System.Xml", "4.8.4084.0")]
[XmlType(Namespace = "http://www.lumensoft.biz/")]
[DesignerCategory("code")]
[DebuggerStepThrough]
public class GftCardList
{
	private decimal gftCardAmtField;

	private int gftCardIDField;

	private int gftCardNoField;

	/// <remarks />
	public decimal gftCardAmt
	{
		get
		{
			return gftCardAmtField;
		}
		set
		{
			gftCardAmtField = value;
		}
	}

	public int gftCardID
	{
		get
		{
			return gftCardIDField;
		}
		set
		{
			gftCardIDField = value;
		}
	}

	/// <remarks />
	public int GftCardNo
	{
		get
		{
			return gftCardNoField;
		}
		set
		{
			gftCardNoField = value;
		}
	}

	[DebuggerNonUserCode]
	public GftCardList()
	{
	}
}
