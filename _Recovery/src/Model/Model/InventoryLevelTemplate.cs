using Microsoft.VisualBasic.CompilerServices;

namespace Model;

public class InventoryLevelTemplate
{
	private int _ShopID;

	private string _TemplateName;

	private int _Min;

	private int _Max;

	private int _Opt;

	private int _reorder;

	private ActivityLog _ActivityLog;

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

	public int ShopID
	{
		get
		{
			return _ShopID;
		}
		set
		{
			_ShopID = value;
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

	public string Min
	{
		get
		{
			return Conversions.ToString(_Min);
		}
		set
		{
			_Min = Conversions.ToInteger(value);
		}
	}

	public string Max
	{
		get
		{
			return Conversions.ToString(_Max);
		}
		set
		{
			_Max = Conversions.ToInteger(value);
		}
	}

	public int Opt
	{
		get
		{
			return _Opt;
		}
		set
		{
			_Opt = value;
		}
	}

	public int Reorder
	{
		get
		{
			return _reorder;
		}
		set
		{
			_reorder = value;
		}
	}

	public InventoryLevelTemplate()
	{
		_ActivityLog = new ActivityLog();
	}
}
