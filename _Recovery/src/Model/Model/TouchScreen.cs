using Microsoft.VisualBasic.CompilerServices;

namespace Model;

public class TouchScreen
{
	private int _TouchGroupID;

	private int _Touch_SubGroup_ID;

	private string _TouchGroupName;

	private int _TouchGroup_Orders;

	private string _TouchSubGroupName;

	private int _TouchSubGroup_Orders;

	private string _TouchSubGroup_DropDown;

	private string _TouchGroup_ImgeName;

	private string _ProductItemID;

	private int _Touch_Group_ID;

	private int _Touch_SubGroup_IDPRO;

	private string _TouchProduct_Name;

	private int _TouchProduct_Item_ID;

	private int _Touch_Product_order;

	private string _Touch_Product_Code;

	private ActivityLog _ActivityLog;

	private string _SColor;

	private string _SColorSub;

	private string _SubProductPic;

	private string _ProductPic;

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

	public int TouchGroupID
	{
		get
		{
			return _TouchGroupID;
		}
		set
		{
			_TouchGroupID = value;
		}
	}

	public int TouchSubGroupID
	{
		get
		{
			return _Touch_SubGroup_ID;
		}
		set
		{
			_Touch_SubGroup_ID = value;
		}
	}

	public string TouchGroupName
	{
		get
		{
			return _TouchGroupName;
		}
		set
		{
			_TouchGroupName = value;
		}
	}

	public string TouchSubGroupName
	{
		get
		{
			return _TouchSubGroupName;
		}
		set
		{
			_TouchSubGroupName = value;
		}
	}

	public int TouchGroup_Orders
	{
		get
		{
			return _TouchGroup_Orders;
		}
		set
		{
			_TouchGroup_Orders = value;
		}
	}

	public int TouchSubGroup_Orders
	{
		get
		{
			return _TouchSubGroup_Orders;
		}
		set
		{
			_TouchSubGroup_Orders = value;
		}
	}

	public int TouchSubGroupDropDown
	{
		get
		{
			return Conversions.ToInteger(_TouchSubGroup_DropDown);
		}
		set
		{
			_TouchSubGroup_DropDown = Conversions.ToString(value);
		}
	}

	public string TouchGroup_ImgeName
	{
		get
		{
			return _TouchGroup_ImgeName;
		}
		set
		{
			_TouchGroup_ImgeName = value;
		}
	}

	public string ProductItemID
	{
		get
		{
			return _ProductItemID;
		}
		set
		{
			_ProductItemID = value;
		}
	}

	public int Touch_Group_ID
	{
		get
		{
			return _Touch_Group_ID;
		}
		set
		{
			_Touch_Group_ID = value;
		}
	}

	public string TouchProduct_Name
	{
		get
		{
			return _TouchProduct_Name;
		}
		set
		{
			_TouchProduct_Name = value;
		}
	}

	public int TouchProduct_Item_ID
	{
		get
		{
			return _TouchProduct_Item_ID;
		}
		set
		{
			_TouchProduct_Item_ID = value;
		}
	}

	public int Touch_SubGroup_IDPRO
	{
		get
		{
			return _Touch_SubGroup_IDPRO;
		}
		set
		{
			_Touch_SubGroup_IDPRO = value;
		}
	}

	public int Touch_Product_order
	{
		get
		{
			return _Touch_Product_order;
		}
		set
		{
			_Touch_Product_order = value;
		}
	}

	public string Touch_Product_Code
	{
		get
		{
			return _Touch_Product_Code;
		}
		set
		{
			_Touch_Product_Code = value;
		}
	}

	public string SColor
	{
		get
		{
			return _SColor;
		}
		set
		{
			_SColor = value;
		}
	}

	public string SColorSub
	{
		get
		{
			return _SColorSub;
		}
		set
		{
			_SColorSub = value;
		}
	}

	public string SubProductPic
	{
		get
		{
			return _SubProductPic;
		}
		set
		{
			_SubProductPic = value;
		}
	}

	public string ProductPic
	{
		get
		{
			return _ProductPic;
		}
		set
		{
			_ProductPic = value;
		}
	}

	public TouchScreen()
	{
		_TouchGroupName = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(string.Empty, string.Empty, TextCompare: false) == 0);
		_TouchSubGroupName = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(string.Empty, string.Empty, TextCompare: false) == 0);
		_ActivityLog = new ActivityLog();
	}
}
