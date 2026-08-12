using System;
using Microsoft.VisualBasic.CompilerServices;

namespace Model;

public class PricingTemplateDetail
{
	private int _ProductItemId;

	private string _TechnicalDetails;

	private int _MinQuantity;

	private int _MaxQuantity;

	private double _DiscountPrice;

	private double _ConversionFactor;

	private int _Sampling;

	private int _FOC;

	private int _SupplierProductRefrenceCode;

	private int _Scheme;

	private string _VendorCode;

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

	public int TechnicalDetails
	{
		get
		{
			return Conversions.ToInteger(_TechnicalDetails);
		}
		set
		{
			_TechnicalDetails = Conversions.ToString(value);
		}
	}

	public int MinQuantity
	{
		get
		{
			return _MinQuantity;
		}
		set
		{
			_MinQuantity = value;
		}
	}

	public int MaxQuantity
	{
		get
		{
			return _MaxQuantity;
		}
		set
		{
			_MaxQuantity = value;
		}
	}

	public int ConversionFactor
	{
		get
		{
			return checked((int)Math.Round(_ConversionFactor));
		}
		set
		{
			_ConversionFactor = value;
		}
	}

	public int Sampling
	{
		get
		{
			return _Sampling;
		}
		set
		{
			_Sampling = value;
		}
	}

	public double DiscountPrice
	{
		get
		{
			return _DiscountPrice;
		}
		set
		{
			_DiscountPrice = value;
		}
	}

	public int FOC
	{
		get
		{
			return _FOC;
		}
		set
		{
			_FOC = value;
		}
	}

	public int SupplierProductRefrenceCode
	{
		get
		{
			return _SupplierProductRefrenceCode;
		}
		set
		{
			_SupplierProductRefrenceCode = value;
		}
	}

	public int Scheme
	{
		get
		{
			return _Scheme;
		}
		set
		{
			_Scheme = value;
		}
	}

	public string VendorCode
	{
		get
		{
			return _VendorCode;
		}
		set
		{
			_VendorCode = value;
		}
	}

	public PricingTemplateDetail()
	{
		_VendorCode = string.Empty;
	}
}
