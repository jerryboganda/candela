using System.Runtime.CompilerServices;

namespace Model;

public class RegisterNewClient
{
	private int _ComputerID;

	private int _ShopId;

	private string _OffilineSetting;

	private string _ComputerName;

	private string _POSCode;

	private bool _IsHeadOfficeComputer;

	private string _ComputerType;

	private bool _IsNonPaymentTill;

	private bool _IsOfflineTill;

	private string _PortInfo;

	private object _SyncOfflinePosData;

	private string _MerchantId;

	private string _Passcode;

	private bool _IsTouchPOS;

	private decimal _POSID;

	private bool _InActive;

	private string _POSIP;

	private int _POSPort;

	private string _Port;

	private ActivityLog _ActivityLog;

	private int _IntegratedBank;

	private bool _isOnlineTill;

	private string _ServerName;

	private int _CCDeviceID;

	private int _LineItemID;

	public string POSIP
	{
		get
		{
			return _POSIP;
		}
		set
		{
			_POSIP = value;
		}
	}

	public int POSPort
	{
		get
		{
			return _POSPort;
		}
		set
		{
			_POSPort = value;
		}
	}

	public decimal POSID
	{
		get
		{
			return _POSID;
		}
		set
		{
			_POSID = value;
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

	public int ComputerID
	{
		get
		{
			return _ComputerID;
		}
		set
		{
			_ComputerID = value;
		}
	}

	public int ShopID
	{
		get
		{
			return _ShopId;
		}
		set
		{
			_ShopId = value;
		}
	}

	public string OffilineSetting
	{
		get
		{
			return _OffilineSetting;
		}
		set
		{
			_OffilineSetting = value;
		}
	}

	public string ComputerName
	{
		get
		{
			return _ComputerName;
		}
		set
		{
			_ComputerName = value;
		}
	}

	public string POSCode
	{
		get
		{
			return _POSCode;
		}
		set
		{
			_POSCode = value;
		}
	}

	public bool IsHeadOfficeComputer
	{
		get
		{
			return _IsHeadOfficeComputer;
		}
		set
		{
			_IsHeadOfficeComputer = value;
		}
	}

	public object SyncOfflinePosData
	{
		get
		{
			return _SyncOfflinePosData;
		}
		set
		{
			_SyncOfflinePosData = RuntimeHelpers.GetObjectValue(value);
		}
	}

	public string ComputerType
	{
		get
		{
			return _ComputerType;
		}
		set
		{
			_ComputerType = value;
		}
	}

	public bool IsNonPaymentTill
	{
		get
		{
			return _IsNonPaymentTill;
		}
		set
		{
			_IsNonPaymentTill = value;
		}
	}

	public string PortInfo
	{
		get
		{
			return _PortInfo;
		}
		set
		{
			_PortInfo = value;
		}
	}

	public bool IsOfflineTill
	{
		get
		{
			return _IsOfflineTill;
		}
		set
		{
			_IsOfflineTill = value;
		}
	}

	public int IntegratedBank
	{
		get
		{
			return _IntegratedBank;
		}
		set
		{
			_IntegratedBank = value;
		}
	}

	public bool IsOnlineTill
	{
		get
		{
			return _isOnlineTill;
		}
		set
		{
			_isOnlineTill = value;
		}
	}

	public string ServerName
	{
		get
		{
			return _ServerName;
		}
		set
		{
			_ServerName = value;
		}
	}

	public int CCDeviceID
	{
		get
		{
			return _CCDeviceID;
		}
		set
		{
			_CCDeviceID = value;
		}
	}

	public string MerchantId
	{
		get
		{
			return _MerchantId;
		}
		set
		{
			_MerchantId = value;
		}
	}

	public string Passcode
	{
		get
		{
			return _Passcode;
		}
		set
		{
			_Passcode = value;
		}
	}

	public bool IsTouchPOS
	{
		get
		{
			return _IsTouchPOS;
		}
		set
		{
			_IsTouchPOS = value;
		}
	}

	public bool InActive
	{
		get
		{
			return _InActive;
		}
		set
		{
			_InActive = value;
		}
	}

	public int LineItemID
	{
		get
		{
			return _LineItemID;
		}
		set
		{
			_LineItemID = value;
		}
	}

	public string Port
	{
		get
		{
			return _Port;
		}
		set
		{
			_Port = value;
		}
	}

	public RegisterNewClient()
	{
		_InActive = false;
		_ActivityLog = new ActivityLog();
	}
}
