using System.Data;

namespace Model;

public class MembershipPolicyModel
{
	private int _membertypeid;

	private int _policyID;

	private string _grpName;

	private string _policyName;

	private int _validSwitchTo;

	private decimal _switchAfterPoints;

	private decimal _cashDisc;

	private decimal _points;

	private decimal _onePointEqual;

	private decimal _minPointredemtion;

	private string _nearToExpire;

	private bool _DoubleLoyaltyPoints;

	private string _MemberType;

	private int _BirthdayPoints;

	private int _BdMemberTypeID;

	private int _BirthdayID;

	private ActivityLog _ActivityLog;

	private DataTable _dtLineItems;

	public DataTable dtLineItems
	{
		get
		{
			return _dtLineItems;
		}
		set
		{
			_dtLineItems = value;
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

	public int membertypeid
	{
		get
		{
			return _membertypeid;
		}
		set
		{
			_membertypeid = value;
		}
	}

	public int policyID
	{
		get
		{
			return _policyID;
		}
		set
		{
			_policyID = value;
		}
	}

	public string policyName
	{
		get
		{
			return _policyName;
		}
		set
		{
			_policyName = value;
		}
	}

	public string grpName
	{
		get
		{
			return _grpName;
		}
		set
		{
			_grpName = value;
		}
	}

	public int validSwitchTo
	{
		get
		{
			return _validSwitchTo;
		}
		set
		{
			_validSwitchTo = value;
		}
	}

	public decimal switchAfterPoints
	{
		get
		{
			return _switchAfterPoints;
		}
		set
		{
			_switchAfterPoints = value;
		}
	}

	public decimal cashDisc
	{
		get
		{
			return _cashDisc;
		}
		set
		{
			_cashDisc = value;
		}
	}

	public decimal points
	{
		get
		{
			return _points;
		}
		set
		{
			_points = value;
		}
	}

	public decimal onePointEqual
	{
		get
		{
			return _onePointEqual;
		}
		set
		{
			_onePointEqual = value;
		}
	}

	public decimal minPointredemtion
	{
		get
		{
			return _minPointredemtion;
		}
		set
		{
			_minPointredemtion = value;
		}
	}

	public string nearToExpire
	{
		get
		{
			return _nearToExpire;
		}
		set
		{
			_nearToExpire = value;
		}
	}

	public bool DoubleLoyaltyPoints
	{
		get
		{
			return _DoubleLoyaltyPoints;
		}
		set
		{
			_DoubleLoyaltyPoints = value;
		}
	}

	public string MemberType
	{
		get
		{
			return _MemberType;
		}
		set
		{
			_MemberType = value;
		}
	}

	public int BirthdayPoints
	{
		get
		{
			return _BirthdayPoints;
		}
		set
		{
			_BirthdayPoints = value;
		}
	}

	public int BdMemberTypeID
	{
		get
		{
			return _BdMemberTypeID;
		}
		set
		{
			_BdMemberTypeID = value;
		}
	}

	public int BirthdayID
	{
		get
		{
			return _BirthdayID;
		}
		set
		{
			_BirthdayID = value;
		}
	}

	public MembershipPolicyModel()
	{
		_ActivityLog = new ActivityLog();
	}
}
