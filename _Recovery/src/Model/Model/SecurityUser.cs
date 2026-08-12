using System;

namespace Model;

[Serializable]
public class SecurityUser
{
	private int _userID;

	private string _userName;

	private string _userEmail;

	private string _loginID;

	private string _loginPassword;

	private string _userComments;

	private DateTime? _userEndDate;

	private bool _isCostUser;

	private Shop _shopInfo;

	private SecurityGroup _groupInfo;

	private string _SystemLanguage;

	private bool _IsRightToLeft;

	private bool _IsWebUser;

	private bool _chkglobaluser;

	private bool _ShowSecondaryCost;

	private string _POSCode;

	private int _POSID;

	private int _AttachedFBRPOSID;

	private string _POSType;

	private ActivityLog _ActivityLog;

	private string _TerminalType;

	private bool _ApplyAdjustment;

	private bool _ApplyOpenAdjustment;

	private bool _RestrictPOSCustomerEntry;

	private bool _AllowReleaseDownload;

	private bool _AllowPOSDiscountEditing;

	private bool _AllowPOSPriceEditing;

	private decimal _PoApprovalLimit;

	private bool _IsByPassBudgetLimit;

	private bool _IsByPassRFIDRestriction;

	private bool _IsReplecatedShop;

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

	public bool chkglobaluser
	{
		get
		{
			return _chkglobaluser;
		}
		set
		{
			_chkglobaluser = value;
		}
	}

	public bool IsRightToLeft
	{
		get
		{
			return _IsRightToLeft;
		}
		set
		{
			_IsRightToLeft = value;
		}
	}

	public bool IsWebUser
	{
		get
		{
			return _IsWebUser;
		}
		set
		{
			_IsWebUser = value;
		}
	}

	public string SystemLanguage
	{
		get
		{
			return _SystemLanguage;
		}
		set
		{
			_SystemLanguage = value;
		}
	}

	public int UserID
	{
		get
		{
			return _userID;
		}
		set
		{
			_userID = value;
		}
	}

	public string UserName
	{
		get
		{
			return _userName;
		}
		set
		{
			_userName = value;
		}
	}

	public string UserEmail
	{
		get
		{
			return _userEmail;
		}
		set
		{
			_userEmail = value;
		}
	}

	public string UserComments
	{
		get
		{
			return _userComments;
		}
		set
		{
			_userComments = value;
		}
	}

	public DateTime? UserEndDate
	{
		get
		{
			return _userEndDate;
		}
		set
		{
			_userEndDate = value;
		}
	}

	public bool IsCostUser
	{
		get
		{
			return _isCostUser;
		}
		set
		{
			_isCostUser = value;
		}
	}

	public string LoginID
	{
		get
		{
			return _loginID;
		}
		set
		{
			_loginID = value;
		}
	}

	public string LoginPassword
	{
		get
		{
			return _loginPassword;
		}
		set
		{
			_loginPassword = value;
		}
	}

	public Shop ShopInfo
	{
		get
		{
			return _shopInfo;
		}
		set
		{
			_shopInfo = value;
		}
	}

	public SecurityGroup GroupInfo
	{
		get
		{
			return _groupInfo;
		}
		set
		{
			_groupInfo = value;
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

	public int POSID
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

	public int AttachedFBRPOSID
	{
		get
		{
			return _AttachedFBRPOSID;
		}
		set
		{
			_AttachedFBRPOSID = value;
		}
	}

	public string POSType
	{
		get
		{
			return _POSType;
		}
		set
		{
			_POSType = value;
		}
	}

	public string TerminalType
	{
		get
		{
			return _TerminalType;
		}
		set
		{
			_TerminalType = value;
		}
	}

	public bool ApplyAdjustment
	{
		get
		{
			return _ApplyAdjustment;
		}
		set
		{
			_ApplyAdjustment = value;
		}
	}

	public bool ApplyOpenAdjustment
	{
		get
		{
			return _ApplyOpenAdjustment;
		}
		set
		{
			_ApplyOpenAdjustment = value;
		}
	}

	public bool RestrictPOSCustomerEntry
	{
		get
		{
			return _RestrictPOSCustomerEntry;
		}
		set
		{
			_RestrictPOSCustomerEntry = value;
		}
	}

	public bool AllowReleaseDownload
	{
		get
		{
			return _AllowReleaseDownload;
		}
		set
		{
			_AllowReleaseDownload = value;
		}
	}

	public bool AllowPOSDiscountEditing
	{
		get
		{
			return _AllowPOSDiscountEditing;
		}
		set
		{
			_AllowPOSDiscountEditing = value;
		}
	}

	public bool AllowPOSPriceEditing
	{
		get
		{
			return _AllowPOSPriceEditing;
		}
		set
		{
			_AllowPOSPriceEditing = value;
		}
	}

	public decimal PoApprovalLimit
	{
		get
		{
			return _PoApprovalLimit;
		}
		set
		{
			_PoApprovalLimit = value;
		}
	}

	public bool ShowSecondaryCost
	{
		get
		{
			return _ShowSecondaryCost;
		}
		set
		{
			_ShowSecondaryCost = value;
		}
	}

	public bool IsByPassBudgetLimit
	{
		get
		{
			return _IsByPassBudgetLimit;
		}
		set
		{
			_IsByPassBudgetLimit = value;
		}
	}

	public bool IsByPassRFIDRestriction
	{
		get
		{
			return _IsByPassRFIDRestriction;
		}
		set
		{
			_IsByPassRFIDRestriction = value;
		}
	}

	public bool IsReplecatedShop
	{
		get
		{
			return _IsReplecatedShop;
		}
		set
		{
			_IsReplecatedShop = value;
		}
	}

	public SecurityUser()
	{
		_TerminalType = "";
		_shopInfo = new Shop();
		_groupInfo = new SecurityGroup();
		_ActivityLog = new ActivityLog();
	}
}
