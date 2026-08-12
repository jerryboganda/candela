namespace Model;

public class SMSConfiguration
{
	private int _SMSConfig_ID;

	private string _SMSCode;

	private string _ScreenName;

	private string _Mode;

	private string _SMSRecipient;

	private bool _SendSMS;

	private bool _IsBranded;

	private string _SMS;

	private string _PhoneNumber;

	private ActivityLog _ActivityLog;

	public int SMSConfig_id
	{
		get
		{
			return _SMSConfig_ID;
		}
		set
		{
			_SMSConfig_ID = value;
		}
	}

	public string SMSCode
	{
		get
		{
			return _SMSCode;
		}
		set
		{
			_SMSCode = value;
		}
	}

	public string ScreenName
	{
		get
		{
			return _ScreenName;
		}
		set
		{
			_ScreenName = value;
		}
	}

	public string Mode
	{
		get
		{
			return _Mode;
		}
		set
		{
			_Mode = value;
		}
	}

	public string SMSRecipient
	{
		get
		{
			return _SMSRecipient;
		}
		set
		{
			_SMSRecipient = value;
		}
	}

	public bool SendSMS
	{
		get
		{
			return _SendSMS;
		}
		set
		{
			_SendSMS = value;
		}
	}

	public bool IsBranded
	{
		get
		{
			return _IsBranded;
		}
		set
		{
			_IsBranded = value;
		}
	}

	public string SMS
	{
		get
		{
			return _SMS;
		}
		set
		{
			_SMS = value;
		}
	}

	public string PhoneNumber
	{
		get
		{
			return _PhoneNumber;
		}
		set
		{
			_PhoneNumber = value;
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

	public SMSConfiguration()
	{
		_ActivityLog = new ActivityLog();
	}
}
