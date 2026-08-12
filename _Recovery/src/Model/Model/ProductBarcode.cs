using System.Diagnostics;

namespace Model;

public class ProductBarcode
{
	private int _TemplateProductBarcodeID;

	private string _BarcodeName;

	private string _ImageName;

	private string _RptFileName;

	private bool _WithSizeColor;

	private bool _IsActive;

	private int _NoOfRows;

	private int _NoOfColumns;

	private string _LeftMargin;

	private string _TopMargin;

	private int _MaxProductCode;

	private string _DefaultLeftMargin;

	private string _DefaultRightMargin;

	public int template_product_barcode_id
	{
		get
		{
			return _TemplateProductBarcodeID;
		}
		set
		{
			_TemplateProductBarcodeID = value;
		}
	}

	public string BarcodeName
	{
		get
		{
			return _BarcodeName;
		}
		set
		{
			_BarcodeName = value;
		}
	}

	public string ImageName
	{
		get
		{
			return _ImageName;
		}
		set
		{
			_ImageName = value;
		}
	}

	public string RptFileName
	{
		get
		{
			return _RptFileName;
		}
		set
		{
			_RptFileName = value;
		}
	}

	public bool WithSizeColor
	{
		get
		{
			return _WithSizeColor;
		}
		set
		{
			_WithSizeColor = value;
		}
	}

	public bool IsActive
	{
		get
		{
			return _IsActive;
		}
		set
		{
			_IsActive = value;
		}
	}

	public int NoOfRows
	{
		get
		{
			return _NoOfRows;
		}
		set
		{
			_NoOfRows = value;
		}
	}

	public int NoOfColumns
	{
		get
		{
			return _NoOfColumns;
		}
		set
		{
			_NoOfColumns = value;
		}
	}

	public string LeftMargin
	{
		get
		{
			return _LeftMargin;
		}
		set
		{
			_LeftMargin = value;
		}
	}

	public string TopMargin
	{
		get
		{
			return _TopMargin;
		}
		set
		{
			_TopMargin = value;
		}
	}

	public int MaxProductCode
	{
		get
		{
			return _MaxProductCode;
		}
		set
		{
			_MaxProductCode = value;
		}
	}

	public string DefaultLeftMargin
	{
		get
		{
			return _DefaultLeftMargin;
		}
		set
		{
			_DefaultLeftMargin = value;
		}
	}

	public string DefaultRightMargin
	{
		get
		{
			return _DefaultRightMargin;
		}
		set
		{
			_DefaultRightMargin = value;
		}
	}

	[DebuggerNonUserCode]
	public ProductBarcode()
	{
	}
}
