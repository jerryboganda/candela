using System.Collections.Generic;

namespace Model;

public class RFIDMapping
{
	private int _ItemID;

	private List<RFIDMappingDetail> _RFIDMappingDetail;

	private ActivityLog _ActivityLog;

	private RFIDMappingDetail _RFIDDetail;

	private string _ProductCode;

	private int _ShopID;

	private int _DocumentId;

	private string _DocumentRef;

	public int ItemID
	{
		get
		{
			return _ItemID;
		}
		set
		{
			_ItemID = value;
		}
	}

	public string ProductCode
	{
		get
		{
			return _ProductCode;
		}
		set
		{
			_ProductCode = value;
		}
	}

	public int ShopID
	{
		get
		{
			return _ShopID;
		}
		set
		{
			_ShopID = value;
		}
	}

	public int DocumentID
	{
		get
		{
			return _DocumentId;
		}
		set
		{
			_DocumentId = value;
		}
	}

	public string DocumentRef
	{
		get
		{
			return _DocumentRef;
		}
		set
		{
			_DocumentRef = value;
		}
	}

	public List<RFIDMappingDetail> RFIDMappingDetail
	{
		get
		{
			return _RFIDMappingDetail;
		}
		set
		{
			_RFIDMappingDetail = value;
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

	public RFIDMappingDetail RFIDDetail
	{
		get
		{
			return _RFIDDetail;
		}
		set
		{
			_RFIDDetail = value;
		}
	}

	public RFIDMapping()
	{
		_ActivityLog = new ActivityLog();
		RFIDMappingDetail = new List<RFIDMappingDetail>();
	}
}
