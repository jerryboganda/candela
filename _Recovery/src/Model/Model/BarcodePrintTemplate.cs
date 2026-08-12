using System;
using System.Collections.Generic;
using Microsoft.VisualBasic.CompilerServices;

namespace Model;

public class BarcodePrintTemplate
{
	private int _Template_ID;

	private string _Template_Name;

	private int _Printer;

	private string _PrinterPort;

	private int _BarcodeType;

	private double _LabelWidth;

	private double _LabelHeight;

	private int _LabelColumn;

	private int _LabelXDistance;

	private int _MaxLength;

	private string _Font;

	private double _BarXPosition;

	private double _BarYPosition;

	private string _Bar_Readable;

	private int _BarHeight;

	private int _BarRotation;

	private string _BarNarrow;

	private int _BarWide;

	private string _ImageName;

	private int _BarWidth;

	private double _PrintAreaWidth;

	private double _PrintAreaHeight;

	private bool _PrintLogo;

	private bool _PrintRFID;

	private List<BarcodePrintTemplateDetail> _BarcodeDetails;

	private ActivityLog _ActivityLog;

	private SecurityUser _UserInfo;

	public SecurityUser UserInfo
	{
		get
		{
			return _UserInfo;
		}
		set
		{
			_UserInfo = value;
		}
	}

	/// ------------END of CR # 3350 -----------------
	public int MaxLength
	{
		get
		{
			return _MaxLength;
		}
		set
		{
			_MaxLength = value;
		}
	}

	public string Font
	{
		get
		{
			return _Font;
		}
		set
		{
			_Font = value;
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

	public List<BarcodePrintTemplateDetail> BarcodeDetails
	{
		get
		{
			return _BarcodeDetails;
		}
		set
		{
			_BarcodeDetails = value;
		}
	}

	public ActivityLog ActivityLog
	{
		get
		{
			return _ActivityLog;
		}
		set
		{
			_ActivityLog = value;
		}
	}

	public int TemplateID
	{
		get
		{
			return _Template_ID;
		}
		set
		{
			_Template_ID = value;
		}
	}

	public string TemplateName
	{
		get
		{
			return _Template_Name;
		}
		set
		{
			_Template_Name = value;
		}
	}

	public string PrinterPort
	{
		get
		{
			return _PrinterPort;
		}
		set
		{
			_PrinterPort = value;
		}
	}

	public int BarcodePrinter
	{
		get
		{
			return _Printer;
		}
		set
		{
			_Printer = value;
		}
	}

	public int BarcodeType
	{
		get
		{
			return _BarcodeType;
		}
		set
		{
			_BarcodeType = value;
		}
	}

	public double LabelWidth
	{
		get
		{
			return _LabelWidth;
		}
		set
		{
			_LabelWidth = value;
		}
	}

	public double LabelHeight
	{
		get
		{
			return _LabelHeight;
		}
		set
		{
			_LabelHeight = value;
		}
	}

	public int LabelColumns
	{
		get
		{
			return _LabelColumn;
		}
		set
		{
			_LabelColumn = value;
		}
	}

	public string LabelXDistance
	{
		get
		{
			return Conversions.ToString(_LabelXDistance);
		}
		set
		{
			_LabelXDistance = Conversions.ToInteger(value);
		}
	}

	public int BarXPosition
	{
		get
		{
			return checked((int)Math.Round(_BarXPosition));
		}
		set
		{
			_BarXPosition = value;
		}
	}

	public int BarYPosition
	{
		get
		{
			return checked((int)Math.Round(_BarYPosition));
		}
		set
		{
			_BarYPosition = value;
		}
	}

	public string BarReadable
	{
		get
		{
			return _Bar_Readable;
		}
		set
		{
			_Bar_Readable = value;
		}
	}

	public int BarHeight
	{
		get
		{
			return _BarHeight;
		}
		set
		{
			_BarHeight = value;
		}
	}

	public int BarRotation
	{
		get
		{
			return _BarRotation;
		}
		set
		{
			_BarRotation = value;
		}
	}

	public string BarNarrow
	{
		get
		{
			return _BarNarrow;
		}
		set
		{
			_BarNarrow = value;
		}
	}

	public int BarWide
	{
		get
		{
			return _BarWide;
		}
		set
		{
			_BarWide = value;
		}
	}

	public double BarWidth
	{
		get
		{
			return _BarWidth;
		}
		set
		{
			_BarWidth = checked((int)Math.Round(value));
		}
	}

	public double PrintAreaWidth
	{
		get
		{
			return _PrintAreaWidth;
		}
		set
		{
			_PrintAreaWidth = value;
		}
	}

	public double PrintAreaHeight
	{
		get
		{
			return _PrintAreaHeight;
		}
		set
		{
			_PrintAreaHeight = value;
		}
	}

	public bool PrintLogo
	{
		get
		{
			return _PrintLogo;
		}
		set
		{
			_PrintLogo = value;
		}
	}

	public bool PrintRFID
	{
		get
		{
			return _PrintRFID;
		}
		set
		{
			_PrintRFID = value;
		}
	}

	public BarcodePrintTemplate()
	{
		_ActivityLog = new ActivityLog();
		_BarcodeDetails = new List<BarcodePrintTemplateDetail>();
	}
}
