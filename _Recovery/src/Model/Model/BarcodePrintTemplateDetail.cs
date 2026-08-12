namespace Model;

public class BarcodePrintTemplateDetail
{
	private ActivityLog _ActivityLog;

	private int _ID;

	private bool _PrintOnLabel;

	private string _LabelField;

	private double _X;

	private double _Y;

	private string _Font;

	private string _FontWidth;

	private string _FontHeight;

	private string _Rotation;

	private bool _isBold;

	private double _FieldWidth;

	private double _FieldHeight;

	private int _FieldLength;

	private string _Prefix;

	public string FieldPrefix
	{
		get
		{
			return _Prefix;
		}
		set
		{
			_Prefix = value;
		}
	}

	public int FieldLength
	{
		get
		{
			return _FieldLength;
		}
		set
		{
			_FieldLength = value;
		}
	}

	public double FieldHeight
	{
		get
		{
			return _FieldHeight;
		}
		set
		{
			_FieldHeight = value;
		}
	}

	public double FieldWidth
	{
		get
		{
			return _FieldWidth;
		}
		set
		{
			_FieldWidth = value;
		}
	}

	public string Rotation
	{
		get
		{
			return _Rotation;
		}
		set
		{
			_Rotation = value;
		}
	}

	public string FontHeight
	{
		get
		{
			return _FontHeight;
		}
		set
		{
			_FontHeight = value;
		}
	}

	public string FontWidth
	{
		get
		{
			return _FontWidth;
		}
		set
		{
			_FontWidth = value;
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

	public double Y
	{
		get
		{
			return _Y;
		}
		set
		{
			_Y = value;
		}
	}

	public double X
	{
		get
		{
			return _X;
		}
		set
		{
			_X = value;
		}
	}

	public string LabelField
	{
		get
		{
			return _LabelField;
		}
		set
		{
			_LabelField = value;
		}
	}

	public bool PrintOnLabel
	{
		get
		{
			return _PrintOnLabel;
		}
		set
		{
			_PrintOnLabel = value;
		}
	}

	public int ID
	{
		get
		{
			return _ID;
		}
		set
		{
			_ID = value;
		}
	}

	public bool isBold
	{
		get
		{
			return _isBold;
		}
		set
		{
			_isBold = value;
		}
	}

	public BarcodePrintTemplateDetail()
	{
		_ActivityLog = new ActivityLog();
	}
}
