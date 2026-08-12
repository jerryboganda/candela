using System;

namespace Model;

[Serializable]
public class CustomOrderDetailsDtItems
{
	private int _CustomFieldID;

	private string _Text;

	private int _ShopId;

	private ActivityLog _ActivityLog;

	public int CustomFieldID
	{
		get
		{
			return _CustomFieldID;
		}
		set
		{
			_CustomFieldID = value;
		}
	}

	public string Text
	{
		get
		{
			return _Text;
		}
		set
		{
			_Text = value;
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

	public CustomOrderDetailsDtItems()
	{
		_ActivityLog = new ActivityLog();
	}
}
