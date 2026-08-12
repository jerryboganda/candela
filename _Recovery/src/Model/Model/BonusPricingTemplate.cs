using System;
using System.Diagnostics;

namespace Model;

public class BonusPricingTemplate
{
	private int _TemplateId;

	private string _TemplateCode;

	private string _TemplateName;

	private int _SupplierId;

	private DateTime _StartDate;

	public int TemplateId
	{
		get
		{
			return _TemplateId;
		}
		set
		{
			_TemplateId = value;
		}
	}

	public string TemplateCode
	{
		get
		{
			return _TemplateCode;
		}
		set
		{
			_TemplateCode = value;
		}
	}

	public string TemplateName
	{
		get
		{
			return _TemplateName;
		}
		set
		{
			_TemplateName = value;
		}
	}

	public int SupplierId
	{
		get
		{
			return _SupplierId;
		}
		set
		{
			_SupplierId = value;
		}
	}

	public DateTime StartDate
	{
		get
		{
			return _StartDate;
		}
		set
		{
			_StartDate = value;
		}
	}

	[DebuggerNonUserCode]
	public BonusPricingTemplate()
	{
	}
}
