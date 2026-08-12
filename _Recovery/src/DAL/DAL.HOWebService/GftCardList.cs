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
[DesignerCategory("code")]
[GeneratedCode("System.Xml", "4.7.2612.0")]
[DebuggerStepThrough]
public class GftCardList
{
	private decimal gftCardAmtField;

	private int gftCardIDField;

	private int gftCardNoField;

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

	/// <remarks />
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
