using System.Diagnostics;

namespace Model;

public class SMSLog
{
	private int _SMS_ID;

	private string _SMS_Number;

	private string _Sms_Text;

	private bool _Send_Status;

	private bool _Branded;

	private ActivityLog _ActivityLog;

	public int SMS_ID
	{
		get
		{
			return _SMS_ID;
		}
		set
		{
			_SMS_ID = value;
		}
	}

	public string SMS_Number
	{
		get
		{
			return _SMS_Number;
		}
		set
		{
			_SMS_Number = value;
		}
	}

	public string SMS_Text
	{
		get
		{
			return _Sms_Text;
		}
		set
		{
			_Sms_Text = value;
		}
	}

	public bool Send_Status
	{
		get
		{
			return _Send_Status;
		}
		set
		{
			_Send_Status = value;
		}
	}

	public bool Branded
	{
		get
		{
			return _Branded;
		}
		set
		{
			_Branded = value;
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

	[DebuggerNonUserCode]
	public SMSLog()
	{
	}
}
