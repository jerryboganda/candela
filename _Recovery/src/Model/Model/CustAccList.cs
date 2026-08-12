using System;

namespace Model;

[Serializable]
public class CustAccList
{
	private int _CustGLID;

	private int _CustCID;

	private string _CustCNo;

	private int _CustCShopID;

	private ActivityLog _ActivityLog;

	private SecurityUser _UserInfo;

	public int CustGLID
	{
		get
		{
			return _CustGLID;
		}
		set
		{
			_CustGLID = value;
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

	public SecurityUser UserInfo
	{
		get
		{
			return _UserInfo;
		}
		set
		{
			_UserInfo = value;
		}
	}

	public int CustCID
	{
		get
		{
			return _CustCID;
		}
		set
		{
			_CustCID = value;
		}
	}

	public string CustCNo
	{
		get
		{
			return _CustCNo;
		}
		set
		{
			_CustCNo = value;
		}
	}

	public int CustCShopID
	{
		get
		{
			return _CustCShopID;
		}
		set
		{
			_CustCShopID = value;
		}
	}

	public CustAccList()
	{
		_UserInfo = new SecurityUser();
		_ActivityLog = new ActivityLog();
	}
}
