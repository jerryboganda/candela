using System.Collections;

namespace Model;

public class LoyaltyClubConfig
{
	private int _lc_config_id;

	private int _lc_config_no;

	private string _lc_config_name;

	private string _lc_config_value;

	private int _lc_CardType_ID;

	private ArrayList _LoyaltyClubConfig_ARRAYLIST;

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

	public int lc_config_id
	{
		get
		{
			return _lc_config_id;
		}
		set
		{
			_lc_config_id = value;
		}
	}

	public int lc_config_no
	{
		get
		{
			return _lc_config_no;
		}
		set
		{
			_lc_config_no = value;
		}
	}

	public string lc_config_name
	{
		get
		{
			return _lc_config_name;
		}
		set
		{
			_lc_config_name = value;
		}
	}

	public string lc_config_value
	{
		get
		{
			return _lc_config_value;
		}
		set
		{
			_lc_config_value = value;
		}
	}

	public int lc_CardType_ID
	{
		get
		{
			return _lc_CardType_ID;
		}
		set
		{
			_lc_CardType_ID = value;
		}
	}

	public ArrayList LoyaltyClubConfig_ARRAYLIST
	{
		get
		{
			return _LoyaltyClubConfig_ARRAYLIST;
		}
		set
		{
			_LoyaltyClubConfig_ARRAYLIST = value;
		}
	}

	public LoyaltyClubConfig()
	{
		_ActivityLog = new ActivityLog();
	}
}
