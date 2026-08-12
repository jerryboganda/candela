using System;
using System.Diagnostics;

namespace Model;

public class PoTemplate
{
	public enum EnumPoTemplate
	{
		GrnTemplateId,
		ProductItemId,
		CurrentRetailPrice,
		Qty,
		Foc,
		MRP,
		TP,
		DiscPercent,
		TOffer,
		GstPercentTP,
		GstPercentMRP,
		GstSuggested,
		SecondDiscPercent,
		SecondTOffer,
		FocGstPercent,
		FocGstSuggested,
		NetCost,
		TemplateDate,
		Active
	}

	private int _GrnTemplateId;

	private int _ProductItemId;

	private double _CurrentRetailPrice;

	private double _Qty;

	private double _Foc;

	private double _MRP;

	private double _TP;

	private double _DiscPercent;

	private double _TOffer;

	private double _GstPercentTP;

	private double _GstPercentMRP;

	private double _GstSuggested;

	private double _SecondDiscPercent;

	private double _SecondTOffer;

	private double _FocGstPercent;

	private double _FocGstSuggested;

	private double _NetCost;

	private DateTime? _TemplateDate;

	private bool _Active;

	public int GrnTemplateId
	{
		get
		{
			return _GrnTemplateId;
		}
		set
		{
			_GrnTemplateId = value;
		}
	}

	public int ProductItemId
	{
		get
		{
			return _ProductItemId;
		}
		set
		{
			_ProductItemId = value;
		}
	}

	public double CurrentRetailPrice
	{
		get
		{
			return _CurrentRetailPrice;
		}
		set
		{
			_CurrentRetailPrice = value;
		}
	}

	public double Qty
	{
		get
		{
			return _Qty;
		}
		set
		{
			_Qty = value;
		}
	}

	public double Foc
	{
		get
		{
			return _Foc;
		}
		set
		{
			_Foc = value;
		}
	}

	public double MRP
	{
		get
		{
			return _MRP;
		}
		set
		{
			_MRP = value;
		}
	}

	public double TP
	{
		get
		{
			return _TP;
		}
		set
		{
			_TP = value;
		}
	}

	public double DiscPercent
	{
		get
		{
			return _DiscPercent;
		}
		set
		{
			_DiscPercent = value;
		}
	}

	public double TOffer
	{
		get
		{
			return _TOffer;
		}
		set
		{
			_TOffer = value;
		}
	}

	public double GstPercentTP
	{
		get
		{
			return _GstPercentTP;
		}
		set
		{
			_GstPercentTP = value;
		}
	}

	public double GstPercentMRP
	{
		get
		{
			return _GstPercentMRP;
		}
		set
		{
			_GstPercentMRP = value;
		}
	}

	public double GstSuggested
	{
		get
		{
			return _GstSuggested;
		}
		set
		{
			_GstSuggested = value;
		}
	}

	public double SecondDiscPercent
	{
		get
		{
			return _SecondDiscPercent;
		}
		set
		{
			_SecondDiscPercent = value;
		}
	}

	public double SecondTOffer
	{
		get
		{
			return _SecondTOffer;
		}
		set
		{
			_SecondTOffer = value;
		}
	}

	public double FocGstPercent
	{
		get
		{
			return _FocGstPercent;
		}
		set
		{
			_FocGstPercent = value;
		}
	}

	public double FocGstSuggested
	{
		get
		{
			return _FocGstSuggested;
		}
		set
		{
			_FocGstSuggested = value;
		}
	}

	public double NetCost
	{
		get
		{
			return _NetCost;
		}
		set
		{
			_NetCost = value;
		}
	}

	public DateTime? TemplateDate
	{
		get
		{
			return _TemplateDate;
		}
		set
		{
			_TemplateDate = value;
		}
	}

	public bool Active
	{
		get
		{
			return _Active;
		}
		set
		{
			_Active = value;
		}
	}

	[DebuggerNonUserCode]
	public PoTemplate()
	{
	}
}
