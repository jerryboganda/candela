using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;
using Microsoft.VisualBasic.CompilerServices;

namespace DAL.HOWebService;

[Serializable]
[DesignerCategory("code")]
[DebuggerStepThrough]
[GeneratedCode("System.Xml", "4.7.2612.0")]
[XmlType(Namespace = "http://www.lumensoft.biz/")]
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
