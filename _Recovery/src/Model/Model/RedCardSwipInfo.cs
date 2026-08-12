using System;
using System.Diagnostics;

namespace Model;

public class RedCardSwipInfo
{
	private string _CardNo;

	private string _CompanyName;

	private string _BranchName;

	private DateTime _SwipeTime;

	public string CardNo
	{
		get
		{
			return _CardNo;
		}
		set
		{
			_CardNo = value;
		}
	}

	public string CompanyName
	{
		get
		{
			return _CompanyName;
		}
		set
		{
			_CompanyName = value;
		}
	}

	public string BranchName
	{
		get
		{
			return _BranchName;
		}
		set
		{
			_BranchName = value;
		}
	}

	public DateTime SwipeTime
	{
		get
		{
			return _SwipeTime;
		}
		set
		{
			_SwipeTime = value;
		}
	}

	[DebuggerNonUserCode]
	public RedCardSwipInfo()
	{
	}
}
