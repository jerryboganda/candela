using System.Collections.Generic;
using System.Diagnostics;

namespace Model;

public class SecurityGroupShopRight
{
	private int _ID;

	private List<Shop> _Shops;

	private SecurityGroup _GroupInfo;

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

	public SecurityGroup GroupInfo
	{
		get
		{
			return _GroupInfo;
		}
		set
		{
			_GroupInfo = value;
		}
	}

	public List<Shop> Shops
	{
		get
		{
			return _Shops;
		}
		set
		{
			_Shops = value;
		}
	}

	[DebuggerNonUserCode]
	public SecurityGroupShopRight()
	{
	}
}
