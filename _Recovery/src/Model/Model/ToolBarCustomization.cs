namespace Model;

public class ToolBarCustomization
{
	private SecurityGroup _Group;

	private int _ButtonIndex;

	private string _Caption;

	private string _ToolTip;

	private string _LinkScreenName;

	private double _Width;

	private double _Height;

	private bool _Status;

	private int _SortOrder;

	private int _ID;

	private ActivityLog _ActivityLog;

	private byte[] _Image;

	public byte[] Image
	{
		get
		{
			return _Image;
		}
		set
		{
			_Image = value;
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

	public int SortOrder
	{
		get
		{
			return _SortOrder;
		}
		set
		{
			_SortOrder = value;
		}
	}

	public bool Status
	{
		get
		{
			return _Status;
		}
		set
		{
			_Status = value;
		}
	}

	public double Height
	{
		get
		{
			return _Height;
		}
		set
		{
			_Height = value;
		}
	}

	public double Width
	{
		get
		{
			return _Width;
		}
		set
		{
			_Width = value;
		}
	}

	public string LinkScreenName
	{
		get
		{
			return _LinkScreenName;
		}
		set
		{
			_LinkScreenName = value;
		}
	}

	public string ToolTip
	{
		get
		{
			return _ToolTip;
		}
		set
		{
			_ToolTip = value;
		}
	}

	public string Caption
	{
		get
		{
			return _Caption;
		}
		set
		{
			_Caption = value;
		}
	}

	public int ButtonIndex
	{
		get
		{
			return _ButtonIndex;
		}
		set
		{
			_ButtonIndex = value;
		}
	}

	public SecurityGroup Group
	{
		get
		{
			return _Group;
		}
		set
		{
			_Group = value;
		}
	}

	public ToolBarCustomization()
	{
		_ButtonIndex = 0;
		_Caption = string.Empty;
		_ToolTip = string.Empty;
		_LinkScreenName = string.Empty;
		_Width = 0.0;
		_Height = 0.0;
		_Status = false;
		_SortOrder = 0;
		_ID = 0;
	}
}
