using System.Diagnostics;

namespace Model;

public class BarcodeTemplateDesigner
{
	private int _nd_id;

	private string _nd_templateName;

	private double _nd_columns;

	private double _nd_rows;

	private double _nd_labelWidth;

	private double _nd_labelHeight;

	private double _nd_labelTopGap;

	private double _nd_labelLeftGap;

	private double _nd_verticalGap;

	private double _nd_horizontalGap;

	private double _nd_barWidth;

	private double _nd_barHeight;

	private double _nd_sheetTopMargin;

	private double _nd_sheetLeftMargin;

	private string _nd_scale;

	private bool _nd_LaserPrinter;

	private int _nd_labelTemplateId;

	public bool PrinterType
	{
		get
		{
			return _nd_LaserPrinter;
		}
		set
		{
			_nd_LaserPrinter = value;
		}
	}

	public int ID
	{
		get
		{
			return _nd_id;
		}
		set
		{
			_nd_id = value;
		}
	}

	public string TemplateName
	{
		get
		{
			return _nd_templateName;
		}
		set
		{
			_nd_templateName = value;
		}
	}

	public double Columns
	{
		get
		{
			return _nd_columns;
		}
		set
		{
			_nd_columns = value;
		}
	}

	public double Rows
	{
		get
		{
			return _nd_rows;
		}
		set
		{
			_nd_rows = value;
		}
	}

	public double LabelWidth
	{
		get
		{
			return _nd_labelWidth;
		}
		set
		{
			_nd_labelWidth = value;
		}
	}

	public double LabelHeight
	{
		get
		{
			return _nd_labelHeight;
		}
		set
		{
			_nd_labelHeight = value;
		}
	}

	public double LabelTopGap
	{
		get
		{
			return _nd_labelTopGap;
		}
		set
		{
			_nd_labelTopGap = value;
		}
	}

	public double LabelLeftGap
	{
		get
		{
			return _nd_labelLeftGap;
		}
		set
		{
			_nd_labelLeftGap = value;
		}
	}

	public double VerticalGap
	{
		get
		{
			return _nd_verticalGap;
		}
		set
		{
			_nd_verticalGap = value;
		}
	}

	public double HorizontalGap
	{
		get
		{
			return _nd_horizontalGap;
		}
		set
		{
			_nd_horizontalGap = value;
		}
	}

	public double BarWidth
	{
		get
		{
			return _nd_barWidth;
		}
		set
		{
			_nd_barWidth = value;
		}
	}

	public double BarHeight
	{
		get
		{
			return _nd_barHeight;
		}
		set
		{
			_nd_barHeight = value;
		}
	}

	public double SheetTopMargin
	{
		get
		{
			return _nd_sheetTopMargin;
		}
		set
		{
			_nd_sheetTopMargin = value;
		}
	}

	public double SheetLeftMargin
	{
		get
		{
			return _nd_sheetLeftMargin;
		}
		set
		{
			_nd_sheetLeftMargin = value;
		}
	}

	public string Scale
	{
		get
		{
			return _nd_scale;
		}
		set
		{
			_nd_scale = value;
		}
	}

	public int LabelTemplateId
	{
		get
		{
			return _nd_labelTemplateId;
		}
		set
		{
			_nd_labelTemplateId = value;
		}
	}

	[DebuggerNonUserCode]
	public BarcodeTemplateDesigner()
	{
	}
}
