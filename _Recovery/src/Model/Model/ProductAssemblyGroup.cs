using System;

namespace Model;

public class ProductAssemblyGroup
{
	private int _productItemID;

	private DateTime _EnteredDateTime;

	private string _GroupName;

	private ActivityLog _ActivityLog;

	public string GroupName
	{
		get
		{
			return _GroupName;
		}
		set
		{
			_GroupName = value;
		}
	}

	public int productItemID
	{
		get
		{
			return _productItemID;
		}
		set
		{
			_productItemID = value;
		}
	}

	public DateTime EnteredDateTime
	{
		get
		{
			return _EnteredDateTime;
		}
		set
		{
			_EnteredDateTime = value;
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

	public ProductAssemblyGroup()
	{
		_ActivityLog = new ActivityLog();
	}
}
