using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Candela.HOWebService;

[Serializable]
[DesignerCategory("code")]
[XmlType(Namespace = "http://www.lumensoft.biz/")]
[DebuggerStepThrough]
[GeneratedCode("System.Xml", "4.8.4084.0")]
public class CouponNoDetail
{
	private string couponNoField;

	/// <remarks />
	public string CouponNo
	{
		get
		{
			return couponNoField;
		}
		set
		{
			couponNoField = value;
		}
	}

	[DebuggerNonUserCode]
	public CouponNoDetail()
	{
	}
}
