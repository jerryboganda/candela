namespace Model;

public class TaxCodes
{
	private int _TaxID;

	private string _TaxName;

	private string _TaxCode;

	private bool _IsSelected;

	private double _DefaultValue;

	private string _ApplicableFor;

	private ActivityLog _ActivityLog;

	private string _Description;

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

	public int TaxID
	{
		get
		{
			return _TaxID;
		}
		set
		{
			_TaxID = value;
		}
	}

	public string TaxName
	{
		get
		{
			return _TaxName;
		}
		set
		{
			_TaxName = value;
		}
	}

	public string TaxCode
	{
		get
		{
			return _TaxCode;
		}
		set
		{
			_TaxCode = value;
		}
	}

	public bool IsSelected
	{
		get
		{
			return _IsSelected;
		}
		set
		{
			_IsSelected = value;
		}
	}

	public double DefaultValue
	{
		get
		{
			return _DefaultValue;
		}
		set
		{
			_DefaultValue = value;
		}
	}

	public string ApplicableFor
	{
		get
		{
			return _ApplicableFor;
		}
		set
		{
			_ApplicableFor = value;
		}
	}

	public string Description
	{
		get
		{
			return _Description;
		}
		set
		{
			_Description = value;
		}
	}

	public TaxCodes()
	{
		_ActivityLog = new ActivityLog();
	}
}
