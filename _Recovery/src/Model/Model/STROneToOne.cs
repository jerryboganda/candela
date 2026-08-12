using System.Diagnostics;

namespace Model;

public class STROneToOne
{
	private int _FromShopID;

	private int _ToShopID;

	private int _Prod_Item_ID;

	private string _Prod_Item_IDs;

	private string _Shop_Code;

	private string _Shop_Name;

	private bool _Inc_SourceQty;

	private string _InvLevel_ColName;

	private string _Shop_IDs;

	private int _PO_ID;

	private int _GRN_BatchNO;

	private int _MRPOID;

	public int FromShopID
	{
		get
		{
			return _FromShopID;
		}
		set
		{
			_FromShopID = value;
		}
	}

	public int ToShopID
	{
		get
		{
			return _ToShopID;
		}
		set
		{
			_ToShopID = value;
		}
	}

	public int Product_Item_ID
	{
		get
		{
			return _Prod_Item_ID;
		}
		set
		{
			_Prod_Item_ID = value;
		}
	}

	public string Product_Item_IDs
	{
		get
		{
			return _Prod_Item_IDs;
		}
		set
		{
			_Prod_Item_IDs = value;
		}
	}

	public string Shop_Code
	{
		get
		{
			return _Shop_Code;
		}
		set
		{
			_Shop_Code = value;
		}
	}

	public string Shop_Name
	{
		get
		{
			return _Shop_Name;
		}
		set
		{
			_Shop_Name = value;
		}
	}

	public bool Inc_SourceQty
	{
		get
		{
			return _Inc_SourceQty;
		}
		set
		{
			_Inc_SourceQty = value;
		}
	}

	public string InvLevel_ColName
	{
		get
		{
			return _InvLevel_ColName;
		}
		set
		{
			_InvLevel_ColName = value;
		}
	}

	public string Shop_IDs
	{
		get
		{
			return _Shop_IDs;
		}
		set
		{
			_Shop_IDs = value;
		}
	}

	public int PO_ID
	{
		get
		{
			return _PO_ID;
		}
		set
		{
			_PO_ID = value;
		}
	}

	public int GRN_BatchNo
	{
		get
		{
			return _GRN_BatchNO;
		}
		set
		{
			_GRN_BatchNO = value;
		}
	}

	public int MRPOID
	{
		get
		{
			return _MRPOID;
		}
		set
		{
			_MRPOID = value;
		}
	}

	[DebuggerNonUserCode]
	public STROneToOne()
	{
	}
}
