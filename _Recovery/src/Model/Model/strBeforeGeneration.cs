using System;
using System.Data;

namespace Model;

public class strBeforeGeneration
{
	private int _Media_ID;

	private string _Media;

	private string _STR_RefNo;

	private int _SourceShopID;

	private DataTable _dtDelivery_Media;

	private DataTable _dtSTRProduct;

	private DataTable _dtDestinationShop;

	private DateTime _STRDate;

	private bool _Inc_SourceQty;

	private string _STR_Mode;

	private ActivityLog _ActivityLog;

	private string _RefNo;

	private double _SourceShopExchRate;

	private DataTable _DestShopExchRate;

	private int _MasterSTRRefNoForGridSave;

	private int _STRRequestID;

	private int _STRRequest_ShopID;

	private int _PO_ID;

	private int _GRN_BatchNO;

	private int _MRPOID;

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

	public double SourceShopExchRate
	{
		get
		{
			return _SourceShopExchRate;
		}
		set
		{
			_SourceShopExchRate = value;
		}
	}

	public DataTable DestShopExchRate
	{
		get
		{
			return _DestShopExchRate;
		}
		set
		{
			_DestShopExchRate = value;
		}
	}

	public int MediaID
	{
		get
		{
			return _Media_ID;
		}
		set
		{
			_Media_ID = value;
		}
	}

	public string Media
	{
		get
		{
			return _Media;
		}
		set
		{
			_Media = value;
		}
	}

	public DateTime STRDate
	{
		get
		{
			return _STRDate;
		}
		set
		{
			_STRDate = value;
		}
	}

	public string STR_RefNo
	{
		get
		{
			return _STR_RefNo;
		}
		set
		{
			_STR_RefNo = value;
		}
	}

	public int Source_ShopID
	{
		get
		{
			return _SourceShopID;
		}
		set
		{
			_SourceShopID = value;
		}
	}

	public DataTable Destination_Shop
	{
		get
		{
			return _dtDestinationShop;
		}
		set
		{
			_dtDestinationShop = value;
		}
	}

	public DataTable STR_Products
	{
		get
		{
			return _dtSTRProduct;
		}
		set
		{
			_dtSTRProduct = value;
		}
	}

	public DataTable Delivery_Media
	{
		get
		{
			return _dtDelivery_Media;
		}
		set
		{
			_dtDelivery_Media = value;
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

	public string STR_Mode
	{
		get
		{
			return _STR_Mode;
		}
		set
		{
			_STR_Mode = value;
		}
	}

	public string RefNo
	{
		get
		{
			return _RefNo;
		}
		set
		{
			_RefNo = value;
		}
	}

	public int MasterSTRRefNoForGridSave
	{
		get
		{
			return _MasterSTRRefNoForGridSave;
		}
		set
		{
			_MasterSTRRefNoForGridSave = value;
		}
	}

	public int STRRequestID
	{
		get
		{
			return _STRRequestID;
		}
		set
		{
			_STRRequestID = value;
		}
	}

	public int STRRequestShopID
	{
		get
		{
			return _STRRequest_ShopID;
		}
		set
		{
			_STRRequest_ShopID = value;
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

	public strBeforeGeneration()
	{
		_SourceShopExchRate = 1.0;
		_ActivityLog = new ActivityLog();
	}
}
