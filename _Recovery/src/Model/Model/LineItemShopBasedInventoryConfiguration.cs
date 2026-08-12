using System;
using Microsoft.VisualBasic.CompilerServices;

namespace Model;

[Serializable]
public class LineItemShopBasedInventoryConfiguration
{
	private int _LineItem_id;

	private int _Config_value;

	private int _Config_ID;

	public object LineItemID
	{
		get
		{
			return _LineItem_id;
		}
		set
		{
			_LineItem_id = Conversions.ToInteger(value);
		}
	}

	public object Config_value
	{
		get
		{
			return _Config_value;
		}
		set
		{
			_Config_value = Conversions.ToInteger(value);
		}
	}

	public object Config_ID
	{
		get
		{
			return _Config_ID;
		}
		set
		{
			_Config_ID = Conversions.ToInteger(value);
		}
	}

	public LineItemShopBasedInventoryConfiguration()
	{
		_LineItem_id = 0;
		_Config_value = 0;
		_Config_ID = 0;
	}
}
