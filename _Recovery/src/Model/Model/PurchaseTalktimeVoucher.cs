using System;
using Microsoft.VisualBasic.CompilerServices;

namespace Model;

[Serializable]
public class PurchaseTalktimeVoucher
{
	private ActivityLog _ActivityLog;

	private int _TalkTimePinId;

	private DateTime _DownloadTime;

	private bool _Active;

	private int _ProductItemId;

	private int _UseAtShopId;

	private int _SendToShopId;

	private bool _ReadyForSale;

	private string _Pin;

	private string _SerialNumber;

	private string _PurchaseId;

	private DateTime _EnteredDateTime;

	private DateTime _EditedDateTime;

	private int _EnteredUserId;

	private int _EditedUserId;

	private int _Sale_ID;

	private int _downloadQty;

	private string _ResponseMessage;

	private string _Value;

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

	public int TalkTimePinId
	{
		get
		{
			return _TalkTimePinId;
		}
		set
		{
			_TalkTimePinId = value;
		}
	}

	public DateTime DownloadTime
	{
		get
		{
			return _DownloadTime;
		}
		set
		{
			_DownloadTime = value;
		}
	}

	public bool Active
	{
		get
		{
			return _Active;
		}
		set
		{
			_Active = value;
		}
	}

	public int ProductItemId
	{
		get
		{
			return _ProductItemId;
		}
		set
		{
			_ProductItemId = value;
		}
	}

	public int UseAtShopId
	{
		get
		{
			return _UseAtShopId;
		}
		set
		{
			_UseAtShopId = value;
		}
	}

	public int SendToShopId
	{
		get
		{
			return _SendToShopId;
		}
		set
		{
			_SendToShopId = value;
		}
	}

	public bool ReadyForSale
	{
		get
		{
			return _ReadyForSale;
		}
		set
		{
			_ReadyForSale = value;
		}
	}

	public string Pin
	{
		get
		{
			return _Pin;
		}
		set
		{
			_Pin = value;
		}
	}

	public string SerialNumber
	{
		get
		{
			return _SerialNumber;
		}
		set
		{
			_SerialNumber = value;
		}
	}

	public string PurchaseId
	{
		get
		{
			return _PurchaseId;
		}
		set
		{
			_PurchaseId = value;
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

	public string EditedDateTime
	{
		get
		{
			return Conversions.ToString(_EditedDateTime);
		}
		set
		{
			_EditedDateTime = Conversions.ToDate(value);
		}
	}

	public int EnteredUserId
	{
		get
		{
			return _EnteredUserId;
		}
		set
		{
			_EnteredUserId = value;
		}
	}

	public int EditedUserId
	{
		get
		{
			return _EditedUserId;
		}
		set
		{
			_EditedUserId = value;
		}
	}

	public int Sale_ID
	{
		get
		{
			return _Sale_ID;
		}
		set
		{
			_Sale_ID = value;
		}
	}

	public int downloadQty
	{
		get
		{
			return _downloadQty;
		}
		set
		{
			_downloadQty = value;
		}
	}

	public string ResponseMessage
	{
		get
		{
			return _ResponseMessage;
		}
		set
		{
			_ResponseMessage = value;
		}
	}

	public string Value
	{
		get
		{
			return _Value;
		}
		set
		{
			_Value = value;
		}
	}

	public PurchaseTalktimeVoucher()
	{
		_ResponseMessage = "";
		_ActivityLog = new ActivityLog();
	}
}
