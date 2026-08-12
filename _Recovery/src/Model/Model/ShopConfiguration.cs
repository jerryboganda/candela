using System;

namespace Model;

[Serializable]
public class ShopConfiguration
{
	private int _ShopConfigurationID;

	private string _ShopConfigurationName;

	private string _ShopConfigurationValue;

	public int ShopConfigurationID
	{
		get
		{
			return _ShopConfigurationID;
		}
		set
		{
			_ShopConfigurationID = value;
		}
	}

	public string ShopConfigurationName
	{
		get
		{
			return _ShopConfigurationName;
		}
		set
		{
			_ShopConfigurationName = value;
		}
	}

	public string ShopConfigurationValue
	{
		get
		{
			return _ShopConfigurationValue;
		}
		set
		{
			_ShopConfigurationValue = value;
		}
	}

	public ShopConfiguration()
	{
		_ShopConfigurationID = 0;
		_ShopConfigurationName = string.Empty;
		_ShopConfigurationValue = string.Empty;
	}
}
